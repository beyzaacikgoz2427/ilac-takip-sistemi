const API_URL = "https://localhost:7297/api";

function sekmeDegistir(tur) {
    document.getElementById("mesajAlani").classList.add("d-none");
    if (tur === "giris") {
        document.getElementById("girisFormu").classList.remove("d-none");
        document.getElementById("kayitFormu").classList.add("d-none");
        document.getElementById("giris-tab").classList.add("active");
        document.getElementById("kayit-tab").classList.remove("active");
    } else {
        document.getElementById("girisFormu").classList.add("d-none");
        document.getElementById("kayitFormu").classList.remove("d-none");
        document.getElementById("giris-tab").classList.remove("active");
        document.getElementById("kayit-tab").classList.add("active");
    }
}

function mesajGoster(metin, basariliMi) {
    const kutu = document.getElementById("mesajAlani");
    kutu.textContent = metin;
    kutu.className = basariliMi ? "alert alert-success" : "alert alert-danger";
}

async function kayitOl(e) {
    e.preventDefault();
    const veri = {
        rolID: parseInt(document.getElementById("kayitRol").value),
        tcNo: document.getElementById("kayitTc").value,
        ad: document.getElementById("kayitAd").value,
        soyad: document.getElementById("kayitSoyad").value,
        dogumTarihi: document.getElementById("kayitDogum").value,
        eposta: document.getElementById("kayitEposta").value,
        sifre: document.getElementById("kayitSifre").value
    };

    try {
        const yanit = await fetch(`${API_URL}/Kullanici/kayit`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(veri)
        });
        const sonuc = await yanit.json();

        if (!yanit.ok) {
            mesajGoster(sonuc.hata || "Kayıt sırasında hata oluştu.", false);
            return;
        }

        // KVKK acik riza kaydini da otomatik gonder
        await fetch(`${API_URL}/Kullanici/riza-kaydet`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({
                kullaniciID: sonuc.kullaniciId,
                rizaTuruID: 1,
                verildiMi: true
            })
        });

        mesajGoster("Kayıt ve KVKK onayı başarılı! Şimdi giriş yapabilirsiniz.", true);
        sekmeDegistir("giris");
    } catch (err) {
        mesajGoster("API sunucusuna bağlanılamadı. Visual Studio'da API çalışıyor mu?", false);
    }
}

async function girisYap(e) {
    e.preventDefault();
    const veri = {
        eposta: document.getElementById("girisEposta").value,
        sifre: document.getElementById("girisSifre").value
    };

    try {
        const yanit = await fetch(`${API_URL}/Kullanici/giris`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(veri)
        });
        const sonuc = await yanit.json();

        if (!yanit.ok) {
            mesajGoster(sonuc.mesaj || sonuc.hata || "Giriş başarısız.", false);
            return;
        }

        // Token ve kullanici bilgisini tarayici hafizasina kaydet
        localStorage.setItem("token", sonuc.token);
        localStorage.setItem("kullanici", JSON.stringify(sonuc.kullanici));

        window.location.href = "panel.html";
    } catch (err) {
        mesajGoster("API sunucusuna bağlanılamadı.", false);
    }
}
