using System.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc;

namespace IlacTakip.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DozTakipController : ControllerBase
    {
        private readonly IDbConnection _db;

        public DozTakipController(IDbConnection db)
        {
            _db = db;
        }

        // 1. GUNLUK DOZLARI OLUSTUR (sp_GunlukDozOlustur)
        [HttpPost("gunluk-olustur")]
        public async Task<IActionResult> GunlukDozOlustur([FromQuery] DateTime? tarih)
        {
            try
            {
                DateTime hedefTarih = (tarih ?? DateTime.Today).Date;
                var p = new DynamicParameters();
                p.Add("p_Tarih", hedefTarih, DbType.Date);

                await _db.ExecuteAsync("CALL sp_GunlukDozOlustur(@p_Tarih);", p);
                return Ok(new { mesaj = $"{hedefTarih:yyyy-MM-dd} tarihi icin gunluk doz kayitlari olusturuldu." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 2. HASTANIN GUNLUK DOZ LISTESINI GETIR
        [HttpGet("hasta/{hastaId}")]
        public async Task<IActionResult> HastaDozlariniGetir(int hastaId, [FromQuery] DateTime? tarih)
        {
            try
            {
                DateTime secilenTarih = (tarih ?? DateTime.Today).Date;
                var p = new DynamicParameters();
                p.Add("HastaID", hastaId);
                p.Add("Tarih", secilenTarih, DbType.Date);

                var sql = @"
                    SELECT d.DozKayitID, i.TicariAd, ki.Doz, d.PlanlananZaman,
                           dd.DozDurumAdi, d.OnayZamani
                    FROM DozKayitlari d
                    JOIN IlacSaatleri s ON s.IlacSaatID = d.IlacSaatID
                    JOIN KullaniciIlaclari ki ON ki.KullaniciIlacID = s.KullaniciIlacID
                    JOIN Ilaclar i ON i.IlacID = ki.IlacID
                    JOIN DozDurumlari dd ON dd.DozDurumID = d.DozDurumID
                    WHERE ki.HastaID = @HastaID 
                      AND d.SilindiMi = false
                      AND CAST(d.PlanlananZaman AS DATE) = @Tarih
                    ORDER BY d.PlanlananZaman;";

                var dozlar = await _db.QueryAsync(sql, p);
                return Ok(dozlar);
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 3. DOZ AL / ILACI ICTIM (sp_DozAl - Stok duser, puan/seri/rozet gunceller)
        [HttpPost("doz-al/{dozKayitId}")]
        public async Task<IActionResult> DozAl(long dozKayitId)
        {
            try
            {
                await _db.ExecuteAsync("CALL sp_DozAl(@p_DozKayitID);", new { p_DozKayitID = dozKayitId });
                return Ok(new { mesaj = "Doz alindi olarak isaretlendi. Puan ve seri guncellendi." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 4. DOZ ERTELE (Varsayilan 10 dakika ileri atar)
        [HttpPost("doz-ertele/{dozKayitId}")]
        public async Task<IActionResult> DozErtele(long dozKayitId, [FromQuery] int dakika = 10)
        {
            try
            {
                var sql = @"
                    UPDATE DozKayitlari
                    SET DozDurumID = (SELECT DozDurumID FROM DozDurumlari WHERE DozDurumAdi = 'Ertelendi'),
                        PlanlananZaman = PlanlananZaman + (@Dakika || ' minutes')::INTERVAL
                    WHERE DozKayitID = @DozKayitID AND SilindiMi = false;";

                await _db.ExecuteAsync(sql, new { DozKayitID = dozKayitId, Dakika = dakika });
                return Ok(new { mesaj = $"Doz {dakika} dakika ertelendi." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 5. KACIRILAN DOZLARI ISARETLE (sp_KacirilanDozlariIsaretle)
        [HttpPost("kacirilanlari-isaretle")]
        public async Task<IActionResult> KacirilanlariIsaretle()
        {
            try
            {
                await _db.ExecuteAsync("CALL sp_KacirilanDozlariIsaretle();");
                return Ok(new { mesaj = "60 dakikayi gecen dozlar kacirildi yapildi." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 6. HASTA UYUM ORANI, PUAN, SERI VE ROZETLERI (fn_UyumOrani)
        [HttpGet("ozet/{hastaId}")]
        public async Task<IActionResult> HastaOzetGetir(int hastaId, [FromQuery] int gunSayisi = 30)
        {
            try
            {
                DateTime bitis = DateTime.Today;
                DateTime baslangic = bitis.AddDays(-gunSayisi);

                var p = new DynamicParameters();
                p.Add("HastaID", hastaId);
                p.Add("Bas", baslangic, DbType.Date);
                p.Add("Bit", bitis, DbType.Date);

                var uyumOrani = await _db.ExecuteScalarAsync<decimal?>(
                    "SELECT fn_UyumOrani(@HastaID, @Bas, @Bit);", p);

                var istatistik = await _db.QueryFirstOrDefaultAsync(
                    "SELECT Puan, GuncelSeri, EnUzunSeri FROM Hastalar WHERE KullaniciID = @HastaID;",
                    new { HastaID = hastaId });

                var rozetler = await _db.QueryAsync(@"
                    SELECT r.RozetID, r.RozetAdi, r.GerekliSeri, kr.KazanmaTarihi
                    FROM KullaniciRozetleri kr
                    JOIN Rozetler r ON r.RozetID = kr.RozetID
                    WHERE kr.HastaID = @HastaID
                    ORDER BY kr.KazanmaTarihi DESC;",
                    new { HastaID = hastaId });

                return Ok(new
                {
                    sonGunSayisi = gunSayisi,
                    uyumYuzdesi = uyumOrani ?? 0,
                    istatistik,
                    kazanilanRozetler = rozetler
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }
    }
}
