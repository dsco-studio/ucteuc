using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace Vizir
{
    // Giris noktasi: sahne kurulumu yok, her sey koddan kurulur.
    public class VZApp : MonoBehaviour
    {
        public static VZApp I { get; private set; }
        public Transform EkranRoot, ModalRoot; public VZEv Ev; public VZOyun Oyun; RectTransform guvenli, tuval, sutun; public Canvas Tuval; public RectTransform Sutun => sutun;
        public RectTransform Guvenli => guvenli;
        // tuval olculeri 3B dunyaya (VZDunya) aktarilir: piksel, tuval ortasina gore
        public Vector2 TuvalBoy => tuval != null ? tuval.rect.size : Vector2.zero; public Vector3 TuvalDunya(Vector2 p) => tuval.TransformPoint(p + tuval.rect.center); public Vector2 TuvalNokta(Vector3 d) { var p = tuval.InverseTransformPoint(d); return (Vector2)p - tuval.rect.center; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot() { if (I != null) return; var go = new GameObject("Vizir"); DontDestroyOnLoad(go); I = go.AddComponent<VZApp>();
#if UNITY_ANDROID && !UNITY_EDITOR
            I.StartCoroutine(I.OnAcilis());
#else
            I.Kur();
#endif
        }

        bool hazir;          // oyun kuruldu mu (Android'de once acilis resmi cizilir)
#if UNITY_ANDROID && !UNITY_EDITOR
        // Android: motor acilir acilmaz yalniz acilis resmi cizilir (sistemin duragan resmiyle ayni kare, bkz. VZSplashSetup.AndroidResmi), oyun ondan sonra kurulur:
        // yukleme ve ilk golgelendirici derlemesi surerken ekranda bos/siyah kare kalmaz.
        System.Collections.IEnumerator OnAcilis()
        {
            if (UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline is UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset ra) ra.renderScale = .94f;      // ilk kare de ara dokudan cikar: renkler ilk andan dogru
            var k = Camera.main; if (k != null) k.cullingMask = 0;
            var spr = Resources.Load<Sprite>(Screen.width > Screen.height ? "Art/acilis_yatay" : "Art/acilis_tam"); GameObject g = null;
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
            Application.targetFrameRate = 60; VZSutun.Yonler();
            if (VZDebugTour.VideoMode) { Application.targetFrameRate = -1; Time.captureFramerate = 30; }
            VZSave.Load();
#if UNITY_WEBGL && !UNITY_EDITOR
            {   // onizleme: ?bolum=37 o bolumden baslar; ?dil=en
                var url = Application.absoluteURL ?? ""; var m = System.Text.RegularExpressions.Regex.Match(url, "bolum=([0-9]+)");
                if (url.Contains("dil=en")) VZSave.lang = VZDil.Kod = "en"; if (url.Contains("dil=tr")) VZSave.lang = VZDil.Kod = "tr";
                if (m.Success) VZSave.level = Mathf.Clamp(int.Parse(m.Groups[1].Value), 1, 9999);
            }
#endif
            var cam = Camera.main; if (cam == null) cam = new GameObject("Kamera", typeof(Camera)) { tag = "MainCamera" }.GetComponent<Camera>();
            var cg = new GameObject("Tuval", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)); cg.transform.SetParent(transform);
            var c = cg.GetComponent<Canvas>(); Tuval = c; c.renderMode = RenderMode.ScreenSpaceOverlay; var sc = cg.GetComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new Vector2(1080, 1920); sc.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            tuval = (RectTransform)cg.transform; sutun = VZSutunAlan.Kur(tuval);   // genis pencerede arayuz ortadaki sutunda kalir; 3B bahce iki yana uzanir (perde gerekmez)
            VZDunya.Kur(transform, cam);
            var es = new GameObject("OlaySistemi", typeof(EventSystem), typeof(InputSystemUIInputModule)); es.transform.SetParent(transform);
            es.GetComponent<EventSystem>().pixelDragThreshold = 4;
            EkranRoot = VZUI.Doldur(VZUI.Kutu(sutun, "Ekran", Vector2.zero, Vector2.zero));
            var g = VZUI.Doldur(VZUI.Kutu(sutun, "Pencereler", Vector2.zero, Vector2.zero)); guvenli = g; ModalRoot = g;
            VZGecis.Kur(tuval); var ust = VZUI.Doldur(VZUI.Kutu(sutun, "Bildirimler", Vector2.zero, Vector2.zero)); ust.gameObject.AddComponent<VZGuvenliAlan>(); VZToast.Create(ust);
            VZAudio.Create(transform);
            StartCoroutine(Acilis());
        }

        IEnumerator Acilis()
        {
            // D&S acilis standardi: sistemin acilis resmiyle ayni gorsel -> logo ana ekrandaki yerinde belirir -> resim 0,45 sn'de solar ve hafif yakinlasir (logo yerinde kalir, atlama olmaz).
            // Yukleme ve ilk 3B kareler resim dururken yapilir (takilma gorunmez); adim 1/30 sn ile sinirli, boylece hicbir takilma gecisi atlatmaz.
            bool genis = VZSutun.Var; string ad = genis ? "acilis_yatay" : "acilis_tam"; var ort = VZUI.Doldur(VZUI.Kutu(genis ? tuval : sutun, "Acilis", Vector2.zero, Vector2.zero)); var ze = VZUI.Zemin(ort, ad); ze.raycastTarget = true; var gr = VZUI.Grup(ort.gameObject);
            var ga = VZUI.Doldur(VZUI.Kutu(ort, "Guvenli", Vector2.zero, Vector2.zero)); ga.gameObject.AddComponent<VZGuvenliAlan>(); var lo = VZEv.Logo(ga); lo.localScale = Vector3.zero; Canvas.ForceUpdateCanvases();
            yield return null; yield return null; _ = VZLevels.Count; yield return null; _ = VZLevels.Kabul.Count; yield return null; _ = VZLevels.Yaygin.Count; yield return null;
            EvGoster(); for (int i = 0; i < 4; i++) yield return null;
            float Adim() => Mathf.Min(VZTime.Dt, 1f / 30f); bool sakin = VZSave.reduceMotion;
            for (float t = 0; t < 0.45f; t += Adim()) { lo.localScale = Vector3.one * (sakin ? 1 : Mathf.LerpUnclamped(0.55f, 1f, VZAnim.OutBack(t / 0.45f, 1.6f))); yield return null; } lo.localScale = Vector3.one;
            for (float t = 0; t < 0.5f; t += Adim()) yield return null;
            for (float t = 0; t < 0.45f; t += Adim()) { float u = t / 0.45f; gr.alpha = 1 - u * u * (3 - 2 * u); if (!sakin) ze.rectTransform.localScale = Vector3.one * (1 + 0.05f * u); yield return null; } Destroy(ort.gameObject); VZArt.Birak(ad);
            VZTest.Kur(); VZAds.Init(); VZStore.Init(); VZPush.Reschedule();
            if (VZDebugTour.VideoMode) StartCoroutine(VZDebugTour.VideoRun());
            else if (VZDebugTour.Wanted) StartCoroutine(VZDebugTour.Run());
            else if (VZDebugTour.BotWanted) StartCoroutine(VZDebugTour.BotRun());
        }

        void Temizle() { if (Oyun != null) VZOlay.BolumBitti(false, Oyun.S != null ? Oyun.S.ucus : 0, 0, Oyun.yardimli, Oyun.Bitti ? "moves" : "quit"); VZUI.Sil(EkranRoot); VZUI.Sil(ModalRoot); EkranRoot.gameObject.SetActive(true); Ev = null; Oyun = null; }      // Kovan Koyu acikken ekran kapali durur: baska sayfaya gecince geri acilir
        public void EvGoster() { Temizle(); Ev = VZEv.Kur(EkranRoot); VZAudio.SetGameMusic(false); }
        public void Oyna(int n) { Temizle(); VZOlay.BolumBasla(n, n < VZSave.level ? "replay" : "normal"); Oyun = VZOyun.Kur(EkranRoot, n, false); VZAudio.SetGameMusic(true); }
        public void MektupOyna() { Temizle(); VZOlay.BolumBasla(0, "daily"); Oyun = VZOyun.Kur(EkranRoot, VZLevels.GunNo(), false); VZAudio.SetGameMusic(true); }
        public void Tekrar(VZOyun o) { if (o.sonsuz) SonsuzOyna(); else if (o.mektup) MektupOyna(); else Oyna(o.n); }
        public void SonsuzOyna() { Temizle(); VZOlay.BolumBasla(0, "endless"); Oyun = VZOyun.Kur(EkranRoot, 0, true); VZAudio.SetMusic(2); }
        public void Yenile() { if (Ev != null) Ev.Yenile(); if (Oyun != null) Oyun.Yenile(); VZDukkan.Yenile(); }
        public void DilDegis(string l) { VZSave.lang = l; VZDil.Kod = l; VZSave.Save(); EvGoster(); }
        void OnApplicationPause(bool p) { if (p && hazir) { VZSave.Save(); VZSave.PushCloud(); VZPush.Reschedule(); } }
        void OnApplicationQuit() { if (hazir) VZSave.Save(); }      // kayit okunmadan uzerine yazma
        void Update()
        {
            if (!hazir) return;
#if UNITY_ANDROID && !UNITY_EDITOR
            if (VZGeriTusu.Al()) Geri();
#else
            var k = UnityEngine.InputSystem.Keyboard.current; if (k != null && k.escapeKey.wasPressedThisFrame) Geri();
#endif
        }
        // ilk basista sorar, 2,5 sn icinde ikinci basista oyun arkaya gecer (kapali test geri bildirimi, 25 Ara 2026)
        float geriZamani = -9f;
        void Cik()
        {
            if (Application.platform != RuntimePlatform.Android) return;
            if (Time.unscaledTime - geriZamani > 2.5f) { geriZamani = Time.unscaledTime; VZToast.Show(VZLoc.T("geri.cik"), 2f); return; }
            geriZamani = -9f; VZSave.Save();
#if UNITY_ANDROID && !UNITY_EDITOR
            try { using (var up = new AndroidJavaClass("com.unity3d.player.UnityPlayer")) using (var act = up.GetStatic<AndroidJavaObject>("currentActivity")) act.Call<bool>("moveTaskToBack", true); }
            catch (System.Exception) { Application.Quit(); }
#endif
        }
        void Geri()   // Android geri tusu
        {
            VZPencere ust = null; foreach (Transform t in ModalRoot) { var p = t.GetComponent<VZPencere>(); if (p != null) ust = p; }
            if (ust != null) { if (ust.geri != null) { var g = ust.geri; ust.geri = null; g(); } else if (ust.disKapat) ust.Kapat(); return; }
            if (Oyun != null) Oyun.Duraklat(); else Cik();
        }
    }
}
