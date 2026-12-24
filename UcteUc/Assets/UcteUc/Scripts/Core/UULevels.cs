using System.Collections.Generic;
using UnityEngine;

namespace UcteUc
{
    // Bolum tanimi (arayuz tarafinin kullandigi ince sarmal). tier: 0 kolay, 1 orta, 2 zor, 3 cok zor.
    public sealed class LevelDef
    {
        public int number, tier;
        public int carpet;                 // dukkan sirasi (album)
        public int intro = -1;             // tanitilacak yeni mekanik (yok: -1)
        public string tag = "";
        public UULevel level;
    }

    // Bolumler: ilk Count bolum Resources/Levels/levels.json (tools/levels uretir, cozum garantili, bot olcumlu).
    // Sonrasi Usta modu ve gunun bulmacasi: ayni uretecle (UUGen.Cihaz) cihazda, botla secilmis tohumlardan deterministik uretilir.
    public static class UULevels
    {
        public const int ShopSize = 20;           // dukkan basina bolum
        public const int ItemsPerShop = 12;
        public static readonly int[] StopEnd = { 20, 40, 60, 80, 100, 120, 140, 160, 200, 240, 280, 320, 360, 400, 450, 500 };   // dukkan (durak) son bolumleri
        public static readonly string[] Shops = { "cay", "lokum", "nazar", "bakir", "baharat", "cini", "kahve", "hali", "kuyum", "saat", "sahaf", "cicek", "firin", "antika", "oyuncak", "kervan" };   // UUJourney duraklariyla ayni sira

        static UULevel[] all;
        static readonly Dictionary<int, LevelDef> cache = new Dictionary<int, LevelDef>();

        static void EnsureLoaded()
        {
            if (all != null) return;
            var list = new List<UULevel>();
            var ta = Resources.Load<TextAsset>("Levels/levels");
            if (ta != null)
            {
                foreach (var ham in ta.text.Split('{'))
                {
                    string part = ham; List<int> ob = null; int oi = ham.IndexOf("\"o\""); if (oi >= 0) { ob = Sayilar(ham.Substring(oi + 3)); part = ham.Substring(0, oi); }
                    var nums = new List<int>(); int cur = 0; bool has = false, neg = false;
                    foreach (char ch in part)
                    {
                        if (ch >= '0' && ch <= '9') { cur = cur * 10 + (ch - '0'); has = true; }
                        else { if (has) nums.Add(neg ? -cur : cur); cur = 0; has = false; neg = ch == '-'; }
                    }
                    if (has) nums.Add(neg ? -cur : cur);
                    if (nums.Count < 7) continue;
                    var lv = new UULevel { number = nums[0], capacity = nums[1], band = nums[2], tiles = new UUTile[(nums.Count - 3) / 4] };
                    for (int i = 0; i < lv.tiles.Length; i++) lv.tiles[i] = new UUTile(nums[3 + i * 4], nums[4 + i * 4], nums[5 + i * 4], nums[6 + i * 4]);
                    if (ob != null) for (int i = 0; i + 2 < ob.Count; i += 3) { lv.tiles[ob[i]].ob = (byte)ob[i + 1]; lv.tiles[ob[i]].p = (short)ob[i + 2]; }
                    list.Add(lv);
                }
            }
            all = list.ToArray();
        }

        static List<int> Sayilar(string s) { var l = new List<int>(); int cur = 0; bool has = false; foreach (char ch in s) { if (ch >= '0' && ch <= '9') { cur = cur * 10 + (ch - '0'); has = true; } else { if (has) l.Add(cur); cur = 0; has = false; } } if (has) l.Add(cur); return l; }

        public static int Count { get { EnsureLoaded(); return Mathf.Max(1, all.Length); } }
        public static bool IsMaster(int number) => number > Count;

        public static LevelDef Get(int number)
        {
            number = Mathf.Max(1, number);
            if (cache.TryGetValue(number, out var d)) return d;
            EnsureLoaded();
            UULevel lv = number <= all.Length ? Clone(all[number - 1]) : Usta(number);
            lv.number = number;
            d = new LevelDef { number = number, tier = lv.band, level = lv, carpet = ShopOf(number) };
            if (cache.Count > 64) cache.Clear();
            cache[number] = d;
            return d;
        }

        public static LevelDef Meta(int n) => Get(n);

        // gunun bulmacasi: tarihe gore (herkes ayni gun ayni tahtayi oynar)
        public static LevelDef GetDaily(int dateKey)
        {
            var t = Tohum(1); int gun = (int)(new System.DateTime(dateKey / 10000, dateKey / 100 % 100, dateKey % 100) - new System.DateTime(2026, 12, 25)).TotalDays; int i = ((gun % t.Length) + t.Length) % t.Length;
            var lv = UUGen.Cihaz(t[i], GunTakim, 0.8) ?? Clone(all[29]); lv.band = 1;
            return new LevelDef { number = 0, tier = 1, tag = "daily", level = lv };
        }

        // Usta modu (son bolumden sonrasi): son bolumlerin zorluk dalgasi surer. Tohumlar botla secildi, 300 bolumde bir basa doner
        static UULevel Usta(int number)
        {
            var t = Tohum(0); int i = (number - all.Length - 1) % t.Length; var lv = UUGen.Cihaz(t[i], UstaTakim + i % 3, 0.95) ?? Clone(all[all.Length - 1]);
            lv.band = number % 10 == 0 ? 3 : (number - 1) % 6 == 3 || (number - 1) % 6 == 4 ? 2 : 1; return lv;
        }

        // Resources/Levels/tohum.txt: 1. satir Usta (300), 2. satir gunun bulmacasi (400). Uretim: tools/levels "tohum" kipi; asagidaki iki sayi orada da ayni olmali
        public const int UstaTakim = 52, GunTakim = 36;
        static int[][] tohum;
        static int[] Tohum(int k)
        {
            EnsureLoaded();
            if (tohum == null) { var ta = Resources.Load<TextAsset>("Levels/tohum"); var sat = (ta != null ? ta.text : "1 2 3 4 5 6\n7 8 9 10 11 12").Trim().Split('\n'); tohum = new[] { Sayilar(sat[0] + " ").ToArray(), Sayilar(sat[1] + " ").ToArray() }; }
            return tohum[k];
        }

        static UULevel Clone(UULevel s) => new UULevel { number = s.number, capacity = s.capacity, band = s.band, tiles = (UUTile[])s.tiles.Clone() };

        public static bool IsDaily(LevelDef d) => d != null && d.tag == "daily";

        public static string Title(LevelDef d, int number)
        {
            if (IsDaily(d)) return UULoc.T("daily.title");
            return IsMaster(number) ? UULoc.F("master", number - Count) : UULoc.F("level", number);
        }

        public static bool IsHard(LevelDef d) => d != null && !IsDaily(d) && d.tier >= 2;
        public static bool IsVeryHard(LevelDef d) => d != null && !IsDaily(d) && d.tier >= 3;
        public static int TierOf(LevelDef d) => d == null || IsDaily(d) ? 0 : d.tier >= 3 ? 2 : d.tier >= 2 ? 1 : 0;

        // (eski imza) frac: UUBoard.WaterFrac = yildiz/3
        public static int StarsFor(float frac, bool assisted)
        {
            int s = Mathf.Clamp(Mathf.RoundToInt(frac * 3f), 1, 3);
            return assisted ? Mathf.Min(s, 2) : s;
        }

        // ---- dukkan ve esya gorselleri ----
        // 16 dukkan, her birinin 12 kendi esyasi; bolumde once o dukkanin esyalari, sonra daha once gezilen dukkanlardan karisim
        public static int ShopOf(int number)
        {
            if (number > Count && Count > 0) return (number - Count - 1) / ShopSize % Shops.Length;   // Usta modu: 20 bolumde bir baska dukkan
            for (int i = 0; i < StopEnd.Length; i++) if (number <= StopEnd[i]) return Mathf.Min(i, Shops.Length - 1); return Shops.Length - 1;
        }
        public static string ItemName(int shop, int index) => "es_" + Shops[shop] + "_" + index.ToString("00");

        // baska dukkanlarin esyalariyla karisinca benzesenler (ikinci kara kedi, mavi-beyaz cini kaplar): yalniz kendi dukkaninda cikar
        static readonly HashSet<string> NoMix = new HashSet<string> { "cini10", "baharat11", "kahve11", "bakir8", "lokum8", "cay11", "kahve10", "saat0", "saat5", "sahaf10", "kuyum6", "kervan10" };

        // Bolumdeki tur numaralarini esya gorsellerine esler: once o dukkanin 12 esyasi, sonra onceki dukkanlardan.
        public static string[] ItemsFor(int number, int kinds)
        {
            int shop = number <= 0 ? Shops.Length - 1 : ShopOf(number);
            var rng = new System.Random(number * 131 + 7);
            var pool = new List<string>();
            var own = new List<string>();
            for (int i = 0; i < ItemsPerShop; i++) own.Add(ItemName(shop, i));
            Shuffle(own, rng); pool.AddRange(own);
            var older = new List<string>();
            for (int s = 0; s < Shops.Length; s++) if (s != shop && (s < shop || number <= 0 || number > Count)) for (int i = 0; i < ItemsPerShop; i++) if (!NoMix.Contains(Shops[s] + i)) older.Add(ItemName(s, i));
            if (older.Count == 0) for (int i = 0; i < ItemsPerShop; i++) older.Add(ItemName((shop + 1) % Shops.Length, i));   // ilk dukkanda 12'den fazla tur gerekirse
            Shuffle(older, rng); pool.AddRange(older);
            var res = new string[kinds];
            for (int k = 0; k < kinds; k++) res[k] = pool[k % pool.Count];
            if (number <= 0 || number > 10) UUHafta.Kat(res, NoMix, rng);
            return res;
        }

        static void Shuffle(List<string> l, System.Random rng)
        {
            for (int i = l.Count - 1; i > 0; i--) { int j = rng.Next(i + 1); var t = l[i]; l[i] = l[j]; l[j] = t; }
        }
    }
    // (gecis donemi) eski panellerin bekledigi adlar; engeller eklenince gercek mekanik tanitimlarina donusecek
    public static class Mech
    {
        public const int Dust = 1, Mud = 2, Coffee = 3, Hair = 4, Gum = 5, Stubborn = 6, Stone = 7, Item = 8, Mold = 9, Knot = 10, Paint = 11, Tear = 12;
        public static int UnlockedCount(int level) => 1;
    }

    // album: dukkan basina bir kart (kapak gorseli = dukkanin ilk esyasi)
    public static class UUCarpetArt
    {
        public static readonly string[] Names = UULevels.Shops;
        public static int Count => Names.Length;
        public static string Name(int i) => UULevels.ItemName(Mathf.Clamp(i, 0, Names.Length - 1), 0);
    }
}
