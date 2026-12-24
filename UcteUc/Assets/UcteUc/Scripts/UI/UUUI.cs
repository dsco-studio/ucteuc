using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UcteUc
{
    // Kodla uGUI uretimi icin kucuk fabrika. Tasarim cozunurlugu 1080x1920.
    public static class UUUI
    {
        public static RectTransform Rect(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        public static RectTransform Stretch(RectTransform rt, float l = 0, float b = 0, float r = 0, float t = 0)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(l, b);
            rt.offsetMax = new Vector2(-r, -t);
            return rt;
        }

        // anchor: (0..1, 0..1) ekran icindeki nokta; pos: o noktaya gore piksel kayma
        public static RectTransform Place(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size, Vector2? pivot = null)
        {
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = pivot ?? new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        public static Image Img(Transform parent, string name, Sprite s, Color c, bool raycast = false)
        {
            var rt = Rect(parent, name);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = s;
            img.color = c;
            img.raycastTarget = raycast;
            if (s != null && s.border.sqrMagnitude > 0) img.type = UnityEngine.UI.Image.Type.Sliced;
            if (s != null && (s.name == "ui_pill" || s.name == "ui_pill_border")) rt.gameObject.AddComponent<UUHap>();
            return img;
        }

        public static Text Txt(Transform parent, string str, int size, Color c, bool bold = false,
                                TextAnchor align = TextAnchor.MiddleCenter)
        {
            var rt = Rect(parent, "Yazi");
            var tx = rt.gameObject.AddComponent<Text>();
            tx.font = bold ? UUArt.BoldFont : UUArt.UIFont;
            tx.text = str;
            tx.fontSize = size;
            tx.color = c;
            tx.alignment = align;
            tx.raycastTarget = false;
            tx.horizontalOverflow = HorizontalWrapMode.Wrap;
            tx.verticalOverflow = VerticalWrapMode.Overflow;
            tx.lineSpacing = 1.05f;
            if (size >= 14 && size <= 44) { rt.gameObject.AddComponent<UUBuyuk>().taban = size; if (UUSave.big) tx.fontSize = Mathf.RoundToInt(size * 1.16f); }
            return tx;
        }

        // yumusak golgeli kart
        public static Image Card(Transform parent, string name, Vector2 size, Color c, float shadow = 0.28f)
        {
            var root = Rect(parent, name);
            root.sizeDelta = size;
            var sh = Img(root, "Golge", UUArt.Shadow, new Color(0.12f, 0.05f, 0.02f, shadow));
            Stretch(sh.rectTransform, -34, -46, -34, -22);
            var bg = Img(root, "Zemin", UUArt.CardBg, c, true);
            Stretch(bg.rectTransform);
            // ince altin cerceve
            var br = Img(bg.transform, "Cerceve", UUArt.CardBorder, UUColors.A(UUColors.Wood, 0.85f));
            Stretch(br.rectTransform);
            return bg;
        }

        // buyuk madalyonlar icin yapay zeka altin halka (ebeveyn dairenin ustune, biraz tasarak)
        public static Image GoldRing(Transform parent)
        {
            var r = Img(parent, "Halka", UUArt.Get("portrait_ring"), Color.white);
            r.preserveAspect = true;
            var rt = r.rectTransform;
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
            float pad = ((RectTransform)parent).sizeDelta.x * 0.05f;
            rt.offsetMin = new Vector2(-pad, -pad); rt.offsetMax = new Vector2(pad, pad);
            return r;
        }

        // ikon + yazi grubunu bulundugu kutunun tam ortasina hizalar (yazi genisligi olculur)
        public static void CenterRow(Graphic icon, Text t, float gap = 10f, float maxW = 0f, float dy = 2f)
        {
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.alignment = TextAnchor.MiddleCenter;
            float tw = t.preferredWidth;
            if (maxW > 0 && tw > maxW)
            {
                t.fontSize = Mathf.Max(14, Mathf.FloorToInt(t.fontSize * maxW / tw));
                tw = t.preferredWidth;
            }
            float iw = icon.rectTransform.sizeDelta.x;
            float total = iw + gap + tw;
            var irt = icon.rectTransform;
            irt.anchorMin = irt.anchorMax = new Vector2(0.5f, 0.5f); irt.pivot = new Vector2(0.5f, 0.5f);
            irt.anchoredPosition = new Vector2(-total / 2f + iw / 2f, dy);
            var trt = t.rectTransform;
            trt.anchorMin = trt.anchorMax = new Vector2(0.5f, 0.5f); trt.pivot = new Vector2(0.5f, 0.5f);
            trt.sizeDelta = new Vector2(tw + 6, Mathf.Max(trt.sizeDelta.y, t.fontSize * 1.6f));
            trt.anchoredPosition = new Vector2(-total / 2f + iw + gap + tw / 2f, dy);
        }

        // ikon ve kisa yazilardan olusan satir (yazi yerine gorsel): "@ikon" ikon, digerleri yazi; " " bosluk.
        // Hepsi olculup kutunun tam ortasina dizilir.
        public static RectTransform IconRow(Transform parent, float h, Color textColor, params string[] parts)
        {
            var row = Rect(parent, "IkonSatiri");
            row.anchorMin = row.anchorMax = new Vector2(0.5f, 0.5f);
            row.anchoredPosition = new Vector2(0, 4);
            var items = new System.Collections.Generic.List<RectTransform>();
            var widths = new System.Collections.Generic.List<float>();
            foreach (var p in parts)
            {
                if (p == " ") { items.Add(null); widths.Add(h * 0.45f); continue; }
                if (p.StartsWith("@"))
                {
                    var ic = Icon(row, p.Substring(1), new Vector2(h, h), UUArt.IsColorIcon(p.Substring(1)) ? Color.white : textColor);
                    items.Add(ic.rectTransform); widths.Add(h);
                }
                else
                {
                    var t = Txt(row, p, Mathf.RoundToInt(h * 0.72f), textColor, true);
                    t.horizontalOverflow = HorizontalWrapMode.Overflow;
                    float w = t.preferredWidth + 4;
                    t.rectTransform.sizeDelta = new Vector2(w, h);
                    var o = t.gameObject.AddComponent<Shadow>();
                    o.effectColor = new Color(0, 0, 0, 0.25f); o.effectDistance = new Vector2(0, -2);
                    items.Add(t.rectTransform); widths.Add(w);
                }
            }
            const float gap = 6f;
            float total = 0; foreach (var w in widths) total += w; total += gap * (widths.Count - 1);
            float x = -total / 2f;
            for (int i = 0; i < items.Count; i++)
            {
                if (items[i] != null)
                {
                    items[i].anchorMin = items[i].anchorMax = items[i].pivot = new Vector2(0.5f, 0.5f);
                    items[i].anchoredPosition = new Vector2(x + widths[i] / 2f, 0);
                }
                x += widths[i] + gap;
            }
            row.sizeDelta = new Vector2(total, h);
            return row;
        }

        // pencere zemini: ceviz cerceveli parsomen (9 dilim), altinda yumusak golge
        public static Image Panel(Transform parent, string name, Vector2 size)
        {
            var root = Rect(parent, name);
            root.sizeDelta = size;
            var sh = Img(root, "Golge", UUArt.Shadow, new Color(0.10f, 0.04f, 0.01f, 0.40f));
            Stretch(sh.rectTransform, -40, -56, -40, -26);
            var bg = Img(root, "Zemin", UUArt.Panel, Color.white, true);
            bg.pixelsPerUnitMultiplier = 1.3f;   // cerceve ~32 px: icerige yer kalsin
            Stretch(bg.rectTransform);
            return bg;
        }

        // basligin arkasina serit (kirmizi/yesil); yazinin genisligine gore uzar
        public static Image Ribbon(Transform parent, Text title, bool green = false)
        {
            var r = Img(parent, "Serit", green ? UUArt.RibbonGreen : UUArt.RibbonRed, Color.white);
            r.preserveAspect = false;
            var trt = title.rectTransform;
            r.rectTransform.anchorMin = trt.anchorMin; r.rectTransform.anchorMax = trt.anchorMax;
            r.rectTransform.pivot = trt.pivot;
            float w = Mathf.Clamp(title.preferredWidth + 260, 520, 820);
            r.rectTransform.sizeDelta = new Vector2(w, Mathf.Min(w * 0.27f, 150f));
            trt.sizeDelta = new Vector2(w * 0.69f, trt.sizeDelta.y); Fit(title, 28);   // yazi seridin duz bandindan tasmasin (uclar kuyruk)
            // seridin kumas bandinin merkezi gorsel merkezinin biraz ustunde (gorselden olculdu): yazi bandin ortasina gelsin
            r.rectTransform.anchoredPosition = trt.anchoredPosition + new Vector2(0, -r.rectTransform.sizeDelta.y * 0.041f);
            r.transform.SetSiblingIndex(title.transform.GetSiblingIndex());
            title.color = UUColors.Cream;
            var o = title.GetComponent<Outline>();
            if (o == null) o = title.gameObject.AddComponent<Outline>();
            o.effectColor = new Color(0.04f, 0.13f, 0.20f, 0.7f);
            o.effectDistance = new Vector2(2, -2);
            return r;
        }

        public static Button Btn(Transform parent, string name, Vector2 size, Color c, Action onClick,
                                    Sprite sprite = null, bool shadow = true)
        {
            var rt = Rect(parent, name);
            rt.sizeDelta = size;
            Image face; float kal = 0;
            if (sprite == null && shadow && c.a > 0.5f)
            {
                // boyali ahsap blok: altta ahsap yan (boyanmaz), ustte renge boyanan yuz; iki parca ayni tuvalde cizildi
                var yan = Img(rt, "Golge", UUArt.BlokYan, Color.white); Blok(yan, size.y, 20f);
                face = Img(rt, "Yuz", UUArt.BlokYuz, c, true); kal = 18f / Blok(face, size.y, 0f);
            }
            else
            {
                if (shadow)
                {
                    var sh = Img(rt, "Golge", sprite ?? UUArt.Btn3D, new Color(0.10f, 0.04f, 0.01f, 0.28f));
                    Stretch(sh.rectTransform, 2, -9, 2, 9);
                }
                face = Img(rt, "Yuz", sprite ?? UUArt.Btn3D, c, true);
                Stretch(face.rectTransform);
            }
            var b = rt.gameObject.AddComponent<Button>();
            b.targetGraphic = face;
            b.transition = Selectable.Transition.None;
            var nav = b.navigation; nav.mode = Navigation.Mode.None; b.navigation = nav;
            b.onClick.AddListener(() =>
            {
                UUAudio.Tap();
                UUHaptics.Play(UUHaptics.Kind.Light);
                onClick?.Invoke();
            });
            var bas = rt.gameObject.AddComponent<UUPress>(); bas.Target = face.rectTransform; bas.Derin = kal * 0.75f;
            return b;
        }

        // 9 dilimli blogu kutusuna oturtur (yan parcanin cevresinde golge payi var, yuzunkinde yok); koseler alcak dugmede kuculur. Doner: kuculme orani.
        static float Blok(Image im, float h, float pay)
        {
            float k = Mathf.Max(1f, 112f / Mathf.Max(40f, h)); im.pixelsPerUnitMultiplier = 1.5f * k; pay /= k;
            Stretch(im.rectTransform, -pay, -pay * 1.3f, -pay, -pay * 0.7f); return k;
        }

        // hazir boyali parca (ab_*.png, yogunluk 1,5): boyu gorselden gelir
        public static Image Parca(Transform parent, string name, string dosya, float olcek = 1f, bool isin = false)
        {
            var sp = UUArt.Get(dosya); var im = Img(parent, name, sp, Color.white, isin); im.rectTransform.sizeDelta = new Vector2(sp.texture.width, sp.texture.height) / 1.5f * olcek; return im;
        }

        // hazir parcayi dugme yapar: basinca parca asagi coker
        public static Button Bas(RectTransform rt, Image yuz, Action onClick, float derin)
        {
            var b = rt.gameObject.AddComponent<Button>(); b.targetGraphic = yuz; b.transition = Selectable.Transition.None; var nav = b.navigation; nav.mode = Navigation.Mode.None; b.navigation = nav;
            b.onClick.AddListener(() => { UUAudio.Tap(); UUHaptics.Play(UUHaptics.Kind.Light); onClick?.Invoke(); });
            var bs = rt.gameObject.AddComponent<UUPress>(); bs.Target = yuz.rectTransform; bs.Derin = derin; return b;
        }

        // yuvarlak krem ahsap topuz (ayarlar)
        public static Button Topuz(Transform parent, string name, string icon, Vector2 capa, Vector2 yer, Action onClick, float olcek = 1f)
        {
            var rt = Rect(parent, name); Place(rt, capa, yer, new Vector2(112, 118) * olcek); var yuz = Parca(rt, "Yuz", "ab_topuz", olcek, true); var b = Bas(rt, yuz, onClick, 6 * olcek);
            var ic = Icon(yuz.transform, icon, new Vector2(66, 66) * olcek, Color.white); ic.rectTransform.anchoredPosition = new Vector2(0, 13) * olcek; return b;
        }

        // kucuk yuvarlak rozet: krem kenar, renkli ic, kalin sayi. Ilk cocuk renkli ic dairedir.
        public static RectTransform Rozet(Transform parent, Vector2 yer, Color c, float r, out Text t)
        {
            var d = Img(parent, "Rozet", UUArt.Circle, UUColors.Cream); Place(d.rectTransform, new Vector2(0.5f, 0.5f), yer, new Vector2(2 * r + 8, 2 * r + 8));
            var ic = Img(d.transform, "Ic", UUArt.Circle, c); Place(ic.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(2 * r - 1, 2 * r - 1));
            t = Txt(d.transform, "", Mathf.RoundToInt(r * 1.18f), UUColors.Cream, true); Stretch(t.rectTransform, 2, 1, 2, 0); Fit(t, 14); return d.rectTransform;
        }

        // oyunun dilinde buyuk harf (Turkce ve Azerice'de i -> I noktali)
        public static string Buyult(string s) { string l = UUSave.lang; if (l == "tr" || l == "az") s = s.Replace("i", "\u0130").Replace("\u0131", "I"); return s.ToUpperInvariant(); }

        // yazinin cevresine kalin koyu kenar (oyuncak harf): Outline dort yone, golge asagi
        public static Text Kalin(Text t, Color kenar, float en = 4f, float alt = 0f)
        {
            var o = t.gameObject.AddComponent<Outline>(); o.effectColor = kenar; o.effectDistance = new Vector2(en, -en); o.useGraphicAlpha = true;
            var o2 = t.gameObject.AddComponent<Outline>(); o2.effectColor = kenar; o2.effectDistance = new Vector2(en * .4f, -en * .4f);
            if (alt > 0) { var g = t.gameObject.AddComponent<Shadow>(); g.effectColor = kenar; g.effectDistance = new Vector2(0, -alt); }
            return t;
        }

        // v2.0: tek/az satirlik etiket kutusuna sigmazsa yaziyi kucult (en az min punto). Kutu en az bir satir almali.
        public static Text Fit(Text t, int min)
        {
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = Mathf.Min(min, t.fontSize);
            t.resizeTextMaxSize = t.fontSize;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            return t;
        }

        public static Text Label(Button b, string str, int size, Color c, bool bold = true)
        {
            var face = b.transform.Find("Yuz");
            var t = Txt(face, str, size, c, bold);
            Stretch(t.rectTransform, 24, 16, 24, 0);       // alt 3B dudak payi
            var sh = t.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0, 0, 0, 0.22f);
            sh.effectDistance = new Vector2(0, -3);
            return t;
        }

        public static Image Icon(Transform parent, string icon, Vector2 size, Color c)
        {
            // renkli (v2.0) ikonlar boyanmaz: yalnizca saydamlik alinir; soluk istenmisse (a < 0.5) gri tonlanir
            if (UUArt.IsColorIcon(icon)) c = c.a < 0.5f ? new Color(0.75f, 0.72f, 0.68f, Mathf.Max(c.a, 0.35f)) : new Color(1f, 1f, 1f, c.a);
            var img = Img(parent, "Ikon", UUArt.Icon(icon), c);
            img.rectTransform.sizeDelta = size;
            img.preserveAspect = true;
            return img;
        }

        // ikon dugmesi: yumusak koseli kucuk ahsap blok
        public static Button RoundButton(Transform parent, string name, string icon, float d, Color c, Color iconColor, Action onClick)
        {
            var b = Btn(parent, name, new Vector2(d, d), c, onClick);
            var face = b.transform.Find("Yuz");
            var ic = Icon(face, icon, new Vector2(d * 0.62f, d * 0.62f), iconColor);
            ic.rectTransform.anchoredPosition = new Vector2(0, d * 0.055f);      // blogun ust yuzunun ortasi
            return b;
        }

        // sag ustte kucuk sayi rozeti
        public static Text Badge(Transform parent, Color bg, Color fg, out Image badge)
        {
            badge = Img(parent, "Rozet", UUArt.Pill, bg);
            badge.rectTransform.anchorMin = badge.rectTransform.anchorMax = new Vector2(0.86f, 0.86f);
            badge.rectTransform.sizeDelta = new Vector2(66, 58);
            var t = Txt(badge.transform, "0", 32, fg, true);
            Stretch(t.rectTransform, 0, 2, 0, 0);
            return t;
        }

        // Secili koleksiyonla cizilen cay: tabak + sivi + bardak (+ istege bagli buhar) katmanlari.
        // Oranlar tools/art/hero_layers.py ciktisi (x0, y0, x1, y1; sol-ust 0..1).
        public static CanvasGroup Group(GameObject go)
        {
            var g = go.GetComponent<CanvasGroup>();
            if (g == null) g = go.AddComponent<CanvasGroup>();
            return g;
        }

        // tam ekran karartma + tiklamayi yutma
        public static Image Dim(Transform parent, float alpha = 0.55f, Action onClick = null)
        {
            var d = Img(parent, "Karartma", UUArt.Px, new Color(0.06f, 0.03f, 0.02f, alpha), true);
            Stretch(d.rectTransform, -10, -10, -10, -10);
            if (onClick != null)
            {
                var b = d.gameObject.AddComponent<Button>();
                b.transition = Selectable.Transition.None;
                b.onClick.AddListener(() => onClick());
            }
            return d;
        }

        // Ucte Uc pencere gecisi: kart asagidan kayarak gelir (kepenk gibi), kapanirken asagi iner
        public static IEnumerator ShowModal(RectTransform card, CanvasGroup g)
        {
            g.alpha = 0f;
            bool calm = UUSave.reduceMotion;
            Vector2 rest = card.anchoredPosition; float drop = calm ? 30f : 260f;
            yield return UUAnim.Run(calm ? 0.2f : 0.32f, t =>
            {
                g.alpha = UUAnim.OutCubic(t * 1.8f);
                float e = calm ? UUAnim.OutCubic(t) : UUAnim.OutBack(t, 1.1f);
                card.anchoredPosition = rest + new Vector2(0, -drop * (1f - e));
            });
            card.anchoredPosition = rest;
        }

        public static IEnumerator HideModal(RectTransform card, CanvasGroup g, Action done)
        {
            g.interactable = false;
            g.blocksRaycasts = false;
            Vector2 rest = card.anchoredPosition;
            yield return UUAnim.Run(0.18f, t =>
            {
                g.alpha = 1f - t;
                card.anchoredPosition = rest + new Vector2(0, -140f * UUAnim.InCubic(t));
            });
            done?.Invoke();
        }
    }

    // Genis serit resmi: ortasi hep kutunun ortasinda, olcegi sabit; kutu genisligi degisince doku yeniden hizalanir
    public class UUSerit : MonoBehaviour
    {
        public float en = 1500; float w = -1;
        void OnEnable() => w = -1;
        void LateUpdate() { float g = ((RectTransform)transform).rect.width; if (Mathf.Abs(g - w) < 0.5f) return; w = g; GetComponent<RawImage>().uvRect = new Rect(0.5f - g / en * 0.5f, 0, g / en, 1); }
    }

    // Basma animasyonu: bas -> kucul, birak -> esneyerek geri gel
    public class UUPress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public RectTransform Target; public float Derin;      // Derin > 0: kuculmek yerine asagi coker (ahsap blok)
        float cur = 1f, goal = 1f, vel; Vector2 yer; bool yerVar;

        public void OnPointerDown(PointerEventData e) => goal = 0.92f;
        public void OnPointerUp(PointerEventData e) => goal = 1f;
        public void OnPointerExit(PointerEventData e) => goal = 1f;

        void OnDisable() { cur = goal = 1f; vel = 0; if (Target) { Target.localScale = Vector3.one; if (yerVar) Target.anchoredPosition = yer; } }

        void Update()
        {
            if (Target == null) return;
            // yay: hizli inis, sekerek donus
            float k = 520f, d = 22f;
            float dt = Mathf.Min(UUTime.Dt, 0.033f);
            vel += ((goal - cur) * k - vel * d) * dt;
            cur += vel * dt;
            if (Derin > 0f) { if (!yerVar) { yer = Target.anchoredPosition; yerVar = true; } Target.anchoredPosition = yer + new Vector2(0, -Derin * Mathf.Clamp((1f - cur) / 0.08f, -0.25f, 1.05f)); }
            else Target.localScale = new Vector3(cur, cur, 1f);
        }
    }

    // Cihazin guvenli alanina gore icerigi daraltir (centik, ev cubugu)
    public class UUSafeArea : MonoBehaviour
    {
        RectTransform rt;
        Rect last;
        Vector2Int lastScreen;

        void Awake() { rt = (RectTransform)transform; Apply(); }
        void Update()
        {
            if (UUKenar.Alan != last || lastScreen.x != Screen.width || lastScreen.y != Screen.height) Apply();
        }

        void Apply()
        {
            var sa = UUKenar.Alan;
            last = sa;
            lastScreen = new Vector2Int(Screen.width, Screen.height);
            if (Screen.width <= 0 || Screen.height <= 0) return;
            float x0 = UUSutun.X0, w = Mathf.Max(1f, UUSutun.W);                        // yatayda sutuna gore
            rt.anchorMin = new Vector2(Mathf.Clamp01((sa.xMin - x0) / w), sa.yMin / Screen.height);
            rt.anchorMax = new Vector2(Mathf.Clamp01((sa.xMax - x0) / w), sa.yMax / Screen.height);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }
    }

    // Tahtaya dokunma: tum ekrani kaplayan seffaf alan
    public class UUTapArea : Graphic, IPointerDownHandler
    {
        public Action<Vector2> OnTap;
        protected override void OnPopulateMesh(VertexHelper vh) => vh.Clear();
        public void OnPointerDown(PointerEventData e) => OnTap?.Invoke(e.position);
    }

    // Kisa bilgi mesaji (ustte belirip kaybolur)
    public class UUToast : MonoBehaviour
    {
        static UUToast inst;
        RectTransform card;
        Text text;
        CanvasGroup g;
        Coroutine co;

        public static void Create(Transform parent)
        {
            var rt = UUUI.Rect(parent, "Bildirim");
            UUUI.Place(rt, new Vector2(0.5f, 1f), new Vector2(0, -262), new Vector2(760, 110), new Vector2(0.5f, 1f));
            inst = rt.gameObject.AddComponent<UUToast>();
            inst.card = rt;
            var bg = UUUI.Img(rt, "Zemin", UUArt.Pill, UUColors.A(UUColors.Ink, 0.92f));
            UUUI.Stretch(bg.rectTransform);
            inst.text = UUUI.Txt(rt, "", 38, UUColors.Cream, true);
            UUUI.Stretch(inst.text.rectTransform, 30, 0, 30, 0);
            inst.g = UUUI.Group(rt.gameObject);
            inst.g.alpha = 0;
            inst.g.blocksRaycasts = false;
        }

        public static void Show(string msg, float seconds = 1.8f)
        {
            if (inst == null) return;
            if (inst.co != null) inst.StopCoroutine(inst.co);
            inst.co = inst.StartCoroutine(inst.Run(msg, seconds));
        }

        IEnumerator Run(string msg, float seconds)
        {
            text.text = msg; float yer = -Mathf.Max(262f, UUDuzen.HudY + 150f);
            float w = Mathf.Clamp(text.preferredWidth + 110, 360, 980);
            card.sizeDelta = new Vector2(w, 110);
            card.sizeDelta = new Vector2(w, Mathf.Max(110, text.preferredHeight + 44));      // iki satir da kutunun icinde kalsin
            yield return UUAnim.Run(0.25f, t =>
            {
                g.alpha = t;
                card.anchoredPosition = new Vector2(0, Mathf.LerpUnclamped(yer + 50, yer, UUAnim.OutBack(t)));
            });
            yield return UUTime.Wait(seconds);
            yield return UUAnim.Run(0.25f, t => g.alpha = 1f - t);
            co = null;
        }
    }

    // Buyuk yazi secenegi: kucuk yazilar %16 buyur; kutusu yetmezse eski boyuna kadar kuculur (tasma olmaz).
    // Ayar degisince acik ekrandaki yazilar da hemen yenilenir (Yenile).
    public class UUBuyuk : MonoBehaviour
    {
        const float Kat = 1.16f;
        static readonly System.Collections.Generic.HashSet<UUBuyuk> hepsi = new System.Collections.Generic.HashSet<UUBuyuk>();
        public int taban; bool buyudu, sigdirdi; int asil;
        public static void Yenile() { foreach (var b in hepsi) if (b != null) b.enabled = true; }
        void Awake() { hepsi.Add(this); buyudu = UUSave.big; }
        void OnDestroy() => hepsi.Remove(this);

        void LateUpdate()
        {
            enabled = false; var t = GetComponent<Text>(); if (t == null) return;
            if (buyudu != UUSave.big)
            {
                buyudu = UUSave.big; float k = buyudu ? Kat : 1f / Kat;
                if (asil > 0) { t.fontSize = asil; asil = 0; }
                if (sigdirdi) { t.resizeTextForBestFit = false; t.verticalOverflow = VerticalWrapMode.Overflow; sigdirdi = false; }
                if (t.resizeTextForBestFit) t.resizeTextMaxSize = Mathf.RoundToInt(t.resizeTextMaxSize * k); else t.fontSize = Mathf.RoundToInt(t.fontSize * k);
            }
            if (!buyudu || t.resizeTextForBestFit) return;
            var r = t.rectTransform.rect; if (r.width < 24 || r.height < 14) return; if (t.preferredWidth <= r.width && t.preferredHeight <= r.height + 6) return;
            int en = Mathf.Max(12, taban - 6); float satir = t.font == null ? 1.2f : t.font.lineHeight / (float)Mathf.Max(1, t.font.fontSize);
            if (en * satir * t.lineSpacing > r.height)
            {
                // kutu tek satirdan alcak (yazi bilerek dikeyde tasiyor): "sigdir" yazinin tamamini gizlerdi; yalniz enine sigdir
                if (t.preferredWidth > r.width) { asil = t.fontSize; t.fontSize = Mathf.Max(en, Mathf.FloorToInt(t.fontSize * r.width / t.preferredWidth)); }
                return;
            }
            t.resizeTextForBestFit = true; t.resizeTextMaxSize = t.fontSize; t.resizeTextMinSize = en;
            if (t.verticalOverflow == VerticalWrapMode.Overflow) { t.verticalOverflow = VerticalWrapMode.Truncate; sigdirdi = true; }
        }
    }

    // Hap bicimli cubuk ve rozet: kose yaricapi her boyda yuksekligin yarisi olur.
    // (Dilimli gorselin kenari 63 px; daha alcak cubuklarda kose yalniz dikeyde ezilip elips gibi gorunuyordu.)
    public class UUHap : MonoBehaviour
    {
        void Start() => Ayarla();
        void OnRectTransformDimensionsChange() => Ayarla();
        void Ayarla()
        {
            var i = GetComponent<Image>(); if (i == null || i.sprite == null) return;
            float h = ((RectTransform)transform).rect.height, b = i.sprite.border.y + i.sprite.border.w; if (h < 4f || b <= 0f) return;
            float m = b / (h * Mathf.Max(0.01f, i.pixelsPerUnit)); if (m > 1.001f && Mathf.Abs(m - i.pixelsPerUnitMultiplier) > 0.01f) i.pixelsPerUnitMultiplier = m;
        }
    }
}
