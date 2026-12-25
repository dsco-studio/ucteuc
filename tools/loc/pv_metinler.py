# Arayuz metinleri: anahtar | tr | en | de | es | fr | pt | it   ->  Core/PVLoc.cs (URETILMIS, elle duzenleme)
import sys
DIL=['tr','en','de','es','fr','pt','it']; AD=['Türkçe','English','Deutsch','Español','Français','Português','Italiano']
M=[l for l in '''
ad|Pati Vapuru|Cat Ferry|Cat Ferry|Cat Ferry|Cat Ferry|Cat Ferry|Cat Ferry
oyna|OYNA|PLAY|SPIELEN|JUGAR|JOUER|JOGAR|GIOCA
bolum|Bölüm {0}|Level {0}|Level {0}|Nivel {0}|Niveau {0}|Nível {0}|Livello {0}
bolumB|BÖLÜM {0}|LEVEL {0}|LEVEL {0}|NIVEL {0}|NIVEAU {0}|NÍVEL {0}|LIVELLO {0}
bolumK|Bölüm {0}|Level {0}|Level {0}|Nivel {0}|Niv. {0}|Nível {0}|Livello {0}
zor|ZOR|HARD|SCHWER|DIFÍCIL|DIFFICILE|DIFÍCIL|DIFFICILE
cokzor|ÇOK ZOR|VERY HARD|SEHR SCHWER|MUY DIFÍCIL|TRÈS DIFFICILE|MUITO DIFÍCIL|MOLTO DIFFICILE
tamam|TAMAM|OK|OK|VALE|OK|OK|OK
devam|DEVAM|RESUME|WEITER|SEGUIR|REPRENDRE|CONTINUAR|RIPRENDI
ev|KEDİ SAHİLİ|CAT COVE|KATZENBUCHT|CALA GATUNA|CRIQUE AUX CHATS|ENSEADA DOS GATOS|BAIA DEI GATTI
mola|Mola|Paused|Pause|Pausa|Pause|Pausa|Pausa
geri.cik|Çıkmak için bir kez daha bas|Press back again to exit|Zum Beenden nochmal Zurück|Pulsa atrás otra vez para salir|Appuie encore sur Retour pour quitter|Toque em Voltar de novo para sair|Premi ancora Indietro per uscire
h.halat|Halatla bağlı eşi de öne gelmeli|Its roped partner must reach the front too|Der angeleinte Partner muss auch vorne sein|Su pareja atada también debe estar delante|Son partenaire attaché doit aussi être devant|O par amarrado também precisa estar na frente|Anche il compagno legato deve essere davanti
h.yolcuyok|Şu an onu bekleyen yolcu yok|No passengers waiting for it right now|Gerade wartet niemand auf diese Fähre|Ahora mismo nadie espera este ferri|Personne n’attend ce ferry pour l’instant|Ninguém espera esta balsa agora|Nessuno aspetta questo traghetto ora
h.kaptan|Kaptan Tekir düdüğü çaldı, herkes uyandı!|Captain Tabby blew the horn, everyone's awake!|Käpt’n Tabby hat gehupt, alle sind wach!|¡El capitán Tabby tocó la bocina, todos despiertos!|Le capitaine Tabby a klaxonné, tout le monde est réveillé !|O capitão Tabby buzinou, todos acordaram!|Capitan Tabby ha suonato, tutti svegli!
og.1|Vapura dokun! Kendi rengindeki kedileri toplasın.|Tap a ferry! It picks up cats of its own color.|Tippe auf eine Fähre! Sie holt Katzen ihrer Farbe ab.|¡Toca un ferri! Recoge gatos de su color.|Touche un ferry ! Il embarque les chats de sa couleur.|Toque numa balsa! Ela busca gatos da sua cor.|Tocca un traghetto! Raccoglie i gatti del suo colore.
og.2|Dolan vapur düdüğünü çalıp gider. Sıradakini gönder!|A full ferry honks and sails away. Send the next one!|Volle Fähren hupen und fahren ab. Schick die nächste!|El ferri lleno pita y se va. ¡Envía el siguiente!|Un ferry plein klaxonne et s’en va. Envoie le suivant !|A balsa cheia buzina e parte. Mande a próxima!|Il traghetto pieno suona e parte. Manda il prossimo!
og.3|Dolmayan vapur aşağıdaki bağlama yerinde bekler.|A ferry that isn't full waits at a mooring below.|Eine nicht volle Fähre wartet unten am Anleger.|El ferri que no se llena espera en un amarre de abajo.|Un ferry non plein attend à un ponton en bas.|A balsa que não encheu espera na vaga abaixo.|Il traghetto non pieno aspetta a un ormeggio in basso.
og.4|Bekleyen vapura dokunup yeniden gönder. Yerler dolarsa bölüm biter!|Tap a waiting ferry to send it again. Run out of moorings and you lose!|Tippe auf eine wartende Fähre, um sie erneut zu schicken. Ohne freien Anleger verlierst du!|Toca un ferri en espera para enviarlo otra vez. ¡Sin amarres libres, pierdes!|Touche un ferry en attente pour le renvoyer. Plus de ponton libre, c’est perdu !|Toque numa balsa à espera para enviá-la de novo. Sem vagas livres, você perde!|Tocca un traghetto in attesa per rimandarlo. Senza ormeggi liberi, hai perso!
kz.baslik0|Harika!|Wonderful!|Wunderbar!|¡Genial!|Génial !|Incrível!|Fantastico!
kz.baslik1|Miyavtastik!|Meow-velous!|Miau-tastisch!|¡Miauravilloso!|Miaou-gnifique !|Miau-ravilhoso!|Miao-viglioso!
kz.baslik2|Tam Yol İleri!|Full Steam Ahead!|Volle Kraft voraus!|¡A toda máquina!|En avant toute !|A todo vapor!|Avanti tutta!
kz.tasindi|{0} kedi karşıya geçti|{0} cats made it across|{0} Katzen sind drüben|{0} gatos cruzaron|{0} chats ont traversé|{0} gatos atravessaram|{0} gatti sono arrivati
kz.yapi|Kedi Sahili'ne sıradaki|Next for Cat Cove|Als Nächstes für die Katzenbucht|Lo próximo para Cala Gatuna|Prochain ajout à la crique|Próximo item da enseada|Il prossimo per la baia
kz.yapihazir|Yeni yapı kurulmaya hazır!|Ready to build something new!|Neues kann gebaut werden!|¡Listo para construir!|Prêt à construire !|Pronto para construir!|Pronto per costruire!
kz.iki|2 KAT|DOUBLE|DOPPELT|DOBLE|DOUBLER|DOBRO|RADDOPPIA
kz.sonraki|DEVAM|NEXT|WEITER|SIGUIENTE|SUIVANT|PRÓXIMO|AVANTI
kz.insa|KUR|BUILD|BAUEN|CONSTRUIR|CONSTRUIRE|CONSTRUIR|COSTRUISCI
kb.baslik|Yer Kalmadı|No Moorings Left|Kein Anleger frei|Sin amarres|Plus de place|Sem vagas|Ormeggi pieni
kb.metin|Bir bağlama yeri daha açıp kaldığın yerden sürdür.|Open one more mooring and carry on from here.|Öffne einen weiteren Anleger und mach hier weiter.|Abre otro amarre y sigue desde aquí.|Ouvre un ponton de plus et continue d’ici.|Abra mais uma vaga e continue daqui.|Apri un altro ormeggio e continua da qui.
kb.kalan|{0} kedi kaldı|{0} cats left|Noch {0} Katzen|Quedan {0} gatos|Encore {0} chats|Faltam {0} gatos|Mancano {0} gatti
kb.video|+1 YER|+1 MOORING|+1 ANLEGER|+1 AMARRE|+1 PONTON|+1 VAGA|+1 ORMEGGIO
kb.ek|+1 YER|+1 MOORING|+1 ANLEGER|+1 AMARRE|+1 PONTON|+1 VAGA|+1 ORMEGGIO
kb.yeniden|YENİDEN|RETRY|NEUSTART|REINTENTAR|RÉESSAYER|TENTAR DE NOVO|RIPROVA
ayarlar|Ayarlar|Settings|Einstellungen|Ajustes|Réglages|Ajustes|Impostazioni
ayar.dil|Dil|Language|Sprache|Idioma|Langue|Idioma|Lingua
ayar.hatirlat|Akşam hatırlatması|Evening reminder|Abend-Erinnerung|Recordatorio nocturno|Rappel du soir|Lembrete noturno|Promemoria serale
ayar.renkkoru|Renk işaretleri|Color symbols|Farbsymbole|Símbolos de color|Symboles de couleur|Símbolos de cor|Simboli dei colori
ayar.sakin|Hareketi azalt|Reduce motion|Weniger Bewegung|Reducir movimiento|Réduire les animations|Reduzir movimento|Riduci movimento
ayar.geriyukle|Geri yükle|Restore|Wiederherstellen|Restaurar|Restaurer|Restaurar|Ripristina
ayar.destek|Destek|Support|Hilfe|Ayuda|Aide|Suporte|Assistenza
ayar.gizlilik|Gizlilik|Privacy|Datenschutz|Privacidad|Confidentialité|Privacidade|Privacy
ayar.reklamtercih|Reklam tercihleri|Ad choices|Anzeigenwahl|Anuncios|Choix des pubs|Anúncios|Scelte annunci
gece.ad|Gece Seferi|Night Sailing|Nachtfahrt|Travesía nocturna|Traversée de nuit|Travessia noturna|Traversata notturna
gece.metin|Her gün tek bir gece vapuru kalkar. Serin büyüdükçe balığın da artar!|One night ferry sails each day. The longer your streak, the more fish you earn!|Jeden Tag fährt eine Nachtfähre. Je länger deine Serie, desto mehr Fische!|Cada día zarpa un ferri nocturno. ¡Cuanto más larga tu racha, más peces!|Un ferry de nuit part chaque jour. Plus ta série dure, plus tu gagnes de poissons !|Todo dia parte uma balsa noturna. Quanto maior a sequência, mais peixes!|Ogni giorno parte un traghetto notturno. Più lunga la serie, più pesci!
gece.kalk|KALK|SET SAIL|ABLEGEN|ZARPAR|LARGUER|ZARPAR|SALPA
gece.tamam|Bu geceki sefer tamam. Yarın yine kalkıyoruz!|Tonight's sailing is done. We leave again tomorrow!|Die heutige Fahrt ist geschafft. Morgen geht es weiter!|La travesía de hoy está hecha. ¡Mañana zarpamos otra vez!|La traversée de ce soir est faite. On repart demain !|A travessia de hoje está feita. Amanhã tem mais!|La traversata di oggi è fatta. Domani si riparte!
gece.seri|{0} gecelik seri|{0}-night streak|Serie: {0} Nächte|Racha: {0} noches|Série : {0} nuits|Sequência: {0} noites|Serie: {0} notti
gece.serisiz|Seriye bu gece başla|Start your streak tonight|Starte heute deine Serie|Empieza tu racha hoy|Commence ta série ce soir|Comece sua sequência hoje|Inizia la serie stasera
gece.bitti|Karşı kıyının ışıkları yandı!|The far shore is all lit up!|Das andere Ufer leuchtet!|¡La otra orilla se ha iluminado!|L’autre rive s’illumine !|A outra margem se iluminou!|L’altra riva si è illuminata!
sandik.ad|Balıkçı Sandığı|Fisherman's Crate|Fischerkiste|Caja del pescador|Caisse du pêcheur|Caixa do pescador|Cassa del pescatore
sandik.metin|Balıkçı Reis bugünkü payını iskeleye bıraktı.|The old fisherman left today's share at the pier.|Der alte Fischer hat deinen Anteil am Pier gelassen.|El viejo pescador dejó tu parte en el muelle.|Le vieux pêcheur a laissé ta part au quai.|O velho pescador deixou sua parte no cais.|Il vecchio pescatore ha lasciato la tua parte al molo.
sandik.al|AL|TAKE IT|NEHMEN|COGER|PRENDRE|PEGAR|PRENDI
sandik.gun|{0}. gün|Day {0}|Tag {0}|Día {0}|Jour {0}|Dia {0}|Giorno {0}
defter|Seyir Defteri|Captain's Log|Logbuch|Bitácora|Journal de bord|Diário de bordo|Diario di bordo
df.0|Acemi Tayfa|Deckhand|Matrose|Grumete|Matelot|Marujo|Mozzo
df.1|Dümenci|Helmsman|Steuermann|Timonel|Timonier|Timoneiro|Timoniere
df.2|Kaptan|Captain|Kapitän|Capitán|Capitaine|Capitão|Capitano
df.3|Usta Kaptan|Master Captain|Meisterkapitän|Capitán maestro|Maître capitaine|Capitão mestre|Capitano esperto
df.4|Amiral|Admiral|Admiral|Almirante|Amiral|Almirante|Ammiraglio
df.5|İlk Yolcular|First Riders|Erste Gäste|Primeros viajeros|Premiers passagers|Primeiros viajantes|Primi passeggeri
df.6|Dolu İskele|Busy Pier|Voller Pier|Muelle lleno|Quai bondé|Cais cheio|Molo affollato
df.7|Kedi Denizi|Sea of Cats|Katzenmeer|Mar de gatos|Mer de chats|Mar de gatos|Mare di gatti
df.8|Rüzgâr Arkanda|Tailwind|Rückenwind|Viento a favor|Vent arrière|Vento a favor|Vento in poppa
df.9|Durdurulamaz|Unstoppable|Unaufhaltsam|Imparable|Inarrêtable|Imparável|Inarrestabile
df.10|İlk Mahalle|First Quarter|Erstes Viertel|Primer barrio|Premier quartier|Primeiro bairro|Primo quartiere
df.11|Sahil Mimarı|Shore Builder|Uferbaumeister|Arquitecto costero|Bâtisseur de côte|Arquiteto da costa|Architetto della riva
df.12|Gece Kuşu|Night Owl|Nachteule|Ave nocturna|Oiseau de nuit|Coruja|Nottambulo
df.13|Yedi Gece|Seven Nights|Sieben Nächte|Siete noches|Sept nuits|Sete noites|Sette notti
df.14|Ay Kaptanı|Moon Captain|Mondkapitän|Capitán lunar|Capitaine lunaire|Capitão da lua|Capitano della luna
hatirlat.b2|Kaptan Tekir seni özledi 🐾|Captain Tabby misses you 🐾|Käpt’n Tabby vermisst dich 🐾|El capitán Tabby te extraña 🐾|Le capitaine Tabby s’ennuie 🐾|O capitão Tabby sente sua falta 🐾|Capitan Tabby sente la tua mancanza 🐾
hatirlat.b3|Vapurlar boş bekliyor ⛴|The ferries are waiting empty ⛴|Die Fähren warten leer ⛴|Los ferris esperan vacíos ⛴|Les ferries attendent vides ⛴|As balsas esperam vazias ⛴|I traghetti aspettano vuoti ⛴
hatirlat.seri|{0} gecelik serin sürüyor. Bu geceki seferi kaçırma!|Your {0}-night streak is alive. Don't miss tonight's sailing!|Deine {0}-Nächte-Serie läuft. Verpass die heutige Fahrt nicht!|Tu racha de {0} noches sigue. ¡No pierdas la travesía de hoy!|Ta série de {0} nuits continue. Ne rate pas la traversée de ce soir !|Sua sequência de {0} noites continua. Não perca a travessia de hoje!|La tua serie di {0} notti continua. Non perdere la traversata di oggi!
hatirlat.yapi|Kedi Sahili'ndeki yeni yapı için {0} balık yeter!|Just {0} more fish for the next building in Cat Cove!|Nur noch {0} Fische bis zum nächsten Bau in der Katzenbucht!|¡Solo {0} peces más para la próxima obra en Cala Gatuna!|Plus que {0} poissons pour la prochaine construction !|Só faltam {0} peixes para a próxima construção!|Mancano solo {0} pesci per la prossima costruzione!
hatirlat.bolum|{0}. bölümdeki kediler hâlâ iskelede.|The cats on level {0} are still at the pier.|Die Katzen in Level {0} warten noch am Pier.|Los gatos del nivel {0} siguen en el muelle.|Les chats du niveau {0} sont encore au quai.|Os gatos do nível {0} ainda estão no cais.|I gatti del livello {0} sono ancora al molo.
hatirlat.metin|Kediler iskelede seni bekliyor. Vapurlar hazır!|The cats are waiting at the pier. The ferries are ready!|Die Katzen warten am Pier. Die Fähren sind bereit!|Los gatos te esperan en el muelle. ¡Los ferris están listos!|Les chats t’attendent au quai. Les ferries sont prêts !|Os gatos esperam no cais. As balsas estão prontas!|I gatti ti aspettano al molo. I traghetti sono pronti!
dukkan|Balıkçı|Fish Market|Fischmarkt|Pescadería|Poissonnerie|Peixaria|Pescheria
dk.paket|Kaptan Paketi|Captain's Pack|Kapitänspaket|Pack del capitán|Pack du capitaine|Pacote do capitão|Pacchetto capitano
dk.paketmetin|Reklamsız + 3 000 balık + her yardımcıdan 3|No ads + 3,000 fish + 3 of each helper|Werbefrei + 3.000 Fische + je 3 Helfer|Sin anuncios + 3000 peces + 3 de cada ayuda|Sans pubs + 3 000 poissons + 3 de chaque aide|Sem anúncios + 3.000 peixes + 3 de cada ajuda|Niente annunci + 3.000 pesci + 3 di ogni aiuto
dk.reklamsiz|Reklamsız|No Ads|Werbefrei|Sin anuncios|Sans pubs|Sem anúncios|Senza annunci
dk.video|{0} BALIK|{0} FISH|{0} FISCHE|{0} PECES|{0} POISSONS|{0} PEIXES|{0} PESCI
dk.not|Reklamsız sürümde ödüllü videolar isteğe bağlı kalır.|Optional reward videos stay available without ads.|Freiwillige Belohnungsvideos bleiben auch werbefrei verfügbar.|Los vídeos con premio opcionales siguen disponibles.|Les vidéos à récompense facultatives restent disponibles.|Vídeos com prêmio opcionais continuam disponíveis.|I video con premio facoltativi restano disponibili.
dk.eksik|Yeterli balığın yok|Not enough fish|Nicht genug Fische|No tienes suficientes peces|Pas assez de poissons|Peixes insuficientes|Pesci insufficienti
ro.metin|Bölüm aralarındaki reklamları kalıcı olarak kaldır.|Remove the ads between levels for good.|Entferne die Werbung zwischen den Levels dauerhaft.|Quita para siempre los anuncios entre niveles.|Supprime pour toujours les pubs entre les niveaux.|Remova para sempre os anúncios entre níveis.|Rimuovi per sempre gli annunci tra i livelli.
ev.eksik|{0} balık daha gerekli|You need {0} more fish|Dir fehlen {0} Fische|Te faltan {0} peces|Il te manque {0} poissons|Faltam {0} peixes|Ti mancano {0} pesci
mh.0|Moda|Moda|Moda|Moda|Moda|Moda|Moda
mh.1|Balat|Balat|Balat|Balat|Balat|Balat|Balat
mh.2|Emirgan|Emirgan|Emirgan|Emirgan|Emirgan|Emirgan|Emirgan
mh.3|Galata|Galata|Galata|Galata|Galata|Galata|Galata
mh.4|Adalar|The Islands|Die Inseln|Las Islas|Les Îles|As Ilhas|Le Isole
mh.5|Üsküdar|Üsküdar|Üsküdar|Üsküdar|Üsküdar|Üsküdar|Üsküdar
mh.once|Önce {0} tamamlanmalı|Finish {0} first|Zuerst {0} fertigstellen|Primero termina {0}|Termine d’abord {0}|Termine {0} primeiro|Prima completa {0}
mh.bitti|Bu mahalle artık kedilerin en sevdiği yer. Vapur yeni kıyıya kalkıyor!|The cats love this neighborhood now. The ferry sails for a new shore!|Die Katzen lieben dieses Viertel. Die Fähre fährt zu neuen Ufern!|A los gatos les encanta este barrio. ¡El ferri zarpa a otra orilla!|Les chats adorent ce quartier. Le ferry part vers un nouveau rivage !|Os gatos amam este bairro. A balsa parte para uma nova costa!|I gatti adorano questo quartiere. Il traghetto salpa verso una nuova riva!
mh.hepsi|Bütün Kedi Sahili tamam! Sen gerçek bir kaptansın.|All of Cat Cove is complete! You're a true captain.|Die ganze Katzenbucht ist fertig! Du bist ein echter Kapitän.|¡Toda Cala Gatuna está lista! Eres un verdadero capitán.|Toute la crique est terminée ! Tu es un vrai capitaine.|Toda a enseada está pronta! Você é um verdadeiro capitão.|Tutta la baia è completa! Sei un vero capitano.
mh.sonraki|YENİ KIYIYA|NEW SHORE|NEUES UFER|NUEVA ORILLA|NOUVEAU RIVAGE|NOVA COSTA|NUOVA RIVA
y.ad0|Kaptan Düdüğü|Captain's Horn|Kapitänshorn|Bocina del capitán|Corne du capitaine|Buzina do capitão|Corno del capitano
y.ad1|Ek İskele|Extra Mooring|Extra-Anleger|Amarre extra|Ponton en plus|Vaga extra|Ormeggio extra
y.ad2|Lodos|South Wind|Südwind|Viento del sur|Vent du sud|Vento sul|Scirocco
y.ad3|Balık Kovası|Fish Bucket|Fischeimer|Cubo de peces|Seau à poissons|Balde de peixes|Secchio di pesci
y.metin0|Sıranın neresinde olursa olsun istediğin vapuru kaldırır.|Launches any ferry, wherever it is in line.|Schickt jede beliebige Fähre los, egal wo sie steht.|Lanza cualquier ferri, esté donde esté en la fila.|Fait partir n’importe quel ferry de la file.|Lança qualquer balsa, onde quer que esteja na fila.|Fa partire qualsiasi traghetto della fila.
y.metin1|Bu bölüm için bir bağlama yeri daha ekler.|Adds one more mooring for this level.|Fügt in diesem Level einen Anleger hinzu.|Añade un amarre más en este nivel.|Ajoute un ponton pour ce niveau.|Adiciona mais uma vaga neste nível.|Aggiunge un ormeggio per questo livello.
y.metin2|Rüzgâr sıradaki vapurları karıştırır, öne işe yarayanları getirir.|The wind reshuffles the waiting ferries and brings useful ones forward.|Der Wind mischt die Fähren und bringt nützliche nach vorn.|El viento baraja los ferris y trae los útiles al frente.|Le vent mélange les ferries et avance les plus utiles.|O vento embaralha as balsas e traz as úteis para a frente.|Il vento mescola i traghetti e porta avanti quelli utili.
y.metin3|Seçtiğin vapuru, nerede olurlarsa olsunlar kendi kedileriyle doldurur.|Fills the ferry you pick with its cats, wherever they are.|Füllt die gewählte Fähre mit ihren Katzen, egal wo sie sind.|Llena el ferri elegido con sus gatos, estén donde estén.|Remplit le ferry choisi avec ses chats, où qu’ils soient.|Enche a balsa escolhida com seus gatos, onde estiverem.|Riempie il traghetto scelto con i suoi gatti, ovunque siano.
y.sec0|Kaldırmak istediğin vapura dokun|Tap the ferry you want to launch|Tippe auf die Fähre, die ablegen soll|Toca el ferri que quieras lanzar|Touche le ferry à faire partir|Toque na balsa que quer lançar|Tocca il traghetto da far partire
y.sec3|Doldurmak istediğin vapura dokun|Tap the ferry you want to fill|Tippe auf die Fähre, die gefüllt werden soll|Toca el ferri que quieras llenar|Touche le ferry à remplir|Toque na balsa que quer encher|Tocca il traghetto da riempire
y.kilit|{0}. bölümde açılır|Unlocks at level {0}|Ab Level {0}|Se abre en el nivel {0}|Débloqué au niveau {0}|Abre no nível {0}|Si sblocca al livello {0}
y.hediye|Sana {0} tane hediye!|Here are {0} for free!|{0} Stück geschenkt!|¡{0} de regalo!|{0} offerts !|{0} de presente!|{0} in regalo!
y.video|1 TANE AL|GET 1|1 HOLEN|OBTENER 1|OBTENIR 1|GANHAR 1|OTTIENI 1
y.enCok|Daha fazla iskele eklenemez|No room for more moorings|Kein Platz für weitere Anleger|No caben más amarres|Plus de place pour un ponton|Não cabem mais vagas|Non c’è posto per altri ormeggi
y.bos|Sırada karıştıracak vapur yok|No ferries left to shuffle|Keine Fähren zum Mischen|No quedan ferris que barajar|Aucun ferry à mélanger|Sem balsas para embaralhar|Nessun traghetto da mescolare
oge.semsiye|Şemsiyeli Kedi|Umbrella Cat|Schirmkatze|Gato con sombrilla|Chat au parasol|Gato de guarda-sol|Gatto con ombrello
oge.semsiyeM|Rengini gizler. En öne gelince şemsiyesini kapatır.|It hides its color until it reaches the front.|Sie verbirgt ihre Farbe, bis sie ganz vorn steht.|Oculta su color hasta llegar al frente.|Il cache sa couleur jusqu’à ce qu’il soit devant.|Esconde a cor até chegar à frente.|Nasconde il colore finché non è davanti.
oge.ortu|Örtülü Vapur|Covered Ferry|Verhüllte Fähre|Ferri cubierto|Ferry bâché|Balsa coberta|Traghetto coperto
oge.ortuM|Rengi ancak sırası öne gelince belli olur.|Its color shows only when it reaches the front of the line.|Die Farbe zeigt sich erst, wenn sie vorn in der Reihe ist.|Su color se ve solo al llegar al frente de la fila.|Sa couleur n’apparaît qu’en tête de file.|A cor só aparece quando chega à frente da fila.|Il colore appare solo in testa alla fila.
oge.turnike|Turnike|Turnstile|Drehkreuz|Torno|Tourniquet|Catraca|Tornello
oge.turnikeM|Bu iskele kapalı. Üzerindeki sayı kadar vapur dolup düdük çalınca açılır.|This pier is closed. It opens after that many full ferries honk.|Dieser Steg ist zu. Er öffnet, wenn so viele volle Fähren gehupt haben.|Este muelle está cerrado. Se abre cuando piten tantos ferris llenos.|Ce quai est fermé. Il s’ouvre après autant de ferries pleins.|Este cais está fechado. Abre depois que tantas balsas cheias buzinarem.|Questo molo è chiuso. Si apre dopo quel numero di traghetti pieni.
oge.halat|Halatlı Vapurlar|Roped Ferries|Vertäute Fähren|Ferris atados|Ferries attachés|Balsas amarradas|Traghetti legati
oge.halatM|İkisi de öne gelince birlikte kalkarlar.|They sail together once both are at the front.|Sie legen gemeinsam ab, sobald beide vorn sind.|Zarpan juntos cuando ambos están delante.|Ils partent ensemble quand les deux sont devant.|Partem juntas quando ambas estão na frente.|Partono insieme quando sono entrambi davanti.
oge.uyku|Uykucu Kedi|Sleepy Cat|Schlafkatze|Gato dormilón|Chat endormi|Gato dorminhoco|Gatto dormiglione
oge.uykuM|En öne gelince binmez, uyur. Dolan bir vapurun düdüğü onu uyandırır.|It naps at the front. A full ferry's horn wakes it up.|Sie schläft ganz vorn. Das Horn einer vollen Fähre weckt sie.|Duerme al frente. La bocina de un ferri lleno lo despierta.|Il dort devant. La corne d’un ferry plein le réveille.|Dorme na frente. A buzina de uma balsa cheia o acorda.|Dorme davanti. Il corno di un traghetto pieno lo sveglia.
oge.cift|İki Renkli Vapur|Two-Color Ferry|Zweifarbige Fähre|Ferri bicolor|Ferry bicolore|Balsa de duas cores|Traghetto bicolore
oge.kardes|Ayrılmaz Kardeşler|Inseparable Siblings|Unzertrennliche Geschwister|Hermanos inseparables|Frères inséparables|Irmãos inseparáveis|Fratelli inseparabili
oge.kardesM|Birlikte binerler. Vapurda ikisine birden yer yoksa beklerler.|They board together. If a ferry lacks room for both, they wait.|Sie steigen nur zusammen ein. Fehlt Platz für beide, warten sie.|Suben juntos. Si no hay sitio para los dos, esperan.|Ils montent ensemble. S’il n’y a pas deux places, ils attendent.|Embarcam juntos. Se não houver lugar para os dois, esperam.|Salgono insieme. Se non c’è posto per entrambi, aspettano.
oge.ciftM|Koltukların yarısı bir renge, yarısı diğerine ait.|Half its seats are for one color, half for the other.|Die Hälfte der Plätze gehört je einer Farbe.|La mitad de los asientos es de un color y la mitad del otro.|La moitié des places pour une couleur, la moitié pour l’autre.|Metade dos lugares é de uma cor, metade da outra.|Metà dei posti è di un colore, metà dell’altro.
oge.sis|Sis|Fog|Nebel|Niebla|Brouillard|Neblina|Nebbia
oge.sisM|Sisli iskelede yalnızca en öndeki iki kedi görünür.|On a foggy pier you only see the first two cats.|Am nebligen Steg siehst du nur die ersten zwei Katzen.|En un muelle con niebla solo ves los dos primeros gatos.|Sur un quai brumeux, on ne voit que les deux premiers chats.|Num cais com neblina, só se veem os dois primeiros gatos.|Su un molo nebbioso vedi solo i primi due gatti.
ad.notReady|Video henüz hazır değil, birazdan dene|No video ready yet, try again soon|Noch kein Video bereit, versuch es gleich noch mal|El vídeo aún no está listo, prueba en un momento|Pas encore de vidéo, réessaie bientôt|O vídeo ainda não está pronto, tente em breve|Nessun video pronto, riprova tra poco
iap.unavailable|Mağazaya şu an ulaşılamıyor|The store isn't available right now|Der Store ist gerade nicht erreichbar|La tienda no está disponible ahora|La boutique est indisponible pour le moment|A loja não está disponível agora|Il negozio non è disponibile ora
iap.done|Teşekkürler! Satın alma tamam|Thank you! Purchase complete|Danke! Kauf abgeschlossen|¡Gracias! Compra completada|Merci ! Achat terminé|Obrigado! Compra concluída|Grazie! Acquisto completato
iap.fail|Satın alma tamamlanamadı|The purchase didn't go through|Der Kauf wurde nicht abgeschlossen|La compra no se completó|L’achat n’a pas abouti|A compra não foi concluída|L’acquisto non è riuscito
iap.restored|Satın alımların geri yüklendi|Your purchases are restored|Käufe wiederhergestellt|Compras restauradas|Achats restaurés|Compras restauradas|Acquisti ripristinati
iap.none|Geri yüklenecek satın alma yok|No purchases to restore|Keine Käufe zum Wiederherstellen|No hay compras que restaurar|Aucun achat à restaurer|Nenhuma compra para restaurar|Nessun acquisto da ripristinare
paylas|Paylaş|Share|Teilen|Compartir|Partager|Compartilhar|Condividi
kopyalandi|Kopyalandı|Copied|Kopiert|Copiado|Copié|Copiado|Copiato
'''.strip().split('\n') if l]
def main(yol):
    r=[]; an=set()
    for l in M:
        p=l.split('|'); assert len(p)==8,(len(p),l[:60]); assert p[0] not in an,p[0]; an.add(p[0]); r.append('            { '+', '.join('"'+x.replace('\\','\\\\').replace('"','\\"')+'"' for x in p)+' },')
    s='''using System.Collections.Generic;
using UnityEngine;

namespace PatiVapuru
{
    // URETILMIS DOSYA: tools/loc/pv_metinler.py  (elle duzenleme)
    public static class PVLoc
    {
        public static readonly string[] Langs = { %s }; static readonly string[] adlar = { %s };
        static Dictionary<string, int> d;
        public static string Ad(string l) => adlar[System.Math.Max(0, System.Array.IndexOf(Langs, l))];
        public static string T(string k)
        {
            if (d == null) { d = new Dictionary<string, int>(); for (int i = 0; i < M.GetLength(0); i++) d[M[i, 0]] = i; }
            int s = System.Array.IndexOf(Langs, PVSave.lang); return d.TryGetValue(k, out var v) ? M[v, 1 + (s < 0 ? 1 : s)] : "#" + k;
        }
        public static string F(string k, params object[] a) => string.Format(T(k), a);
        public static string Cihaz()
        {
            switch (Application.systemLanguage) { case SystemLanguage.Turkish: return "tr"; case SystemLanguage.German: return "de"; case SystemLanguage.Spanish: return "es"; case SystemLanguage.French: return "fr"; case SystemLanguage.Portuguese: return "pt"; case SystemLanguage.Italian: return "it"; default: return "en"; }
        }

        static readonly string[,] M =
        {
%s
        };
    }
}
'''%(', '.join(f'"{x}"' for x in DIL),', '.join(f'"{x}"' for x in AD),'\n'.join(r)); open(yol,'w').write(s); print(len(M),'metin')
main(sys.argv[1])
