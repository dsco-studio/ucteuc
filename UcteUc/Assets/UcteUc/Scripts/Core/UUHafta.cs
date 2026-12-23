using System;
using System.Collections.Generic;
using UnityEngine;

namespace UcteUc
{
    // Haftanin Dukkani: her hafta (pazartesi baslar) carsinin bir dukkani one cikar. O dukkanin esyalari bolumlerde daha sik gorunur;
    // onlardan yapilan her uclu pazar tezgahini doldurur. 15, 40 ve 80 ucluda odul. Reklamla 10 uclu iki kat sayilir.
    public static class UUHafta
    {
        const string P = "uu1_hf"; public const int AcilisBolum = 10, IkiAdet = 10;
        public static readonly int[] Esik = { 15, 40, 80 }, Akce = { 60, 120, 260 };
        static int hafta = -1, say, alinan, iki;
        static int HaftaNo(DateTime d) => (int)((d.Date - new DateTime(2024, 1, 1)).TotalDays / 7.0);
        public static int KalanGun { get { int g = ((int)DateTime.Now.DayOfWeek + 6) % 7; return 7 - g; } }
        static void Oku()
        {
            int k = HaftaNo(DateTime.Now); if (hafta == k) return;
            if (hafta < 0) { hafta = PlayerPrefs.GetInt(P + "K", -1); say = PlayerPrefs.GetInt(P + "S", 0); alinan = PlayerPrefs.GetInt(P + "A", 0); iki = PlayerPrefs.GetInt(P + "I", 0); }
            if (hafta != k) { hafta = k; say = alinan = iki = 0; Yaz(); }
        }
        static void Yaz() { PlayerPrefs.SetInt(P + "K", hafta); PlayerPrefs.SetInt(P + "S", say); PlayerPrefs.SetInt(P + "A", alinan); PlayerPrefs.SetInt(P + "I", iki); PlayerPrefs.Save(); }
        public static bool Acik => UUSave.level >= AcilisBolum;
        public static int Dukkan { get { Oku(); return (hafta * 5 + 2) % UULevels.Shops.Length; } }
        public static int Say { get { Oku(); return Mathf.Min(say, Esik[2]); } }
        public static int Iki { get { Oku(); return iki; } }
        public static bool Alindi(int i) { Oku(); return (alinan & (1 << i)) != 0; }
        public static bool Hazir(int i) => Say >= Esik[i] && !Alindi(i);
        public static bool OdulVar { get { if (!Acik) return false; for (int i = 0; i < 3; i++) if (Hazir(i)) return true; return false; } }
        public static bool Bitti => Say >= Esik[2];

        // tahtada bir uclu eslesti; yeni bir odul acildiysa true
        public static bool OnMatch(string item)
        {
            if (!Acik || string.IsNullOrEmpty(item) || !item.StartsWith("es_" + UULevels.Shops[Dukkan] + "_")) return false;
            int once = Say; say = Mathf.Min(Esik[2], say + (iki > 0 ? 2 : 1)); if (iki > 0) iki--; Yaz(); foreach (int e in Esik) if (once < e && say >= e) return true; return false;
        }
        public static int Al(int i)
        {
            if (!Hazir(i)) return 0; alinan |= 1 << i; Yaz(); UUSave.coins += Akce[i]; if (i == 2) { UUSave.bMagnet++; UUSave.bStrainer++; } UUSave.Save(); UUOlay.Gonder("weekly_claim", "step", i + 1); return Akce[i];
        }
        public static void IkiKat() { Oku(); iki += IkiAdet; Yaz(); }

        // bolumun tur listesinin bir bolumunu haftanin dukkanindan secer (kendi esyalariyla ayni karisim kurali)
        public static void Kat(string[] res, HashSet<string> karismaz, System.Random rng)
        {
            if (!Acik) return; int d = Dukkan; string on = "es_" + UULevels.Shops[d] + "_"; var var = new HashSet<string>(res); int kac = 0; foreach (var r in res) if (r.StartsWith(on)) kac++;
            int hedef = Mathf.Max(2, Mathf.RoundToInt(res.Length * 0.3f)); var aday = new List<string>(); for (int i = 0; i < UULevels.ItemsPerShop; i++) { string a = UULevels.ItemName(d, i); if (!var.Contains(a) && !karismaz.Contains(UULevels.Shops[d] + i)) aday.Add(a); }
            for (int k = res.Length - 1; k >= 0 && kac < hedef && aday.Count > 0; k--) { if (res[k].StartsWith(on)) continue; int j = rng.Next(aday.Count); res[k] = aday[j]; aday.RemoveAt(j); kac++; }
        }
        public static void DebugSet(int s) { Oku(); say = s; alinan = s >= 40 ? 1 : 0; iki = 0; Yaz(); }
        public static void Reset() { foreach (var k in new[] { "K", "S", "A", "I" }) PlayerPrefs.DeleteKey(P + k); hafta = -1; }
    }
}
