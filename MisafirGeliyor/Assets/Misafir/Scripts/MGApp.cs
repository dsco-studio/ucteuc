using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace MisafirGeliyor
{
    // Giris noktasi: sahne kurulumu yok, her sey koddan kurulur.
    public class MGApp : MonoBehaviour
    {
        public static MGApp I { get; private set; }
        public Transform EkranRoot, ModalRoot; public MGEv Ev; public MGOyun Oyun; RectTransform guvenli, tuval; public Canvas Tuval;
        public RectTransform Guvenli => guvenli;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot() { if (I != null) return; var go = new GameObject("MisafirGeliyor"); DontDestroyOnLoad(go); I = go.AddComponent<MGApp>();
#if UNITY_ANDROID && !UNITY_EDITOR
            I.StartCoroutine(I.OnAcilis());
#else
            I.Kur();
#endif
        }

        bool hazir;          // oyun kuruldu mu (Android'de once acilis resmi cizilir)
#if UNITY_ANDROID && !UNITY_EDITOR
        // Android: motor acilir acilmaz yalniz acilis resmi cizilir (sistemin duragan resmiyle ayni kare, bkz. MGSplashSetup.AndroidResmi), oyun ondan sonra kurulur:
        // yukleme ve ilk golgelendirici derlemesi surerken ekranda bos/siyah kare kalmaz.
        System.Collections.IEnumerator OnAcilis()
        {
            if (UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline is UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset ra) ra.renderScale = .94f;      // ilk kare de ara dokudan cikar: renkler ilk andan dogru
            var k = Camera.main; if (k != null) k.cullingMask = 0;
            var spr = Resources.Load<Sprite>("Art/acilis_tam"); GameObject g = null;
            if (spr != null)
            {
                g = new GameObject("OnAcilis", typeof(Canvas)); g.transform.SetParent(transform, false); var c = g.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 30000;
                var r = new GameObject("Resim", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>(); r.transform.SetParent(g.transform, false); r.raycastTarget = false; r.texture = spr.texture;
                var rt = r.rectTransform; rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = rt.offsetMax = Vector2.zero;
                float a = Screen.width / (float)Mathf.Max(1, Screen.height), ta = spr.texture.width / (float)spr.texture.height;
                r.uvRect = a < ta ? new Rect(.5f - a / ta * .5f, 0, a / ta, 1) : new Rect(0, .5f - ta / a * .5f, 1, ta / a);
            }
            float bas = Time.realtimeSinceStartup; for (int i = 0; i < 8 || Time.realtimeSinceStartup - bas < .25f; i++) yield return null;      // resim gercekten ekrana gelsin, agir isler sonra ekran kartina gitsin
            Kur();
            for (int i = 0; i < 6; i++) yield return null;      // oyunun kendi acilis kapagi yerine otursun
            if (g != null) Destroy(g);
        }
#endif

        void Kur()
        {
            hazir = true;
            Application.targetFrameRate = 60;
            if (MGDebugTour.VideoMode) { Application.targetFrameRate = -1; Time.captureFramerate = 30; }
            MGSave.Load(); MGSutun.Yonler();
#if UNITY_WEBGL && !UNITY_EDITOR
            {   // onizleme: ?bolum=37 o bolumden baslar; ?dil=en
                var url = Application.absoluteURL ?? ""; var m = System.Text.RegularExpressions.Regex.Match(url, "bolum=([0-9]+)");
                var dm = System.Text.RegularExpressions.Regex.Match(url, "[?&]dil=([a-z]+)"); if (dm.Success && System.Array.IndexOf(MGLoc.Langs, dm.Groups[1].Value) >= 0) MGSave.lang = dm.Groups[1].Value;
                if (m.Success) MGSave.level = Mathf.Clamp(int.Parse(m.Groups[1].Value), 1, 9999);
            }
#endif
            MGDunya.Kur(transform);
            var cg = new GameObject("Tuval", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)); cg.transform.SetParent(transform);
            var c = cg.GetComponent<Canvas>(); Tuval = c; c.renderMode = RenderMode.ScreenSpaceOverlay; var sc = cg.GetComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new Vector2(1080, 1920); sc.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            tuval = MGSutun.Kur((RectTransform)cg.transform);      // genis pencerede butun arayuz ortadaki sutunda kalir
            var es = new GameObject("OlaySistemi", typeof(EventSystem), typeof(InputSystemUIInputModule)); es.transform.SetParent(transform);
            es.GetComponent<EventSystem>().pixelDragThreshold = 4;
            EkranRoot = MGUI.Doldur(MGUI.Kutu(tuval, "Ekran", Vector2.zero, Vector2.zero));
            var g = MGUI.Doldur(MGUI.Kutu(tuval, "Pencereler", Vector2.zero, Vector2.zero)); guvenli = g; ModalRoot = g;
            var ust = MGUI.Doldur(MGUI.Kutu(tuval, "Bildirimler", Vector2.zero, Vector2.zero)); ust.gameObject.AddComponent<MGGuvenliAlan>(); MGToast.Create(ust);
            MGAudio.Create(transform);
            StartCoroutine(Acilis());
        }

        IEnumerator Acilis()
        {
            // D&S acilis standardi (butun oyunlarda ayni): sistemin acilis resmi aynen durur, logo ust ortada belirir, sonra resim 0,45 sn'de solup hafifce buyur.
            var kok = MGUI.Doldur(MGUI.Kutu(tuval, "Acilis", Vector2.zero, Vector2.zero)); var gr = MGUI.Grup(kok.gameObject); var ort = MGUI.Doldur(MGUI.Kutu(kok, "Resim", Vector2.zero, Vector2.zero)); MGUI.Zemin(ort, "acilis_tam");
            var lo = MGUI.Img(kok, "logo_" + (MGSave.lang == "tr" ? "tr" : "en"), Vector2.zero, new Vector2(713, 368)).rectTransform; lo.localScale = Vector3.zero; bool sakin = MGSave.reduceMotion;
            yield return null; yield return null;
            void LogoYer(float o) { lo.anchoredPosition = new Vector2(0, kok.rect.height * 0.33f); lo.localScale = Vector3.one * Mathf.Min(1f, kok.rect.height * 0.5625f / 1080f) * o; }   // tuval olcegi ilk karelerde oturur: her karede okunur
            float Adim() => Mathf.Min(MGTime.Dt, 1f / 30f);                                                                                                                             // yukleme takilsa da gecis atlanmaz
            _ = MGBolumler.Sayi; yield return null; for (int i = 0; i < MGEsya.Sayi; i++) { MGModel.Orgu(MGEsya.Al(i).ad); if (i % 6 == 5) yield return null; } yield return null;
            if (MGSave.level == 1 && !MGDebugTour.Sessiz) Oyna(1); else EvGoster();   // ilk acilista dogrudan ilk bolum
            for (float t = 0; t < 0.45f; t += Adim()) { LogoYer(sakin ? 1 : Mathf.LerpUnclamped(0.55f, 1f, MGAnim.OutBack(t / 0.45f, 1.6f))); yield return null; }
            for (float t = 0; t < 0.5f; t += Adim()) { LogoYer(1); yield return null; }
            for (float t = 0; t < 0.45f; t += Adim()) { gr.alpha = 1 - t / 0.45f; if (!sakin) ort.localScale = Vector3.one * (1 + 0.05f * t / 0.45f); yield return null; }
            Destroy(kok.gameObject);
            MGAds.Init(); MGStore.Init(); MGPush.Reschedule();
            if (MGDebugTour.TestWanted) { MGSinama.Kur(); Debug.Log("SINAMA_HAZIR"); }
            if (MGDebugTour.VideoMode) StartCoroutine(MGDebugTour.VideoRun());
            else if (MGDebugTour.MagazaWanted) StartCoroutine(MGDebugTour.MagazaRun()); else if (MGDebugTour.Wanted) StartCoroutine(MGDebugTour.Run());
            else if (MGDebugTour.BotWanted) StartCoroutine(MGDebugTour.BotRun());
        }

        void Temizle() { MGUI.Sil(EkranRoot); MGUI.Sil(ModalRoot); Ev = null; Oyun = null; }
        public void EvGoster() { if (Oyun != null && !Oyun.S.kazandi) MGOlay.BolumBitti(false, Oyun.Hamle, 0, false, Oyun.Kaybetti ? "stuck" : "quit"); Temizle(); Ev = MGEv.Kur(EkranRoot); MGAudio.SetMusic(0); }
        public void Oyna(int n) { if (Oyun != null && !Oyun.S.kazandi) MGOlay.BolumBitti(false, Oyun.Hamle, 0, false, Oyun.Kaybetti ? "stuck" : "restart"); Temizle(); MGOlay.BolumBasla(n, n < MGSave.level ? "replay" : "normal"); Oyun = MGOyun.Kur(EkranRoot, n); MGAudio.SetMusic(n % 2 == 0 ? 2 : 1); }
        // bolum bitti: kayit, odul, pencere. Duzen: dolap en cok kac goz doldu
        public void BolumKazanildi(MGOyun o)
        {
            int n = o.n, d = o.DevamSay > 0 ? 1 : o.S.enDolu <= 2 ? 3 : o.S.enDolu <= 4 ? 2 : 1, od = MGSave.Odul(o.B.zorluk) + (d - 1) * 5 + Mathf.Min(MGSave.seri, 5) * 2; if (n >= MGSave.level) MGSave.level = n + 1; MGSave.seri++; MGSave.enSeri = Mathf.Max(MGSave.enSeri, MGSave.seri); MGSave.altin += od; MGSave.kazanilan++; MGSave.sepet += o.B.S; MGSave.toplanan += o.B.N; MGSave.Save(); MGSave.PushCloud(); MGOlay.BolumBitti(true, o.Hamle, d, o.DevamSay > 0); MGPaneller.Kazandin(o, od, d);
        }
        public void Yenile() { if (Ev != null) Ev.Yenile(); if (Oyun != null) Oyun.Hud.GucYaz(); MGPaneller.Yenile(); }
        public void DilDegis(string l) { MGSave.lang = l; MGSave.Save(); EvGoster(); }
        void OnApplicationPause(bool p) { if (p && hazir) { MGSave.Save(); MGSave.PushCloud(); MGPush.Reschedule(); } }
        void OnApplicationQuit() { if (hazir) MGSave.Save(); }      // kayit okunmadan uzerine yazma
        void Update()
        {
            if (!hazir) return;
#if UNITY_ANDROID && !UNITY_EDITOR
            if (MGGeriTusu.Al()) Geri();
#else
            var k = UnityEngine.InputSystem.Keyboard.current; if (k != null && k.escapeKey.wasPressedThisFrame) Geri();
#endif
        }
        // ilk basista sorar, 2,5 sn icinde ikinci basista oyun arkaya gecer (kapali test geri bildirimi, 25 Ara 2026)
        float geriZamani = -9f;
        void Cik()
        {
            if (Application.platform != RuntimePlatform.Android) return;
            if (Time.unscaledTime - geriZamani > 2.5f) { geriZamani = Time.unscaledTime; MGToast.Show(MGLoc.T("geri.cik"), 2f); return; }
            geriZamani = -9f; MGSave.Save();
#if UNITY_ANDROID && !UNITY_EDITOR
            try { using (var up = new AndroidJavaClass("com.unity3d.player.UnityPlayer")) using (var act = up.GetStatic<AndroidJavaObject>("currentActivity")) act.Call<bool>("moveTaskToBack", true); }
            catch (System.Exception) { Application.Quit(); }
#endif
        }
        void Geri()   // Android geri tusu
        {
            MGPencere ust = null; foreach (Transform t in ModalRoot) { var p = t.GetComponent<MGPencere>(); if (p != null) ust = p; }
            if (ust != null) { if (ust.geri != null) { var g = ust.geri; ust.geri = null; g(); } else if (ust.disKapat) ust.Kapat(); return; }
            if (Oyun != null) MGPaneller.Duraklat(Oyun); else Cik();
        }
    }
}
