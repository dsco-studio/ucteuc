"""Vizir 1.1 magaza metinleri (4 dil) -> magaza/metinler_11.md + yayin/play/sayfa/vizir.json, vizir_not.json + yayin/metin/vizir.json. python3 tools/magaza/metin.py [yayin_klasoru]"""
import json,os,sys
K=os.path.dirname(os.path.abspath(__file__))+'/../../'; Y=sys.argv[1] if len(sys.argv)>1 else '/home/claude/yayin'
D={
'tr':dict(play=['tr-TR'],app=['tr'],ad='Vızır: Kelime Bulmaca',alt='Arıyla harf bağlama oyunu',ank='sözcük,türkçe,zeka,petek,bal,çiçek,kelimelik,avı,beyin,internetsiz,günlük,bulma,hece,altıgen,word',
 kisa='Harften harfe uç, çiçekleri topla! Arılı, bambaşka bir kelime bulmaca.',
 tan='Yeni: Günün Mektubu, kendi arı köyün ve iki yeni çiçek! Kelimen bitince arı son harfte kalır, sıradaki kelime oradan başlar.',
 uzun='''Vızır küçük, yeşil fularlı bir arı. Harflerle dolu bir çayırda uçuyor ve yolunu sen kelimelerle çiziyorsun!

Kural basit, ustalaşmak zor:
• Kelimen, arının durduğu harfle başlar.
• Harfleri altıgen altıgen sürükle; geçtiğin gözler bala dönüşür.
• Arı kelimenin son harfinde kalır, sıradaki kelime oradan başlar.
• Uçuş hakkın bitmeden bütün çiçeklere uğra.

HER BÖLÜM AYRI BİR BULMACA
Kısa kelime mi, uzun kelime mi? Nerede bitirmeli? Yanlış bitiş harfi seni köşeye sıkıştırır, doğru kelime üç çiçeği birden toplar.

ÇAYIRDA NELER VAR?
• Mumlu gözler: yanından uçunca açılır
• Nazlı goncalar: en az 5 harfli kelime ister
• Altın polen: her harfin yerine geçer
• Zambak: kelimen tam üstünde bitmeli
• Akşamsefası: bir açılır, bir kapanır
• Kovan: son kelimeni burada bitir

GÜNÜN MEKTUBU
Kraliçe her gün bir mektup yollar. İçinde gizli bir kelime var; bütün harfler açılmadan bulursan ödülün büyür. Her gün gel, serini uzat!

KENDİ ARI KÖYÜN
Yeni çayırlara ulaştıkça köyüne yeni evler kur, süsle ve her sabah daha çok çiy topla. 14 arı nişanı seni bekliyor.

UZUN UÇUŞ VE HARF PETEĞİ
Ay ışığında bitmeyen bir çayırda rekorunu kır. Her harfle başlayan farklı kelimeler buldukça peteğini balla doldur.

• Yüzlerce bölüm, 25 çiçekli çayır
• Türkçe, İngilizce, Almanca ve İspanyolca; her dilin kendi bölümleri var
• Süre yok, can yok, bekleme yok
• Büyük yazı seçeneği
• İnternetsiz oynanır

İyi uçuşlar!''',
 nt='''• Günün Mektubu: her gün yeni bir gizli kelime, uzayan seri, büyüyen ödül
• Kovan Köyü: ulaştığın çayırlara göre ev kur ve süsle
• Sabah Çiyi: her gün küçük bir hediye
• İki yeni çiçek: zambak ve akşamsefası
• Yüzlerce yeni bölüm, 10 yeni çayır
• Almanca ve İspanyolca, büyük yazı seçeneği'''),
'en':dict(play=['en-US'],app=['en-US'],ad='Winged Words: Word Puzzle Game',alt='Connect letters, spell words',ank='bee,honey,hexagon,brain,vocabulary,search,daily,offline,relax,chain,hive,link,find,teaser,crossword',
 kisa='Fly letter to letter and visit every flower! A brand-new kind of word puzzle.',
 tan='New: the Daily Letter, your own bee village and two new flowers! The bee stays on your last letter, and the next word starts right there.',
 uzun='''Meet a little bee in a green scarf. She flies over a meadow full of letters, and you draw her path with words!

Easy to learn, hard to master:
• Your word starts on the letter where the bee is sitting.
• Drag across neighboring hexagons; the letters you cross turn to honey.
• The bee stays on the last letter, and the next word starts there.
• Visit every flower before you run out of flights.

EVERY LEVEL IS A REAL PUZZLE
Short word or long word? Where should it end? The wrong last letter can trap you, and the right word can pick up three flowers at once.

WHAT GROWS IN THE MEADOW
• Sealed cells: fly past to crack the wax
• Picky buds: they want words of 5 letters or more
• Golden pollen: stands for any letter
• Lilies: your word has to end right on them
• Evening blooms: now open, now closed
• The hive: finish your last word here

THE DAILY LETTER
The queen sends you a letter every day. It hides a secret word: find it before all its letters open and earn a bigger reward. Come back daily to grow your streak!

YOUR OWN BEE VILLAGE
Build and decorate a new home for every meadow you reach, and collect more dew each morning. 14 bee medals are waiting for you.

LONG FLIGHT AND LETTER COMB
Beat your best on an endless meadow under the moon. Find different words for every letter and fill your comb with honey.

• Hundreds of levels across 25 flower meadows
• English, German, Spanish and Turkish, each with its own levels
• No timers, no lives, no waiting
• Larger text option
• Plays offline

Happy flying!''',
 nt='''• Daily Letter: a new secret word every day, with a streak and growing rewards
• Hive Village: build and decorate a home for every meadow you reach
• Morning Dew: a small gift each day
• Two new flowers: the lily and the evening bloom
• Hundreds of new levels in 10 new meadows
• German and Spanish, plus a larger text option'''),
'de':dict(play=['de-DE'],app=['de-DE'],ad='Winged Words: Wörterspiel',alt='Buchstaben verbinden mit Biene',ank='wortsuche,rätsel,wortspiel,gehirn,denkspiel,offline,kreuzwort,täglich,honig,wabe,suchen,puzzle',
 kisa='Flieg von Buchstabe zu Buchstabe und besuche jede Blume! Ein neues Worträtsel.',
 tan='Eine kleine Biene, eine Wiese voller Buchstaben: Dein nächstes Wort beginnt dort, wo das letzte endet. Erreichst du alle Blumen?',
 uzun='''Das ist unsere kleine Biene mit dem grünen Schal. Sie fliegt über eine Wiese voller Buchstaben, und du zeichnest ihren Weg mit Wörtern!

Leicht zu lernen, schwer zu meistern:
• Dein Wort beginnt mit dem Buchstaben, auf dem die Biene sitzt.
• Ziehe über benachbarte Waben; die Buchstaben auf dem Weg werden zu Honig.
• Die Biene bleibt auf dem letzten Buchstaben, dort beginnt das nächste Wort.
• Besuche alle Blumen, bevor dir die Flüge ausgehen.

JEDES LEVEL IST EIN ECHTES RÄTSEL
Kurzes oder langes Wort? Und wo soll es enden? Der falsche Endbuchstabe führt in die Sackgasse, das richtige Wort sammelt drei Blumen auf einmal.

WAS AUF DER WIESE WÄCHST
• Versiegelte Waben: Flieg daran vorbei, dann bricht das Wachs
• Wählerische Knospen: Sie wollen Wörter ab 5 Buchstaben
• Goldpollen: steht für jeden Buchstaben
• Lilien: Dein Wort muss genau auf ihnen enden
• Abendblüten: mal offen, mal geschlossen
• Der Bienenstock: Beende hier dein letztes Wort

DER BRIEF DES TAGES
Die Königin schickt dir jeden Tag einen Brief mit einem geheimen Wort. Finde es, bevor alle Buchstaben offen sind, und die Belohnung wird größer.

DEIN EIGENES BIENENDORF
Baue und schmücke für jede erreichte Wiese ein neues Haus und sammle jeden Morgen mehr Tau. 14 Bienenorden warten auf dich.

LANGER FLUG UND BUCHSTABENWABE
Brich deinen Rekord auf einer endlosen Wiese im Mondlicht und finde zu jedem Buchstaben neue Wörter.

• Hunderte Level auf 25 Blumenwiesen
• Deutsch, Englisch, Spanisch und Türkisch, jeweils mit eigenen Levels
• Kein Zeitdruck, keine Leben, kein Warten
• Größere Schrift einstellbar
• Offline spielbar

Guten Flug!''',
 nt='''• Jetzt auf Deutsch: eigenes Wörterbuch und Hunderte Level
• Brief des Tages: jeden Tag ein neues geheimes Wort und wachsende Belohnungen
• Bienendorf: Baue und schmücke Häuser für jede erreichte Wiese
• Morgentau: jeden Tag ein kleines Geschenk
• Zwei neue Blumen: Lilie und Abendblüte
• Größere Schrift einstellbar'''),
'es':dict(play=['es-ES','es-419'],app=['es-ES','es-MX'],ad='Winged Words: Juego de letras',alt='Juego de palabras con abejas',ank='sopa,crucigrama,puzle,mente,vocabulario,buscar,diario,sin internet,cerebro,panal,miel,unir,conectar',
 kisa='¡Vuela de letra en letra y visita todas las flores! Un juego de palabras nuevo.',
 tan='Una abejita y una pradera llena de letras: tu próxima palabra empieza donde terminó la anterior. ¿Llegarás a todas las flores?',
 uzun='''Esta es nuestra abejita del pañuelo verde. Vuela sobre una pradera llena de letras, ¡y tú dibujas su camino con palabras!

Fácil de aprender, difícil de dominar:
• Tu palabra empieza por la letra donde está la abeja.
• Arrastra por hexágonos vecinos; las letras que cruzas se vuelven miel.
• La abeja se queda en la última letra y ahí empieza la siguiente palabra.
• Visita todas las flores antes de quedarte sin vuelos.

CADA NIVEL ES UN VERDADERO RETO
¿Palabra corta o larga? ¿Dónde conviene terminar? La última letra equivocada te deja atrapado; la palabra correcta recoge tres flores a la vez.

QUÉ CRECE EN LA PRADERA
• Celdas selladas: pasa a su lado para romper la cera
• Capullos exigentes: piden palabras de 5 letras o más
• Polen dorado: vale por cualquier letra
• Lirios: tu palabra debe terminar justo en ellos
• Flores nocturnas: ahora abiertas, ahora cerradas
• La colmena: termina aquí tu última palabra

LA CARTA DEL DÍA
La reina te envía una carta cada día con una palabra secreta. Encuéntrala antes de que se abran todas sus letras y ganarás un premio mayor.

TU PROPIO PUEBLO DE ABEJAS
Construye y decora una casa por cada pradera que alcances y recoge más rocío cada mañana. Te esperan 14 medallas.

VUELO LARGO Y PANAL DE LETRAS
Supera tu récord en una pradera infinita bajo la luna y encuentra palabras distintas para cada letra.

• Cientos de niveles en 25 praderas en flor
• Español, inglés, alemán y turco, cada idioma con sus propios niveles
• Sin tiempo, sin vidas, sin esperas
• Opción de texto más grande
• Se juega sin internet

¡Buen vuelo!''',
 nt='''• Ahora en español: diccionario propio y cientos de niveles
• Carta del Día: una palabra secreta nueva cada día, con premios que crecen
• Pueblo Colmena: construye y decora una casa por cada pradera
• Rocío Matinal: un pequeño regalo cada día
• Dos flores nuevas: el lirio y la flor nocturna
• Opción de texto más grande'''),
}
sinir=dict(ad=30,alt=30,ank=100,kisa=80,tan=170,uzun=4000,nt=500); kotu=False
for l,m in D.items():
    for k,n in sinir.items():
        if len(m[k])>n: print('UZUN',l,k,len(m[k]),n); kotu=True
    kel=[w for w in m['ank'].split(',')]; bas=(m['ad']+' '+m['alt']).lower()
    for w in kel:
        if w in bas.split() or kel.count(w)>1: print('TEKRAR',l,w)
    print(l,{k:len(m[k]) for k in sinir})
if kotu: sys.exit(1)
json.dump({'diller':{p:dict(title=m['ad'],shortDescription=m['kisa'],fullDescription=m['uzun'],gorsel=[f'play_{l}_{i}.jpg' for i in range(1,9)],kapak=f'one_cikan_{l}.png',ikon='play_ikon_512.png') for l,m in D.items() for p in m['play']}},open(Y+'/play/sayfa/vizir.json','w'),ensure_ascii=False,indent=1)
json.dump({p:m['nt'] for m in D.values() for p in m['play']},open(Y+'/play/sayfa/vizir_not.json','w'),ensure_ascii=False,indent=1)
json.dump({p:dict(ad=m['ad'],alt=m['alt'],ank=m['ank'],tan=m['tan'],ack=m['uzun'],yeni=m['nt']) for m in D.values() for p in m['app']},open(Y+'/metin/vizir.json','w'),ensure_ascii=False,indent=1)
with open(K+'magaza/metinler_11.md','w') as f:
    f.write('# Vızır 1.1 — mağaza metinleri (ÜRETİLMİŞ: tools/magaza/metin.py)\n')
    for l,m in D.items(): f.write(f"\n## {l}\n**Ad:** {m['ad']}\n**Alt başlık:** {m['alt']}\n**Anahtar kelimeler:** {m['ank']}\n**Kısa açıklama:** {m['kisa']}\n**Tanıtım:** {m['tan']}\n\n{m['uzun']}\n\n**Yenilikler:**\n{m['nt']}\n")
