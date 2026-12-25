using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PatiVapuru
{
    // Kodla uGUI uretimi. Tasarim cozunurlugu 1080x1920. Konumlar: capa (0..1) + piksel kayma, orta mil.
    public static class PVUI
    {
        public static readonly Vector2 Orta = new Vector2(0.5f, 0.5f), Ust = new Vector2(0.5f, 1f), Alt = new Vector2(0.5f, 0f);

        public static RectTransform Kutu(Transform ust, string ad, Vector2 capa, Vector2 yer, Vector2 boy)
        {
            var rt = (RectTransform)new GameObject(ad, typeof(RectTransform)).transform; rt.SetParent(ust, false);
            rt.anchorMin = rt.anchorMax = capa; rt.anchoredPosition = yer; rt.sizeDelta = boy; return rt;
        }
        public static RectTransform Kutu(Transform ust, string ad, Vector2 yer, Vector2 boy) => Kutu(ust, ad, Orta, yer, boy);
        public static RectTransform Doldur(RectTransform rt, float sol = 0, float alt = 0, float sag = 0, float ust = 0)
        { rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = new Vector2(sol, alt); rt.offsetMax = new Vector2(-sag, -ust); return rt; }

        public static Image Img(Transform ust, string gorsel, Vector2 yer, Vector2 boy, Color? renk = null, Vector2? capa = null, bool isin = false)
        {
            var rt = Kutu(ust, gorsel, capa ?? Orta, yer, boy); var im = rt.gameObject.AddComponent<Image>(); im.sprite = PVArt.Get(gorsel); im.color = renk ?? Color.white; im.raycastTarget = isin;
            if (im.sprite != null && im.sprite.border.sqrMagnitude > 0) im.type = Image.Type.Sliced; else im.preserveAspect = !gorsel.StartsWith("px") && !gorsel.StartsWith("bg_");
            return im;
        }
        public static Text Txt(Transform ust, string s, int punto, Color renk, Vector2 yer, Vector2 boy, bool kalin = true, TextAnchor hiza = TextAnchor.MiddleCenter, Vector2? capa = null)
        {
            var rt = Kutu(ust, "Yazi", capa ?? Orta, yer, boy); var t = rt.gameObject.AddComponent<Text>();
            t.font = kalin ? PVArt.Kalin : PVArt.Orta; t.text = s; t.fontSize = punto; t.color = renk; t.alignment = hiza; t.raycastTarget = false; t.lineSpacing = kalin ? 0.86f : 0.96f; t.supportRichText = true;
            t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow; return t;
        }
        // sigmazsa kucult
        public static Text Sigdir(Text t, int enAz) { t.resizeTextForBestFit = true; t.resizeTextMinSize = enAz; t.resizeTextMaxSize = t.fontSize; t.verticalOverflow = VerticalWrapMode.Truncate; return t; }
        public static Text Kontur(Text t, Color c, float k = 3f) { var o = t.gameObject.AddComponent<Outline>(); o.effectColor = c; o.effectDistance = new Vector2(k, -k); var o2 = t.gameObject.AddComponent<Shadow>(); o2.effectColor = c; o2.effectDistance = new Vector2(0, -k * 1.8f); return t; }

        public static Button Tikla(GameObject g, Action a, bool ses = true)
        {
            var b = g.AddComponent<Button>(); b.transition = Selectable.Transition.None; var n = b.navigation; n.mode = Navigation.Mode.None; b.navigation = n;
            b.onClick.AddListener(() => { if (ses) PVAudio.Tap(); PVHaptics.Play(PVHaptics.Kind.Light); a?.Invoke(); }); g.AddComponent<PVBas>(); return b;
        }
        // renkli dugme; ikon varsa yaziyla birlikte ortalanir
        public static RectTransform Btn(Transform ust, string renk, string yazi, int punto, Vector2 yer, Vector2 boy, Action a, string ikon = null, Vector2? capa = null)
        {
            var im = Img(ust, "ui_btn_" + renk, yer, boy, null, capa, true); im.name = "Dugme:" + yazi; Tikla(im.gameObject, a);
            Color y = renk == "krem" || renk == "gri" || renk == "sari" ? PVRenk.Lacivert : Color.white;
            var t = Txt(im.transform, yazi, punto, y, new Vector2(0, 7), new Vector2(boy.x - 60, boy.y - 26));
            if (ikon != null) Sira(im.transform, 16, 7, boy.x - 64, Ikon(im.transform, ikon, punto * 1.3f, null, ikon.StartsWith("s_") ? y : Color.white), t); else Sigdir(t, 20);
            return im.rectTransform;
        }
        public static Image Ikon(Transform ust, string ikon, float boy, Vector2? yer = null, Color? c = null) => Img(ust, ikon, yer ?? Vector2.zero, new Vector2(boy, boy), c);
        // yuvarlak emaye dugme
        public static RectTransform Yuv(Transform ust, string renk, string ikon, float boy, Vector2 yer, Action a, Vector2? capa = null, float oran = 0.52f)
        {
            var im = Img(ust, "yb_" + renk, yer, new Vector2(boy, boy), null, capa, true); im.name = "Yuv:" + ikon; Tikla(im.gameObject, a);
            if (ikon != null) Ikon(im.transform, ikon, boy * oran, new Vector2(0, boy * 0.022f), ikon.StartsWith("s_") ? (renk == "krem" || renk == "sari" ? PVRenk.Lacivert : Color.white) : Color.white); return im.rectTransform;
        }
        // ogeleri yan yana, olculen genislikleriyle tam ortaya dizer
        public static void Sira(Transform ust, float bosluk, float y, float enCok, params Graphic[] g)
        {
            float top = 0; Text yz = null;
            foreach (var x in g) { if (x is Text t) { t.horizontalOverflow = HorizontalWrapMode.Overflow; t.alignment = TextAnchor.MiddleCenter; t.rectTransform.sizeDelta = new Vector2(t.preferredWidth + 2, Mathf.Max(t.rectTransform.sizeDelta.y, t.fontSize * 1.5f)); yz = t; } top += x.rectTransform.sizeDelta.x; }
            top += bosluk * (g.Length - 1);
            if (enCok > 0 && top > enCok && yz != null)
            {
                float diger = top - yz.rectTransform.sizeDelta.x; float k = Mathf.Max(0.4f, (enCok - diger) / yz.rectTransform.sizeDelta.x); yz.fontSize = Mathf.FloorToInt(yz.fontSize * k);
                yz.rectTransform.sizeDelta = new Vector2(yz.preferredWidth + 2, yz.rectTransform.sizeDelta.y); top = diger + yz.rectTransform.sizeDelta.x;
            }
            float px = -top / 2;
            foreach (var x in g) { var r = x.rectTransform; r.anchorMin = r.anchorMax = r.pivot = Orta; r.anchoredPosition = new Vector2(px + r.sizeDelta.x / 2, y); px += r.sizeDelta.x + bosluk; }
        }
        public static CanvasGroup Grup(GameObject g) { var c = g.GetComponent<CanvasGroup>(); return c != null ? c : g.AddComponent<CanvasGroup>(); }
        public static void Sil(Transform t) { for (int i = t.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(t.GetChild(i).gameObject); }
        // tam ekran zemin (en-boy korunarak kaplar)
        public static Image Zemin(Transform ust, string ad)
        {
            var rt = Kutu(ust, "Zemin", Vector2.zero, Vector2.zero); Doldur(rt); var im = rt.gameObject.AddComponent<Image>(); im.sprite = PVArt.Get(ad); im.raycastTarget = false;
            var f = rt.gameObject.AddComponent<AspectRatioFitter>(); f.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent; f.aspectRatio = 1080f / 1920f; return im;
        }
    }

    // Pencere: karartma + kart (zincirle asili emaye tabela baslik, istege bagli kapat)
    public class PVPencere : MonoBehaviour
    {
        public RectTransform kart; public Transform ic; CanvasGroup g; bool kapandi; public Action kapaninca, geri; public bool disKapat;      // geri: Android geri tusunun yapacagi is (disaridan kapanmayan kartlarda)
        public static PVPencere Ac(string ad, Vector2 boy, string baslik, bool kapat, float y = 0)
        {
            var rt = PVUI.Kutu(PVApp.I.ModalRoot, ad, Vector2.zero, Vector2.zero); PVUI.Doldur(rt); var p = rt.gameObject.AddComponent<PVPencere>();
            var kar = PVUI.Img(rt, "px", Vector2.zero, Vector2.zero, PVRenk.H("071A38", 0.62f), null, true); PVUI.Doldur(kar.rectTransform, -400, -400, -400, -400); kar.name = "Karartma";
            kar.gameObject.AddComponent<Button>().onClick.AddListener(() => { if (p.disKapat) p.Kapat(); });
            p.kart = PVUI.Kutu(rt, "Kart", new Vector2(0, y), boy);
            var go = PVUI.Img(p.kart, "ui_golge", new Vector2(0, -20), boy + new Vector2(100, 100), new Color(1, 1, 1, 0.5f)); go.name = "Golge";
            var ze = PVUI.Img(p.kart, "ui_panel", Vector2.zero, boy, null, null, true); ze.name = "Zemin"; p.ic = ze.transform;
            if (baslik != null)
            {
                var s = PVUI.Img(p.ic, "ui_tabela", new Vector2(0, 6), new Vector2(Mathf.Min(boy.x - 90, 760), 142), null, PVUI.Ust); s.name = "Serit"; for (int i = -1; i <= 1; i += 2) { var c = PVUI.Img(p.ic, "ui_zincir", new Vector2(i * (s.rectTransform.sizeDelta.x / 2 - 96), 92), new Vector2(30, 74), null, PVUI.Ust); c.name = "Kemer"; }
                PVUI.Sigdir(PVUI.Txt(s.transform, baslik, 58, Color.white, new Vector2(0, 5), new Vector2(s.rectTransform.sizeDelta.x - 110, 84)), 28);
            }
            if (kapat) { p.disKapat = true; var k = PVUI.Yuv(p.ic, "kirmizi", "s_x", 112, new Vector2(-14, -14), () => p.Kapat(), Vector2.one, 0.46f); k.name = "Kapat"; }
            p.g = PVUI.Grup(rt.gameObject); p.StartCoroutine(p.Gir()); return p;
        }
        IEnumerator Gir()
        {
            bool sakin = PVSave.reduceMotion; g.alpha = 0;
            yield return PVAnim.Run(sakin ? 0.12f : 0.34f, t => { g.alpha = Mathf.Clamp01(t * 3f); kart.localScale = Vector3.one * (sakin ? 1f : Mathf.LerpUnclamped(0.72f, 1f, PVAnim.OutBack(t, 1.5f))); });
        }
        public void Kapat(Action sonra = null)
        {
            if (kapandi) return; kapandi = true; g.interactable = false; g.blocksRaycasts = false; PVApp.I.StartCoroutine(Cik(sonra));
        }
        IEnumerator Cik(Action sonra)
        {
            yield return PVAnim.Run(0.14f, t => { if (this == null) return; g.alpha = 1 - t; kart.localScale = Vector3.one * (1 - 0.12f * t); });
            if (this != null) Destroy(gameObject); sonra?.Invoke(); kapaninca?.Invoke();
        }
    }

    public class PVBas : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        float o = 1, h = 1, v;
        public void OnPointerDown(PointerEventData e) => h = 0.92f;
        public void OnPointerUp(PointerEventData e) => h = 1; public void OnPointerExit(PointerEventData e) => h = 1;
        void OnDisable() { o = h = 1; v = 0; transform.localScale = Vector3.one; }
        void Update() { if (o == h && v == 0) return; float dt = Mathf.Min(PVTime.Dt, 0.033f); v += ((h - o) * 480 - v * 20) * dt; o += v * dt; if (Mathf.Abs(h - o) < 0.001f && Mathf.Abs(v) < 0.01f) { o = h; v = 0; } transform.localScale = new Vector3(o, o, 1); }
    }

    // hafif suzulme (ari, cicek)
    public class PVSuzul : MonoBehaviour
    {
        public float gen = 14, hiz = 1.6f, don = 3; float f; Vector2 ilk; RectTransform rt; bool var;
        public void Baslat() { rt = (RectTransform)transform; ilk = rt.anchoredPosition; f = UnityEngine.Random.value * 6; var = true; }
        void Update() { if (!var || PVSave.reduceMotion) return; float t = PVTime.T * hiz + f; rt.anchoredPosition = ilk + new Vector2(Mathf.Sin(t * 0.7f) * gen * 0.6f, Mathf.Sin(t) * gen); rt.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 0.8f) * don); }
    }

    public class PVGuvenliAlan : MonoBehaviour
    {
        Rect son; Vector2Int ek;
        void Update()
        {
            var sa = Screen.safeArea; if ((sa == son && ek.x == Screen.width && ek.y == Screen.height) || Screen.width <= 0) return; son = sa; ek = new Vector2Int(Screen.width, Screen.height);
            float x0 = PVSutun.X0, w = Mathf.Max(1, PVSutun.W); var rt = (RectTransform)transform; rt.anchorMin = new Vector2(Mathf.Clamp01((sa.xMin - x0) / w), sa.yMin / Screen.height); rt.anchorMax = new Vector2(Mathf.Clamp01((sa.xMax - x0) / w), sa.yMax / Screen.height); rt.offsetMin = rt.offsetMax = Vector2.zero;
        }
    }

    public class PVToast : MonoBehaviour
    {
        static PVToast I; RectTransform kart; Text t; CanvasGroup g; Coroutine co;
        public static void Create(Transform ust)
        {
            var im = PVUI.Img(ust, "ui_hap", new Vector2(0, -330), new Vector2(800, 110), null, PVUI.Ust); im.name = "Bildirim"; I = im.gameObject.AddComponent<PVToast>(); I.kart = im.rectTransform;
            I.t = PVUI.Txt(im.transform, "", 38, PVRenk.Lacivert, new Vector2(0, 2), Vector2.zero); I.g = PVUI.Grup(im.gameObject); I.g.alpha = 0; I.g.blocksRaycasts = false;
        }
        public static void Show(string s, float sure = 1.8f) { if (I == null) return; if (I.co != null) I.StopCoroutine(I.co); I.co = I.StartCoroutine(I.Goster(s, sure)); }
        IEnumerator Goster(string s, float sure)
        {
            t.text = s; t.fontSize = 38; float w = Mathf.Min(1000, t.preferredWidth + 110); bool iki = t.preferredWidth + 110 > 1000; kart.sizeDelta = new Vector2(w, iki ? 150 : 104); t.rectTransform.sizeDelta = new Vector2(w - 90, iki ? 130 : 90);
            yield return PVAnim.Run(0.2f, k => { g.alpha = k; kart.anchoredPosition = new Vector2(0, -330 + 26 * (1 - PVAnim.OutCubic(k))); });
            yield return PVTime.Wait(sure); yield return PVAnim.Run(0.25f, k => g.alpha = 1 - k);
        }
        public static void Gizle() { if (I != null) { if (I.co != null) I.StopCoroutine(I.co); I.g.alpha = 0; } }
    }

    // arayuz ustunde parcacik (yaprak, bal damlasi)
    public static class PVParca
    {
        public static void Sac(Transform ust, Vector2 yer, string gorsel, int n, float hiz, float boy, params Color[] renk)
        {
            if (PVSave.reduceMotion) n = Mathf.Min(n, 4);
            for (int i = 0; i < n; i++)
            {
                var im = PVUI.Img(ust, gorsel, yer, Vector2.one * boy * UnityEngine.Random.Range(0.6f, 1.2f), renk.Length > 0 ? renk[UnityEngine.Random.Range(0, renk.Length)] : Color.white); im.name = "Parca";
                var p = im.gameObject.AddComponent<PVParcacik>(); float a = UnityEngine.Random.value * Mathf.PI * 2; p.v = new Vector2(Mathf.Cos(a), Mathf.Sin(a) + 0.5f) * hiz * UnityEngine.Random.Range(0.4f, 1f); p.im = im; p.omur = UnityEngine.Random.Range(0.6f, 1.3f);
            }
        }
    }
    public class PVParcacik : MonoBehaviour
    {
        public Vector2 v; public Image im; public float omur; float t, don; void Start() => don = UnityEngine.Random.Range(-260f, 260f);
        void Update() { float dt = PVTime.Dt; t += dt; if (t >= omur) { Destroy(gameObject); return; } v += new Vector2(0, -1100) * dt; ((RectTransform)transform).anchoredPosition += v * dt; transform.Rotate(0, 0, don * dt); var c = im.color; c.a = Mathf.Clamp01((omur - t) * 3); im.color = c; }
    }
}
