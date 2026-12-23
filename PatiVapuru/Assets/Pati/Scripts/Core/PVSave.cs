using UnityEngine;

namespace PatiVapuru
{
    // Kayit (PlayerPrefs, onek pv1_)
    public static class PVSave
    {
        const string P = "pv1_"; public const int YardimciSay = 4, MahalleSay = 6, YapiSay = 5;
        public static bool Loaded; public static int level = 1, balik, interCount, ogretici, seri, enSeri, tasinan, mahalle, kazanilan, puan;
        // Balikci Sandigi (gunluk hediye): son alinan gun, ust uste gun. Gece Seferi: son kazanilan gun, seri, en iyi seri, toplam. muhur: Seyir Defteri'nde alinan muhur bitleri
        public static int sandikGun, sandikSeri, geceGun, geceSeri, geceEn, geceToplam, muhur;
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
            sandikGun = I("sndG", 0); sandikSeri = I("sndS", 0); geceGun = I("gcG", 0); geceSeri = I("gcS", 0); geceEn = I("gcE", 0); geceToplam = I("gcT", 0); muhur = I("muhur", 0);
            lang = PlayerPrefs.GetString(P + "dil", PVLoc.Cihaz()); if (System.Array.IndexOf(PVLoc.Langs, lang) < 0) lang = "en";
            BulutAl();
        }
        public static void Save()
        {
            if (!Loaded) return; void I(string k, int v) => PlayerPrefs.SetInt(P + k, v); void B(string k, bool v) => PlayerPrefs.SetInt(P + k, v ? 1 : 0);
            I("bolum", level); I("balik", balik); I("inter", interCount); I("ogretici", ogretici); I("seri", seri); I("enSeri", enSeri); I("tasinan", tasinan); I("mahalle", mahalle); I("kazanilan", kazanilan); I("puan", puan);
            B("muzik", music); B("ses", sfx); B("titresim", haptics); B("azHareket", reduceMotion); B("noads", noAds); B("hatirlat", remind); B("incele", inceleSoruldu); B("renkKoru", renkKoru);
            for (int i = 0; i < YardimciSay; i++) I("y" + i, yard[i]); for (int i = 0; i < MahalleSay; i++) I("m" + i, yapi[i]); PlayerPrefs.SetString(P + "dil", lang);
            I("sndG", sandikGun); I("sndS", sandikSeri); I("gcG", geceGun); I("gcS", geceSeri); I("gcE", geceEn); I("gcT", geceToplam); I("muhur", muhur); PlayerPrefs.Save();
        }

        // ---- iCloud yedegi (anahtar-deger): ilerleme tek JSON; acilista buluttaki daha ilerideyse o alinir ----
        [System.Serializable] class Yedek { public int level, balik, ogretici, seri, enSeri, tasinan, mahalle, kazanilan, puan, sandikGun, sandikSeri, geceGun, geceSeri, geceEn, geceToplam, muhur; public int[] yard, yapi; public bool noAds; public long saat; }
        static Yedek Ver() => new Yedek { level = level, balik = balik, ogretici = ogretici, seri = seri, enSeri = enSeri, tasinan = tasinan, mahalle = mahalle, kazanilan = kazanilan, puan = puan, sandikGun = sandikGun, sandikSeri = sandikSeri, geceGun = geceGun, geceSeri = geceSeri, geceEn = geceEn, geceToplam = geceToplam, muhur = muhur, yard = (int[])yard.Clone(), yapi = (int[])yapi.Clone(), noAds = noAds, saat = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds() };
        static long Ilerleme(Yedek y) { long t = y.level * 1000L + y.geceToplam * 10L; if (y.yapi != null) foreach (int m in y.yapi) for (int i = 0; i < YapiSay; i++) if ((m & (1 << i)) != 0) t += 100; return t; }
        public static void PushCloud() { if (Loaded && !PVDebugTour.Sessiz) PVCloud.Push(JsonUtility.ToJson(Ver())); }
        static void BulutAl()
        {
            string j = PVCloud.Pull(); if (string.IsNullOrEmpty(j)) return; Yedek y; try { y = JsonUtility.FromJson<Yedek>(j); } catch (System.Exception) { return; }
            if (y == null || Ilerleme(y) <= Ilerleme(Ver())) return;
            level = Mathf.Max(1, y.level); balik = y.balik; ogretici = y.ogretici; seri = y.seri; enSeri = y.enSeri; tasinan = y.tasinan; mahalle = Mathf.Clamp(y.mahalle, 0, MahalleSay - 1); kazanilan = y.kazanilan; puan = y.puan; sandikGun = y.sandikGun; sandikSeri = y.sandikSeri; geceGun = y.geceGun; geceSeri = y.geceSeri; geceEn = y.geceEn; geceToplam = y.geceToplam; muhur = y.muhur; noAds |= y.noAds;
            for (int i = 0; i < YardimciSay; i++) yard[i] = y.yard != null && i < y.yard.Length ? y.yard[i] : 0; for (int i = 0; i < MahalleSay; i++) yapi[i] = y.yapi != null && i < y.yapi.Length ? y.yapi[i] : 0; Save();
        }

        // ---- gunluk ----
        public static int GunNo(System.DateTime d) => (int)(d.Date - new System.DateTime(2024, 1, 1)).TotalDays; public static int Bugun => GunNo(System.DateTime.Now);
        public static bool SandikVar => level >= 4 && sandikGun != Bugun; public static int SandikGunu => sandikGun == Bugun ? Mathf.Max(1, sandikSeri) : sandikGun == Bugun - 1 ? sandikSeri % 7 + 1 : 1;   // 1..7
        public static bool GeceAcik => level >= PVBolumler.GeceBas; public static bool GeceBitti => geceGun == Bugun; public static int GeceSeri => geceGun >= Bugun - 1 ? geceSeri : 0;
        public static int GeceOdul(int seri) => 60 + Mathf.Clamp(seri - 1, 0, 6) * 15;
        public static bool Ogrendi(int bit) => (ogretici & (1 << bit)) != 0; public static void OgrendiYaz(int bit) { ogretici |= 1 << bit; Save(); }

        // yardimcilar: 0 dudük (siradan istedigin vapur), 1 ek iskele, 2 lodos (karistir), 3 balik kovasi (vapuru doldur)
        public static readonly int[] YardimciBolum = { 6, 8, 12, 15 }, YardimciFiyat = { 90, 120, 80, 160 };
        public static int Odul(int zorluk) => zorluk == 0 ? 20 : zorluk == 1 ? 35 : 60;
        public static int YapiFiyat(int m, int i) => 40 + m * 80 + i * (15 + m * 14);
        public const int DevamFiyat = 90;
    }
}
