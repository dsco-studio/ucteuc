# Üçte Üç — Proje durumu

## Kararlar (21 Ara 2026)
- Ad: TR "Üçte Üç: Çarşı Eşleştirme", EN "Triple Bazaar: Tile Match". Karakter Hayri Usta, para Akçe.
- İlk sürüm 150 bölüm / 8 dükkân (Çay Ocağı, Lokumcu, Nazarcı, Bakırcılar, Baharatçı, Çinici, Kahveci, Halıcı); kalan 7 dükkân ilk güncellemede.
- Depo herkese açık (diğer oyunlar gibi; Actions süresi sınırsız).
- Sayaç yok, can yok, raf 7 (en çok 8). Geçiş reklamı 20. bölümden sonra.

## Yapılacaklar
- [x] 1a. Depo + Pırıl Halı'dan çatal + ad değişimi + tip denetimi
- [~] 1b. Halı çekirdeği söküldü (UUCarpet/eski UUBoard/UUHud silindi); WebGL derlemesi bekleniyor. Kalan: halıya özgü paneller (Çarşı süsleri, albüm metinleri, tanıtım kartları, yolculuk müşterileri) içerik olarak hâlâ eski
- [~] 2. Çekirdek + tahta + raf + HUD yazıldı (`Game/UUBoard.cs`, `UI/UUHud.cs`, `Core/UULevels.cs`); EKRANDA HENÜZ DENENMEDİ (ilk WebGL derlemesinden sonra bakılacak)
- [~] 3. Bölüm fabrikası: üretici + bot + 150 bölüm HAZIR (`tools/levels`); kalan: engeller, kolay sürümler, ayrı DFS çözücü
- [ ] 4. Güçlendiriciler (Geri Al, Karıştır, Mıknatıs, Yan Tezgâh, Çırak, Bereket) ve engeller
- [ ] 5. Meta (çarşı haritası, albüm, günlük ödül, seri) + ekonomi simülasyonu
- [~] 6. Görsel: 8 dükkân × 12 eşya (96), Hayri Usta 6 ifade, ana sayfa ve tezgâh arka planı, TR logo HAZIR. Kalan: EN logo, uygulama ikonu, dükkân/müşteri portreleri, güçlendirici ikonları, ses, metinlerin tam geçişi
- [ ] 7. Platform: AdMob/Firebase/Meta/IAP kimlikleri, TestFlight, Play kapalı test (Android kurulumu 2. aşamadan hemen sonra)
- [ ] 8. Mağaza, site, oynanabilir reklam, Google Ads
- Kullanıcıda: TÜRKPATENT 9./41. sınıf kontrolü; `ucteuc-ios` deposu; GitHub secret'ları; Apple/Play/AdMob/Firebase/Meta kayıtları.

## Değişiklik günlüğü
- **26 Ara 2026, 00:16 (bulut, dal `uu3`)** — **Google Play kapalı testine 2.0.0 (22) yüklendi**, sayfa da 2.0'a çevrildi (9 dil metin, telefon + tablet görselleri, öne çıkan görsel, simge; dal `magaza200-uu`). Google incelemesine kendiliğinden gitti. Play metninden "iPhone'da iCloud yedeği" satırı çıkarıldı (Android'de anlamsız). İmza: `dedemindeposu` → "AAB imzala" işi artık `dal` girdisi alıyor (`uu3-android` / `vz3-android`), dal `v3` üstünden çalıştırılır. App Store'da 2.0.0 (21) incelemede.
- **25 Ara 2026, 21:14 (bulut)** — **1.0.0 App Store'da YAYINDA (25 Ara). 2.0.0 (21) İNCELEMEYE GÖNDERİLDİ** (Serkan 20:49: "son sürümlerini de incelemeye gönder"): 9 dil metin, dil başına 8 telefon + 8 iPad görseli ve önizleme videosu (dal `magaza200-uu`), kademeli yayın 7 gün, inceleme notu `metin/not/ucteuc_2.0.0.txt`. AdMob'da iOS uygulaması App Store kaydına bağlandı; "Verify app" onayı Google'dan bekleniyor (app-ads.txt doğru, birkaç gün sürebilir). Android 2.0.0 (22) paketi hazır (dal `uu3-android`), kapalı teste yüklenecek.
- **25 Ara 2026, 20:00 (bulut, dal `uu3`)** — **Android geri tuşu artık her kartta iş yapıyor** (deneme telefonunda Vızır'da görüldü: dışarıdan kapanmayan kartlarda geri tuşu hiçbir şey yapmıyordu). `UUModal.Geri`: kazandın ve raf doldu kartında ana sayfa; tanıtım, dükkân, kutlama ve günlük kartında "devam". iPhone değişmedi. Mağaza kareleri 8 dil × 4 boyda bitti; ana sayfa karesi uzun pencerede çekilir (logo ustanın yüzünü örtmesin), iPad oyun karelerinde tahta büyük (`plan/uu-ev.json`, `plan/uu-ipadoyun.json`), "sakin" karesi artık Bölüm 109 (zor etiketi yok).
- **25 Ara 2026, 18:35 (bulut, dal `uu3`)** — **2.0.0 mağazaya hazırlanıyor** (Serkan 17:06: "2 oyunuda beğendim güzel olmuşlar"). Paketler: iPhone 2.0.0 (21), Android 2.0.0 (21) bulutta. Sıra: Google Play kapalı test → App Store'da 1.0.0 onaylanınca 2.0.0 (hazırlanan 1.1.0'ın yerine geçer), Serkan'ın "gönder" onayıyla.
  - **Ekran turu** (8 dil × telefon + iPad + kısa ekran, 65'er ekran): taşma ve çakışma yok. Bulunan tek kusur düzeltildi: kısa ekranda ve tablette uzun pencerelerin tentesi üst kenardan taşıyordu, artık pencere gerekirse biraz küçülür (`UUModal.BuildBase`).
  - **Mağaza görselleri** (kredi harcanmadı): `tools/magaza20/uu_magaza20.py` (3B sahne tam ekran + iple asılı boyalı ahşap tabela; tabelalar `tools/art/arayuz/mag_tabela.py`), `one_cikan.py` (1024×500; zemin `tools/art3/uu_one_cikan.py`). Çekim: `dedemindeposu-ios` deposu `mag` dalı, `plan/uu-*.json`. Görsel dalı `magaza200-uu`.
  - **Videolar:** senaryo `UUDebugTour.VideoRun` (`?video=1&vlang=tr&vust=150`; `VSAHNE|` işaretleri kurguya zaman verir).
  - **Metinler** (9 dil + Play 9 dil): `dedemindeposu-ios` `yayin` dalı (`metin/ucteuc.json`, `metin/sonraki/ucteuc_2.0.0.json`, `metin/not/ucteuc_2.0.0.txt`, `play/sayfa/ucteuc.json`).
  - Sınama komutları: `vitrinkur`, `panel dukkanlar|hafta|carsi|…`, `arayuz 0` (yalnız 3B sahne).
- **25 Ara 2026, 15:45 (bulut)** — **Android'de renk güvencesi:** sahne artık her zaman ara dokuya çiziliyor (`renderScale` .94, gözle ayırt edilmez). Sanal telefonun Vulkan sürücüsü, sahne doğrudan ekrana çizildiğinde bütün renkleri koyu gösteriyordu; ara dokuyla doğru çıkıyor. iPhone ve web değişmedi. (`UUAkici.Tam`). Derleme alınmadı, sonraki pakete girer.
- **25 Ara 2026 13:35 (bulut)** — **Android açılışı (Çay ve Halı 3.0 ile aynı):** motor açılana kadar duran resim (`Marka/acilis_android.png`, `UUSplashSetup.AndroidResmi`), motor açılınca aynı resim (`UUApp.OnAcilis`), oyun ondan sonra kurulur; Unity'nin boş (düz renk) açılışı Android'de kapalı. `hazir` bayrağı: oyun kurulmadan gelen duraklatma/çıkış kaydı ezmez. `UUAkici`: açılıştan 5 sn sonra art arda 6 kare 4 kare/sn'nin altına düşerse doğrudan en hafif görüntüye iner. **Yazı taşması:** `resizeTextForBestFit` kullanan 16 yazıda dikey taşma kapatıldı (uzun dillerde balondan/karttan taşabiliyordu); `?tasma=1` turu artık bunu da yakalıyor. **Geri tuşu (Android):** deneme telefonunda ilk basış kayboluyordu; yeni `Systems/UUGeriTusu.cs` girdi olaylarını dinler, hiçbir basış kaçmaz, öğretici sırasında da ana sayfaya döner. Tip denetimi temiz; paket alınmadı, 2.0 paketiyle gelecek.
- **25 Ara 2026 10:28 (bulut, dal `uu3`)** — **Geri tuşu ana sayfada bir kez daha soruyor (Android).** Kapalı test raporundaki istek: geri tuşu oyunu hemen kapatıyordu. Artık ilk basışta "Çıkmak için bir kez daha bas" yazar, 2,5 sn içinde ikinci basışta oyun arkaya geçer (ilerleme kaybolmaz). `UUApp.OnBack`, metin `back.again` (`uu_metinler.py`, `ek_diller.txt`). Çay Ocağı'nın test raporundan geldi. Tip denetimi temiz.
- **25 Ara 2026 01:35 (bulut, dal `uu3`)** — **Ana sayfa sakinleşti** (Serkan 00:58: "ana ekrandaki görsel çok göz yormuyor mu?"). 16 dükkânlı sokak kalktı; yerine bulunulan dükkânın iki tezgâhını gösteren flu ve aydınlık TEK resim + önde 3B Hayri Usta.
  - Resimler: `Resources/Ev/arka_00..15.bytes` (JPG, 40 KB; dükkân değişince renk ve mallar değişir), üretici `tools/art3/uu_arka.py`. Çizen `Resources/Shader/UUArka.shader`; `Gor/UUEv.cs` baştan yazıldı (yeni dükkânda 1,1 sn'de erir, ustaya dokununca zıplar ve kalp uçar, havada birkaç ışık zerresi).
  - Tezgâh örtüsü tek renk (`ab_tezgah.png`, `tools/art/arayuz/blok.py` `cizgi=False`); üstteki koyu gölge kalktı; logo uzun ekranda 24 birim aşağıda.
  - Kullanılmayan modeller silindi: `dukkan_kapali, kemer, ip_fener, isaret, sepet_port`. Ana sayfa artık birkaç çizim; açılış ve pil için de hafif.
- **25 Ara 2026 00:20 (bulut, dal `uu3`)** — **Arayüz baştan: "boyalı ahşap oyuncak"** (Serkan: "butonlarını, yerleşimini beğenmiyorum"). Lacivert tamamen kalktı.
  - **Düğme dili**: her düğme alttan ahşap yanı görünen boyalı blok (`Resources/Art/ab_*.png`; kaynak `tools/art/arayuz/`, OKU.txt). Kuran yardımcılar `UI/UUUI.cs`: `Btn/RoundButton` (4 dilim blok), `Parca`, `Bas` (basınca iner), `Topuz` (ayar), `Rozet`, `Kalin` (dış çizgili yazı), `Buyult`, `UUSerit`. Palet `Systems/UUArt.cs`.
  - **Ana sayfa** (`UI/UUHome.cs`): önde kırmızı-krem örtülü pazar tezgâhı (`TezgahY`), üstünde büyük OYNA bloğu (yanlarında Çırak/Bereket), önünde dükkân levhası (ilerleme + sandık) ve dört karo: Çarşı, Sepetler, Haftalık (kapalıysa kilitli), Günlük.
  - **Bölüm** (`UI/UUHud.cs`): ipten sarkan bölüm tabelası (zor bölümde kırmızı + etiket), solda ayar, sağda Akçe; altta ahşap tezgâh ve dört renkli blok (Geri Al mavi, Karıştır sarı, Mıknatıs yeşil, Yan Tezgâh mercan). Yeniden başlatma üstten kalktı, bölüm içi ayarlara "Tekrar dene / Ana sayfa" olarak taşındı.
  - Müşteri baloncuğu zorluk etiketine binmez: dar üst boşlukta aşağı kayar, kuyruğu müşteride kalır (`BalonYeri`). "Nasıl oynanır"da örtülü karo resmi.
  - Denetim: Türkçe 65 ekranlık tur taşma/çakışma vermedi; 16:9 telefon, çentikli iPhone 11 ölçüsü ve iPad (Almanca) gözle bakıldı. Geniş oranı denemek için derlemenin `index.html`'indeki `0.4615` sınırı kaldırılır.
- **24 Ara 2026 23:00 (bulut, dal `uu3`)** — **Hayri Usta her yerde aynı 3B oyuncak:** pencerelerdeki 6 portre (`Resources/Art/pamuk_*.png`) 3B modelden yeniden çizildi (sevinç, gurur, uyku, şaşkınlık, düşünme, göz kırpma; `tools/art3/uu_portre.py`, kredi harcanmadı). Gömlek mavi çizgili kırık beyaz oldu (ten rengiyle karışıyordu), omuzlar yuvarlandı, açılış resmi yenilendi. Çentikli/kısa ekran ve tablette sokak şeridi büyüdü (`Gor/UUDuzen.cs`). Zorluk dalı `uu3-zorluk` birleştirildi.
- **24 Ara 2026 22:30 (bulut, dal `uu3`)** — **2.0.0 ikinci dilim: ana sayfa, pencereler, açılış, ölçü.**
  - **Ana sayfa** (`Gor/UUEv.cs`): 16 dükkânlı oyuncak çarşı sokağı; açılan dükkânlar tenteli ve mallı, açılmayanlar kepenkli + kilitli; kemerler, ışık dizileri, gezinen insanlar, önde el sallayan 3B Hayri Usta (dokununca sevinir). Kaynak `tools/art3/uu_ev.py`.
  - **Pencereler**: gövde dev karo (`ui_panel`), üstte tente (`ui_tente`), baloncuk `ui_balon` (üretici `tools/art/uu2_arayuz.py`). Bölüm ↔ ana sayfa geçişi çizgili tente perdesi (`UI/UUGecis.cs`).
  - **Açılış standardı** (tüm D&S oyunlarında ortak): `Resources/Acilis/acilis_tam.png` 3B Hayri Usta + üç vazolu karo + D&S amblemi; logo 0,45 sn'de belirir, 0,5 sn bekler, resim solarken ana sayfadaki yerine süzülür (`UUApp.BootCover`). Ölçüler HER KAREDE yeniden okunur, adım 1/30 sn ile sınırlı. Üretici `tools/art3/uu_acilis.py`; aynı betiğin `perde` komutu geniş pencerenin yan resmini (`perde.jpg`) sokaktan üretir.
  - **Sokak kuralı**: kimse kimsenin içinden geçmez; yürüyenler tek sıra, aralık sabit (`UUSokak.Aralik`, `UUEv.Aralik`). Müşteri varken yalnız sağda duran seyirciler olur.
  - **Dikey paylaşım** (`Gor/UUDuzen.cs`): önce karolar, sonra insanların boyu sığana dek sokak, artan yer ikisine. Çentikli telefonda sokak şeridi %5–6'dan %9'a çıktı; dar ekranda karolar en çok %4 küçülür.
  - **Ölçüm** (gerçek oyun, WebGL): bölüm 51–55 çizim / 70–108 bin üçgen, ana sayfa 97 çizim / 124 bin üçgen. Ağır telefonda `Systems/UUAkici.cs` çizim çözünürlüğünü kademeli düşürür.
  - **Deneme**: `?test=1` ile `UUTest` komutları (`SendMessage('Sinama','Komut','bolum 34 1')`: temiz, seviye, jeton, stok, ev, bolum, oyna, raf, doldur, geri, karistir, miknatis, yan, yuva, musteri, kazan, kenar üst alt (binde), dil, sakin, buyuk, perde, durum). `UUDenetim` ekran turunda (`?tasma=1`) yazı taşması + üst üste binmeyi sayar.
  - **Eski görseller** `tools/art/eski_1x/`'e taşındı (bg_home, bg_tezgah, mus_1–5, ui_card, ui_kemer…): uygulamada artık kullanılmıyor. Eski mağaza/reklam betikleri hâlâ eski yerlerini okur; 2.0 mağaza görselleri zaten yeniden çekilecek.
- **24 Ara 2026 20:40 (bulut, dal `uu3`)** — **2.0.0 başladı: "ahşap oyuncak çarşı" (3B).** Karolar gerçek blok (fildişi + bambu), eşyalar 192 resimden otomatik kabartma, raf/yan tezgâh/engeller 3B, sokak + torna insanlar + güvercinler, 16 dükkân teması, müşteri baloncuğu sokaktaki bebekten çıkar.
  - Yeni: `Scripts/Gor/{UUModel,UUDunya,UUKaroG,UUSokak,UUEfekt,UUDuzen,UUEv}.cs`, `UI/{UUGecis,UUKenar}.cs`, `Systems/{UUTest,UUAkici,UUDenetim}.cs`; `Game/UUBoard.cs` ve `UI/UUHud.cs` baştan yazıldı (dışa açık yüz, kurallar, kayıt aynı).
  - Üretilmiş dosyalar: `Resources/Model/*.bytes`, `Resources/Kabart/*.png`, `Resources/Doku/*.png`, `Resources/Shader/UU{Ortak,Nesne,Ortu}.*` — kaynak `tools/art3` (`uu_oyun.py`, `uu_kisi.py`, `uu_esya.py`, `kabart.py`, `doku_uu.py`, `cevir_uu.py`). Elle düzenleme.
  - Ayarlar: gölge haritası 2048 / uzaklık 101, MSAA 4, örnekleme sürümleri "hepsi kalsın" (`GraphicsSettings.m_InstancingStripping: 2`), sürüm 2.0.0. Bu dalın bulut çıktıları `uu3-webgl`, `uu3-ios-xcode`, `uu3-android`, `uu3-ekran`, `uu3-video` dallarına gider (main'in dalları değişmez).
- **24 Ara 2026 22:50 (bulut, zorluk kolu, dal `uu3-zorluk`)** — **500 bölüm baştan sona ölçüldü, kolay kalan yerler zorlaştırıldı** (Serkan 21:13: "çok kolay olmasın"). Bölüm başına 400 oyun, orta dikkatli bot, güçlendiricisiz.
  - **Bulunan neden:** tahtalar onaylanan ayardaydı (~%32–34) ama 1.1.0 ile gelen müşteri siparişi 8. raf gözünü veriyor; her 3 bölümde bir kazanma %38'den %61'e çıkıyordu (186. bölüm %89, 432 %81). Müşterili bölümler artık 8. göz kazanılmış sayılarak ayarlandı.
  - **Sonuç (müşteri dahil):** ortalama %41 → %29. 11–30 %47 → %39 · 31–60 %49 → %41 · 61–100 %42 → %32 · 101–150 %39 → %31 · 151–300 %39 → %28 · 301–500 %40 → %25. 10. bölümden sonraki en kolay bölüm %89 → %54, en zor %5. 404 tahta yenilendi (1–150 içinde 54'ü); ilk 11 bölüm aynı.
  - **Etiketler dalganın yerine göre:** her 10. bölüm ÇOK ZOR (ort %10), dalganın iki zor durağı ZOR (%20), kalanı etiketsiz (%36). Eskiden 500 bölümün 315'inde zor yazıyordu, şimdi 197. Yan etki: bölüm başı kademe ödülü ortalama 48 → 40 Akçe.
  - **500'den sonrası (Usta) ve günün bulmacası:** cihazda rastgele üretiliyordu ve çok kolaydı (Usta %73, günlük müşteriyle %77). Artık botla seçilmiş tohumlardan geliyor: `Resources/Levels/tohum.txt` (300 Usta + 400 gün), `UUGen.Cihaz` (`Core/UURules.cs`), `UULevels.Usta/GetDaily`. Yeni oranlar: Usta %26, günlük %50.
  - **Araçlar** (`tools/levels`, `bash derle.sh` sonrası): `dotnet out/levels.dll olc <levels.json> 400 <cikti.csv>` ölçer · `sertlestir` müşterili ve 150'den sonraki bölümleri üretir · `onar <eski> <cikti> <rapor> 14,18,…` tek tek düzeltir · `tohum`, `olccihaz` cihaz tahtaları. `rapor.txt` yeni; müşterili bölümlerde (satırda `m`) "orta" sütunu müşteri dahil. `tools/sim/uu_ekonomi.py` yeni rapor biçimini okuyor.
  - Ekonomi (benzetim, varsayımlı): 500 bölümde biriken Akçe 47.300 → 42.800; harcayan oyuncunun parasız kaldığı an 76 → 126; reklamla devam 250 → 346. Bedava güç cömert değil.
  - Bölüm numaraları, ilerleme, fiyatlar aynı. Android, iOS ve editör tip denetimi temiz; **Unity derlemesi ve ekranda deneme yapılmadı.**
- **24 Ara 2026 01:45 (bulut)** — **1.1.0 App Store dosyaları tek komutluk hazır:** 9 dil metin (en-GB eklendi, iPad satırı), görsel dalı `magaza-uu11`, Apple notu `metin/not/ucteuc_1.1.0.txt` (`dedemindeposu-ios` yayin dalı, `oyunlar.json` → `sonraki`). 1.0.0 onaylanınca: `/tmp/yayin.sh ucteuc guncelle` → `onizdurum` → Serkan'ın onayıyla `gonder`.
- **24 Ara 2026 01:25 (bulut)** — Kazandın penceresinde para + sayı artık kutunun tam ortasında (`UI/UUPanels.cs` `OrtalaOdul`); kodda hazır, 1.1.0 (13) derlemesinde yok, sonraki derlemeyle gelir.
- **23 Ara 2026 23:35 (bulut)** — iOS **1.1.0 (13) App Store Connect'te VALID**, TestFlight'ta denenebilir. Mağazada 1.0.0 hâlâ incelemede; 1.1.0, 1.0.0 onaylandıktan sonra Serkan'ın onayıyla gönderilecek.
- **23 Ara 2026 22:50 (bulut)** — YouTube'a (liste dışı) tanıtım videoları yüklendi: tr yatay Qk4LWVstlyo, en yatay cdBTEWl21RU, tr dikey A0Xmd-mkuxc, en dikey U4rgcRkKVfY. Dikey videoda son yazı artık panelin üstüne binmiyor. Play sayfasına tanıtım videosu eklendi (9 dil). iOS 1.1.0 (13) Codemagic'te derlendi/derleniyor. Mağazada yayına girince videolar "herkese açık" yapılacak.

### 2026-12-23 17:40 — Mağaza seti: iPad ve tablet (bulut)
- `magaza-uu11` dalı yenilendi: telefon + iPad 2064×2752 + Play tablet 1440×2560 (8 dil) + App Store önizlemesi (yazılar rafın altındaki boş şeritte). Play sayfasına yüklendi.
- Ekran turu: raf sahnelerinde taşlar inene kadar bekler (`Bekleme`).

### 2026-12-23 16:05 — 1.1.0 (3) Play'de, ana sayfa etiketleri (bulut)
- **1.1.0 (Android 3) Play kapalı testine yüklendi (15:52)**; iOS 13 yeni kodla derlendi, Mac kuyruğunda. Geniş pencere turu temiz (65 ekran × 3 boy, taşma 0).
- Ana sayfadaki "Çırak" ve "Bereket" etiketleri açık taş zeminde soluktu: altlarına lacivert hap (`UI/UUHome.cs` `PreChip`).
- Ekran turu: görüntü alınırken oyun durur (`tools/ci/ekran_turu.js`). `uu_magaza11.py … ipad` iPad + Play tablet görseli üretir.

### 2026-12-23 15:10 — iPad açıldı (bulut)
- **1.1.0 ile gelecek** (Serkan 13:51: "iPad içinde hangisi daha iyiyse öyle yapalım"). iOS 27 SDK `UIRequiresFullScreen`'i yok sayıyor, iPhone oyunları da iPad'de serbest boyutlu pencerede açılıyor, katlanan iPhone 4:3 ekranlı. Bu yüzden `UI/UUSutun.cs` eklendi: en/boy 0,76'dan geniş her pencerede oyun ortadaki dikey sütunda kalır, yanları oyunun bulanık manzarası (`Resources/Art/perde.jpg`) doldurur; dikey telefon ve dikey iPad değişmedi. iPad dört yöne döner, iPhone yalnız dikey (`Editor/UUIosPencere.cs`: Info.plist yönleri + ilk açılış ekranı oyunun kendi görseli, gri kare yok). Yatay açılış ve perde görselleri: `tools/art/genis.py`. Bulut ekran turu tek derlemede çok boyut gezer: `&boyut=540x1170,1032x1376,1024x768`.
- **Açılış görseli eklendi** (hiç yoktu): Hayri Usta + üç aynı karo + D&S amblemi.

### 2026-12-23 11:45 — Reklam görselleri (bulut, gece)
- 40 reklam görseli (5 fikir × 4 boy × tr/en) `cayocagi` deposunun `reklam-gorselleri` dalında `uu/`; videolar `videolar` dalında `uu_*`. Araçlar `cayocagi/tools/reklam_tum/`.
- Not: bu oyunda rozetler (`UUAchievements.Enabled=false`) ve hediye takvimi BİLEREK kapalı ("her oyunda aynı şey olmasın"). Karnedeki eski "11 rozet" satırı yanlıştı, düzeltildi.

### 2026-12-23 10:40 — 1.1.0 Play kapalı testinde (bulut, gece)
- **Play:** 1.1.0 (2) + 9 dilde yeni sayfa (8'er görsel, öne çıkan, simge) yüklendi (10:09). Görseller `magaza-uu11` dalında; metin `tools/magaza/metin.py`.
- **Apple:** 1.0.0 hâlâ incelemede; 1.1.0 kaydı ancak onaydan sonra açılabilir. iOS 13 Mac kuyruğunda (TestFlight).
- **Düzeltme:** Hayri Usta dükkân levhasının arkasında duruyor, alt menüde kısa "Günlük" etiketi, büyük yazıda gizlenen başlık (`UUBuyuk`), kurdele payı. Tablet turu temiz.
- **Reklam:** oynanabilir reklama App Store adresi (id6850544866), 40 reklam görseli yeni ekranlarla yenilendi.

### 2026-12-23 09:05 — 1.1.0 cilası (bulut, gece)
- **Simge:** nazarlı karo tutan Hayri Usta (`Icon/app_icon_1024.png`), Android katmanlı simge (`Editor/UUSimgeAndroid.cs`, `Icon/simge_*.png`, `tools/art/simge_android.py`).
- **Arayüz:** 8 dilde 360 ekran gözden geçirildi; portre çerçevesi, Haftanın Dükkânı levhası (`ui_levha`), hap çubuklar (`UUHap`), kurdele ortası, uzun dükkân adları, büyük yazı anında (`UUBuyuk`).
- **Ses:** ikinci oyun müziği `mus_game2` (bölümlere göre dönüşümlü), zincir/cam/çuval/müşteri sesleri.
- **Reklam:** oynanabilir reklam 6/7 dolu rafla başlar (`tools/reklam/`); yeni kare/dikey/yatay görseller; video kayıt senaryosu genişledi (`UUDebugTour.VideoRun`).
- **Mağaza:** `tools/magaza/uu_magaza11.py` (8 sahne × 8 dil), Play görsel alanları `tools/magaza/metin.py`. Ekranlar `main-mag` yan dalından çekilir (`&adim=mag_`).
- **Android:** Google yedeği yalnız oyun kaydını alır (`Editor/UUAdsSetup.cs` → `Yedek()`). Derlemeler: iOS 13, Android 2.


### 2026-12-23 07:50 — 1.1.0 (bulut, gece çalışması): engeller, müşteri, 500 bölüm, 16 dükkân, 8 dil
- **Oyun:** zincir (B16), altın karo (22), vitrin/çuval (30), cam (41), ip (61); bölüm içinde müşteri (B12'den itibaren üç bölümde bir; sipariş = +12 Akçe ve 8. raf gözü); Haftanın Dükkânı (15/40/80 üçlü = 60/120/260 Akçe, videoyla x2); 500 bölüm (ilk 5 yumuşak; bot kazanma oranı eskisiyle aynı ~0,32); 16 dükkânlı yolculuk; bedava Akçe 60 × 3/gün; büyük yazı; iCloud yedeği; 3 kademeli hatırlatma; sayfalı bölüm listesi; 100/250/500 ödülleri.
- **Görsel:** yeni tezgâh `bg_tezgah`, `ui_raf`, `ui_yuva`, engeller `ob_*`, müşteriler `mus_0..5`, dükkân simgeleri `dk_0..7` (`tools/art/yeni11.py`, kredi ElevenLabs).
- **Dil:** 8 dil; `Core/UULocEk.cs` ÜRETİLMİŞ (`tools/loc/ek_diller.py/.txt`).
- **Bölüm üretimi:** `dotnet tools/levels/out/levels.dll <son> <json> <rapor> <ilk>` → `birlestir.py`.
- Apple'da 1.0.0 incelemede (dokunulmadı); 1.1.0 hazırlanıyor. Ortak (gece, altı oyun): Firebase + Meta kayıtları açıldı, oyun olayları + çökme kaydı kodda; Google Ads duraklatıldı, Apple Ads günlük 2 $ (teklif 0,12 $); "Reklamları kaldır" TR fiyatı ₺99,99; Apple gizlilik beyanı "kimliğe bağlı" olarak düzeltildi; Play robotu (`dedemindeposu-ios` `yayin` dalı, `play/play.py`) kapalı teste AAB + mağaza sayfası + simge yükler. iOS yükleme: Codemagic elle, ya da GitHub Mac (kapasite azsa iş kuyrukta düşer, yeniden sıraya alınır).

### 2026-12-22 13:45 — Google kapalı testi ONAYLADI, testçiler başladı; Apple'a yeniden gönderildi
- Google Play: Kapalı test – Alpha ETKİN (1.0.0, kod 1). Testers Community'ye gönderildi (Starter, 15 testçi, 1 kredi; Serkan 5 kredi aldı ve onayladı 13:25). Katılım: https://play.google.com/apps/testing/com.dsco.ucteuc. ~5-7 Ocak: Play'de üretim başvurusu (AEA + Birleşik Krallık hariç).
- Apple: 1.0.0 derleme 8 (nargilesiz, izleme izni düzeltilmiş) + 5 ürün → WAITING_FOR_REVIEW (13:36). Onaydan sonra otomatik yayın.

### 2026-12-22 13:25 — GOOGLE PLAY İNCELEMESİNE GÖNDERİLDİ (kapalı test; Serkan onayladı 12:15)
- Mağaza girişi tr/en/de/az (metin, simge, öne çıkan, 6'şar görsel, video), YZ etiketi hepsinde. AAB 1 (1.0.0), hedef SDK 36, imza Pırıl Halı anahtarı (`imzali-ucteuc` dalı, `dedemindeposu`). Kapalı test – Alpha: 178 ülke, `testers-community@googlegroups.com`, geri bildirim dsco.studio@icloud.com. 19 değişiklik incelemede.
- 5 ürün etkin (`satin-al`; 2,99 / 4,99 / 0,99 / 2,99 / 6,99 USD; TR 184,99 / 309,99 / 60,99 / 184,99 / ...). AdMob AB rıza mesajı artık 10 uygulamada (iki yeni oyun × iOS/Android eklendi).
- KALAN: Google onaylayınca Testers Community kredisi (Serkan) → 14 gün/12 kişi → üretim başvurusu (AEA + Birleşik Krallık hariç).
- Tarayıcı betikleri: `tools/play/` (bkz. OKU.md).

### 2026-12-22 12:50 — Nargile kaldırıldı, gönderim geri çekildi, Play kaydı
- `es_kahve_05` nargileydi; Apple/Google "tütün yok" beyanıyla çeliştiği için mavi emaye kahve mangalıyla değiştirildi (ElevenLabs 190 kredi; kaynak /home/claude/uu_art/mangal*.png). Apple gönderimi (derleme 7) geri çekildi, yeni derlemeyle tekrar gönderilecek.
- Play Console kaydı açıldı: uygulama kimliği 4972670831659269405. Beyanlar Çay Ocağı ile aynı (Serkan onayladı 12:15). Android imzası: `dedemindeposu` deposu → Actions "AAB imzala" (Pırıl Halı anahtarı, Serkan onayladı).

### 2026-12-22 12:10 — APPLE İNCELEMESİNE GÖNDERİLDİ (Serkan: "Herşeyi sen yap", 10:56)
- 1.0.0 derleme 7 + 5 ürün ("6 Items Submitted"), onaydan sonra otomatik yayın. İnceleme notları `yayin/oyunlar.json` → `not`. Apple cihaz videosu isterse (2.1) Serkan iPhone'da çekecek.
- App Privacy ve ürünleri gönderime ekleme yalnız web'den yapılabiliyor (ürün sayfası → Add for Review → mevcut taslak).
- Android: `ucteuc` deposunda imza anahtarı gizli bilgileri YOK (22 Ara sınandı); Play kaydı açılmadı.

### 2026-12-22 11:30 — ATT düzeltmesi, beyanlar
- **Ret riski bulundu:** `DD_ATTRequest` hiçbir yerden çağrılmıyordu. `UUAds.AttAkisi`: Google onayından sonra, reklam SDK'sinden önce iOS izleme iznini oyun kendisi sorar. Derleme 6 GÖNDERİLMEYECEK, yeni derleme bekleniyor.
- App Store: yaş, içerik hakları ve App Privacy beyanı Çay Ocağı ile aynı verildi (Serkan onayladı 10:56). Kalan: yeni derleme + 5 ürünle birlikte incelemeye gönderim.

### 2026-12-22 12:55 — Mağaza kaydı, gerçek AdMob, YouTube (kullanıcı isteği: süreç otomatik)
- App Store Connect'te "Üçte Üç: Çarşı Eşleştirme" kaydı açıldı (tr birincil, com.dsco.ucteuc, SKU ucteuc). Bundan sonrası `dedemindeposu-ios` deposunun `yayin` dalındaki `yayin.py` ile yapılır (durum / hazirla / gonder; `istek.json` değişip push edilince çalışır).
- App Store: metinler (tr/en/de), görseller, video, 5 ürün, ücretsiz fiyat, 174 ülke ve derleme 6 bağlandı. KALAN: yaş + içerik hakları + App Privacy beyanı (Serkan onayı), sonra "gönder".
- AdMob iOS uygulaması ve iki birim açıldı: uygulama ~7146170182, geçiş /8039101955, ödüllü /7692965099 → `UUAds.cs` + `GoogleMobileAdsSettings.asset`. Android: uygulama ~8905461062, geçiş /9521052085, ödüllü /6936764110.
- Gizlilik/destek/tanıtım sayfaları: https://dsco-studio.github.io/ucteuc-bilgi/ (`tools/ci/site.py`); oyundaki gizlilik bağlantısı buraya.
- 6,9" ekran görüntüleri `magaza/out/ios69_*.jpg`, ürün inceleme görseli `magaza/out/iap.jpg`.
- YouTube D&S Co. kanalı (UCd0xCb-YyKmQ47q1lb6-Zlw), hepsi liste dışı: TR yatay KBQ-UZ3814U, TR dikey 3CNdxCj-2oY, EN yatay jndz8BWQevU, EN dikey j-UD74tjfF0.

### 2026-12-22 10:20 — Mağaza paketi tamam
- `magaza/out/`: ekran görüntüleri ZOR bölümlerle yeniden üretildi (iOS 1206×2622 ve Play 1080×1920, 6 sahne × 4 dil). Yazı/ortalama denetimi 4 dilde 0 sorun.
- `magaza/video/`: `ucteuc_<tr|en>_appstore.mp4` (886×1920, 29,6 sn), `_dikey.mp4` (1080×1920) ve `_yatay.mp4` (1920×1080), reklam sürümlerinde bitiş kartı var. Üretim: `tools/ci/video_yap.py` + `video_ayar.json`.
- Oynanabilir reklam: `tools/reklam/cikti/`. App Store kimliği belli olunca `yap.py` içindeki `IOS` satırı değiştirilip yeniden üretilecek.

### 2026-12-22 09:10 — Oynanabilir reklam ve video hattı
- Oynanabilir reklam bu oyuna özgü baştan yazıldı (`tools/reklam/`: 9 karoluk ısınma + dolu tezgâh + Hayri Usta'lı bitiş; TR/EN, genel/mraid/google/meta, ~0,8 MB). Eski halı şablonu kaldırıldı.
- `UUDebugTour.VideoRun` sahneleri yeniden yazıldı; `.github/workflows/video.yml` Unity'siz, hazır web derlemesinden kayıt alır (dal: `video-ucteuc-tr|en`).
- Web sürümü bilgisayar tarayıcısında taşıyordu, düzeltildi (`tools/ci/webgl_tam_ekran.py`).

### 2026-12-22 00:40 — Zorluk onaylandı; ödüller yeni zorluğa göre ayarlandı
- Kullanıcı telefonda denedi: "zorluk iyi." Bölüm üretim hedefleri (00:55 kaydı) kalıcı.
- Ödüller (`tools/sim/uu_ekonomi.py` ile): bölüm 30/48/80 (kolay/orta/zor+), yıldız 5/10/20, sepet takım×14, dükkân 300, kese 50, kutlama 400/800. Harcama fiyatları aynı.
  Simülasyon: biriktiren ~18.000 Akçe (150. bölüm); dikkatli harcayan ~3 kez, orta ~16 kez, dikkatsiz ~44 kez parasız kalıyor.
- iPhone paketi derleme 3 (zor bölümler) yayında; bu ödül ayarı henüz telefonda DEĞİL (sıradaki derlemede).

### 2026-12-22 00:55 — Bulut oturumu: zorluk büyük ölçüde artırıldı (kullanıcı geri bildirimi)
- KULLANICI (telefonda denedi): "oyun çok kolay, 5-10 kat daha zor olmalı; ilk 10 bölümü toplam 2 dakikada bitirdim."
- `tools/levels/Program.cs` hedefleri değişti, 150 bölüm yeniden üretildi (`Resources/Levels/levels.json`, `tools/levels/rapor.txt`; üretim ~8 dk):
  karo sayısı B1 15 · B2 24 · B3 36 · B5 48 · B9 75 · B10 99 · B30 105 · B150 162 (eskiden B10 ~33, B150 ~100); tür sayısı 4. bölümden itibaren 10–16; katman 4–6.
  Orta botun hedef kazanma oranı: B4–6 %70, B7–9 %60, sonrası normal %50, dalga %30, her 10. bölüm %15 (60'tan sonra %40/%22/%10). Eskiden %90 civarıydı.
  Bantlar yeniden tanımlandı (≥%60 kolay, ≥%40 orta, ≥%22 zor, altı çok zor): 9 kolay, 62 orta, 61 zor, 18 çok zor. Bölümler yine geriye doğru kurulduğu için çözülebilir.
- Günün Bulmacası / Usta modu (cihazda üretilen): 28–35 üçlü, 5 katman, 6 sütun (eskiden 16–23 üçlü, 4 katman).
- Güçlendiriciler daha erken açılıyor: Geri Al 2, Karıştır 3, Mıknatıs 4, Yan Tezgâh 5. bölüm (eskiden 5/8/12/16).
- Doğrulama: bot 1–144 arası 12 bölüm oynadı, hata yok (7 kazandı, 5 raf doldu). Ekranda B5, B10, B75, B150 görüldü; karolar sığıyor.
- DİKKAT: ekonomi yeni zorlukla yeniden ayarlanmadı. Simülasyonda harcayan oyuncu 18–66 kez parasız kalıyor; bölümler 3-4 kat uzadığı halde bölüm ödülü aynı. Kullanıcı yeni zorluğu onaylayınca ödüller yeniden ayarlanmalı.

### 2026-12-21 23:55 — Bulut oturumu: iPhone test kurulumu, site önizlemesi, mağaza görselleri ve metinleri
- **22 Ara 2026 08:40 (bulut)** — Tanıtım videosu sahneleri bu oyuna göre yazıldı (`UUDebugTour.VideoRun`: kısa bölüm + kazandın, dolu tezgâh + mıknatıs, çuvallar, dükkânlar, sepetler, ana sayfa). Web sürümü bilgisayar tarayıcısında ekrana sığmıyordu, düzeltildi (`tools/ci/webgl_tam_ekran.py`).
- **Site:** https://dsco-studio.github.io/ucteuc/ = oyunun kendisi (bu deponun `webgl` dalı, GitHub Pages; kullanıcı açtı), `indir/` = iPhone ad-hoc kurulum sayfası (kaynak `tools/ci/indir/`, her WebGL derlemesinde yayınlanır). Site deposuna konan kopya gereksizdi, silindi.
- **iOS ad-hoc IPA:** `derle.yml hedef=ios` → `ios-xcode` dalı → `dsco-studio/dedemindeposu-ios` deposunun **`ucteuc` dalı** (iş akışı `.github/workflows/ucteuc.yml`, Pırıl Halı'nın ASC anahtarlarını kullanır; main dalına dokunmaz) → sürüm etiketi `adhoc-ucteuc`, `UcteUc.ipa` (55 MB, 1.0.0 derleme 2). Paket kimliği `com.dsco.ucteuc` + bildirim yeteneği iş akışında ASC API ile Apple'a kaydedildi. TestFlight YOK (ASC'de uygulama kaydı yok). Ayrı `ucteuc-ios` deposu açılmadı.
- "Sipariş Defteri" adı **Müşteri Sepetleri** oldu (Pırıl Halı'da aynı adlı bölüm vardı; mekanik zaten farklıydı).
- **Mağaza:** `magaza/metinler.md` (4 dil; ad, alt başlık, kısa açıklama, tanıtım, anahtar kelime, açıklama; sınırlar betikle denetlendi). `tools/magaza/uu_magaza.py` → `magaza/out/`: iOS 1206×2622 ve Play 1080×1920, 6 görsel × 4 dil + Play öne çıkan görsel (TR/EN). Ekran görüntüleri yüksek çözünürlükte `?tasma=1&ekran=1&yavas=1` turundan (402×874 @3x).
- KİMSE DENEMEDİ: IPA'nın telefonda açılması; sesler; WebGL'in telefonda hızı.
- YAPILMADI: kullanılmayan eski panel kodlarının silinmesi; Android derlemesi (imza anahtarı yok); mağaza kayıtları, AdMob/Firebase (kullanıcı).

### 2026-12-21 20:40 — Bulut oturumu: ekonomi simülasyonu, çuvallı karolar (engel), Çırak/Bereket doğrulandı
- `tools/sim/uu_ekonomi.py` (yeni): `tools/levels/rapor.txt` kazanma oranlarıyla 3 oyuncu tipi × biriktiren/harcayan, 400'er koşu. İlk ayarda (bölüm başı ~105 Akçe) hiçbir oyuncu parasız kalmıyordu → ödüller düşürüldü: bölüm 18/26/38, yıldız 2/5/10, sipariş takım×8, dükkân 150, kese 30, kutlama 200/400. Yeni sonuç: biriktiren 150. bölümde ~8.300; orta harcayan ~2.300; dikkatsiz harcayan ~8 kez parasız kalıyor (reklam/satın alma baskısı). Harcama fiyatları değişmedi. Model varsayımlıdır (devam başarı oranı vb. tahmin).
- ENGEL: çuvallı karolar (`UUBoard`, `SackLevel=30`). Üstü kapalı karoların bir kısmı çuvalda başlar (lacivert karo + "?"), üstü açılınca eşya görünür. Oran 30. bölümde %10 → 150. bölümde %40; günün bulmacasında %20. Kural değişmediği için bölümler çözülebilir kalır; üretici/çözücü değişmedi. Seçim bölüm numarası + karo sırasından sabit. 30. bölümde tanıtım yazısı (`sack.intro`).
- Çırak/Bereket doğrulandı (`?ongu=1`): raf 8 yuva, 51 karodan 2 üçlü toplandı, stoklar düştü, seçim sıfırlandı.
- Son tur (çalışma 50823309482): 22 ekran × 4 dil TASMA/BINME/ORTA 0; bot 28–124 arası 17 bölüm (çuvallarla) 12 kazandı, 5 raf doldu, hata 0.
- EKSİK: Android/iOS derlemesi ve gerçek cihaz; mağaza ekran görüntüleri ve metinleri; kullanılmayan eski panel kodlarının silinmesi; ikinci bir engel türü (isteğe bağlı).

### 2026-12-21 19:10 — Bulut oturumu: hizalama turu, yeni sesler/müzik, EN logo, simge, bölüm öncesi güçlendiriciler
- KULLANICI UYARISI: "taşmalara dikkatli bakmıyorsun; ortalamaya da bak." → denetim üçe çıkarıldı (`Systems/UUDebugTour.cs`): `TASMA` (kesilen yazı), `BINME` (üst üste binen yazılar, çizilen harf kutularından), `ORTA` (pencere satırlarının ortası kart ortasından >10 birim kaçık). Tur: 21 ekran × 4 dil.
- Düzeltilenler: Çarşı (sol ikon kaldırıldı, Usta paketi yazısı sığdırıldı, 4 güçlendirici kartı tek sırada ortalı), dükkân açılış kartı (damga halkaya binmiyor, kart kısaldı), şerit başlıkları şeritten taşmıyor (`UUUI.Ribbon`), günlük kazanma düğmeleri ortalı, Ayarlar/İstatistik boşlukları, dükkân listesi başlığı ortalı, Nasıl Oynanır satır zeminleri, Sipariş Defteri konuşma balonu, DE dükkân metni kısaltıldı.
- SON TUR (çalışma 50807xxx, son derleme): TASMA 0, BINME 0, ORTA 0; bot örneklem (1–150, 7'şer) 22 bölüm: 19 kazandı, 3 raf doldu, hata 0.
- Sesler ve müzik bu oyuna özgü (ElevenLabs): `mus_menu` 75 sn, `mus_game` 90 sn, 11 efekt (tap, select, found, error, fail, win, star, coin, magnet, shuffle, buy). Eski oyunun 6 efekti silindi. KİMSE DİNLEMEDİ: kullanıcı kulağıyla onaylamalı.
- `logo_en.png` (TRIPLE BAZAAR) ve `Icon/app_icon_1024.png` üretildi; `UUEditor.Apply` simgeyi oradan alır.
- Bölüm öncesi güçlendiriciler: ana ekranda Oyna'nın iki yanında Çırak (20. bölüm, 150 Akçe, baştaki 2 üçlüyü toplar) ve Bereket (25. bölüm, 200 Akçe, raf 8 yuva). Stok `bStartWater`/`bStartWide`. Ekranda görüldü; SEÇİP OYNAMA DENENMEDİ.
- Kredi: müzik 1.237 + efekt 14 + 2 görsel 1.160 = 2.411.
- HÂLÂ EKSİK: engeller; ekonomi simülasyonu (fiyatlar tahmini); Android/iOS derlemesi ve gerçek cihaz denemesi; mağaza/AdMob/Firebase kayıtları; kullanılmayan eski panel kodlarının silinmesi; mağaza ekran görüntüleri.

### 2026-12-21 17:10 — Bulut oturumu: tam kontrol turu (taşma + bot), bölüm haritası yenilendi
- Test turu oyuna göre yeniden yazıldı (`Systems/UUDebugTour.cs`): `?tasma=1&ekran=1` = 20 ekran × 4 dil, taşan yazıları `TASMA|` satırıyla konsola yazar; `?bot=A-B` = bölümleri oyunun kendi tahtasında bot oynar (`BOT|` satırları) ve sonunda Sipariş Defteri'ni dener (`BOT_SIPARIS|`).
- SONUÇLAR (çalışma 50793332842 / 50797717537): taşma 0 (ilk turda 3 başlık taşıyordu, `UUModal.Title` kutuya sığdırıyor); bot 150 bölümün 150'sini hatasız yükledi ve oynadı: 133 kazandı, 17'sinde raf doldu (20 22 23 34 40 41 44 59 70 71 90 95 100 110 112 120 143; bot dikkatsiz oynar, bölümler çözülebilir üretilir), istisna 0, her bölüm sonunda tek pencere. Sipariş: 3 sipariş doldu, teslim +255 Akçe, sayaç 0→3.
- Bölüm haritası (`UI/UULevelMap.cs`) baştan yazıldı: 4×5 karo tezgâhı, yıldızlar, kilitler (eski çamaşır ipi kaldırıldı). Tahta kenar payı %90. İstatistikte çift satır silindi. Kutlama: 100. bölüm 400, son bölüm 800 Akçe; `mile.*150` metinleri. Günlük seri simgesi alev.
- EKRANDA GÖRÜLMEDİ: bölüm haritasının son başlık düzeltmesi (yalnız derlendi).
- HÂLÂ EKSİK: sesler/müzik eski oyundan; EN logo; uygulama simgesi; bölüm öncesi güçlendiriciler (Çırak, Bereket) arayüzde yok; engeller yok; ekonomi simülasyonu yok (fiyatlar tahmini); Android/iOS derlemesi alınmadı (imza anahtarı ve mağaza kayıtları yok); kullanılmayan eski paneller kodda duruyor (Albüm, Rozet, Hediye, Dükkânım, tanıtım kartları).

### 2026-12-21 15:40 — Bulut oturumu: Sipariş Defteri; her oyunda tekrarlanan bölümler kaldırıldı (kullanıcı kuralı)
- KULLANICI KURALI: "her oyunda aynı şeyleri koyma (albüm vs.)". Albüm, Hediye takvimi, Rozetler ve Dükkânım ana ekrandan kaldırıldı (kod duruyor, düğmeler `SetActive(false)`, `UUAchievements.Enabled=false`, kazanınca albüm kartı yok). Kodları ileride silinecek.
- YENİ, oyuna özgü: **Sipariş Defteri** (`Core/UUOrders.cs`, `UI/UUOrdersPanel.cs`). 3 müşteri siparişi; bulunulan dükkânın eşyasından 4–7 takım; bölümlerde o eşyanın her üçlüsü 1 takım (`UUBoard.MatchCo` → `UUOrders.OnMatch`); teslimde takım×15 Akçe, yerine yenisi gelir. Kayıt `uu1_ord0..2`, `uu1_ordN`. Ödül rakamı tahmini.
- Ana ekran rıhtımı 3 düğme: Çarşı, Siparişler, Günün Bulmacası. İstatistiklerden eski oyun satırları çıkarıldı.
- Sürüm 1.0.0 (`UUEditor.Apply`); eğitimde "üçlü kayboldu" yazısı artık ilk eşleşmede.
- Ekranda doğrulandı (çalışma 50787961852): ana ekran ve Sipariş Defteri açılıyor. DOĞRULANMADI: sipariş ilerlemesi ve teslim; sürüm/eğitim düzeltmesi (derlemeden sonra).

### 2026-12-21 15:05 — Bulut oturumu: pencere iskeleti, kazanma kartı, rozetler, ilk ekonomi ayarı
- Ortak pencere iskeleti: kemer tacı (`ui_kemer`) + sağ üstte tek çarpı, alttan kayarak açılma (`UUModal.BuildBase`, `UUUI.ShowModal/HideModal`). Panellerin eski ikinci çarpıları kaldırıldı (Ayarlar'da çift çarpı görünüyordu).
- `UUHowTo` 3 adımlı yeniden yazıldı; "Dükkânım" düğmesi gizli (içeriği hâlâ eski oyundan).
- Rozetler 11 rozete indirildi (`Core/UUAchievements.cs`), dükkân tanıtım metinleri 4 dilde yeniden yazıldı (`Core/UUJourney.cs`), `tools/loc/uu_metinler.py` → 291 anahtar.
- İlk ekonomi ayarı (simülasyon HENÜZ yok, tahmini): oyun içi güçlendirici 120/160/200/180 Akçe; 3'lü paket 290/380/430/480; devam 150→300→500; Akçe paketleri 1500/5000/15000; Usta paketi 4000; dükkân bitirme 300. Eski oyuncu hediyesi satırı silindi.
- Ekranda doğrulandı (WebGL, çalışma 50782764594): Bölüm 1 oynandı → kazanma kartı; "Raf doldu" penceresi; Ayarlar. Çift çarpı düzeltmesi bu derlemeden SONRA yapıldı, ekranda henüz görülmedi.
- Bilinen: eğitim balonu eşleşme olmadan "üçlü kayboldu" adımına geçiyor; sürüm yazısı 2.0.0 görünüyor (ProjectSettings 1.0.0, derleme betiği kontrol edilecek).
- Dosyalar: `UI/UUPanels.cs, UUShop.cs, UUHud.cs, UUOutOfMoves.cs, UUAlbum.cs, UUJourneyMap.cs, UUStatsPanel.cs, UUCollectionPanel.cs, UUUI.cs`, `Core/UUAchievements.cs, UUJourney.cs, UUSave.cs, UULoc.cs`, `Systems/UUAds.cs`.

### 2026-12-21 14:10 — Bulut oturumu: oyun ekranda çalışıyor; görünen her şey oyuna özgü olacak (kullanıcı kuralı)
- KURAL (kullanıcı, 12:49 ve 13:04): Pırıl Halı'dan ya da başka oyundan görünen HİÇBİR ŞEY kalmayacak; görseller, palet ve ekran düzenleri (iskelet) bu oyuna özgü olacak.
- WebGL derlemesi çalışıyor (derle.yml, hedef webgl → `webgl` dalı). Bulutta bakmak için: `webgl` dalını klonla, `python3 -m http.server`, Playwright + mobil kullanıcı aracısı (masaüstünde tuval 960x600 açılıyor). Adrese `?bolum=N` eklenince o bölümden başlar.
- Doğrulandı (başsız Chrome): ana sayfa, 1. bölümün baştan sona oynanması (dokun → raf → üçlü → kazanma kartı), 37. bölümde katmanlı tahta ve örtülü karoların kararması.
- Yeni arayüz takımı: `tools/art/uu_arayuz.py` (kodla; lacivert/altın/krem, çift çizgi, dikiş/halat yok) → ui_*, node_*, portrait_ring, divider, fx_*; `karo.png` + `karo_golge.png`. Palet `UUColors` değişti.
- 48 yeni ikon (4 sayfa, ~950 kredi): `tools/art/ikon_kes.py` eski ic_* dosyalarının tamamını siler, yenilerini yazar. Alet ikonları (brush, hose…) artık YOK.
- Yeni düzenler: `UI/UUHome.cs` (üstte ortada logo, Hayri Usta, lacivert dükkân levhası, geniş Oyna düğmesi, altta 6 düğmeli rıhtım), `UI/UUHud.cs` (ortada bölüm plakası, altta rıhtım: baştan + 4 güçlendirici), kazanma kartı (şerit + ışınlı yıldızlar; ipe asılı fotoğraf ve damga kaldırıldı).
- Duraklar dükkânlara çevrildi (`Core/UUJourney.cs` adlar/tanıtımlar 4 dil). Eski "su deposu" tanıtım kartı kapatıldı.
- HÂLÂ ESKİ DÜZENDE / BOZUK (sıradaki iş): Ayarlar, Çarşı, Harita (çarşı yolu), Albüm, Dükkânım (süs eşyaları halıya ait, görselleri yok), Günün Bulmacası kartı, Hediye takvimi, Rozetler, İstatistik, "Raf doldu" penceresi, Nasıl oynanır / tanıtım kartları (ic_brush arıyor). Kazanma kartının yeni hali ekranda henüz görülmedi. Sesler ve müzik hâlâ Pırıl Halı'dan. `logo_en` TR logonun kopyası. Yazı tipi Nunito.
- Harcanan kredi bugün toplam ~4.020 (17 görsel).

### 2026-12-21 12:30 — Bulut oturumu: tahta, raf, HUD ve ilk görseller
- Kullanıcı tüm adımlara ve kredi harcamasına toplu onay verdi (kahvaltıdayken çalışıldı).
- Silindi: `Core/UUCarpet.cs`, eski `Game/UUBoard.cs`, eski `UI/UUHud.cs`. Yeniden yazıldı: `Game/UUBoard.cs` (dünya uzayı karolar, örtülü karo kararması, rafa uçuş, üçlü patlama, yan tezgâh, Geri Al / Karıştır / Mıknatıs / Yan Tezgâh / Bereket / Çırak, ipucu), `UI/UUHud.cs` (4 güçlendirici; stok yoksa Akçe ile alır: 60/90/120/100), `Core/UULevels.cs` (levels.json okur, Usta modu ve günün bulmacası cihazda üretilir, bölüm → eşya görseli eşlemesi, `NoMix` benzeşen eşyalar).
- Geçiş uyumu için bırakılan köprüler (temizlenecek): `LevelDef.carpet/intro`, `Mech`, `UUCarpetArt`, `UUBoard.WaterFrac/WaterPack/AddWaterPack/C`, `UUSave.bWide/bBomb/bWater` (= Geri Al / Karıştır / Yan Tezgâh stokları).
- "Raf doldu" penceresi (`UI/UUOutOfMoves.cs`): reklamla 1 devam, Akçe ile 90 → 180 → 300; devam = raftan 3 eşya yan tezgâha.
- Metinler: `tools/loc/uu_metinler.py` içinde öğretici, raf doldu, güçlendirici adları güncellendi (288 anahtar). Geri kalan metinlerde hâlâ halı/Pamuk/jeton geçiyor.
- Görseller (ElevenLabs, gpt-image-2.5-sunburst, toplam ~3.070 kredi): 1 deneme sayfası (kullanılmadı), 8 eşya sayfası (4:3, saydam), Hayri Usta ifade sayfası, `bg_home`, `bg_tezgah`, logo. Kaynak PNG'ler bulutta `/home/claude/uu_art`; kesim aracı `tools/art/esya_kes.py` → `Resources/Art/es_<dükkân>_<00..11>.png`. Usta ifadeleri şimdilik `pamuk_*` adlarıyla; `logo_en` geçici olarak TR logonun kopyası.
- `Editor/UUEditor.cs` "Bölümleri doğrula": bot 30 denemede çözemezse uyarır.

### 2026-12-21 12:10 — Bulut oturumu: kural çekirdeği ve bölüm fabrikası
- `Core/UURules.cs` (Unity'siz): `UUGame` (örtülme, 7'li raf, eşleşme, Geri Al, Yan Tezgâh, Mıknatıs, kapasite), `UUOyuncuBot` (insan modeli + ipucu), `UUGen` (yerleşim, geriye doğru tür dağıtımı, çözülebilir Karıştır).
- `tools/levels/Program.cs` + `derle.sh` (NuGet'siz Roslyn): `dotnet out/levels.dll 150 <json> <rapor>`; `dotnet out/levels.dll test` öz sınama (300/300 tutarlı).
- 150 bölüm üretildi → `Resources/Levels/levels.json` (alanlar n, c kapasite, b bant, t [x,y,z,tür]). Bantlar: kolay 93, orta 42, zor 14, çok zor 1 civarı; ayrıntı `tools/levels/rapor.txt` (3 oyuncu tipinin kazanma oranı).
- Zorluk dalgası: 1–4 öğretici, 5–9 çok kolay, sonra 3 kolay / 2 orta / 1 kolay, her 10. bölüm zor (30'dan önce %60, sonra %45 hedef).
- Tür numaraları henüz dükkân eşya setine bağlanmadı (0..15 indis).

### 2026-12-21 11:50 — Bulut oturumu: depo kuruldu, iskelet çatallandı
- `dsco-studio/ucteuc` (herkese açık) açıldı. `dedemindeposu/PirilHali` → `UcteUc/` kopyalandı; halıya özgü görseller (Carpets, Obj, Shop, cust_, node_, pamuk_, bg_ …) ve Marka klasörü alınmadı.
- Ad değişimi: `PH*` → `UU*`, `PirilHali` → `UcteUc`, paket `com.dsco.ucteuc`, kayıt öneki `uu1_`, IAP kimlikleri `com.dsco.ucteuc.{noads,master,akce_small,akce_medium,akce_large}`.
- AdMob kimlikleri Google TEST kimliklerine çevrildi; Meta kimlikleri boşaltıldı; Pırıl Halı'nın Firebase dosyaları silindi.
- Tip denetimi (ios + editor) hatasız. Oyun kodu hâlâ halı oyunu: sıradaki iş çekirdeğin değiştirilmesi.
