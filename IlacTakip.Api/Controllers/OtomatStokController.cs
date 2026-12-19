using System.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc;

namespace IlacTakip.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OtomatStokController : ControllerBase
    {
        private readonly IDbConnection _db;

        public OtomatStokController(IDbConnection db)
        {
            _db = db;
        }

        // 1. TUM ECZANE VE OTOMATLARI LISTELE (Harita ve durum bilgisi icin)
        [HttpGet("otomatlar")]
        public async Task<IActionResult> OtomatlariGetir()
        {
            try
            {
                var sql = @"
                    SELECT o.OtomatID, o.OtomatEnlem, o.OtomatBoylam,
                           od.OtomatDurumAdi,
                           e.EczaneID, e.EczaneAdi, e.Telefon AS EczaneTelefon
                    FROM Otomatlar o
                    JOIN OtomatDurumlari od ON od.OtomatDurumID = o.OtomatDurumID
                    JOIN Eczaneler e ON e.EczaneID = o.EczaneID
                    ORDER BY o.OtomatID;";

                var otomatlar = await _db.QueryAsync(sql);
                return Ok(otomatlar);
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 1.1. OTOMAT DURUM GECMISI (LOG KAYITLARI)
        [HttpGet("durum-loglari")]
        public async Task<IActionResult> DurumLoglariniGetir([FromQuery] int? otomatId = null)
        {
            try
            {
                var sql = @"
                    SELECT l.LogID, l.OtomatID, e.EczaneAdi,
                           l.EskiDurum, l.YeniDurum, l.Sebep, l.OlusturmaTarihi
                    FROM OtomatDurumLoglari l
                    JOIN Otomatlar o ON o.OtomatID = l.OtomatID
                    JOIN Eczaneler e ON e.EczaneID = o.EczaneID
                    WHERE (@OtomatID IS NULL OR l.OtomatID = @OtomatID)
                    ORDER BY l.LogID DESC
                    LIMIT 50;";

                var loglar = await _db.QueryAsync(sql, new { OtomatID = otomatId });
                return Ok(loglar);
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 2. BELIRLI BIR OTOMATIN STOKLARINI GETIR
        [HttpGet("otomat/{otomatId}/stoklar")]
        public async Task<IActionResult> OtomatStoklariniGetir(int otomatId)
        {
            try
            {
                var sql = @"
                    SELECT os.OtomatID, p.PartiID, p.PartiNo, p.SonKullanmaTarihi,
                           i.IlacID, i.TicariAd,
                           os.Miktar, os.RezerveMiktar,
                           (os.Miktar - os.RezerveMiktar) AS KullanilabilirMiktar,
                           os.KritikSeviye
                    FROM OtomatStoklari os
                    JOIN Partiler p ON p.PartiID = os.PartiID
                    JOIN Ilaclar i ON i.IlacID = p.IlacID
                    WHERE os.OtomatID = @OtomatID
                    ORDER BY i.TicariAd, p.SonKullanmaTarihi;";

                var stoklar = await _db.QueryAsync(sql, new { OtomatID = otomatId });
                return Ok(stoklar);
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 3. ECZANEDEN OTOMATA STOK AKTAR (sp_OtomataStokAktar)
        [HttpPost("stok-aktar")]
        public async Task<IActionResult> OtomataStokAktar([FromBody] StokAktarIstegi istek)
        {
            try
            {
                await _db.ExecuteAsync(
                    "CALL sp_OtomataStokAktar(@p_OtomatID, @p_PartiID, @p_Adet);",
                    new
                    {
                        p_OtomatID = istek.OtomatID,
                        p_PartiID = istek.PartiID,
                        p_Adet = istek.Adet
                    });

                return Ok(new { mesaj = "Eczaneden otomata stok aktarimi tamamlandi." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 4. SICAKLIK KAYDI EKLE (2-8 derece disi ise trg_SogukZincir otomati SERVIS_DISI yapar)
        [HttpPost("sicaklik-ekle")]
        public async Task<IActionResult> SicaklikKaydiEkle([FromBody] SicaklikIstegi istek)
        {
            try
            {
                await _db.ExecuteAsync(
                    "INSERT INTO SicaklikKayitlari (OtomatID, Sicaklik) VALUES (@OtomatID, @Sicaklik);",
                    new { istek.OtomatID, istek.Sicaklik });

                bool kritik = istek.Sicaklik < 2 || istek.Sicaklik > 8;
                return Ok(new
                {
                    mesaj = kritik
                        ? "Sicaklik 2-8 derece disinda! Otomat otomatik olarak SERVIS_DISI yapildi."
                        : "Sicaklik kaydi eklendi, deger normal aralikta."
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 5. KRITIK STOKLAR VE 30 GUN ICINDE SKT DOLACAK PARTILER (Eczaci Raporu)
        [HttpGet("uyarilar")]
        public async Task<IActionResult> StokVeSktUyarilari()
        {
            try
            {
                var kritikStoklar = await _db.QueryAsync(@"
                    SELECT os.OtomatID, i.TicariAd, p.PartiNo,
                           (os.Miktar - os.RezerveMiktar) AS KalanKullanilabilir,
                           os.KritikSeviye
                    FROM OtomatStoklari os
                    JOIN Partiler p ON p.PartiID = os.PartiID
                    JOIN Ilaclar i ON i.IlacID = p.IlacID
                    WHERE (os.Miktar - os.RezerveMiktar) <= os.KritikSeviye;");

                var sktYaklasanlar = await _db.QueryAsync(@"
                    SELECT i.TicariAd, p.PartiID, p.PartiNo, p.SonKullanmaTarihi
                    FROM Partiler p
                    JOIN Ilaclar i ON i.IlacID = p.IlacID
                    WHERE p.SonKullanmaTarihi BETWEEN CURRENT_DATE AND (CURRENT_DATE + 30)
                    ORDER BY p.SonKullanmaTarihi;");

                return Ok(new { kritikStoklar, sktYaklasanlar });
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 6. ECZANE DEPOSUNDAKI AKTARILABILIR PARTILERI LISTELE
        [HttpGet("eczane-partiler")]
        public async Task<IActionResult> EczanePartileriniGetir([FromQuery] int? eczaneId = null)
        {
            try
            {
                var sql = @"
                    SELECT es.EczaneID, es.PartiID, p.PartiNo, p.SonKullanmaTarihi,
                           i.TicariAd, es.Miktar AS DepoMiktar
                    FROM EczaneStoklari es
                    JOIN Partiler p ON p.PartiID = es.PartiID
                    JOIN Ilaclar i ON i.IlacID = p.IlacID
                    WHERE es.Miktar > 0
                      AND (@EczaneID IS NULL OR es.EczaneID = @EczaneID)
                    ORDER BY i.TicariAd, p.SonKullanmaTarihi, p.PartiID;";

                var partiler = await _db.QueryAsync(sql, new { EczaneID = eczaneId });
                return Ok(partiler);
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

    }

    public class StokAktarIstegi
    {
        public int OtomatID { get; set; }
        public int PartiID { get; set; }
        public int Adet { get; set; }
    }

    public class SicaklikIstegi
    {
        public int OtomatID { get; set; }
        public decimal Sicaklik { get; set; }
    }
}
