using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace UcteUc
{
    // Siparis defteri (20 Ara 2026, Cay'in sehir yolculugu yerine): 8 musteri, ustten asagi sirayla.
    // Her satir defter sayfasindan bir fis: portre, ad, siparis, kisa hikaye, halı sayaci ve durum damgasi.
    // Acik siparise dokununca o siparisin camasir ipi (UULevelMap) acilir.
    public class UUJourneyMap : UUModal
    {
        const float RowW = 900, RowH = 300, Gap = 34;

        public static void Show()
        {
            var m = Spawn<UUJourneyMap>("SiparisDefteri");
            m.Build();
        }

        void Build()
        {
            BuildBase(new Vector2(980, 1740), true);
            var close = UUUI.RoundButton(cardBg.transform, "Kapat", "close", 92, UUColors.Cream, UUColors.Ink, () => Close());
            UUUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-72, -72), new Vector2(92, 92));
            var book = UUUI.Icon(cardBg.transform, "book", new Vector2(110, 110), Color.white);
            UUUI.Place(book.rectTransform, new Vector2(0, 1), new Vector2(110, -88), new Vector2(110, 110));
            var t = UUUI.Txt(cardBg.transform, UULoc2.T("map.journey"), 56, UUColors.Ink, true, TextAnchor.MiddleLeft);
            UUUI.Place(t.rectTransform, new Vector2(0, 1), new Vector2(190, -54), new Vector2(620, 70), new Vector2(0, 1));
            var sub = UUUI.Txt(cardBg.transform, UULoc2.F("map.journeySub", Mathf.Min(UUJourney.CompletedLevels, UUJourney.EndOf(UUJourney.Count - 1)), UUJourney.EndOf(UUJourney.Count - 1)), 30, UUColors.InkSoft, true, TextAnchor.MiddleLeft);
            UUUI.Place(sub.rectTransform, new Vector2(0, 1), new Vector2(192, -122), new Vector2(620, 44), new Vector2(0, 1));

            var view = UUUI.Img(cardBg.transform, "Gorunum", UUArt.Px, new Color(0, 0, 0, 0), true);
            var vrt = view.rectTransform;
            vrt.anchorMin = Vector2.zero; vrt.anchorMax = Vector2.one;
            vrt.offsetMin = new Vector2(30, 40); vrt.offsetMax = new Vector2(-30, -190);
            view.gameObject.AddComponent<RectMask2D>();
            var content = UUUI.Rect(vrt, "Icerik");
            content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            var sr = view.gameObject.AddComponent<ScrollRect>();
            sr.content = content; sr.viewport = vrt; sr.horizontal = false; sr.scrollSensitivity = 40;
            sr.movementType = ScrollRect.MovementType.Clamped;
            sr.decelerationRate = 0.12f;

            int n = UUJourney.Count, cur = UUJourney.CurrentStop;
            for (int stop = 0; stop < n; stop++)
                Row(content, stop, -20 - stop * (RowH + Gap), stop == cur);
            content.sizeDelta = new Vector2(0, n * (RowH + Gap) + 30);
            StartCoroutine(ScrollTo(content, vrt, cur));
        }

        void Row(RectTransform content, int stop, float y, bool current)
        {
            bool unlocked = UUJourney.Unlocked(stop), reached = UUJourney.Reached(stop);
            var holder = UUUI.Rect(content, "Siparis" + stop);
            UUUI.Place(holder, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(RowW, RowH), new Vector2(0.5f, 1));
            holder.localRotation = Quaternion.Euler(0, 0, stop % 2 == 0 ? -0.8f : 0.8f);
            var paper = UUUI.Img(holder, "Fis", UUArt.CardBg, current ? Color.white : unlocked ? UUColors.Cream : UUColors.CreamDark, true);
            UUUI.Stretch(paper.rectTransform);
            var brd = UUUI.Img(paper.transform, "Dikis", UUArt.CardBorder, current ? UUColors.Green : UUColors.A(UUColors.Wood, unlocked ? 0.7f : 0.35f));
            UUUI.Stretch(brd.rectTransform);
            var btn = holder.gameObject.AddComponent<Button>();
            btn.targetGraphic = paper; btn.transition = Selectable.Transition.None;
            btn.onClick.AddListener(() => Pick(stop));

            // portre
            var face = UUUI.Img(paper.transform, "Portre", UUArt.Circle, unlocked ? UUColors.CreamDark : UUColors.A(UUColors.InkSoft, 0.35f));
            UUUI.Place(face.rectTransform, new Vector2(0, 0.5f), new Vector2(140, 0), new Vector2(210, 210));
            face.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            var img = UUUI.Img(face.transform, "Musteri", UUArt.Get(UUJourney.Image(stop)), unlocked ? Color.white : new Color(0.3f, 0.33f, 0.36f, 1f));
            img.preserveAspect = true;
            UUUI.Place(img.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -4), new Vector2(222, 222), new Vector2(0.5f, 0));
            var ring = UUUI.Img(paper.transform, "Halka", UUArt.Ring, current ? UUColors.Green : UUColors.Tea);
            UUUI.Place(ring.rectTransform, new Vector2(0, 0.5f), new Vector2(140, 0), new Vector2(222, 222));

            var num = UUUI.Txt(paper.transform, UULoc2.F("home.stop", stop + 1, UUJourney.Count), 24, UUColors.TeaDark, true, TextAnchor.MiddleLeft);
            UUUI.Place(num.rectTransform, new Vector2(0, 1), new Vector2(270, -26), new Vector2(560, 32), new Vector2(0, 1));
            var name = UUUI.Txt(paper.transform, unlocked ? UUJourney.Name(stop) : "? ? ?", 42, UUColors.Ink, true, TextAnchor.MiddleLeft);
            UUUI.Place(name.rectTransform, new Vector2(0, 1), new Vector2(270, -56), new Vector2(560, 54), new Vector2(0, 1));
            UUUI.Fit(name, 28);
            var ord = UUUI.Txt(paper.transform, UUJourney.Order(stop), 30, UUColors.InkSoft, true, TextAnchor.MiddleLeft);
            UUUI.Place(ord.rectTransform, new Vector2(0, 1), new Vector2(270, -110), new Vector2(560, 42), new Vector2(0, 1));
            UUUI.Fit(ord, 22);
            if (current)
            {
                var story = UUUI.Txt(paper.transform, UUJourney.Fact(stop), 24, UUColors.InkSoft, false, TextAnchor.UpperLeft);
                UUUI.Place(story.rectTransform, new Vector2(0, 1), new Vector2(270, -156), new Vector2(400, 70), new Vector2(0, 1));
                UUUI.Fit(story, 18);
            }
            // sayac
            int a0 = UUJourney.StartOf(stop), b0 = UUJourney.EndOf(stop);
            int doneHere = Mathf.Clamp(UUJourney.CompletedLevels - a0 + 1, 0, b0 - a0 + 1);
            var bar = UUUI.Img(paper.transform, "Cubuk", UUArt.Pill, UUColors.A(UUColors.InkSoft, 0.18f));
            UUUI.Place(bar.rectTransform, new Vector2(0, 0), new Vector2(270, 26), new Vector2(380, 46), new Vector2(0, 0));
            float p = UUJourney.Progress(stop);
            if (p > 0.001f)
            {
                var fill = UUUI.Img(bar.transform, "Dolu", UUArt.Pill, reached ? UUColors.Green : UUColors.Gold);
                var frt = fill.rectTransform;
                frt.anchorMin = Vector2.zero; frt.anchorMax = new Vector2(Mathf.Max(0.08f, p), 1);
                frt.offsetMin = new Vector2(3, 3); frt.offsetMax = new Vector2(-3, -3);
            }
            var cnt = UUUI.Txt(bar.transform, UULoc2.F("order.rugs", doneHere, b0 - a0 + 1), 26, UUColors.Ink, true);
            UUUI.Stretch(cnt.rectTransform, 0, 2, 0, 0);

            // durum damgasi (sag)
            if (reached) Stamp(paper.transform, UULoc2.T("order.done"), UUColors.Green, -14f);
            else if (current) Stamp(paper.transform, UULoc2.T("map.here"), UUColors.Tea, 10f);
            else if (!unlocked)
            {
                var lk = UUUI.Icon(paper.transform, "lock", new Vector2(96, 96), Color.white);
                UUUI.Place(lk.rectTransform, new Vector2(1, 0.5f), new Vector2(-100, 0), new Vector2(96, 96));
            }
        }

        // Turkce/Azerice buyuk harf (i -> İ)
        public static string Upper(string s) => (UULoc.Turkic ? s.Replace('i', 'İ').Replace('ı', 'I') : s).ToUpperInvariant();

        // yuvarlak murekkep damgasi
        static void Stamp(Transform parent, string text, Color c, float rot)
        {
            var s = UUUI.Img(parent, "Damga", UUArt.Ring, UUColors.A(c, 0.85f));
            UUUI.Place(s.rectTransform, new Vector2(1, 0), new Vector2(-104, 104), new Vector2(170, 170));
            s.rectTransform.localRotation = Quaternion.Euler(0, 0, rot);
            var t = UUUI.Txt(s.transform, Upper(text), 26, c, true);
            UUUI.Stretch(t.rectTransform, 22, 0, 22, 0);
            UUUI.Fit(t, 16);
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
        }

        void Pick(int stop)
        {
            if (!UUJourney.Unlocked(stop)) { UUAudio.Error(); UUToast.Show(UULoc2.F("map.locked", UUJourney.StartOf(stop))); return; }
            UUAudio.Play("sfx_tap", 0.7f);
            Close(() => UULevelMap.Show(UUJourney.StartOf(stop), UUJourney.EndOf(stop), UUJourney.Name(stop) + " · " + UUJourney.Order(stop)));
        }

        IEnumerator ScrollTo(RectTransform content, RectTransform view, int index)
        {
            yield return null;
            float target = index * (RowH + Gap) - (view.rect.height - RowH) * 0.4f;
            float max = Mathf.Max(0, content.sizeDelta.y - view.rect.height);
            content.anchoredPosition = new Vector2(0, Mathf.Clamp(target, 0, max));
        }
    }

    // Siparis teslim kutlamasi: musteri portresi, "X cok mutlu!", hikaye, odul.
    public class UUStopCard : UUModal
    {
        public static void Show(int stop, Action onDone)
        {
            var m = Spawn<UUStopCard>("Teslim");
            m.Build(stop, onDone);
        }

        void Build(int stop, Action onDone)
        {
            BuildBase(new Vector2(900, 1380), false);
            var rays = UUUI.Img(cardBg.transform, "Isinlar", UUArt.Get("fx_rays"), new Color(0.75f, 0.95f, 1f, 0.6f));
            UUUI.Place(rays.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -250), new Vector2(760, 760));
            if (!UUSave.reduceMotion) rays.gameObject.AddComponent<UUSpin>();
            var face = UUUI.Img(cardBg.transform, "Portre", UUArt.Circle, UUColors.CreamDark);
            UUUI.Place(face.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -250), new Vector2(360, 360));
            face.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            var img = UUUI.Img(face.transform, "Musteri", UUArt.Get(UUJourney.Image(stop)), Color.white);
            img.preserveAspect = true;
            UUUI.Place(img.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -6), new Vector2(380, 380), new Vector2(0.5f, 0));
            var ring = UUUI.Img(cardBg.transform, "Halka", UUArt.Get("portrait_ring"), Color.white);
            ring.preserveAspect = true;
            UUUI.Place(ring.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -250), new Vector2(470, 470));
            StartCoroutine(UUAnim.Pop(face.transform, 0.5f, 0.2f));
            // damga
            var st = UUUI.Img(cardBg.transform, "Damga", UUArt.Ring, UUColors.Green);
            UUUI.Place(st.rectTransform, new Vector2(0.5f, 1), new Vector2(250, -360), new Vector2(210, 210));
            st.rectTransform.localRotation = Quaternion.Euler(0, 0, -16f);
            var stt = UUUI.Txt(st.transform, UUJourneyMap.Upper(UULoc2.T("order.done")), 30, UUColors.Green, true);
            UUUI.Stretch(stt.rectTransform, 22, 0, 22, 0); UUUI.Fit(stt, 16);
            StartCoroutine(UUAnim.Pop(st.transform, 0.45f, 0.7f));

            Title(UULoc2.F("stop.title", UUJourney.Name(stop)), -560, 56);
            var ord = Body(UUJourney.Order(stop), -630, 50, 34);
            ord.color = UUColors.TeaDark; ord.fontStyle = FontStyle.Bold;
            Body(UUJourney.Fact(stop), -690, 150, 30);
            // odul satiri
            var row = UUUI.Rect(cardBg.transform, "Odul");
            UUUI.Place(row, new Vector2(0.5f, 0), new Vector2(0, 330), new Vector2(760, 110));
            var sg = UUUI.Icon(row, "coin", new Vector2(96, 96), Color.white);
            UUUI.Place(sg.rectTransform, new Vector2(0, 0.5f), new Vector2(60, 0), new Vector2(96, 96));
            var amt = UUUI.Txt(row, "+" + UUJourney.StopBonus, 56, UUColors.Ink, true, TextAnchor.MiddleLeft);
            UUUI.Place(amt.rectTransform, new Vector2(0, 0.5f), new Vector2(120, 0), new Vector2(220, 90), new Vector2(0, 0.5f));
            string[] ic = { "widebrush", "steambomb", "waterplus", "magnet" };
            for (int i = 0; i < ic.Length; i++)
            {
                var b = UUUI.Icon(row, ic[i], new Vector2(84, 84), Color.white);
                UUUI.Place(b.rectTransform, new Vector2(1, 0.5f), new Vector2(-370 + i * 100, 0), new Vector2(84, 84));
                var p1 = UUUI.Txt(b.transform, "+1", 28, UUColors.TeaDark, true);
                UUUI.Place(p1.rectTransform, new Vector2(1, 0), new Vector2(-6, 10), new Vector2(60, 36));
            }
            MainButton(UULoc2.T("btn.great"), UUColors.Green, UUColors.Cream, 150, 560, () => Close(onDone));
            UUAudio.Win();
            UUFx.I.Confetti(new Vector3(0, 6, 0), 8, 60);
        }
    }
}
