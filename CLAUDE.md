# Misafir Geliyor! — Claude için çalışma talimatı

> Her oturumun başında oku. Güncel durum ve değişiklik günlüğü: `PROJE_DURUMU.md`. Kurallar ve sayılar: `TASARIM.md`.

## Zorunlu kurallar
1. Kullanıcıyla her zaman Türkçe konuş (Serkan Karahan, D&S Co.). Kullanıcının yapacağı işler tek adımlık, basit anlatılır.
2. Her değişiklikten sonra `PROJE_DURUMU.md` güncellenir (günlüğün en üstüne tarih-saat + ne yapıldı + hangi dosyalar).
3. Kredi harcayan görsel/ses önce maliyetiyle sorulur. Ücret, mağaza kaydı/gönderimi, silme, büyük karar: önce sor. Şifre, API anahtarı, imza anahtarı kullanıcıda. `gizli/` git'e girmez.
4. Mağaza dili: "Candy", "Crush", "Saga" yok; "yüzlerce bölüm" denir. Bilgisayarın sesi asla açılmaz.
5. Görünen her şey bu oyuna özgüdür; diğer oyunlardan görsel, palet, ekran düzeni alınmaz. Albüm, rozet, hediye takvimi, günlük bulmaca YOK.

## Oyun
TR "Misafir Geliyor!", EN "Guests Are Coming!". Paket `com.dsco.misafir`, ön ek `MG`, ad alanı `MisafirGeliyor`, kayıt öneki `mg1_`. Para: altın (kurdeleli çeyrek). Karakter: Anne.
3B oda; misafir gelmeden dağınık eşyaları sepetlere topla, sepeti olmayanı dolaba tık. Dolap dolar ve hamle kalmazsa patlar.

## Klasörler
- `MisafirGeliyor/Assets/Misafir/Scripts`: `Core/MGKural.cs` (kurallar, Unity'siz; üretici de kullanır), `MGBolumler`, `MGSave`, `MGEsya` (ÜRETİLMİŞ: `tools/art3/esya_yaz.py`), `MGLoc` (ÜRETİLMİŞ: `tools/loc/mg_metinler.py`, 7 dil);
  `Game/MGOyun.cs` (tahta: dokunuşta kural çözülür, görüntü zaman çizgisiyle oynatılır), `Game/MGYigin.cs` (yığın, dokunma ışını, düşme); `Gor/` (model, kamera, yükseklik haritası, oda, misafir, parçacık); `UI/`; `Systems/`.
- `tools/art3`: modeller Python'da (`mgkit.py` kit, `mg_esya.py`, `mg_oda.py`, `mg_kisi.py`), atlas `doku_mg.py`, oda dokuları `doku_oda.py`, gölgelendirici kaynağı `gl/*.glsl` → `cevir_mg.py`; arayüz `arayuz_mg.py` + `arayuz2_mg.py`; hepsini projeye koyan `yerlestir.py`. Önizleme: `dizi.py`, `portre.py`, `sahne_oda.py` + `hud.py`.
- Bölümler: `tools/art3/uret.py <ham.json> 1 N` (MuJoCo fiziği) → `tools/levels/derle.sh` → `dotnet out/levels.dll sec <ham.json> <bolumler.bytes> <rapor>`.
- `esya_tablo.py` sırası = eşya kimliği. Eşya eklenince: model → `esya_yaz.py` → `yerlestir.py` → bölümler yeniden.

## Test
Tip denetimi: `/home/claude/unityref/derle_kontrol.sh <Assets> <ios|android|webgl|editor>`. Web: `?test=1` + `SendMessage('Sinama','Komut','bolum 12')`, `?tasma=1`, `?bot=1-60&hiz=4`.

## Tuzaklar
- Gölgelendiricide dizi, döngü, parça atma YOK (iPhone'da ekran donar); `cevir_mg.py` denetler.
- `MGOlay` = ölçüm olayları, `MGSonuc` = kuralın hamle sonuçları.
- Reklam kimlikleri Google TEST kimlikleri; Firebase yapılandırması yok (kayıtlar açılınca eklenecek).
