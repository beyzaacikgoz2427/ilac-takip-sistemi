using System.Data;
using System.Text.Json;
using Dapper;
using Microsoft.AspNetCore.Mvc;

namespace IlacTakip.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VeriSetiController : ControllerBase
    {
        private readonly IDbConnection _db;
        private static readonly HttpClient _http = new HttpClient();

        public VeriSetiController(IDbConnection db)
        {
            _db = db;
        }

        // POST: api/VeriSeti/openfda-yukle?limit=50&skip=0
        [HttpPost("openfda-yukle")]
        public async Task<IActionResult> OpenFdaVeriYukle([FromQuery] int limit = 50, [FromQuery] int skip = 0)
        {
            try
            {
                if (limit < 1 || limit > 100) limit = 50;
                if (skip < 0) skip = 0;

                // Ticari adi, etken maddesi ve etkilesim bilgisi dolu olan gercek FDA kayitlarini cek
                string url = $"https://api.fda.gov/drug/label.json?search=_exists_:openfda.brand_name+AND+_exists_:openfda.substance_name+AND+_exists_:drug_interactions&limit={limit}&skip={skip}";
                var response = await _http.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                    return BadRequest(new { hata = $"openFDA API yanit vermedi: {response.StatusCode}" });

                string jsonStr = await response.Content.ReadAsStringAsync();
                using JsonDocument doc = JsonDocument.Parse(jsonStr);

                if (!doc.RootElement.TryGetProperty("results", out JsonElement results))
                    return BadRequest(new { hata = "openFDA sonuc dizisi bulunamadi." });

                int varsayilanFormId = await _db.ExecuteScalarAsync<int>(
                    "SELECT FormID FROM IlacFormlari WHERE FormAdi = 'Tablet' LIMIT 1;");
                int varsayilanRenkId = await _db.ExecuteScalarAsync<int>(
                    "SELECT RenkID FROM ReceteRenkleri WHERE RenkAdi = 'Beyaz' LIMIT 1;");
                int ortaRiskId = await _db.ExecuteScalarAsync<int>(
                    "SELECT RiskSeviyeID FROM RiskSeviyeleri WHERE RiskSeviyeAdi = 'Orta' LIMIT 1;");

                var tumEtkenMaddeler = (await _db.QueryAsync<(int Id, string Ad)>(
                    "SELECT EtkenMaddeID, EtkenMaddeAdi FROM EtkenMaddeler;")).ToList();

                int eklenenIlacSayisi = 0;
                int eklenenKuralSayisi = 0;

                foreach (JsonElement item in results.EnumerateArray())
                {
                    if (!item.TryGetProperty("openfda", out JsonElement openfda)) continue;
                    if (!openfda.TryGetProperty("brand_name", out JsonElement brandArr) || brandArr.GetArrayLength() == 0) continue;
                    if (!openfda.TryGetProperty("substance_name", out JsonElement subArr) || subArr.GetArrayLength() == 0) continue;

                    string ticariAd = TemizMetin(brandArr[0].GetString(), 145);
                    if (string.IsNullOrWhiteSpace(ticariAd)) continue;

                    // Dozaj formunu eslestir
                    int formId = varsayilanFormId;
                    if (openfda.TryGetProperty("dosage_form", out JsonElement formArr) && formArr.GetArrayLength() > 0)
                    {
                        string f = (formArr[0].GetString() ?? "").ToUpperInvariant();
                        string dbForm = f.Contains("CAPSULE") ? "Kapsul"
                                      : f.Contains("SOLUTION") || f.Contains("SYRUP") || f.Contains("SUSPENSION") ? "Surup"
                                      : f.Contains("INJECTION") ? "Enjeksiyon"
                                      : f.Contains("CREAM") || f.Contains("OINTMENT") || f.Contains("GEL") ? "Merhem"
                                      : "Tablet";

                        int? bulunanForm = await _db.ExecuteScalarAsync<int?>(
                            "SELECT FormID FROM IlacFormlari WHERE FormAdi = @Ad;", new { Ad = dbForm });
                        if (bulunanForm.HasValue) formId = bulunanForm.Value;
                    }

                    // Ilaci ekle
                    int? ilacId = await _db.ExecuteScalarAsync<int?>(
                        "SELECT IlacID FROM Ilaclar WHERE TicariAd = @Ad LIMIT 1;", new { Ad = ticariAd });

                    if (!ilacId.HasValue)
                    {
                        ilacId = await _db.ExecuteScalarAsync<int>(@"
                            INSERT INTO Ilaclar (TicariAd, FormID, RenkID, MinSicaklik, MaxSicaklik)
                            VALUES (@Ad, @FormID, @RenkID, 15.0, 25.0)
                            RETURNING IlacID;",
                            new { Ad = ticariAd, FormID = formId, RenkID = varsayilanRenkId });
                        eklenenIlacSayisi++;
                    }

                    // Etken maddeleri ekle ve ilacla iliskilendir
                    var buIlacinMaddeleri = new List<(int Id, string Ad)>();
                    foreach (JsonElement subEl in subArr.EnumerateArray())
                    {
                        string maddeAdi = TemizMetin(subEl.GetString(), 145);
                        if (string.IsNullOrWhiteSpace(maddeAdi)) continue;

                        int maddeId = await _db.ExecuteScalarAsync<int>(@"
                            INSERT INTO EtkenMaddeler (EtkenMaddeAdi)
                            VALUES (@Ad)
                            ON CONFLICT (EtkenMaddeAdi) DO UPDATE SET EtkenMaddeAdi = EXCLUDED.EtkenMaddeAdi
                            RETURNING EtkenMaddeID;", new { Ad = maddeAdi });

                        await _db.ExecuteAsync(@"
                            INSERT INTO IlacEtkenMaddeleri (IlacID, EtkenMaddeID)
                            VALUES (@IlacID, @MaddeID)
                            ON CONFLICT DO NOTHING;",
                            new { IlacID = ilacId.Value, MaddeID = maddeId });

                        var kayit = (maddeId, maddeAdi);
                        buIlacinMaddeleri.Add(kayit);
                        if (!tumEtkenMaddeler.Any(x => x.Id == maddeId))
                            tumEtkenMaddeler.Add(kayit);
                    }

                    // Etkilesim metninde veritabanindaki diger etken maddeler geciyorsa kural olustur
                    if (item.TryGetProperty("drug_interactions", out JsonElement intArr) && intArr.GetArrayLength() > 0)
                    {
                        string etkilesimMetni = intArr[0].GetString() ?? "";
                        string ustMetin = etkilesimMetni.ToUpperInvariant();

                        foreach (var anaMadde in buIlacinMaddeleri)
                        {
                            foreach (var digerMadde in tumEtkenMaddeler)
                            {
                                if (anaMadde.Id == digerMadde.Id) continue;
                                if (digerMadde.Ad.Length < 4) continue;

                                if (ustMetin.Contains(digerMadde.Ad.ToUpperInvariant()))
                                {
                                    int aId = Math.Min(anaMadde.Id, digerMadde.Id);
                                    int bId = Math.Max(anaMadde.Id, digerMadde.Id);
                                    string ozet = TemizMetin($"openFDA Etkilesim ({anaMadde.Ad} + {digerMadde.Ad}): {etkilesimMetni}", 490);

                                    int etkilenen = await _db.ExecuteAsync(@"
                                        INSERT INTO IlacEtkilesimKurallari (EtkenMaddeA_ID, EtkenMaddeB_ID, RiskSeviyeID, Aciklama)
                                        VALUES (@A, @B, @Risk, @Aciklama)
                                        ON CONFLICT (EtkenMaddeA_ID, EtkenMaddeB_ID) DO NOTHING;",
                                        new { A = aId, B = bId, Risk = ortaRiskId, Aciklama = ozet });

                                    eklenenKuralSayisi += etkilenen;
                                }
                            }
                        }
                    }
                }

                return Ok(new
                {
                    mesaj = "openFDA veri setinden gercek ilac ve etkilesim verileri basariyla yuklendi.",
                    eklenenIlacSayisi,
                    toplamEtkenMadde = tumEtkenMaddeler.Count,
                    eklenenEtkilesimKurali = eklenenKuralSayisi
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { hata = ex.Message });
            }
        }

        // POST: api/VeriSeti/openfda-toplu-yukle?hedefAdet=500
        [HttpPost("openfda-toplu-yukle")]
        public async Task<IActionResult> OpenFdaTopluYukle([FromQuery] int hedefAdet = 500)
        {
            if (hedefAdet < 100 || hedefAdet > 2000) hedefAdet = 500;

            int toplamEklenenIlac = 0;
            int toplamEklenenKural = 0;

            for (int skip = 0; skip < hedefAdet; skip += 100)
            {
                var sonuc = await OpenFdaVeriYukle(100, skip) as OkObjectResult;
                if (sonuc?.Value != null)
                {
                    var json = JsonSerializer.SerializeToElement(sonuc.Value);
                    toplamEklenenIlac += json.GetProperty("eklenenIlacSayisi").GetInt32();
                    toplamEklenenKural += json.GetProperty("eklenenEtkilesimKurali").GetInt32();
                }
                await Task.Delay(250);
            }

            // Mevcut etken maddeler arasinda capraz etkilesim eslestirmesini bir tur daha calistir
            var sonTur = await OpenFdaVeriYukle(100, 0) as OkObjectResult;
            if (sonTur?.Value != null)
            {
                var json = JsonSerializer.SerializeToElement(sonTur.Value);
                toplamEklenenKural += json.GetProperty("eklenenEtkilesimKurali").GetInt32();
            }

            return Ok(new
            {
                mesaj = $"openFDA toplu aktarim tamamlandi (Hedef: {hedefAdet} kayit tarandi).",
                toplamEklenenIlac,
                toplamEklenenKural
            });
        }

        private static string TemizMetin(string? metin, int maxUzunluk)
        {
            if (string.IsNullOrWhiteSpace(metin)) return "";
            string temiz = metin.Replace("\n", " ").Replace("\r", " ").Trim();
            return temiz.Length <= maxUzunluk ? temiz : temiz[..maxUzunluk];
        }
    }
}
