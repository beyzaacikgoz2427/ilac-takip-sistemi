# Hafta 3 raporu

- Veritabanı oluşturuldu.
  
- Tablolar veritabanına eklendi.

- Veritabanı programlanabilirlik nesneleri (View, Scalar Function, Trigger ve Stored Procedure yapıları) oluşturuldu.


## 1. Görünümler (`VIEW`) ve Fonksiyonlar (`FUNCTION`)

- **`vw_AktifIlaclar` (View):** Hastaların güncel olarak aktif olan ilaçlarını, doz bilgilerini, kullanım saatlerini ve kalan stok adetlerini birleştirerek listeler.
- **`fn_UyumOrani` (Scalar Function):** Belirli bir hasta ve tarih aralığında, zamanı gelmiş dozların yüzde kaçının alındığını (`Alindi`) hesaplar.

---

## 2. Tetikleyiciler (`TRIGGER`)

- **`trg_ReceteIlacUyumu` (`AFTER INSERT, UPDATE`):** Kullanıcı ilacına bağlanan reçete kaleminin aynı hasta ve aynı ilaçla eşleştiğini kontrol eder; uyuşmazlıkta işlemi engeller.
- **`trg_SKTKontrol` (`AFTER INSERT, UPDATE`):** İlaç çıkış kalemlerinde son kullanma tarihi geçmiş partilerin verilmesini engeller.
- **`trg_SogukZincir` (`AFTER INSERT`):** Otomat sıcaklık kayıtlarında 2 °C – 8 °C aralığı dışına çıkan ölçümlerde otomat durumunu `SERVIS_DISI` olarak günceller.
- **`trg_DenetimKoruma` (`INSTEAD OF UPDATE, DELETE`):** `DenetimKayitlari` tablosundaki kayıtların değiştirilmesini ve silinmesini engelleyerek denetim izinin bütünlüğünü korur.

---

## 3. Saklı Yordamlar (`STORED PROCEDURE`)

- **`sp_CihazTokenKaydet`:** Bildirim cihaz token'ını kaydeder; aynı token farklı kullanıcıyla eşleştiğinde kaydı günceller ve son aktif tarihini yeniler.
- **`sp_EtkilesimKuraliEkle`:** İki etken madde kimliğini küçükten büyüğe sıralayarak `IlacEtkilesimKurallari` tablosuna çift kayıt oluşmayacak şekilde ekler.
- **`sp_KullaniciIlacEkle`:** Hastanın ilaca karşı alerjisi varsa kaydı engeller; uygunsa ilacı ekler ve mevcut ilaçlar ile besin kurallarına göre etkileşim uyarıları oluşturur.
- **`sp_GunlukDozOlustur`:** Belirtilen tarih için aktif ilaçların saatlerine göre `Bekliyor` durumunda eksik doz kayıtlarını üretir.
- **`sp_KacirilanDozlariIsaretle`:** Planlanan zamanından 60 dakikadan fazla geçmiş `Bekliyor` veya `Ertelendi` durumundaki dozları `Kacirildi` olarak işaretler ve ilgili hastaların güncel serisini sıfırlar.
- **`sp_DozAl`:** Uygun zaman aralığındaki dozu `Alindi` olarak günceller, kalan adedi azaltır, puan kazandırır, günlük seri ve kazanılan rozetleri hesaplar.
- **`sp_OtomataStokAktar`:** Bağlı eczane stoğundan düşüp otomat stoğuna ekleyerek stok aktarımını ve `StokHareketleri` kayıtlarını tek işlem (`TRANSACTION`) içinde gerçekleştirir.
- **`sp_IlacRezerveEt`:** Otomat durumunu, reçete/reçetesiz iznini, alerjiyi, yüksek riskli etkileşimi, reçete adet sınırını ve son kullanma tarihi en yakın uygun partiyi kontrol ederek stok rezerve eder ve bekleyen ilaç çıkışı açar.
- **`sp_IlacCikisSonuclandir`:** Ödeme başarılıysa rezervasyonu düşüp fiili stok çıkışı (`Cikis`) yapar; başarısızsa rezervasyonu iptal ederek (`RezervasyonIptal`) stoğu serbest bırakır.

