# Pati Vapuru — proje durumu

**Ad:** çalışma adı TR "Pati Vapuru", EN "Cat Ferry" (kesinleşmedi) · Paket `com.dsco.pativapuru` · Sürüm 1.0.0
**Depo:** şimdilik `dsco-studio/ucteuc` deposunun `pati` dalı. Dal 22 Ara 2026'da `vizir` dalından açıldı; oyun kodu, görseller, sesler, bölümler yeniden yapıldı (yalnız reklam/satın alma/bildirim/derleme altyapısı ortak).

## Hazır
- Kurallar, çözücü, 400 bölüm (hepsi çözülebilir, `tools/levels/rapor.txt`), sonrası renk karıştırmalı devam.
- 3B modeller (Blender, bulutta), Kedi Sahili 5×5 yapı, arayüz, 7 dil, 24 ses + 2 müzik + liman ambiyansı (ElevenLabs ~1.250 kredi, Serkan onayladı 22 Ara 14:18).

## Yapılacaklar
- [x] İlk ekran turu ve düzeltmeler
- [x] Bot turu (kural = görüntü), yardımcılar, devam akışı
- [x] Uygulama ikonu, açılış görseli, logo
- [ ] iPhone test kurulumu (site), Android AAB
- [ ] SORULACAK: kesin ad; mağaza kayıtları, AdMob, görseller/videolar, gönderim

## Değişiklik günlüğü
- **22 Ara 2026 19:25 (bulut)** — Hızlı dokunuşta sıradaki vapurun, kalkış sırası bekleyen vapurun üstüne binmesi düzeltildi (`PVOyun.gor`: seritte fiziksel duranlar). Bot yardımcılarla 9/9. Site güncel; iOS ad-hoc işi macOS makinesi bekliyor (`dedemindeposu-ios` run 51105485023).
- **22 Ara 2026 18:45 (bulut)** — 7 dilde ekran turu temiz (taşma 0; `secim` BINME ve `kazandin` ORTA satırları yanlış alarm). Bot toplam 43 bölüm: hepsi kazanıldı, görüntü = kural. 2. bölüm elle yazıldı (bağlama yerini öğretir; `Program.cs` üretirken de korur). Site: https://dsco-studio.github.io/pativapuru/ (noindex; `/oyna/`, `/indir/`). iOS ad-hoc: `dedemindeposu-ios` `pati` dalı; `macos-15-intel` iki kez "not acquired" → `macos-15`. Denenmeyen: gerçek cihazda ses, titreşim, hız, reklam (test kimlikleri), satın alma.
- **22 Ara 2026 17:35 (bulut)** — İlk ekran turları incelendi ve düzeltildi: model yüz yönü (üçgen sırası), parlaklık, "Z" simgesi, üst üste kalkış, **halka kilitlenmesi** (yeniden kalkan vapur eski takipçisini durduruyordu → `PVVapurG.Onum`). Bot: 20/20 bölüm + 5/5 yardımcılı bölüm kazanıldı, görüntü = kural; kaybet → +1 yer → devam akışı doğru. Yazı taşması tr/de/fr'de 0. Logo (`tools/art/cikti`), site sayfaları (`tools/ci/site.py`), iOS ad-hoc dalı (`dedemindeposu-ios` → `pati`). Yapı fiyatları yükseltildi.
- **22 Ara 2026 15:05 (bulut)** — Proje kuruldu: kurallar, bölümler, 3B motor, oyun ekranı, ana ekran, paneller, sesler; ilk CI derlemesi.
