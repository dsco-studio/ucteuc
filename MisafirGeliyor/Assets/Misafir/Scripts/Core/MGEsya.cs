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
            new MGEsya("kupa", 2, new Vector3(0, -28, 0), new Vector3(0, 0, 0), "E8503A", "3C7DD9", "2F9E8F", "F6B432"),   // 16
            new MGEsya("cezve", 2, new Vector3(-14, 20, 0), new Vector3(0, 0, 0), "E08A4A"),   // 17
            new MGEsya("demlik", 2, new Vector3(0, -15, 0), new Vector3(0, 0, 0), "E8503A", "3C7DD9", "2F9E8F"),   // 18
            new MGEsya("limon", 0, new Vector3(0, 0, 0), new Vector3(0, 0, 0), "FFD633"),   // 19
            new MGEsya("domates", 0, new Vector3(-12, 0, 0), new Vector3(0, 0, 0), "F0402C"),   // 20
            new MGEsya("muz", 0, new Vector3(-42, 0, 0), new Vector3(0, 0, 0), "FFD23E"),   // 21
            new MGEsya("simit", 0, new Vector3(-46, 0, 0), new Vector3(0, 0, 0), "C9742E"),   // 22
            new MGEsya("sut", 2, new Vector3(0, 22, 0), new Vector3(0, 0, 0), "3C7DD9"),   // 23
            new MGEsya("kavanoz", 2, new Vector3(0, 0, 0), new Vector3(0, 0, 0), "E8503A", "8E5BB5", "F6B432"),   // 24
            new MGEsya("tava", 2, new Vector3(-40, 0, 28), new Vector3(0, 0, 0), "2F9E8F", "E8503A", "F6B432"),   // 25
            new MGEsya("merdane", 2, new Vector3(-35, 42, 0), new Vector3(0, 0, 0), "E8503A", "3C7DD9", "2F9E8F"),   // 26
            new MGEsya("karpuz", 0, new Vector3(0, -12, 0), new Vector3(-90, 0, 0), "F2453C"),   // 27
            new MGEsya("havuc", 0, new Vector3(-40, 32, 0), new Vector3(0, 0, 0), "FF8A2B"),   // 28
            new MGEsya("tabak", 2, new Vector3(-58, 0, 0), new Vector3(0, 0, 0), "3C7DD9", "E8503A", "2F9E8F"),   // 29
            new MGEsya("kek", 2, new Vector3(0, 0, 0), new Vector3(0, 0, 0), "8E5BB5", "3C7DD9", "E8503A"),   // 30
            new MGEsya("blok", 1, new Vector3(-10, 28, 0), new Vector3(0, 0, 0), "3C7DD9", "E8503A", "F6B432", "2F9E8F"),   // 31
            new MGEsya("robot", 1, new Vector3(0, 0, 0), new Vector3(-78, 0, 0), "E8503A", "3C7DD9", "2F9E8F"),   // 32
            new MGEsya("ucak", 1, new Vector3(-36, 32, 0), new Vector3(0, 0, 0), "E8503A", "3C7DD9", "2F9E8F"),   // 33
            new MGEsya("dino", 1, new Vector3(-6, 38, 0), new Vector3(0, 0, 0), "49B06A", "8E5BB5", "F28C38"),   // 34
            new MGEsya("topac", 1, new Vector3(-8, 0, 14), new Vector3(0, 0, 0), "E8503A", "8E5BB5", "3C7DD9"),   // 35
            new MGEsya("ordek", 1, new Vector3(0, 28, 0), new Vector3(0, 0, 0), "FFD02E"),   // 36
            new MGEsya("pastel", 1, new Vector3(-35, 38, 0), new Vector3(0, 0, 0), "8E5BB5", "E8503A", "3C7DD9", "2F9E8F"),   // 37
            new MGEsya("tren", 1, new Vector3(0, 38, 0), new Vector3(0, 0, 0), "2F9E8F", "E8503A", "3C7DD9"),   // 38
            new MGEsya("roket", 1, new Vector3(0, 0, 24), new Vector3(-80, 0, 0), "E8503A", "3C7DD9", "F28C38"),   // 39
            new MGEsya("kolonya", 2, new Vector3(0, 0, 0), new Vector3(-80, 0, 0), "D9E45A"),   // 40
            new MGEsya("sabun", 3, new Vector3(-34, 18, 0), new Vector3(0, 0, 0), "F2709C", "8FD0A0", "F6B432"),   // 41
            new MGEsya("disfirca", 3, new Vector3(-38, 35, 0), new Vector3(0, 0, 0), "3C7DD9", "F2709C", "2F9E8F"),   // 42
            new MGEsya("macun", 3, new Vector3(-45, 28, 0), new Vector3(0, 0, 0), "E8503A", "3C7DD9", "2F9E8F"),   // 43
            new MGEsya("havlu", 3, new Vector3(-30, 40, 0), new Vector3(0, 0, 0), "49B8C9", "F2709C", "F6B432"),   // 44
            new MGEsya("tas", 3, new Vector3(-18, 0, 0), new Vector3(0, 0, 0), "E08A4A", "C9CDD9"),   // 45
            new MGEsya("kagitrulo", 3, new Vector3(-12, 38, 0), new Vector3(0, 0, 0), "F2709C", "49B8C9"),   // 46
            new MGEsya("sampuan", 3, new Vector3(0, 0, 0), new Vector3(-80, 0, 0), "2F9E8F", "F2709C", "8E5BB5"),   // 47
            new MGEsya("kurutma", 3, new Vector3(0, 22, 0), new Vector3(-80, 0, 0), "F2709C", "49B8C9", "F6B432"),   // 48
            new MGEsya("tarak", 3, new Vector3(-46, 32, 0), new Vector3(0, 0, 0), "3C7DD9", "F2709C", "2F9E8F"),   // 49
            new MGEsya("sunger", 3, new Vector3(-28, 20, 0), new Vector3(0, 0, 0), "49B06A", "3C7DD9"),   // 50
            new MGEsya("gozluk", 0, new Vector3(0, 14, 0), new Vector3(0, 0, 0), "E8503A", "3C7DD9", "F6B432"),   // 51
            new MGEsya("sapka", 0, new Vector3(-22, 0, 0), new Vector3(0, 0, 0), "E8503A", "3C7DD9", "2F9E8F"),   // 52
            new MGEsya("canta", 0, new Vector3(0, 16, 0), new Vector3(-70, 0, 0), "E8503A", "2F9E8F", "F6B432"),   // 53
            new MGEsya("kulaklik", 0, new Vector3(-62, 0, 0), new Vector3(0, 0, 0), "8E5BB5", "E8503A", "49B8C9"),   // 54
            new MGEsya("sulama", 2, new Vector3(0, 14, 0), new Vector3(0, 0, 0), "49B06A", "3C7DD9", "F6B432"),   // 55
            new MGEsya("fener", 2, new Vector3(0, 0, 0), new Vector3(-80, 0, 0), "3C7DD9", "E8503A", "2F9E8F"),   // 56
            new MGEsya("kusevi", 2, new Vector3(0, 22, 0), new Vector3(0, 0, 0), "E8503A", "3C7DD9", "2F9E8F"),   // 57
            new MGEsya("mandal", 3, new Vector3(-10, 28, 0), new Vector3(-90, 0, 0), "F28C38", "3C7DD9", "F2709C", "2F9E8F"),   // 58
            new MGEsya("aycicegi", 2, new Vector3(0, 0, 0), new Vector3(0, 0, 0), "F28C38", "3C7DD9"),   // 59
            new MGEsya("kurek", 2, new Vector3(-46, 32, 0), new Vector3(0, 0, 0), "E8503A", "2F9E8F", "3C7DD9"),   // 60
            new MGEsya("yelpaze", 0, new Vector3(-50, 0, 0), new Vector3(0, 0, 0), "E8503A", "8E5BB5", "49B8C9"),   // 61
            new MGEsya("telefon", 2, new Vector3(0, 20, 0), new Vector3(0, 0, 0), "E8503A", "2F9E8F", "FFF0D0"),   // 62
            new MGEsya("kamera", 2, new Vector3(0, 16, 0), new Vector3(-70, 0, 0), "B9703A", "2B3A67", "2F9E8F"),   // 63
            new MGEsya("tavla", 2, new Vector3(-46, 12, 0), new Vector3(0, 0, 0), "8A4F2A"),   // 64
            new MGEsya("radyo", 2, new Vector3(0, 16, 0), new Vector3(-60, 0, 0), "2F9E8F", "E8503A", "F6B432"),   // 65
            new MGEsya("vazo", 2, new Vector3(0, 0, 0), new Vector3(0, 0, 0), "49B8C9", "2B3A67", "2F9E8F"),   // 66
            new MGEsya("kol", 1, new Vector3(-44, 10, 0), new Vector3(0, 0, 0), "F2EFE6", "2B3A67", "E8503A"),   // 67
            new MGEsya("nazar", 2, new Vector3(0, 0, 0), new Vector3(-80, 0, 0), "2B6FC9"),   // 68
            new MGEsya("saz", 2, new Vector3(-44, -32, 0), new Vector3(0, 0, 0), "C9743A", "8A3F2A"),   // 69
        };
    }
}
