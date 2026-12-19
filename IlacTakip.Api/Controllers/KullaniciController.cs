using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace IlacTakip.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KullaniciController : ControllerBase
    {
        private readonly IDbConnection _db;
        private readonly IConfiguration _config;

        public KullaniciController(IDbConnection db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        // 1. KULLANICI KAYIT (Hasta, Doktor, Eczaci)
        [HttpPost("kayit")]
        public async Task<IActionResult> KayitOl([FromBody] KayitIstegi istek)
        {
            try
            {
                byte[] tcHash = SHA256.HashData(Encoding.UTF8.GetBytes(istek.TCNo));
                byte[] tcSifreli = Encoding.UTF8.GetBytes(istek.TCNo);
                string sifreHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(istek.Sifre)));

                var sql = @"
                    INSERT INTO Kullanicilar (RolID, TCNoHash, TCNoSifreli, Ad, Soyad, SifreHash, DogumTarihi, Cinsiyet, Telefon, Eposta)
                    VALUES (@RolID, @TCNoHash, @TCNoSifreli, @Ad, @Soyad, @SifreHash, @DogumTarihi, @Cinsiyet, @Telefon, @Eposta)
                    RETURNING KullaniciID;";

                int yeniId = await _db.ExecuteScalarAsync<int>(sql, new
                {
                    istek.RolID,
                    TCNoHash = tcHash,
                    TCNoSifreli = tcSifreli,
                    istek.Ad,
                    istek.Soyad,
                    SifreHash = sifreHash,
                    istek.DogumTarihi,
                    istek.Cinsiyet,
                    istek.Telefon,
                    istek.Eposta
                });

                if (istek.RolID == 1)
                {
                    await _db.ExecuteAsync(
                        "INSERT INTO Hastalar (KullaniciID, KanGrubu, AcilDurumKisisi) VALUES (@Id, @KanGrubu, @AcilDurumKisisi);",
                        new { Id = yeniId, istek.KanGrubu, istek.AcilDurumKisisi });
                }

                return Ok(new { mesaj = "Kayit basarili", kullaniciId = yeniId });
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 2. KULLANICI GIRIS (JWT Token Uretir)
        [HttpPost("giris")]
        public async Task<IActionResult> GirisYap([FromBody] GirisIstegi istek)
        {
            try
            {
                string sifreHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(istek.Sifre)));

                var sql = @"
                    SELECT k.KullaniciID, k.RolID, r.RolAdi, k.Ad, k.Soyad, k.Eposta
                    FROM Kullanicilar k
                    JOIN Roller r ON r.RolID = k.RolID
                    WHERE k.Eposta = @Eposta AND k.SifreHash = @SifreHash;";

                var kullanici = await _db.QueryFirstOrDefaultAsync(sql, new { istek.Eposta, SifreHash = sifreHash });

                if (kullanici == null)
                    return Unauthorized(new { mesaj = "Eposta veya sifre hatali." });

                string token = JwtTokenUret((int)kullanici.kullaniciid, (string)kullanici.eposta, (string)kullanici.roladi);

                return Ok(new
                {
                    mesaj = "Giris basarili",
                    token,
                    kullanici
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 3. KVKK ACIK RIZA KAYDI (RizaKayitlari tablosu)
        [HttpPost("riza-kaydet")]
        public async Task<IActionResult> RizaKaydet([FromBody] RizaIstegi istek)
        {
            try
            {
                var sql = @"
                    INSERT INTO RizaKayitlari (KullaniciID, RizaTuruID, VerildiMi)
                    VALUES (@KullaniciID, @RizaTuruID, @VerildiMi)
                    RETURNING RizaID;";

                long rizaId = await _db.ExecuteScalarAsync<long>(sql, new
                {
                    istek.KullaniciID,
                    istek.RizaTuruID,
                    istek.VerildiMi
                });

                return Ok(new { mesaj = "KVKK riza tercihi kaydedildi.", rizaId });
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // 4. CIHAZ TOKEN KAYDET (sp_CihazTokenKaydet)
        [HttpPost("cihaz-token")]
        public async Task<IActionResult> CihazTokenKaydet([FromBody] CihazTokenIstegi istek)
        {
            try
            {
                await _db.ExecuteAsync(
                    "CALL sp_CihazTokenKaydet(@p_KullaniciID, @p_CihazToken, @p_CihazTuru);",
                    new
                    {
                        p_KullaniciID = istek.KullaniciID,
                        p_CihazToken = istek.CihazToken,
                        p_CihazTuru = istek.CihazTuru
                    });

                return Ok(new { mesaj = "Cihaz token kaydedildi." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // JWT Token Olusturma Yardimci Metodu
        private string JwtTokenUret(int kullaniciId, string eposta, string rolAdi)
        {
            var anahtar = _config["JwtAyarlari:GizliAnahtar"] ?? "IlacTakipBitirmeProjesiCokGizliAnahtar2026!";
            var guvenlikAnahtari = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(anahtar));
            var kimlikBilgileri = new SigningCredentials(guvenlikAnahtari, SecurityAlgorithms.HmacSha256);

            var haklar = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, kullaniciId.ToString()),
                new Claim(ClaimTypes.Email, eposta),
                new Claim(ClaimTypes.Role, rolAdi)
            };

            var token = new JwtSecurityToken(
                issuer: _config["JwtAyarlari:Yayinci"],
                audience: _config["JwtAyarlari:HedefKitle"],
                claims: haklar,
                expires: DateTime.Now.AddDays(7),
                signingCredentials: kimlikBilgileri
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    public class KayitIstegi
    {
        public int RolID { get; set; }
        public string TCNo { get; set; } = "";
        public string Ad { get; set; } = "";
        public string Soyad { get; set; } = "";
        public string Sifre { get; set; } = "";
        public DateTime DogumTarihi { get; set; }
        public string? Cinsiyet { get; set; }
        public string? Telefon { get; set; }
        public string Eposta { get; set; } = "";
        public string? KanGrubu { get; set; }
        public string? AcilDurumKisisi { get; set; }
    }

    public class GirisIstegi
    {
        public string Eposta { get; set; } = "";
        public string Sifre { get; set; } = "";
    }

    public class RizaIstegi
    {
        public int KullaniciID { get; set; }
        public int RizaTuruID { get; set; } // 1: Saglik Verisi Isleme, 2: Veri Paylasimi
        public bool VerildiMi { get; set; }
    }

    public class CihazTokenIstegi
    {
        public int KullaniciID { get; set; }
        public string CihazToken { get; set; } = "";
        public string CihazTuru { get; set; } = "Android";
    }
}
