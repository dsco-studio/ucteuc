using UnityEngine;

namespace MisafirGeliyor
{
    // Kayit (PlayerPrefs, onek mg1_)
    public static class MGSave
    {
        const string P = "mg1_"; public const int GucSay = 4;
        public static bool Loaded; public static int level = 1, altin, interCount, ogretici, seri, enSeri, toplanan, kazanilan, patlama; public static int sepet;      // toplanan: esya, patlama: dolap kac kez patladi, sepet: doldurulan sepet
        public static bool music = true, sfx = true, haptics = true, reduceMotion, noAds, remind, inceleSoruldu; public static string lang = "tr";
        static readonly int[] guc = new int[GucSay]; public static int Guc(int i, int ekle = 0) { guc[i] = Mathf.Max(0, guc[i] + ekle); return guc[i]; }

        public static void Load()
        {
            Loaded = true; int I(string k, int v) => PlayerPrefs.GetInt(P + k, v); bool B(string k, int v = 0) => PlayerPrefs.GetInt(P + k, v) == 1;
            level = Mathf.Max(1, I("bolum", 1)); altin = I("altin", 0); interCount = I("inter", 0); ogretici = I("ogretici", 0); seri = I("seri", 0); enSeri = I("enSeri", 0); toplanan = I("toplanan", 0); kazanilan = I("kazanilan", 0); patlama = I("patlama", 0); sepet = I("sepet", 0);
            music = B("muzik", 1); sfx = B("ses", 1); haptics = B("titresim", 1); reduceMotion = B("azHareket", MGPlatform.SystemReduceMotion() ? 1 : 0); noAds = B("noads"); remind = B("hatirlat"); inceleSoruldu = B("incele"); for (int i = 0; i < GucSay; i++) guc[i] = I("g" + i, 0);
            lang = PlayerPrefs.GetString(P + "dil", MGLoc.Cihaz()); if (System.Array.IndexOf(MGLoc.Langs, lang) < 0) lang = "en"; BulutAl();
        }
        public static void Save()
        {
            if (!Loaded) return; void I(string k, int v) => PlayerPrefs.SetInt(P + k, v); void B(string k, bool v) => PlayerPrefs.SetInt(P + k, v ? 1 : 0);
            I("bolum", level); I("altin", altin); I("inter", interCount); I("ogretici", ogretici); I("seri", seri); I("enSeri", enSeri); I("toplanan", toplanan); I("kazanilan", kazanilan); I("patlama", patlama); I("sepet", sepet);
            B("muzik", music); B("ses", sfx); B("titresim", haptics); B("azHareket", reduceMotion); B("noads", noAds); B("hatirlat", remind); B("incele", inceleSoruldu); for (int i = 0; i < GucSay; i++) I("g" + i, guc[i]); PlayerPrefs.SetString(P + "dil", lang); PlayerPrefs.Save();
        }

        // ---- iCloud yedegi (anahtar-deger): ilerleme tek JSON; acilista buluttaki daha ilerideyse o alinir ----
        [System.Serializable] class Yedek { public int level, altin, ogretici, seri, enSeri, toplanan, kazanilan, patlama, sepet; public int[] guc; public bool noAds; public long saat; }
        static Yedek Ver() => new Yedek { level = level, altin = altin, ogretici = ogretici, seri = seri, enSeri = enSeri, toplanan = toplanan, kazanilan = kazanilan, patlama = patlama, sepet = sepet, guc = (int[])guc.Clone(), noAds = noAds, saat = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds() };
        static long Ilerleme(Yedek y) => y.level * 1000L + Mathf.Min(999, y.kazanilan);
        public static void PushCloud() { if (Loaded && !MGDebugTour.Sessiz) MGCloud.Push(JsonUtility.ToJson(Ver())); }
        static void BulutAl()
        {
            string j = MGCloud.Pull(); if (string.IsNullOrEmpty(j)) return; Yedek y; try { y = JsonUtility.FromJson<Yedek>(j); } catch (System.Exception) { return; } if (y == null || Ilerleme(y) <= Ilerleme(Ver())) return;
            level = Mathf.Max(1, y.level); altin = y.altin; ogretici = y.ogretici; seri = y.seri; enSeri = y.enSeri; toplanan = y.toplanan; kazanilan = y.kazanilan; patlama = y.patlama; sepet = y.sepet; noAds |= y.noAds; for (int i = 0; i < GucSay; i++) guc[i] = y.guc != null && i < y.guc.Length ? y.guc[i] : 0; Save();
        }

        public static int GunNo(System.DateTime d) => (int)(d.Date - new System.DateTime(2024, 1, 1)).TotalDays; public static int Bugun => GunNo(System.DateTime.Now);
        public static bool Ogrendi(int bit) => (ogretici & (1 << bit)) != 0; public static void OgrendiYaz(int bit) { ogretici |= 1 << bit; Save(); }

        // guclendiriciler: 0 anne terligi, 1 hali alti, 2 supurge, 3 anne bulur
        public static readonly int[] GucBolum = { 8, 6, 11, 4 }, GucFiyat = { 90, 80, 130, 40 };
        public static int Odul(int zorluk) => zorluk == 0 ? 20 : zorluk == 1 ? 40 : 70;
        public const int DevamFiyat = 90;
    }
}
