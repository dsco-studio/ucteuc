using UnityEngine;

namespace MisafirGeliyor
{
    // URETILMIS DOSYA: tools/art3/esya_yaz.py (kaynak esya_tablo.py). Sira = kimlik.
    public sealed class MGEsya
    {
        public readonly string ad; public readonly int kap; public readonly Vector3 vit, dur; public readonly Color[] ton;     // vit: vitrin durusu, dur: yerde dogal durus (derece); ton: dogrusal renk
        MGEsya(string a, int k, Vector3 v, Vector3 d, params string[] t) { ad = a; kap = k; vit = v; dur = d; ton = new Color[t.Length]; for (int i = 0; i < t.Length; i++) ton[i] = MGRenk.H(t[i]).linear; }
        public Color Ton(int r) => ton[r % ton.Length]; public string Simge => "es_" + ad;
        static MGEsya[] hepsi; public static MGEsya Al(int i) => (hepsi ?? (hepsi = Liste()))[i]; public static int Sayi => (hepsi ?? (hepsi = Liste())).Length;
        static MGEsya[] Liste() => new[]
        {
            new MGEsya("yastik1", 0, new Vector3(-48, 12, 0), new Vector3(0, 0, 0), "E8503A", "2F9E8F", "3C7DD9"),   // 0
            new MGEsya("yastik3", 0, new Vector3(-48, -10, 0), new Vector3(0, 0, 0), "F6B432", "F2709C", "3C7DD9"),   // 1
            new MGEsya("terlik", 0, new Vector3(-28, 24, 0), new Vector3(0, 0, 0), "F2709C", "3C7DD9", "F6B432"),   // 2
            new MGEsya("kumanda", 2, new Vector3(-58, 16, 0), new Vector3(0, 0, 0), "FFFFFF"),   // 3
            new MGEsya("kitap1", 2, new Vector3(-42, 14, 0), new Vector3(0, 0, 0), "E8503A", "F28C38"),   // 4
            new MGEsya("kitap2", 2, new Vector3(-42, -12, 0), new Vector3(0, 0, 0), "2B3A67", "8E5BB5", "2F9E8F"),   // 5
            new MGEsya("yumak", 0, new Vector3(0, 0, 0), new Vector3(0, 0, 0), "8E5BB5", "2F9E8F", "F2709C", "F6B432"),   // 6
            new MGEsya("fincan", 2, new Vector3(0, -25, 0), new Vector3(0, 0, 0), "3C7DD9", "E8503A", "2F9E8F"),   // 7
            new MGEsya("cerceve", 2, new Vector3(-55, 0, 0), new Vector3(0, 0, 0), "B9703A", "5C7FA8"),   // 8
            new MGEsya("saksi", 2, new Vector3(0, 0, 0), new Vector3(0, 0, 0), "F28C38", "2F9E8F"),   // 9
            new MGEsya("corap", 0, new Vector3(-40, 15, 0), new Vector3(0, 0, 0), "E8503A", "3C7DD9", "2F9E8F", "F2709C"),   // 10
            new MGEsya("araba", 1, new Vector3(0, 35, 0), new Vector3(0, 0, 0), "F6B432", "E8503A", "3C7DD9"),   // 11
            new MGEsya("ayicik", 1, new Vector3(0, 0, 0), new Vector3(-78, 0, 0), "D99A5B", "F0C48A", "B9774A"),   // 12
            new MGEsya("top", 1, new Vector3(22, 0, 0), new Vector3(-25, 0, -20), "E8503A", "3C7DD9", "2F9E8F"),   // 13
            new MGEsya("saat", 2, new Vector3(0, 0, 0), new Vector3(-80, 0, 0), "2F9E8F", "E8503A", "3C7DD9"),   // 14
            new MGEsya("semsiye", 2, new Vector3(-30, 32, 0), new Vector3(0, 0, 0), "E8503A", "8E5BB5", "3C7DD9"),   // 15
        };
    }
}
