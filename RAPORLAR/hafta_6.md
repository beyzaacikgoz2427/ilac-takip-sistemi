# 6. Hafta — Doktor Panelinin Geliştirilmesi

Bu hafta yönetim panelinin (panel.html, panel.js) Doktor Paneli (RolID = 2) modülü hekimlerin hasta uyum takibi, e-reçete oluşturma ve düzenlenen reçeteleri izleme süreçlerini karşılayacak şekilde geliştirildi ve test edildi.

---

## Doktor Oturumu ve Başlangıç Veri Yüklemesi:

RolID = 2 olan doktor kullanıcıları için doktor paneli aktif hale getirildi; reçete formundaki ilaç listesi dolduruldu ve takip edilen hastalar, oluşturulan reçeteler ile sıradaki e-reçete numarası paralel/sıralı olarak yüklendi.

---

## Takip Edilen Hastalar ve Uyum Oranları Tablosu:

Hekimle aktif ilişkisi ve erişim onayı bulunan hastalar hasta ID, ad-soyad ve uyum yüzdesi bilgileriyle tabloda listelendi (doktorHastalariniYukle).

Hekimlerin hastaların ilaç kullanım uyumunu tek bakışta değerlendirebilmesi için uyum yüzdeleri görsel rozetlerle sunuldu.

## Sıralı E-Reçete Numarası Üretimi ve Yeni E-Reçete Formu:
Yeni reçete oluşturulurken numara çakışmalarını önlemek amacıyla sıradaki e-reçete numarasını arka uçtan otomatik getiren (siradakiReceteNoYukle) yapı kuruldu ve başarılı her reçete kaydının ardından yeni sıradaki numara otomatik yenilendi.

Reçete formunda e-reçete numarası, hedef hasta ID, reçete edilecek ilaç, doz, kutu adedi, kullanım sıklığı ve son geçerlilik tarihi alanları toplanarak reçete oluşturma (receteYaz) uç noktasına JSON formatında gönderildi.

## Oluşturulan E-Reçeteler Listesi ve Doğrulama:
Hekim tarafından yazılan reçeteler reçete numarası, hasta adı-soyadı ve ID'si, ilaç ticari adı, doz-sıklık bilgisi, kutu adedi ve geçerlilik tarihi sütunlarıyla dinamik tabloda (doktorReceteleriniYukle) listelendi.

Boş reçete listesi durumları için bilgilendirici satır eklendi ve yeni reçete yazıldıktan sonra tablonun otomatik güncellenmesi sağlandı.
