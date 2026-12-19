const API_URL = "https://localhost:7297/api";
const kullanici = JSON.parse(localStorage.getItem("kullanici"));

if (!kullanici) {
    window.location.href = "index.html";
}

const kullaniciId = kullanici.kullaniciid || kullanici.KullaniciID;
const rolId = kullanici.rolid || kullanici.RolID;
const adSoyad = `${kullanici.ad || kullanici.Ad} ${kullanici.soyad || kullanici.Soyad}`;
const rolAdi = kullanici.roladi || kullanici.RolAdi;

document.getElementById("kullaniciBilgi").textContent = `${adSoyad} (${rolAdi})`;

function cikisYap() {
    localStorage.clear();
    window.location.href = "index.html";
}

function bildirimGoster(metin, basariliMi) {
    const kutu = document.getElementById("bildirimKutusu");
    kutu.textContent = metin;
    kutu.className = basariliMi ? "alert alert-success" : "alert alert-danger";
    setTimeout(() => kutu.classList.add("d-none"), 5000);
}

window.onload = async () => {
    if (rolId === 1) {
        document.getElementById("hastaPaneli").classList.remove("d-none");
        await ilaclariDoldur("ilacSecimi");
        await hastaVerileriniYukle();
    } else if (rolId === 2) {
        document.getElementById("doktorPaneli").classList.remove("d-none");
        await ilaclariDoldur("receteIlacSecimi");
        await doktorHastalariniYukle();
        await doktorReceteleriniYukle();
        await siradakiReceteNoYukle();
    } else if (rolId === 3) {
        document.getElementById("eczaciPaneli").classList.remove("d-none");
        eczaciSekmeDegistir("otomat");
        await otomatlariYukle();
        await otomatStoklariniYukle();
        await eczanePartileriniYukle();
        await stokVeSktUyarilariniYukle();
        await otomatDurumLoglariniYukle();
    }
};

async function ilaclariDoldur(selectId) {
    const res = await fetch(`${API_URL}/Ilac/liste`);
    const liste = await res.json();
    const select = document.getElementById(selectId);
    select.innerHTML = liste.map(i =>
        `<option value="${i.ilacid || i.IlacID}">${i.ticariad || i.TicariAd} (${i.formadi || i.FormAdi})</option>`
    ).join("");
}

// ==================== HASTA ISLEMLERI ====================
async function hastaVerileriniYukle() {
    // 1. Ozet ve Rozetler
    const ozetRes = await fetch(`${API_URL}/DozTakip/ozet/${kullaniciId}`);
    const ozet = await ozetRes.json();
    const uyum = ozet.uyumYuzdesi ?? ozet.uyumyuzdesi ?? 0;
    document.getElementById("uyumYuzdesi").textContent = `%${uyum}`;

    if (ozet.istatistik) {
        document.getElementById("toplamPuan").textContent = ozet.istatistik.puan ?? 0;
        document.getElementById("guncelSeri").textContent = `${ozet.istatistik.guncelseri ?? 0} Gün`;
    }
    if (ozet.kazanilanRozetler && ozet.kazanilanRozetler.length > 0) {
        document.getElementById("rozetListesi").innerHTML = ozet.kazanilanRozetler
            .map(r => `<span class="badge bg-warning text-dark me-1">🏅 ${r.rozetadi}</span>`).join("");
    }

    // 2. Bugunku Dozlar
    const dozRes = await fetch(`${API_URL}/DozTakip/hasta/${kullaniciId}`);
    const dozlar = await dozRes.json();
    const dozAlani = document.getElementById("dozListesi");

    if (!Array.isArray(dozlar) || dozlar.length === 0) {
        dozAlani.innerHTML = `<div class="text-muted small">Bugün için planlanmış doz bulunmuyor. İlaç ekledikten sonra "Dozları Oluştur" butonuna basın.</div>`;
    } else {
        dozAlani.innerHTML = dozlar.map(d => {
            const saat = new Date(d.planlananzaman).toLocaleTimeString("tr-TR", { hour: "2-digit", minute: "2-digit" });
            const alindiMi = d.dozdurumadi === "Alindi";
            return `
            <div class="list-group-item d-flex justify-content-between align-items-center">
                <div>
                    <strong>${d.ticariad}</strong> <span class="badge bg-light text-dark border">${d.doz}</span>
                    <div class="small text-muted">Saat: ${saat} • Durum: <strong>${d.dozdurumadi}</strong></div>
                </div>
                ${alindiMi ? '<span class="badge bg-success">✓ İçildi</span>' : `
                <div class="btn-group btn-group-sm">
                    <button class="btn btn-success" onclick="dozAl(${d.dozkayitid})">İçtim</button>
                    <button class="btn btn-outline-secondary" onclick="dozErtele(${d.dozkayitid})">+10 dk</button>
                </div>`}
            </div>`;
        }).join("");
    }

    // 3. Aktif Ilaclarim ve Stok
    const ilacRes = await fetch(`${API_URL}/KullaniciIlac/hasta/${kullaniciId}`);
    const aktifIlaclar = await ilacRes.json();
    const aktifAlani = document.getElementById("aktifIlacListesi");

    if (!Array.isArray(aktifIlaclar) || aktifIlaclar.length === 0) {
        aktifAlani.innerHTML = `<div class="text-muted small">Henüz eklenmiş aktif ilacınız bulunmuyor.</div>`;
    } else {
        aktifAlani.innerHTML = aktifIlaclar.map(i => `
            <div class="list-group-item d-flex justify-content-between align-items-center">
                <div>
                    <strong>${i.ticariad}</strong> <span class="text-muted small">(${i.doz} • ${i.siklik})</span>
                    <div class="small">Kalan Stok: <span class="badge ${i.kalanadet <= 5 ? 'bg-danger' : 'bg-info text-dark'}">${i.kalanadet ?? 0} adet</span></div>
                </div>
                <button class="btn btn-sm btn-outline-danger" onclick="kullaniciIlacSil(${i.kullaniciilacid})">Sil</button>
            </div>`).join("");
    }

    // 4. Etkilesim Uyarilari
    const uyariRes = await fetch(`${API_URL}/Recete/etkilesim-uyarilari/${kullaniciId}`);
    const uyarilar = await uyariRes.json();
    if (Array.isArray(uyarilar) && uyarilar.length > 0) {
        document.getElementById("uyariListesi").innerHTML = uyarilar.map(u => `
            <div class="alert alert-warning p-2 mb-2">
                <strong>${u.ilacadi}</strong> (${u.riskseviyeadi || "Uyarı"}):
                ${u.ilacetkilesimaciklamasi || u.besinetkilesimaciklamasi || "Etkileşim tespit edildi."}
            </div>`).join("");
    }
}

async function hastaIlacEkle(e) {
    e.preventDefault();
    const veri = {
        hastaID: kullaniciId,
        ilacID: parseInt(document.getElementById("ilacSecimi").value),
        doz: document.getElementById("ilacDoz").value,
        siklik: document.getElementById("ilacSiklik").value,
        kalanAdet: parseInt(document.getElementById("ilacAdet").value)
    };

    const res = await fetch(`${API_URL}/KullaniciIlac/ekle`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(veri)
    });
    const sonuc = await res.json();

    if (!res.ok) {
        bildirimGoster(sonuc.hata, false);
        return;
    }

    const yeniId = sonuc.kullaniciIlacId || sonuc.kullaniciilacid;

    const saatRes = await fetch(`${API_URL}/KullaniciIlac/saat-ekle`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({
            kullaniciIlacID: yeniId,
            saat: document.getElementById("ilacSaat").value
        })
    });

    if (!saatRes.ok) {
        const saatHata = await saatRes.json();
        bildirimGoster("İlaç eklendi ama saat eklenemedi: " + (saatHata.hata || ""), false);
        await hastaVerileriniYukle();
        return;
    }

    bildirimGoster("İlaç ve saati eklendi!", true);
    await gunlukDozUret();
}

async function gunlukDozUret() {
    await fetch(`${API_URL}/DozTakip/gunluk-olustur`, { method: "POST" });
    await hastaVerileriniYukle();
}

async function dozAl(dozKayitId) {
    const res = await fetch(`${API_URL}/DozTakip/doz-al/${dozKayitId}`, { method: "POST" });
    const sonuc = await res.json();
    bildirimGoster(sonuc.mesaj, res.ok);
    await hastaVerileriniYukle();
}

async function dozErtele(dozKayitId) {
    const res = await fetch(`${API_URL}/DozTakip/doz-ertele/${dozKayitId}?dakika=10`, { method: "POST" });
    const sonuc = await res.json();
    bildirimGoster(sonuc.mesaj, res.ok);
    await hastaVerileriniYukle();
}

async function kullaniciIlacSil(kullaniciIlacId) {
    const res = await fetch(`${API_URL}/KullaniciIlac/sil/${kullaniciIlacId}`, { method: "DELETE" });
    const sonuc = await res.json();
    bildirimGoster(sonuc.mesaj || sonuc.hata, res.ok);
    await hastaVerileriniYukle();
}

// ==================== DOKTOR ISLEMLERI ====================
async function siradakiReceteNoYukle() {
    const input = document.getElementById("receteNo");
    if (!input) return;

    const res = await fetch(`${API_URL}/Recete/siradaki-no`);
    if (!res.ok) return;

    const data = await res.json();
    input.value = data.ereceteNo || data.EReceteNo || "";
}

async function doktorHastalariniYukle() {
    const res = await fetch(`${API_URL}/Recete/doktor/${kullaniciId}/hastalar`);
    const hastalar = await res.json();
    document.getElementById("doktorHastaTablosu").innerHTML = hastalar.map(h => `
        <tr>
            <td>${h.hastaid}</td>
            <td>${h.ad} ${h.soyad}</td>
            <td><span class="badge bg-info text-dark">%${h.uyumyuzdesi}</span></td>
        </tr>`).join("");
}

async function doktorReceteleriniYukle() {
    const res = await fetch(`${API_URL}/Recete/doktor/${kullaniciId}/receteler`);
    if (!res.ok) return;
    const receteler = await res.json();

    const tbody = document.getElementById("doktorReceteListesi");
    if (!tbody) return;

    if (!Array.isArray(receteler) || receteler.length === 0) {
        tbody.innerHTML = `<tr><td colspan="6" class="text-muted text-center">Henüz oluşturulmuş e-reçete yok.</td></tr>`;
        return;
    }

    tbody.innerHTML = receteler.map(r => `
        <tr>
            <td><span class="badge bg-primary">${r.ereceteno}</span></td>
            <td>${r.hastaadsoyad} (ID: ${r.hastaid})</td>
            <td><strong>${r.ticariad}</strong></td>
            <td>${r.doz} • ${r.siklik}</td>
            <td>${r.adet} Kutu</td>
            <td>${new Date(r.gecerliliktarihi).toLocaleDateString("tr-TR")}</td>
        </tr>`).join("");
}

async function receteYaz(e) {
    e.preventDefault();
    const veri = {
        eReceteNo: document.getElementById("receteNo").value,
        doktorID: kullaniciId,
        hastaID: parseInt(document.getElementById("receteHastaId").value),
        gecerlilikTarihi: document.getElementById("receteGecerlilik").value,
        kalemler: [{
            ilacID: parseInt(document.getElementById("receteIlacSecimi").value),
            doz: document.getElementById("receteDoz").value,
            adet: parseInt(document.getElementById("receteAdet").value),
            siklik: document.getElementById("receteSiklik").value
        }]
    };

    const res = await fetch(`${API_URL}/Recete/olustur`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(veri)
    });
    const sonuc = await res.json();
    bildirimGoster(sonuc.mesaj || sonuc.hata, res.ok);

    if (res.ok) {
        await doktorReceteleriniYukle();
        await siradakiReceteNoYukle();
    }
}

// ==================== ECZACI ISLEMLERI ====================
function eczaciSekmeDegistir(sekme) {
    const otomatBolumu = document.getElementById("eczaciOtomatSekmesi");
    const eczaneBolumu = document.getElementById("eczaciEczaneSekmesi");
    const btnOtomat = document.getElementById("btnOtomatSekmesi");
    const btnEczane = document.getElementById("btnEczaneSekmesi");

    const otomatAktif = sekme === "otomat";
    if (otomatBolumu) otomatBolumu.classList.toggle("d-none", !otomatAktif);
    if (eczaneBolumu) eczaneBolumu.classList.toggle("d-none", otomatAktif);

    if (btnOtomat) {
        btnOtomat.className = otomatAktif ? "btn btn-primary fw-semibold" : "btn btn-outline-primary fw-semibold";
    }
    if (btnEczane) {
        btnEczane.className = !otomatAktif ? "btn btn-primary fw-semibold" : "btn btn-outline-primary fw-semibold";
    }
}

function otomatDurumRozeti(durum) {
    const d = (durum || "").toUpperCase();
    if (d === "SERVIS_DISI") return `<span class="badge bg-danger">SERVİS DIŞI</span>`;
    if (d === "CALISIYOR") return `<span class="badge bg-success">ÇALIŞIYOR</span>`;
    if (d === "BOSTA") return `<span class="badge bg-primary">BOŞTA</span>`;
    if (d === "BAKIMDA") return `<span class="badge bg-warning text-dark">BAKIMDA</span>`;
    return `<span class="badge bg-secondary">${durum || "BİLİNMİYOR"}</span>`;
}

async function otomatlariYukle() {
    const res = await fetch(`${API_URL}/OtomatStok/otomatlar`);
    const liste = await res.json();

    document.getElementById("otomatTablosu").innerHTML = liste.map(o => `
        <tr>
            <td>#${o.otomatid}</td>
            <td>${o.eczaneadi}</td>
            <td>${otomatDurumRozeti(o.otomatdurumadi)}</td>
            <td>${o.otomatenlem}, ${o.otomatboylam}</td>
        </tr>`).join("");

    const secim = document.getElementById("stokOtomatSecimi");
    if (secim && Array.isArray(liste) && liste.length > 0) {
        const oncekiDeger = secim.value;
        secim.innerHTML = liste.map(o =>
            `<option value="${o.otomatid}">#${o.otomatid} - ${o.eczaneadi}</option>`
        ).join("");
        if (oncekiDeger && liste.some(o => String(o.otomatid) === String(oncekiDeger))) {
            secim.value = oncekiDeger;
        }
    }

    const teslimSecim = document.getElementById("teslimOtomatSecimi");
    if (teslimSecim && Array.isArray(liste) && liste.length > 0) {
        const oncekiTeslim = teslimSecim.value;
        teslimSecim.innerHTML = liste.map(o =>
            `<option value="${o.otomatid}">#${o.otomatid} - ${o.eczaneadi} (${o.otomatdurumadi})</option>`
        ).join("");
        if (oncekiTeslim && liste.some(o => String(o.otomatid) === String(oncekiTeslim))) {
            teslimSecim.value = oncekiTeslim;
        }
    }
}

async function eczanePartileriniYukle() {
    const select = document.getElementById("aktarimPartiId");
    if (!select) return;

    const res = await fetch(`${API_URL}/OtomatStok/eczane-partiler`);
    if (!res.ok) return;

    const partiler = await res.json();
    if (!Array.isArray(partiler) || partiler.length === 0) {
        select.innerHTML = `<option value="">Eczane deposunda stok bulunmuyor</option>`;
        return;
    }

    const oncekiDeger = select.value;
    select.innerHTML = partiler.map(p => {
        const skt = p.sonkullanmatarihi
            ? new Date(p.sonkullanmatarihi).toLocaleDateString("tr-TR")
            : "-";
        return `<option value="${p.partiid}">Parti #${p.partiid} • ${p.ticariad} (${p.partino} | Depo: ${p.depomiktar} | SKT: ${skt})</option>`;
    }).join("");

    if (oncekiDeger && partiler.some(p => String(p.partiid) === String(oncekiDeger))) {
        select.value = oncekiDeger;
    }
}

async function otomatStoklariniYukle() {
    const tbody = document.getElementById("otomatStokTablosu");
    const secim = document.getElementById("stokOtomatSecimi");
    if (!tbody || !secim || !secim.value) return;

    const otomatId = parseInt(secim.value);
    const res = await fetch(`${API_URL}/OtomatStok/otomat/${otomatId}/stoklar`);
    if (!res.ok) return;

    const stoklar = await res.json();
    if (!Array.isArray(stoklar) || stoklar.length === 0) {
        tbody.innerHTML = `<tr><td colspan="7" class="text-muted text-center">Bu otomatta kayıtlı stok bulunmuyor.</td></tr>`;
        return;
    }

    tbody.innerHTML = stoklar.map(s => {
        const kullanilabilir = s.kullanilabilirmiktar ?? ((s.miktar ?? 0) - (s.rezervemiktar ?? 0));
        const kritik = s.kritikseviye ?? 0;
        const rozetSinifi = kullanilabilir <= kritik ? "bg-danger" : "bg-success";
        const skt = s.sonkullanmatarihi ? new Date(s.sonkullanmatarihi).toLocaleDateString("tr-TR") : "-";

        return `
        <tr>
            <td><strong>${s.ticariad}</strong></td>
            <td>#${s.partiid} • ${s.partino}</td>
            <td>${skt}</td>
            <td>${s.miktar}</td>
            <td>${s.rezervemiktar}</td>
            <td><span class="badge ${rozetSinifi}">${kullanilabilir}</span></td>
            <td>${kritik}</td>
        </tr>`;
    }).join("");
}

async function stokAktar(e) {
    e.preventDefault();
    const hedefOtomatId = parseInt(document.getElementById("aktarimOtomatId").value);
    const partiDegeri = document.getElementById("aktarimPartiId").value;
    if (!partiDegeri) {
        bildirimGoster("Aktarılacak geçerli bir parti seçin.", false);
        return;
    }

    const veri = {
        otomatID: hedefOtomatId,
        partiID: parseInt(partiDegeri),
        adet: parseInt(document.getElementById("aktarimAdet").value)
    };

    const res = await fetch(`${API_URL}/OtomatStok/stok-aktar`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(veri)
    });
    const sonuc = await res.json();
    bildirimGoster(sonuc.mesaj || sonuc.hata, res.ok);

    if (res.ok) {
        const secim = document.getElementById("stokOtomatSecimi");
        if (secim) secim.value = String(hedefOtomatId);
        await otomatStoklariniYukle();
        await eczanePartileriniYukle();
        await stokVeSktUyarilariniYukle();
    }
}

async function stokVeSktUyarilariniYukle() {
    const kritikTbody = document.getElementById("kritikStokTablosu");
    const sktTbody = document.getElementById("sktYaklasanTablosu");
    if (!kritikTbody || !sktTbody) return;

    const res = await fetch(`${API_URL}/OtomatStok/uyarilar`);
    if (!res.ok) return;

    const data = await res.json();
    const kritikListesi = data.kritikStoklar || data.kritikstoklar || [];
    const sktListesi = data.sktYaklasanlar || data.sktyaklasanlar || [];

    if (!Array.isArray(kritikListesi) || kritikListesi.length === 0) {
        kritikTbody.innerHTML = `<tr><td colspan="5" class="text-muted text-center">Kritik stok seviyesinde ilaç yok.</td></tr>`;
    } else {
        kritikTbody.innerHTML = kritikListesi.map(k => `
            <tr>
                <td>#${k.otomatid}</td>
                <td><strong>${k.ticariad}</strong></td>
                <td>${k.partino}</td>
                <td><span class="badge bg-danger">${k.kalankullanilabilir}</span></td>
                <td>${k.kritikseviye}</td>
            </tr>`).join("");
    }

    if (!Array.isArray(sktListesi) || sktListesi.length === 0) {
        sktTbody.innerHTML = `<tr><td colspan="3" class="text-muted text-center">30 gün içinde SKT dolacak parti yok.</td></tr>`;
    } else {
        sktTbody.innerHTML = sktListesi.map(s => `
            <tr>
                <td><strong>${s.ticariad}</strong></td>
                <td>#${s.partiid} • ${s.partino}</td>
                <td>${new Date(s.sonkullanmatarihi).toLocaleDateString("tr-TR")}</td>
            </tr>`).join("");
    }
}

async function otomatDurumLoglariniYukle() {
    const tbody = document.getElementById("otomatLogTablosu");
    if (!tbody) return;

    const res = await fetch(`${API_URL}/OtomatStok/durum-loglari`);
    if (!res.ok) return;

    const loglar = await res.json();
    if (!Array.isArray(loglar) || loglar.length === 0) {
        tbody.innerHTML = `<tr><td colspan="5" class="text-muted text-center">Henüz durum geçmişi kaydı bulunmuyor.</td></tr>`;
        return;
    }

    tbody.innerHTML = loglar.map(l => {
        const tarih = l.olusturmatarihi
            ? new Date(l.olusturmatarihi).toLocaleString("tr-TR")
            : "-";
        return `
        <tr>
            <td>${tarih}</td>
            <td>#${l.otomatid} - ${l.eczaneadi}</td>
            <td>${otomatDurumRozeti(l.eskidurum)}</td>
            <td>${otomatDurumRozeti(l.yenidurum)}</td>
            <td>${l.sebep || "-"}</td>
        </tr>`;
    }).join("");
}

async function sicaklikGonder(e) {
    e.preventDefault();
    const veri = {
        otomatID: parseInt(document.getElementById("sicaklikOtomatId").value),
        sicaklik: parseFloat(document.getElementById("sicaklikDegeri").value)
    };
    const res = await fetch(`${API_URL}/OtomatStok/sicaklik-ekle`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(veri)
    });
    const sonuc = await res.json();
    bildirimGoster(sonuc.mesaj || sonuc.hata, res.ok);
    await otomatlariYukle();
    await otomatDurumLoglariniYukle();
}

async function receteSorgula(e) {
    if (e) e.preventDefault();
    const no = document.getElementById("sorguReceteNo").value.trim();
    const sonucAlani = document.getElementById("receteSorguSonucu");
    if (!no || !sonucAlani) return;

    const res = await fetch(`${API_URL}/Recete/sorgula/${encodeURIComponent(no)}`);
    const data = await res.json();

    if (!res.ok) {
        sonucAlani.innerHTML = `<div class="alert alert-danger mb-0">${data.hata || "Reçete bulunamadı."}</div>`;
        return;
    }

    const b = data.baslik;
    const kalemler = data.kalemler || [];
    const gecerlilik = b.gecerliliktarihi ? new Date(b.gecerliliktarihi).toLocaleDateString("tr-TR") : "-";

    const kalemSatirlari = kalemler.map(k => {
        const teslimMi = Boolean(k.teslimedildi);
        const formEtiketi = k.formadi ? ` <span class="text-muted">(${k.formadi})</span>` : "";
        return `
            <tr>
                <td><strong>${k.ticariad}</strong>${formEtiketi}</td>
                <td>${k.doz} • ${k.siklik}</td>
                <td>${k.adet} Kutu</td>
                <td>${teslimMi
                ? '<span class="badge bg-success">Teslim Edildi</span>'
                : '<span class="badge bg-warning text-dark">Bekliyor</span>'}</td>
                <td class="text-end">
                    ${teslimMi
                ? '<span class="text-muted">-</span>'
                : `<button type="button" class="btn btn-sm btn-success" onclick="receteKalemTeslimEt(${k.recetekalemid})">Teslim Et</button>`}
                </td>
            </tr>`;
    }).join("");

    sonucAlani.innerHTML = `
        <div class="border rounded p-3 bg-light mb-3">
            <div class="row g-2">
                <div class="col-md-3"><strong>Reçete No:</strong> <span class="badge bg-primary">${b.ereceteno}</span></div>
                <div class="col-md-3"><strong>Hasta:</strong> ${b.hastaadsoyad} (#${b.hastaid})</div>
                <div class="col-md-3"><strong>Hekim:</strong> ${b.doktoradsoyad}</div>
                <div class="col-md-3"><strong>Geçerlilik:</strong> ${gecerlilik}</div>
            </div>
        </div>
        <div class="table-responsive">
            <table class="table table-sm table-hover align-middle mb-0">
                <thead>
                    <tr>
                        <th>İlaç</th>
                        <th>Doz / Sıklık</th>
                        <th>Adet</th>
                        <th>Durum</th>
                        <th class="text-end">İşlem</th>
                    </tr>
                </thead>
                <tbody>${kalemSatirlari || `<tr><td colspan="5" class="text-muted text-center">Reçete kalemi yok.</td></tr>`}</tbody>
            </table>
        </div>`;
}

async function receteKalemTeslimEt(receteKalemId) {
    const otomatId = parseInt(document.getElementById("teslimOtomatSecimi").value);
    const res = await fetch(`${API_URL}/Recete/teslim-et`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ receteKalemID: receteKalemId, otomatID: otomatId })
    });
    const sonuc = await res.json();
    bildirimGoster(sonuc.mesaj || sonuc.hata, res.ok);

    if (res.ok) {
        await receteSorgula(null);
        await otomatlariYukle();
        await otomatStoklariniYukle();
        await eczanePartileriniYukle();
        await stokVeSktUyarilariniYukle();
        await otomatDurumLoglariniYukle();
    }
}
