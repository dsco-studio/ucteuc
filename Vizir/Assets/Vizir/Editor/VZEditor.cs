using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Callbacks;
using UnityEngine;

namespace Vizir.EditorTools
{
    // Gorseller: sikistirmasiz, mipmap yok, 2'nin kuvvetine olceklenmez.
    // Sesler: kisa efektler bellege acilir, ambiyans akistan calinir.
    public class VZImporter : AssetPostprocessor
    {
        const string ArtPath = "Assets/Vizir/Resources/Art/";
        const string AudioPath = "Assets/Vizir/Resources/Audio/";

        // 2.0: 3B sahnenin dokulari (Resources/Doku). ortam: yansima haritasi (sRGB, puruzluluk = mip), gurultu ve harf atlasi dogrusal.
        void DokuAyar(TextureImporter ti)
        {
            string d = Path.GetFileNameWithoutExtension(assetPath); bool renk = d == "ortam" || d == "parca";
            ti.textureType = TextureImporterType.Default; ti.sRGBTexture = renk; ti.mipmapEnabled = true; ti.alphaIsTransparency = d == "parca"; ti.alphaSource = TextureImporterAlphaSource.FromInput; ti.npotScale = TextureImporterNPOTScale.None;
            ti.wrapModeU = d == "gurultu" || d == "ortam" ? TextureWrapMode.Repeat : TextureWrapMode.Clamp; ti.wrapModeV = d == "gurultu" ? TextureWrapMode.Repeat : TextureWrapMode.Clamp; ti.filterMode = d == "ortam" ? FilterMode.Trilinear : FilterMode.Bilinear; ti.anisoLevel = d == "harf" ? 2 : 1; ti.maxTextureSize = 1024;
            ti.textureCompression = d == "gurultu" ? TextureImporterCompression.CompressedHQ : TextureImporterCompression.Uncompressed;
        }

        void OnPreprocessTexture()
        {
            if (assetPath.StartsWith("Assets/Vizir/Resources/Doku/")) { DokuAyar((TextureImporter)assetImporter); return; }
            if (!assetPath.StartsWith(ArtPath)) return;
            var ti = (TextureImporter)assetImporter;
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 100;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            ti.npotScale = TextureImporterNPOTScale.None;
            // arka planlar sikistirilir; geri kalan her sey kayipsiz
            string file = Path.GetFileName(assetPath);
            ti.textureCompression = file.StartsWith("bg_") || file.StartsWith("acilis_") ? TextureImporterCompression.CompressedHQ : TextureImporterCompression.Uncompressed;
            // 9 dilim kenarlari (sol, alt, sag, ust)
            string ad = Path.GetFileNameWithoutExtension(assetPath); Vector4 k = Vector4.zero;
            if (ad.StartsWith("ui_btn_")) k = new Vector4(56, 66, 56, 60); else if (ad == "ui_panel") k = new Vector4(84, 86, 84, 84); else if (ad == "ui_levha") k = new Vector4(56, 44, 56, 44); else if (ad == "ui_durum") k = new Vector4(48, 42, 48, 40); else if (ad == "ui_kart") k = new Vector4(50, 50, 50, 50); else if (ad == "ui_cukur") k = new Vector4(42, 42, 42, 42);
            else if (ad == "ui_hap" || ad == "ui_duz") k = new Vector4(42, 41, 42, 41); else if (ad == "ui_bar") k = new Vector4(29, 27, 29, 27); else if (ad == "ui_dolgu") k = new Vector4(22, 21, 22, 21); else if (ad == "ui_golge") k = new Vector4(70, 70, 70, 70); else if (ad == "ui_serit") k = new Vector4(90, 0, 90, 0);
            ti.spriteBorder = k;
            var ts = new TextureImporterSettings(); ti.ReadTextureSettings(ts); ts.spriteMeshType = SpriteMeshType.FullRect; ti.SetTextureSettings(ts);
            ti.filterMode = FilterMode.Bilinear;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.maxTextureSize = 2048;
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
    public static class VZProjectSetup
    {
        public const string BundleId = "com.dsco.vizir";
        public const string TeamId = "CCC3VNUUXP";
        public const string ProductName = "Vizir";              // ASCII; ekranda gorunen ad Info.plist'te "Vızır"
        const string MatPath = "Assets/Vizir/Resources/VZ_SpriteUnlit.mat";

        static VZProjectSetup()
        {
            // yalnizca ilk acilista otomatik uygula
            // ayar surumu degistikce bir kez otomatik uygula
            if (PlayerSettings.companyName == "DefaultCompany" || PlayerSettings.productName != ProductName
                || AssetDatabase.LoadAssetAtPath<Material>(MatPath) == null)
                EditorApplication.delayCall += Apply;
        }

        [MenuItem("Vızır/Proje ayarlarını uygula")]
        public static void Apply()
        {
            PlayerSettings.companyName = "D&S Co.";
            PlayerSettings.productName = ProductName;
            PlayerSettings.bundleVersion = "2.0.0";
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, BundleId);
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, BundleId);
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, BundleId);
            PlayerSettings.iOS.buildNumber = "20";
            PlayerSettings.iOS.appleDeveloperTeamID = TeamId;
            PlayerSettings.iOS.appleEnableAutomaticSigning = true;
            PlayerSettings.iOS.targetOSVersionString = "15.0";
            PlayerSettings.iOS.hideHomeButton = false;
            PlayerSettings.Android.bundleVersionCode = 20;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.iOS.requiresFullScreen = false;                // iPad pencere kipleri: UI/VZSutun.cs
            PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneAndiPad;
            PlayerSettings.statusBarHidden = true;
            VZSplashSetup.Apply();                                         // v2.0: D&S Co. logolu acilis (Unity logosu yok)
            PlayerSettings.runInBackground = false;

            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Vizir/Icon/app_icon_1024.png");
            if (icon != null)
                PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);

            // isiksiz sprite malzemesi: Resources'ta durur, boylece shader derlemeye dahil edilir
            if (AssetDatabase.LoadAssetAtPath<Material>(MatPath) == null)
            {
                var sh = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
                if (sh != null) AssetDatabase.CreateAsset(new Material(sh), MatPath);
                else Debug.LogWarning("Vızır: Sprite-Unlit-Default shader bulunamadı");
            }

            AssetDatabase.SaveAssets();
            Debug.Log("Vızır: proje ayarları uygulandı (" + BundleId + ", takım " + TeamId + ")");
        }

        [MenuItem("Vızır/Ekran görüntüsü al %#k")]
        public static void Screenshot()
        {
            Directory.CreateDirectory("Screenshots");
            string path = "Screenshots/vizir_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png";
            ScreenCapture.CaptureScreenshot(path);
            Debug.Log("Ekran görüntüsü: " + Path.GetFullPath(path));
        }

        [MenuItem("Vızır/İlerlemeyi sıfırla")]
        public static void ResetPrefs()
        {
            PlayerPrefs.DeleteAll();
            Debug.Log("Vızır: kayıtlar silindi");
        }
    }

#if UNITY_IOS
    public static class PHiOSPostBuild
    {
        // iCloud kayit yedegi (App ID'de iCloud yetenegi gerekir). Imzalama sorunu olursa false yap.
        public const bool EnableICloud = true;   // App ID'de iCloud acik (23 Ara 2026)
        // Game Center (App ID'de varsayilan acik gelir). Siralama/basarim kimlikleri App Store Connect'te tanimlanmali.
        public const bool EnableGameCenter = false;   // Vizir: Game Center kullanilmiyor

        [PostProcessBuild(100)]
        public static void OnPostBuild(BuildTarget target, string path)
        {
            if (target != BuildTarget.iOS) return;
            string plistPath = Path.Combine(path, "Info.plist");
            var plist = new UnityEditor.iOS.Xcode.PlistDocument();
            plist.ReadFromFile(plistPath);
            var root = plist.root;
            root.SetBoolean("ITSAppUsesNonExemptEncryption", false);
            root.SetString("CFBundleDisplayName", "Vızır");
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
            // v1.2: Game Center (VZPlatform.mm)
            proj.AddFrameworkToProject(fw, "GameKit.framework", false);
            proj.WriteToFile(projPath);
            var cap = new UnityEditor.iOS.Xcode.ProjectCapabilityManager(projPath, "Vizir.entitlements", null, proj.GetUnityMainTargetGuid());
            if (EnableGameCenter) cap.AddGameCenter();
            if (EnableICloud)
            {
                // NOT: Apple Developer'da App ID (com.dsco.vizir) icin "iCloud" yetenegi acik olmali ve
                // provisioning profili bununla yeniden olusturulmali; yoksa imzalama hata verir -> EnableICloud = false.
                cap.AddiCloud(true, false, false, false, null);
            }
            cap.WriteToFile();
        }
    }
#endif
}
