using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Callbacks;
using UnityEngine;

namespace MisafirGeliyor.EditorTools
{
    // Gorseller: sikistirmasiz, mipmap yok, 2'nin kuvvetine olceklenmez.
    // Sesler: kisa efektler bellege acilir, ambiyans akistan calinir.
    public class MGImporter : AssetPostprocessor
    {
        const string ArtPath = "Assets/Misafir/Resources/Art/";
        const string AudioPath = "Assets/Misafir/Resources/Audio/";

        // sahne dokulari: gurultu dogrusal okunur, gerisi renk
        void DokuAyar(TextureImporter ti)
        {
            string d = Path.GetFileNameWithoutExtension(assetPath); ti.textureType = TextureImporterType.Default; ti.sRGBTexture = d != "gurultu"; ti.mipmapEnabled = true; ti.alphaIsTransparency = d == "parca"; ti.alphaSource = TextureImporterAlphaSource.FromInput; ti.npotScale = TextureImporterNPOTScale.None; ti.filterMode = d == "ortam" ? FilterMode.Trilinear : FilterMode.Bilinear;
            ti.anisoLevel = d == "atlas" || d.StartsWith("hali") || d == "parke" ? 2 : 1; ti.maxTextureSize = 2048; ti.wrapMode = d == "atlas" || d == "parca" || d == "cerez" || d.StartsWith("hali") ? TextureWrapMode.Clamp : TextureWrapMode.Repeat; if (d == "ortam") { ti.wrapModeU = TextureWrapMode.Repeat; ti.wrapModeV = TextureWrapMode.Clamp; }
            ti.textureCompression = d == "ortam" || d == "gurultu" || d == "parca" ? TextureImporterCompression.Uncompressed : TextureImporterCompression.CompressedHQ;
        }

        void OnPreprocessTexture()
        {
            if (assetPath.StartsWith("Assets/Misafir/Resources/Doku/")) { DokuAyar((TextureImporter)assetImporter); return; }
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
            if (ad.StartsWith("ui_btn_")) k = new Vector4(58, 66, 58, 58); else if (ad == "ui_panel") k = new Vector4(72, 80, 72, 72); else if (ad.StartsWith("ui_kart")) k = new Vector4(44, 50, 44, 44); else if (ad == "ui_cukur") k = new Vector4(40, 40, 40, 40);
            else if (ad.StartsWith("ui_hap")) k = new Vector4(56, 0, 56, 0); else if (ad.StartsWith("ui_bant")) k = new Vector4(84, 0, 84, 0); else if (ad == "ui_balon") k = new Vector4(66, 66, 66, 66); else if (ad == "ui_golge") k = new Vector4(100, 100, 100, 100); else if (ad == "ui_tehlike") k = new Vector4(110, 110, 110, 110); else if (ad == "ui_bar" || ad.StartsWith("ui_dolgu")) k = new Vector4(26, 0, 26, 0); else if (ad.StartsWith("ui_etiket")) k = new Vector4(60, 0, 60, 0);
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
    public static class MGProjectSetup
    {
        public const string BundleId = "com.dsco.misafir";
        public const string TeamId = "CCC3VNUUXP";
        public const string ProductName = "MisafirGeliyor";              // ASCII; ekranda gorunen ad Info.plist'te "Misafir Geliyor"
        const string MatPath = "Assets/Misafir/Resources/MG_SpriteUnlit.mat";

        static MGProjectSetup()
        {
            // yalnizca ilk acilista otomatik uygula
            // ayar surumu degistikce bir kez otomatik uygula
            if (PlayerSettings.companyName == "DefaultCompany" || PlayerSettings.productName != ProductName
                || AssetDatabase.LoadAssetAtPath<Material>(MatPath) == null)
                EditorApplication.delayCall += Apply;
        }

        [MenuItem("Misafir Geliyor/Proje ayarlarını uygula")]
        public static void Apply()
        {
            PlayerSettings.companyName = "D&S Co.";
            PlayerSettings.productName = ProductName;
            PlayerSettings.bundleVersion = "1.0.0";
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
            PlayerSettings.iOS.requiresFullScreen = false;                // iPad pencere kipleri: UI/MGSutun.cs
            PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneAndiPad;
            PlayerSettings.statusBarHidden = true;
            MGSplashSetup.Apply();                                         // v2.0: D&S Co. logolu acilis (Unity logosu yok)
            PlayerSettings.runInBackground = false;

            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Misafir/Icon/app_icon_1024.png");
            if (icon != null)
                PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);

            // isiksiz sprite malzemesi: Resources'ta durur, boylece shader derlemeye dahil edilir
            if (AssetDatabase.LoadAssetAtPath<Material>(MatPath) == null)
            {
                var sh = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
                if (sh != null) AssetDatabase.CreateAsset(new Material(sh), MatPath);
                else Debug.LogWarning("Misafir Geliyor: Sprite-Unlit-Default shader bulunamadı");
            }

            AssetDatabase.SaveAssets();
            Debug.Log("Misafir Geliyor: proje ayarları uygulandı (" + BundleId + ", takım " + TeamId + ")");
        }

        [MenuItem("Misafir Geliyor/Ekran görüntüsü al %#k")]
        public static void Screenshot()
        {
            Directory.CreateDirectory("Screenshots");
            string path = "Screenshots/misafir_" + System.DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".png";
            ScreenCapture.CaptureScreenshot(path);
            Debug.Log("Ekran görüntüsü: " + Path.GetFullPath(path));
        }

        [MenuItem("Misafir Geliyor/İlerlemeyi sıfırla")]
        public static void ResetPrefs()
        {
            PlayerPrefs.DeleteAll();
            Debug.Log("Misafir Geliyor: kayıtlar silindi");
        }
    }

#if UNITY_IOS
    public static class MGiOSPostBuild
    {
        // iCloud kayit yedegi (App ID'de iCloud yetenegi gerekir). Imzalama sorunu olursa false yap.
        public const bool EnableICloud = true;    // 23 Ara 2026: App ID yetenegi API ile acildi
        // Game Center (App ID'de varsayilan acik gelir). Siralama/basarim kimlikleri App Store Connect'te tanimlanmali.
        public const bool EnableGameCenter = false;   // MisafirGeliyor: Game Center kullanilmiyor

        [PostProcessBuild(100)]
        public static void OnPostBuild(BuildTarget target, string path)
        {
            if (target != BuildTarget.iOS) return;
            string plistPath = Path.Combine(path, "Info.plist");
            var plist = new UnityEditor.iOS.Xcode.PlistDocument();
            plist.ReadFromFile(plistPath);
            var root = plist.root;
            root.SetBoolean("ITSAppUsesNonExemptEncryption", false);
            root.SetString("CFBundleDisplayName", "Misafir Geliyor");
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
            // v1.2: Game Center (MGPlatform.mm)
            proj.AddFrameworkToProject(fw, "GameKit.framework", false);
            proj.WriteToFile(projPath);
            var cap = new UnityEditor.iOS.Xcode.ProjectCapabilityManager(projPath, "MisafirGeliyor.entitlements", null, proj.GetUnityMainTargetGuid());
            if (EnableGameCenter) cap.AddGameCenter();
            if (EnableICloud)
            {
                // NOT: Apple Developer'da App ID (com.dsco.misafir) icin "iCloud" yetenegi acik olmali ve
                // provisioning profili bununla yeniden olusturulmali; yoksa imzalama hata verir -> EnableICloud = false.
                cap.AddiCloud(true, false, false, false, null);
            }
            cap.WriteToFile();
        }
    }
#endif
}
