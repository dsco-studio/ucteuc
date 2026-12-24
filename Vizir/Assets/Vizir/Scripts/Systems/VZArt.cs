using System.Collections.Generic;
using UnityEngine;

namespace Vizir
{
    public static class VZRenk
    {
        public static Color H(string s, float a = 1f) { ColorUtility.TryParseHtmlString("#" + s, out var c); c.a = a; return c; }
        public static readonly Color Kahve = H("4A2A12"), KahveAcik = H("8A6440"), Krem = H("FFF8E2"), Bal = H("F7A81C"), BalKoyu = H("B4660A"), Yesil = H("5FAF26"), YesilKoyu = H("2F6B0E"), Mavi = H("2E8FC4"), Kirmizi = H("D9502F"), Beyaz = Color.white;
        public static Color A(Color c, float a) { c.a = a; return c; }
    }

    public static class VZArt
    {
        static readonly Dictionary<string, Sprite> cep = new Dictionary<string, Sprite>();
        public static Sprite Get(string ad)
        {
            if (!cep.TryGetValue(ad, out var s)) { cep[ad] = s = Resources.Load<Sprite>("Art/" + ad); if (s == null) Debug.LogWarning("Vizir gorsel yok: " + ad); }
            return s;
        }
        // bir kez gosterilen buyuk gorsel (acilis) bellekten atilir
        public static void Birak(string ad) { if (!cep.TryGetValue(ad, out var s)) return; cep.Remove(ad); if (s != null && s.texture != null) Resources.UnloadAsset(s.texture); }
        static Font kalin, orta;
        public static Font Kalin => kalin != null ? kalin : kalin = Resources.Load<Font>("Fonts/Baloo2-ExtraBold");
        public static Font Orta => orta != null ? orta : orta = Resources.Load<Font>("Fonts/Baloo2-SemiBold");
    }
}
