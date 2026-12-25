using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace PatiVapuru
{
    // Giris noktasi: sahne kurulumu yok, her sey koddan kurulur.
    public class PVApp : MonoBehaviour
    {
        public static PVApp I { get; private set; }
        public Transform EkranRoot, ModalRoot; public PVEv Ev; public PVOyun Oyun; RectTransform guvenli, tuval; public Canvas Tuval;
        public RectTransform Guvenli => guvenli;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot() { if (I != null) return; var go = new GameObject("PatiVapuru"); DontDestroyOnLoad(go); I = go.AddComponent<PVApp>(); I.Kur(); }

        void Kur()
        {
            Application.targetFrameRate = 60;
            if (PVDebugTour.VideoMode) { Application.targetFrameRate = -1; Time.captureFramerate = 30; }
            PVSave.Load(); PVSutun.Yonler();
#if UNITY_WEBGL && !UNITY_EDITOR
            {   // onizleme: ?bolum=37 o bolumden baslar; ?dil=en
                var url = Application.absoluteURL ?? ""; var m = System.Text.RegularExpressions.Regex.Match(url, "bolum=([0-9]+)");
                var dm = System.Text.RegularExpressions.Regex.Match(url, "[?&]dil=([a-z]+)"); if (dm.Success && System.Array.IndexOf(PVLoc.Langs, dm.Groups[1].Value) >= 0) PVSave.lang = dm.Groups[1].Value;
                if (m.Success) PVSave.level = Mathf.Clamp(int.Parse(m.Groups[1].Value), 1, 9999);
            }
#endif
            PVDunya.Kur(transform);
            var cg = new GameObject("Tuval", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)); cg.transform.SetParent(transform);
            var c = cg.GetComponent<Canvas>(); Tuval = c; c.renderMode = RenderMode.ScreenSpaceOverlay; var sc = cg.GetComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new Vector2(1080, 1920); sc.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            tuval = PVSutun.Kur((RectTransform)cg.transform);      // genis pencerede butun arayuz ortadaki sutunda kalir
            var es = new GameObject("OlaySistemi", typeof(EventSystem), typeof(InputSystemUIInputModule)); es.transform.SetParent(transform);
            es.GetComponent<EventSystem>().pixelDragThreshold = 4;
            EkranRoot = PVUI.Doldur(PVUI.Kutu(tuval, "Ekran", Vector2.zero, Vector2.zero));
            var g = PVUI.Doldur(PVUI.Kutu(tuval, "Pencereler", Vector2.zero, Vector2.zero)); guvenli = g; ModalRoot = g;
            var ust = PVUI.Doldur(PVUI.Kutu(tuval, "Bildirimler", Vector2.zero, Vector2.zero)); ust.gameObject.AddComponent<PVGuvenliAlan>(); PVToast.Create(ust);
            PVAudio.Create(transform);
            StartCoroutine(Acilis());
        }

        IEnumerator Acilis()
        {
            // D&S acilis standardi (butun oyunlarda ayni): sistemin acilis resmi aynen durur, logo ust ortada belirir, sonra resim 0,45 sn'de solup hafifce buyur.
            var kok = PVUI.Doldur(PVUI.Kutu(tuval, "Acilis", Vector2.zero, Vector2.zero)); var gr = PVUI.Grup(kok.gameObject); var ort = PVUI.Doldur(PVUI.Kutu(kok, "Resim", Vector2.zero, Vector2.zero)); PVUI.Zemin(ort, "acilis_tam");
            var lo = PVUI.Img(kok, "logo_" + (PVSave.lang == "tr" ? "tr" : "en"), Vector2.zero, new Vector2(713, 368)).rectTransform; lo.localScale = Vector3.zero; bool sakin = PVSave.reduceMotion;
            yield return null; yield return null;
            void LogoYer(float o) { lo.anchoredPosition = new Vector2(0, kok.rect.height * 0.33f); lo.localScale = Vector3.one * Mathf.Min(1f, kok.rect.height * 0.5625f / 1080f) * o; }   // tuval olcegi ilk karelerde oturur: her karede okunur
            float Adim() => Mathf.Min(PVTime.Dt, 1f / 30f);                                                                                                                             // yukleme takilsa da gecis atlanmaz
            _ = PVBolumler.Sayi; yield return null; foreach (var m in new[] { "kedi", "vapur4", "vapur6", "vapur8" }) PVModel.Al(m); yield return null;
            if (PVSave.level == 1 && !PVDebugTour.Sessiz) Oyna(1); else EvGoster();   // ilk acilista dogrudan ilk bolum
            for (float t = 0; t < 0.45f; t += Adim()) { LogoYer(sakin ? 1 : Mathf.LerpUnclamped(0.55f, 1f, PVAnim.OutBack(t / 0.45f, 1.6f))); yield return null; }
            for (float t = 0; t < 0.5f; t += Adim()) { LogoYer(1); yield return null; }
            for (float t = 0; t < 0.45f; t += Adim()) { gr.alpha = 1 - t / 0.45f; if (!sakin) ort.localScale = Vector3.one * (1 + 0.05f * t / 0.45f); yield return null; }
            Destroy(kok.gameObject);
            PVAds.Init(); PVStore.Init(); PVPush.Reschedule();
            if (PVDebugTour.VideoMode) StartCoroutine(PVDebugTour.VideoRun());
            else if (PVDebugTour.MagazaWanted) StartCoroutine(PVDebugTour.MagazaRun()); else if (PVDebugTour.Wanted) StartCoroutine(PVDebugTour.Run());
            else if (PVDebugTour.BotWanted) StartCoroutine(PVDebugTour.BotRun());
        }

        void Temizle() { PVUI.Sil(EkranRoot); PVUI.Sil(ModalRoot); Ev = null; Oyun = null; }
        public void EvGoster() { if (Oyun != null) PVOlay.BolumBitti(false, Oyun.Sefer, 0, false, Oyun.Kaybetti ? "stuck" : "quit"); Temizle(); Ev = PVEv.Kur(EkranRoot); PVAudio.SetGameMusic(false); }
        public void Oyna(int n) { if (Oyun != null) PVOlay.BolumBitti(false, Oyun.Sefer, 0, false, Oyun.Kaybetti ? "stuck" : "restart"); Temizle(); if (PVBolumler.GeceMi(n)) PVOlay.BolumBasla(n - PVBolumler.GeceTaban + 1, "night"); else PVOlay.BolumBasla(n, n < PVSave.level ? "replay" : "normal"); Oyun = PVOyun.Kur(EkranRoot, n); PVAudio.SetMusic(PVBolumler.GeceMi(n) ? 2 : n % 2 == 0 ? 3 : 1); if (!PVDebugTour.Sessiz) StartCoroutine(PVAnim.Delay(.55f, () => { if (Oyun != null && Oyun.n == n && ModalRoot.childCount == 0) PVPaneller.BolumBasi(Oyun); })); }
        public void Yenile() { if (Ev != null) Ev.Yenile(); if (Oyun != null) Oyun.Hud.YardimciYaz(); PVPaneller.Yenile(); }
        public void DilDegis(string l) { PVSave.lang = l; PVSave.Save(); EvGoster(); }
        void OnApplicationPause(bool p) { if (p) { PVSave.Save(); PVSave.PushCloud(); PVPush.Reschedule(); } }
        void OnApplicationQuit() => PVSave.Save();
        void Update()
        {
            var k = UnityEngine.InputSystem.Keyboard.current; if (k != null && k.escapeKey.wasPressedThisFrame) Geri();
        }
        // ilk basista sorar, 2,5 sn icinde ikinci basista oyun arkaya gecer (kapali test geri bildirimi, 25 Ara 2026)
        float geriZamani = -9f;
        void Cik()
        {
            if (Application.platform != RuntimePlatform.Android) return;
            if (Time.unscaledTime - geriZamani > 2.5f) { geriZamani = Time.unscaledTime; PVToast.Show(PVLoc.T("geri.cik"), 2f); return; }
            geriZamani = -9f; PVSave.Save();
#if UNITY_ANDROID && !UNITY_EDITOR
            try { using (var up = new AndroidJavaClass("com.unity3d.player.UnityPlayer")) using (var act = up.GetStatic<AndroidJavaObject>("currentActivity")) act.Call<bool>("moveTaskToBack", true); }
            catch (System.Exception) { Application.Quit(); }
#endif
        }
        void Geri()   // Android geri tusu
        {
            PVPencere ust = null; foreach (Transform t in ModalRoot) { var p = t.GetComponent<PVPencere>(); if (p != null) ust = p; }
            if (ust != null) { if (ust.disKapat) ust.Kapat(); return; }
            if (Oyun != null) PVPaneller.Duraklat(Oyun); else Cik();
        }
    }
}
