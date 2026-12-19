using System.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc;

namespace IlacTakip.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SistemController : ControllerBase
    {
        private readonly IDbConnection _db;

        public SistemController(IDbConnection db)
        {
            _db = db;
        }

        // 1. KULLANICININ BILDIRIMLERINI LISTELE (BildirimLoglari)
        [HttpGet("bildirimler/{kullaniciId}")]
        public async Task<IActionResult> BildirimleriGetir(int kullaniciId)
        {
            try
            {
                var sql = @"
                    SELECT BildirimID, Baslik, Mesaj, Durum, GonderimZamani, OkunmaZamani
                    FROM BildirimLoglari
                    WHERE KullaniciID = @KullaniciID
                    ORDER BY GonderimZamani DESC;";

                var bildirimler = await _db.QueryAsync(sql, new { KullaniciID = kullaniciId });
                return Ok(bildirimler);
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 2. BILDIRIMI OKUNDU ISARETLE
        [HttpPut("bildirim-okundu/{bildirimId}")]
        public async Task<IActionResult> BildirimOkundu(long bildirimId)
        {
            try
            {
                await _db.ExecuteAsync(
                    "UPDATE BildirimLoglari SET Durum = 'Okundu', OkunmaZamani = NOW() WHERE BildirimID = @Id;",
                    new { Id = bildirimId });

                return Ok(new { mesaj = "Bildirim okundu olarak isaretlendi." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 3. DENETIM KAYITLARINI LISTELE (Admin - DenetimKayitlari)
        [HttpGet("denetim-kayitlari")]
        public async Task<IActionResult> DenetimKayitlariniGetir([FromQuery] int limit = 50)
        {
            try
            {
                var sql = @"
                    SELECT d.DenetimID, d.TabloAdi, d.IslemTuru, d.KayitAnahtari,
                           d.IslemZamani, k.Ad, k.Soyad
                    FROM DenetimKayitlari d
                    LEFT JOIN Kullanicilar k ON k.KullaniciID = d.KullaniciID
                    ORDER BY d.IslemZamani DESC
                    LIMIT @Limit;";

                var kayitlar = await _db.QueryAsync(sql, new { Limit = limit });
                return Ok(kayitlar);
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }
    }
}
