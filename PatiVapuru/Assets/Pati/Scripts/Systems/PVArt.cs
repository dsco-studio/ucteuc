using System.Collections.Generic;
using UnityEngine;

namespace PatiVapuru
{
    public static class PVRenk
    {
        public static Color H(string s, float a = 1f) { ColorUtility.TryParseHtmlString("#" + s, out var c); c.a = a; return c; }
        public static readonly Color Lacivert = H("14315C"), LacivertKoyu = H("0C2146"), Gri = H("5D7396"), Krem = H("FFF4DC"), Kirmizi = H("E8483F"), KirmiziKoyu = H("A3241F"), Sari = H("FFC933"), Turkuaz = H("1FA9B8"), Beyaz = Color.white;
        public static Color A(Color c, float a) { c.a = a; return c; }
    }

    public static class PVArt
    {
        static readonly Dictionary<string, Sprite> cep = new Dictionary<string, Sprite>();
        public static Sprite Get(string ad)
        {
            if (!cep.TryGetValue(ad, out var s)) { cep[ad] = s = Resources.Load<Sprite>("Art/" + ad); if (s == null) Debug.LogWarning("PatiVapuru gorsel yok: " + ad); }
            return s;
        }
        static Font kalin, orta;
        public static Font Kalin => kalin != null ? kalin : kalin = Resources.Load<Font>("Fonts/PaytoneOne-Regular");
        public static Font Orta => orta != null ? orta : orta = Resources.Load<Font>("Fonts/Quicksand-Bold");
    }
}
