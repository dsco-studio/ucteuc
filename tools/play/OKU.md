# Play Console: Misafir Geliyor (varsayılan dil en-US, 7 dil)

Uygulama 4974793422289806030, kapalı test kanalı 4699625009538122506. Genel notlar: `main` dalında `tools/play/OKU.md`.

- `urunler.json`: 5 ürünün 7 dilde metni ve USD fiyatı. `urun_ac7.js`: metinleri girer, fiyatı bütün ülkelere uygular, etkinleştirir.
- Sayfa `eval`'e izin vermiyor: betiği tarayıcı aracına doğrudan yapıştır; fonksiyonlar sayfa içinde bağlantıyla gezildiği sürece yaşar.
- Dil düğmesi okunurken açılır listeyle karıştırma (listede bütün diller geçer; metinler yanlış dile yazılır). Her dilden sonra geri dönüp denetle.
- "Tüm satırları seç" kutusu betikle işaretlenmiyor: ekrandan gerçek tıklama gerekir, betik `aria-checked` olana kadar bekler.
- Mağaza görselleri: dil değiştirme takılırsa görseller önceki dile eklenir; yüklemeden önce düğmedeki dil kodunu doğrula.
- YouTube: kanal günde sınırlı sayıda video kabul ediyor ("Günlük yükleme sınırı"); telefon doğrulaması istenirse Serkan'a sorulur.
