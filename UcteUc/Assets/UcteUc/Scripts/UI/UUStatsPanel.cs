using UnityEngine;
using UnityEngine.UI;

namespace UcteUc
{
    // v1.2: Istatistikler. Hepsi cihazdaki sayaclardan (UUSave) okunur; hicbir veri disari gitmez.
    public class UUStatsPanel : UUModal
    {
        public static void Show()
        {
            var m = Spawn<UUStatsPanel>("Istatistikler");
            m.Build();
        }

        static int Perfect()
        {
            int n = 0;
            foreach (var c in UUSave.stars) if (c == '3') n++;
            return n;
        }

        static string Duration(int sec)
        {
            int h = sec / 3600, m = (sec / 60) % 60;
            return h > 0 ? UULoc.F("st.hm", h, m) : UULoc.F("st.m", Mathf.Max(0, m));
        }

        void Build()
        {
            BuildBase(new Vector2(900, 1480), true);
            var badge = UUUI.Img(cardBg.transform, "Rozet", UUArt.Circle, UUColors.Night);
            UUUI.Place(badge.rectTransform, new Vector2(0.5f, 1), new Vector2(0, 10), new Vector2(220, 220));
            UUUI.GoldRing(badge.transform);
            var bi = UUUI.Icon(badge.transform, "stats", new Vector2(110, 110), UUColors.Gold);
            bi.rectTransform.anchoredPosition = new Vector2(0, 2);
            StartCoroutine(UUAnim.Pop(badge.transform, 0.5f, 0.3f));
            var close = UUUI.RoundButton(cardBg.transform, "Kapat", "close", 92, UUColors.CreamDark, UUColors.Ink, () => Close());
            UUUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(92, 92));
            Title(UULoc.T("st.title"), -160, 60);

            int done = Mathf.Min(UUSave.level - 1, UULevels.Count);
            var items = new (string icon, string label, string value)[]
            {
                ("brush",      UULoc.T("st.levels"),  done + " / " + UULevels.Count),
                ("star",       UULoc.T("st.stars"),   UUSave.TotalStars().ToString()),
                ("star",       UULoc.T("st.perfect"), Perfect().ToString()),
                ("daily",      UULoc.T("st.daily"),   UUSave.stDaily.ToString()),
                ("daily",      UULoc.T("st.dbest"),   UULoc.F("share.days", UUSave.dailyBest)),
                ("check",      UULoc.T("st.clean"),   UUSave.bestStreak.ToString()),
                ("sponge",     UULoc2.T("st.carpets"), UUSave.stCarpets.ToString("N0")),
                ("scraper",    UULoc2.T("st.gum"),     UUSave.stGum.ToString("N0")),
                ("magnet",     UULoc2.T("st.items"),   UUSave.stItems.ToString("N0")),
                ("needle",     UULoc2.T("st.tears"),   UUSave.stTears.ToString("N0")),
                ("hint",       UULoc.T("st.hints"),   UUSave.stHints.ToString()),
                ("book",       UULoc2.T("st.album"),   UUAlbum.UnlockedCount() + " / " + UUAlbum.Count),
                ("trophy",     UULoc.T("st.badges"),  UUAchievements.EarnedCount() + " / " + UUAchievements.All.Length),
                ("music",      UULoc.T("st.time"),    Duration(UUSave.stSeconds)),
            };

            // iki sutunlu kutucuklar
            const float tw = 390, th = 150, gx = 16, gy = 16;
            float top = -240;
            for (int i = 0; i < items.Length; i++)
            {
                int col = i % 2, row = i / 2;
                float x = (col == 0 ? -1 : 1) * (tw + gx) * 0.5f;
                float y = top - row * (th + gy);
                var tile = UUUI.Img(cardBg.transform, "Kutu", UUArt.Round, UUColors.A(UUColors.CreamDark, 0.6f));
                UUUI.Place(tile.rectTransform, new Vector2(0.5f, 1), new Vector2(x, y), new Vector2(tw, th), new Vector2(0.5f, 1));
                var ic = UUUI.Icon(tile.transform, items[i].icon, new Vector2(52, 52), UUColors.A(UUColors.TeaDark, 0.85f));
                UUUI.Place(ic.rectTransform, new Vector2(0, 0.5f), new Vector2(50, 0), new Vector2(52, 52));
                var v = UUUI.Txt(tile.transform, items[i].value, 46, UUColors.Ink, true, TextAnchor.MiddleLeft);
                UUUI.Place(v.rectTransform, new Vector2(0, 0.5f), new Vector2(96, 20), new Vector2(tw - 112, 60), new Vector2(0, 0.5f));
                v.resizeTextForBestFit = true; v.resizeTextMinSize = 28; v.resizeTextMaxSize = 46;
                var l = UUUI.Fit(UUUI.Txt(tile.transform, items[i].label, 26, UUColors.InkSoft, false, TextAnchor.MiddleLeft), 18);
                UUUI.Place(l.rectTransform, new Vector2(0, 0.5f), new Vector2(96, -30), new Vector2(tw - 112, 44), new Vector2(0, 0.5f));
                l.resizeTextForBestFit = true; l.resizeTextMinSize = 18; l.resizeTextMaxSize = 26;
                // kutucuklar sirayla belirir
                if (!UUSave.reduceMotion) StartCoroutine(UUAnim.Pop(tile.transform, 0.28f + i * 0.025f, 0.75f));
            }
        }
    }
}
