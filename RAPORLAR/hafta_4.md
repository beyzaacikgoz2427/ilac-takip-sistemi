# 4. Hafta — PostgreSQL ve Visual Studio Kurulumu ile API Katmanının Oluşturulması

PostgreSQL ortamı kurularak veritabanı şeması, kısıtlamalar, tetikleyiciler, saklı yordamlar ve görünümler aktif hale getirildi; ardından Visual Studio üzerinde ASP.NET Core Web API projesi oluşturularak Dapper ve Npgsql üzerinden servis katmanı geliştirildi.

---
## Veritabanı Ortamı ve Veri Hazırlığı:

-PostgreSQL üzerinde ilişkisel tablolar, foreign key ve check kısıtlamaları, indeksler, görünümler, tetikleyiciler ve saklı yordamlar oluşturuldu.

-VeriSetiController aracılığıyla openFDA dış veri kaynağından gerçek ilaç ve etken madde kayıtları çekilerek ilaç kataloğu oluşturuldu.

-Sistemin uçtan uca test edilebilirliğini sağlamak amacıyla 51 hasta, 10 doktor ve 3 eczacı için sentetik kayıtlar ile alt tablo karşılıkları (Hastalar, Doktorlar, Eczacilar) ve DoktorHasta takip ilişkileri eklendi.

-Eczaneler (Eczaneler), akıllı ilaç otomatları (Otomatlar), eczane depo stokları (EczaneStoklari), otomat stokları (OtomatStoklari) ve örnek e-reçete verileriyle test ortamı kuruldu.

---
## ASP.NET Core Web API ve Controller Yapısı:

Visual Studio üzerinde ASP.NET Core Web API projesi yapılandırıldı, PostgreSQL bağlantısı Dapper ve Npgsql ile kuruldu ve iş kuralları 9 ayrı controller sınıfında toplandı:

-KullaniciController.cs: Kullanıcı kimlik doğrulama, giriş ve rol bilgisi iletimi.

-IlacController.cs: İlaçların, formların ve etken madde bilgilerinin listelenmesi.

-KullaniciIlacController.cs: Hasta aktif ilaçlarının eklenmesi, saat tanımlanması, listelenmesi ve silinmesi.

-DozTakipController.cs: Günlük doz üretimi, doz alımı ve erteleme işlemleri, 30 günlük uyum yüzdesi hesabı ve puan/seri/rozet özetleri.

-ReceteController.cs: Takip edilen hastaların ve uyum oranlarının listelenmesi, sıralı e-reçete numarası üretimi (siradaki-no) ve reçete oluşturma (olustur), etkileşim uyarılarının görüntülenmesi ve güncellenmesi, e-reçete sorgulama (sorgula/{eReceteNo}) ve FEFO (First Expired, First Out) prensibine ve kullanılabilir stok (Miktar - RezerveMiktar) yeterliliğine göre otomat stoğundan düşülerek kalem teslimi yapılması (teslim-et).

-OtomatStokController.cs: Otomat durum ve konum bilgilerinin listelenmesi, otomat bazlı parti stoklarının sorgulanması, soğuk zincir sıcaklık verisi girişi (2°C - 8°C aralığı denetimi ile otomat durum ve log kayıtları), eczane deposundan otomata parti bazlı stok aktarımı (stok-aktar), depodaki aktarılabilir partilerin listelenmesi (eczane-partiler) ve kritik stok ile 30 gün içinde son kullanma tarihi dolacak partilerin uyarıları (uyarilar).

-IlacCikisController.cs: Otomat ve eczane üzerinden gerçekleştirilen ilaç çıkış, ödeme ve teslimat durum kayıtları.

-VeriSetiController.cs: openFDA üzerinden gerçek ilaç verilerinin çekilip veritabanına aktarılması.

-SistemController.cs: Sistem genelindeki sağlık ve bağlantı kontrolleri ile yardımcı uç noktalar.
