using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace UcteUc
{
    // Uygulamanin giris noktasi. Sahne kurulumu gerektirmez: her sey koddan olusturulur.
    public class UUApp : MonoBehaviour
    {
        public static string PrivacyUrl => "https://dsco-studio.github.io/ucteuc-bilgi/" + (UUSave.lang == "tr" || UUSave.lang == "az" ? "gizlilik.html" : "privacy.html");
        // v2.0 Ucte Uc kazanma odulu: normal / zor / cok zor + kalan su bonusu (her %5 icin 2 jeton, en fazla 20)
        public static readonly int[] TierReward = { 30, 48, 80 };   // tools/sim/uu_ekonomi.py ile ayarlandi (21 Ara 2026)
        public const int PerWater5 = 2, WaterBonusCap = 20;
        public static int WaterBonus(float frac) => frac > 0.9f ? 20 : frac > 0.6f ? 10 : 5;   // 3/2/1 yildiz
        public const int DailyBase = 25;
        // seri bonusu: gun sayisi x 5, en fazla +50
        public static int DailyBonus(int streak) => Mathf.Clamp(streak * 5, 0, 50);

        public static UUApp I { get; private set; }

        public UUBoard Board { get; private set; }
        public UUHud Hud { get; private set; }
        public RectTransform ModalRoot { get; private set; }
        public RectTransform PerdeKok => canvasRt;                // gecis tentesi (UUGecis) buraya kurulur
        public bool HomeOpen => home != null && home.IsOpen;

        Camera cam;
        Canvas canvas;
        CanvasScaler scaler;
        RectTransform canvasRt, safe;
        UUHome home;
        UUTutorial tutorial;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (I != null) return;
            if (UUDebugTour.ShotDir != null) { QualitySettings.vSyncCount = 0; Debug.Log("EKRAN_TURU: basladi"); }   // sanal ekran 0 Hz: vsync beklemesin
            var go = new GameObject("UcteUc");
            DontDestroyOnLoad(go);
            I = go.AddComponent<UUApp>();
#if UNITY_ANDROID && !UNITY_EDITOR
            I.StartCoroutine(I.OnAcilis());
#else
            I.Init();
#endif
        }

        bool hazir;          // oyun kuruldu mu (Android'de once acilis resmi cizilir)
#if UNITY_ANDROID && !UNITY_EDITOR
        // Android: motor acilir acilmaz yalniz acilis resmi cizilir (sistemin duragan resmiyle ayni kare, bkz. UUSplashSetup.AndroidResmi), oyun ondan sonra kurulur:
        // yukleme ve ilk golgelendirici derlemesi surerken ekranda bos/siyah kare kalmaz.
        System.Collections.IEnumerator OnAcilis()
        {
            if (UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline is UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset ra) ra.renderScale = .94f;      // ilk kare de ara dokudan cikar: renkler ilk andan dogru
            var k = Camera.main; if (k != null) k.cullingMask = 0;
            var spr = Resources.Load<Sprite>("Art/Acilis/acilis_tam"); GameObject g = null;
            if (spr != null)
            {
                g = new GameObject("OnAcilis", typeof(Canvas)); g.transform.SetParent(transform, false); var c = g.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 30000;
                var r = new GameObject("Resim", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>(); r.transform.SetParent(g.transform, false); r.raycastTarget = false; r.texture = spr.texture;
                var rt = r.rectTransform; rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
                float a = Screen.width / (float)Mathf.Max(1, Screen.height), ta = spr.texture.width / (float)spr.texture.height;
                r.uvRect = a < ta ? new Rect(.5f - a / ta * .5f, 0, a / ta, 1) : new Rect(0, .5f - ta / a * .5f, 1, ta / a);
            }
            float bas = Time.realtimeSinceStartup; for (int i = 0; i < 8 || Time.realtimeSinceStartup - bas < .25f; i++) yield return null;      // resim gercekten ekrana gelsin, agir isler sonra ekran kartina gitsin
            Init();
            for (int i = 0; i < 6; i++) yield return null;      // oyunun kendi acilis kapagi yerine otursun
            if (g != null) Destroy(g);
        }
#endif

        void Init()
        {
            hazir = true;
            Application.targetFrameRate = UUDebugTour.ShotDir != null ? 20 : 60;
            if (UUDebugTour.VideoMode) { Application.targetFrameRate = -1; Time.captureFramerate = 30; }   // v2.0 tanitim videosu: sabit 30 kare/sn, rAF ile
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            UUSave.Load();
#if UNITY_WEBGL && !UNITY_EDITOR
            {   // onizleme kolayligi: adres sonuna ?bolum=37 yazilirsa o bolumden baslar (kayit degismez, yalniz bu oturum)
                var url = Application.absoluteURL ?? ""; int q = url.IndexOf("bolum=");
                if (q >= 0 && int.TryParse(System.Text.RegularExpressions.Regex.Match(url.Substring(q + 6), "^[0-9]+").Value, out int bl)) UUSave.level = Mathf.Clamp(bl, 1, 9999);
            }
#endif

            if (UUDebugTour.ShotDir != null) Debug.Log("EKRAN_TURU: init kayit");
            SetupCamera();
            EnsureEventSystem();
            UUAudio.Create(transform);
            UUFx.Create(transform);
            UUDunya.Kur(transform, cam);                              // 2.0: 3B carsi (kamera, isik, sokak, ana sayfa sahnesi)

            if (UUDebugTour.ShotDir != null) Debug.Log("EKRAN_TURU: init ses_fx");
            Board = UUBoard.Create(transform, cam);
            BuildCanvas();

            if (UUDebugTour.ShotDir != null) Debug.Log("EKRAN_TURU: init tahta_arayuz");
            Board.LevelWon += OnLevelWon;
            Board.MovesRanOut += () => UUOutOfMoves.Show();          // v2.0: su bitti

            Board.LoadLevel(UUSave.level);
            Board.SetVisible(false);
            Board.InputLocked = true;
            if (UUDebugTour.ShotDir != null) Debug.Log("EKRAN_TURU: init bolum");
            Hud.SetVisible(false, false);
            home.Show(true);
            UUAudio.ApplyAmbience();
            StartCoroutine(UUAnim.Delay(1.5f, () => UUAchievements.Check()));   // onceki ilerlemeye gore kazanilmis rozetler
            if (UUDebugTour.ShotDir != null) Debug.Log("EKRAN_TURU: init ana_sayfa");
            UUStore.Init();                                                       // v1.3: "Reklamlari kaldir" satin almasi
            StartCoroutine(UUAnim.Delay(2.5f, () => UUAds.Init()));              // v1.3: onay penceresi acilis animasyonundan sonra
            Wake();
            StartCoroutine(BootCover());                                          // v2.0: logolu acilistan yumusak gecis
            if (UUDebugTour.ShotDir != null) { Debug.Log("EKRAN_TURU: init bitti"); StartCoroutine(UUDebugTour.Heartbeat()); }
            UUTest.Kur(); UUAkici.Kur(gameObject);
            if (UUDebugTour.Wanted) StartCoroutine(UUDebugTour.Run());
            else if (UUDebugTour.BotWanted) StartCoroutine(UUDebugTour.BotRun());
            if (UUDebugTour.PreWanted) StartCoroutine(UUDebugTour.PreRun());
            if (UUDebugTour.VideoMode) StartCoroutine(UUDebugTour.VideoRun());       // v2.0: ?video=1 tanitim videosu            // v2.0 test: ?tasma=1 yazi tasmasi turu
        }

        // Acilis standardi (alti oyunda ayni, 24 Ara 2026): sistemin acilis resmi (Resources/Art/Acilis/acilis_tam) oyunun ilk karesinde aynen surer;
        // ustunde oyunun logosu 0,45 sn'de belirir, 0,5 sn beklenir, sonra resim 0,45 sn'de solarken hafifce yaklasir ve logo ana sayfadaki yerine suzulur.
        // Bu sirada arkada ana sayfa ve bolum sahnesi birer kez cizilir: golgelendiriciler burada derlenir, ilk bolum takilmadan acilir.
        System.Collections.IEnumerator BootCover()
        {
            var tex = Resources.Load<Sprite>("Art/Acilis/acilis_tam");
            if (tex == null) yield break;
            var rt = UUUI.Rect(canvasRt, "AcilisKapak");
            UUUI.Stretch(rt);
            var tus = rt.gameObject.AddComponent<Image>(); tus.color = new Color(0, 0, 0, 0); tus.raycastTarget = true;      // gecis bitene kadar dokunma yok
            var ir = UUUI.Rect(rt, "Resim"); UUUI.Stretch(ir); var img = ir.gameObject.AddComponent<RawImage>(); img.texture = tex.texture; img.raycastTarget = false; var grp = ir.gameObject.AddComponent<CanvasGroup>();
            var logo = UUUI.Img(rt, "Logo", home.LogoResmi, Color.white); logo.preserveAspect = true; var lr = logo.rectTransform; var lg = UUUI.Group(lr.gameObject); lg.alpha = 0;
            rt.SetAsLastSibling(); home.LogoGoster(false); bool az = UUSave.reduceMotion; float beliris = 0, solma = 0, ol, y0;
            // Tuvalin olcegi ilk karelerde oturmaz: yer ve boylar her karede yeniden okunur; ilk kare de dogru kirpilmis cikar.
            void Yer()
            {
                float W = canvasRt.rect.width, H = canvasRt.rect.height, a = W / Mathf.Max(1f, H), ta = (float)tex.texture.width / tex.texture.height; if (W < 2 || H < 2) return;
                img.uvRect = a < ta ? new Rect(0.5f - a / ta * 0.5f, 0, a / ta, 1) : new Rect(0, 0.5f - ta / a * 0.5f, 1, ta / a);
                // logo: ust ortada (%17), Usta'nin takkesine (resimde y 579) binmeyecek kadar buyuk; resim solarken ana sayfadaki yerine suzulur
                float k = a < ta ? H / 1920f : W / 1080f, kes = a < ta ? 0 : (1920f - H / k) * .5f, tepe = (579f - kes) * k - 12f, ust = UUKenar.Ust * H + 26f; var boy = home.LogoBoyu; ol = Mathf.Clamp((tepe - ust) / boy.y, .5f, W * .66f / boy.x); float yari = boy.y * ol * .5f; y0 = Mathf.Clamp(H * .17f, ust + yari, Mathf.Max(ust + yari, tepe - yari));
                float e = UUAnim.InOutCubic(solma), y1 = UUKenar.Ust * H + home.LogoY, b = az ? 1 : Mathf.LerpUnclamped(.55f, 1f, UUAnim.OutBack(beliris, 1.6f)); if (az) e = 0; UUUI.Place(lr, new Vector2(.5f, 1), new Vector2(0, -Mathf.Lerp(y0, y1, e)), boy); lr.localScale = Vector3.one * (Mathf.Lerp(ol, 1, e) * b); ir.localScale = Vector3.one * (1 + .05f * e);
                grp.alpha = 1 - UUAnim.InOutCubic(solma); lg.alpha = Mathf.Clamp01(beliris * 4) * (az ? 1 - solma : 1);
            }
            int maske = cam.cullingMask; cam.cullingMask = 0;      // ilk iki kare yalniz bu resim: 3B sokagin golgelendiricileri ilk kez derlenirken (Android) ekranda resim durur
            Canvas.ForceUpdateCanvases(); Yer(); yield return null; Yer(); yield return null; Yer(); cam.cullingMask = maske;
            Board.SetVisible(true); yield return null; Yer(); yield return null; Yer(); Board.SetVisible(!HomeOpen); yield return null; Yer(); yield return null;
            // adim en cok 1/30 sn: yukleme takilmasi gecisi tek karede bitirmesin
            for (float t = 0; t < .45f;) { t += Mathf.Min(UUTime.Dt, 1f / 30f); beliris = Mathf.Clamp01(t / .45f); Yer(); yield return null; }
            for (float t = 0; t < .5f;) { t += Mathf.Min(UUTime.Dt, 1f / 30f); Yer(); yield return null; }
            for (float t = 0; t < .45f;) { t += Mathf.Min(UUTime.Dt, 1f / 30f); solma = Mathf.Clamp01(t / .45f); Yer(); yield return null; }
            home.LogoGoster(true); Destroy(rt.gameObject);
        }

        void SetupCamera()
        {
            cam = Camera.main;
            if (cam == null)
            {
                var go = new GameObject("Main Camera");
                go.tag = "MainCamera";
                cam = go.AddComponent<Camera>();
            }
            cam.clearFlags = CameraClearFlags.SolidColor;           // 2.0: bakis ve isik UUDunya'da
        }

        static void EnsureEventSystem()
        {
            if (FindAnyObjectByType<EventSystem>() != null) return;
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<InputSystemUIInputModule>();
            DontDestroyOnLoad(go);
        }

        void BuildCanvas()
        {
            UUSutun.Yonler();                                         // iPad: dort yon
            var go = new GameObject("Arayuz", typeof(RectTransform));
            go.transform.SetParent(transform, false);
            canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            scaler = go.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            UpdateScalerMatch();
            go.AddComponent<GraphicRaycaster>();
            canvasRt = UUSutun.Kur((RectTransform)go.transform);      // genis pencerede butun arayuz ortadaki sutunda kalir

            // (v2.0: tahta parmagi kendisi okur; arayuz ustundeyse surtme baslamaz)
            safe = UUUI.Rect(canvasRt, "GuvenliAlan");
            UUUI.Stretch(safe);
            safe.gameObject.AddComponent<UUSafeArea>();

            Hud = UUHud.Create(safe, Board);
            home = UUHome.Create(canvasRt, safe);

            ModalRoot = UUUI.Rect(canvasRt, "Pencereler");
            UUUI.Stretch(ModalRoot);
            UUToast.Create(canvasRt);
            UUAchBanner.Create(canvasRt);
        }

        void UpdateScalerMatch()
        {
            // uzun telefonlarda genislige, tablet gibi genis ekranlarda yukseklige uy
            float aspect = (float)Screen.width / Mathf.Max(1, Screen.height);
            scaler.matchWidthOrHeight = aspect > 0.6f ? 1f : 0f;
        }

        int lastW, lastH;

        // ---------------- v1.2: pil / kare hizi ----------------
        // Oyunda dokunmadan 30 sn (menude 20 sn) gecince 30 fps'e iner, dokununca hemen 60'a doner.
        // 90 sn hic dokunulmazsa ekranin kendiliginden kararmasina izin verilir.
        static float lastActive;
        static bool VideoRec => UUDebugTour.VideoMode;
        int curFps = -1, curSleep = -99;
        float playAcc;
        public static void Wake() => lastActive = UUTime.T;

        void PowerTick()
        {
            var ptr = UnityEngine.InputSystem.Pointer.current;
            if (ptr != null && ptr.press.isPressed) lastActive = UUTime.T;
            float idle = UUTime.T - lastActive;
            bool menu = HomeOpen || ModalCount() > 0;
            int fps = idle < (menu ? 20f : 30f) ? 60 : 30;        // 2.0: ana sayfa da canli (3B), hemen yavaslamasin
            // video kaydinda kare hizina dokunma: targetFrameRate>0 olunca WebGL dongusu setTimeout'a gecip rAF disinda da kare uretir
            // (video 2 kat hizli gorunuyordu)
            if (fps != curFps && !VideoRec) { curFps = fps; Application.targetFrameRate = fps == 60 && Application.platform == RuntimePlatform.WebGLPlayer ? -1 : fps; }     // tarayicida 60 = rAF (setTimeout titretiyordu)
            int sleep = idle > 90f ? SleepTimeout.SystemSetting : SleepTimeout.NeverSleep;
            if (sleep != curSleep) { curSleep = sleep; Screen.sleepTimeout = sleep; }
            // istatistik: oyunda gecen sure (ana sayfa haric, bosta 60 sn'den fazlasi sayilmaz)
            if (!HomeOpen && idle < 60f)
            {
                playAcc += UUTime.Dt;
                if (playAcc >= 1f) { int s = (int)playAcc; UUSave.stSeconds += s; playAcc -= s; }
            }
        }

        void Update()
        {
            if (!hazir) return;
            PowerTick();
#if UNITY_ANDROID && !UNITY_EDITOR
            // Android geri tusu: acik pencere varsa kapat, oyundaysan ana sayfa, ana sayfadaysan uygulamayi arka plana al
            if (UUGeriTusu.Al()) OnBack();
#endif
            if (Screen.width != lastW || Screen.height != lastH)
            {
                lastW = Screen.width; lastH = Screen.height;
                UpdateScalerMatch();
            }
#if UNITY_EDITOR
            var kb = UnityEngine.InputSystem.Keyboard.current;
            if (kb != null && kb.f2Key.wasPressedThisFrame && !HomeOpen) Board.DebugWin();
            if (kb != null && kb.homeKey.wasPressedThisFrame) { UUAudio.DebugNextTrack(); Debug.Log("Ucte Uc muzik: " + UUAudio.NowPlaying); }
            // End: bolumu kendisi oynar (ipucu yolunu izler)
            if (kb != null && kb.endKey.wasPressedThisFrame && !HomeOpen) Board.DebugAutoSolve();
            // F9: suyu bitir (su bitti penceresi)
            if (kb != null && kb.f9Key.wasPressedThisFrame && !HomeOpen) Board.DebugEmptyWater();
            if (kb != null && kb.f1Key.wasPressedThisFrame)
            {
                UUSave.coins += 100; UUSave.Save();
                Hud.AnimateCoinsTo(UUSave.coins);
                home.Refresh();
                UUToast.Show("+100 jeton (test)", 1f);
            }
            if (kb != null && kb.nKey.wasPressedThisFrame) { UUSave.noAds = !UUSave.noAds; UUSave.Save(); UUToast.Show("noAds = " + UUSave.noAds, 1.5f); }
            if (kb != null && kb.f10Key.wasPressedThisFrame)
            {
                if (UUSave.dailyLast == UUSave.Today) { UUSave.dailyLast = UUSave.Yesterday; UUSave.dailyStreak = Mathf.Max(0, UUSave.dailyStreak - 1); }
                UUSave.Save(); home.Refresh(); UUToast.Show("Günün halısı sıfırlandı (test)", 1f);
            }
            // F5 sonraki bolum, F3-F7/PageUp/PageDown: mekanik tanitim bolumleri
            int jump = 0;
            if (kb != null && kb.f5Key.wasPressedThisFrame) jump = Board.LevelNumber + 1;
            if (kb != null && kb.f3Key.wasPressedThisFrame) jump = 6;
            if (kb != null && kb.f4Key.wasPressedThisFrame) jump = 41;
            if (kb != null && kb.f6Key.wasPressedThisFrame) jump = 101;
            if (kb != null && kb.f7Key.wasPressedThisFrame) jump = 161;
            if (kb != null && kb.pageUpKey.wasPressedThisFrame) jump = 201;
            if (kb != null && kb.pageDownKey.wasPressedThisFrame) jump = 251;
            if (jump > 0)
            {
                UUSave.level = Mathf.Max(UUSave.level, jump); UUSave.Save();
                if (tutorial != null) { Board.TutorialMode = false; Destroy(tutorial.gameObject); }
                foreach (var m in ModalRoot.GetComponentsInChildren<UUModal>()) Destroy(m.gameObject);
                if (HomeOpen) home.Hide();
                Hud.SetVisible(true);
                Board.LoadLevel(jump);
                Board.InputLocked = false;
                OnLevelStarted();
            }
#endif
        }


#if UNITY_ANDROID || UNITY_EDITOR
        float geriZamani = -9f;      // ana sayfada geri tusuna son basis
#endif
        void OnBack()
        {
            var modals = ModalRoot.GetComponentsInChildren<UUModal>();
            if (modals.Length > 0)
            {
                var top = modals[modals.Length - 1];
                if (top.BackClosable) top.Close(); else if (top.Geri != null) { var g = top.Geri; top.Geri = null; top.Close(g); }
                return;
            }
            if (!HomeOpen) { UUGecis.Yap(ShowHome); return; }
#if UNITY_ANDROID || UNITY_EDITOR
            // yanlislikla cikilmasin: ilk basista sorar, 2,5 sn icinde ikinci basista oyun arkaya gecer
            if (Time.unscaledTime - geriZamani > 2.5f) { geriZamani = Time.unscaledTime; UUToast.Show(UULoc.T("back.again"), 2f); return; }
            geriZamani = -9f;
#endif
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using (var up = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var act = up.GetStatic<AndroidJavaObject>("currentActivity"))
                    act.Call<bool>("moveTaskToBack", true);
            }
            catch (System.Exception) { }
#endif
        }

        public int ModalCount() => ModalRoot == null ? 0 : ModalRoot.GetComponentsInChildren<UUModal>().Length;

        // ---------------- akis ----------------

        public void Play()
        {
            UUAudio.SetMusic(1 + UUSave.level % 2);   // iki oyun parcasi bolum bolum degisir
            home.Hide();
            Hud.SetVisible(true);
            Board.LoadLevel(UUSave.level);       // hali dusme animasyonuyla gelir
            Board.InputLocked = false;
            OnLevelStarted();
            // bolum oncesi guclendiriciler (ana ekranda secildiyse): Bereket = 8 yuva, Cirak = ilk 2 uclu
            if (UUHome.SelSlot && UUSave.bStartWide > 0) { UUSave.bStartWide--; Board.UseExtraSlot(); }
            if (UUHome.SelApprentice && UUSave.bStartWater > 0) { UUSave.bStartWater--; Board.UseApprentice(2); }
            if (UUHome.SelSlot || UUHome.SelApprentice) { UUHome.SelSlot = UUHome.SelApprentice = false; UUSave.Save(); }
        }

        // gunun cayi: ilerlemeyi (UUSave.level) degistirmez
        public void PlayDaily()
        {
            UUAudio.SetGameMusic(true);
            home.Hide();
            Hud.SetVisible(true);
            Board.LoadDaily(UULevels.GetDaily(UUSave.Today));
            Board.InputLocked = false;
            OnLevelStarted();
        }

        public void ShowHome()
        {
            UUOlay.BolumBitti(false, Board.Strokes, 0, Board.UsedBoosters, Board.RafDoldu ? "stuck" : "quit");
            if (tutorial != null) Destroy(tutorial.gameObject);
            Board.TutorialMode = false;
            UUAudio.SetGameMusic(false);
            Board.InputLocked = true;
            Hud.SetVisible(false);
            Board.LoadLevel(UUSave.level);
            Board.SetVisible(false);
            Board.InputLocked = true;
            home.Show(true);
            Wake();
        }

        public void RestartLevel()
        {
            UUOlay.BolumBitti(false, Board.Strokes, 0, Board.UsedBoosters, Board.RafDoldu ? "stuck" : "restart");
            if (tutorial != null) Destroy(tutorial.gameObject);
            Board.Restart();
            Board.InputLocked = false;
            OnLevelStarted();
        }

        void OnLevelStarted()
        {
            // ogretici yalniz 1. bolumde
            if (tutorial != null && (Board.LevelNumber != 1 || Board.IsDaily)) { Board.TutorialMode = false; Destroy(tutorial.gameObject); tutorial = null; }
            var d = Board.Def;
            UUOlay.BolumBasla(Board.LevelNumber, Board.IsDaily ? "daily" : Board.LevelNumber > UULevels.Count ? "master" : Board.LevelNumber < UUSave.level ? "replay" : "normal");
            if (Board.LevelNumber == 1 && !Board.IsDaily && (UUSave.tutorialDone & (1 << 21)) == 0)
            {
                tutorial = UUTutorial.Run(safe, Board, cam);
                return;
            }
            // yeni oge (musteri, zincir, altin, cuval, vitrin, ip): ilk goruldugunde bir kart anlatir
            if (UUTanitim.Sirada(Board) >= 0 && !UUDebugTour.VideoMode) { Board.InputLocked = true; UUTanitim.Goster(Board, () => Board.InputLocked = false); }
        }

        void OnLevelWon()
        {
            UUOlay.BolumBitti(true, Board.Strokes, Board.Stars, Board.UsedBoosters);
            if (Board.IsDaily) { OnDailyWon(); return; }
            int n = Board.LevelNumber;
            bool replay = n < UUSave.level && n <= UULevels.Count;
            bool hard = UULevels.IsHard(Board.Def);
            int stars = UULevels.StarsFor(Board.WaterFrac, false);
            int reward, bonus;
            if (replay)
            {
                int gained = Mathf.Max(0, stars - UUSave.StarsOf(n));
                reward = gained * 5;
                bonus = 0;
            }
            else
            {
                reward = TierReward[UULevels.TierOf(Board.Def)];
                bonus = WaterBonus(Board.WaterFrac);
                if (!Board.UsedBoosters) { UUSave.streak++; UUSave.bestStreak = Mathf.Max(UUSave.bestStreak, UUSave.streak); }
                else UUSave.streak = 0;
                UUSave.level = Mathf.Max(UUSave.level, n + 1);
            }
            UUSave.coins += reward + bonus;
            int purse = !replay && n % UUJourney.PurseEvery == 0 ? UUJourney.PurseCoins : 0;
            UUSave.coins += purse;
            UUSave.SetStars(n, stars);
            UUSave.levelsPlayed++;
            UUSave.stCarpets++;
            if (n == 1) UUSave.tutorialDone |= 1 << 21;
            if (stars >= 3) UUSave.stPerfect++;
            int albumNew = -1;   // album bu oyunda yok
            UUSave.Save();
            Wake();
            if (tutorial != null) { Board.TutorialMode = false; Destroy(tutorial.gameObject); }
            var unlocked = replay ? null : UUCollection.UnlockedAt(-1);
            int mile = !replay && (n == 100 || n == 250 || n == UULevels.Count) && (UUSave.milestones & MileBit(n)) == 0 ? n : 0;
            int next = replay && n + 1 < UUSave.level ? n + 1 : UUSave.level;
            UUWin.Show(n, hard, reward, bonus, UUSave.streak, stars, () =>
            {
                System.Action go0 = () => Board.NextLevel(next, () =>
                {
                    UUAudio.SetMusic(1 + next % 2);
                    Board.InputLocked = false;
                    Hud.Refresh();
                    OnLevelStarted();
                    if (unlocked != null) UUToast.Show(UULoc2.F("shopd.unlocked", unlocked.DisplayName), 2.4f);
                    UUAchievements.Check();
                    MaybeAskReview(n, replay);
                });
                System.Action go = () => UUAds.AfterLevel(n, go0);
                System.Action withBook0 = albumNew >= 0 ? () => UUBookCard.Show(albumNew, go) : go;
                int stop = replay ? -1 : UUJourney.ClaimReached();
                System.Action withBook = stop >= 0 ? () => UUStopCard.Show(stop, () => { Hud.AnimateCoinsTo(UUSave.coins); withBook0(); }) : withBook0;
                if (purse > 0) UUToast.Show(UULoc2.F("purse", purse), 1.8f);
                if (mile > 0) UUMilestone.Show(mile, withBook);
                else withBook();
            }, mile > 0 ? (System.Action)null : () => UUGecis.Yap(() => { ShowHome(); UUAchievements.Check(); }));
        }

        public static int MileBit(int n) => n == 100 ? 1 : n == 250 ? 2 : 4;
        public static int MileReward(int n) => n == 100 ? 400 : n == 250 ? 600 : 1000;

        // magaza puan istegi: 20. ve 60. bolumden sonra birer kez (Apple kendi sinirlar; veri toplanmaz)
        void MaybeAskReview(int n, bool replay)
        {
            if (replay) return;
            int bit = n == 8 ? 4 : n == 25 ? 8 : n == 80 ? 16 : 0;      // eskiden 20/60; cogu oyuncu oraya gelmeden birakiyordu
            if (bit == 0 || (UUSave.rated & bit) != 0) return;
            UUSave.rated |= bit;
            UUSave.Save();
            StartCoroutine(UUAnim.Delay(1.2f, () => UUOlay.PuanIste(n)));   // iOS: StoreKit, Android: Google Play penceresi
        }

        // bolum haritasindan secilen bolum (bitmis bolum = tekrar oynama)
        public void PlayLevel(int n)
        {
            UUAudio.SetMusic(1 + n % 2);
            home.Hide();
            Hud.SetVisible(true);
            Board.LoadLevel(n);
            Board.InputLocked = false;
            OnLevelStarted();
        }

        public void OpenMap()
        {
            if (ModalCount() > 0) return;
            UUJourneyMap.Show();            // v2.0: cay yolculugu (duraga dokununca bolumleri acilir)
        }

        public void OpenBook()
        {
            if (ModalCount() > 0) return;
            UUBookPanel.Show();
        }

        public void OpenAchievements()
        {
            if (ModalCount() > 0) return;
            UUAchPanel.Show();
        }

        void OnDailyWon()
        {
            int reward = 0, bonus = 0;
            int today = UUSave.Today;
            if (UUSave.dailyLast != today)          // gunde bir kez odul
            {
                UUSave.dailyStreak = UUSave.dailyLast == UUSave.Yesterday ? UUSave.dailyStreak + 1 : 1;
                UUSave.dailyLast = today;
                UUSave.dailyBest = Mathf.Max(UUSave.dailyBest, UUSave.dailyStreak);
                reward = DailyBase;
                bonus = DailyBonus(UUSave.dailyStreak);
                UUSave.coins += reward + bonus;
                UUSave.stDaily++;
            }
            UUSave.levelsPlayed++;
            UUSave.stCarpets++;
            UUSave.Save();
            Wake();
            UUPush.Reschedule();
            UUDailyWin.Show(reward, bonus, UUSave.dailyStreak, () => UUGecis.Yap(() => { ShowHome(); UUAchievements.Check(); UUPush.AskOnce(); }));
        }

        // ne: neye harcandi (olay kaydi icin)
        public bool Spend(int price, string ne = "")
        {
            if (UUSave.coins < price)
            {
                UUToast.Show(UULoc.T("buy.short"));
                UUAudio.Error();
                if (FindAnyObjectByType<UUShop>() == null) UUShop.Show();   // v2.0: seker yetmezse Carsi acilir (Lokum gibi)
                return false;
            }
            UUSave.coins -= price;
            UUSave.Save();
            UUOlay.Harcadi(price, ne);
            Hud.AnimateCoinsTo(UUSave.coins);
            home.Refresh();
            return true;
        }

        public void OpenCollection()
        {
            if (ModalCount() > 0) return;
            UUCollectionPanel.Show();
        }

        public void RefreshHome() => home.Refresh();

        // "Reklamlari kaldir" teklifi (her 4. gecis reklamindan sonra ve Ayarlar'dan)
        // acik pencere kapanirken cagrilabilir (ayarlar, kazanma karti): once kapanmasini bekle
        public void OfferNoAds() => StartCoroutine(OfferNoAdsCo());

        System.Collections.IEnumerator OfferNoAdsCo()
        {
            float t = 0;
            while (ModalCount() > 0 && t < 2f) { t += UUTime.Dt; yield return null; }
            if (UUSave.noAds || ModalCount() > 0) yield break;
            string price = UUStore.NoAdsPrice;
            string body = UULoc.T("iap.noadsB") + (string.IsNullOrEmpty(price) ? "" : "\n" + price);
            UUAsk.Show(UULoc.T("iap.noads"), body, UULoc.T("iap.buy"), () => UUStore.BuyNoAds(ok => { Hud.Refresh(); home.Refresh(); }));
        }

        public void OpenSettings(bool fromGame)
        {
            if (ModalCount() > 0) return;
            UUSettings.Show(fromGame);
        }

        public void OnLanguageChanged()
        {
            var tut = FindAnyObjectByType<UUTutorial>();
            if (tut != null) tut.RefreshLanguage();
            Hud.RefreshTexts();
            home.Refresh();
        }

        public void ResetProgress()
        {
            UUSave.ResetProgress();
            UUSave.Load(false);
            ShowHome();
            Hud.Refresh();
            home.Refresh();
            UUAudio.ApplyAmbience();
        }

        void OnApplicationPause(bool paused)
        {
            if (!hazir) return;                        // kayit daha okunmadi: uzerine yazma
            AudioListener.pause = paused;              // arka planda ses tamamen durur
            if (!paused) { Wake(); return; }
            UUSave.Save();
            UUSave.PushCloud();
            UUPush.Reschedule();
        }

        void OnApplicationQuit()
        {
            if (!hazir) return;
            UUSave.Save();
            UUSave.PushCloud();
            UUPush.Reschedule();
        }
    }
}
