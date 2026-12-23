# Vızır: Kelime Uçuşu — Claude için çalışma talimatı

> Her oturumun başında oku. Güncel durum ve değişiklik günlüğü: `PROJE_DURUMU.md`.

## Zorunlu kurallar
1. Kullanıcıyla her zaman Türkçe konuş (Serkan Karahan, D&S Co.). Kullanıcının yapacağı işler tek adımlık, basit anlatılır.
2. Her değişiklikten sonra `PROJE_DURUMU.md` güncellenir (günlüğün en üstüne tarih-saat + ne yapıldı + hangi dosyalar).
3. Ücret, mağaza gönderimi, silme, büyük karar: önce sor. Şifre, API anahtarı, imza anahtarı, beyan seçimleri ve gönderim kullanıcıda. `gizli/` git'e girmez.
4. Mağaza dili: "Candy", "Crush", "Saga" yok; "yüzlerce bölüm" denir.
5. Bilgisayarın sesi asla açılmaz.
6. Görünen her şey bu oyuna özgüdür; diğer oyunlardan görsel, palet, ekran düzeni alınmaz. Albüm, rozet, hediye takvimi, günlük bulmaca YOK.

## Oyun
TR "Vızır: Kelime Uçuşu", EN/DE/ES "Winged Words" (23 Ara 2026'ya kadar "Beeline"; Bumble'ın oyunları da kapsayan markası olduğu için bırakıldı, bir daha kullanılmaz). Maskot: yeşil fularlı arı Vızır. Paket `com.dsco.vizir`, ön ek `VZ`, ad alanı `Vizir`, kayıt öneki `vz1_`. Para: bal.
Altıgen harf çayırı: arı bir harfin üstünde durur; kelime O HARFLE başlar, komşu gözlerden geçer, geçilen gözler bal dolar (bir daha kullanılmaz), arı son harfte kalır.
Amaç: uçuş (kelime) hakkı bitmeden bütün çiçekler. Öğeler: mum (9), gonca (21, 5+ harf), joker polen (36), kovan (56, son kelime kovanda). İkinci mod: Uzun Uçuş (nektar, bitmeyen alan).

## Klasörler
- `Vizir/Assets/Vizir/Scripts`: `Core/VZRules.cs` (kurallar + çözücü, Unity'siz; üretici de bunu kullanır), `VZLevels`, `VZLoc` (TR+EN elle), `VZSave`; `Game/VZOyun.cs` (tahta); `UI/VZEv`, `VZPaneller`, `VZUI`; `VZApp.cs`; `Systems/`.
- `tools/kelime`: `sozluk.py` (kabul ve yaygın listeler), `tr_secme.txt`/`en_secme.txt` (bölümlerde kullanılan elle seçilmiş kelimeler), `yasak.py`.
- `tools/levels`: `derle.sh` → `dotnet out/levels.dll tr 300 <Levels/tr.txt> <rapor>` (300 bölüm ~5 sn; sınır "insan botu" kazanma oranına göre).
- `tools/art/yap.py <kaynak>`: görselleri keser ve arayüz parçalarını çizer. `tools/ci`: web, video, kurulum sayfası.
- `.github/workflows/derle.yml`: webgl / android / ios / ekran / video. Çıktı dalları `vizir-*` (bu proje şimdilik `dsco-studio/ucteuc` deposunun `vizir` dalında).

## Test
Web adresine: `?tasma=1&ekran=1` (yazı/ortalama denetimi), `?bot=1-300-7&bdil=en`, `?video=1&vlang=tr`, `?bolum=37`, `?dil=en`.
Tip denetimi: `/home/claude/unityref/derle_kontrol.sh <Assets> <ios|android|webgl|editor>`.
