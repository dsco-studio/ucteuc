# Google Play Console'u tarayıcıdan sürmek

Play Console'da API anahtarı yok; her şey yerleşik tarayıcıdan (oturum açık) sayfa betiğiyle yapılır. 22 Ara 2026'da Üçte Üç ve Vızır böyle açıldı.

Sıra: uygulama kaydı → uygulama içeriği beyanları → mağaza ayarları (kategori, etiket, iletişim) → mağaza girişi → kapalı test kanalı
(ülkeler, testçi grubu) → `AAB imzala` iş akışı (`dedemindeposu` deposu) → AAB yükle → sürüm notu → Yayın özeti → incelemeye gönder → tek seferlik ürünler.

- `urun_ac.js`: tek seferlik ürün açar (TR+EN metin, USD fiyat → tüm ülkeler, etkinleştirir). `.../one-time-products/create` sayfasında çalışır. Bir ürün ~30 sn.
- `gorsel_yukle.js`: mağaza girişinde seçili alana görselleri TEK TEK yükler (toplu yüklenince sıra karışıyor).
- AAB: `raw.githubusercontent.com/dsco-studio/dedemindeposu/imzali-<oyun>/...part-0N` parçaları `fetch` ile birleştirilir, `input[type=file][accept*=".aab"]`'a `DataTransfer` ile verilir.

Tuzaklar
- Sayfada `eval` tek kez çalışır (Trusted Types): fonksiyonu bir kez al, sonra tekrar kullan. `localStorage` ile sayfalar arası taşınır.
- Pencere çizilmezse açılır pencereler gelmez: beklerken arada küçük ekran görüntüsü al.
- Metin kutusu: `focus` + `select` + `execCommand('insertText')`. Google grubu adresi gerçek Enter ister.
- Bir betik 45 sn'yi geçerse zaman aşımı: uzun işi başlat, sonucu `window.__s`'e yaz, sonra oku.
- YZ beyanı: mağaza görselleri ve video "YZ ile üretildi" etiketlenir (Serkan'ın kararı, 11 Ara).
