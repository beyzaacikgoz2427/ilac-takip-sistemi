using System.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc;

namespace IlacTakip.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IlacCikisController : ControllerBase
    {
        private readonly IDbConnection _db;

        public IlacCikisController(IDbConnection db)
        {
            _db = db;
        }

        // 1. OTOMATTAN ILAC REZERVE ET (sp_IlacRezerveEt - Tum guvenlik kontrolleri dahil)
        [HttpPost("rezerve-et")]
        public async Task<IActionResult> IlacRezerveEt([FromBody] IlacRezerveIstegi istek)
        {
            try
            {
                var parametreler = new DynamicParameters();
                parametreler.Add("p_HastaID", istek.HastaID);
                parametreler.Add("p_OtomatID", istek.OtomatID);
                parametreler.Add("p_IlacID", istek.IlacID);
                parametreler.Add("p_Adet", istek.Adet);
                parametreler.Add("p_BirimFiyat", istek.BirimFiyat);
                parametreler.Add("p_ReceteID", istek.ReceteID);
                parametreler.Add("p_YeniIlacCikisID", dbType: DbType.Int32, direction: ParameterDirection.InputOutput, value: null);

                await _db.ExecuteAsync(
                    "CALL sp_IlacRezerveEt(@p_HastaID, @p_OtomatID, @p_IlacID, @p_Adet, @p_BirimFiyat, @p_ReceteID, @p_YeniIlacCikisID);",
                    parametreler);

                int cikisId = parametreler.Get<int>("p_YeniIlacCikisID");

                return Ok(new
                {
                    mesaj = "Ilac basariyla rezerve edildi. Odeme bekleniyor.",
                    ilacCikisId = cikisId
                });
            }
            catch (Exception ex)
            {
                // Alerji, yuksek riskli etkilesim, recete suresi veya stok yetersizligi hatalarini dondurur
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 2. ODEME SONUCUNU BILDIR VE CIKISI TAMAMLA (sp_IlacCikisSonuclandir)
        [HttpPost("sonuclandir")]
        public async Task<IActionResult> IlacCikisSonuclandir([FromBody] OdemeSonucIstegi istek)
        {
            try
            {
                await _db.ExecuteAsync(
                    "CALL sp_IlacCikisSonuclandir(@p_IlacCikisID, @p_OdemeBasarili);",
                    new
                    {
                        p_IlacCikisID = istek.IlacCikisID,
                        p_OdemeBasarili = istek.OdemeBasarili
                    });

                return Ok(new
                {
                    mesaj = istek.OdemeBasarili
                        ? "Odeme basarili. Stok dusuldu ve ilac cikisi tamamlandi."
                        : "Odeme basarisiz. Rezervasyon iptal edildi ve stok serbest birakildi."
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 3. HASTANIN GECMIS OTOMAT / ECZANE ALIMLARINI LISTELE
        [HttpGet("gecmis/{hastaId}")]
        public async Task<IActionResult> HastaCikisGecmisi(int hastaId)
        {
            try
            {
                var sql = @"
                    SELECT ic.IlacCikisID, ic.OtomatID, e.EczaneAdi,
                           icd.IslemDurumAdi, od.DurumAdi AS OdemeDurumu,
                           ic.Tutar, ic.OlusturulmaTarihi,
                           i.TicariAd, ick.Adet, ick.BirimFiyat
                    FROM IlacCikislari ic
                    JOIN IlacCikisDurumlari icd ON icd.IlacCikisDurumID = ic.IlacCikisDurumID
                    JOIN OdemeDurumlari od ON od.OdemeDurumID = ic.OdemeDurumID
                    LEFT JOIN Otomatlar o ON o.OtomatID = ic.OtomatID
                    LEFT JOIN Eczaneler e ON e.EczaneID = COALESCE(ic.EczaneID, o.EczaneID)
                    LEFT JOIN IlacCikisKalemleri ick ON ick.IlacCikisID = ic.IlacCikisID
                    LEFT JOIN Partiler p ON p.PartiID = ick.PartiID
                    LEFT JOIN Ilaclar i ON i.IlacID = p.IlacID
                    WHERE ic.HastaID = @HastaID
                    ORDER BY ic.OlusturulmaTarihi DESC;";

                var gecmis = await _db.QueryAsync(sql, new { HastaID = hastaId });
                return Ok(gecmis);
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }
    }

    public class IlacRezerveIstegi
    {
        public int HastaID { get; set; }
        public int OtomatID { get; set; }
        public int IlacID { get; set; }
        public int Adet { get; set; }
        public decimal BirimFiyat { get; set; }
        public int? ReceteID { get; set; }
    }

    public class OdemeSonucIstegi
    {
        public int IlacCikisID { get; set; }
        public bool OdemeBasarili { get; set; }
    }
}
