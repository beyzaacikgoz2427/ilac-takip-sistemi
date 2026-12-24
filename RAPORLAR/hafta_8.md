## Hafta 8 — Flutter Mobil İstemcide İlaç Kataloğu ve API Entegrasyonu

Bu hafta mobil uygulama (Flutter) tarafında geçici bağlantı test ekranından çıkılarak .NET 10 Web API ve PostgreSQL (ilactakip) hattı üzerinden canlı veri çeken, aranabilir ve kart tabanlı İlaç Kataloğu modülü oluşturuldu ve emülatör üzerinde doğrulandı.

API ve Ortam Bağlantısı:
Android emülatör üzerinden [http://10.0.2.2:5256/api/Ilac/liste](http://10.0.2.2:5256/api/Ilac/liste) ucuna yapılan isteklerin HTTP 200 ve canlı ilaç listesiyle yanıt verdiği doğrulandı; ortam adresi api_config.dart (ApiConfig.baseUrl) üzerinden servis katmanına bağlandı.

Veri Modeli ve Servis Katmanı:

models/ilac_modeli.dart dosyasında ilacid, ticariad, formadi, renkadi, otomattanverilebilir, minsicaklik ve maxsicaklik alanlarını karşılayan IlacModeli yapısı tanımlandı ve saklama aralığı sicaklikEtiketi (15°C – 25°C) olarak biçimlendirildi.
services/ilac_servisi.dart dosyasında ilaclariGetir() metoduyla zaman aşımlı HTTP çağrısı, durum kodu kontrolü ve JSON-to-model dönüşümü ayrıştırıldı.

Katalog Ekranı ve Arama Akışı:

screens/ilac_listele_ekrani.dart dosyasında IlacListeEkrani bileşeni yükleme, hata/tekrar deneme, boş sonuç ve RefreshIndicator / AppBar yenileme durumlarını yönetecek şekilde kurgulandı.
Arama çubuğu (TextField) üzerinden ticari ad, form ve reçete rengine göre anlık filtreleme sağlandı; her kartta form, reçete rengi, sıcaklık aralığı ve Otomat OK rozeti gösterildi.

Uygulama Girişi ve Hata Giderme:

main.dart açılışı ApiTestEkrani yerine IlacListeEkrani bileşenine yönlendirildi.
ilac_servisi.dart içindeki config/api_config.dart yolu ../api_config.dart olarak güncellendi ve main.dart ile screens/ilac_listele_ekrani.dart arasındaki dosya adı/import uyuşmazlığı giderildi.
flutter pub get ve Hot Restart (R) adımlarının ardından analiz/derleme hataları temizlendi.

Uçtan Uca Test Doğrulaması:
Android emülatör (Medium_Phone_API_37.0) üzerinde uygulama yeniden başlatılarak PostgreSQL'den gelen ilaç kayıtlarının (AMLODIPINE BESYLATE, AMOXICILLIN, AMOXICILLIN AND CLAVULANATE POTASSIUM, ATOVAQUONE vb.) ham JSON görünümündeki taşma şeridi olmadan kart listesi halinde görüntülendiği doğrulandı.
