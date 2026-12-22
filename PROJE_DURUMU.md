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
- [ ] Mağaza görselleri (7 dil), videolar
- [ ] App Store Connect kaydı (Serkan'ın yerleşik tarayıcıda Apple girişi gerekiyor), Play Console kaydı (beyanlar için onay)
- [ ] SORULACAK: incelemeye gönderim

## Değişiklik günlüğü
- **22 Ara 2026 20:10 (bulut)** — **AdMob:** iOS uygulama `~5156722085` (geçiş `/2231175848`, ödüllü `/7271749531`), Android `~1109665869` (geçiş `/8843676491`, ödüllü `/1848032466`); kimlikler `PVAds.cs` + `GoogleMobileAdsSettings`'te, AB onay mesajı 12 uygulamayla yeniden yayınlandı. **Kedi görünümü:** desen artık piksel başına gölgelendiricide (`PVOyuncak` `_Desen`, `Tuy()`), kedi örgüsü 3.000 üçgen; su köpüğündeki yatay çizgi titremesi giderildi (`PVEfekt` Offset + yükseklik), köpük rengi maviye çekildi. **Mağaza:** `tools/magaza/metin.py` (7 dil → `magaza/metinler.md`, `play.json`), `tools/magaza/ciz.py` + `pv_magaza.py` (görseller), test adresi `?sahne=58:9:0.6,ev:1:10,kz:149&vlang=tr&bek=16`. **Oynanabilir reklam:** `tools/reklam/{ciz,yap}.py`, `sablon.html` → `cikti/`. `yayin` aracına `pati` eklendi (kayıt açılınca `hazirla` çalışır). Apple oturumu kapandığı için kayıt bekliyor.
- **22 Ara 2026 19:25 (bulut)** — Hızlı dokunuşta sıradaki vapurun, kalkış sırası bekleyen vapurun üstüne binmesi düzeltildi (`PVOyun.gor`: seritte fiziksel duranlar). Bot yardımcılarla 9/9. Site güncel; iOS ad-hoc işi macOS makinesi bekliyor (`dedemindeposu-ios` run 51105485023).
- **22 Ara 2026 18:45 (bulut)** — 7 dilde ekran turu temiz (taşma 0; `secim` BINME ve `kazandin` ORTA satırları yanlış alarm). Bot toplam 43 bölüm: hepsi kazanıldı, görüntü = kural. 2. bölüm elle yazıldı (bağlama yerini öğretir; `Program.cs` üretirken de korur). Site: https://dsco-studio.github.io/pativapuru/ (noindex; `/oyna/`, `/indir/`). iOS ad-hoc: `dedemindeposu-ios` `pati` dalı; `macos-15-intel` iki kez "not acquired" → `macos-15`. Denenmeyen: gerçek cihazda ses, titreşim, hız, reklam (test kimlikleri), satın alma.
- **22 Ara 2026 17:35 (bulut)** — İlk ekran turları incelendi ve düzeltildi: model yüz yönü (üçgen sırası), parlaklık, "Z" simgesi, üst üste kalkış, **halka kilitlenmesi** (yeniden kalkan vapur eski takipçisini durduruyordu → `PVVapurG.Onum`). Bot: 20/20 bölüm + 5/5 yardımcılı bölüm kazanıldı, görüntü = kural; kaybet → +1 yer → devam akışı doğru. Yazı taşması tr/de/fr'de 0. Logo (`tools/art/cikti`), site sayfaları (`tools/ci/site.py`), iOS ad-hoc dalı (`dedemindeposu-ios` → `pati`). Yapı fiyatları yükseltildi.
- **22 Ara 2026 15:05 (bulut)** — Proje kuruldu: kurallar, bölümler, 3B motor, oyun ekranı, ana ekran, paneller, sesler; ilk CI derlemesi.
