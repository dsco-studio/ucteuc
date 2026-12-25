using System;
using UnityEngine;
using UnityEngine.UI;

namespace UcteUc
{
    // v2.0 Ucte Uc: "Su bitti" penceresi. Secenekler: odullu reklamla +su (depo %25, denemede en fazla 2),
    // jetonla +su (400 -> 600 -> 800), tekrar dene, ana sayfa. Arka plana dokunarak kapanmaz.
    public class UUOutOfMoves : UUModal
    {
                public const int MaxAdsPerTry = 1;
        public static readonly int[] Prices = { 150, 300, 500 };

        public static int PriceFor(int bought) => Prices[Mathf.Clamp(bought, 0, Prices.Length - 1)];

        public static void Show()
        {
            var m = Spawn<UUOutOfMoves>("HamleBitti"); m.Geri = () => UUGecis.Yap(() => UUApp.I.ShowHome());
            m.Build();
        }

        Image buyFace; Text buyLbl, buyPrice, shortText; Button shopBtn; int price; int lastCoins = -1;

        void Build()
        {
            var board = UUApp.I.Board;
            bool adLeft = board.WaterByAd < MaxAdsPerTry;
            price = PriceFor(board.WaterBought);
            int pack = Mathf.RoundToInt(board.WaterPack);
            BuildBase(new Vector2(860, 1320), false);

            var usta = UUUsta.Portrait(cardBg.transform, UUUsta.Mood.Talk, 230);
            UUUI.Place(usta, new Vector2(0.5f, 1), new Vector2(0, -150), new Vector2(230, 230));
            UUUI.Ribbon(cardBg.transform, Title(UULoc2.T("oom.title"), -300, 60));
            Body(UULoc2.T("oom.body"), -400, 110, 34);

            // 1) reklam izle: her zaman gorunur (hak bittiyse ya da reklam hazir degilse soluk, dokununca aciklar)
            float y = 690;
            var ad = MainButton("", UUColors.Gold, UUColors.Ink, y, 640, () =>
            {
                if (!adLeft) { UUToast.Show(UULoc2.T("oom.adLimit"), 2f); return; }
                if (!UUAds.RewardedReady) { UUToast.Show(UULoc.T("ad.fail"), 2f); return; }
                UUAds.ShowRewarded(ok =>
                {
                    if (!ok) { UUToast.Show(UULoc.T("ad.fail")); return; }
                    Close(() => board.AddWaterPack(true));
                }, "continue");
            });
            // gorsel: [reklam klaketi]  [su] +N
            UUUI.IconRow(ad.transform.Find("Yuz"), 78, UUColors.Ink, "@adfilm", " ", "@chest", "+" + pack);
            if (!adLeft || !UUAds.RewardedReady) UUUI.Group(ad.gameObject).alpha = 0.55f;

            // 2) sekerle al: yetmiyorsa ayni dugme Carsi'ya goturur
            y -= 160;
            var buy = MainButton("", UUColors.Green, UUColors.Cream, y, 640, () =>
            {
                if (UUSave.coins < price) { UUShop.Show(); return; }
                if (!UUApp.I.Spend(price, "continue")) return;
                Close(() => board.AddWaterPack(false));
            });
            var face = buy.transform.Find("Yuz");
            buyFace = face.GetComponent<Image>();
            // gorsel: [su] +N   [jeton] 400
            var row = UUUI.IconRow(face, 72, UUColors.Cream, "@chest", "+" + pack, " ", " ", "@coin", price.ToString());
            buyLbl = row.GetChild(1).GetComponent<Text>();
            buyPrice = row.GetChild(3).GetComponent<Text>();

            // seker yetmiyorsa: aciklama + "Carsi'dan seker al" kisayolu
            shortText = UUUI.Txt(cardBg.transform, "", 28, UUColors.TeaDark, true);
            UUUI.Place(shortText.rectTransform, new Vector2(0.5f, 0), new Vector2(0, y - 92), new Vector2(760, 40));
            shopBtn = UUUI.Btn(cardBg.transform, "CarsiKisayol", new Vector2(420, 84), UUColors.Gold, () => UUShop.Show());
            UUUI.Place((RectTransform)shopBtn.transform, new Vector2(0.5f, 0), new Vector2(0, y - 160), new Vector2(420, 84));
            var sf = shopBtn.transform.Find("Yuz");
            var si = UUUI.Icon(sf, "shop", new Vector2(56, 56), Color.white);
            var st = UUUI.Txt(sf, UULoc2.T("oom.shop"), 32, UUColors.Ink, true);
            UUUI.CenterRow(si, st, 10, 300);

            MainButton(UULoc2.T("oom.retry"), UUColors.Tea, UUColors.Cream, 196, 640, () => Close(() => UUApp.I.RestartLevel()));

            var home = UUUI.Btn(cardBg.transform, "AnaSayfa", new Vector2(360, 70), new Color(0, 0, 0, 0), () => Close(() => UUGecis.Yap(() => UUApp.I.ShowHome())), null, false);
            UUUI.Place((RectTransform)home.transform, new Vector2(0.5f, 0), new Vector2(0, 70), new Vector2(360, 70));
            UUUI.Label(home, UULoc2.T("oom.home"), 34, UUColors.InkSoft, false);

            RefreshAfford();
            UUAudio.Error();
        }

        // Carsi'dan seker alip donunce dugme kendiliginden guncellensin
        void Update() { if (UUSave.coins != lastCoins) RefreshAfford(); }

        void RefreshAfford()
        {
            lastCoins = UUSave.coins;
            bool afford = UUSave.coins >= price;
            buyFace.color = afford ? UUColors.Green : UUColors.CreamDark;
            buyLbl.color = buyPrice.color = afford ? UUColors.Cream : UUColors.InkSoft;
            shortText.text = afford ? "" : UULoc2.F("oom.short", price - UUSave.coins);
            shopBtn.gameObject.SetActive(!afford);
        }
    }
}
