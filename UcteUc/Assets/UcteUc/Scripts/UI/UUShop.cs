using System;
using UnityEngine;
using UnityEngine.UI;

namespace UcteUc
{
    // v2.0: Carsi. Ustte gercek parayla paketler (usta paketi, reklamlari kaldir, 3 seker paketi),
    // altta sekerle guclendirici paketleri, en altta "Satin almalari geri yukle".
    public class UUShop : UUModal
    {
        // sekerle 3'lu guclendirici paketleri: ikon, ad anahtari, fiyat, verilecek stok
        static readonly (string icon, string key, int price, Action give)[] packs =
        {
            // v2.0 Ucte Uc: 3'lu paketler (tek tek fiyatin ~%80'i). tools/sim/ekonomi.py
            ("widebrush", "b.wide", 360, () => UUSave.bWide += 3),
            ("steambomb", "b.bomb", 480, () => UUSave.bBomb += 3),
            ("waterplus", "b.water", 430, () => UUSave.bWater += 3),
            ("magnet", "b.magnet", 380, () => UUSave.bMagnet += 3),
            ("tank", "b.startWater", 400, () => UUSave.bStartWater += 3),
            ("widebrush", "b.startWide", 450, () => UUSave.bStartWide += 3),
        };

        Text coinText;

        public static void Show()
        {
            var m = Spawn<UUShop>("Carsi");
            m.Build();
        }

        void Build()
        {
            BuildBase(new Vector2(960, 1760), true);
            var close = UUUI.RoundButton(cardBg.transform, "Kapat", "close", 96, UUColors.CreamDark, UUColors.Ink, () => Close());
            UUUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-72, -72), new Vector2(96, 96));
            var badge = UUUI.Icon(cardBg.transform, "shop", new Vector2(150, 150), Color.white);
            UUUI.Place(badge.rectTransform, new Vector2(0, 1), new Vector2(132, -108), new Vector2(140, 140));
            Title(UULoc2.T("shop.title"), -70, 64);
            // seker bakiyesi
            var pill = UUUI.Img(cardBg.transform, "Seker", UUArt.Pill, UUColors.CreamDark);
            UUUI.Place(pill.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -150), new Vector2(260, 76));
            var si = UUUI.Icon(pill.transform, "coin", new Vector2(64, 64), Color.white);
            UUUI.Place(si.rectTransform, new Vector2(0, 0.5f), new Vector2(44, 2), new Vector2(64, 64));
            coinText = UUUI.Txt(pill.transform, UUSave.coins.ToString(), 38, UUColors.Ink, true);
            UUUI.Stretch(coinText.rectTransform, 76, 2, 12, 0);

            var view = UUUI.Img(cardBg.transform, "Gorunum", UUArt.Px, new Color(0, 0, 0, 0), true);
            var vrt = view.rectTransform;
            vrt.anchorMin = Vector2.zero; vrt.anchorMax = Vector2.one;
            vrt.offsetMin = new Vector2(24, 30); vrt.offsetMax = new Vector2(-24, -210);
            view.gameObject.AddComponent<RectMask2D>();
            var content = UUUI.Rect(vrt, "Icerik");
            content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1);
            content.pivot = new Vector2(0.5f, 1);
            var sr = view.gameObject.AddComponent<ScrollRect>();
            sr.content = content; sr.viewport = vrt; sr.horizontal = false; sr.scrollSensitivity = 40;
            sr.movementType = ScrollRect.MovementType.Clamped;

            float y = -20;
            // usta paketi (buyuk kart)
            if (!UUStore.MasterOwned)
            {
                var mc = UUUI.Card(content, "UstaPaketi", new Vector2(880, 300), UUColors.Night, 0.25f);
                var mrt = (RectTransform)mc.transform.parent;
                UUUI.Place(mrt, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(880, 300), new Vector2(0.5f, 1));
                var usta = UUUsta.Portrait(mc.transform, UUUsta.Mood.Proud, 230);
                UUUI.Place(usta, new Vector2(0, 0.5f), new Vector2(140, 0), new Vector2(230, 230));
                var mt = UUUI.Txt(mc.transform, UULoc2.T("shop.master"), 44, UUColors.Gold, true, TextAnchor.MiddleLeft);
                UUUI.Place(mt.rectTransform, new Vector2(0, 1), new Vector2(270, -30), new Vector2(580, 60), new Vector2(0, 1));
                var mb = UUUI.Txt(mc.transform, UULoc2.F("shop.masterB", UUStore.MasterCoins, UUStore.MasterBoosters), 28, UUColors.Cream, false, TextAnchor.UpperLeft);
                UUUI.Place(mb.rectTransform, new Vector2(0, 1), new Vector2(270, -92), new Vector2(580, 100), new Vector2(0, 1));
                PriceButton(mc.transform, UUStore.Price(UUStore.MasterId), new Vector2(1, 0), new Vector2(-170, 60), () => Buy(UUStore.MasterId));
                y -= 330;
            }
            // reklamlari kaldir + seker paketleri (4 kucuk kart, 2 sutun)
            var list = new System.Collections.Generic.List<(string id, string icon, string title)>();
            if (!UUSave.noAds) list.Add((UUStore.NoAdsId, "video", UULoc.T("iap.noads")));
            list.Add((UUStore.SugarS, "coin", UULoc2.F("shop.sugar", UUStore.CoinsOf(UUStore.SugarS))));
            list.Add((UUStore.SugarM, "purse", UULoc2.F("shop.sugar", UUStore.CoinsOf(UUStore.SugarM))));
            list.Add((UUStore.SugarL, "gift", UULoc2.F("shop.sugar", UUStore.CoinsOf(UUStore.SugarL))));
            for (int i = 0; i < list.Count; i++)
            {
                var it = list[i];
                float x = (i % 2 == 0 ? -1 : 1) * 222;
                var c = UUUI.Card(content, "Paket", new Vector2(424, 300), UUColors.A(UUColors.CreamDark, 0.9f), 0.15f);
                var crt = (RectTransform)c.transform.parent;
                UUUI.Place(crt, new Vector2(0.5f, 1), new Vector2(x, y - (i / 2) * 320), new Vector2(424, 300), new Vector2(0.5f, 1));
                var ic = UUUI.Icon(c.transform, it.icon, new Vector2(110, 110), Color.white);
                UUUI.Place(ic.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -70), new Vector2(110, 110));
                var tt = UUUI.Txt(c.transform, it.title, 30, UUColors.Ink, true);
                UUUI.Place(tt.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -150), new Vector2(400, 50));
                string id = it.id;
                PriceButton(c.transform, UUStore.Price(id), new Vector2(0.5f, 0), new Vector2(0, 58), () => Buy(id));
            }
            y -= ((list.Count + 1) / 2) * 320 + 30;

            // sekerle guclendiriciler
            var head = UUUI.Txt(content, UULoc2.T("shop.boosters"), 40, UUColors.Ink, true);
            UUUI.Place(head.rectTransform, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(860, 60), new Vector2(0.5f, 1));
            y -= 80;
            for (int i = 0; i < packs.Length; i++)
            {
                var pk = packs[i];
                float x = (i % 3 - 1) * 290;
                var c = UUUI.Card(content, "Guclendirici", new Vector2(270, 320), UUColors.A(UUColors.CreamDark, 0.9f), 0.15f);
                var crt = (RectTransform)c.transform.parent;
                UUUI.Place(crt, new Vector2(0.5f, 1), new Vector2(x, y - (i / 3) * 340), new Vector2(270, 320), new Vector2(0.5f, 1));
                var ic = UUUI.Icon(c.transform, pk.icon, new Vector2(100, 100), Color.white);
                UUUI.Place(ic.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -98), new Vector2(104, 104));
                // adet rozeti: ikonun sag altinda koyu kirmizi hap + krem "×3"
                var xb = UUUI.Img(ic.transform, "Adet", UUArt.Pill, UUColors.TeaDark);
                UUUI.Place(xb.rectTransform, new Vector2(1, 0), new Vector2(22, 4), new Vector2(76, 46));
                UUUI.Stretch(UUUI.Img(xb.transform, "H", UUArt.PillBorder, UUColors.A(UUColors.Gold, 0.9f)).rectTransform);
                var x3 = UUUI.Txt(xb.transform, "×3", 32, UUColors.Cream, true);
                UUUI.Stretch(x3.rectTransform, 0, 2, 0, 0);
                var tt = UUUI.Txt(c.transform, UULoc2.T(pk.key), 28, UUColors.Ink, true);
                UUUI.Place(tt.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -184), new Vector2(250, 56));
                tt.resizeTextForBestFit = true; tt.resizeTextMinSize = 18; tt.resizeTextMaxSize = 28;
                // "?" : ne ise yaradigini kisaca gosterir (+1 bardak / baslangic bardagi farki gibi)
                string dk = pk.key + ".d";
                var qb = UUUI.RoundButton(c.transform, "Bilgi", "question", 56, UUColors.Cream, UUColors.TeaDark, () => UUToast.Show(UULoc2.T(dk), 2.6f));
                UUUI.Place((RectTransform)qb.transform, new Vector2(1, 1), new Vector2(-34, -34), new Vector2(56, 56));
                var b = UUUI.Btn(c.transform, "Al", new Vector2(220, 92), UUColors.Green, () =>
                {
                    if (!UUApp.I.Spend(pk.price)) return;
                    pk.give(); UUSave.Save();
                    UUAudio.Play("sfx_buy", 0.8f);
                    UUToast.Show(UULoc2.T("shop.got"), 1.6f);
                    coinText.text = UUSave.coins.ToString();
                    UUApp.I.Hud.Refresh();
                });
                UUUI.Place((RectTransform)b.transform, new Vector2(0.5f, 0), new Vector2(0, 50), new Vector2(220, 92));
                var face = b.transform.Find("Yuz");
                var sg = UUUI.Icon(face, "coin", new Vector2(50, 50), Color.white);
                UUUI.Place(sg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-56, 4), new Vector2(50, 50));
                var pt = UUUI.Txt(face, pk.price.ToString(), 34, UUColors.Cream, true, TextAnchor.MiddleLeft);
                UUUI.Place(pt.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(40, 4), new Vector2(120, 60));
            }
            y -= 2 * 340 + 20;

            var restore = UUUI.Btn(content, "GeriYukle", new Vector2(520, 90), new Color(0, 0, 0, 0), () => UUStore.Restore(ok => { }), null, false);
            UUUI.Place((RectTransform)restore.transform, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(520, 90), new Vector2(0.5f, 1));
            UUUI.Label(restore, UULoc.T("iap.restore"), 32, UUColors.InkSoft, false);
            content.sizeDelta = new Vector2(0, -y + 120);
        }

        static void PriceButton(Transform parent, string price, Vector2 anchor, Vector2 pos, Action a)
        {
            var b = UUUI.Btn(parent, "Fiyat", new Vector2(260, 96), UUColors.Gold, a);
            UUUI.Place((RectTransform)b.transform, anchor, pos, new Vector2(260, 96));
            UUUI.Label(b, string.IsNullOrEmpty(price) ? "—" : price, 38, UUColors.Ink);
        }

        void Buy(string id)
        {
            UUStore.Buy(id, ok =>
            {
                if (!ok) return;
                coinText.text = UUSave.coins.ToString();
                UUApp.I.Hud.Refresh();
                if (id == UUStore.MasterId || id == UUStore.NoAdsId) Close(() => Show());   // kartlar yeniden dizilsin
            });
        }
    }

    // v2.0: 30 gunluk hediye takvimi. Gunde bir kez; 7., 14., 21. ve 30. gun buyuk hediye.
    public class UUGift : UUModal
    {
        // 30 gunluk takvim: seker ve guclendiriciler karisik; 7., 14., 21. ve 30. gun buyuk sandik
        // (seker + her guclendiriciden 1). tur: s=seker u=geri al h=ipucu f=suzgec g=+1 bardak m=+3 hamle e=bos bardak
        struct Day { public char k; public int n; public Day(char k, int n) { this.k = k; this.n = n; } }
        static readonly Day[] Days =
        {
            new Day('s', 50), new Day('u', 1), new Day('s', 60), new Day('h', 1), new Day('s', 70), new Day('f', 1), new Day('s', 150),
            new Day('s', 60), new Day('m', 1), new Day('s', 70), new Day('u', 2), new Day('s', 80), new Day('h', 2), new Day('s', 200),
            new Day('s', 70), new Day('e', 1), new Day('s', 80), new Day('f', 1), new Day('s', 90), new Day('m', 1), new Day('s', 250),
            new Day('s', 80), new Day('u', 2), new Day('s', 90), new Day('h', 2), new Day('s', 100), new Day('g', 1), new Day('s', 100),
            new Day('f', 2), new Day('s', 400),
        };
        public static int Count => Days.Length;
        public static bool Ready => UUSave.giftLast != UUSave.Today;
        static bool Big(int d) => d == 6 || d == 13 || d == 20 || d == 29;

        // u=super firca h=miknatis f=buhar bombasi g=su + m=bol su (baslangic) e=super baslangic
        static string IconOf(char k) => k == 'u' ? "widebrush" : k == 'h' ? "magnet" : k == 'f' ? "steambomb" : k == 'g' ? "waterplus" : k == 'm' ? "tank" : k == 'e' ? "widebrush" : "coin";
        static string NameOf(char k) => k == 'u' ? UULoc2.T("b.wide") : k == 'h' ? UULoc2.T("b.magnet") : k == 'f' ? UULoc2.T("b.bomb")
                                       : k == 'g' ? UULoc2.T("b.water") : k == 'm' ? UULoc2.T("b.startWater") : k == 'e' ? UULoc2.T("b.startWide") : "";
        static string Label(Day x) => x.k == 's' ? x.n.ToString() : "×" + x.n;

        public static void Show()
        {
            var m = Spawn<UUGift>("Hediye");
            m.Build();
        }

        void Build()
        {
            BuildBase(new Vector2(940, 1520), true);
            var close = UUUI.RoundButton(cardBg.transform, "Kapat", "close", 92, UUColors.CreamDark, UUColors.Ink, () => Close());
            UUUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-70, -70), new Vector2(92, 92));
            var gi = UUUI.Icon(cardBg.transform, "gift", new Vector2(150, 150), Color.white);
            UUUI.Place(gi.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -100), new Vector2(150, 150));
            Title(UULoc2.T("gift.title"), -200, 60);
            UUUI.Fit(Body(UULoc2.T("gift.body"), -262, 50, 30), 20).alignment = TextAnchor.MiddleCenter;

            int today = UUSave.giftDay;
            bool ready = Ready;
            const int cols = 6; const float cw = 138, ch = 158;
            for (int d = 0; d < Days.Length; d++)
            {
                int r = d / cols, c = d % cols;
                bool done = d < today, isToday = d == today, big = Big(d);
                var x = Days[d];
                Color bg = big ? new Color(1f, 0.86f, 0.82f) : x.k == 's' ? UUColors.Cream : new Color(0.86f, 0.95f, 0.94f);
                var cell = UUUI.Img(cardBg.transform, "Gun" + d, UUArt.CardBg, bg);
                UUUI.Place(cell.rectTransform, new Vector2(0.5f, 1), new Vector2((c - (cols - 1) * 0.5f) * cw, -330 - r * ch), new Vector2(cw - 10, ch - 12), new Vector2(0.5f, 1));
                var brd = UUUI.Img(cell.transform, "Cerceve", UUArt.CardBorder,
                    isToday && ready ? UUColors.Gold : big ? UUColors.A(UUColors.TeaDark, 0.8f) : UUColors.A(UUColors.Wood, 0.45f));
                UUUI.Stretch(brd.rectTransform, isToday && ready ? -4 : 0, isToday && ready ? -4 : 0, isToday && ready ? -4 : 0, isToday && ready ? -4 : 0);
                // gun seridi
                var rib = UUUI.Img(cell.transform, "Gun", UUArt.Pill, big ? UUColors.TeaDark : isToday && ready ? UUColors.Green : UUColors.A(UUColors.InkSoft, 0.75f));
                UUUI.Place(rib.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -6), new Vector2(76, 32), new Vector2(0.5f, 1));
                var dl = UUUI.Txt(rib.transform, (d + 1).ToString(), 22, UUColors.Cream, true);
                UUUI.Stretch(dl.rectTransform, 0, 1, 0, 0);
                var ic = UUUI.Icon(cell.transform, big ? "chest" : IconOf(x.k), new Vector2(big ? 74 : 60, big ? 74 : 60), Color.white);
                UUUI.Place(ic.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -2), new Vector2(big ? 74 : 60, big ? 74 : 60));
                var am = UUUI.Txt(cell.transform, Label(x), 26, UUColors.Ink, true);
                UUUI.Place(am.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 6), new Vector2(124, 32), new Vector2(0.5f, 0));
                if (done)
                {
                    // alinmis: soluk + yesil onay
                    var veil = UUUI.Img(cell.transform, "Ortu", UUArt.CardBg, new Color(0.05f, 0.17f, 0.23f, 0.45f));
                    UUUI.Stretch(veil.rectTransform);
                    var ok = UUUI.Img(cell.transform, "Onay", UUArt.Circle, UUColors.Green);
                    UUUI.Place(ok.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -2), new Vector2(64, 64));
                    UUUI.Stretch(UUUI.Img(ok.transform, "H", UUArt.Ring, UUColors.Cream).rectTransform);
                    var ck = UUUI.Icon(ok.transform, "check", new Vector2(40, 40), UUColors.Cream);
                    ck.rectTransform.anchoredPosition = Vector2.zero;
                }
                if (isToday && ready) cell.gameObject.AddComponent<UUMapPulse>();
            }

            if (ready)
            {
                var t = Days[Mathf.Clamp(today, 0, Days.Length - 1)];
                MainButton(ClaimText(t, 1), UUColors.Green, UUColors.Cream, 230, 640, () => Claim(1));
                if (UUAds.RewardedReady)
                {
                    var ad = MainButton("", UUColors.Gold, UUColors.Ink, 90, 640, () =>
                        UUAds.ShowRewarded(ok => { if (ok) Claim(2); }));
                    UUConfirm.AdLabel(ad.transform.Find("Yuz"), UULoc2.F("gift.double2", ClaimShort(t, 2)));
                }
            }
            else Body(UULoc2.T("gift.tomorrow"), -1180, 60, 32).alignment = TextAnchor.MiddleCenter;
        }

        static string ClaimShort(Day t, int mult) => t.k == 's' ? UULoc2.F("gift.sugar", t.n * mult) : "+" + (t.n * mult) + " " + NameOf(t.k);
        static string ClaimText(Day t, int mult) => UULoc2.F("gift.take", ClaimShort(t, mult));

        void Claim(int mult)
        {
            if (!Ready) return;
            int d = Mathf.Clamp(UUSave.giftDay, 0, Days.Length - 1);
            var t = Days[d];
            int n = t.n * mult;
            switch (t.k)
            {
                case 'u': UUSave.bUndo += n; break;
                case 'h': UUSave.bHint += n; break;
                case 'f': UUSave.bStrainer += n; break;
                case 'g': UUSave.bGlass += n; break;
                case 'm': UUSave.bMoves3 += n; break;
                case 'e': UUSave.bStartGlass += n; break;
                default: UUSave.coins += n; break;
            }
            if (Big(d)) { UUSave.bUndo++; UUSave.bHint++; UUSave.bGlass++; UUSave.bStrainer++; }
            UUSave.giftDay = (UUSave.giftDay + 1) % Days.Length;
            UUSave.giftLast = UUSave.Today;
            UUSave.Save();
            UUAudio.Play("sfx_coin", 0.9f);
            UUToast.Show(ClaimShort(t, mult) + (Big(d) ? "  ·  " + UULoc2.T("gift.chest") : ""), 2.2f);
            UUApp.I.RefreshHome();
            Close();
        }
    }
}
