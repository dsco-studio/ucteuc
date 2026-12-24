# Üçte Üç — Claude için çalışma talimatı

> Her oturumun başında oku. Güncel durum ve değişiklik günlüğü: `PROJE_DURUMU.md`. Tasarım: `TASARIM.md`
> (canlı plan belgesi: https://claude.ai/artifact/19PaGU5xo1r9SqX9xnVLvR).

## Zorunlu kurallar
1. Kullanıcıyla her zaman Türkçe konuş (Serkan Karahan, D&S Co.). Kullanıcının yapacağı işler tek adımlık, basit anlatılır.
2. Her değişiklikten sonra `PROJE_DURUMU.md` güncellenir (günlüğün en üstüne tarih-saat + ne yapıldı + hangi dosyalar).
3. Kredi harcayan hiçbir görsel/ses onay almadan üretilmez: önce maliyet söylenir, onay beklenir.
4. Ücret, mağaza gönderimi, silme, büyük karar: önce sor. Şifre, API anahtarı, imza anahtarı, beyan seçimleri ve
   "Submit for Review" kullanıcıda. `gizli/` asla git'e girmez.
5. Mağaza dili: "Candy", "Crush", "Saga" yok; "yüzlerce bölüm" denir.
6. Bilgisayarın sesi asla açılmaz.
7. Görünen her şey bu oyuna özgüdür: başka oyunlardan (Pırıl Halı, Çay Ocağı, Lokum Ustası) görsel, palet ya da ekran düzeni alınmaz.

## Oyun
Üçte Üç: Çarşı Eşleştirme (EN: Triple Bazaar: Tile Match). 2D katmanlı karo, 7 yuvalı raf, üçlü eşleştirme; sayaç ve can yok.
Paket kimliği `com.dsco.ucteuc`, ön ek `UU`, ad alanı `UcteUc`, kayıt öneki `uu1_`. Oyun parası: Akçe. Karakter: Hayri Usta.

## Klasörler
- `UcteUc/` — Unity 6000.6.12f1 (Universal 2D/URP, yeni Input System). Oyun: `UcteUc/Assets/UcteUc/`.
- `tools/` — `levels` (üretici, çözücü, bot; Unity'siz `dotnet`), `loc/uu_metinler.py` (4 dil → `Core/UULoc.cs`, ÜRETİLMİŞ dosya),
  `art`, `reklam` (oynanabilir reklam şablonu), `ci`, `sim` (ekonomi).
- `.github/workflows/derle.yml` — hedefler: webgl / android / ios / ekran / video. Unity işleri tek tek koşar.

## Durum notu (önemli)
Bu depo 21 Ara 2026'da Pırıl Halı'dan çatallandı. Oyun çekirdeği yenilendi: `Core/UURules.cs` (kurallar, Unity'siz),
`Core/UULevels.cs`, `Game/UUBoard.cs`, `UI/UUHud.cs`. Paneller (Çarşı, albüm, yolculuk, tanıtım kartları) iskelet olarak
duruyor ama İÇERİKLERİ hâlâ halı oyununa ait; geçiş köprüleri PROJE_DURUMU günlüğünde listeli.
Reklam kimlikleri Google TEST kimlikleri; Firebase/Meta yapılandırması yok (kayıtlar açılınca eklenecek).
Eşya görselleri: `Resources/Art/es_<dükkân>_<nn>.png` (8 dükkân × 12), kesim `tools/art/esya_kes.py`.
Bölümler: `tools/levels/derle.sh` → `dotnet tools/levels/out/levels.dll 150 <json> <rapor>` → `Resources/Levels/levels.json`.
Zorluk değişirse müşteri (8. göz) dahil ölç: `dotnet tools/levels/out/levels.dll olc <levels.json> 400 <csv>`. Usta ve günlük tahtalar `Resources/Levels/tohum.txt` tohumlarından gelir (`levels.dll tohum`); `UULevels.UstaTakim/GunTakim` ile `Program.cs` aynı kalmalı.

## Tuzaklar (önceki oyunlardan)
- Bulutta tip denetimi: `/home/claude/unityref/derle_kontrol.sh <Assets> <ios|android|webgl|editor>`.
- `UUUI` fabrika adları `Img/Txt/Btn`. SpriteMask içindeki yarı saydam sprite opak çizilir. `Sprite.Create` 1 px dokuda `FullRect`.
- Doğrusal renk uzayında üst üste yarı saydam UI soluk görünür: katmanları Python'da önceden birleştir.
- Play açıkken dosya yazma/derleme yapma. Android Resolver elle çağrılmaz. WebGL'de reklam SDK'sı kapalı.
- iOS: izleme beyanı varsa ATT oyun içinden açıkça istenir; Meta SDK çerçeveleri `Unity-iPhone` hedefine de gömülür.
- Toplu ad değişiminde `find`/`mv` komutlarını HER ZAMAN mutlak yol ve `set -e` ile çalıştır (yanlış klasörde çalışırsa başka depoyu bozar).

## 2.0 notları (dal `uu3`, 3B "ahşap oyuncak çarşı")
- Oyun 3B: `Scripts/Gor` (UUModel, UUDunya, UUKaroG, UUSokak, UUEv, UUEfekt, UUDuzen) + `Game/UUBoard.cs` + `UI/UUHud.cs`. SpriteMask / 1 px sprite tuzakları 1.x içindir.
- `Resources/Shader/UU{Ortak.hlsl,Nesne,Ortu}`, `Resources/Model/*.bytes`, `Resources/Kabart/*.png`, `Resources/Doku/*.png` ÜRETİLMİŞ dosyalardır: kaynak `tools/art3` (`gl/*.glsl`, `uu_*.py`, `kabart.py`, `doku_uu.py`), çevirici `cevir_uu.py`. Elle düzenleme. `UUKaro`, `UUEsya`, `UUEfekt`, `UUCam` gölgelendiricileri elle yazılır.
- Gölgelendiricide dizi, döngü ve taşabilecek dinamik indeks YOK (iPhone'da ekran donar). Karo/eşya/raf/engel `Graphics.RenderMeshInstanced` ile çizilir (`UUKaroG`); örnek başına veri `_Ek`.
- Kamera yatayın 60° altı; dünya z'si 1/sin60 gerilir. Ekran ↔ dünya yalnız `UUDunya.Ekr / Ekrana` ile. HUD ve dünya dikey yerleri aynı `UUDuzen` sayılarından alır; HUD'a ayrı sabit yazma.
- Yeni eşya resmi eklenince `tools/art3/kabart.py` ile kabartması da üretilir (yoksa karoda koyu kare çıkar).
- Açılış resmi: `python3 tools/art3/uu_acilis.py` (standart ölçüler betiğin başında); `perde` komutu geniş pencerenin yan resmi.
- Deneme: `?test=1` + `UUTest` komutları; ekran turu `?tasma=1`. Bölüm verisine (`levels.json`) bu dalda dokunma, zorluk ayrı dalda ölçülür (`uu3-zorluk`).
