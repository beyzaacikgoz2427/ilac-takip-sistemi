using System.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc;

namespace IlacTakip.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IlacController : ControllerBase
    {
        private readonly IDbConnection _db;

        public IlacController(IDbConnection db)
        {
            _db = db;
        }

        // 1. TUM ILACLARI LISTELE (Formu, recete rengi ve etken maddeleriyle)
        [HttpGet("liste")]
        public async Task<IActionResult> IlaclariGetir()
        {
            try
            {
                var sql = @"
                    SELECT i.IlacID, i.TicariAd, f.FormAdi, r.RenkAdi, r.OtomattanVerilebilir,
                           i.MinSicaklik, i.MaxSicaklik
                    FROM Ilaclar i
                    JOIN IlacFormlari f ON f.FormID = i.FormID
                    JOIN ReceteRenkleri r ON r.RenkID = i.RenkID
                    ORDER BY i.TicariAd;";

                var ilaclar = await _db.QueryAsync(sql);
                return Ok(ilaclar);
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 2. BIR ILACIN ETKEN MADDELERINI GETIR
        [HttpGet("{ilacId}/etken-maddeler")]
        public async Task<IActionResult> EtkenMaddeleriGetir(int ilacId)
        {
            try
            {
                var sql = @"
                    SELECT e.EtkenMaddeID, e.EtkenMaddeAdi
                    FROM IlacEtkenMaddeleri iem
                    JOIN EtkenMaddeler e ON e.EtkenMaddeID = iem.EtkenMaddeID
                    WHERE iem.IlacID = @IlacID;";

                var maddeler = await _db.QueryAsync(sql, new { IlacID = ilacId });
                return Ok(maddeler);
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 3. SISTEMDEKI TUM ALERJENLERI LISTELE
        [HttpGet("alerjenler")]
        public async Task<IActionResult> AlerjenleriGetir()
        {
            try
            {
                var alerjenler = await _db.QueryAsync("SELECT AlerjenID, AlerjenAdi FROM Alerjenler ORDER BY AlerjenAdi;");
                return Ok(alerjenler);
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 4. HASTANIN ALERJILERINI GETIR
        [HttpGet("hasta-alerjileri/{hastaId}")]
        public async Task<IActionResult> HastaAlerjileriGetir(int hastaId)
        {
            try
            {
                var sql = @"
                    SELECT a.AlerjenID, a.AlerjenAdi
                    FROM HastaAlerjileri ha
                    JOIN Alerjenler a ON a.AlerjenID = ha.AlerjenID
                    WHERE ha.HastaID = @HastaID;";

                var liste = await _db.QueryAsync(sql, new { HastaID = hastaId });
                return Ok(liste);
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 5. HASTAYA ALERJI EKLE
        [HttpPost("hasta-alerji-ekle")]
        public async Task<IActionResult> HastaAlerjiEkle([FromBody] HastaAlerjiIstegi istek)
        {
            try
            {
                var sql = @"
                    INSERT INTO HastaAlerjileri (HastaID, AlerjenID)
                    VALUES (@HastaID, @AlerjenID)
                    ON CONFLICT DO NOTHING;";

                await _db.ExecuteAsync(sql, new { istek.HastaID, istek.AlerjenID });
                return Ok(new { mesaj = "Alerji kaydi eklendi." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }
    }

    public class HastaAlerjiIstegi
    {
        public int HastaID { get; set; }
        public int AlerjenID { get; set; }
    }
}
