# Vızır — proje durumu

**Ad:** TR "Vızır: Kelime Uçuşu", EN "Beeline: Word Flight" · Paket `com.dsco.vizir` · Sürüm 1.0.0
**Depo:** şimdilik `dsco-studio/ucteuc` deposunun `vizir` dalı (buluttan yeni depo açılamıyor). iOS imzalama: `dedemindeposu-ios` deposunun `vizir` dalı.
**Site:** https://dsco-studio.github.io/vizir/ (tarayıcıda oyna: `/oyna/`, iPhone test kurulumu: `/indir/`, gizlilik, destek). Kaynak: `tools/ci/site.py`.

## Hazır
- 300 bölüm TR + 300 bölüm EN (her dilin kendi kelimeleri), 300'den sonra usta turu (180 bölümlük aynalı/zor dönüşler).
- Uzun Uçuş (bitmeyen mod), Harf Peteği (kelime koleksiyonu), Bal Kavanozu, Çayırlar haritası, Balcı, ayarlar, öğretici kartlar.
- İpucu her zaman o anki durumdan hesaplanır; yol çıkmazsa kaç uçuş geri alınacağını söyler (Çay Ocağı'ndaki "geri al" hatası burada yok).
- Reklam (gerçek AdMob kimlikleri), satın alma kodu, yerel hatırlatma, iOS ad-hoc hattı.
- Mağaza: `magaza/metinler.md`, `magaza/out` (iOS 1206×2622 + Play 1080×1920 ×6 ×2 dil, öne çıkan 1024×500, ikon 512), `magaza/video` (App Store, dikey, yatay), `tools/reklam/cikti` (oynanabilir reklam).

## Denetimler (22 Ara)
- Yazı taşması 0, üst üste binme 0 (haritada kaydırma dışında kalan satır yanlış alarmı), ortalama 0 (ayar ikonları yanlış alarmı).
- Bot: 167 bölüm (TR+EN) gerçek tahtada oynandı, hepsi kazanıldı; ipucu ve geri alma her birinde sınandı. Hak bitti → +2 uçuş / geri al → kazan → sonraki bölüm akışı doğrulandı.
- Denenmeyen: gerçek cihazda ses, titreşim, reklam, satın alma, bildirim.

## Kullanıcıda
- App Store Connect ve Play Console kaydı, uygulama içi ürünler (`magaza/metinler.md` sonunda), AdMob uygulaması, Firebase/Meta kaydı, Android imza anahtarı.
- "Beeline" adının ABD'de marka/isim çakışması ayrıca bakılmalı (tek kelime olarak başka uygulamalarda kullanılıyor).

## Zorluk
"İnsan botu" (yaygın kelimelerin bir kısmını gören, açgözlü oyuncu) kazanma oranı: ilk 20 bölüm %61, 20–60 %35, 100–200 ~%20, sonrası ~%15. Ayar: `tools/levels/Program.cs` → `AyarOf().hedef`.

## Değişiklik günlüğü

- **23 Ara 2026 12:46 (bulut)** — **1.1.0 (4) Play kapalı testinde.** Kovan Köyü'ndeki eski düşük çözünürlüklü serpme çiçekler kalktı (çiçekler zemin resminde). Bulut derlemesi Gradle ağ hatasında kendiliğinden bir kez daha dener (`derle.yml` → `derle_`). iOS 12 aynı kodla hazır, Mac kuyruğunda.
- **23 Ara 2026 11:40 (bulut, gece)** — **1.1.0 (3) Play kapalı testine yüklendi (11:35)**; iOS 12 yeni kodla derlendi, Mac kuyruğunda. **İlk bölümler rehberi:** 1. bölümde her kelimenin yolu ışıkla gösterilir, 2-3. bölümde 7 sn duralayınca ipucu çıkar (`Game/VZOyun.cs` `Goster`/`ParmakGoster`; turda `rehber` adımı). **Kovan Köyü zemini** artık dikişsiz çizilmiş çayır: `Resources/Art/bg_koy.jpg`, üretim `tools/art/koy_zemin.py`, yerleşim `UI/VZGunluk.cs`. Ekran turu temiz (köy satırlarındaki BINME, kaydırılan listenin maskelenen kısmı).
- **23 Ara 2026 10:40 (bulut, gece)** — **1.1.0 (2) Play kapalı testinde** (4 dilde 8'er görsel, yeni metin, simge). iOS 11 TestFlight'ta, 12 Mac kuyruğunda; Apple'da 1.0.0 incelemede. **Oynanabilir reklam** artık bölüm ortasından başlıyor: "Son 2 kelime! Bitirebilir misin?" (`tools/reklam`, App Store id6850545342). Videolar yeniden kurgulandı (mektup, köy, bölüm 320; `cayocagi` deposu `videolar` dalı). Tablet turu temiz.
- **23 Ara 2026 09:05 (bulut, gece)** — 1.1.0 cilası: Uzun Uçuş gece müziği `mus_gece`; mektup, köy, çiy ve nişan sesleri; Android katmanlı simge (`Editor/VZSimgeAndroid.cs`); Google yedeği yalnız oyun kaydını alır (`Editor/VZAdsSetup.cs` → `Yedek()`); 4 dilde 8'er mağaza görseli (`tools/magaza/vz_magaza.py` → `magaza-vz11` dalı) ve metinler (`tools/magaza/metin.py`); video kayıt senaryosu mektup + bölüm 320 + köy sahneleriyle genişledi. Derlemeler: iOS 12 hazır, Android 2 sürüyor. Apple'da 1.0.0 incelemede; 1.1.0 kaydı ancak o onaylanınca açılabilir.



- **23 Ara 2026 07:50 (bulut, gece çalışması)** — **1.1.0:** Günün Mektubu (gizli kelime + 7 gözlü seri), Sabah Çiyi (5 günlük hediye), Kovan Köyü (15 ev × 2 kat), 14 Arı Nişanı, iki yeni çiçek (zambak: kelime üstünde bitmeli; akşamsefası: 2., 4., 6. uçuşta açık), 500 bölüm (1–80 aynı; 81–500 yeniden üretildi, bot oranı aynı), 25 çayır, **Almanca + İspanyolca** (sözlük `tools/kelime/sozluk.py de,es`, an-array-of-*-words MIT + wordfreq; 242 metin `tools/loc/vz_de_es.txt` → `Core/VZLocEk.cs` ÜRETİLMİŞ), büyük yazı, iCloud, 3 hatırlatma, Crashlytics + olaylar. Günlük bölümler `gun_<dil>.txt` (120 gün, gizli kelimeler tekrarsız, `_secme.txt`'den): `dotnet out/levels.dll <dil> 120 <çıktı> <rapor> gun 1 120`. Apple'da 1.0.0 incelemede (dokunulmadı). Ortak (gece, altı oyun): Firebase + Meta kayıtları açıldı, oyun olayları + çökme kaydı kodda; Google Ads duraklatıldı, Apple Ads günlük 2 $ (teklif 0,12 $); "Reklamları kaldır" TR fiyatı ₺99,99; Apple gizlilik beyanı "kimliğe bağlı" olarak düzeltildi; Play robotu (`dedemindeposu-ios` `yayin` dalı, `play/play.py`) kapalı teste AAB + mağaza sayfası + simge yükler. iOS yükleme: Codemagic elle, ya da GitHub Mac (kapasite azsa iş kuyrukta düşer, yeniden sıraya alınır).
- **22 Ara 2026 14:30 (bulut)** — **Google Play kapalı testi onaylandı; Testers Community'ye gönderildi** (Starter, 15 testçi, 1 kredi; kalan 3 kredi). Panelde "Day 0/16". Apple: 1.0.0 (6) WAITING_FOR_REVIEW. 14 gün dolunca (~7 Ocak) üretim erişimi başvurusu yapılacak (AEA + Birleşik Krallık hariç).
- **22 Ara 2026 13:45 (bulut)** — **Apple'a yeniden gönderildi:** 1.0.0 derleme 6 (temiz sözlük, izleme izni düzeltilmiş) + 5 ürün → WAITING_FOR_REVIEW (13:38). Google Play kapalı testi incelemede; onaylanınca Testers Community'ye 1 krediyle gönderilecek (Serkan onayladı 13:25, kalan kredi 4).
- **22 Ara 2026 13:25 (bulut)** — **GOOGLE PLAY İNCELEMESİNE GÖNDERİLDİ** (kapalı test, Serkan onayladı 12:15): mağaza girişi tr/en, AAB 1 (1.0.0; `dedemindeposu` → `imzali-vizir`), 178 ülke, `testers-community@googlegroups.com`, 5 ürün etkin (2,99/4,99/0,99/2,99/6,99 USD). AdMob AB rıza mesajına eklendi. KALAN: onaydan sonra Testers Community kredisi (Serkan) → 14 gün → üretim başvurusu (AEA + BK hariç). Tarayıcı betikleri `main` dalında `tools/play/`.
- **22 Ara 2026 12:50 (bulut)** — Sözlük temizliği: cinsel, uyuşturucu, alkol, tütün, kumar, şiddet kelimeleri kabul listesinden çıkarıldı (TR 75, EN 160; hiçbir bölüm çözümünde yoktu; `tools/kelime/*_kotu.txt`). Apple gönderimi (derleme 5) geri çekildi, yeni derlemeyle tekrar gönderilecek. Play Console kaydı: 4972052277579692588. Android imzası `dedemindeposu` → Actions "AAB imzala".
- **22 Ara 2026 12:13 (bulut)** — **APPLE İNCELEMESİNE GÖNDERİLDİ**: 1.0.0 derleme 5 + 5 ürün, onaydan sonra otomatik yayın (Serkan onayladı). Android: imza anahtarı ve Play kaydı yok.
- **22 Ara 2026 11:30 (bulut)** — **ATT düzeltmesi:** `DD_ATTRequest` hiç çağrılmıyordu; artık `VZAds.AttAkisi` Google onayından sonra, reklamdan önce izleme iznini sorar. Derleme 4 GÖNDERİLMEYECEK. Yaş, içerik hakları, App Privacy beyanı Çay Ocağı ile aynı verildi (Serkan onayladı 10:56).
- **22 Ara 2026 12:55 (bulut)** — App Store Connect kaydı açıldı ("Vızır: Kelime Uçuşu", tr, SKU vizir). AdMob iOS: uygulama ~6004478900, geçiş /3058238012, ödüllü /5422024972 → `VZAds.cs` + ayar dosyası; Android: ~7278032121, geçiş /8232021148, ödüllü /4292776131. Mağaza sayfası (tr/en), 5 ürün, fiyat, 174 ülke ve derleme 4 bağlandı; KALAN: yaş + içerik hakları + App Privacy beyanı (Serkan onayı), sonra "gönder". 6,9" görseller `magaza/out/ios69_*.jpg`, ürün inceleme görseli `iap.jpg`. YouTube (D&S Co. kanalı, liste dışı): TR yatay cw_dVfn8TwY, TR dikey bqk_rm-F9VU, EN yatay HiCz293qc74, EN dikey k8PT0mOFX5w. Mağazaya yükleme `dedemindeposu-ios` deposu `yayin` dalı (`yayin.py`).
- **22 Ara 2026 09:18** — Kullanıcı telefonda denedi, zorluğu onayladı ("Zorluk harika"). Bölümler ve uçuş sınırları bu hâliyle sabit; sorulmadan değiştirilmez.
- **22 Ara 2026 10:40 (bulut)** — Mağaza görselleri, tanıtım videoları, son iPhone derlemesi (2).
- **22 Ara 2026 09:30 (bulut)** — Türkçe sözlük genişledi (sayılar, dönüş/geçiş gibi adlar, edilmek/yaptırmak); Uzun Uçuş'ta her zaman yaygın kelime garantisi (`VZOyun.KelimeEk`).
- **22 Ara 2026 08:00 (bulut)** — İlk ekran turu düzeltmeleri: arı kendi harfini örtmüyor, metinler, kart boşlukları, masaüstü tarayıcı.
- **22 Ara 2026 06:00 (bulut)** — Proje kuruldu: kurallar, sözlükler (TR 26 bin / EN 60 bin), bölümler, görseller, sesler, bütün ekranlar.
