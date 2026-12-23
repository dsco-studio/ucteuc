"""Ucte Uc 1.1 magaza metinleri (8 dil) -> magaza/metinler_11.md + yayin/play/sayfa/ucteuc.json, ucteuc_not.json + yayin/metin/ucteuc.json. python3 tools/magaza/metin.py [yayin_klasoru]"""
import json,os,sys
K=os.path.dirname(os.path.abspath(__file__))+'/../../'; Y=sys.argv[1] if len(sys.argv)>1 else '/home/claude/yayin'
D={
'tr':dict(play=['tr-TR'],app=['tr'],ad='Üçte Üç: Üçlü Karo Eşleştirme',alt='Çarşıda eşya bulma bulmacası',ank='mahjong,zeka,taş,rahatlatıcı,internetsiz,türk,çay,lokum,mantık,match,tile,triple,raf,beyin,dükkan',
 kisa='Çarşının tezgâhlarını topla: aynı üç eşyayı bul, rafa diz, bölümü bitir!',
 tan='Yeni: 16 dükkân, tezgâha gelen müşteriler ve yepyeni engeller! Aynı üç eşyayı bul, rafa gönder, tezgâhı boşalt. Süre yok, can yok.',
 uzun='''Hayri Usta'nın çarşısına hoş geldin! Tezgâhlar üst üste dizilmiş eşyalarla dolu: çay bardakları, lokumlar, nazar boncukları, bakır cezveler, yüzükler, köstekli saatler, eski kitaplar, oyuncaklar...

ÜÇ TANE BUL, RAFA GÖNDER
Aynı eşyadan üç tane bul ve dokun. Üçü rafta yan yana gelince kaybolur. Raf yedi eşya alır; dolmadan tezgâhı boşalt.

ACELE YOK
Süre yok, can yok, ceza yok. İstediğin kadar düşün, istediğin kadar oyna. İnternet olmadan da çalışır.

16 DÜKKÂN, YÜZLERCE BÖLÜM
Çay Ocağı'ndan başla; Lokumcu, Nazarcı, Bakırcı, Kuyumcu, Saatçi, Sahaf, Çiçekçi, Fırın, Oyuncakçı ve Kervansaray'a kadar çarşıyı baştan sona gez. Her dükkânın kendi eşyaları var.

TEZGÂHA MÜŞTERİ GELDİ!
Bölümün ortasında bir müşteri çıkagelir ve bir eşya ister. Sabrı bitmeden üçlersen bahşiş bırakır, rafına bir göz daha ekler.

HER TEZGÂH BAŞKA BİR DÜĞÜM
Zincirli karolar, çuvallar, cam vitrinler, iple bağlı ikililer ve altın karolar... Plan yap, rafı doldurma!

HAFTANIN DÜKKÂNI VE GÜNÜN BULMACASI
Her hafta bir dükkân öne çıkar; onun eşyalarını eşleştirdikçe Akçe kazanırsın. Günün Bulmacası her gün değişir, üst üste oynadıkça ödülün büyür.

USTANIN YARDIMCILARI
Geri Al, Karıştır, Mıknatıs ve Yan Tezgâh sıkıştığında yanında. Çırak bölüme senin yerine başlar.

• 8 dil
• Büyük yazı ve az hareket seçenekleri
• iPhone'da iCloud ile ilerleme yedeği''',
 nt='''• 8 yeni dükkân: Kuyumcu, Saatçi, Sahaf, Çiçekçi, Fırın, Antikacı, Oyuncakçı, Kervansaray
• 96 yeni eşya ve yüzlerce yeni bölüm
• Bölüm ortasında gelen müşteriler: yetişirsen rafına göz eklerler
• Yeni engeller: zincir, cam vitrin, ip ve altın karo
• Haftanın Dükkânı ve yeni tezgâh
• 4 yeni dil, büyük yazı'''),
'en':dict(play=['en-US'],app=['en-US'],ad='Triple Bazaar: Tile Match',alt='Relaxing match 3 tiles puzzle',ank='mahjong,goods,sort,offline,brain,zen,casual,teaser,turkish,shelf,shop,object,connect,pair,calm,logic',
 kisa='Tidy the bazaar counters: find three of a kind, send them to the shelf, win!',
 tan='New: 16 shops, customers at your counter and brand-new obstacles! Find three matching items, send them to the shelf, clear the counter. No timer, no lives.',
 uzun='''Welcome to Master Hayri's bazaar! The counters are piled high with tea glasses, Turkish delight, evil-eye beads, copper pots, rings, pocket watches, old books, toys and more.

FIND THREE, SEND THEM TO THE SHELF
Tap three of the same item. When the three sit side by side on the shelf they disappear. The shelf holds seven items; clear the counter before it fills up.

NO RUSH
No timer, no lives, no penalties. Think as long as you like. Works offline.

16 SHOPS, HUNDREDS OF LEVELS
Start at the Tea House and stroll through the whole bazaar: the Sweet Shop, the Coppersmiths, the Jeweller, the Clockmaker, the Bookseller, the Florist, the Bakery, the Toy Maker and all the way to the Caravanserai. Every shop has its own goods.

A CUSTOMER IS HERE!
Halfway through a level a customer walks in and asks for something. Match it before their patience runs out and they leave a tip and add an extra slot to your shelf.

EVERY COUNTER IS A NEW KNOT
Chained tiles, sacks, glass display cases, pairs tied with rope and golden tiles. Plan ahead and don't fill the shelf!

SHOP OF THE WEEK AND DAILY PUZZLE
One shop is in the spotlight every week; match its goods to earn Akçe. The Daily Puzzle changes every day, and your reward grows when you play in a row.

THE MASTER'S HELPERS
Undo, Shuffle, Magnet and the Side Counter help when you are stuck. The Apprentice starts the level for you.

• 8 languages
• Larger text and reduced motion options
• iCloud progress backup on iPhone''',
 nt='''• 8 new shops: Jeweller, Clockmaker, Bookseller, Florist, Bakery, Antiques, Toy Maker, Caravanserai
• 96 new items and hundreds of new levels
• Customers who drop in mid-level: help them in time and they extend your shelf
• New obstacles: chains, glass cases, ropes and golden tiles
• Shop of the Week and a new counter look
• 4 new languages and larger text'''),
'de':dict(play=['de-DE'],app=['de-DE'],ad='Triple Bazaar: Kachel-Puzzle',alt='Drei gleiche finden: entspannt',ank='mahjong,steine,kombinieren,match,tile,rätsel,denkspiel,offline,gehirn,logik,türkisch,ruhe,sortieren',
 kisa='Räume die Basartheken auf: Finde drei gleiche Dinge und stell sie ins Regal!',
 tan='Neu: 16 Läden, Kunden an deiner Theke und neue Hindernisse! Finde drei gleiche Dinge und räume die Theke. Kein Timer, keine Leben.',
 uzun='''Willkommen in Meister Hayris Basar! Auf den Theken stapeln sich Teegläser, Lokum, Glücksbringer, Kupferkannen, Ringe, Taschenuhren, alte Bücher, Spielzeug und mehr.

FINDE DREI, STELL SIE INS REGAL
Tippe auf drei gleiche Dinge. Liegen die drei im Regal nebeneinander, verschwinden sie. Das Regal fasst sieben Dinge; räume die Theke, bevor es voll ist.

KEINE EILE
Kein Timer, keine Leben, keine Strafen. Funktioniert auch offline.

16 LÄDEN, HUNDERTE LEVEL
Beginne in der Teestube und schlendere durch den ganzen Basar: vom Süßwarenladen über Juwelier, Uhrmacher, Buchhändler, Blumenladen und Bäckerei bis zur Karawanserei. Jeder Laden hat eigene Waren.

EIN KUNDE IST DA!
Mitten im Level kommt ein Kunde und wünscht sich etwas. Finde es, bevor seine Geduld endet: Er gibt Trinkgeld und dein Regal bekommt ein Fach mehr.

JEDE THEKE EIN NEUER KNOTEN
Angekettete Kacheln, Säcke, Glasvitrinen, mit Seil verbundene Paare und goldene Kacheln. Plane voraus!

LADEN DER WOCHE UND TAGESRÄTSEL
Jede Woche steht ein Laden im Mittelpunkt; sammle seine Waren und verdiene Akçe. Das Tagesrätsel wechselt täglich, und deine Belohnung wächst mit jedem Tag in Folge.

DIE HELFER DES MEISTERS
Rückgängig, Mischen, Magnet und Nebentheke helfen, wenn du feststeckst.

• 8 Sprachen
• Größere Schrift und weniger Bewegung einstellbar
• iCloud-Sicherung auf dem iPhone''',
 nt='''• 8 neue Läden: Juwelier, Uhrmacher, Buchhändler, Blumenladen, Bäckerei, Antiquitäten, Spielzeugladen, Karawanserei
• 96 neue Dinge und Hunderte neue Level
• Kunden, die mitten im Level vorbeikommen
• Neue Hindernisse: Ketten, Glasvitrinen, Seile und goldene Kacheln
• Laden der Woche und eine neue Theke
• 4 neue Sprachen, größere Schrift'''),
'es':dict(play=['es-ES','es-419'],app=['es-ES','es-MX'],ad='Triple Bazaar: Fichas iguales',alt='Une 3 y relájate: puzle zen',ank='mahjong,tres,emparejar,losetas,tile,match,mente,lógica,sin internet,rompecabezas,objetos,tienda,paz',
 kisa='Ordena los puestos del bazar: encuentra tres iguales y llévalos al estante.',
 tan='¡16 tiendas, clientes en tu puesto y obstáculos nuevos! Encuentra tres objetos iguales, llévalos al estante y despeja el puesto. Sin tiempo ni vidas.',
 uzun='''¡Bienvenido al bazar del maestro Hayri! Los puestos están llenos de vasos de té, lokum, amuletos, cafeteras de cobre, anillos, relojes de bolsillo, libros antiguos, juguetes y mucho más.

ENCUENTRA TRES Y LLÉVALOS AL ESTANTE
Toca tres objetos iguales. Cuando los tres quedan juntos en el estante, desaparecen. En el estante caben siete objetos: despeja el puesto antes de que se llene.

SIN PRISA
Sin tiempo, sin vidas, sin castigos. Piensa lo que quieras. Funciona sin internet.

16 TIENDAS, CIENTOS DE NIVELES
Empieza en la Casa de té y recorre todo el bazar: la Dulcería, la Joyería, la Relojería, la Librería, la Floristería, la Panadería, la Juguetería y hasta el Caravasar. Cada tienda tiene sus propios objetos.

¡HA LLEGADO UN CLIENTE!
A mitad del nivel aparece un cliente y pide algo. Consíguelo antes de que pierda la paciencia: te dejará propina y añadirá un hueco a tu estante.

CADA PUESTO ES UN NUEVO NUDO
Fichas con cadenas, sacos, vitrinas de cristal, parejas atadas con cuerda y fichas doradas. ¡Planea bien!

TIENDA DE LA SEMANA Y PUZLE DEL DÍA
Cada semana destaca una tienda: reúne sus objetos y gana Akçe. El Puzle del Día cambia a diario y tu premio crece si juegas seguido.

LOS AYUDANTES DEL MAESTRO
Deshacer, Mezclar, Imán y Puesto lateral te ayudan cuando te atascas.

• 8 idiomas
• Texto más grande y menos movimiento
• Copia del progreso en iCloud (iPhone)''',
 nt='''• Ahora en español
• 8 tiendas nuevas: Joyería, Relojería, Librería, Floristería, Panadería, Anticuario, Juguetería y Caravasar
• 96 objetos nuevos y cientos de niveles
• Clientes que llegan a mitad del nivel
• Nuevos obstáculos: cadenas, vitrinas, cuerdas y fichas doradas
• Tienda de la semana y texto más grande'''),
'fr':dict(play=['fr-FR'],app=['fr-FR'],ad='Triple Bazaar : Jeu de tuiles',alt='Assemblez 3 objets, détente',ank='mahjong,trois,puzzle,casse-tête,match,tile,cerveau,logique,hors ligne,zen,marché,associer,boutique',
 kisa='Rangez les étals du bazar : trouvez trois objets identiques et videz-les !',
 tan='16 boutiques, des clients à votre comptoir et de nouveaux obstacles ! Trouvez trois objets identiques et videz l’étal. Sans chrono, sans vies.',
 uzun='''Bienvenue au bazar de maître Hayri ! Les comptoirs débordent de verres à thé, de loukoums, de porte-bonheur, de cafetières en cuivre, de bagues, de montres à gousset, de vieux livres, de jouets...

TROUVEZ-EN TROIS, POSEZ-LES SUR L’ÉTAGÈRE
Touchez trois objets identiques. Dès que les trois sont côte à côte sur l’étagère, ils disparaissent. L’étagère contient sept objets : videz le comptoir avant qu’elle ne soit pleine.

SANS SE PRESSER
Pas de chrono, pas de vies, pas de pénalité. Fonctionne hors ligne.

16 BOUTIQUES, DES CENTAINES DE NIVEAUX
Commencez à la Maison de thé et parcourez tout le bazar : la Confiserie, la Bijouterie, l’Horloger, la Librairie, le Fleuriste, la Boulangerie, les Jouets et jusqu’au Caravansérail. Chaque boutique a ses propres objets.

UN CLIENT ARRIVE !
En plein niveau, un client entre et demande un objet. Trouvez-le avant qu’il ne perde patience : il laisse un pourboire et ajoute une case à votre étagère.

CHAQUE COMPTOIR EST UN NOUVEAU NŒUD
Tuiles enchaînées, sacs, vitrines, paires liées par une corde et tuiles dorées. Prévoyez vos coups !

BOUTIQUE DE LA SEMAINE ET PUZZLE DU JOUR
Chaque semaine, une boutique est à l’honneur : réunissez ses objets et gagnez des Akçe. Le puzzle du jour change chaque jour et la récompense grandit.

LES AIDES DU MAÎTRE
Annuler, Mélanger, Aimant et Comptoir annexe vous aident quand vous êtes coincé.

• 8 langues
• Texte plus grand et mouvements réduits
• Sauvegarde iCloud sur iPhone''',
 nt='''• Le jeu est maintenant en français
• 8 nouvelles boutiques : bijouterie, horloger, librairie, fleuriste, boulangerie, antiquaire, jouets, caravansérail
• 96 nouveaux objets et des centaines de niveaux
• Des clients qui arrivent en plein niveau
• Nouveaux obstacles : chaînes, vitrines, cordes et tuiles dorées
• Boutique de la semaine et texte plus grand'''),
'it':dict(play=['it-IT'],app=['it'],ad='Triple Bazaar: Abbina Tessere',alt='Trova 3 uguali e rilassati',ank='mahjong,tris,puzzle,rompicapo,match,tile,mente,logica,offline,rilassante,oggetti,negozio,zen,trio',
 kisa='Riordina i banchi del bazar: trova tre oggetti uguali e mettili sullo scaffale!',
 tan='16 botteghe, clienti al tuo banco e nuovi ostacoli! Trova tre oggetti uguali, mettili sullo scaffale e svuota il banco. Senza tempo, senza vite.',
 uzun='''Benvenuto nel bazar di mastro Hayri! I banchi sono pieni di bicchieri da tè, lokum, amuleti, cezve di rame, anelli, orologi da tasca, libri antichi, giocattoli e molto altro.

TROVANE TRE, METTILI SULLO SCAFFALE
Tocca tre oggetti uguali. Quando i tre sono vicini sullo scaffale, spariscono. Lo scaffale contiene sette oggetti: svuota il banco prima che si riempia.

SENZA FRETTA
Niente tempo, niente vite, niente penalità. Funziona anche offline.

16 BOTTEGHE, CENTINAIA DI LIVELLI
Parti dalla Casa del tè e attraversa tutto il bazar: Dolciumi, Gioielliere, Orologiaio, Libreria, Fioraio, Panetteria, Giocattolaio, fino al Caravanserraglio. Ogni bottega ha i suoi oggetti.

È ARRIVATO UN CLIENTE!
A metà livello entra un cliente e chiede qualcosa. Trovalo prima che perda la pazienza: lascerà una mancia e aggiungerà un posto al tuo scaffale.

OGNI BANCO È UN NUOVO NODO
Tessere incatenate, sacchi, vetrine, coppie legate con la corda e tessere d’oro. Pianifica le mosse!

BOTTEGA DELLA SETTIMANA E PUZZLE DEL GIORNO
Ogni settimana una bottega è in primo piano: raccogli i suoi oggetti e guadagna Akçe. Il Puzzle del giorno cambia ogni giorno e il premio cresce.

GLI AIUTI DEL MASTRO
Annulla, Mescola, Calamita e Banco laterale ti aiutano quando sei bloccato.

• 8 lingue
• Testo più grande e meno movimento
• Backup iCloud su iPhone''',
 nt='''• Ora in italiano
• 8 nuove botteghe: gioielliere, orologiaio, libreria, fioraio, panetteria, antiquario, giocattolaio, caravanserraglio
• 96 nuovi oggetti e centinaia di livelli
• Clienti che arrivano a metà livello
• Nuovi ostacoli: catene, vetrine, corde e tessere d’oro
• Bottega della settimana e testo più grande'''),
'pt':dict(play=['pt-BR'],app=['pt-BR'],ad='Triple Bazaar: Combinar Peças',alt='Junte 3 iguais e relaxe',ank='mahjong,trio,quebra-cabeça,puzzle,match,tile,cérebro,lógica,sem internet,relaxante,objetos,loja,zen',
 kisa='Arrume os balcões do bazar: ache três itens iguais e leve-os para a prateleira!',
 tan='16 lojas, clientes no seu balcão e novos obstáculos! Ache três itens iguais, leve-os para a prateleira e limpe o balcão. Sem tempo, sem vidas.',
 uzun='''Bem-vindo ao bazar do mestre Hayri! Os balcões estão cheios de copos de chá, lokum, amuletos, cafeteiras de cobre, anéis, relógios de bolso, livros antigos, brinquedos e muito mais.

ACHE TRÊS E LEVE PARA A PRATELEIRA
Toque em três itens iguais. Quando os três ficam lado a lado na prateleira, eles somem. A prateleira guarda sete itens: limpe o balcão antes que ela encha.

SEM PRESSA
Sem tempo, sem vidas, sem punição. Funciona sem internet.

16 LOJAS, CENTENAS DE NÍVEIS
Comece na Casa de chá e passeie pelo bazar inteiro: Doceria, Joalheria, Relojoaria, Livraria, Floricultura, Padaria, Brinquedos, até o Caravançarai. Cada loja tem seus próprios itens.

CHEGOU UM CLIENTE!
No meio do nível entra um cliente e pede um item. Consiga antes que ele perca a paciência: ele deixa gorjeta e aumenta a sua prateleira.

CADA BALCÃO É UM NOVO NÓ
Peças com correntes, sacos, vitrines de vidro, pares amarrados com corda e peças douradas. Planeje bem!

LOJA DA SEMANA E QUEBRA-CABEÇA DO DIA
Toda semana uma loja ganha destaque: junte os itens dela e ganhe Akçe. O quebra-cabeça do dia muda todo dia e o prêmio cresce.

OS AJUDANTES DO MESTRE
Desfazer, Embaralhar, Ímã e Balcão lateral ajudam quando você trava.

• 8 idiomas
• Texto maior e menos movimento
• Backup do progresso no iCloud (iPhone)''',
 nt='''• Agora em português
• 8 lojas novas: joalheria, relojoaria, livraria, floricultura, padaria, antiquário, brinquedos e caravançarai
• 96 itens novos e centenas de níveis
• Clientes que chegam no meio do nível
• Novos obstáculos: correntes, vitrines, cordas e peças douradas
• Loja da semana e texto maior'''),
'az':dict(play=['az-AZ'],app=[],ad='Üçte Üç: Üçlü Uyğunlaşdırma',alt='Bazarda üç əşya tapmacası',ank='mahjong,zəka,daş,rahatladıcı,internetsiz,çay,lokum,məntiq,tapmaca,bazar',
 kisa='Bazar piştaxtalarını yığ: eyni üç əşyanı tap, rəfə düz, bölməni bitir!',
 tan='Yeni: 16 dükan, piştaxtaya gələn müştərilər və yeni maneələr! Eyni üç əşyanı tap, rəfə göndər, piştaxtanı boşalt.',
 uzun='''Hayri Ustanın bazarına xoş gəldin! Piştaxtalar üst-üstə düzülmüş əşyalarla doludur: çay stəkanları, lokumlar, göz muncuqları, mis qablar, üzüklər, cib saatları, köhnə kitablar, oyuncaqlar...

ÜÇÜNÜ TAP, RƏFƏ GÖNDƏR
Eyni əşyadan üçünü tap və toxun. Üçü rəfdə yan-yana gələndə yox olur. Rəf yeddi əşya tutur; dolmamış piştaxtanı boşalt.

TƏLƏSMƏK YOXDUR
Vaxt yoxdur, can yoxdur. İnternetsiz də işləyir.

16 DÜKAN, YÜZLƏRLƏ BÖLMƏ
Çayxanadan başla, zərgərə, saatsaza, kitabçıya, gülçüyə, çörəkxanaya, oyuncaqçıya və karvansaraya qədər bütün bazarı gəz. Hər dükanın öz əşyaları var.

MÜŞTƏRİ GƏLDİ!
Bölmənin ortasında bir müştəri gəlir və bir əşya istəyir. Səbri bitməmiş tapsan bəxşiş verir, rəfinə bir göz də əlavə edir.

HƏR PİŞTAXTA YENİ BİR DÜYÜN
Zəncirli daşlar, kisələr, şüşə vitrinlər, iplə bağlı cütlər və qızıl daşlar. Plan qur!

HƏFTƏNİN DÜKANI VƏ GÜNÜN TAPMACASI
Hər həftə bir dükan önə çıxır; əşyalarını uyğunlaşdır, Akçe qazan. Günün Tapmacası hər gün dəyişir.

• 8 dil
• Böyük yazı seçimi''',
 nt='''• 8 yeni dükan: zərgər, saatsaz, kitabçı, gülçü, çörəkxana, antikvar, oyuncaqçı, karvansara
• 96 yeni əşya və yüzlərlə yeni bölmə
• Bölmənin ortasında gələn müştərilər
• Yeni maneələr: zəncir, vitrin, ip və qızıl daş
• Həftənin Dükanı və böyük yazı'''),
}
sinir=dict(ad=30,alt=30,ank=100,kisa=80,tan=170,uzun=4000,nt=500); kotu=False
for l,m in D.items():
    for k,n in sinir.items():
        if len(m[k])>n: print('UZUN',l,k,len(m[k]),n,m[k][:60]); kotu=True
    kel=m['ank'].split(','); bas=(m['ad']+' '+m['alt']).lower().replace(':',' ').replace(',',' ').split()
    for w in kel:
        if w in bas or kel.count(w)>1: print('TEKRAR',l,w)
    print(l,{k:len(m[k]) for k in sinir})
if kotu: sys.exit(1)
json.dump({'diller':{p:dict(title=m['ad'],shortDescription=m['kisa'],fullDescription=m['uzun'],gorsel=[f'play_{l}_{i}.jpg' for i in range(1,9)],kapak=f'one_cikan_{l}.png',ikon='play_ikon_512.png') for l,m in D.items() for p in m['play']}},open(Y+'/play/sayfa/ucteuc.json','w'),ensure_ascii=False,indent=1)
json.dump({p:m['nt'] for m in D.values() for p in m['play']},open(Y+'/play/sayfa/ucteuc_not.json','w'),ensure_ascii=False,indent=1)
json.dump({p:dict(ad=m['ad'],alt=m['alt'],ank=m['ank'],tan=m['tan'],ack=m['uzun'],yeni=m['nt']) for m in D.values() for p in m['app']},open(Y+'/metin/ucteuc.json','w'),ensure_ascii=False,indent=1)
with open(K+'magaza/metinler_11.md','w') as f:
    f.write('# Üçte Üç 1.1 — mağaza metinleri (ÜRETİLMİŞ: tools/magaza/metin.py)\n')
    for l,m in D.items(): f.write(f"\n## {l}\n**Ad:** {m['ad']}\n**Alt başlık:** {m['alt']}\n**Anahtar kelimeler:** {m['ank']}\n**Kısa açıklama:** {m['kisa']}\n**Tanıtım:** {m['tan']}\n\n{m['uzun']}\n\n**Yenilikler:**\n{m['nt']}\n")
