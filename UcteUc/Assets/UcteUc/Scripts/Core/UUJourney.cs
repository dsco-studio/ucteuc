using UnityEngine;

namespace UcteUc
{
    // Carsinin dukkanlari: 16 durak (ilk 8: 20'ser bolum, son 8: 40-50 bolum). Bir musterinin son
    // bolumu bitince siparis teslim edilir; odul (jeton + her guclendiriciden 1) bir kez verilir. Her 10 bolumde kucuk kese.
    // Gorseller: Resources/Art/cust_1..8 (musteri portreleri). Sinif adi eski kayitlarla uyum icin UUJourney kaldi.
    public static class UUJourney
    {
        public const int StopBonus = 300, PurseEvery = 10, PurseCoins = 50;
        public static int[] StopEnd => UULevels.StopEnd;
        public static int Count => StopEnd.Length;

        // musteri adi
        static readonly string[][] names =
        {
            new[] { "Çay Ocağı", "Tea House", "Teestube", "Çayxana", "Casa de té", "Maison de thé", "Casa del tè", "Casa de chá" },
            new[] { "Lokumcu", "Sweet Shop", "Süßwarenladen", "Şirniyyat dükanı", "Dulcería", "Confiserie", "Dolciumi", "Doceria" },
            new[] { "Nazarcı", "Charm Shop", "Glücksbringer-Laden", "Gözmuncuğu dükanı", "Tienda de amuletos", "Porte-bonheur", "Amuleti", "Amuletos" },
            new[] { "Bakırcılar", "Coppersmiths", "Kupferschmiede", "Misgərlər", "Caldereros", "Dinandiers", "Ramai", "Caldeireiros" },
            new[] { "Baharatçı", "Spice Shop", "Gewürzladen", "Ədviyyat dükanı", "Especiero", "Épicier", "Spezie", "Especiarias" },
            new[] { "Çinici", "Tile Shop", "Keramikladen", "Kaşı dükanı", "Azulejería", "Céramiste", "Ceramiche", "Azulejaria" },
            new[] { "Kahveci", "Coffee House", "Kaffeehaus", "Qəhvəxana", "Cafetería", "Café", "Caffè", "Cafeteria" },
            new[] { "Halıcı", "Carpet Shop", "Teppichladen", "Xalça dükanı", "Alfombras", "Tapis", "Tappeti", "Tapeçaria" },
            new[] { "Kuyumcu", "Jeweller", "Juwelier", "Zərgər", "Joyería", "Bijouterie", "Gioielliere", "Joalheria" },
            new[] { "Saatçi", "Clockmaker", "Uhrmacher", "Saatsaz", "Relojería", "Horloger", "Orologiaio", "Relojoaria" },
            new[] { "Sahaf", "Bookseller", "Buchhändler", "Kitabçı", "Librería", "Librairie", "Libreria", "Livraria" },
            new[] { "Çiçekçi", "Florist", "Blumenladen", "Gülçü", "Floristería", "Fleuriste", "Fioraio", "Floricultura" },
            new[] { "Fırın", "Bakery", "Bäckerei", "Çörəkxana", "Panadería", "Boulangerie", "Panetteria", "Padaria" },
            new[] { "Antikacı", "Antique Shop", "Antiquitäten", "Antikvar", "Anticuario", "Antiquaire", "Antiquario", "Antiquário" },
            new[] { "Oyuncakçı", "Toy Maker", "Spielzeugladen", "Oyuncaqçı", "Juguetería", "Jouets", "Giocattolaio", "Brinquedos" },
            new[] { "Kervansaray", "Caravanserai", "Karawanserei", "Karvansara", "Caravasar", "Caravansérail", "Caravanserraglio", "Caravançarai" },
        };

        // dukkanin kisa tanitimi
        static readonly string[][] orders =
        {
            new[] { "Tavşankanı çay, sıcak simit", "Fresh tea and warm simit", "Frischer Tee und warmer Simit", "Təzə çay, isti simit", "Té recién hecho y simit caliente", "Thé frais et simit chaud", "Tè fresco e simit caldo", "Chá fresco e simit quente" },
            new[] { "Lokum, akide, baklava", "Delight, candy, baklava", "Lokum, Bonbons, Baklava", "Lokum, konfet, paxlava", "Lokum, caramelos, baklava", "Loukoum, bonbons, baklava", "Lokum, caramelle, baklava", "Lokum, balas, baklava" },
            new[] { "Nazar boncukları ve tılsımlar", "Evil eye beads and charms", "Nazar-Perlen und Talismane", "Gözmuncuqları və tilsimlər", "Cuentas de la suerte y talismanes", "Perles porte-bonheur et talismans", "Perline portafortuna e talismani", "Contas da sorte e talismãs" },
            new[] { "Cezveler, ibrikler, tepsiler", "Coffee pots, ewers, trays", "Kännchen, Krüge, Tabletts", "Cəzvələr, ibriqlər, məcməyilər", "Cafeteras, jarras, bandejas", "Cafetières, aiguières, plateaux", "Cezve, brocche, vassoi", "Cafeteiras, jarros, bandejas" },
            new[] { "Mis kokulu baharatlar", "Fragrant spices", "Duftende Gewürze", "Ətirli ədviyyatlar", "Especias aromáticas", "Épices parfumées", "Spezie profumate", "Especiarias perfumadas" },
            new[] { "İznik çinileri ve seramikler", "Iznik tiles and ceramics", "Iznik-Fliesen und Keramik", "İznik kaşıları və keramika", "Azulejos de İznik y cerámica", "Carreaux d'İznik et céramiques", "Piastrelle di İznik e ceramiche", "Azulejos de İznik e cerâmicas" },
            new[] { "Köpüklü kahve, tavla sesi", "Foamy coffee, backgammon", "Schaumiger Kaffee, Backgammon", "Köpüklü qəhvə, nərd səsi", "Café espumoso y backgammon", "Café mousseux et backgammon", "Caffè schiumoso e backgammon", "Café espumoso e gamão" },
            new[] { "Kilimler, yünler, yastıklar", "Kilims, wool and cushions", "Kelims, Wolle und Kissen", "Kilimlər, yunlar, yastıqlar", "Kilims, lanas y cojines", "Kilims, laines et coussins", "Kilim, lane e cuscini", "Kilims, lãs e almofadas" },
            new[] { "Yüzükler, kolyeler, yakutlar", "Rings, necklaces, rubies", "Ringe, Ketten, Rubine", "Üzüklər, boyunbağılar, yaqutlar", "Anillos, collares, rubíes", "Bagues, colliers, rubis", "Anelli, collane, rubini", "Anéis, colares, rubis" },
            new[] { "Köstekli ve duvar saatleri", "Pocket watches and wall clocks", "Taschen- und Wanduhren", "Zəncirli və divar saatları", "Relojes de bolsillo y de pared", "Montres à gousset et pendules", "Orologi da tasca e da parete", "Relógios de bolso e de parede" },
            new[] { "Eski kitaplar, haritalar", "Old books and maps", "Alte Bücher und Karten", "Köhnə kitablar, xəritələr", "Libros antiguos y mapas", "Vieux livres et cartes", "Libri antichi e mappe", "Livros antigos e mapas" },
            new[] { "Laleler, karanfiller, sümbüller", "Tulips, carnations, hyacinths", "Tulpen, Nelken, Hyazinthen", "Lalələr, qərənfillər, sünbüllər", "Tulipanes, claveles, jacintos", "Tulipes, œillets, jacinthes", "Tulipani, garofani, giacinti", "Tulipas, cravos, jacintos" },
            new[] { "Sıcak ekmek, börek, çörek", "Warm bread, börek and buns", "Warmes Brot, Börek, Gebäck", "İsti çörək, börək, kökə", "Pan caliente, börek y bollos", "Pain chaud, börek, brioches", "Pane caldo, börek e focacce", "Pão quente, börek e pãezinhos" },
            new[] { "Gramofonlar, aynalar, sandıklar", "Gramophones, mirrors, chests", "Grammofone, Spiegel, Truhen", "Qrammofonlar, güzgülər, sandıqlar", "Gramófonos, espejos, cofres", "Gramophones, miroirs, coffres", "Grammofoni, specchi, bauli", "Gramofones, espelhos, baús" },
            new[] { "Tahta atlar, topaçlar, kuklalar", "Wooden horses, tops, puppets", "Holzpferde, Kreisel, Puppen", "Taxta atlar, fırfıralar, kuklalar", "Caballitos, peonzas, títeres", "Chevaux de bois, toupies, marionnettes", "Cavallini, trottole, burattini", "Cavalinhos, piões, fantoches" },
            new[] { "Kervanlar, uzak diyarlar", "Caravans from faraway lands", "Karawanen aus fernen Ländern", "Karvanlar, uzaq diyarlar", "Caravanas de tierras lejanas", "Des caravanes de pays lointains", "Carovane da terre lontane", "Caravanas de terras distantes" },
        };

        // musterinin hikayesi (siparis defteri ve teslim kartinda)
        static readonly string[][] facts =
        {
            new[] { "Çarşının günü burada başlar: demli çay, taze simit ve esnafın ilk sohbeti.", "The bazaar's day starts here: strong tea, fresh simit and the first chat of the morning.", "Hier beginnt der Basartag: starker Tee, frischer Simit und der erste Plausch.", "Bazarın günü burada başlayır: dəmli çay, təzə simit və ilk söhbət.", "El día del bazar empieza aquí: té fuerte, simit recién hecho y la primera charla.", "La journée du bazar commence ici : thé fort, simit frais et premières conversations.", "La giornata del bazar inizia qui: tè forte, simit fresco e le prime chiacchiere.", "O dia do bazar começa aqui: chá forte, simit fresco e a primeira conversa." },
            new[] { "Vitrin rengârenk: lokum, akide şekeri, pişmaniye. Tadına bakmadan geçilmez.", "A window full of colour: delight, candy and floss halva. No one walks past without a taste.", "Buntes Schaufenster: Lokum, Bonbons, Zuckerwatte. Jeder kostet etwas.", "Vitrin rəngarəngdir: lokum, konfet, peşmək. Dadına baxmadan keçmək olmaz.", "Un escaparate lleno de color. Nadie pasa sin probar algo.", "Une vitrine pleine de couleurs. Personne ne passe sans goûter.", "Una vetrina piena di colori. Nessuno passa senza assaggiare.", "Uma vitrine cheia de cores. Ninguém passa sem provar." },
            new[] { "Mavi boncuklar kem gözleri uzak tutar. Her dükkânın kapısında bir tane asılıdır.", "Blue beads keep the evil eye away. One hangs at every shop door.", "Blaue Perlen halten den bösen Blick fern. An jeder Ladentür hängt eine.", "Mavi muncuqlar bəd nəzəri uzaq tutur. Hər dükanın qapısında biri asılıb.", "Las cuentas azules alejan el mal de ojo. Cuelga una en cada puerta.", "Les perles bleues éloignent le mauvais œil. Il y en a une à chaque porte.", "Le perline blu tengono lontano il malocchio. Ce n'è una su ogni porta.", "As contas azuis afastam o mau-olhado. Há uma em cada porta." },
            new[] { "Çekiç sesleri hiç susmaz. Cezveler, ibrikler ve tepsiler elde dövülür.", "The hammers never stop. Coffee pots, ewers and trays are beaten by hand.", "Die Hämmer schweigen nie. Kännchen, Krüge und Tabletts werden von Hand getrieben.", "Çəkic səsləri heç susmur. Cəzvələr, ibriqlər və məcməyilər əldə döyülür.", "Los martillos nunca callan. Todo se forja a mano.", "Les marteaux ne se taisent jamais. Tout est battu à la main.", "I martelli non tacciono mai. Tutto è battuto a mano.", "Os martelos nunca param. Tudo é batido à mão." },
            new[] { "Tarçın, sumak, pul biber… Kokusu sokağın başından duyulur.", "Cinnamon, sumac, chili flakes… You can smell it from the end of the lane.", "Zimt, Sumach, Chiliflocken… Man riecht es schon am Anfang der Gasse.", "Darçın, sumaq, pul bibər… Qoxusu küçənin başından duyulur.", "Canela, zumaque, guindilla… Se huele desde el principio de la calle.", "Cannelle, sumac, piment… On les sent dès le bout de l'allée.", "Cannella, sommacco, peperoncino… Il profumo si sente da in fondo alla via.", "Canela, sumagre, pimenta… Dá para sentir do começo da rua." },
            new[] { "Her çini fırça fırça boyanır. Laleler ve karanfiller yüzyıllardır aynı.", "Every tile is painted stroke by stroke. Tulips and carnations, unchanged for centuries.", "Jede Fliese wird Strich für Strich bemalt. Tulpen und Nelken, seit Jahrhunderten gleich.", "Hər kaşı fırça-fırça boyanır. Lalələr və qərənfillər əsrlərdir eynidir.", "Cada azulejo se pinta pincelada a pincelada, igual desde hace siglos.", "Chaque carreau est peint touche par touche, comme depuis des siècles.", "Ogni piastrella è dipinta pennellata dopo pennellata, come da secoli.", "Cada azulejo é pintado pincelada a pincelada, como há séculos." },
            new[] { "Kahve közde pişer, tavla şakırdar. Bir fincanın kırk yıl hatırı vardır.", "Coffee simmers on embers and dice rattle. One cup is remembered for forty years.", "Der Kaffee köchelt auf der Glut, die Würfel klappern. Eine Tasse bleibt vierzig Jahre in Erinnerung.", "Qəhvə közdə bişir, nərd şaqqıldayır. Bir fincanın qırx il xatiri var.", "El café hierve en las brasas y suenan los dados. Una taza se recuerda cuarenta años.", "Le café mijote sur la braise, les dés roulent. On se souvient d'une tasse quarante ans.", "Il caffè sobbolle sulla brace, i dadi rotolano. Una tazza si ricorda per quarant'anni.", "O café ferve na brasa e os dados rolam. Uma xícara é lembrada por quarenta anos." },
            new[] { "Çarşının en renkli köşesi: kilimler, yün yumakları ve ilmek ilmek emek.", "The most colourful corner of the bazaar: kilims, balls of wool and knot after knot of work.", "Die bunteste Ecke des Basars: Kelims, Wollknäuel und Knoten für Knoten Arbeit.", "Bazarın ən rəngli guşəsi: kilimlər, yun yumaqları və ilmə-ilmə zəhmət.", "El rincón más colorido: kilims, ovillos y nudo tras nudo.", "Le coin le plus coloré : kilims, pelotes et nœud après nœud.", "L'angolo più colorato: kilim, gomitoli e nodo dopo nodo.", "O canto mais colorido: kilims, novelos e nó após nó." },
            new[] { "Her yüzüğün bir hikâyesi vardır. Kuyumcu, taşın parıltısını tek bakışta tanır.", "Every ring has a story. The jeweller knows a stone's sparkle at a single glance.", "Jeder Ring hat eine Geschichte. Der Juwelier erkennt den Glanz eines Steins auf einen Blick.", "Hər üzüyün bir hekayəsi var. Zərgər daşın parıltısını bir baxışda tanıyır.", "Cada anillo tiene una historia. El joyero reconoce el brillo de una piedra de un vistazo.", "Chaque bague a son histoire. Le bijoutier reconnaît une pierre d'un seul regard.", "Ogni anello ha una storia. Il gioielliere riconosce una pietra a prima vista.", "Cada anel tem uma história. O joalheiro reconhece o brilho de uma pedra num só olhar." },
            new[] { "Tik tak sesleri arasında zaman yavaşlar. Bozuk saat yoktur, sabırsız müşteri vardır.", "Time slows down among the ticking. There are no broken clocks, only impatient customers.", "Zwischen dem Ticken wird die Zeit langsamer. Kaputte Uhren gibt es nicht, nur ungeduldige Kunden.", "Tıqqıltıların arasında zaman yavaşlayır. Xarab saat yoxdur, səbirsiz müştəri var.", "Entre tictacs, el tiempo va más lento. No hay relojes rotos, solo clientes impacientes.", "Entre les tic-tac, le temps ralentit. Il n'y a pas d'horloge cassée, que des clients pressés.", "Tra i ticchettii il tempo rallenta. Non esistono orologi rotti, solo clienti impazienti.", "Entre os tique-taques, o tempo desacelera. Não há relógio quebrado, só cliente apressado." },
            new[] { "Raflarda yüz yıllık kitaplar uyur. Aralarında kurumuş bir çiçek bulursan şanslısın.", "Hundred-year-old books sleep on the shelves. You're lucky if you find a pressed flower inside.", "In den Regalen schlafen hundertjährige Bücher. Wer eine gepresste Blume findet, hat Glück.", "Rəflərdə yüz illik kitablar yatır. Arasında qurumuş bir çiçək tapsan, bəxtin gətirib.", "En los estantes duermen libros centenarios. Hallar una flor seca entre las hojas da suerte.", "Des livres centenaires dorment sur les rayons. Y trouver une fleur séchée porte chance.", "Sugli scaffali dormono libri centenari. Trovare un fiore secco tra le pagine porta fortuna.", "Nas estantes dormem livros centenários. Achar uma flor seca entre as páginas dá sorte." },
            new[] { "Sabahın en erken dükkânı. Üstü çiyli laleler öğleye kalmadan biter.", "The earliest shop of the morning. Tulips still wet with dew sell out before noon.", "Der früheste Laden am Morgen. Taufrische Tulpen sind vor Mittag ausverkauft.", "Səhərin ən erkən dükanı. Üstü şehli lalələr günortaya qalmaz.", "La tienda más madrugadora. Los tulipanes con rocío se acaban antes del mediodía.", "La boutique la plus matinale. Les tulipes couvertes de rosée partent avant midi.", "La bottega più mattiniera. I tulipani bagnati di rugiada finiscono prima di mezzogiorno.", "A loja que abre mais cedo. As tulipas com orvalho acabam antes do meio-dia." },
            new[] { "Taş fırın gün doğmadan yanar. Kuyruk kokunun peşinden gelir.", "The stone oven is lit before dawn. The queue simply follows the smell.", "Der Steinofen brennt schon vor Sonnenaufgang. Die Schlange folgt einfach dem Duft.", "Daş soba gün doğmadan yanır. Növbə qoxunun ardınca düzülür.", "El horno de piedra se enciende antes del alba. La cola sigue el olor.", "Le four de pierre s'allume avant l'aube. La file suit simplement l'odeur.", "Il forno a pietra si accende prima dell'alba. La fila segue il profumo.", "O forno de pedra acende antes do amanhecer. A fila segue o cheiro." },
            new[] { "Buradaki her eşya bir zamanlar birinin en sevdiği şeydi.", "Everything in here was once somebody's favourite thing.", "Alles hier war einmal das Lieblingsstück von jemandem.", "Buradakı hər əşya bir vaxtlar kiminsə ən sevdiyi şey olub.", "Todo lo que hay aquí fue una vez lo favorito de alguien.", "Chaque objet ici a été un jour le préféré de quelqu'un.", "Ogni cosa qui è stata la preferita di qualcuno.", "Tudo aqui já foi a coisa favorita de alguém." },
            new[] { "Tahta atlar elde boyanır. En zor müşteriler bir metreden kısadır.", "The wooden horses are painted by hand. The toughest customers are under a metre tall.", "Die Holzpferde werden von Hand bemalt. Die strengsten Kunden sind unter einem Meter groß.", "Taxta atlar əllə rənglənir. Ən çətin müştərilər bir metrdən qısadır.", "Los caballitos se pintan a mano. Los clientes más exigentes miden menos de un metro.", "Les chevaux de bois sont peints à la main. Les clients les plus durs mesurent moins d'un mètre.", "I cavallini sono dipinti a mano. I clienti più esigenti sono alti meno di un metro.", "Os cavalinhos são pintados à mão. Os clientes mais exigentes têm menos de um metro." },
            new[] { "Yolun bittiği, hikâyelerin başladığı yer. Bütün çarşı buraya çıkar.", "Where the road ends and the stories begin. Every lane of the bazaar leads here.", "Wo der Weg endet und die Geschichten beginnen. Jede Gasse des Basars führt hierher.", "Yolun bitdiyi, hekayələrin başladığı yer. Bütün bazar bura çıxır.", "Donde acaba el camino y empiezan las historias. Todas las calles del bazar llegan aquí.", "Là où la route finit et où les histoires commencent. Toutes les allées du bazar mènent ici.", "Dove finisce la strada e iniziano le storie. Tutte le vie del bazar portano qui.", "Onde a estrada acaba e as histórias começam. Todas as ruas do bazar levam até aqui." },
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

        public static string Image(int stop) { stop = Mathf.Clamp(stop, 0, Count - 1); return stop < 8 ? UULevels.ItemName(stop, 0) : "dk_" + (stop - 8); }   // dukkanin simge esyasi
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
