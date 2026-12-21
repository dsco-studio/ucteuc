using UnityEngine;

namespace UcteUc
{
    // Ucte Uc siparisleri (20 Ara 2026, Cay'in sehir yolculugunun yerine): 8 musteri x 60 bolum. Bir musterinin son
    // bolumu bitince siparis teslim edilir; odul (jeton + her guclendiriciden 1) bir kez verilir. Her 10 bolumde kucuk kese.
    // Gorseller: Resources/Art/cust_1..8 (musteri portreleri). Sinif adi eski kayitlarla uyum icin UUJourney kaldi.
    public static class UUJourney
    {
        public const int StopBonus = 300, PurseEvery = 10, PurseCoins = 60;
        public static int[] StopEnd => UULevels.StopEnd;
        public static int Count => StopEnd.Length;

        // musteri adi
        static readonly string[][] names =
        {
            new[] { "Çay Ocağı", "Tea House", "Teestube", "Çayxana" },
            new[] { "Lokumcu", "Sweet Shop", "Süßwarenladen", "Şirniyyat dükanı" },
            new[] { "Nazarcı", "Charm Shop", "Glücksbringer-Laden", "Gözmuncuğu dükanı" },
            new[] { "Bakırcılar", "Coppersmiths", "Kupferschmiede", "Misgərlər" },
            new[] { "Baharatçı", "Spice Shop", "Gewürzladen", "Ədviyyat dükanı" },
            new[] { "Çinici", "Tile Shop", "Keramikladen", "Kaşı dükanı" },
            new[] { "Kahveci", "Coffee House", "Kaffeehaus", "Qəhvəxana" },
            new[] { "Halıcı", "Carpet Shop", "Teppichladen", "Xalça dükanı" },
        };

        // dukkanin kisa tanitimi
        static readonly string[][] orders =
        {
            new[] { "Tavşankanı çay, sıcak simit", "Fresh tea and warm simit", "Frischer Tee und warmer Simit", "Təzə çay, isti simit" },
            new[] { "Lokum, akide, baklava", "Delight, candy, baklava", "Lokum, Bonbons, Baklava", "Lokum, konfet, paxlava" },
            new[] { "Nazar boncukları ve tılsımlar", "Evil eye beads and charms", "Nazar-Perlen und Talismane", "Gözmuncuqları və tilsimlər" },
            new[] { "Cezveler, ibrikler, tepsiler", "Coffee pots, ewers, trays", "Kännchen, Krüge, Tabletts", "Cəzvələr, ibriqlər, məcməyilər" },
            new[] { "Mis kokulu baharatlar", "Fragrant spices", "Duftende Gewürze", "Ətirli ədviyyatlar" },
            new[] { "İznik çinileri ve seramikler", "Iznik tiles and ceramics", "Iznik-Fliesen und Keramik", "İznik kaşıları və keramika" },
            new[] { "Köpüklü kahve, tavla sesi", "Foamy coffee, backgammon", "Schaumiger Kaffee, Backgammon", "Köpüklü qəhvə, nərd səsi" },
            new[] { "Kilimler, yünler, yastıklar", "Kilims, wool and cushions", "Kelims, Wolle und Kissen", "Kilimlər, yunlar, yastıqlar" },
        };

        // musterinin hikayesi (siparis defteri ve teslim kartinda)
        static readonly string[][] facts =
        {
            new[] { "Çarşının günü burada başlar: demli çay, taze simit ve esnafın ilk sohbeti.", "The bazaar's day starts here: strong tea, fresh simit and the first chat of the morning.", "Hier beginnt der Basartag: starker Tee, frischer Simit und der erste Plausch.", "Bazarın günü burada başlayır: dəmli çay, təzə simit və ilk söhbət." },
            new[] { "Vitrin rengârenk: lokum, akide şekeri, pişmaniye. Tadına bakmadan geçilmez.", "A window full of colour: delight, candy and floss halva. No one walks past without a taste.", "Ein buntes Schaufenster: Lokum, Bonbons und Zuckerwatte. Niemand geht ohne Kostprobe vorbei.", "Vitrin rəngarəngdir: lokum, konfet, peşmək. Dadına baxmadan keçmək olmaz." },
            new[] { "Mavi boncuklar kem gözleri uzak tutar. Her dükkânın kapısında bir tane asılıdır.", "Blue beads keep the evil eye away. One hangs at every shop door.", "Blaue Perlen halten den bösen Blick fern. An jeder Ladentür hängt eine.", "Mavi muncuqlar bəd nəzəri uzaq tutur. Hər dükanın qapısında biri asılıb." },
            new[] { "Çekiç sesleri hiç susmaz. Cezveler, ibrikler ve tepsiler elde dövülür.", "The hammers never stop. Coffee pots, ewers and trays are beaten by hand.", "Die Hämmer schweigen nie. Kännchen, Krüge und Tabletts werden von Hand getrieben.", "Çəkic səsləri heç susmur. Cəzvələr, ibriqlər və məcməyilər əldə döyülür." },
            new[] { "Tarçın, sumak, pul biber… Kokusu sokağın başından duyulur.", "Cinnamon, sumac, chili flakes… You can smell it from the end of the lane.", "Zimt, Sumach, Chiliflocken… Man riecht es schon am Anfang der Gasse.", "Darçın, sumaq, pul bibər… Qoxusu küçənin başından duyulur." },
            new[] { "Her çini fırça fırça boyanır. Laleler ve karanfiller yüzyıllardır aynı.", "Every tile is painted stroke by stroke. Tulips and carnations, unchanged for centuries.", "Jede Fliese wird Strich für Strich bemalt. Tulpen und Nelken, seit Jahrhunderten gleich.", "Hər kaşı fırça-fırça boyanır. Lalələr və qərənfillər əsrlərdir eynidir." },
            new[] { "Kahve közde pişer, tavla şakırdar. Bir fincanın kırk yıl hatırı vardır.", "Coffee simmers on embers and dice rattle. One cup is remembered for forty years.", "Der Kaffee köchelt auf der Glut, die Würfel klappern. Eine Tasse bleibt vierzig Jahre in Erinnerung.", "Qəhvə közdə bişir, nərd şaqqıldayır. Bir fincanın qırx il xatiri var." },
            new[] { "Çarşının en renkli köşesi: kilimler, yün yumakları ve ilmek ilmek emek.", "The most colourful corner of the bazaar: kilims, balls of wool and knot after knot of work.", "Die bunteste Ecke des Basars: Kelims, Wollknäuel und Knoten für Knoten Arbeit.", "Bazarın ən rəngli guşəsi: kilimlər, yun yumaqları və ilmə-ilmə zəhmət." },
        };

        static string Pick(string[] a) { int i = UULoc.Idx; return i < a.Length ? a[i] : a[1]; }

        public static string Name(int stop) => Pick(names[Mathf.Clamp(stop, 0, Count - 1)]);
        public static string Fact(int stop) => Pick(facts[Mathf.Clamp(stop, 0, Count - 1)]);
        // "-e/-a" hal eki (TR: Samsun'a, Rize'ye; AZ: Samsuna, Rizeyə); diger dillerde ad aynen
        public static string NameTo(int stop)
        {
            string n = Name(stop);
            if (!UULoc.Turkic || string.IsNullOrEmpty(n)) return n;
            const string vowels = "aıouAIOUeiöüEİÖÜəƏ";
            char last = '\0';
            for (int i = n.Length - 1; i >= 0; i--) if (vowels.IndexOf(n[i]) >= 0) { last = n[i]; break; }
            bool back = "aıouAIOU".IndexOf(last) >= 0;
            bool endsVowel = vowels.IndexOf(n[n.Length - 1]) >= 0;
            if (UULoc.Idx == 0) return n + "'" + (endsVowel ? "y" : "") + (back ? "a" : "e");
            return n + (endsVowel ? "y" : "") + (back ? "a" : "ə");
        }

        public static string Image(int stop) => UULevels.ItemName(Mathf.Clamp(stop, 0, Count - 1), 0);   // dukkanin simge esyasi
        public static string Order(int stop) => Pick(orders[Mathf.Clamp(stop, 0, Count - 1)]);

        public static int StartOf(int stop) => stop <= 0 ? 1 : StopEnd[stop - 1] + 1;
        public static int EndOf(int stop) => StopEnd[Mathf.Clamp(stop, 0, Count - 1)];

        // bolum hangi durakta (Usta modu dahil son duraga sayilir)
        public static int StopOf(int level)
        {
            for (int i = 0; i < Count; i++) if (level <= StopEnd[i]) return i;
            return Count - 1;
        }

        public static int CurrentStop => StopOf(Mathf.Max(1, UUSave.level));
        public static int CompletedLevels => Mathf.Max(0, UUSave.level - 1);

        // duraktaki ilerleme 0..1
        public static float Progress(int stop)
        {
            int a = StartOf(stop), b = EndOf(stop);
            return Mathf.Clamp01((CompletedLevels - a + 1) / (float)(b - a + 1));
        }

        public static bool Reached(int stop) => CompletedLevels >= EndOf(stop);
        public static bool Unlocked(int stop) => stop == 0 || Reached(stop - 1);
        public static bool Rewarded(int stop) => (UUSave.journey & (1 << stop)) != 0;

        // bolum kazanildiktan sonra cagrilir: odulu verilmemis, ulasilmis ilk durak (yoksa -1). Odulu kaydeder.
        public static int ClaimReached()
        {
            for (int i = 0; i < Count; i++)
            {
                if (!Reached(i) || Rewarded(i)) continue;
                UUSave.journey |= 1 << i;
                UUSave.coins += StopBonus;
                UUSave.bWide++; UUSave.bBomb++; UUSave.bWater++; UUSave.bMagnet++;
                UUSave.Save();
                return i;
            }
            return -1;
        }
    }
}
