using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Vizir
{
    // Kayit (PlayerPrefs, onek vz1_). Bolum ilerlemesi ve yildizlar her kelime dili icin ayridir.
    public static class VZSave
    {
        const string P = "vz1_";
        public static bool Loaded;
        public static int bal, interCount, ogretici, kavanoz, kavanozSira, sonsuzRekor, sonsuzOyun, toplamKelime;
        public static bool music = true, sfx = true, haptics = true, reduceMotion, noAds, remind, inceleSoruldu, buyuk; public static int puan;
        // gunluk: mektup (gunun kelimesi + seri), sabah ciyi, kovan koyu, nisanlar
        public static int mkGun, mkSeri, mkEn, mkToplam, mkGizli, ciyGun, ciySeri, ciyToplam, nisan; public static readonly int[] ev = new int[15];
        public static string lang = "tr", enUzun = "";
        static readonly int[] guc = new int[3];               // 0 ipucu, 1 joker, 2 kanat
        static readonly Dictionary<string, int> seviye = new Dictionary<string, int>();
        static readonly Dictionary<string, StringBuilder> yildiz = new Dictionary<string, StringBuilder>();
        static readonly Dictionary<string, HashSet<string>> kelime = new Dictionary<string, HashSet<string>>();
        static readonly Dictionary<string, string> harfOdul = new Dictionary<string, string>();   // her harf icin alinan odul basamagi

        public static int level { get => seviye.TryGetValue(lang, out var v) ? v : 1; set => seviye[lang] = value; }
        public static int Guc(int i, int ekle = 0) { guc[i] = Mathf.Max(0, guc[i] + ekle); return guc[i]; }

        public static int Yildiz(int n) { var s = Y(); return n >= 1 && n <= s.Length ? s[n - 1] - '0' : 0; }
        public static void YildizYaz(int n, int y) { var s = Y(); while (s.Length < n) s.Append('0'); if (s[n - 1] - '0' < y) s[n - 1] = (char)('0' + y); }
        public static int ToplamYildiz() { int t = 0; var s = Y(); for (int i = 0; i < s.Length; i++) t += s[i] - '0'; return t; }
        static StringBuilder Y() { if (!yildiz.TryGetValue(lang, out var s)) yildiz[lang] = s = new StringBuilder(PlayerPrefs.GetString(P + "yildiz_" + lang, "")); return s; }

        // Harf Petegi: bulunan farkli kelimeler
        public static HashSet<string> Kelimeler()
        {
            if (!kelime.TryGetValue(lang, out var h))
            {
                kelime[lang] = h = new HashSet<string>(StringComparer.Ordinal);
                foreach (var w in PlayerPrefs.GetString(P + "kelime_" + lang, "").Split(' ')) if (w.Length > 0) h.Add(w);
            }
            return h;
        }
        public static int HarfOdul(char c) { string s = O(); int i = VZDil.Harfler.IndexOf(c); return i >= 0 && i < s.Length ? s[i] - '0' : 0; }
        public static void HarfOdulYaz(char c, int v) { var s = new StringBuilder(O()); int i = VZDil.Harfler.IndexOf(c); if (i < 0) return; while (s.Length <= i) s.Append('0'); s[i] = (char)('0' + v); harfOdul[lang] = s.ToString(); }
        static string O() { if (!harfOdul.TryGetValue(lang, out var s)) harfOdul[lang] = s = PlayerPrefs.GetString(P + "harf_" + lang, ""); return s; }

        public static void Load()
        {
            Loaded = true;
            bal = PlayerPrefs.GetInt(P + "bal", 150);
            interCount = PlayerPrefs.GetInt(P + "inter", 0); ogretici = PlayerPrefs.GetInt(P + "ogretici", 0);
            kavanoz = PlayerPrefs.GetInt(P + "kavanoz", 0); kavanozSira = PlayerPrefs.GetInt(P + "kavanozSira", 0);
            sonsuzRekor = PlayerPrefs.GetInt(P + "sonsuz", 0); sonsuzOyun = PlayerPrefs.GetInt(P + "sonsuzOyun", 0); toplamKelime = PlayerPrefs.GetInt(P + "toplamKelime", 0);
            music = PlayerPrefs.GetInt(P + "muzik", 1) == 1; sfx = PlayerPrefs.GetInt(P + "ses", 1) == 1; haptics = PlayerPrefs.GetInt(P + "titresim", 1) == 1;
            reduceMotion = PlayerPrefs.GetInt(P + "azHareket", VZPlatform.SystemReduceMotion() ? 1 : 0) == 1; noAds = PlayerPrefs.GetInt(P + "noads", 0) == 1;
            remind = PlayerPrefs.GetInt(P + "hatirlat", 0) == 1; inceleSoruldu = PlayerPrefs.GetInt(P + "incele", 0) == 1; puan = PlayerPrefs.GetInt(P + "puan", 0);
            enUzun = PlayerPrefs.GetString(P + "enUzun", ""); buyuk = PlayerPrefs.GetInt(P + "buyuk", 0) == 1;
            mkGun = PlayerPrefs.GetInt(P + "mkGun", 0); mkSeri = PlayerPrefs.GetInt(P + "mkSeri", 0); mkEn = PlayerPrefs.GetInt(P + "mkEn", 0); mkToplam = PlayerPrefs.GetInt(P + "mkToplam", 0); mkGizli = PlayerPrefs.GetInt(P + "mkGizli", 0); ciyGun = PlayerPrefs.GetInt(P + "ciyGun", 0); ciySeri = PlayerPrefs.GetInt(P + "ciySeri", 0); ciyToplam = PlayerPrefs.GetInt(P + "ciyToplam", 0); nisan = PlayerPrefs.GetInt(P + "nisan", 0);
            var evS = PlayerPrefs.GetString(P + "ev", ""); for (int i = 0; i < ev.Length; i++) ev[i] = i < evS.Length ? evS[i] - '0' : 0;
            lang = PlayerPrefs.GetString(P + "dil", ""); if (Array.IndexOf(VZLoc.Langs, lang) < 0) { var sd = Application.systemLanguage; lang = sd == SystemLanguage.Turkish ? "tr" : sd == SystemLanguage.German ? "de" : sd == SystemLanguage.Spanish ? "es" : "en"; if (Array.IndexOf(VZLoc.Langs, lang) < 0) lang = "en"; }
            VZDil.Kod = lang;
            guc[0] = PlayerPrefs.GetInt(P + "g0", 3); guc[1] = PlayerPrefs.GetInt(P + "g1", 1); guc[2] = PlayerPrefs.GetInt(P + "g2", 1);
            foreach (var l in VZLoc.Langs) seviye[l] = PlayerPrefs.GetInt(P + "bolum_" + l, 1);
            BulutAl();
        }

        public static void Save()
        {
            if (!Loaded) return;
            void I(string k, int v) => PlayerPrefs.SetInt(P + k, v);
            I("bal", bal); I("inter", interCount); I("ogretici", ogretici); I("kavanoz", kavanoz); I("kavanozSira", kavanozSira); I("sonsuz", sonsuzRekor); I("sonsuzOyun", sonsuzOyun); I("toplamKelime", toplamKelime);
            I("muzik", music ? 1 : 0); I("ses", sfx ? 1 : 0); I("titresim", haptics ? 1 : 0); I("azHareket", reduceMotion ? 1 : 0); I("noads", noAds ? 1 : 0); I("hatirlat", remind ? 1 : 0); I("incele", inceleSoruldu ? 1 : 0); I("puan", puan);
            I("g0", guc[0]); I("g1", guc[1]); I("g2", guc[2]); I("buyuk", buyuk ? 1 : 0); I("mkGun", mkGun); I("mkSeri", mkSeri); I("mkEn", mkEn); I("mkToplam", mkToplam); I("mkGizli", mkGizli); I("ciyGun", ciyGun); I("ciySeri", ciySeri); I("ciyToplam", ciyToplam); I("nisan", nisan); PlayerPrefs.SetString(P + "ev", string.Concat(ev));
            PlayerPrefs.SetString(P + "dil", lang); PlayerPrefs.SetString(P + "enUzun", enUzun);
            foreach (var kv in seviye) I("bolum_" + kv.Key, kv.Value);
            foreach (var kv in yildiz) PlayerPrefs.SetString(P + "yildiz_" + kv.Key, kv.Value.ToString());
            foreach (var kv in harfOdul) PlayerPrefs.SetString(P + "harf_" + kv.Key, kv.Value);
            foreach (var kv in kelime) PlayerPrefs.SetString(P + "kelime_" + kv.Key, string.Join(" ", kv.Value));
            PlayerPrefs.Save();
        }
        // ---- gunluk ----
        public static int GunNo(DateTime d) => (int)(d.Date - new DateTime(2026, 1, 1)).TotalDays + 1; public static int Bugun => GunNo(DateTime.Now);
        public const int MektupBolum = 8, CiyBolum = 4, KoyBolum = 5;
        public static bool MektupAcik => EnBolum >= MektupBolum; public static bool MektupBitti => mkGun == Bugun; public static int MektupSeri => mkGun >= Bugun - 1 ? mkSeri : 0;
        public static bool CiyVar => EnBolum >= CiyBolum && ciyGun != Bugun; public static int CiyGunu => ciyGun == Bugun ? Mathf.Max(1, ciySeri) : ciyGun == Bugun - 1 ? ciySeri % 5 + 1 : 1;   // 1..5
        public static int EnBolum { get { int m = 1; foreach (var v in seviye.Values) if (v > m) m = v; return m; } }
        public static int EvSayisi { get { int t = 0; foreach (int v in ev) if (v > 0) t++; return t; } }
        public static int UcYildizli() { int t = 0; var s = Y(); for (int i = 0; i < s.Length; i++) if (s[i] == '3') t++; return t; }

        // ---- iCloud yedegi: ilerleme tek JSON (butun diller); acilista buluttaki daha ilerideyse o alinir ----
        [Serializable] class Dil { public string l, yildiz, harf, kelime; public int bolum; }
        [Serializable] class Yedek { public int bal, ogretici, kavanoz, kavanozSira, sonsuzRekor, sonsuzOyun, toplamKelime, puan, mkGun, mkSeri, mkEn, mkToplam, mkGizli, ciyGun, ciySeri, ciyToplam, nisan; public int[] guc, ev; public string enUzun; public bool noAds; public Dil[] dil; }
        static Yedek Ver()
        {
            var y = new Yedek { bal = bal, ogretici = ogretici, kavanoz = kavanoz, kavanozSira = kavanozSira, sonsuzRekor = sonsuzRekor, sonsuzOyun = sonsuzOyun, toplamKelime = toplamKelime, puan = puan, mkGun = mkGun, mkSeri = mkSeri, mkEn = mkEn, mkToplam = mkToplam, mkGizli = mkGizli, ciyGun = ciyGun, ciySeri = ciySeri, ciyToplam = ciyToplam, nisan = nisan, guc = (int[])guc.Clone(), ev = (int[])ev.Clone(), enUzun = enUzun, noAds = noAds, dil = new Dil[VZLoc.Langs.Length] };
            string eski = lang; for (int i = 0; i < VZLoc.Langs.Length; i++) { lang = VZLoc.Langs[i]; y.dil[i] = new Dil { l = lang, bolum = level, yildiz = Y().ToString(), harf = O(), kelime = string.Join(" ", Kelimeler()) }; } lang = eski; return y;
        }
        static long Ilerleme(Yedek y) { long t = y.mkToplam * 10L + y.ciyToplam; if (y.dil != null) foreach (var d in y.dil) t += d.bolum * 1000L; if (y.ev != null) foreach (int v in y.ev) t += v * 100L; return t; }
        public static void PushCloud() { if (Loaded && !VZDebugTour.Wanted && !VZDebugTour.VideoMode && !VZDebugTour.BotWanted) VZCloud.Push(JsonUtility.ToJson(Ver())); }
        static void BulutAl()
        {
            string j = VZCloud.Pull(); if (string.IsNullOrEmpty(j)) return; Yedek y; try { y = JsonUtility.FromJson<Yedek>(j); } catch (Exception) { return; }
            if (y == null || y.dil == null || Ilerleme(y) <= Ilerleme(Ver())) return;
            bal = y.bal; ogretici = y.ogretici; kavanoz = y.kavanoz; kavanozSira = y.kavanozSira; sonsuzRekor = y.sonsuzRekor; sonsuzOyun = y.sonsuzOyun; toplamKelime = y.toplamKelime; puan = y.puan; mkGun = y.mkGun; mkSeri = y.mkSeri; mkEn = y.mkEn; mkToplam = y.mkToplam; mkGizli = y.mkGizli; ciyGun = y.ciyGun; ciySeri = y.ciySeri; ciyToplam = y.ciyToplam; nisan = y.nisan; enUzun = y.enUzun ?? ""; noAds |= y.noAds;
            for (int i = 0; i < guc.Length; i++) if (y.guc != null && i < y.guc.Length) guc[i] = y.guc[i]; for (int i = 0; i < ev.Length; i++) if (y.ev != null && i < y.ev.Length) ev[i] = y.ev[i];
            foreach (var d in y.dil) { if (d == null || Array.IndexOf(VZLoc.Langs, d.l) < 0) continue; seviye[d.l] = Mathf.Max(1, d.bolum); yildiz[d.l] = new StringBuilder(d.yildiz ?? ""); harfOdul[d.l] = d.harf ?? ""; var h = new HashSet<string>(StringComparer.Ordinal); foreach (var w in (d.kelime ?? "").Split(' ')) if (w.Length > 0) h.Add(w); kelime[d.l] = h; }
            Save();
        }
        public static bool Ogrendi(int bit) => (ogretici & (1 << bit)) != 0;
        public static void OgrendiYaz(int bit) { ogretici |= 1 << bit; Save(); }

        // Bal Kavanozu: kullanilan her harf kavanozu doldurur
        public static int KavanozHedef => Mathf.Min(320, 80 + kavanozSira * 20);
        public static int KavanozOdul => Mathf.Min(150, 50 + kavanozSira * 10);
    }
}
