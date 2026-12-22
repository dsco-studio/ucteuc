using UnityEngine;

namespace PatiVapuru
{
    // Kayit (PlayerPrefs, onek pv1_)
    public static class PVSave
    {
        const string P = "pv1_"; public const int YardimciSay = 4, MahalleSay = 5, YapiSay = 5;
        public static bool Loaded; public static int level = 1, balik, interCount, ogretici, seri, enSeri, tasinan, mahalle, kazanilan, puan;
        public static bool music = true, sfx = true, haptics = true, reduceMotion, noAds, remind, inceleSoruldu, renkKoru; public static string lang = "tr";
        static readonly int[] yard = new int[YardimciSay]; static readonly int[] yapi = new int[MahalleSay];
        public static int Yardimci(int i, int ekle = 0) { yard[i] = Mathf.Max(0, yard[i] + ekle); return yard[i]; }
        public static bool YapiVar(int m, int i) => (yapi[m] & (1 << i)) != 0; public static void YapiYap(int m, int i) { yapi[m] |= 1 << i; Save(); }
        public static void TestYapi(int toplam) { for (int m = 0; m < MahalleSay; m++) { yapi[m] = 0; for (int i = 0; i < YapiSay; i++) if (m * YapiSay + i < toplam) yapi[m] |= 1 << i; } }
        public static int YapiSayisi(int m) { int t = 0; for (int i = 0; i < YapiSay; i++) if (YapiVar(m, i)) t++; return t; }
        public static bool MahalleBitti(int m) => YapiSayisi(m) >= YapiSay;
        public static int ToplamYapi { get { int t = 0; for (int m = 0; m < MahalleSay; m++) t += YapiSayisi(m); return t; } }

        public static void Load()
        {
            Loaded = true; int I(string k, int v) => PlayerPrefs.GetInt(P + k, v); bool B(string k, int v = 0) => PlayerPrefs.GetInt(P + k, v) == 1;
            level = Mathf.Max(1, I("bolum", 1)); balik = I("balik", 0); interCount = I("inter", 0); ogretici = I("ogretici", 0); seri = I("seri", 0); enSeri = I("enSeri", 0); tasinan = I("tasinan", 0); mahalle = Mathf.Clamp(I("mahalle", 0), 0, MahalleSay - 1); kazanilan = I("kazanilan", 0); puan = I("puan", 0);
            music = B("muzik", 1); sfx = B("ses", 1); haptics = B("titresim", 1); reduceMotion = B("azHareket", PVPlatform.SystemReduceMotion() ? 1 : 0); noAds = B("noads"); remind = B("hatirlat"); inceleSoruldu = B("incele"); renkKoru = B("renkKoru");
            for (int i = 0; i < YardimciSay; i++) yard[i] = I("y" + i, 0); for (int i = 0; i < MahalleSay; i++) yapi[i] = I("m" + i, 0);
            lang = PlayerPrefs.GetString(P + "dil", PVLoc.Cihaz()); if (System.Array.IndexOf(PVLoc.Langs, lang) < 0) lang = "en";
        }
        public static void Save()
        {
            if (!Loaded) return; void I(string k, int v) => PlayerPrefs.SetInt(P + k, v); void B(string k, bool v) => PlayerPrefs.SetInt(P + k, v ? 1 : 0);
            I("bolum", level); I("balik", balik); I("inter", interCount); I("ogretici", ogretici); I("seri", seri); I("enSeri", enSeri); I("tasinan", tasinan); I("mahalle", mahalle); I("kazanilan", kazanilan); I("puan", puan);
            B("muzik", music); B("ses", sfx); B("titresim", haptics); B("azHareket", reduceMotion); B("noads", noAds); B("hatirlat", remind); B("incele", inceleSoruldu); B("renkKoru", renkKoru);
            for (int i = 0; i < YardimciSay; i++) I("y" + i, yard[i]); for (int i = 0; i < MahalleSay; i++) I("m" + i, yapi[i]); PlayerPrefs.SetString(P + "dil", lang); PlayerPrefs.Save();
        }
        public static void PushCloud() { }
        public static bool Ogrendi(int bit) => (ogretici & (1 << bit)) != 0; public static void OgrendiYaz(int bit) { ogretici |= 1 << bit; Save(); }

        // yardimcilar: 0 dudük (siradan istedigin vapur), 1 ek iskele, 2 lodos (karistir), 3 balik kovasi (vapuru doldur)
        public static readonly int[] YardimciBolum = { 6, 8, 12, 15 }, YardimciFiyat = { 90, 120, 80, 160 };
        public static int Odul(int zorluk) => zorluk == 0 ? 20 : zorluk == 1 ? 35 : 60;
        public static int YapiFiyat(int m, int i) => 40 + m * 80 + i * (15 + m * 14);
        public const int DevamFiyat = 90;
    }
}
