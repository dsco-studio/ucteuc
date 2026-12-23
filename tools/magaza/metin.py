# Magaza metinleri tek kaynaktan: python3 tools/magaza/metin.py -> magaza/metinler.md (App Store) + magaza/play.json (Google Play)
import json,os
K=os.path.dirname(os.path.abspath(__file__))+'/../../magaza/'
D={}
D['tr']=dict(play='tr-TR',bas='Türkçe',ad='Pati Vapuru: Kedi Bulmaca',alt='Renk eşleştirme, zekâ oyunu',kisa='Doğru vapuru gönder, kedileri karşıya geçir! Yüzlerce bölümlük bulmaca.',
tan='İskelede kediler, sırada rengârenk vapurlar. Hangisini önce göndereceksin? Yerler dolmadan herkesi karşıya geçir, Kedi Sahili\'ni kur!',
ank='vapur,kediler,sıralama,gemi,iskele,istanbul,boğaz,sevimli,internetsiz,beyin,mantık,zeka,tekne,sıra',
ack='''Boğaz'da sabah: iskeleler kedi dolu, vapurlar sırada. Kaptan sensin!

Vapura dokun, kendi rengindeki kedileri toplasın. Dolan vapur düdüğünü çalıp gider, dolmayan aşağıda bekler. Bağlama yerleri dolmadan bütün kedileri karşıya geçir!

KOLAY ÖĞRENİLİR, KOLAY BİTMEZ
• Yalnızca iskelenin en önündeki kediler biner. Sırayı iyi oku.
• Her hamlenin sonucu bellidir: şans yok, acele yok, plan var.
• Yüzlerce bölüm. Rahat başlar, sonra iyice zorlaşır.

BOĞAZ'DA SÜRPRİZ BOL
• Şemsiyeli kediler rengini gizler
• Uykucular düdük sesiyle uyanır
• Halatla bağlı vapurlar birlikte kalkar
• İki renkli vapurlar, turnikeler, örtülü vapurlar ve sis

HER GÜN YENİ BİR SEFER
• Gece Seferi: fenerlerin altında günde tek bir gece bölümü, büyüyen seri ve ödül
• Balıkçı Sandığı: her gün iskeleye bırakılan küçük bir hediye
• Seyir Defteri: 15 mührü topla, kaptanlığını göster

KEDİ SAHİLİ'Nİ KUR
Kazandığın balıklarla Moda, Balat, Emirgan, Galata, Adalar ve Üsküdar'ı güzelleştir. Kediler yeni evlerine yerleşsin.

ZORLANIRSAN
Kaptan Düdüğü, Ek İskele, Lodos ve Balık Kovası yanında.

• Süre yok, can yok: istediğin zaman oyna
• İnternetsiz oynanır
• Renkleri ayırt etmeyi kolaylaştıran işaretler
• 7 dil

Kaptan Tekir iskelede bekliyor. Tam yol ileri!''')
D['en-US']=dict(play='en-US',bas='English',ad='Cat Ferry: Color Puzzle',alt='Kitty sort & match brain game',kisa='Send the right ferry and get every cat across! Hundreds of clever levels.',
tan='Cats on the piers, colorful ferries in line. Which one sails first? Get everyone across before the moorings fill up, then build Cat Cove!',
ank='boat,cats,kitten,logic,seat,harbor,offline,relax,istanbul,ship,passenger,jam,cute,queue,away,dock',
ack='''Morning on the Bosphorus: the piers are packed with cats and the ferries are waiting. You're the captain!

Tap a ferry and it picks up cats of its own color. A full ferry honks and sails away. One with empty seats has to wait at a mooring. Get every cat across before you run out of moorings!

EASY TO LEARN, HARD TO PUT DOWN
• Only the cats at the front of a pier can board, so read the line well.
• Every move has one clear outcome: no luck and no rush, just planning.
• Hundreds of levels that start gently and get really tricky.

FULL OF SURPRISES
• Umbrella cats hide their color
• Sleepy cats wake up to a ferry's horn
• Roped ferries sail together
• Two-color ferries, turnstiles, covered ferries and fog

A NEW TRIP EVERY DAY
• Night Sailing: one lantern-lit level a day, with a growing streak and reward
• Fisherman's Crate: a small gift left at the pier every day
• Captain's Log: earn all 15 stamps

BUILD CAT COVE
Earn fish and brighten up six Istanbul neighborhoods: Moda, Balat, Emirgan, Galata, the Islands and Üsküdar. Watch the cats move in.

NEED A HAND?
The Captain's Horn, Extra Mooring, South Wind and Fish Bucket are there to help.

• No timers and no lives: play whenever you like
• Plays offline
• Optional color symbols for easier reading
• 7 languages

Captain Tabby is waiting at the pier. Full steam ahead!''')
D['de-DE']=dict(play='de-DE',bas='Deutsch',ad='Cat Ferry: Katzen-Puzzle',alt='Farben sortieren, Denkspiel',kisa='Schick die richtige Fähre los und bring alle Katzen rüber! Hunderte Level.',
tan='Katzen am Steg, bunte Fähren in der Reihe. Welche legt zuerst ab? Bring alle hinüber, bevor die Anleger voll sind, und bau die Katzenbucht aus!',
ank='kätzchen,katze,boot,fähre,schiff,hafen,logik,süß,offline,entspannen,knobeln,istanbul,rätsel,stau',
ack='''Morgens am Bosporus: Die Stege sind voller Katzen und die Fähren warten. Du bist der Kapitän!

Tippe auf eine Fähre und sie holt die Katzen ihrer Farbe ab. Ist sie voll, hupt sie und fährt los. Sind noch Plätze frei, wartet sie am Anleger. Bring alle Katzen hinüber, bevor kein Anleger mehr frei ist!

SCHNELL GELERNT, LANGE KNIFFLIG
• Nur die vordersten Katzen am Steg steigen ein. Lies die Reihe genau.
• Jeder Zug hat ein klares Ergebnis: kein Glück, keine Eile, nur ein guter Plan.
• Hunderte Level, die sanft beginnen und richtig knifflig werden.

VOLLER ÜBERRASCHUNGEN
• Schirmkatzen verbergen ihre Farbe
• Schlafkatzen wachen beim Hupen auf
• Vertäute Fähren legen gemeinsam ab
• Zweifarbige Fähren, Drehkreuze, verhüllte Fähren und Nebel

JEDEN TAG EINE NEUE FAHRT
• Nachtfahrt: jeden Tag ein Level im Laternenlicht, mit wachsender Serie und Belohnung
• Fischerkiste: jeden Tag ein kleines Geschenk am Steg
• Logbuch: Sammle alle 15 Stempel

BAU DIE KATZENBUCHT AUS
Sammle Fische und verschönere sechs Viertel von Istanbul: Moda, Balat, Emirgan, Galata, die Inseln und Üsküdar.

BRAUCHST DU HILFE?
Kapitänshorn, Extra-Anleger, Südwind und Fischeimer stehen bereit.

• Keine Uhr, keine Leben: Spiel, wann du willst
• Offline spielbar
• Farbsymbole für bessere Unterscheidung
• 7 Sprachen

Käpt'n Tabby wartet am Steg. Volle Kraft voraus!''')
D['es-ES']=dict(play='es-ES',bas='Español',ad='Cat Ferry: Puzzle de Gatos',alt='Ordena colores, juego mental',kisa='¡Envía el ferri correcto y cruza a todos los gatos! Cientos de niveles.',
tan='Gatos en los muelles y ferris de colores en fila. ¿Cuál zarpa primero? Crúzalos a todos antes de quedarte sin amarres y construye Cala Gatuna.',
ank='gatitos,gato,barco,ordenar,puerto,lógica,mente,bonito,sin conexión,relajante,estambul,ingenio,fila',
ack='''Amanece en el Bósforo: los muelles están llenos de gatos y los ferris esperan. ¡Tú eres el capitán!

Toca un ferri y recogerá a los gatos de su color. Cuando se llena, pita y zarpa. Si le quedan asientos, espera en un amarre. ¡Cruza a todos los gatos antes de quedarte sin amarres!

FÁCIL DE APRENDER, DIFÍCIL DE SOLTAR
• Solo suben los gatos que están al frente del muelle: fíjate bien en la fila.
• Cada jugada tiene un resultado claro: sin suerte y sin prisas, solo un buen plan.
• Cientos de niveles que empiezan suaves y se vuelven muy difíciles.

LLENO DE SORPRESAS
• Los gatos con sombrilla ocultan su color
• Los dormilones despiertan con la bocina
• Los ferris atados zarpan juntos
• Ferris bicolores, tornos, ferris cubiertos y niebla

UN VIAJE NUEVO CADA DÍA
• Travesía nocturna: un nivel al día a la luz de los faroles, con racha y premio crecientes
• Caja del pescador: un pequeño regalo diario en el muelle
• Bitácora: consigue los 15 sellos

CONSTRUYE CALA GATUNA
Gana peces y embellece seis barrios de Estambul: Moda, Balat, Emirgan, Galata, las Islas y Üsküdar.

¿NECESITAS AYUDA?
Tienes la Bocina del capitán, el Amarre extra, el Viento del sur y el Cubo de peces.

• Sin tiempo y sin vidas: juega cuando quieras
• Se juega sin conexión
• Símbolos opcionales para distinguir los colores
• 7 idiomas

El capitán Tabby te espera en el muelle. ¡A toda máquina!''')
D['fr-FR']=dict(play='fr-FR',bas='Français',ad='Cat Ferry : Puzzle de Chats',alt='Tri de couleurs, jeu logique',kisa='Envoie le bon ferry et fais traverser tous les chats ! Des centaines de niveaux.',
tan='Des chats sur les quais, des ferries colorés en file. Lequel part en premier ? Fais traverser tout le monde, puis construis la Crique aux Chats !',
ank='chaton,chat,bateau,trier,port,mignon,hors ligne,détente,réflexion,istanbul,cerveau,casse-tête',
ack='''Un matin sur le Bosphore : les quais sont pleins de chats et les ferries attendent. Le capitaine, c'est toi !

Touche un ferry : il embarque les chats de sa couleur. Une fois plein, il klaxonne et s'en va. S'il reste des places, il attend à un ponton. Fais traverser tous les chats avant de manquer de pontons !

FACILE À APPRENDRE, DUR À LÂCHER
• Seuls les chats en tête de quai peuvent monter : observe bien la file.
• Chaque coup a un résultat clair : ni chance ni précipitation, juste un bon plan.
• Des centaines de niveaux, doux au début, vraiment corsés ensuite.

PLEIN DE SURPRISES
• Les chats au parasol cachent leur couleur
• Les chats endormis se réveillent au son de la corne
• Les ferries attachés partent ensemble
• Ferries bicolores, tourniquets, ferries bâchés et brouillard

UN NOUVEAU VOYAGE CHAQUE JOUR
• Traversée de nuit : un niveau par jour à la lueur des lanternes, avec une série et une récompense qui grandissent
• Caisse du pêcheur : un petit cadeau chaque jour sur le quai
• Journal de bord : réunis les 15 tampons

CONSTRUIS LA CRIQUE AUX CHATS
Gagne des poissons et embellis six quartiers d'Istanbul : Moda, Balat, Emirgan, Galata, les Îles et Üsküdar.

BESOIN D'UN COUP DE PATTE ?
La Corne du capitaine, le Ponton en plus, le Vent du sud et le Seau à poissons sont là.

• Ni chrono ni vies : joue quand tu veux
• Jouable hors ligne
• Symboles facultatifs pour distinguer les couleurs
• 7 langues

Le capitaine Tabby t'attend au quai. En avant toute !''')
D['pt-BR']=dict(play='pt-BR',bas='Português',ad='Cat Ferry: Puzzle de Gatos',alt='Ordene cores, jogo de lógica',kisa='Mande a balsa certa e leve todos os gatos ao outro lado! Centenas de níveis.',
tan='Gatos no cais e balsas coloridas na fila. Qual parte primeiro? Leve todos ao outro lado antes que faltem vagas e construa a Enseada dos Gatos!',
ank='gatinho,gato,barco,balsa,ordenar,porto,cérebro,fofo,offline,relaxante,istambul,raciocínio,navio',
ack='''Manhã no Bósforo: o cais está cheio de gatos e as balsas estão esperando. O capitão é você!

Toque numa balsa e ela busca os gatos da sua cor. Quando enche, ela buzina e parte. Se sobrarem lugares, ela espera numa vaga. Leve todos os gatos ao outro lado antes de ficar sem vagas!

FÁCIL DE APRENDER, DIFÍCIL DE LARGAR
• Só embarcam os gatos da frente do cais: leia bem a fila.
• Cada jogada tem um resultado claro: sem sorte e sem pressa, só um bom plano.
• Centenas de níveis que começam leves e ficam bem difíceis.

CHEIO DE SURPRESAS
• Gatos de guarda-sol escondem a cor
• Dorminhocos acordam com a buzina
• Balsas amarradas partem juntas
• Balsas de duas cores, catracas, balsas cobertas e neblina

UMA VIAGEM NOVA POR DIA
• Travessia noturna: uma fase por dia à luz das lanternas, com sequência e prêmio crescentes
• Caixa do pescador: um presentinho diário no cais
• Diário de bordo: junte os 15 carimbos

CONSTRUA A ENSEADA DOS GATOS
Ganhe peixes e embeleze seis bairros de Istambul: Moda, Balat, Emirgan, Galata, as Ilhas e Üsküdar.

PRECISA DE UMA PATINHA?
A Buzina do capitão, a Vaga extra, o Vento sul e o Balde de peixes ajudam você.

• Sem tempo e sem vidas: jogue quando quiser
• Funciona offline
• Símbolos opcionais para distinguir as cores
• 7 idiomas

O capitão Tabby espera no cais. A todo vapor!''')
D['it']=dict(play='it-IT',bas='Italiano',ad='Cat Ferry: Puzzle di Gatti',alt='Ordina i colori, gioco logico',kisa='Fai salpare il traghetto giusto e porta i gatti di là! Centinaia di livelli.',
tan='Gatti sui moli e traghetti colorati in fila. Quale parte per primo? Porta tutti dall\'altra parte prima che finiscano gli ormeggi!',
ank='gattino,gatto,barca,ordinare,porto,mente,carino,offline,relax,istanbul,rompicapo,nave,logica,fila',
ack='''Mattina sul Bosforo: i moli sono pieni di gatti e i traghetti aspettano. Il capitano sei tu!

Tocca un traghetto e raccoglierà i gatti del suo colore. Quando è pieno suona e parte. Se restano posti liberi, aspetta a un ormeggio. Porta tutti i gatti dall'altra parte prima di finire gli ormeggi!

FACILE DA IMPARARE, DIFFICILE DA LASCIARE
• Salgono solo i gatti in testa al molo: leggi bene la fila.
• Ogni mossa ha un esito chiaro: niente fortuna, niente fretta, solo un buon piano.
• Centinaia di livelli che iniziano dolci e diventano davvero tosti.

PIENO DI SORPRESE
• I gatti con l'ombrello nascondono il colore
• I dormiglioni si svegliano al suono del corno
• I traghetti legati partono insieme
• Traghetti bicolore, tornelli, traghetti coperti e nebbia

OGNI GIORNO UN NUOVO VIAGGIO
• Traversata notturna: un livello al giorno alla luce delle lanterne, con serie e premio che crescono
• Cassa del pescatore: un piccolo regalo al giorno sul molo
• Diario di bordo: raccogli tutti i 15 timbri

COSTRUISCI LA BAIA DEI GATTI
Guadagna pesci e abbellisci sei quartieri di Istanbul: Moda, Balat, Emirgan, Galata, le Isole e Üsküdar.

SERVE UNA ZAMPA?
Corno del capitano, Ormeggio extra, Scirocco e Secchio di pesci sono pronti.

• Niente tempo e niente vite: gioca quando vuoi
• Si gioca offline
• Simboli facoltativi per distinguere i colori
• 7 lingue

Capitan Tabby ti aspetta al molo. Avanti tutta!''')
def main():
    m='# Pati Vapuru — mağaza metinleri\n\n> ÜRETİLMİŞ dosya: `python3 tools/magaza/metin.py`\n'; P={}; Q={}
    for l,d in D.items():
        t=l=='tr'; d['ack']=d['ack'].strip()
        for k,n in (('ad',30),('alt',30),('tan',170),('ank',100),('kisa',80),('ack',4000)): assert len(d[k])<=n,(l,k,len(d[k]),n)
        assert not any(w in (' '.join(d[k] for k in ('ad','alt','tan','ank','kisa','ack'))).lower() for w in ('candy','crush','saga ')),l
        E=('Ad','Alt başlık','Tanıtım metni','Anahtar kelimeler','Kısa açıklama','Açıklama') if t else ('Name','Subtitle','Promotional text','Keywords','Short description','Description')
        m+=f"\n## {d['bas']}\n**{E[0]} (30):** {d['ad']}\n**{E[1]} (30):** {d['alt']}\n**{E[4]} (80, Play):** {d['kisa']}\n**{E[2]} (170):** {d['tan']}\n**{E[3]} (100):** {d['ank']}\n**{E[5]}:**\n{d['ack']}\n"
        bas=(d['ad']+' '+d['alt']).lower().replace(':',' ').replace(',',' ').split(); kel=d['ank'].split(','); tek=[w for w in kel if w in bas or kel.count(w)>1]; print('  TEKRAR',l,tek) if tek else None
        P[d['play']]={'ad':d['ad'],'kisa':d['kisa'],'uzun':d['ack']}; k=l[:2]; Q[d['play']]=dict(title=d['ad'],shortDescription=d['kisa'],fullDescription=d['ack'],gorsel=[f'play_{k}_{i}.jpg' for i in range(1,9)],kapak=f'one_cikan_{k}.png',ikon='play_ikon_512.png'); print(l,{k:len(d[k]) for k in ('ad','alt','tan','ank','kisa','ack')})
    m+='''
## Ortak
- Kategori: Oyunlar > Bulmaca (ikincil: Gündelik). Yaş: 4+ / Herkes.
- Paket: com.dsco.pativapuru · Ürünler: .noads ($2.99), .master ($4.99), .balik_small ($0.99), .balik_medium ($2.99), .balik_large ($6.99)
- Gizlilik: https://dsco-studio.github.io/pativapuru/gizlilik.html (EN privacy.html) · Destek: destek.html (EN support.html)
'''
    open(K+'metinler.md','w').write(m); json.dump(P,open(K+'play.json','w'),ensure_ascii=False,indent=1)
    y='/home/claude/yayin/play/sayfa/pati.json'
    if os.path.isdir(os.path.dirname(y)): json.dump({'diller':Q},open(y,'w'),ensure_ascii=False,indent=1)   # Play robotu (magaza-pati dalindaki gorsellerle)
if __name__=='__main__': main()
