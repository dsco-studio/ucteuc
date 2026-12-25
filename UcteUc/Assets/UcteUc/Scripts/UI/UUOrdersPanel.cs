using UnityEngine;
using UnityEngine.UI;

namespace UcteUc
{
    // Siparis Defteri penceresi: uc musteri siparisi, ilerleme cubugu, teslim dugmesi.
    public class UUOrdersPanel : UUModal
    {
        RectTransform rows;
        Text doneText;

        public static void Show()
        {
            var m = Spawn<UUOrdersPanel>("SiparisDefteri");
            m.Build();
        }

        void Build()
        {
            BuildBase(new Vector2(900, 1300), true);
            Title(UULoc.T("ord.title"), -90, 60);
            var usta = UUUsta.Portrait(cardBg.transform, UUOrders.ReadyCount() > 0 ? UUUsta.Mood.Cheer : UUUsta.Mood.Talk, 150);
            UUUI.Place((RectTransform)usta.transform, new Vector2(0, 1), new Vector2(130, -255), new Vector2(150, 150));
            var bubble = UUUI.Img(cardBg.transform, "Balon", UUArt.Round, UUColors.A(UUColors.CreamDark, 0.6f));
            UUUI.Place(bubble.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -255), new Vector2(820, 150));
            bubble.transform.SetSiblingIndex(usta.GetSiblingIndex());
            var say = UUUI.Txt(cardBg.transform, UULoc.T(UUOrders.ReadyCount() > 0 ? "ord.ready" : "ord.wait"), 32, UUColors.Ink, false, TextAnchor.MiddleLeft);
            UUUI.Place(say.rectTransform, new Vector2(0, 1), new Vector2(240, -255), new Vector2(600, 120), new Vector2(0, 0.5f));
            say.resizeTextForBestFit = true; say.resizeTextMinSize = 22; say.resizeTextMaxSize = 32; say.verticalOverflow = VerticalWrapMode.Truncate;
            doneText = UUUI.Txt(cardBg.transform, "", 28, UUColors.InkSoft);
            UUUI.Place(doneText.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 70), new Vector2(760, 44));
            Rebuild();
        }

        void Rebuild()
        {
            if (rows != null) Destroy(rows.gameObject);
            rows = UUUI.Rect(cardBg.transform, "Siparisler");
            UUUI.Place(rows, new Vector2(0.5f, 1), new Vector2(0, -360), new Vector2(820, 10), new Vector2(0.5f, 1));
            var all = UUOrders.All;
            for (int i = 0; i < all.Length; i++) Row(i, all[i], -i * 262);
            doneText.text = UULoc.F("ord.done", UUOrders.Delivered);
        }

        void Row(int idx, UUOrders.Order o, float y)
        {
            var bg = UUUI.Img(rows, "Siparis", UUArt.Round, UUColors.A(UUColors.CreamDark, o.Ready ? 0.95f : 0.6f));
            UUUI.Place(bg.rectTransform, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(820, 240), new Vector2(0.5f, 1));
            // esya: oyundaki karo uzerinde
            var karo = UUUI.Img(bg.transform, "Karo", UUArt.Get("karo"), Color.white);
            UUUI.Place(karo.rectTransform, new Vector2(0, 0.5f), new Vector2(120, 0), new Vector2(190, 190));
            var it = UUUI.Img(karo.transform, "Esya", UUArt.Get(o.item), Color.white);
            it.preserveAspect = true;
            UUUI.Place(it.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 6), new Vector2(140, 140));
            // ilerleme
            int have = Mathf.Min(o.have, o.need);
            var cnt = UUUI.Txt(bg.transform, UULoc.F("ord.sets", have, o.need), 40, UUColors.Ink, true, TextAnchor.MiddleLeft);
            UUUI.Place(cnt.rectTransform, new Vector2(0, 0.5f), new Vector2(240, 46), new Vector2(330, 56), new Vector2(0, 0.5f));
            cnt.resizeTextForBestFit = true; cnt.resizeTextMinSize = 24; cnt.resizeTextMaxSize = 40; cnt.verticalOverflow = VerticalWrapMode.Truncate;
            var bar = UUUI.Img(bg.transform, "Cubuk", UUArt.Pill, UUColors.A(UUColors.Night, 0.25f));
            UUUI.Place(bar.rectTransform, new Vector2(0, 0.5f), new Vector2(240, -24), new Vector2(330, 34), new Vector2(0, 0.5f));
            float f = o.need > 0 ? (float)have / o.need : 0;
            if (f > 0.02f)
            {
                var fill = UUUI.Img(bar.transform, "Dolu", UUArt.Pill, o.Ready ? UUColors.Green : UUColors.Gold);
                UUUI.Place(fill.rectTransform, new Vector2(0, 0.5f), new Vector2(0, 0), new Vector2(Mathf.Max(34, 330 * f), 34), new Vector2(0, 0.5f));
            }
            // odul / teslim
            if (o.Ready)
            {
                var b = UUUI.Btn(bg.transform, "Teslim", new Vector2(210, 150), UUColors.Green, () => Deliver(idx));
                UUUI.Place((RectTransform)b.transform, new Vector2(1, 0.5f), new Vector2(-125, 0), new Vector2(210, 150));
                var bl = UUUI.Txt(b.transform, UULoc.T("ord.deliver"), 32, UUColors.Cream, true);
                UUUI.Place(bl.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 34), new Vector2(190, 44));
                bl.resizeTextForBestFit = true; bl.resizeTextMinSize = 20; bl.resizeTextMaxSize = 32; bl.verticalOverflow = VerticalWrapMode.Truncate;
                Reward(b.transform, o.Reward, new Vector2(0, -22), UUColors.Cream);
                if (!UUSave.reduceMotion) b.gameObject.AddComponent<UUBob>().Amp = 4f;
            }
            else
            {
                var r = UUUI.Rect(bg.transform, "Odul");
                UUUI.Place(r, new Vector2(1, 0.5f), new Vector2(-125, 0), new Vector2(210, 150));
                Reward(r, o.Reward, Vector2.zero, UUColors.Ink);
            }
        }

        void Reward(Transform parent, int amount, Vector2 pos, Color c)
        {
            var ic = UUUI.Icon(parent, "coin", new Vector2(56, 56), Color.white);
            UUUI.Place(ic.rectTransform, new Vector2(0.5f, 0.5f), pos + new Vector2(-50, 0), new Vector2(56, 56));
            var t = UUUI.Txt(parent, amount.ToString(), 40, c, true, TextAnchor.MiddleLeft);
            UUUI.Place(t.rectTransform, new Vector2(0.5f, 0.5f), pos + new Vector2(38, 0), new Vector2(110, 56));
        }

        void Deliver(int idx)
        {
            int r = UUOrders.Claim(idx);
            if (r <= 0) return;
            UUAudio.Play("sfx_found", 0.8f);
            UUHaptics.Play(UUHaptics.Kind.Medium);
            UUToast.Show(UULoc.F("ord.got", r), 1.6f);
            UUApp.I.Hud.AnimateCoinsTo(UUSave.coins, 0.2f);
            UUApp.I.RefreshHome();
            Rebuild();
        }
    }
}
