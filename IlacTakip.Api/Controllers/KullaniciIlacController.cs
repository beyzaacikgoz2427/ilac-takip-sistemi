using System.Data;
using Dapper;
using Microsoft.AspNetCore.Mvc;

namespace IlacTakip.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KullaniciIlacController : ControllerBase
    {
        private readonly IDbConnection _db;

        public KullaniciIlacController(IDbConnection db)
        {
            _db = db;
        }

        // 1. HASTANIN AKTIF ILACLARINI GETIR
        [HttpGet("hasta/{hastaId}")]
        [HttpGet("aktif/{hastaId}")]
        public async Task<IActionResult> AktifIlaclariGetir(int hastaId)
        {
            try
            {
                var sql = @"
                    SELECT ki.KullaniciIlacID, ki.HastaID, ki.IlacID, i.TicariAd,
                           ki.Doz, ki.Siklik, ki.BaslangicTarihi, ki.KalanAdet
                    FROM KullaniciIlaclari ki
                    JOIN Ilaclar i ON i.IlacID = ki.IlacID
                    WHERE ki.HastaID = @HastaID AND ki.SilindiMi = false
                    ORDER BY ki.KullaniciIlacID DESC;";

                var ilaclar = await _db.QueryAsync(sql, new { HastaID = hastaId });
                return Ok(ilaclar);
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 2. HASTAYA YENI ILAC EKLE (sp_KullaniciIlacEkle - Alerji ve Etkilesim Kontrollu)
        [HttpPost("ekle")]
        public async Task<IActionResult> KullaniciIlacEkle([FromBody] KullaniciIlacEkleIstegi istek)
        {
            try
            {
                object receteKalemDegeri = (istek.ReceteKalemID.HasValue && istek.ReceteKalemID.Value > 0)
                    ? istek.ReceteKalemID.Value
                    : DBNull.Value;

                var parametreler = new DynamicParameters();
                parametreler.Add("p_HastaID", istek.HastaID);
                parametreler.Add("p_IlacID", istek.IlacID);
                parametreler.Add("p_Doz", istek.Doz);
                parametreler.Add("p_Siklik", istek.Siklik);
                parametreler.Add("p_ReceteKalemID", receteKalemDegeri, DbType.Int32);
                parametreler.Add("p_KalanAdet", istek.KalanAdet);
                parametreler.Add("p_YeniKullaniciIlacID", dbType: DbType.Int32, direction: ParameterDirection.InputOutput, value: DBNull.Value);

                await _db.ExecuteAsync(
                    "CALL sp_KullaniciIlacEkle(@p_HastaID, @p_IlacID, @p_Doz, @p_Siklik, @p_ReceteKalemID, @p_KalanAdet, @p_YeniKullaniciIlacID);",
                    parametreler);

                int yeniKayitId = parametreler.Get<int>("p_YeniKullaniciIlacID");

                return Ok(new
                {
                    mesaj = "Ilac basariyla eklendi. Varsa etkilesim uyarilari olusturuldu.",
                    kullaniciIlacId = yeniKayitId
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 3. ILACA ICME SAATI EKLE (IlacSaatleri tablosu)
        [HttpPost("saat-ekle")]
        public async Task<IActionResult> IlacSaatiEkle([FromBody] IlacSaatEkleIstegi istek)
        {
            try
            {
                if (!TimeSpan.TryParse(istek.Saat, out TimeSpan saatDegeri))
                    return BadRequest(new { hata = "Saat formati HH:mm seklinde olmalidir (Ornek: 09:00)." });

                var sql = @"
                    INSERT INTO IlacSaatleri (KullaniciIlacID, Saat)
                    VALUES (@KullaniciIlacID, @Saat)
                    RETURNING IlacSaatID;";

                int yeniSaatId = await _db.ExecuteScalarAsync<int>(sql, new
                {
                    istek.KullaniciIlacID,
                    Saat = saatDegeri
                });

                return Ok(new { mesaj = "Ilac saati eklendi.", ilacSaatId = yeniSaatId });
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 4. HASTANIN ILACINI SIL / PASIFE CEK (Soft Delete)
        [HttpDelete("sil/{kullaniciIlacId}")]
        public async Task<IActionResult> KullaniciIlacSil(int kullaniciIlacId)
        {
            try
            {
                var sql = @"
                    UPDATE KullaniciIlaclari 
                    SET SilindiMi = true, GuncellemeZamani = NOW() 
                    WHERE KullaniciIlacID = @Id;

                    UPDATE IlacSaatleri 
                    SET SilindiMi = true, GuncellemeZamani = NOW() 
                    WHERE KullaniciIlacID = @Id;

                    UPDATE DozKayitlari
                    SET SilindiMi = true
                    WHERE IlacSaatID IN (SELECT IlacSaatID FROM IlacSaatleri WHERE KullaniciIlacID = @Id);";

                await _db.ExecuteAsync(sql, new { Id = kullaniciIlacId });
                return Ok(new { mesaj = "İlaç ve bağlı doz kayıtları listenizden kaldırıldı." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }
    }

    public class KullaniciIlacEkleIstegi
    {
        public int HastaID { get; set; }
        public int IlacID { get; set; }
        public int? ReceteKalemID { get; set; }
        public string Doz { get; set; } = "";
        public string Siklik { get; set; } = "";
        public int? KalanAdet { get; set; }
    }

    public class IlacSaatEkleIstegi
    {
        public int KullaniciIlacID { get; set; }
        public string Saat { get; set; } = "09:00";
    }
}
