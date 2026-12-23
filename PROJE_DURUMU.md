# Pati Vapuru — proje durumu

**Ad:** TR "Pati Vapuru", EN "Cat Ferry" (Serkan "devam et" dedi, 22 Ara 19:16) · Paket `com.dsco.pativapuru` · Sürüm 1.0.0
**Depo:** şimdilik `dsco-studio/ucteuc` deposunun `pati` dalı. Dal 22 Ara 2026'da `vizir` dalından açıldı; oyun kodu, görseller, sesler, bölümler yeniden yapıldı (yalnız reklam/satın alma/bildirim/derleme altyapısı ortak).

## Hazır
- Kurallar, çözücü, 400 bölüm (hepsi çözülebilir, `tools/levels/rapor.txt`), sonrası renk karıştırmalı devam.
- 3B modeller (Blender, bulutta), Kedi Sahili 5×5 yapı, arayüz, 7 dil, 24 ses + 2 müzik + liman ambiyansı (ElevenLabs ~1.250 kredi, Serkan onayladı 22 Ara 14:18).

## Yapılacaklar
- [x] İlk ekran turu ve düzeltmeler
- [x] Bot turu (kural = görüntü), yardımcılar, devam akışı
- [x] Uygulama ikonu, açılış görseli, logo
- [ ] iPhone test kurulumu (site), Android AAB
- [x] AdMob kayıtları ve gerçek kimlikler, AB onay mesajı
- [x] Mağaza metinleri (7 dil), oynanabilir reklam (TR/EN)
- [x] Mağaza görselleri (7 dil), App Store üst başlık + arama görseli
- [x] App Store Connect kaydı (6850791064): metin, görsel, 5 ürün, fiyat, ülkeler
- [x] Tanıtım videoları (`magaza/video`, TR/EN × appstore/dikey/yatay)
- [x] Play Console kaydı (4974793422289806030), beyanlar, 7 dil mağaza girişi, 5 ürün, kapalı test sürümü 1 (1.0.0)
- [x] Apple beyanları: yaş, içerik hakları, App Privacy (yayımlandı 22 Ara 23:06)
- [ ] App Store derlemesi: GitHub Mac makinesi bekleniyor (`dedemindeposu-ios` run 51139374369; `bekci` dalı yeniden sıraya koyuyor) → `yayin` `pati hazirla`
- [ ] YouTube'a 4 video (günlük sınır doldu, 23 Ara öğleden sonra) → Play mağaza girişine video adresi
- [x] Google Play kapalı testi incelemeye gönderildi (22 Ara 23:10, Serkan onayladı 23:09)
- [ ] SORULACAK: App Store incelemeye gönderim (derleme gelince; Serkan henüz onaylamadı)
- [ ] Kapalı test açılınca Testers Community (1 kredi)

## Değişiklik günlüğü

- **23 Ara 2026 09:05 (bulut, gece)** — **Yeni simge:** kedi kaptanın yüzü açık, patisi selamda (`tools/art/model/afis.py` → `ikon2`, `kaptan.py`); Android katmanlı simge (`Editor/PVSimgeAndroid.cs`, `Icon/simge_*.png`, `tools/art/simge_android.py`); Gece Seferi müziği `mus_gece`; Google yedeği yalnız oyun kaydını alır (`Editor/PVAdsSetup.cs` → `Yedek()`). Derlemeler: iOS 25, Android 4 sürüyor. App Store'a GÖNDERİLMEDİ (Serkan önce telefonda deneyecek).



- **23 Ara 2026 07:50 (bulut, gece çalışması)** — **Yeni:** Balıkçı Sandığı (günlük hediye), Gece Seferi (90 gece bölümü, fener ışığı), Seyir Defteri (mühürler), 500 bölüm, akıllı bildirimler, iCloud yedeği, puan isteği, olaylar + Crashlytics. Ekran turu temiz. App Store'da derleme 22 ve 23 hazır (TestFlight), 24 Mac kuyruğunda; İNCELEMEYE GÖNDERİLMEDİ (Serkan önce telefonda deneyecek). Play kapalı teste 1.0.0 (3) yüklendi (07:38, `dedemindeposu` → `imzali-pati`). Ortak (gece, altı oyun): Firebase + Meta kayıtları açıldı, oyun olayları + çökme kaydı kodda; Google Ads duraklatıldı, Apple Ads günlük 2 $ (teklif 0,12 $); "Reklamları kaldır" TR fiyatı ₺99,99; Apple gizlilik beyanı "kimliğe bağlı" olarak düzeltildi; Play robotu (`dedemindeposu-ios` `yayin` dalı, `play/play.py`) kapalı teste AAB + mağaza sayfası + simge yükler. iOS yükleme: Codemagic elle, ya da GitHub Mac (kapasite azsa iş kuyrukta düşer, yeniden sıraya alınır).
- **23 Ara 2026 00:58 (bulut)** — Google **kapalı testi onayladı ve yayınladı** (22 Ara gecesi). Sıradaki: Testers Community'ye 1 kredi. Altı oyunun **karnesi** çıkarıldı (12 kategori, 40 ölçüt; Pati 58/100): https://claude.ai/artifact/W98B27kdzQNRCXrfuBFoeM . Pati'nin eksikleri: gerçek telefonda deneme, günlük hediye/seri, puan isteği, Firebase/Meta, bulut yedeği, oyun içi olaylar, reklam videosuna yazı ve giriş, `CFBundleLocalizations`. Oyun kodu değişmedi.
- **22 Ara 2026 23:10 (bulut)** — **GOOGLE PLAY İNCELEMESİNE GÖNDERİLDİ** (kapalı test, 22 değişiklik; Serkan onayladı 23:09). Onaylanınca Testers Community'ye 1 kredi (kalan 3) → 14 gün → üretim başvurusu (AEA + BK hariç).
- **22 Ara 2026 23:15 (bulut)** — **Google Play kaydı hazır, incelemeye GÖNDERİLMEDİ** ("22 değişikliği incelemeye gönder" düğmesi Serkan'ın onayını bekliyor). Beyanlar Serkan'ın 21:58 onayıyla Üçte Üç/Vızır ile aynı verildi: reklam var, 13+, hesap yok, veri güvenliği CSV'den; IARC PEGI 3 (dijital satın alma: evet). Kategori Bulmaca + 5 etiket, 7 dilde ad/metin/6 görsel/öne çıkan görsel (hepsi "YZ ile üretildi" etiketli), 178 ülke, `testers-community@googlegroups.com`, AAB 1 (1.0.0, 54 MB indirme), 5 ürün etkin (2,99/4,99/0,99/2,99/6,99 USD). **Apple:** App Privacy 21 kayıt Vızır ile birebir, yayımlandı. **iPhone derlemesi:** GitHub Mac makineleri akşamdan beri yok; yeniden deneme artık `dedemindeposu-ios` deposunun `bekci` dalındaki Linux işinde (6 saat). **YouTube:** günlük yükleme sınırı doldu. Üçte Üç ve Vızır Apple'da WAITING_FOR_REVIEW. Betikler: `tools/play/`.
- **22 Ara 2026 21:50 (bulut)** — App Store Connect (web): İngilizce sayfaya üst başlık (`baslik_3840x1646.png`) ve arama görseli (`arama_3000x2000.png`) yüklendi; alan yalnız PNG/video kabul ediyor, dosya `raw.githubusercontent` + `DataTransfer` ile verilir. Diğer diller için ayrıca eklenmedi. Beyan onayı hâlâ bekleniyor. iOS mağaza derlemesi: `dedemindeposu-ios` run 51139374369.
- **22 Ara 2026 21:30 (bulut)** — **App Store Connect kaydı açıldı:** uygulama 6850791064 "Cat Ferry: Color Puzzle" (birincil dil İngilizce; TR adı "Pati Vapuru: Kedi Bulmaca"), paket kimliği API ile kaydedildi (`yayin` → `pati kimlik`). `pati hazirla` 7 dilde metin + 6'şar ekran görüntüsü + 5 ürün yükledi. Eksik: video, derleme, beyanlar; incelemeye GÖNDERİLMEDİ. **Görseller:** `magaza/out/` (`ios69_*`, `play_*`, `one_cikan_*`, `baslik_3840x1646.jpg`, `arama_3000x2000.jpg`; son ikisi iOS 27 "Header / Search Results" alanları için, `tools/magaza/baslik.py`). **Android:** AAB derlendi ve imzalandı (`dedemindeposu` Actions "AAB imzala" → `pati`). **iPhone:** GitHub'ın Mac makineleri bu akşam bulunamıyor ("not acquired"); `pati.yml` artık üç Mac türünü birden sıraya koyuyor (`pati_is.yml`), App Store'a yükleme adımı eklendi.
- **22 Ara 2026 20:10 (bulut)** — **AdMob:** iOS uygulama `~5156722085` (geçiş `/2231175848`, ödüllü `/7271749531`), Android `~1109665869` (geçiş `/8843676491`, ödüllü `/1848032466`); kimlikler `PVAds.cs` + `GoogleMobileAdsSettings`'te, AB onay mesajı 12 uygulamayla yeniden yayınlandı. **Kedi görünümü:** desen artık piksel başına gölgelendiricide (`PVOyuncak` `_Desen`, `Tuy()`), kedi örgüsü 3.000 üçgen; su köpüğündeki yatay çizgi titremesi giderildi (`PVEfekt` Offset + yükseklik), köpük rengi maviye çekildi. **Mağaza:** `tools/magaza/metin.py` (7 dil → `magaza/metinler.md`, `play.json`), `tools/magaza/ciz.py` + `pv_magaza.py` (görseller), test adresi `?sahne=58:9:0.6,ev:1:10,kz:149&vlang=tr&bek=16`. **Oynanabilir reklam:** `tools/reklam/{ciz,yap}.py`, `sablon.html` → `cikti/`. `yayin` aracına `pati` eklendi (kayıt açılınca `hazirla` çalışır). Apple oturumu kapandığı için kayıt bekliyor.
- **22 Ara 2026 19:25 (bulut)** — Hızlı dokunuşta sıradaki vapurun, kalkış sırası bekleyen vapurun üstüne binmesi düzeltildi (`PVOyun.gor`: seritte fiziksel duranlar). Bot yardımcılarla 9/9. Site güncel; iOS ad-hoc işi macOS makinesi bekliyor (`dedemindeposu-ios` run 51105485023).
- **22 Ara 2026 18:45 (bulut)** — 7 dilde ekran turu temiz (taşma 0; `secim` BINME ve `kazandin` ORTA satırları yanlış alarm). Bot toplam 43 bölüm: hepsi kazanıldı, görüntü = kural. 2. bölüm elle yazıldı (bağlama yerini öğretir; `Program.cs` üretirken de korur). Site: https://dsco-studio.github.io/pativapuru/ (noindex; `/oyna/`, `/indir/`). iOS ad-hoc: `dedemindeposu-ios` `pati` dalı; `macos-15-intel` iki kez "not acquired" → `macos-15`. Denenmeyen: gerçek cihazda ses, titreşim, hız, reklam (test kimlikleri), satın alma.
- **22 Ara 2026 17:35 (bulut)** — İlk ekran turları incelendi ve düzeltildi: model yüz yönü (üçgen sırası), parlaklık, "Z" simgesi, üst üste kalkış, **halka kilitlenmesi** (yeniden kalkan vapur eski takipçisini durduruyordu → `PVVapurG.Onum`). Bot: 20/20 bölüm + 5/5 yardımcılı bölüm kazanıldı, görüntü = kural; kaybet → +1 yer → devam akışı doğru. Yazı taşması tr/de/fr'de 0. Logo (`tools/art/cikti`), site sayfaları (`tools/ci/site.py`), iOS ad-hoc dalı (`dedemindeposu-ios` → `pati`). Yapı fiyatları yükseltildi.
- **22 Ara 2026 15:05 (bulut)** — Proje kuruldu: kurallar, bölümler, 3B motor, oyun ekranı, ana ekran, paneller, sesler; ilk CI derlemesi.
