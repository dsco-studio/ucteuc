using UnityEngine;
using UnityEngine.UI;

namespace UcteUc
{
    // v2.0: Pamuk — Ucte Uc'nin maskotu, kilim fularli beyaz Ankara kedisi (6 ruh hali, Resources/Art/pamuk_*.png).
    // Sinif adi eski arayuz koduyla uyum icin UUUsta olarak kaldi.
    public static class UUUsta
    {
        public enum Mood { Smile, Talk, Wink, Proud, Think, Cheer, Sleep }

        static string Key(Mood m)
        {
            switch (m)
            {
                case Mood.Talk: return "pamuk_surprise";
                case Mood.Wink: return "pamuk_wink";
                case Mood.Proud: return "pamuk_proud";
                case Mood.Think: return "pamuk_think";
                case Mood.Cheer: return "pamuk_cheer";
                case Mood.Sleep: return "pamuk_sleep";
                default: return "pamuk_cheer";
            }
        }

        public static Sprite Sprite(Mood m) => UUArt.Get(Key(m)) ?? UUArt.Get("pamuk_cheer");

        // yuvarlak cerceve icinde portre: koyu yesil zemin (daire maske) + yapay zeka altin halka.
        // Ustanin basi halkanin icinde kalsin diye gorsel ust/yan paylariyla yerlesir, govde alttan kesilir.
        public static RectTransform Portrait(Transform parent, Mood m, float size, bool frame = true)
        {
            var root = UUUI.Rect(parent, "Pamuk");
            root.sizeDelta = new Vector2(size, size);
            if (!frame)
            {
                var plain = UUUI.Img(root, "Usta", Sprite(m), Color.white);
                plain.preserveAspect = true;
                UUUI.Stretch(plain.rectTransform);
                return root;
            }
            // golge
            var sh = UUUI.Img(root, "Golge", UUArt.Circle, new Color(0.08f, 0.03f, 0.01f, 0.35f));
            UUUI.Place(sh.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -size * 0.05f), new Vector2(size * 1.30f, size * 1.30f));
            // ic daire (maske)
            float d = size * 1.07f;   // halkanin ic capi (1,31 x 0,80) + 1 px pay: arada bosluk kalmaz
            var inner = UUUI.Img(root, "Ic", UUArt.Circle, UUColors.Night);
            UUUI.Place(inner.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(d, d));
            inner.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            // hafif ic isik: zemini duzluktan kurtarir
            var glow = UUUI.Img(inner.transform, "Isik", UUArt.Get("fx_soft"), new Color(0.22f, 0.66f, 0.70f, 0.95f));
            UUUI.Place(glow.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, d * 0.06f), new Vector2(d * 1.35f, d * 1.35f));
            var img = UUUI.Img(inner.transform, "Usta", Sprite(m), Color.white);
            img.preserveAspect = true;
            // gorsel: genislik ~ic dairenin %96'si, alt kenara oturur, bas ustte payli
            var irt = img.rectTransform;
            irt.anchorMin = irt.anchorMax = new Vector2(0.5f, 0f);
            irt.pivot = new Vector2(0.5f, 0f);
            irt.sizeDelta = new Vector2(d * 0.92f, d * 0.92f);
            irt.anchoredPosition = new Vector2(0, -d * 0.02f);
            var ring = UUUI.Img(root, "Halka", UUArt.Get("portrait_ring"), Color.white);
            ring.preserveAspect = true;
            UUUI.Place(ring.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(size * 1.31f, size * 1.31f));
            return root;
        }

        public static void Set(RectTransform portrait, Mood m)
        {
            if (portrait == null) return;
            var t = portrait.Find("Ic/Usta") ?? portrait.Find("Usta");
            if (t != null) t.GetComponent<Image>().sprite = Sprite(m);
        }
    }
}
