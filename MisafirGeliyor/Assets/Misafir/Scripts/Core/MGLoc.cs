using System.Collections.Generic;
using UnityEngine;

namespace MisafirGeliyor
{
    // URETILMIS DOSYA: tools/loc/mg_metinler.py  (elle duzenleme)
    public static class MGLoc
    {
        public static readonly string[] Langs = { "tr", "en", "de", "es", "fr", "pt", "it" }; static readonly string[] adlar = { "Türkçe", "English", "Deutsch", "Español", "Français", "Português", "Italiano" };
        static Dictionary<string, int> d;
        public static string Ad(string l) => adlar[System.Math.Max(0, System.Array.IndexOf(Langs, l))];
        public static string T(string k)
        {
            if (d == null) { d = new Dictionary<string, int>(); for (int i = 0; i < M.GetLength(0); i++) d[M[i, 0]] = i; }
            int s = System.Array.IndexOf(Langs, MGSave.lang); return d.TryGetValue(k, out var v) ? M[v, 1 + (s < 0 ? 1 : s)] : "#" + k;
        }
        public static string F(string k, params object[] a) => string.Format(T(k), a);
        public static string Cihaz()
        {
            switch (Application.systemLanguage) { case SystemLanguage.Turkish: return "tr"; case SystemLanguage.German: return "de"; case SystemLanguage.Spanish: return "es"; case SystemLanguage.French: return "fr"; case SystemLanguage.Portuguese: return "pt"; case SystemLanguage.Italian: return "it"; default: return "en"; }
        }

        static readonly string[,] M =
        {
            { "ad", "Misafir Geliyor!", "Guests Are Coming!", "Besuch kommt!", "¡Vienen visitas!", "Les invités arrivent !", "A visita chegou!", "Arrivano ospiti!" },
            { "oyna", "TOPARLA", "TIDY UP", "AUFRÄUMEN", "A ORDENAR", "RANGER", "ARRUMAR", "RIORDINA" },
            { "bolum", "Bölüm {0}", "Level {0}", "Level {0}", "Nivel {0}", "Niveau {0}", "Nível {0}", "Livello {0}" },
            { "bolumK", "Bölüm {0}", "Level {0}", "Level {0}", "Nivel {0}", "Niv. {0}", "Nível {0}", "Livello {0}" },
            { "gelen0", "Komşu geliyor", "A neighbor is coming", "Nachbarn kommen", "Viene un vecino", "Un voisin arrive", "Vem um vizinho", "Arriva un vicino" },
            { "gelen1", "Kaynana geliyor!", "Mother-in-law alert!", "Schwiegermutter kommt!", "¡Viene la suegra!", "Belle-maman arrive !", "A sogra vem aí!", "Arriva la suocera!" },
            { "gelen2", "Sülale geliyor!", "The whole family!", "Die ganze Sippe kommt!", "¡Viene toda la familia!", "Toute la famille !", "Vem a família toda!", "Arriva tutto il parentado!" },
            { "tamam", "TAMAM", "OK", "OK", "VALE", "OK", "OK", "OK" },
            { "devam", "DEVAM", "RESUME", "WEITER", "SEGUIR", "REPRENDRE", "CONTINUAR", "RIPRENDI" },
            { "ev", "APARTMAN", "BUILDING", "WOHNHAUS", "EDIFICIO", "IMMEUBLE", "PRÉDIO", "PALAZZO" },
            { "mola", "Mola", "Paused", "Pause", "Pausa", "Pause", "Pausa", "Pausa" },
            { "geri.cik", "Çıkmak için bir kez daha bas", "Press back again to exit", "Zum Beenden nochmal Zurück", "Pulsa atrás otra vez para salir", "Appuie encore sur Retour pour quitter", "Toque em Voltar de novo para sair", "Premi ancora Indietro per uscire" },
            { "dolap.dolu", "Dolapta yer kalmadı!", "The closet is full!", "Der Schrank ist voll!", "¡El armario está lleno!", "Le placard est plein !", "O armário está cheio!", "L'armadio è pieno!" },
            { "dolap.bos", "Dolap zaten boş", "The closet is already empty", "Der Schrank ist schon leer", "El armario ya está vacío", "Le placard est déjà vide", "O armário já está vazio", "L'armadio è già vuoto" },
            { "anne.bulur0", "Burada işte! Gelirsem ben bulurum demedim mi?", "Right here! Didn't I say I'd find it?", "Hier! Hab ich nicht gesagt, ich finde es?", "¡Aquí está! ¿No dije que lo encontraría?", "Juste là ! Je t'avais dit que je trouverais !", "Bem aqui! Não falei que eu achava?", "Eccolo! Non avevo detto che lo trovavo?" },
            { "anne.bulur1", "Gözünün önünde duruyor yavrum.", "It's right under your nose, dear.", "Direkt vor deiner Nase, Schatz.", "Lo tienes delante de las narices, cielo.", "C'est sous ton nez, mon trésor.", "Está na sua cara, meu bem.", "Ce l'hai sotto il naso, tesoro." },
            { "anne.bulur2", "Bak, orada! Biraz dikkatli baksan…", "Look, there! If only you looked properly…", "Da! Wenn du nur richtig gucken würdest…", "¡Mira, ahí! Si miraras bien…", "Regarde, là ! Si tu cherchais mieux…", "Olha ali! Se procurasse direito…", "Guarda, lì! Se cercassi meglio…" },
            { "anne.bulur3", "Ben olmasam bu evde ne yapacaksınız?", "What would you all do without me?", "Was würdet ihr nur ohne mich machen?", "¿Qué haríais en esta casa sin mí?", "Que feriez-vous sans moi ?", "O que vocês fariam sem mim?", "Cosa fareste senza di me?" },
            { "og.1", "Misafir yolda! Sepetlerin istediği eşyalara dokun.", "Guests are on the way! Tap the items the baskets want.", "Besuch ist unterwegs! Tippe auf das, was die Körbe wollen.", "¡Vienen visitas! Toca lo que piden las cestas.", "Des invités arrivent ! Touche ce que veulent les paniers.", "A visita vem aí! Toque no que as cestas pedem.", "Arrivano ospiti! Tocca ciò che vogliono i cesti." },
            { "og.2", "Aferin! Sepet dolunca yenisi gelir.", "Well done! A full basket makes way for a new one.", "Super! Ist ein Korb voll, kommt ein neuer.", "¡Muy bien! Al llenarse una cesta, llega otra.", "Bravo ! Un panier plein laisse place à un autre.", "Muito bem! Cesta cheia, vem outra.", "Bravo! Pieno un cesto, ne arriva un altro." },
            { "og.3", "Sepeti olmayan eşya dolaba tıkılır. Dolabı doldurma!", "Items with no basket get stuffed in the closet. Don't fill it up!", "Was keinen Korb hat, landet im Schrank. Mach ihn nicht voll!", "Lo que no tiene cesta va al armario. ¡No lo llenes!", "Sans panier, l'objet finit au placard. Ne le remplis pas !", "O que não tem cesta vai para o armário. Não encha!", "Ciò che non ha un cesto finisce nell'armadio. Non riempirlo!" },
            { "og.4", "Harikasın! Üstünde eşya olanı alamazsın, önce üstünü topla.", "You're great! Buried items need the top ones cleared first.", "Klasse! Verdeckte Sachen erst freiräumen.", "¡Genial! Lo que está debajo: quita antes lo de encima.", "Génial ! Ce qui est dessous : dégage d'abord le dessus.", "Ótimo! O que está embaixo: tire antes o de cima.", "Grande! Ciò che sta sotto: togli prima ciò che è sopra." },
            { "og.kaynana", "Eyvah, kaynana! Bavulu dolabın bir gözünü kaptı bile.", "Oh no, mother-in-law! Her suitcase already took a closet spot.", "Oje, Schwiegermutter! Ihr Koffer belegt schon ein Schrankfach.", "¡Ay, la suegra! Su maleta ya ocupa un hueco del armario.", "Oh non, belle-maman ! Sa valise prend déjà une case.", "Ai, a sogra! A mala dela já ocupou um espaço.", "Oh no, la suocera! La sua valigia occupa già un posto." },
            { "g.ad0", "Anne Terliği", "Mom's Slipper", "Mamas Pantoffel", "Chancla de mamá", "Chausson de maman", "Chinelo da mãe", "Ciabatta di mamma" },
            { "g.ad1", "Halı Altı", "Under the Rug", "Unter den Teppich", "Bajo la alfombra", "Sous le tapis", "Debaixo do tapete", "Sotto il tappeto" },
            { "g.ad2", "Süpürge", "Vacuum", "Staubsauger", "Aspiradora", "Aspirateur", "Aspirador", "Aspirapolvere" },
            { "g.ad3", "Anne Bulur", "Mom Finds It", "Mama findet's", "Mamá lo encuentra", "Maman trouve", "Mamãe acha", "Mamma lo trova" },
            { "g.metin0", "Terlik uçar, yığın karışır. Lazım olanlar üste gelir.", "The slipper flies and shuffles the pile. What you need comes to the top.", "Der Pantoffel fliegt und mischt den Haufen. Was du brauchst, kommt nach oben.", "La chancla vuela y revuelve el montón. Lo que necesitas sube arriba.", "Le chausson vole et mélange le tas. Ce qu'il te faut remonte.", "O chinelo voa e mistura a pilha. O que você precisa vem para cima.", "La ciabatta vola e mescola il mucchio. Ciò che serve sale in cima." },
            { "g.metin1", "Dolaptaki her şey halının altına. Kimse görmez.", "Sweep everything from the closet under the rug. Nobody will notice.", "Alles aus dem Schrank unter den Teppich. Merkt keiner.", "Todo lo del armario, bajo la alfombra. Nadie lo verá.", "Tout le placard sous le tapis. Personne ne verra rien.", "Tudo do armário para debaixo do tapete. Ninguém vê.", "Tutto dall'armadio a sotto il tappeto. Nessuno lo vedrà." },
            { "g.metin2", "Bir sepetin bütün eksiklerini tek seferde çeker.", "Sucks up everything one basket still needs.", "Saugt alles ein, was einem Korb noch fehlt.", "Aspira todo lo que le falta a una cesta.", "Aspire tout ce qui manque à un panier.", "Aspira tudo o que falta em uma cesta.", "Aspira tutto ciò che manca a un cesto." },
            { "g.metin3", "Bulamadığın eşyayı anne bulur. Hep bulur.", "Can't find it? Mom will. She always does.", "Du findest es nicht? Mama schon. Immer.", "¿No lo encuentras? Mamá sí. Siempre.", "Tu ne trouves pas ? Maman, si. Toujours.", "Não acha? A mamãe acha. Sempre.", "Non lo trovi? La mamma sì. Sempre." },
            { "g.hediye", "Hediyen: {0} tane!", "A gift for you: {0}!", "Geschenk für dich: {0}!", "¡Regalo para ti: {0}!", "Cadeau pour toi : {0} !", "Presente para você: {0}!", "Un regalo per te: {0}!" },
            { "g.video", "1 TANE KAZAN", "GET 1 FREE", "1 GRATIS HOLEN", "CONSIGUE 1 GRATIS", "1 GRATUIT", "GANHE 1 GRÁTIS", "1 GRATIS" },
            { "yorum.kaynana0", "Hımm… Perdeler biraz tozlu sanki.", "Hmm… Those curtains look a bit dusty.", "Hmm… Die Vorhänge sind etwas staubig.", "Mmm… Esas cortinas tienen polvo.", "Hmm… Ces rideaux sont un peu poussiéreux.", "Hum… Essas cortinas estão com pó.", "Mmm… Quelle tende sono impolverate." },
            { "yorum.kaynana1", "Benim oğlum daha derli toplu evde büyüdü.", "My son grew up in a tidier home.", "Mein Sohn ist ordentlicher aufgewachsen.", "Mi hijo creció en una casa más ordenada.", "Mon fils a grandi dans plus propre.", "Meu filho cresceu em casa mais arrumada.", "Mio figlio è cresciuto in una casa più ordinata." },
            { "yorum.kaynana2", "Fena değil. Beklediğimden iyi.", "Not bad. Better than I expected.", "Nicht schlecht. Besser als erwartet.", "No está mal. Mejor de lo que esperaba.", "Pas mal. Mieux que je ne pensais.", "Nada mal. Melhor do que eu esperava.", "Non male. Meglio di quanto pensassi." },
            { "yorum.kaynana3", "Şu dolabı bir açayım bakayım…", "Let me just open that closet…", "Lass mich mal den Schrank öffnen…", "A ver, voy a abrir ese armario…", "Voyons un peu dans ce placard…", "Deixa eu abrir esse armário…", "Fammi aprire un attimo quell'armadio…" },
            { "yorum.kaynana4", "Aa, maşallah! Kim yardım etti sana?", "My, my! Who helped you with this?", "Na so was! Wer hat dir geholfen?", "¡Vaya, vaya! ¿Quién te ha ayudado?", "Tiens, tiens ! Qui t'a aidé ?", "Olha só! Quem te ajudou?", "Ma guarda! Chi ti ha aiutato?" },
            { "yorum.kaynana5", "Halının altına da bakacağım, haberin olsun.", "I'll be checking under the rug too, you know.", "Unter den Teppich schaue ich auch noch.", "También miraré debajo de la alfombra.", "Je vais aussi regarder sous le tapis.", "Vou olhar debaixo do tapete também.", "Guarderò anche sotto il tappeto, eh." },
            { "yorum.teyze0", "Ay ne güzel olmuş, ellerine sağlık!", "Oh, how lovely! Well done, dear!", "Ach, wie schön! Gut gemacht!", "¡Ay, qué bonito! ¡Bien hecho!", "Oh, que c'est joli ! Bravo !", "Ai, que lindo! Parabéns!", "Oh, che bello! Bravissimi!" },
            { "yorum.teyze1", "Baklava getirdim, tabak var mı?", "I brought baklava, got a plate?", "Ich hab Baklava dabei, hast du Teller?", "He traído baklava, ¿tienes un plato?", "J'ai apporté du baklava, une assiette ?", "Trouxe baklava, tem prato?", "Ho portato la baklava, hai un piatto?" },
            { "yorum.teyze2", "Beş dakika oturup kalkacağım.", "I'll only stay five minutes.", "Ich bleibe nur fünf Minuten.", "Solo me quedo cinco minutos.", "Je ne reste que cinq minutes.", "Fico só cinco minutinhos.", "Resto solo cinque minuti." },
            { "yorum.teyze3", "Çay varsa bir bardak içerim.", "If there's tea, I'll have a glass.", "Wenn es Tee gibt, nehm ich ein Glas.", "Si hay té, me tomo un vasito.", "S'il y a du thé, j'en prends un verre.", "Se tiver chá, aceito um copinho.", "Se c'è del tè, ne prendo un bicchiere." },
            { "yorum.teyze4", "Yerlerde yemek yenir vallahi!", "You could eat off this floor!", "Hier kann man ja vom Boden essen!", "¡Se podría comer en el suelo!", "On pourrait manger par terre !", "Dá para comer no chão!", "Si potrebbe mangiare per terra!" },
            { "yorum.teyze5", "Sen beni bir de evde gör, benimki savaş alanı.", "You should see my place, it's a battlefield.", "Bei mir sieht es aus wie auf dem Schlachtfeld.", "Si vieras mi casa, es un campo de batalla.", "Chez moi, c'est un champ de bataille.", "Minha casa é um campo de batalha.", "Casa mia è un campo di battaglia." },
            { "yorum.amca0", "Karpuz getirdim, dolapta yer var mı?", "I brought a watermelon. Any room in the fridge?", "Ich hab eine Melone dabei. Platz im Kühlschrank?", "Traje una sandía. ¿Hay sitio en la nevera?", "J'ai apporté une pastèque. De la place au frigo ?", "Trouxe uma melancia. Cabe na geladeira?", "Ho portato un'anguria. C'è posto in frigo?" },
            { "yorum.amca1", "Kumanda nerede? Maç başlıyor!", "Where's the remote? The match is starting!", "Wo ist die Fernbedienung? Das Spiel beginnt!", "¿Y el mando? ¡Empieza el partido!", "Où est la télécommande ? Le match commence !", "Cadê o controle? O jogo vai começar!", "Dov'è il telecomando? Inizia la partita!" },
            { "yorum.amca2", "Oh be, mis gibi olmuş.", "Ahh, spick and span.", "Ah, blitzblank.", "Ahh, reluciente.", "Ahh, impeccable.", "Ahh, tinindo.", "Ahh, uno specchio." },
            { "yorum.amca3", "Ayakkabıları çıkarayım mı?", "Should I take my shoes off?", "Soll ich die Schuhe ausziehen?", "¿Me quito los zapatos?", "J'enlève mes chaussures ?", "Tiro os sapatos?", "Mi tolgo le scarpe?" },
            { "yorum.amca4", "Bizim hanım görmesin, hemen kıyaslar.", "Don't let my wife see this, she'll compare.", "Zeig das bloß nicht meiner Frau!", "Que no lo vea mi mujer, que compara.", "Que ma femme ne voie pas ça !", "Que minha mulher não veja isso!", "Che mia moglie non lo veda!" },
            { "yorum.amca5", "Yemekte ne var?", "So, what's for dinner?", "Und, was gibt's zu essen?", "¿Y qué hay de cenar?", "Alors, on mange quoi ?", "E o que tem para o jantar?", "Allora, cosa si mangia?" },
            { "yorum.cocuk0", "Oyuncaklar nereye gitti?", "Where did all the toys go?", "Wo sind die ganzen Spielsachen hin?", "¿Dónde están los juguetes?", "Où sont passés les jouets ?", "Cadê os brinquedos?", "Dove sono finiti i giocattoli?" },
            { "yorum.cocuk1", "Hemen dağıtabilir miyim?", "Can I mess it up again?", "Darf ich alles wieder verwüsten?", "¿Puedo desordenarlo otra vez?", "Je peux tout remettre en bazar ?", "Posso bagunçar de novo?", "Posso rimettere in disordine?" },
            { "yorum.cocuk2", "Bizim ev hiç böyle olmuyor.", "Our house never looks like this.", "Bei uns sieht es nie so aus.", "Mi casa nunca está así.", "Chez nous, c'est jamais comme ça.", "Lá em casa nunca fica assim.", "A casa mia non è mai così." },
            { "yorum.cocuk3", "Wi-Fi şifresi ne?", "What's the Wi-Fi password?", "Wie ist das WLAN-Passwort?", "¿Cuál es la clave del wifi?", "C'est quoi le code du Wi-Fi ?", "Qual é a senha do Wi-Fi?", "Qual è la password del Wi-Fi?" },
            { "yorum.cocuk4", "Koltukta zıplayabilir miyim?", "Can I jump on the sofa?", "Darf ich aufs Sofa hüpfen?", "¿Puedo saltar en el sofá?", "Je peux sauter sur le canapé ?", "Posso pular no sofá?", "Posso saltare sul divano?" },
            { "yorum.cocuk5", "Topum camdan kaçtı, alabilir miyim?", "My ball flew in. Can I have it back?", "Mein Ball ist reingeflogen. Krieg ich ihn?", "Se coló mi balón. ¿Me lo das?", "Mon ballon est entré. Je peux l'avoir ?", "Minha bola caiu aqui. Me devolve?", "È entrata la mia palla. Me la ridai?" },
            { "kz.baslik0", "Tertemiz!", "Spotless!", "Blitzblank!", "¡Impecable!", "Impeccable !", "Tinindo!", "Splendente!" },
            { "kz.baslik1", "Pırıl Pırıl!", "Sparkling!", "Strahlend sauber!", "¡Reluciente!", "Étincelant !", "Brilhando!", "Brillante!" },
            { "kz.baslik2", "Yetiştik!", "Just in Time!", "Geschafft!", "¡Justo a tiempo!", "Juste à temps !", "Deu tempo!", "Appena in tempo!" },
            { "kz.baslik3", "Ellerine Sağlık!", "Great Job!", "Gut gemacht!", "¡Buen trabajo!", "Beau travail !", "Bom trabalho!", "Ottimo lavoro!" },
            { "kz.duzen1", "Dolap biraz sıkıştı ama oldu", "The closet was a squeeze, but it worked", "Der Schrank war knapp, aber es ging", "El armario iba justo, pero bien", "Le placard était serré, mais ça passe", "O armário ficou apertado, mas deu", "L'armadio era stretto, ma ce l'hai fatta" },
            { "kz.duzen2", "Düzenli ev, rahat dolap", "Tidy home, roomy closet", "Ordentlich mit Platz im Schrank", "Casa ordenada, armario holgado", "Maison rangée, placard à l'aise", "Casa em ordem, armário folgado", "Casa in ordine, armadio comodo" },
            { "kz.duzen3", "Dolap neredeyse bomboş kaldı!", "The closet stayed almost empty!", "Der Schrank blieb fast leer!", "¡El armario quedó casi vacío!", "Le placard est resté presque vide !", "O armário ficou quase vazio!", "L'armadio è rimasto quasi vuoto!" },
            { "kz.iki", "2 KAT", "DOUBLE", "DOPPELT", "DOBLE", "DOUBLER", "DOBRO", "RADDOPPIA" },
            { "kz.sonraki", "DEVAM", "NEXT", "WEITER", "SIGUIENTE", "SUIVANT", "PRÓXIMO", "AVANTI" },
            { "kb.baslik", "Dolap Patladı!", "The Closet Burst!", "Schrank geplatzt!", "¡Reventó el armario!", "Le placard a explosé !", "O armário explodiu!", "L'armadio è scoppiato!" },
            { "kb.metin0", "Misafir kapıda! Dolaptakileri halının altına süpürüp devam et.", "Guests are at the door! Sweep it all under the rug and carry on.", "Besuch steht vor der Tür! Alles unter den Teppich und weiter.", "¡La visita está en la puerta! Bájalo todo a la alfombra y sigue.", "Les invités sont à la porte ! Tout sous le tapis et on continue.", "A visita está na porta! Tudo para debaixo do tapete e continue.", "Gli ospiti sono alla porta! Tutto sotto il tappeto e si continua." },
            { "kb.metin1", "Yine mi? Halının altında hâlâ yer var!", "Again? There's still room under the rug!", "Schon wieder? Unterm Teppich ist noch Platz!", "¿Otra vez? ¡Aún hay sitio bajo la alfombra!", "Encore ? Il reste de la place sous le tapis !", "De novo? Ainda cabe debaixo do tapete!", "Ancora? C'è ancora posto sotto il tappeto!" },
            { "kb.video", "HALI ALTINA SÜPÜR", "SWEEP IT AWAY", "UNTER DEN TEPPICH", "BAJO LA ALFOMBRA", "SOUS LE TAPIS", "DEBAIXO DO TAPETE", "SOTTO IL TAPPETO" },
            { "kb.supur", "SÜPÜR", "SWEEP", "KEHREN", "BARRER", "BALAYER", "VARRER", "SPAZZA" },
            { "kb.ipucu", "Sepeti gelen eşya halının altından kendi çıkar", "Items return by themselves when their basket comes", "Kommt der passende Korb, kehren sie von selbst zurück", "Los objetos vuelven solos cuando llega su cesta", "Les objets reviennent seuls avec leur panier", "Os itens voltam sozinhos quando a cesta chega", "Gli oggetti tornano da soli col loro cesto" },
            { "kb.yeniden", "YENİDEN", "RETRY", "NOCHMAL", "REINTENTAR", "RÉESSAYER", "DE NOVO", "RIPROVA" },
            { "ayarlar", "Ayarlar", "Settings", "Einstellungen", "Ajustes", "Réglages", "Ajustes", "Impostazioni" },
            { "ayar.dil", "Dil", "Language", "Sprache", "Idioma", "Langue", "Idioma", "Lingua" },
            { "ayar.hatirlat", "Akşam hatırlat", "Evening reminder", "Abends erinnern", "Recordatorio nocturno", "Rappel le soir", "Lembrete à noite", "Promemoria serale" },
            { "ayar.sakin", "Hareketi azalt", "Reduce motion", "Weniger Bewegung", "Reducir movimiento", "Réduire les animations", "Reduzir movimento", "Riduci movimento" },
            { "ayar.geriyukle", "Satın alımları geri yükle", "Restore purchases", "Käufe wiederherstellen", "Restaurar compras", "Restaurer les achats", "Restaurar compras", "Ripristina acquisti" },
            { "ayar.destek", "Destek", "Support", "Hilfe", "Ayuda", "Assistance", "Suporte", "Assistenza" },
            { "ayar.gizlilik", "Gizlilik", "Privacy", "Datenschutz", "Privacidad", "Confidentialité", "Privacidade", "Privacy" },
            { "ayar.reklamtercih", "Reklam tercihleri", "Ad choices", "Werbeauswahl", "Opciones de anuncios", "Choix publicitaires", "Opções de anúncios", "Scelte annunci" },
            { "dukkan", "Bakkal", "Corner Shop", "Tante Emma", "Tienda del barrio", "Épicerie", "Mercadinho", "Bottega" },
            { "dk.paket", "Bayram Paketi", "Party Bundle", "Festpaket", "Pack de fiesta", "Pack de fête", "Pacote de festa", "Pacchetto festa" },
            { "dk.paketmetin", "Reklamsız + 3 000 altın + her güçlendiriciden 3 tane", "No ads + 3 000 gold + 3 of each booster", "Werbefrei + 3 000 Gold + je 3 Helfer", "Sin anuncios + 3 000 de oro + 3 de cada ayuda", "Sans pub + 3 000 pièces d'or + 3 de chaque bonus", "Sem anúncios + 3 000 de ouro + 3 de cada ajuda", "Niente pubblicità + 3 000 oro + 3 di ogni aiuto" },
            { "dk.reklamsiz", "Reklamları kaldır", "Remove ads", "Werbung entfernen", "Quitar anuncios", "Supprimer les pubs", "Remover anúncios", "Rimuovi pubblicità" },
            { "dk.video", "{0} ALTIN KAZAN", "GET {0} GOLD", "{0} GOLD HOLEN", "CONSIGUE {0} DE ORO", "GAGNE {0} PIÈCES", "GANHE {0} DE OURO", "OTTIENI {0} ORO" },
            { "dk.eksik", "Altının yetmedi", "Not enough gold", "Nicht genug Gold", "No tienes suficiente oro", "Pas assez d'or", "Ouro insuficiente", "Oro insufficiente" },
            { "ro.metin", "Bölüm aralarında reklam görmeden toparla.", "Tidy up without ads between levels.", "Aufräumen ohne Werbung zwischen den Levels.", "Ordena sin anuncios entre niveles.", "Range sans pub entre les niveaux.", "Arrume sem anúncios entre os níveis.", "Riordina senza pubblicità tra i livelli." },
            { "hatirlat.1", "Zil çaldı mı ne? Ev yine dağılmış…", "Was that the doorbell? The house is a mess again…", "Hat es geklingelt? Hier sieht's wieder aus…", "¿Ha sonado el timbre? La casa está hecha un desastre…", "On a sonné ? La maison est encore en désordre…", "Tocou a campainha? A casa está uma bagunça…", "Hanno suonato? La casa è di nuovo sottosopra…" },
            { "hatirlat.2", "Kaynana aradı, yoldaymış!", "Mother-in-law called. She's on her way!", "Die Schwiegermutter hat angerufen. Sie ist unterwegs!", "Llamó la suegra. ¡Viene de camino!", "Belle-maman a appelé. Elle arrive !", "A sogra ligou. Está a caminho!", "Ha chiamato la suocera. Sta arrivando!" },
            { "hatirlat.3", "Bölüm {0} seni bekliyor. Dolapta yer var!", "Level {0} is waiting. There's room in the closet!", "Level {0} wartet. Im Schrank ist Platz!", "El nivel {0} te espera. ¡Hay sitio en el armario!", "Le niveau {0} t'attend. Il y a de la place au placard !", "O nível {0} espera por você. Tem espaço no armário!", "Il livello {0} ti aspetta. C'è posto nell'armadio!" },
            { "paylas", "Paylaş", "Share", "Teilen", "Compartir", "Partager", "Compartilhar", "Condividi" },
            { "kopyalandi", "Kopyalandı", "Copied", "Kopiert", "Copiado", "Copié", "Copiado", "Copiato" },
            { "iap.unavailable", "Mağazaya ulaşılamadı", "Store unavailable", "Store nicht erreichbar", "Tienda no disponible", "Boutique indisponible", "Loja indisponível", "Negozio non disponibile" },
            { "iap.fail", "Satın alma tamamlanmadı", "Purchase not completed", "Kauf nicht abgeschlossen", "Compra no completada", "Achat non finalisé", "Compra não concluída", "Acquisto non completato" },
            { "iap.done", "Teşekkürler!", "Thank you!", "Danke!", "¡Gracias!", "Merci !", "Obrigado!", "Grazie!" },
            { "iap.restored", "Satın alımlar geri yüklendi", "Purchases restored", "Käufe wiederhergestellt", "Compras restauradas", "Achats restaurés", "Compras restauradas", "Acquisti ripristinati" },
            { "iap.none", "Geri yüklenecek satın alma yok", "Nothing to restore", "Nichts wiederherzustellen", "Nada que restaurar", "Rien à restaurer", "Nada para restaurar", "Nulla da ripristinare" },
            { "ad.notReady", "Şu an video yok, az sonra dene", "No video right now, try again soon", "Gerade kein Video, versuch es gleich nochmal", "No hay vídeo ahora, prueba en un rato", "Pas de vidéo pour l'instant, réessaie bientôt", "Sem vídeo agora, tente em breve", "Nessun video ora, riprova tra poco" },
        };
    }
}
