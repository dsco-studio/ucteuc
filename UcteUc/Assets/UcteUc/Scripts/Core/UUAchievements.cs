using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UcteUc
{
    // Rozetler (basarimlar): cihazda tutulur, kazanilinca seker odulu + ust bant bildirimi.
    // v1.2: Game Center'a "pirilhali.ach.<id>" kimligiyle gonderilir (UUGameCenter.Sync).
    public static class UUAchievements
    {
        public class Ach
        {
            public string id;
            public string icon;
            public int reward;
            public Func<bool> done;
            public Func<float> progress;      // 0..1 (panelde ilerleme cubugu)
            public string Title => UULoc2.T("ach." + id + ".t");
            public string Desc => UULoc2.T("ach." + id + ".d");
        }

        static int Completed => Mathf.Min(UUSave.level - 1, UULevels.Count);
        static int Perfect()
        {
            int n = 0;
            foreach (var c in UUSave.stars) if (c == '3') n++;
            return n;
        }
        static int OwnedCount() => UUCollection.OwnedCount;
        static int AlbumCount() { int n = 0; for (int i = 0; i < UUCarpetArt.Count; i++) if ((UUSave.album & (1 << i)) != 0) n++; return n; }
        static float R(float v, float max) => Mathf.Clamp01(v / max);

        // v2.0 Ucte Uc rozetleri (oyun ici; Game Center yok)
        public static readonly Ach[] All =
        {
            new Ach { id = "first",   icon = "flag",       reward = 20,  done = () => Completed >= 1,   progress = () => R(Completed, 1) },
            new Ach { id = "l60",     icon = "shop",       reward = 60,  done = () => Completed >= 20,  progress = () => R(Completed, 20) },
            new Ach { id = "l120",    icon = "map",        reward = 80,  done = () => Completed >= 60,  progress = () => R(Completed, 60) },
            new Ach { id = "l240",    icon = "medal",      reward = 120, done = () => Completed >= 100, progress = () => R(Completed, 100) },
            new Ach { id = "l480",    icon = "crown",      reward = 300, done = () => Completed >= 150, progress = () => R(Completed, 150) },
            new Ach { id = "s100",    icon = "star",       reward = 50,  done = () => UUSave.TotalStars() >= 100, progress = () => R(UUSave.TotalStars(), 100) },
            new Ach { id = "s500",    icon = "sparkle2",   reward = 120, done = () => UUSave.TotalStars() >= 300, progress = () => R(UUSave.TotalStars(), 300) },
            new Ach { id = "p25",     icon = "trophy",     reward = 60,  done = () => Perfect() >= 25, progress = () => R(Perfect(), 25) },
            new Ach { id = "d7",      icon = "daily",      reward = 60,  done = () => UUSave.dailyBest >= 7, progress = () => R(UUSave.dailyBest, 7) },
            new Ach { id = "clean20", icon = "check",      reward = 60,  done = () => UUSave.bestStreak >= 20, progress = () => R(UUSave.bestStreak, 20) },
            new Ach { id = "album",   icon = "book",       reward = 100, done = () => AlbumCount() >= 8, progress = () => R(AlbumCount(), 8) },
        };

        public static bool Has(string id)
        {
            foreach (var s in UUSave.ach.Split(',')) if (s == id) return true;
            return false;
        }

        public static int EarnedCount()
        {
            int n = 0;
            foreach (var a in All) if (Has(a.id)) n++;
            return n;
        }

        // olaylardan sonra cagrilir: yeni kazanilanlari isaretler, odulu verir, bildirir
        public const bool Enabled = false;   // rozetler bu oyunda kapali (her oyunda ayni sey olmasin)
        public static void Check()
        {
            if (!Enabled) return;
            bool any = false;
            foreach (var a in All)
            {
                if (Has(a.id) || !a.done()) continue;
                UUSave.ach = string.IsNullOrEmpty(UUSave.ach) ? a.id : UUSave.ach + "," + a.id;
                UUSave.coins += a.reward;
                UUAchBanner.Enqueue(a);
                any = true;
            }
            if (any)
            {
                UUSave.Save();
                UUGameCenter.Sync();
                if (UUApp.I != null) { UUApp.I.Hud.AnimateCoinsTo(UUSave.coins, 0.6f); UUApp.I.RefreshHome(); }
            }
        }
    }

    // Ustten kayan rozet bandi (sirayla, oyunu durdurmaz)
    public class UUAchBanner : MonoBehaviour
    {
        static UUAchBanner inst;
        readonly Queue<UUAchievements.Ach> queue = new Queue<UUAchievements.Ach>();
        bool running;

        public static void Create(Transform canvas)
        {
            var rt = UUUI.Rect(canvas, "RozetBandi");
            UUUI.Stretch(rt);
            inst = rt.gameObject.AddComponent<UUAchBanner>();
        }

        public static void Enqueue(UUAchievements.Ach a)
        {
            if (inst == null) return;
            inst.queue.Enqueue(a);
            if (!inst.running) inst.StartCoroutine(inst.Run());
        }

        IEnumerator Run()
        {
            running = true;
            while (queue.Count > 0)
            {
                var a = queue.Dequeue();
                var card = UUUI.Img(transform, "Bant", UUArt.Pill, new Color(0, 0, 0, 0));
                var rt = card.rectTransform;
                UUUI.Place(rt, new Vector2(0.5f, 1f), new Vector2(0, 140), new Vector2(860, 150));
                var zemin = UUUI.Img(rt, "Zemin", UUArt.Pill, UUColors.A(UUColors.Night, 0.96f));
                UUUI.Stretch(zemin.rectTransform, 11, 11, 11, 11);               // koseler cercevenin altinda kalsin (disari tasiyordu)
                var br = UUUI.Img(rt, "Cerceve", UUArt.PillBorder, UUColors.Gold);
                UUUI.Stretch(br.rectTransform);
                var circ = UUUI.Img(rt, "Ikon", UUArt.Circle, UUColors.Gold);
                UUUI.Place(circ.rectTransform, new Vector2(0, 0.5f), new Vector2(82, 0), new Vector2(104, 104));
                var ic = UUUI.Icon(circ.transform, a.icon, new Vector2(64, 64), UUColors.Night);
                ic.rectTransform.anchoredPosition = Vector2.zero;
                // sagda odul: yazi saga dayali, para simgesi yazinin hemen solunda; ad ve aciklama kalan yere sigar
                var rw = UUUI.Txt(rt, "+" + a.reward, 36, UUColors.Gold, true, TextAnchor.MiddleRight);
                UUUI.Place(rw.rectTransform, new Vector2(1, 0.5f), new Vector2(-46, 0), new Vector2(150, 50), new Vector2(1, 0.5f));
                float odul = Mathf.Min(150, rw.preferredWidth), yer = 860 - 156 - (46 + odul + 74);
                var sg = UUUI.Icon(rt, "coin", new Vector2(52, 52), Color.white);
                UUUI.Place(sg.rectTransform, new Vector2(1, 0.5f), new Vector2(-46 - odul - 34, 0), new Vector2(52, 52));
                var t = UUUI.Txt(rt, UULoc.F("ach.new", a.Title), 38, UUColors.Cream, true, TextAnchor.MiddleLeft);
                UUUI.Place(t.rectTransform, new Vector2(0, 0.5f), new Vector2(156, 20), new Vector2(yer, 56), new Vector2(0, 0.5f));
                t.resizeTextForBestFit = true; t.resizeTextMinSize = 20; t.resizeTextMaxSize = 38; t.verticalOverflow = VerticalWrapMode.Truncate;   // uzun rozet adi ikinci satira tasip aciklamaya binmesin
                var d = UUUI.Txt(rt, a.Desc, 28, UUColors.A(UUColors.Cream, 0.8f), false, TextAnchor.MiddleLeft);
                UUUI.Place(d.rectTransform, new Vector2(0, 0.5f), new Vector2(156, -26), new Vector2(yer, 44), new Vector2(0, 0.5f));
                d.resizeTextForBestFit = true; d.resizeTextMinSize = 17; d.resizeTextMaxSize = 28; d.verticalOverflow = VerticalWrapMode.Truncate;
                UUAudio.Play("sfx_star", 0.75f, 0f, 1.25f);
                UUHaptics.Play(UUHaptics.Kind.Success);
                // guvenli alan: centik altina insin
                float topInset = (Screen.height - Screen.safeArea.yMax) / Mathf.Max(1f, ((RectTransform)transform).lossyScale.y);
                float down = -110 - topInset;
                yield return UUAnim.Run(0.4f, k => rt.anchoredPosition = new Vector2(0, Mathf.LerpUnclamped(140, down, UUAnim.OutBack(k, 1.6f))));
                yield return UUTime.Wait(2.4f);
                yield return UUAnim.Run(0.3f, k => rt.anchoredPosition = new Vector2(0, Mathf.Lerp(down, 160, UUAnim.InCubic(k))));
                Destroy(card.gameObject);
            }
            running = false;
        }
    }

    // Rozetler penceresi
    public class UUAchPanel : UUModal
    {
        public static void Show()
        {
            var m = Spawn<UUAchPanel>("Rozetler");
            m.Build();
        }

        void Build()
        {
            BuildBase(new Vector2(900, 1560), true);
            var badge = UUUI.Img(cardBg.transform, "Rozet", UUArt.Circle, UUColors.Night);
            UUUI.Place(badge.rectTransform, new Vector2(0.5f, 1), new Vector2(0, 10), new Vector2(240, 240));
            UUUI.GoldRing(badge.transform);
            var bi = UUUI.Icon(badge.transform, "trophy", new Vector2(120, 120), UUColors.Gold);
            bi.rectTransform.anchoredPosition = new Vector2(0, 4);
            StartCoroutine(UUAnim.Pop(badge.transform, 0.5f, 0.3f));
            var close = UUUI.RoundButton(cardBg.transform, "Kapat", "close", 92, UUColors.CreamDark, UUColors.Ink, () => Close());
            UUUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(92, 92));
            Title(UULoc.T("ach.title"), -170, 62);
            Body(UULoc.F("ach.sub", UUAchievements.EarnedCount(), UUAchievements.All.Length), -222, 50, 32).alignment = TextAnchor.MiddleCenter;

            var view = UUUI.Img(cardBg.transform, "Gorunum", UUArt.Px, new Color(0, 0, 0, 0), true);
            var vrt = view.rectTransform;
            vrt.anchorMin = Vector2.zero; vrt.anchorMax = Vector2.one;
            vrt.offsetMin = new Vector2(30, 40); vrt.offsetMax = new Vector2(-30, -290);
            view.gameObject.AddComponent<RectMask2D>();
            var content = UUUI.Rect(vrt, "Icerik");
            content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            var sr = view.gameObject.AddComponent<ScrollRect>();
            sr.content = content; sr.viewport = vrt; sr.horizontal = false; sr.scrollSensitivity = 30;

            // 3 sutunlu madalya izgarasi: kazanilan = parlak altin madalyon, kilitli = tas madalyon + ilerleme
            const int cols = 3;
            const float tw = 264, th = 372, gx = 276, gy = 386;
            var list = new List<UUAchievements.Ach>(UUAchievements.All);
            list.Sort((a, b) => (UUAchievements.Has(b.id) ? 1 : 0).CompareTo(UUAchievements.Has(a.id) ? 1 : 0));
            for (int i = 0; i < list.Count; i++)
            {
                var a = list[i];
                bool has = UUAchievements.Has(a.id);
                int r = i / cols, c = i % cols;
                var tile = UUUI.Img(content, a.id, UUArt.CardBg, has ? new Color(1f, 0.94f, 0.78f) : UUColors.Cream);
                UUUI.Place(tile.rectTransform, new Vector2(0.5f, 1), new Vector2((c - 1) * gx, -8 - r * gy), new Vector2(tw, th), new Vector2(0.5f, 1));
                var tb = UUUI.Img(tile.transform, "Cerceve", UUArt.CardBorder, has ? UUColors.Gold : UUColors.A(UUColors.Wood, 0.4f));
                UUUI.Stretch(tb.rectTransform);
                // madalyon
                var med = UUUI.Img(tile.transform, "Madalyon", UUArt.Node(has ? "gold" : "locked"), Color.white);
                med.preserveAspect = true;
                UUUI.Place(med.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -92), new Vector2(170, 170));
                var inner = UUUI.Img(med.transform, "Ic", UUArt.Circle, has ? UUColors.Night : UUColors.A(UUColors.Ink, 0.55f));
                UUUI.Place(inner.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, has ? 0 : 6), new Vector2(76, 76));
                var ic = UUUI.Icon(inner.transform, a.icon, new Vector2(50, 50), has ? UUColors.Gold : UUColors.A(UUColors.Cream, 0.75f));
                ic.rectTransform.anchoredPosition = new Vector2(0, 1);
                if (has) med.gameObject.AddComponent<UUBob>();
                var t = UUUI.Txt(tile.transform, a.Title, 30, UUColors.Ink, true);
                UUUI.Place(t.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -206), new Vector2(tw - 24, 40), new Vector2(0.5f, 1));
                UUUI.Fit(t, 18);
                var d = UUUI.Txt(tile.transform, a.Desc, 23, UUColors.InkSoft, false);
                UUUI.Place(d.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -248), new Vector2(tw - 26, 56), new Vector2(0.5f, 1));
                d.resizeTextForBestFit = true; d.resizeTextMinSize = 16; d.resizeTextMaxSize = 23; d.verticalOverflow = VerticalWrapMode.Truncate; d.lineSpacing = 0.9f;
                // alt: kazanildi seridi ya da ilerleme cubugu + odul
                if (has)
                {
                    var ok = UUUI.Img(tile.transform, "Tamam", UUArt.Pill, UUColors.Green);
                    UUUI.Place(ok.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 40), new Vector2(tw - 50, 50));
                    var ck = UUUI.Icon(ok.transform, "check", new Vector2(34, 34), UUColors.Cream);
                    var ot = UUUI.Txt(ok.transform, "+" + a.reward, 28, UUColors.Cream, true);
                    UUUI.CenterRow(ck, ot, 6);
                }
                else
                {
                    float p = Mathf.Clamp01(a.progress());
                    var bar = UUUI.Img(tile.transform, "Cubuk", UUArt.Pill, UUColors.A(UUColors.Ink, 0.14f));
                    UUUI.Place(bar.rectTransform, new Vector2(0.5f, 0), new Vector2(-34, 40), new Vector2(150, 34));
                    var fill = UUUI.Img(bar.transform, "Dolu", UUArt.Pill, UUColors.Tea);
                    fill.rectTransform.anchorMin = Vector2.zero; fill.rectTransform.anchorMax = new Vector2(Mathf.Max(0.18f, p), 1);
                    fill.rectTransform.offsetMin = new Vector2(3, 3); fill.rectTransform.offsetMax = new Vector2(-3, -3);
                    fill.enabled = p > 0.001f;
                    var pt = UUUI.Txt(bar.transform, Mathf.FloorToInt(p * 100) + "%", 22, UUColors.Ink, true);
                    UUUI.Stretch(pt.rectTransform, 0, 1, 0, 0);
                    var rwp = UUUI.Img(tile.transform, "Odul", UUArt.Pill, UUColors.A(UUColors.Gold, 0.35f));
                    UUUI.Place(rwp.rectTransform, new Vector2(0.5f, 0), new Vector2(82, 40), new Vector2(82, 40));
                    var rw = UUUI.Txt(rwp.transform, "+" + a.reward, 22, UUColors.Ink, true);
                    UUUI.Stretch(rw.rectTransform, 0, 1, 0, 0);
                }
            }
            float y = -(((list.Count + cols - 1) / cols) * gy + 20);
            content.sizeDelta = new Vector2(0, -y + 10);
        }
    }
}
