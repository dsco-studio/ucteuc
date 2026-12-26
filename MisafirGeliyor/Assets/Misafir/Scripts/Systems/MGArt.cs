using System.Collections.Generic;
using UnityEngine;

namespace MisafirGeliyor
{
    public static class MGRenk
    {
        public static Color H(string s, float a = 1f) { ColorUtility.TryParseHtmlString("#" + s, out var c); c.a = a; return c; }
        public static readonly Color Lacivert = H("2B2A4C"), Gri = H("7C7690"), Krem = H("FFF6E4"), Kirmizi = H("E8503A"), KirmiziKoyu = H("A92E1C"), Sari = H("F6B432"), Yesil = H("2F9E8F"), Mavi = H("3C7DD9"), Beyaz = Color.white;
        public static Color A(Color c, float a) { c.a = a; return c; }
    }

    public static class MGArt
    {
        static readonly Dictionary<string, Sprite> cep = new Dictionary<string, Sprite>();
        public static Sprite Get(string ad)
        {
            if (!cep.TryGetValue(ad, out var s)) { cep[ad] = s = Resources.Load<Sprite>("Art/" + ad); if (s == null) Debug.LogWarning("MisafirGeliyor gorsel yok: " + ad); }
            return s;
        }
        static Font kalin, orta;
        public static Font Kalin => kalin != null ? kalin : kalin = Resources.Load<Font>("Fonts/Grandstander-Black");
        public static Font Orta => orta != null ? orta : orta = Resources.Load<Font>("Fonts/ShantellSans-Bold");
    }
}
