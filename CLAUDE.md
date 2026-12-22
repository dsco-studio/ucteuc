# Pati Vapuru — Claude için çalışma talimatı

> Her oturumun başında oku. Güncel durum ve değişiklik günlüğü: `PROJE_DURUMU.md`. Kurallar ve sayılar: `TASARIM.md`.

## Zorunlu kurallar
1. Kullanıcıyla her zaman Türkçe konuş (Serkan Karahan, D&S Co.). Kullanıcının yapacağı işler tek adımlık, basit anlatılır.
2. Her değişiklikten sonra `PROJE_DURUMU.md` güncellenir (günlüğün en üstüne tarih-saat + ne yapıldı + hangi dosyalar).
3. Kredi harcayan görsel/ses önce maliyetiyle sorulur. Ücret, mağaza kaydı/gönderimi, silme, büyük karar: önce sor. Şifre, API anahtarı, imza anahtarı kullanıcıda. `gizli/` git'e girmez.
4. Mağaza dili: "Candy", "Crush", "Saga" yok; "yüzlerce bölüm" denir.
5. Bilgisayarın sesi asla açılmaz.
6. Görünen her şey bu oyuna özgüdür; diğer oyunlardan görsel, palet, ekran düzeni alınmaz. Albüm, rozet, hediye takvimi, günlük bulmaca YOK.

## Oyun
Çalışma adı TR "Pati Vapuru", EN "Cat Ferry" (kesin ad kullanıcıya sorulacak). Paket `com.dsco.pativapuru`, ön ek `PV`, ad alanı `PatiVapuru`, kayıt öneki `pv1_`. Para: balık. Karakter: Kaptan Tekir.
3B (URP, ortografik kamera). Vapura dokun → Boğaz halkasını döner, iskelelerin önündeki kendi renginden kedileri alır; dolunca düdük çalıp gider, dolmazsa bağlama yerine döner; yer kalmazsa bölüm biter.

## Klasörler
- `PatiVapuru/Assets/Pati/Scripts`: `Core/PVKural.cs` (kurallar + çözücü + insan botu, Unity'siz; üretici de bunu kullanır), `PVBolumler`, `PVSave`, `PVLoc` (ÜRETİLMİŞ: `tools/loc/pv_metinler.py`, 7 dil);
  `Game/PVOyun.cs` (tahta: dokunuş anında kural çözülür, görüntü bilet sırasıyla oynatır); `Gor/` (model yükleyici, su/kamera, parçacık, kedi, vapur); `UI/` (`PVHud`, `PVPaneller`, `PVEv` = Kedi Sahili, `PVEtiket`); `Systems/`.
- `Resources/Model/*.bytes`: Blender'dan (`tools/art/model`, `disa.py` + `disa2.py`). Bulutta `pip install bpy` yeter. İkonlar `ikon.py` → `yerlestir.py`; arayüz parçaları `arayuz.py` (cairo).
- `tools/levels`: `derle.sh` → `dotnet out/levels.dll 400 <Levels/bolumler.txt> <rapor>` (~4 dk). Zorluk = insan botu kazanma oranı.
- `tools/ses`: ham ElevenLabs sesleri + `isle.py`. `.github/workflows/derle.yml`: webgl / android / ios / ekran / video; çıktı dalları `pati-*` (proje şimdilik `dsco-studio/ucteuc` deposunun `pati` dalında).

## Test
Web adresine: `?tasma=1&ekran=1[&diller=tr,de][&kisa=1]` (yazı/ortalama denetimi + görüntü), `?bot=1-400-9&hiz=4[&yard=1]` (kural-görüntü eşitliği), `?video=1&vlang=tr`, `?bolum=37`, `?dil=en`.
Tip denetimi: `/home/claude/unityref/derle_kontrol.sh <Assets> <ios|android|webgl|editor>`.
