using System.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc;

namespace IlacTakip.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReceteController : ControllerBase
    {
        private readonly IDbConnection _db;

        public ReceteController(IDbConnection db)
        {
            _db = db;
        }

        // SIRADAKI RECETE NUMARASINI URET (Ornek: RX202601 -> RX202602)
        private async Task<string> SiradakiReceteNoUretAsync(IDbTransaction? islem = null)
        {
            string yilPrefix = $"RX{DateTime.Now.Year}";
            var mevcutNo = await _db.ExecuteScalarAsync<string>(@"
                SELECT EReceteNo
                FROM Receteler
                WHERE EReceteNo ~ ('^' || @Prefix || '[0-9]+$')
                ORDER BY CAST(SUBSTRING(EReceteNo FROM (LENGTH(@Prefix) + 1)) AS INTEGER) DESC
                LIMIT 1;",
                new { Prefix = yilPrefix }, islem);

            int sonrakiSira = 1;
            if (!string.IsNullOrWhiteSpace(mevcutNo))
            {
                string sayiKismi = mevcutNo[yilPrefix.Length..];
                if (int.TryParse(sayiKismi, out int sonSayi))
                    sonrakiSira = sonSayi + 1;
            }

            return $"{yilPrefix}{sonrakiSira:D2}";
        }

        // 0. FRONTEND ICIN SIRADAKI RECETE NO GETIR
        [HttpGet("siradaki-no")]
        public async Task<IActionResult> SiradakiReceteNoGetir()
        {
            try
            {
                string yeniNo = await SiradakiReceteNoUretAsync();
                return Ok(new { eReceteNo = yeniNo });
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 1. DOKTORUN HASTALARI VE SON 30 GUNLUK UYUM ORANLARI
        [HttpGet("doktor/{doktorId}/hastalar")]
        public async Task<IActionResult> DoktorHastalariniGetir(int doktorId)
        {
            try
            {
                var sql = @"
                    SELECT dh.HastaID, k.Ad, k.Soyad, dh.BaslangicTarihi,
                           COALESCE(fn_UyumOrani(dh.HastaID, CURRENT_DATE - 30, CURRENT_DATE), 0) AS UyumYuzdesi
                    FROM DoktorHasta dh
                    JOIN Kullanicilar k ON k.KullaniciID = dh.HastaID
                    WHERE dh.DoktorID = @DoktorID 
                      AND dh.AktifMi = true 
                      AND dh.ErisimOnayi = true
                    ORDER BY k.Ad, k.Soyad;";

                var hastalar = await _db.QueryAsync(sql, new { DoktorID = doktorId });
                return Ok(hastalar);
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 1.1. DOKTORUN OLUSTURDUGU RECETELERI LISTELE
        [HttpGet("doktor/{doktorId}/receteler")]
        public async Task<IActionResult> DoktorReceteleriniGetir(int doktorId)
        {
            try
            {
                var sql = @"
                    SELECT r.ReceteID, r.EReceteNo, r.HastaID,
                           k.Ad || ' ' || k.Soyad AS HastaAdSoyad,
                           i.TicariAd, rk.Doz, rk.Adet, rk.Siklik,
                           r.GecerlilikTarihi, r.OlusturmaTarihi
                    FROM Receteler r
                    JOIN Kullanicilar k ON k.KullaniciID = r.HastaID
                    JOIN ReceteKalemleri rk ON rk.ReceteID = r.ReceteID
                    JOIN Ilaclar i ON i.IlacID = rk.IlacID
                    WHERE r.DoktorID = @DoktorID
                    ORDER BY r.ReceteID DESC;";

                var liste = await _db.QueryAsync(sql, new { DoktorID = doktorId });
                return Ok(liste);
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 2. YENI RECETE OLUSTUR (Doktor -> Hasta)
        [HttpPost("olustur")]
        public async Task<IActionResult> ReceteOlustur([FromBody] ReceteOlusturIstegi istek)
        {
            if (_db.State != ConnectionState.Open)
                _db.Open();

            using var islem = _db.BeginTransaction();
            try
            {
                string receteNo = string.IsNullOrWhiteSpace(istek.EReceteNo)
                    ? await SiradakiReceteNoUretAsync(islem)
                    : istek.EReceteNo.Trim();

                var pRecete = new DynamicParameters();
                pRecete.Add("EReceteNo", receteNo);
                pRecete.Add("DoktorID", istek.DoktorID);
                pRecete.Add("HastaID", istek.HastaID);
                pRecete.Add("GecerlilikTarihi", istek.GecerlilikTarihi.Date, DbType.Date);

                var receteSql = @"
                    INSERT INTO Receteler (EReceteNo, DoktorID, HastaID, GecerlilikTarihi)
                    VALUES (@EReceteNo, @DoktorID, @HastaID, @GecerlilikTarihi)
                    RETURNING ReceteID;";

                int receteId = await _db.ExecuteScalarAsync<int>(receteSql, pRecete, islem);

                var kalemSql = @"
                    INSERT INTO ReceteKalemleri (ReceteID, IlacID, Doz, Adet, Siklik)
                    VALUES (@ReceteID, @IlacID, @Doz, @Adet, @Siklik);";

                foreach (var kalem in istek.Kalemler)
                {
                    await _db.ExecuteAsync(kalemSql, new
                    {
                        ReceteID = receteId,
                        kalem.IlacID,
                        kalem.Doz,
                        kalem.Adet,
                        kalem.Siklik
                    }, islem);
                }

                islem.Commit();
                return Ok(new { mesaj = "Recete basariyla olusturuldu.", receteId, eReceteNo = receteNo });
            }
            catch (Exception ex)
            {
                islem.Rollback();
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 3. HASTANIN RECETELERINI VE KALEMLERINI GETIR
        [HttpGet("hasta/{hastaId}")]
        public async Task<IActionResult> HastaReceteleriniGetir(int hastaId)
        {
            try
            {
                var sql = @"
                    SELECT r.ReceteID, r.EReceteNo, r.GecerlilikTarihi, r.OlusturmaTarihi,
                           k.Ad AS DoktorAd, k.Soyad AS DoktorSoyad,
                           rk.ReceteKalemID, rk.IlacID, i.TicariAd, rk.Doz, rk.Adet, rk.Siklik
                    FROM Receteler r
                    JOIN Kullanicilar k ON k.KullaniciID = r.DoktorID
                    LEFT JOIN ReceteKalemleri rk ON rk.ReceteID = r.ReceteID
                    LEFT JOIN Ilaclar i ON i.IlacID = rk.IlacID
                    WHERE r.HastaID = @HastaID
                    ORDER BY r.OlusturmaTarihi DESC;";

                var receteler = await _db.QueryAsync(sql, new { HastaID = hastaId });
                return Ok(receteler);
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 4. HASTANIN ETKILESIM UYARILARINI GETIR (Ilac-Ilac ve Ilac-Besin)
        [HttpGet("etkilesim-uyarilari/{hastaId}")]
        public async Task<IActionResult> EtkilesimUyarilariniGetir(int hastaId)
        {
            try
            {
                var sql = @"
                    SELECT eu.UyariID, eu.Durum, eu.RiskSkoru, eu.OlusturmaTarihi,
                           i.TicariAd AS IlacAdi,
                           rs.RiskSeviyeAdi,
                           iek.Aciklama AS IlacEtkilesimAciklamasi,
                           bek.BesinAdi,
                           bek.Aciklama AS BesinEtkilesimAciklamasi
                    FROM EtkilesimUyarilari eu
                    JOIN KullaniciIlaclari ki ON ki.KullaniciIlacID = eu.KullaniciIlacID
                    JOIN Ilaclar i ON i.IlacID = ki.IlacID
                    LEFT JOIN IlacEtkilesimKurallari iek ON iek.KuralID = eu.KuralID
                    LEFT JOIN RiskSeviyeleri rs ON rs.RiskSeviyeID = iek.RiskSeviyeID
                    LEFT JOIN BesinEtkilesimKurallari bek ON bek.BesinKuralID = eu.BesinKuralID
                    WHERE eu.HastaID = @HastaID
                    ORDER BY eu.OlusturmaTarihi DESC;";

                var uyarilar = await _db.QueryAsync(sql, new { HastaID = hastaId });
                return Ok(uyarilar);
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 5. ETKILESIM UYARISI DURUMUNU GUNCELLE ('Goruldu' veya 'Kapatildi')
        [HttpPut("etkilesim-uyarisi/{uyariId}")]
        public async Task<IActionResult> UyariDurumuGuncelle(long uyariId, [FromQuery] string durum = "Goruldu")
        {
            try
            {
                await _db.ExecuteAsync(
                    "UPDATE EtkilesimUyarilari SET Durum = @Durum WHERE UyariID = @UyariID;",
                    new { Durum = durum, UyariID = uyariId });

                return Ok(new { mesaj = "Uyari durumu guncellendi." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 6. E-RECETE NO ILE RECETE VE KALEMLERINI SORGULA (Eczaci Paneli)
        [HttpGet("sorgula/{eReceteNo}")]
        public async Task<IActionResult> ReceteSorgula(string eReceteNo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(eReceteNo))
                    return BadRequest(new { hata = "E-Recete numarasi zorunludur." });

                var baslikSql = @"
                    SELECT r.ReceteID, r.EReceteNo, r.GecerlilikTarihi,
                           r.HastaID,
                           (kh.Ad || ' ' || kh.Soyad) AS HastaAdSoyad,
                           r.DoktorID,
                           (kd.Ad || ' ' || kd.Soyad) AS DoktorAdSoyad
                    FROM Receteler r
                    JOIN Kullanicilar kh ON kh.KullaniciID = r.HastaID
                    JOIN Kullanicilar kd ON kd.KullaniciID = r.DoktorID
                    WHERE UPPER(TRIM(r.EReceteNo)) = UPPER(TRIM(@EReceteNo))
                    LIMIT 1;";

                var baslik = await _db.QueryFirstOrDefaultAsync(baslikSql, new { EReceteNo = eReceteNo });
                if (baslik == null)
                    return NotFound(new { hata = "Bu numaraya ait e-recete bulunamadi." });

                int receteId = (int)baslik.receteid;

                var kalemlerSql = @"
                    SELECT rk.ReceteKalemID, rk.IlacID, i.TicariAd,
                           rk.Doz, rk.Adet, rk.Siklik,
                           COALESCE(rk.TeslimEdildi, FALSE) AS TeslimEdildi
                    FROM ReceteKalemleri rk
                    JOIN Ilaclar i ON i.IlacID = rk.IlacID
                    WHERE rk.ReceteID = @ReceteID
                    ORDER BY rk.ReceteKalemID;";

                var kalemler = await _db.QueryAsync(kalemlerSql, new { ReceteID = receteId });

                return Ok(new { baslik, kalemler });
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }


        // 7. E-RECETE KALEMINI OTOMATTAN TESLIM ET (Eczaci Paneli)
        [HttpPost("teslim-et")]
        public async Task<IActionResult> ReceteTeslimEt([FromBody] ReceteTeslimIstegi istek)
        {
            if (_db.State != ConnectionState.Open)
                _db.Open();

            using var islem = _db.BeginTransaction();
            try
            {
                var kalem = await _db.QueryFirstOrDefaultAsync(@"
                    SELECT rk.ReceteKalemID, rk.ReceteID, rk.IlacID, rk.Adet,
                           COALESCE(rk.TeslimEdildi, FALSE) AS TeslimEdildi,
                           r.GecerlilikTarihi,
                           i.TicariAd
                    FROM ReceteKalemleri rk
                    JOIN Receteler r ON r.ReceteID = rk.ReceteID
                    JOIN Ilaclar i ON i.IlacID = rk.IlacID
                    WHERE rk.ReceteKalemID = @ReceteKalemID;",
                    new { istek.ReceteKalemID }, islem);

                if (kalem == null)
                {
                    islem.Rollback();
                    return NotFound(new { hata = "Recete kalemi bulunamadi." });
                }

                if ((bool)kalem.teslimedildi)
                {
                    islem.Rollback();
                    return BadRequest(new { hata = "Bu recete kalemi zaten teslim edilmis." });
                }

                if (kalem.gecerliliktarihi != null)
                {
                    DateTime gecerlilikTarihi = kalem.gecerliliktarihi switch
                    {
                        DateOnly d => d.ToDateTime(TimeOnly.MinValue),
                        DateTime dt => dt.Date,
                        _ => Convert.ToDateTime(kalem.gecerliliktarihi).Date
                    };

                    if (gecerlilikTarihi.Date < DateTime.Today)
                    {
                        islem.Rollback();
                        return BadRequest(new { hata = "Recetenin gecerlilik suresi dolmus." });
                    }
                }


                var otomat = await _db.QueryFirstOrDefaultAsync(@"
                    SELECT o.OtomatID, od.OtomatDurumAdi
                    FROM Otomatlar o
                    JOIN OtomatDurumlari od ON od.OtomatDurumID = o.OtomatDurumID
                    WHERE o.OtomatID = @OtomatID;",
                    new { istek.OtomatID }, islem);

                if (otomat == null)
                {
                    islem.Rollback();
                    return NotFound(new { hata = "Secilen otomat bulunamadi." });
                }

                string durumAdi = ((string)otomat.otomatdurumadi ?? "").ToUpperInvariant();
                if (durumAdi == "SERVIS_DISI" || durumAdi == "BAKIMDA")
                {
                    islem.Rollback();
                    return BadRequest(new { hata = $"Otomat su an '{otomat.otomatdurumadi}' durumunda, teslim yapilamaz." });
                }

                int gerekenAdet = (int)kalem.adet;
                int ilacId = (int)kalem.ilacid;

                var stokSatiri = await _db.QueryFirstOrDefaultAsync(@"
                    SELECT os.OtomatID, os.PartiID, os.Miktar, os.RezerveMiktar,
                           (os.Miktar - os.RezerveMiktar) AS KullanilabilirMiktar
                    FROM OtomatStoklari os
                    JOIN Partiler p ON p.PartiID = os.PartiID
                    WHERE os.OtomatID = @OtomatID
                      AND p.IlacID = @IlacID
                      AND (os.Miktar - os.RezerveMiktar) >= @GerekenAdet
                    ORDER BY p.SonKullanmaTarihi ASC, os.PartiID ASC
                    LIMIT 1;",
                    new { istek.OtomatID, IlacID = ilacId, GerekenAdet = gerekenAdet }, islem);

                if (stokSatiri == null)
                {
                    islem.Rollback();
                    return BadRequest(new { hata = $"Otomat #{istek.OtomatID} icinde '{kalem.ticariad}' icin yeterli kullanilabilir stok bulunmuyor ({gerekenAdet} kutu gerekli)." });
                }

                await _db.ExecuteAsync(@"
                    UPDATE OtomatStoklari
                    SET Miktar = Miktar - @Adet
                    WHERE OtomatID = @OtomatID AND PartiID = @PartiID;",
                    new
                    {
                        Adet = gerekenAdet,
                        OtomatID = istek.OtomatID,
                        PartiID = (int)stokSatiri.partiid
                    }, islem);

                await _db.ExecuteAsync(@"
                    UPDATE ReceteKalemleri
                    SET TeslimEdildi = TRUE
                    WHERE ReceteKalemID = @ReceteKalemID;",
                    new { istek.ReceteKalemID }, islem);

                islem.Commit();
                return Ok(new { mesaj = $"'{kalem.ticariad}' ({gerekenAdet} kutu) Otomat #{istek.OtomatID} uzerinden teslim edildi." });
            }
            catch (Exception ex)
            {
                islem.Rollback();
                return BadRequest(new { hata = ex.Message });
            }
        }
    }

    public class ReceteOlusturIstegi
    {
        public string EReceteNo { get; set; } = "";
        public int DoktorID { get; set; }
        public int HastaID { get; set; }
        public DateTime GecerlilikTarihi { get; set; }
        public List<ReceteKalemIstegi> Kalemler { get; set; } = new();
    }

    public class ReceteKalemIstegi
    {
        public int IlacID { get; set; }
        public string Doz { get; set; } = "";
        public int Adet { get; set; }
        public string Siklik { get; set; } = "";
    }

    public class ReceteTeslimIstegi
    {
        public int ReceteKalemID { get; set; }
        public int OtomatID { get; set; }
    }
}
