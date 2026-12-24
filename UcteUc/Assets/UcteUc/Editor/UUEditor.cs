using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Callbacks;
using UnityEngine;

namespace UcteUc.EditorTools
{
    // Gorseller: sikistirmasiz, mipmap yok, 2'nin kuvvetine olceklenmez.
    // Sesler: kisa efektler bellege acilir, ambiyans akistan calinir.
    public class UUImporter : AssetPostprocessor
    {
        const string ArtPath = "Assets/UcteUc/Resources/Art/";
        const string AudioPath = "Assets/UcteUc/Resources/Audio/";

        // 2.0: Resources/Doku (dunya dokulari) ve Resources/Kabart (esya kabartmalari). Renk tasimayanlar dogrusal okunur.
        void DokuAyar(TextureImporter ti)
        {
            string d = Path.GetFileNameWithoutExtension(assetPath); bool kab = assetPath.Contains("/Kabart/"), renk = d == "ortam" || d == "cerez" || d == "parca", dolgu = kab || d == "lale" || d == "parca";
            ti.textureType = TextureImporterType.Default; ti.sRGBTexture = renk; ti.mipmapEnabled = true; ti.alphaIsTransparency = d == "parca"; ti.alphaSource = TextureImporterAlphaSource.FromInput; ti.npotScale = TextureImporterNPOTScale.None; ti.filterMode = d == "lale" || d == "ortam" ? FilterMode.Trilinear : FilterMode.Bilinear; ti.anisoLevel = 1; ti.maxTextureSize = 1024;
            ti.wrapMode = dolgu ? TextureWrapMode.Clamp : TextureWrapMode.Repeat; if (d == "ortam") { ti.wrapModeU = TextureWrapMode.Repeat; ti.wrapModeV = TextureWrapMode.Clamp; }
            ti.textureCompression = d == "ortam" || d == "gurultu" ? TextureImporterCompression.Uncompressed : TextureImporterCompression.CompressedHQ;
        }

        void OnPreprocessTexture()
        {
            if (assetPath.StartsWith("Assets/UcteUc/Resources/Doku/") || assetPath.StartsWith("Assets/UcteUc/Resources/Kabart/")) { DokuAyar((TextureImporter)assetImporter); return; }
            if (!assetPath.StartsWith(ArtPath)) return;
            var ti = (TextureImporter)assetImporter;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 100;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            ti.npotScale = TextureImporterNPOTScale.None;
            // buyuk arka planlar ve koleksiyon onizlemeleri sikistirilir (uygulama boyutu); geri kalan her sey kayipsiz
            string file = Path.GetFileName(assetPath);
            bool big = file.StartsWith("bg_") || file.StartsWith("thumb_") || file.StartsWith("map_") || file.StartsWith("acilis_") || file.StartsWith("hali_") || file.StartsWith("d_") || file.StartsWith("pamuk_") || file.StartsWith("logo_") || file.StartsWith("perde");   // v2.0: harita duraklari, halilar, dukkan
            ti.textureCompression = big ? TextureImporterCompression.CompressedHQ : TextureImporterCompression.Uncompressed;
            ti.filterMode = FilterMode.Bilinear;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.maxTextureSize = 2048;
            // 2.0: karolarin ustunde kabartma olarak da cizilen resimler kuculunce titremesin (mipmap) ve bellegi buyutmesin
            if (file.StartsWith("es_") || file.StartsWith("ob_") || file == "ic_undo.png" || file == "ic_shuffle.png" || file == "ic_magnet.png" || file == "ic_side.png") { ti.mipmapEnabled = true; ti.textureCompression = TextureImporterCompression.CompressedHQ; }
        }

        void OnPreprocessAudio()
        {
            if (!assetPath.StartsWith(AudioPath)) return;
            var ai = (AudioImporter)assetImporter;
            var s = ai.defaultSampleSettings;
            bool amb = assetPath.Contains("amb_") || assetPath.Contains("mus_");
            s.loadType = amb ? AudioClipLoadType.Streaming : AudioClipLoadType.DecompressOnLoad;
            s.compressionFormat = AudioCompressionFormat.Vorbis;
            s.quality = amb ? 0.6f : 0.8f;
            ai.defaultSampleSettings = s;
            ai.forceToMono = !amb;
        }
    }

    // Proje ayarlari: sirket, paket kimligi, Apple takimi, dikey ekran, ikon.
    [InitializeOnLoad]
    public static class UUProjectSetup
    {
        public const string BundleId = "com.dsco.ucteuc";
        public const string TeamId = "CCC3VNUUXP";
        public const string ProductName = "Ucte Uc";              // ASCII; ekranda gorunen ad Info.plist'te "Üçte Üç"
        const string MatPath = "Assets/UcteUc/Resources/UU_SpriteUnlit.mat";

        static UUProjectSetup()
        {
            // yalnizca ilk acilista otomatik uygula
            // ayar surumu degistikce bir kez otomatik uygula
            if (PlayerSettings.companyName == "DefaultCompany" || PlayerSettings.productName != ProductName
                || AssetDatabase.LoadAssetAtPath<Material>(MatPath) == null)
                EditorApplication.delayCall += Apply;
        }

        [MenuItem("Üçte Üç/Proje ayarlarını uygula")]
        public static void Apply()
        {
            PlayerSettings.companyName = "D&S Co.";
            PlayerSettings.productName = ProductName;
            PlayerSettings.bundleVersion = "2.0.0";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, BundleId);
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, BundleId);
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, BundleId);
            PlayerSettings.iOS.buildNumber = "1";
            PlayerSettings.iOS.appleDeveloperTeamID = TeamId;
            PlayerSettings.iOS.appleEnableAutomaticSigning = true;
            PlayerSettings.iOS.targetOSVersionString = "15.0";
            PlayerSettings.iOS.hideHomeButton = false;
            PlayerSettings.Android.bundleVersionCode = 1;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.iOS.requiresFullScreen = false;                // iPad pencere kipleri: UI/UUSutun.cs
            PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneAndiPad;
            PlayerSettings.statusBarHidden = true;
            UUSplashSetup.Apply();                                         // v2.0: D&S Co. logolu acilis (Unity logosu yok)
            PlayerSettings.runInBackground = false;

            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/UcteUc/Icon/app_icon_1024.png");
            if (icon != null)
                PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);

            // isiksiz sprite malzemesi: Resources'ta durur, boylece shader derlemeye dahil edilir
            if (AssetDatabase.LoadAssetAtPath<Material>(MatPath) == null)
            {
                var sh = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
                if (sh != null) AssetDatabase.CreateAsset(new Material(sh), MatPath);
                else Debug.LogWarning("Üçte Üç: Sprite-Unlit-Default shader bulunamadı");
            }

            AssetDatabase.SaveAssets();
            Debug.Log("Üçte Üç: proje ayarları uygulandı (" + BundleId + ", takım " + TeamId + ")");
        }

        [MenuItem("Üçte Üç/Ekran görüntüsü al %#k")]
        public static void Screenshot()
        {
            Directory.CreateDirectory("Screenshots");
            string path = "Screenshots/cay_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png";
            ScreenCapture.CaptureScreenshot(path);
            Debug.Log("Ekran görüntüsü: " + Path.GetFullPath(path));
        }

        // Bot ile tum bolumleri, 40 Usta bolumunu ve onumuzdeki 60 gunun halisini temizler (tools/sim ile ayni kurallar).
        [MenuItem("Üçte Üç/Bölümleri doğrula (C# çözücü)")]
        public static void VerifyLevels()
        {
            int bad = 0, total = 0;
            void Check(string name, UcteUc.LevelDef d)
            {
                total++;
                bool ok = false;
                for (int t = 0; t < 30 && !ok; t++) ok = UcteUc.UUOyuncuBot.Play(d.level, new System.Random(t + 1), 0);
                if (!ok) { bad++; Debug.LogWarning("Çözülemedi (30 denemede): " + name); }
            }
            int n = UcteUc.UULevels.Count;
            for (int i = 1; i <= n; i++) Check("Bölüm " + i, UcteUc.UULevels.Get(i));
            for (int i = n + 1; i <= n + 40; i++) Check("Usta " + (i - n), UcteUc.UULevels.Get(i));
            var day = System.DateTime.Now.Date;
            for (int k = 0; k < 60; k++) Check("Gün " + day.AddDays(k).ToString("yyyy-MM-dd"), UcteUc.UULevels.GetDaily(UcteUc.UUSave.DateKey(day.AddDays(k))));
            Debug.Log("Üçte Üç doğrulama: " + total + " bulmaca, çözülemeyen " + bad);
        }

        [MenuItem("Üçte Üç/İlerlemeyi sıfırla")]
        public static void ResetPrefs()
        {
            PlayerPrefs.DeleteAll();
            Debug.Log("Üçte Üç: kayıtlar silindi");
        }
    }

#if UNITY_IOS
    public static class PHiOSPostBuild
    {
        // iCloud kayit yedegi (App ID'de iCloud yetenegi gerekir). Imzalama sorunu olursa false yap.
        public const bool EnableICloud = true;   // App ID'de iCloud acik (23 Ara 2026)
        // Game Center (App ID'de varsayilan acik gelir). Siralama/basarim kimlikleri App Store Connect'te tanimlanmali.
        public const bool EnableGameCenter = false;   // Ucte Uc: Game Center kullanilmiyor

        [PostProcessBuild(100)]
        public static void OnPostBuild(BuildTarget target, string path)
        {
            if (target != BuildTarget.iOS) return;
            string plistPath = Path.Combine(path, "Info.plist");
            var plist = new UnityEditor.iOS.Xcode.PlistDocument();
            plist.ReadFromFile(plistPath);
            var root = plist.root;
            root.SetBoolean("ITSAppUsesNonExemptEncryption", false);
            root.SetString("CFBundleDisplayName", "Üçte Üç");
            // v1.3: reklam (ATT) izin metni; Google UMP mesaji bu metinle sistem penceresini acar
            if (!root.values.ContainsKey("NSUserTrackingUsageDescription"))
                root.SetString("NSUserTrackingUsageDescription", "Sana daha uygun reklamlar gösterebilmek için. / To show you more relevant ads.");
            plist.WriteToFile(plistPath);

            // v1.1: yerel bildirim (UserNotifications) ve iCloud anahtar-deger deposu
            string projPath = UnityEditor.iOS.Xcode.PBXProject.GetPBXProjectPath(path);
            var proj = new UnityEditor.iOS.Xcode.PBXProject();
            proj.ReadFromFile(projPath);
            string fw = proj.GetUnityFrameworkTargetGuid();
            proj.AddFrameworkToProject(fw, "UserNotifications.framework", false);
            // v1.2: Game Center (UUPlatform.mm)
            proj.AddFrameworkToProject(fw, "GameKit.framework", false);
            proj.WriteToFile(projPath);
            var cap = new UnityEditor.iOS.Xcode.ProjectCapabilityManager(projPath, "UcteUc.entitlements", null, proj.GetUnityMainTargetGuid());
            if (EnableGameCenter) cap.AddGameCenter();
            if (EnableICloud)
            {
                // NOT: Apple Developer'da App ID (com.dsco.ucteuc) icin "iCloud" yetenegi acik olmali ve
                // provisioning profili bununla yeniden olusturulmali; yoksa imzalama hata verir -> EnableICloud = false.
                cap.AddiCloud(true, false, false, false, null);
            }
            cap.WriteToFile();
        }
    }
#endif
}
