using System.Collections.Generic;
using UnityEngine;

namespace UcteUc
{
    // Metinler: Turkce, Ingilizce, Almanca, Azerice (v1.2).
    // URETILMIS TABLO: tools/loc/uu_metinler.py (Ucte Uc). Yeni metni oraya 4 dilli ekleyip betigi calistir.
    public static class UULoc
    {
        public static readonly string[] Langs = { "tr", "en", "de", "az", "es", "fr", "it", "pt" };
        // dil seciminde gorunen adlar (dilin kendi yaziminda)
        public static readonly string[] LangNames = { "Türkçe", "English", "Deutsch", "Azərbaycanca", "Español", "Français", "Italiano", "Português" };

        static string cachedLang;
        static int cachedIdx;
        public static int Idx
        {
            get
            {
                if (cachedLang != UUSave.lang)
                {
                    cachedLang = UUSave.lang;
                    cachedIdx = System.Array.IndexOf(Langs, cachedLang);
                    if (cachedIdx < 0) cachedIdx = 1;
                }
                return cachedIdx;
            }
        }

        public static bool En => Idx == 1;
        // Turkce ve Azerice: i/İ ve ı/I ayrimi
        public static bool Turkic => Idx == 0 || Idx == 3;

        public static string NextLang(string l)
        {
            int i = System.Array.IndexOf(Langs, l);
            return Langs[(i + 1 + Langs.Length) % Langs.Length];
        }

        // ilk acilis: cihaz dili (Azerice Unity'nin dil listesinde yok, kultur adindan okunur)
        public static string SystemLang()
        {
            switch (Application.systemLanguage)
            {
                case SystemLanguage.Turkish: return "tr";
                case SystemLanguage.German: return "de";
                case SystemLanguage.Spanish: return "es";
                case SystemLanguage.French: return "fr";
                case SystemLanguage.Italian: return "it";
                case SystemLanguage.Portuguese: return "pt";
            }
            try
            {
                var c = System.Globalization.CultureInfo.CurrentUICulture;
                if (c != null && c.TwoLetterISOLanguageName == "az") return "az";
            }
            catch { }
            return "en";
        }

        static readonly Dictionary<string, string[]> t = new Dictionary<string, string[]>
        {
            { "app.title", new[] { "Üçte Üç", "Triple Bazaar", "Triple Bazaar", "Triple Bazaar" } },
            { "app.sub", new[] { "Çarşı Eşleştirme", "Tile Match", "Kachel-Puzzle", "Bazar Uyğunlaşdırma" } },
            { "home.play", new[] { "Oyna", "Play", "Spielen", "Oyna" } },
            { "home.gift", new[] { "Hediye", "Gift", "Geschenk", "Hədiyyə" } },
            { "home.shop", new[] { "Çarşı", "Bazaar", "Basar", "Bazar" } },
            { "ord.btn", new[] { "Sepetler", "Baskets", "Körbe", "Səbətlər" } },
            { "ord.title", new[] { "Müşteri Sepetleri", "Customer Baskets", "Kundenkörbe", "Müştəri Səbətləri" } },
            { "ord.wait", new[] { "Müşteriler sepetlerini bekliyor! Bölümlerde bu eşyaları eşleştir.", "Customers are waiting for their baskets! Match these items in levels.", "Die Kunden warten auf ihre Körbe! Finde diese Dinge in den Leveln.", "Müştərilər səbətlərini gözləyir! Bölmələrdə bu əşyaları uyğunlaşdır." } },
            { "ord.ready", new[] { "Sepet doldu, teslim et!", "A basket is full. Deliver it!", "Ein Korb ist voll. Liefere ihn aus!", "Səbət doldu, təhvil ver!" } },
            { "ord.sets", new[] { "{0} / {1} takım", "{0} / {1} sets", "{0} / {1} Sätze", "{0} / {1} dəst" } },
            { "ord.deliver", new[] { "Teslim et", "Deliver", "Liefern", "Təhvil ver" } },
            { "ord.got", new[] { "Sepet teslim edildi: +{0} Akçe", "Basket delivered: +{0} Akçe", "Korb geliefert: +{0} Akçe", "Səbət təhvil verildi: +{0} Akçe" } },
            { "ord.done", new[] { "Teslim edilen sepet: {0}", "Baskets delivered: {0}", "Gelieferte Körbe: {0}", "Təhvil verilən səbət: {0}" } },
            { "home.stop", new[] { "{0}. DÜKKÂN / {1}", "SHOP {0} OF {1}", "LADEN {0} VON {1}", "{0}. DÜKAN / {1}" } },
            { "level", new[] { "Bölüm {0}", "Level {0}", "Level {0}", "Bölmə {0}" } },
            { "master", new[] { "Usta {0}", "Master {0}", "Meister {0}", "Usta {0}" } },
            { "btn.great", new[] { "Harika!", "Great!", "Super!", "Əla!" } },
            { "intro.ok", new[] { "Anladım", "Got it", "Verstanden", "Anladım" } },
            { "buy.cancel", new[] { "Vazgeç", "Cancel", "Abbrechen", "İmtina" } },
            { "buy.short", new[] { "Yeterli Akçen yok", "Not enough coins", "Nicht genug Münzen", "Kifayət qədər Axçan yoxdur" } },
            { "ad.fail", new[] { "Reklam şu an hazır değil, birazdan tekrar dene.", "No ad available right now, try again soon.", "Gerade keine Werbung verfügbar, versuch es gleich nochmal.", "Reklam hazırda yoxdur, bir azdan yenidən sına." } },
            { "ad.free", new[] { "Reklamla ücretsiz al", "Free with an ad", "Gratis mit Werbung", "Reklamla pulsuz al" } },
            { "ad.notReady", new[] { "Reklam şu an hazır değil, biraz sonra dene", "No ad available right now, try again soon", "Gerade keine Werbung verfügbar, versuch es gleich nochmal", "Reklam hazırda yoxdur, bir azdan yoxla" } },
            { "ad.watch", new[] { "Reklam izle", "Watch an ad", "Werbung ansehen", "Reklama bax" } },
            { "ad.hintB", new[] { "Kısa bir reklam izle, ipucu senden.", "Watch a short ad for a free hint.", "Sieh dir kurz Werbung an und erhalte einen Tipp.", "Qısa reklama bax, ipucu səndən." } },
            { "hud.hard", new[] { "ZOR", "HARD", "SCHWER", "ÇƏTİN" } },
            { "hud.vhard", new[] { "ÇOK ZOR", "SUPER HARD", "SEHR SCHWER", "ÇOX ÇƏTİN" } },
            { "hud.hint", new[] { "İpucu", "Hint", "Tipp", "İpucu" } },
            { "hud.water", new[] { "{0} L su", "{0} L water", "{0} L Wasser", "{0} L su" } },
            { "hud.useTool", new[] { "Bunun için: {0}", "Use the {0}", "Dafür: {0}", "Bunun üçün: {0}" } },
            { "hint.none", new[] { "Şu an ipucu yok.", "No hint right now.", "Gerade kein Tipp.", "Hazırda ipucu yoxdur." } },
            { "hint.wait", new[] { "Hayri Usta düşünüyor… {0} sn", "Master Hayri is thinking… {0}s", "Meister Hayri überlegt… {0} s", "Hayri Usta düşünür… {0} san" } },
            { "tool.0", new[] { "Fırça", "Brush", "Bürste", "Fırça" } },
            { "tool.1", new[] { "Hortum", "Hose", "Schlauch", "Şlanq" } },
            { "tool.2", new[] { "Sprey", "Spray", "Spray", "Sprey" } },
            { "tool.3", new[] { "Rulo", "Roller", "Fusselrolle", "Rulon" } },
            { "tool.4", new[] { "Kazıyıcı", "Scraper", "Schaber", "Qaşov" } },
            { "tool.5", new[] { "Buhar", "Steamer", "Dampfer", "Buxar" } },
            { "tool.6", new[] { "Tarak", "Comb", "Kamm", "Daraq" } },
            { "tool.7", new[] { "İğne", "Needle", "Nadel", "İynə" } },
            { "b.wide", new[] { "Geri Al", "Undo", "Zurück", "Geri Al" } },
            { "b.bomb", new[] { "Karıştır", "Shuffle", "Mischen", "Qarışdır" } },
            { "b.water", new[] { "Yan Tezgâh", "Side Counter", "Seitentisch", "Yan Piştaxta" } },
            { "b.magnet", new[] { "Mıknatıs", "Magnet", "Magnet", "Maqnit" } },
            { "howto.1", new[] { "Aynı eşyadan üç tane bul ve dokunarak rafa gönder. Üçü yan yana gelince kaybolur.", "Find three of the same item and tap them onto the shelf. Three together disappear.", "Finde drei gleiche Dinge und tippe sie aufs Regal. Drei zusammen verschwinden.", "Eyni əşyadan üçünü tap və toxunub rəfə göndər. Üçü yan-yana gələndə yox olur." } },
            { "howto.2", new[] { "Koyu karoların üstü kapalıdır. Önce üstlerindeki karoları al.", "Dark tiles are covered. Take the tiles on top of them first.", "Dunkle Kacheln sind verdeckt. Nimm zuerst die Kacheln darüber.", "Tünd kaşıların üstü bağlıdır. Əvvəlcə üstündəkiləri götür." } },
            { "howto.3", new[] { "Raf 7 eşya alır; dolarsa bölüm biter. Sıkışınca güçlendiricileri kullan.", "The shelf holds 7 items; if it fills up, the level ends. Use boosters when you're stuck.", "Das Regal fasst 7 Dinge; ist es voll, endet das Level. Nutze Booster, wenn es eng wird.", "Rəf 7 əşya tutur; dolsa bölmə bitir. Sıxışanda gücləndiricilərdən istifadə et." } },
            { "b.undo", new[] { "Geri Al", "Undo", "Zurück", "Geri Al" } },
            { "b.shuffle", new[] { "Karıştır", "Shuffle", "Mischen", "Qarışdır" } },
            { "b.side", new[] { "Yan Tezgâh", "Side Counter", "Seitentisch", "Yan Piştaxta" } },
            { "b.startWater", new[] { "Bol Su", "Extra Water", "Extra Wasser", "Bol Su" } },
            { "b.startWide", new[] { "Süper Başlangıç", "Super Start", "Superstart", "Super Başlanğıc" } },
            { "b.wide.t", new[] { "Geri Al", "Undo", "Zurück", "Geri Al" } },
            { "b.wide.b", new[] { "Rafa son koyduğun eşyayı tahtadaki yerine geri gönderir.", "Sends the last item on the shelf back to its place on the board.", "Legt das zuletzt genommene Teil zurück an seinen Platz.", "Rəfə son qoyduğun əşyanı lövhədəki yerinə qaytarır." } },
            { "b.bomb.t", new[] { "Karıştır", "Shuffle", "Mischen", "Qarışdır" } },
            { "b.bomb.b", new[] { "Tahtadaki eşyaları yeniden dağıtır. Yeni dizilim her zaman çözülebilir.", "Rearranges the items on the board. The new layout can always be solved.", "Verteilt die Teile neu. Die neue Anordnung ist immer lösbar.", "Lövhədəki əşyaları yenidən paylayır. Yeni düzülüş həmişə həll olunur." } },
            { "b.bomb.tap", new[] { "Bombayı atmak için halıya dokun", "Tap the rug to drop the bomb", "Tipp auf den Teppich, um die Bombe zu werfen", "Bombanı atmaq üçün xalçaya toxun" } },
            { "b.water.t", new[] { "Yan Tezgâh", "Side Counter", "Seitentisch", "Yan Piştaxta" } },
            { "b.water.b", new[] { "Raftaki 3 eşyayı kenara ayırır. İstediğin zaman dokunup geri alırsın.", "Moves 3 items from the shelf aside. Tap them to bring them back any time.", "Legt 3 Teile vom Regal beiseite. Tippe sie an, um sie zurückzuholen.", "Rəfdəki 3 əşyanı kənara qoyur. İstədiyin vaxt toxunub geri alırsan." } },
            { "b.magnet.t", new[] { "Mıknatıs", "Magnet", "Magnet", "Maqnit" } },
            { "b.magnet.b", new[] { "Bir eşyanın eksik eşlerini örtülü olsalar bile tahtadan çeker ve üçlüyü tamamlar.", "Pulls the missing matches of an item off the board, even covered ones, and completes the set.", "Zieht die fehlenden Teile vom Brett, auch verdeckte, und vervollständigt das Trio.", "Bir əşyanın çatışmayan taylarını örtülü olsa belə çəkir və üçlüyü tamamlayır." } },
            { "b.magnet.none", new[] { "Tahtada çekilecek eşya yok.", "Nothing left to pull.", "Nichts mehr zu ziehen.", "Lövhədə çəkiləcək əşya yoxdur." } },
            { "intro.basic.t", new[] { "Halıyı temizle!", "Clean the rug!", "Teppich putzen!", "Xalçanı təmizlə!" } },
            { "intro.basic.b", new[] { "Parmağını halının üzerinde gezdir; fırça tozu alır. Yüzde göstergesi hedefe ulaşınca halı pırıl pırıl!", "Drag your finger over the rug; the brush lifts the dust. Reach the target percentage and the rug shines!", "Zieh den Finger über den Teppich; die Bürste nimmt den Staub auf. Erreiche das Ziel und der Teppich glänzt!", "Barmağını xalçanın üzərində gəzdir; fırça tozu götürür. Faiz hədəfə çatanda xalça parıldayır!" } },
            { "intro.water.t", new[] { "Su deposu", "Water tank", "Wassertank", "Su çəni" } },
            { "intro.water.b", new[] { "Her sürtme biraz su harcar. Halıyı az suyla bitir; ne kadar çok su artarsa o kadar çok yıldız ve jeton!", "Every stroke uses a little water. Finish with water to spare: more water left means more stars and coins!", "Jeder Strich kostet etwas Wasser. Bleibt viel übrig, gibt es mehr Sterne und Münzen!", "Hər sürtmə bir az su xərcləyir. Xalçanı az su ilə bitir: çox su qalsa, çox ulduz və jeton!" } },
            { "intro.m1.t", new[] { "Çamur", "Mud", "Schlamm", "Palçıq" } },
            { "intro.m1.b", new[] { "Kuru çamur fırçayla çıkmaz. Önce hortumla ıslat, sonra fırçayla temizle.", "Dry mud won't brush off. Wet it with the hose first, then brush it away.", "Trockener Schlamm geht nicht ab. Erst mit dem Schlauch nass machen, dann wegbürsten.", "Quru palçıq fırça ilə çıxmır. Əvvəlcə şlanqla islat, sonra fırça ilə təmizlə." } },
            { "intro.m2.t", new[] { "Kahve lekesi", "Coffee stains", "Kaffeeflecken", "Qəhvə ləkəsi" } },
            { "intro.m2.b", new[] { "Kahve ve çay lekelerini köpüklü sprey çözer. Spreyi seç ve lekenin üstünde gezdir.", "Foamy spray dissolves coffee and tea stains. Pick the spray and sweep it over the stain.", "Schaumspray löst Kaffee- und Teeflecken. Wähle das Spray und fahre über den Fleck.", "Qəhvə və çay ləkələrini köpüklü sprey həll edir. Spreyi seç və ləkənin üstündə gəzdir." } },
            { "intro.m3.t", new[] { "Kedi tüyü", "Cat hair", "Katzenhaare", "Pişik tükü" } },
            { "intro.m3.b", new[] { "Tüyler fırçaya inat eder! Yapışkan rulo hepsini tek geçişte toplar.", "Hair laughs at the brush! The sticky roller picks it all up in one pass.", "Haare trotzen der Bürste! Die Fusselrolle nimmt alles in einem Zug auf.", "Tüklər fırçaya inad edir! Yapışqan rulon hamısını bir keçiddə toplayır." } },
            { "intro.m4.t", new[] { "Sakız", "Chewing gum", "Kaugummi", "Saqqız" } },
            { "intro.m4.b", new[] { "Sakızı kazıyıcıyla kaldır: kazıyıcıyı seç ve sakıza iki kez dokun.", "Lift gum with the scraper: pick it and tap the gum twice.", "Kaugummi mit dem Schaber entfernen: Schaber wählen und zweimal auf den Kaugummi tippen.", "Saqqızı qaşovla qaldır: qaşovu seç və saqqıza iki dəfə toxun." } },
            { "intro.m5.t", new[] { "İnatçı leke", "Stubborn stain", "Hartnäckiger Fleck", "İnadkar ləkə" } },
            { "intro.m5.b", new[] { "Bu leke üç katlıdır! Spreyle üç ayrı kez üzerinden geç; her geçişte biraz daha açılır.", "This stain has three layers! Spray over it in three separate strokes; it fades a bit each time.", "Dieser Fleck hat drei Schichten! Sprüh in drei Strichen darüber; er wird jedes Mal heller.", "Bu ləkə üç qatlıdır! Spreylə üç ayrı dəfə üstündən keç; hər dəfə bir az açılır." } },
            { "intro.m6.t", new[] { "Taşlar", "Stones", "Steine", "Daşlar" } },
            { "intro.m6.b", new[] { "Taşların altı temizlenemez. Önce taşlara dokunup topla, sonra altını temizle.", "You can't clean under stones. Tap them to pick them up, then clean beneath.", "Unter Steinen kann man nicht putzen. Tipp sie an, um sie aufzuheben, dann putz darunter.", "Daşların altı təmizlənmir. Əvvəlcə daşlara toxunub topla, sonra altını təmizlə." } },
            { "intro.m7.t", new[] { "Kayıp eşyalar", "Lost treasures", "Verlorene Schätze", "İtmiş əşyalar" } },
            { "intro.m7.b", new[] { "Kirin altında yüzük, düğme, bilye saklı! Üstünü temizle, eşya parlayıp kendiliğinden toplanır.", "Rings, buttons and marbles hide under the dirt! Clean on top and they pop out by themselves.", "Ringe, Knöpfe und Murmeln verstecken sich im Schmutz! Putz darüber und sie springen heraus.", "Kirin altında üzük, düymə, şüşə top gizlənib! Üstünü təmizlə, əşya parlayıb özü toplanır." } },
            { "intro.m8.t", new[] { "Küf", "Mold", "Schimmel", "Kif" } },
            { "intro.m8.b", new[] { "Nemli halıda küf olur. Buhar makinesiyle üzerinden geç; küf birkaç geçişte kaybolur.", "Damp rugs grow mold. Run the steamer over it; it vanishes after a few passes.", "Feuchte Teppiche schimmeln. Fahr mit dem Dampfer darüber; nach ein paar Strichen ist er weg.", "Nəm xalçada kif olur. Buxar maşını ilə üstündən keç; kif bir neçə keçiddə yox olur." } },
            { "intro.m9.t", new[] { "Saçak düğümü", "Fringe knots", "Fransenknoten", "Saçaq düyünü" } },
            { "intro.m9.b", new[] { "Halının saçakları düğüm olmuş! Tarakla düğümün üzerinden iki kez geçerek çöz.", "The fringes are knotted! Run the comb over each knot twice to untangle it.", "Die Fransen sind verknotet! Fahr zweimal mit dem Kamm über jeden Knoten.", "Xalçanın saçaqları düyün olub! Daraqla düyünün üstündən iki dəfə keçərək aç." } },
            { "intro.m10.t", new[] { "Boya sıçraması", "Paint splashes", "Farbspritzer", "Boya sıçrayışı" } },
            { "intro.m10.b", new[] { "Boya iki adımda çıkar: önce spreyle yumuşat, sonra fırçayla al.", "Paint comes off in two steps: soften it with spray, then brush it away.", "Farbe geht in zwei Schritten ab: mit Spray anlösen, dann wegbürsten.", "Boya iki addımda çıxır: əvvəlcə spreylə yumşalt, sonra fırça ilə götür." } },
            { "intro.m11.t", new[] { "Yırtık", "Tears", "Risse", "Cırıq" } },
            { "intro.m11.b", new[] { "Halı yırtılmış! İğneyi seç ve yırtığın boyunca parmağını gezdirerek dik.", "The rug is torn! Pick the needle and trace along the tear to sew it up.", "Der Teppich ist gerissen! Wähle die Nadel und fahr den Riss entlang, um ihn zu nähen.", "Xalça cırılıb! İynəni seç və cırığın boyunca barmağını gəzdirərək tik." } },
            { "tut.1", new[] { "Merhaba, ben Hayri Usta! Aynı eşyadan üç tane bul, dokunarak rafa gönder.", "Hi, I'm Master Hayri! Find three of the same item and tap them onto the shelf.", "Hallo, ich bin Meister Hayri! Finde drei gleiche Dinge und tippe sie aufs Regal.", "Salam, mən Hayri Ustayam! Eyni əşyadan üçünü tap, toxunub rəfə göndər." } },
            { "tut.2", new[] { "Harika! Üçü yan yana gelince kaybolur. Rafı doldurmadan devam et.", "Great! Three in a row disappear. Keep going without filling the shelf.", "Super! Drei nebeneinander verschwinden. Mach weiter, ohne das Regal zu füllen.", "Əla! Üçü yan-yana gələndə yox olur. Rəfi doldurmadan davam et." } },
            { "tut.3", new[] { "Az kaldı! Koyu karoların üstü kapalı, önce üsttekileri al.", "Almost there! Dark tiles are covered, take the ones on top first.", "Fast geschafft! Dunkle Kacheln sind verdeckt, nimm zuerst die oberen.", "Az qaldı! Tünd kaşıların üstü bağlıdır, əvvəlcə üsttəkiləri götür." } },
            { "oom.title", new[] { "Raf doldu!", "Shelf is full!", "Regal ist voll!", "Rəf doldu!" } },
            { "oom.body", new[] { "Raftan 3 eşyayı yan tezgâha al, kaldığın yerden devam et.", "Move 3 items from the shelf to the side counter and carry on.", "Lege 3 Dinge vom Regal auf den Seitentisch und mach weiter.", "Rəfdən 3 əşyanı yan piştaxtaya qoy, qaldığın yerdən davam et." } },
            { "oom.shop", new[] { "Çarşı'dan Akçe al", "Get coins in the Bazaar", "Münzen im Basar holen", "Bazardan Axça al" } },
            { "oom.short", new[] { "{0} Akçe eksik", "You need {0} more coins", "Dir fehlen {0} Münzen", "{0} Axça çatmır" } },
            { "oom.adLimit", new[] { "Bu denemede reklam hakkın bitti.", "No more ad boosts for this try.", "Keine Werbe-Boosts mehr für diesen Versuch.", "Bu cəhddə reklam haqqın bitdi." } },
            { "oom.retry", new[] { "Tekrar dene", "Try again", "Nochmal", "Yenidən sına" } },
            { "oom.home", new[] { "Ana sayfa", "Home", "Startseite", "Ana səhifə" } },
            { "win.title", new[] { "Üçte üç!", "Three for three!", "Volltreffer!", "Üçdə üç!" } },
            { "win.hard", new[] { "Zor bölüm tamam!", "Hard level done!", "Schweres Level geschafft!", "Çətin bölmə tamam!" } },
            { "win.next", new[] { "Sonraki bölüm", "Next level", "Nächstes Level", "Növbəti bölmə" } },
            { "win.continue", new[] { "Devam", "Continue", "Weiter", "Davam" } },
            { "win.reward", new[] { "Kazanılan Akçe", "Coins earned", "Verdiente Münzen", "Qazanılan Axça" } },
            { "win.water", new[] { "Yıldız bonusu  +{0}", "Star bonus  +{0}", "Sternbonus  +{0}", "Ulduz bonusu  +{0}" } },
            { "win.streak", new[] { "Üst üste {0} güçlendiricisiz bölüm", "{0} levels in a row without boosters", "{0} Level in Folge ohne Booster", "Dalbadal {0} gücləndiricisiz bölmə" } },
            { "usta.win1", new[] { "Tezgâh pırıl pırıl, eline sağlık!", "The counter is spotless, well done!", "Die Theke ist blitzblank, gut gemacht!", "Piştaxta tərtəmizdir, əlinə sağlıq!" } },
            { "usta.win2", new[] { "Mükemmel! Raf bir kez bile sıkışmadı.", "Perfect! The shelf never got tight.", "Perfekt! Das Regal wurde nie eng.", "Əla! Rəf bir dəfə də sıxışmadı." } },
            { "usta.win3", new[] { "Böyle çırak her ustaya nasip olmaz!", "Not every master gets an apprentice like you!", "So einen Lehrling hat nicht jeder Meister!", "Belə şagird hər ustaya qismət olmaz!" } },
            { "usta.win4", new[] { "Üçte üç yaptın, helal olsun!", "Three for three, bravo!", "Volltreffer, bravo!", "Üçdə üç etdin, afərin!" } },
            { "usta.hard", new[] { "Zor bir tezgâhtı ama altından kalktın!", "That was a tough counter, but you cracked it!", "Das war knifflig, aber du hast es geschafft!", "Çətin piştaxta idi, amma öhdəsindən gəldin!" } },
            { "usta.daily", new[] { "Bugünün bulmacası seni bekliyor, hadi başlayalım!", "Today's puzzle is waiting, let's get started!", "Das Tagesrätsel wartet, los geht's!", "Bugünün tapmacası səni gözləyir, gəl başlayaq!" } },
            { "usta.dailyDone", new[] { "Bugünün bulmacası tamam! Yarın yenisi gelecek.", "Today's puzzle is done! A new one comes tomorrow.", "Das Tagesrätsel ist geschafft! Morgen kommt ein neues.", "Bugünün tapmacası tamamdır! Sabah yenisi gələcək." } },
            { "mile.t150", new[] { "Çarşının ustası oldun!", "You're a Bazaar Master!", "Du bist Basarmeister!", "Bazarın ustası oldun!" } },
            { "mile.b150", new[] { "Çarşının bütün dükkânlarını bitirdin! Usta modu açıldı: karışık tezgâhlar ve daha zor dizilişler seni bekliyor.", "You've finished every shop! Master mode is open: mixed counters and tougher layouts await.", "Du hast alle Läden geschafft! Der Meistermodus ist offen: gemischte Theken und schwierigere Aufbauten warten.", "Səkkiz dükanın hamısını bitirdin! Usta rejimi açıldı: qarışıq piştaxtalar və daha çətin düzülüşlər səni gözləyir." } },
            { "map.count", new[] { "{0} / {1} bölüm", "{0} / {1} levels", "{0} / {1} Level", "{0} / {1} bölmə" } },
            { "map.hint", new[] { "Bitirdiğin bölüme dokun, tekrar oyna ve yıldız topla", "Tap a finished level to replay it and collect stars", "Tippe auf ein geschafftes Level, spiele es erneut und sammle Sterne", "Bitirdiyin bölməyə toxun, yenidən oyna və ulduz topla" } },
            { "pre.apprentice", new[] { "Çırak", "Apprentice", "Lehrling", "Şagird" } },
            { "pre.slot", new[] { "Bereket", "Bounty", "Segen", "Bərəkət" } },
            { "pre.locked", new[] { "{0}. bölümde açılır", "Unlocks at level {0}", "Ab Level {0} verfügbar", "{0}-ci bölmədə açılır" } },
            { "pre.lockedShort", new[] { "Bölüm {0}", "Level {0}", "Level {0}", "Bölmə {0}" } },
            { "pre.apprentice.d", new[] { "Çırak seçildi: bölüm başında 2 üçlüyü senin yerine toplar.", "Apprentice selected: collects 2 triples for you at the start.", "Lehrling gewählt: sammelt zu Beginn 2 Dreier für dich.", "Şagird seçildi: bölmənin əvvəlində 2 üçlüyü sənin yerinə yığır." } },
            { "pre.slot.d", new[] { "Bereket seçildi: bu bölümde rafın 8 yuvası olur.", "Bounty selected: your shelf has 8 slots this level.", "Segen gewählt: dein Regal hat in diesem Level 8 Plätze.", "Bərəkət seçildi: bu bölmədə rəfin 8 yuvası olur." } },
            { "sack.intro", new[] { "Yeni: çuvallı karolar! Üstü açılınca içindeki eşya görünür.", "New: sacked tiles! The item shows once the tile is uncovered.", "Neu: Kacheln im Sack! Der Inhalt zeigt sich, sobald die Kachel frei liegt.", "Yeni: kisəli daşlar! Üstü açılanda içindəki əşya görünür." } },
            { "mile.take", new[] { "Teşekkürler!", "Thanks!", "Danke!", "Təşəkkürlər!" } },
            { "mile.t100", new[] { "100 bölüm!", "100 levels!", "100 Level!", "100 bölmə!" } },
            { "mile.b100", new[] { "Yüz tezgâhı toparladın. Hayri Usta sana bir kese Akçe hazırladı!", "You've cleared a hundred counters. Master Hayri has a purse of coins for you!", "Du hast hundert Theken geräumt. Meister Hayri hat einen Beutel Münzen für dich!", "Yüz piştaxtanı yığışdırdın. Hayri Usta sənə bir kisə Axça hazırlayıb!" } },
            { "mile.t240", new[] { "Yolun yarısı!", "Halfway there!", "Halbzeit!", "Yolun yarısı!" } },
            { "mile.b240", new[] { "Çarşının yarısını gezdin. Hayri Usta sana bir kese Akçe hazırladı!", "You've seen half the bazaar. Master Hayri has a purse of Akçe for you!", "Du hast den halben Basar gesehen. Meister Hayri hat einen Beutel Akçe für dich!", "Bazarın yarısını gəzdin. Hayri Usta sənə bir kisə Akçe hazırladı!" } },
            { "mile.t480", new[] { "Halı Ustası oldun!", "You're a Rug Master!", "Du bist Teppichmeister!", "Xalça ustası oldun!" } },
            { "mile.b480", new[] { "Sekiz siparişin hepsini teslim ettin, müzenin halıları bile sana emanet! Usta modu açıldı: yeni halılar ve daha zor karışımlar seni bekliyor.", "You've delivered all eight orders, even the museum trusts you with its carpets! Master mode is open: new rugs and tougher mixes await.", "Du hast alle acht Aufträge geliefert, sogar das Museum vertraut dir seine Teppiche an! Der Meistermodus ist offen: neue Teppiche und schwerere Mischungen warten.", "Səkkiz sifarişin hamısını təhvil verdin, hətta muzey xalçalarını sənə etibar edir! Usta rejimi açıldı: yeni xalçalar və daha çətin qarışıqlar səni gözləyir." } },
            { "daily.title", new[] { "Günün Bulmacası", "Daily Puzzle", "Tagesrätsel", "Günün Tapmacası" } },
            { "daily.btn", new[] { "Günlük", "Daily", "Tagesrätsel", "Günlük" } },
            { "daily.ready", new[] { "Hazır", "Ready", "Bereit", "Hazır" } },
            { "daily.play", new[] { "Oyna", "Play", "Spielen", "Oyna" } },
            { "daily.reward", new[] { "Ödül", "Reward", "Belohnung", "Mükafat" } },
            { "daily.streak", new[] { "{0} günlük seri", "{0}-day streak", "{0}-Tage-Serie", "{0} günlük seriya" } },
            { "daily.streak0", new[] { "Seri başlat: bugün oyna", "Start a streak: play today", "Starte eine Serie: spiel heute", "Seriya başlat: bu gün oyna" } },
            { "daily.best", new[] { "En iyi: {0}", "Best: {0}", "Bestwert: {0}", "Ən yaxşı: {0}" } },
            { "daily.bonus", new[] { "Seri bonusu  +{0}", "Streak bonus  +{0}", "Serienbonus  +{0}", "Seriya bonusu  +{0}" } },
            { "daily.next", new[] { "Yeni bulmaca  {0}", "Next puzzle in {0}", "Neues Rätsel in {0}", "Yeni tapmaca  {0}" } },
            { "daily.win", new[] { "Günün bulmacası tamam!", "Daily puzzle done!", "Tagesrätsel geschafft!", "Günün tapmacası tamamdır!" } },
            { "gift.title", new[] { "Günlük Hediye", "Daily Gift", "Tagesgeschenk", "Gündəlik Hədiyyə" } },
            { "gift.body", new[] { "Her gün uğra, 30. günde büyük hediye seni bekliyor!", "Drop by every day, a big gift waits on day 30!", "Schau jeden Tag vorbei, an Tag 30 wartet ein großes Geschenk!", "Hər gün gəl, 30-cu gündə böyük hədiyyə səni gözləyir!" } },
            { "gift.chest", new[] { "+ her güçlendiriciden 1", "+ 1 of each booster", "+ 1 von jedem Booster", "+ hər gücləndiricidən 1" } },
            { "gift.double2", new[] { "İzle: {0}", "Watch: {0}", "Ansehen: {0}", "İzlə: {0}" } },
            { "gift.sugar", new[] { "{0} Akçe", "{0} coins", "{0} Münzen", "{0} Axça" } },
            { "gift.take", new[] { "Al: {0}", "Claim: {0}", "Holen: {0}", "Al: {0}" } },
            { "gift.tomorrow", new[] { "Yarın yeni hediye seni bekliyor.", "A new gift is waiting tomorrow.", "Morgen wartet ein neues Geschenk.", "Sabah yeni hədiyyə səni gözləyir." } },
            { "shop.title", new[] { "Çarşı", "Bazaar", "Basar", "Bazar" } },
            { "shop.boosters", new[] { "Güçlendiriciler (3'lü)", "Boosters (pack of 3)", "Booster (3er-Pack)", "Gücləndiricilər (3-lü)" } },
            { "shop.got", new[] { "Eklendi!", "Added!", "Hinzugefügt!", "Əlavə olundu!" } },
            { "shop.master", new[] { "Usta Paketi", "Master Bundle", "Meisterpaket", "Usta Paketi" } },
            { "shop.masterB", new[] { "Reklamlar kalkar + {0} Akçe + her güçlendiriciden {1} tane", "No ads + {0} coins + {1} of every booster", "Keine Werbung + {0} Münzen + {1} von jedem Booster", "Reklamlar qalxır + {0} Axça + hər gücləndiricidən {1} ədəd" } },
            { "shop.sugar", new[] { "{0} Akçe", "{0} coins", "{0} Münzen", "{0} Axça" } },
            { "iap.buy", new[] { "Satın al", "Buy", "Kaufen", "Satın al" } },
            { "iap.done", new[] { "Teşekkürler! Reklamlar kaldırıldı.", "Thank you! Ads removed.", "Danke! Werbung entfernt.", "Təşəkkürlər! Reklamlar götürüldü." } },
            { "iap.fail", new[] { "Satın alma tamamlanamadı", "Purchase could not be completed", "Kauf konnte nicht abgeschlossen werden", "Alış tamamlanmadı" } },
            { "iap.noads", new[] { "Reklamları kaldır", "Remove ads", "Werbung entfernen", "Reklamları götür" } },
            { "iap.noadsB", new[] { "Bölüm aralarındaki reklamlar bir daha çıkmaz. Ödüllü reklamlar yalnızca sen istersen.", "No more ads between levels. Rewarded ads stay optional.", "Keine Werbung mehr zwischen den Leveln. Belohnungswerbung bleibt freiwillig.", "Bölmələr arasındakı reklamlar bir daha çıxmır. Mükafatlı reklamlar yalnız sən istəsən." } },
            { "iap.restore", new[] { "Alımları geri yükle", "Restore purchases", "Käufe wiederherstellen", "Alışları bərpa et" } },
            { "iap.restored", new[] { "Alımlar geri yüklendi", "Purchases restored", "Käufe wiederhergestellt", "Alışlar bərpa olundu" } },
            { "iap.none", new[] { "Geri yüklenecek alım bulunamadı", "No purchases to restore", "Keine Käufe zum Wiederherstellen", "Bərpa olunacaq alış tapılmadı" } },
            { "iap.unavailable", new[] { "Mağazaya şu an bağlanılamıyor", "Store is unavailable right now", "Store gerade nicht erreichbar", "Mağazaya hazırda qoşulmaq olmur" } },
            { "purse", new[] { "Akçe kesesi +{0}", "Coin purse +{0}", "Münzbeutel +{0}", "Axça kisəsi +{0}" } },
            { "col.btn", new[] { "Dükkânım", "My Shop", "Mein Laden", "Dükanım" } },
            { "shopd.title", new[] { "Hayri Usta'nın Dükkânı", "Master Hayri's Shop", "Meister Hayris Laden", "Hayri Ustanın Dükanı" } },
            { "shopd.sign", new[] { "Üçte Üç", "Triple Bazaar", "Triple Bazaar", "Triple Bazaar" } },
            { "shopd.buyQ", new[] { "Dükkâna yerleştirilsin mi?", "Place it in the shop?", "Im Laden aufstellen?", "Dükana qoyulsun?" } },
            { "shopd.prog", new[] { "{0} / {1} eşya", "{0} / {1} items", "{0} / {1} Dinge", "{0} / {1} əşya" } },
            { "shopd.next", new[] { "Sıradaki: Bölüm {0}", "Next: level {0}", "Nächstes: Level {0}", "Növbəti: Bölmə {0}" } },
            { "shopd.unlocked", new[] { "Dükkân için yeni eşya: {0}", "New for your shop: {0}", "Neu für deinen Laden: {0}", "Dükan üçün yeni əşya: {0}" } },
            { "shop.d_sign", new[] { "Dükkân Tabelası", "Shop Sign", "Ladenschild", "Dükan Lövhəsi" } },
            { "shop.d_lamp", new[] { "Mozaik Lamba", "Mosaic Lamp", "Mosaiklampe", "Mozaika Lampa" } },
            { "shop.d_counter", new[] { "Ceviz Tezgâh", "Walnut Counter", "Walnusstheke", "Qoz Piştaxta" } },
            { "shop.d_shelf", new[] { "Rulo Halı Rafı", "Rolled Rug Shelf", "Rollteppich-Regal", "Rulon Xalça Rəfi" } },
            { "shop.d_hanging", new[] { "Duvar Halısı", "Wall Rug", "Wandteppich", "Divar Xalçası" } },
            { "shop.d_samovar", new[] { "Bakır Semaver", "Copper Samovar", "Kupfersamowar", "Mis Samovar" } },
            { "shop.d_geranium", new[] { "Sardunya", "Geranium", "Geranie", "Ətirşah" } },
            { "shop.d_rack", new[] { "Kilim Askısı", "Kilim Rack", "Kelim-Ständer", "Kilim Asılqanı" } },
            { "shop.d_stack", new[] { "Katlı Halılar", "Folded Rugs", "Gefaltete Teppiche", "Qatlanmış Xalçalar" } },
            { "shop.d_tiles", new[] { "İznik Çini", "İznik Tile", "İznik-Fliese", "İznik Kaşısı" } },
            { "shop.d_stool", new[] { "Kadife Tabure", "Velvet Stool", "Samthocker", "Məxmər Kətil" } },
            { "shop.d_coffee", new[] { "Kahve Takımı", "Coffee Set", "Kaffeeservice", "Qəhvə Dəsti" } },
            { "shop.d_loom", new[] { "Dokuma Tezgâhı", "Weaving Loom", "Webstuhl", "Toxuculuq Dəzgahı" } },
            { "shop.d_yarn", new[] { "Yün Sepeti", "Yarn Basket", "Wollkorb", "Yun Səbəti" } },
            { "shop.d_door", new[] { "Ahşap Kapı", "Wooden Door", "Holztür", "Taxta Qapı" } },
            { "shop.d_cushion", new[] { "Kilim Minder", "Kilim Cushion", "Kelim-Kissen", "Kilim Döşəkçə" } },
            { "album.title", new[] { "Çarşı Albümü", "Bazaar Album", "Basar-Album", "Bazar Albomu" } },
            { "album.sub", new[] { "{0} / {1} dükkân", "{0} / {1} shops", "{0} / {1} Läden", "{0} / {1} dükan" } },
            { "album.new", new[] { "ALBÜME YENİ DÜKKÂN!", "NEW SHOP IN THE ALBUM!", "NEUER LADEN IM ALBUM!", "ALBOMA YENİ DÜKAN!" } },
            { "album.newShort", new[] { "Yeni", "New", "Neu", "Yeni" } },
            { "album.page", new[] { "Sayfa {0} / {1}", "Page {0} / {1}", "Seite {0} / {1}", "Səhifə {0} / {1}" } },
            { "album.locked", new[] { "Bu dükkâna yolculukta ulaşınca açılır.", "Reach this shop on your journey to unlock it.", "Erreiche diesen Laden auf deiner Reise.", "Bu dükana səyahətdə çatanda açılır." } },
            { "map.title", new[] { "Çarşı Yolu", "Bazaar Lane", "Basargasse", "Bazar Yolu" } },
            { "map.sub", new[] { "Bitirdiğin bölümlere dokun, tekrar oyna ve yıldız topla", "Tap finished levels to replay and collect stars", "Tippe auf geschaffte Level, um Sterne zu sammeln", "Bitirdiyin bölmələrə toxun, yenidən oyna və ulduz topla" } },
            { "map.journey", new[] { "Çarşı Dükkânları", "Bazaar Shops", "Basarläden", "Bazar Dükanları" } },
            { "map.journeySub", new[] { "Tamamlanan bölüm: {0}/{1}", "Levels completed: {0}/{1}", "Geschaffte Level: {0}/{1}", "Tamamlanan bölmə: {0}/{1}" } },
            { "map.range", new[] { "Bölüm {0}–{1}", "Levels {0}–{1}", "Level {0}–{1}", "Bölmə {0}–{1}" } },
            { "map.here", new[] { "Sıradaki bölüm", "Up next", "Als Nächstes", "Növbəti bölmə" } },
            { "map.locked", new[] { "Bölüm {0}'e gelince açılır", "Opens at level {0}", "Öffnet bei Level {0}", "{0}-ci bölmədə açılır" } },
            { "map.master", new[] { "Son dükkândan sonra Usta modu: daha zor tezgâhlar", "After the last shop, Master mode: tougher counters", "Nach dem letzten Laden: Meistermodus", "Son dükandan sonra Usta rejimi: daha çətin piştaxtalar" } },
            { "stop.title", new[] { "{0} açıldı!", "{0} is open!", "{0} ist eröffnet!", "{0} açıldı!" } },
            { "ach.title", new[] { "Rozetler", "Badges", "Abzeichen", "Nişanlar" } },
            { "ach.first.d", new[] { "İlk bölümünü bitir", "Finish your first level", "Schaffe dein erstes Level", "İlk bölməni bitir" } },
            { "ach.d7.d", new[] { "7 gün üst üste günün bulmacasını bitir", "Finish the daily puzzle 7 days in a row", "Schaffe das Tagesrätsel 7 Tage in Folge", "7 gün dalbadal günün tapmacasını bitir" } },
            { "ach.sub", new[] { "{0} / {1} rozet kazanıldı", "{0} of {1} badges earned", "{0} von {1} Abzeichen", "{0} / {1} nişan qazanıldı" } },
            { "ach.new", new[] { "Yeni rozet: {0}", "New badge: {0}", "Neues Abzeichen: {0}", "Yeni nişan: {0}" } },
            { "ach.first.t", new[] { "İlk Tezgâh", "First Counter", "Erste Theke", "İlk Piştaxta" } },
            { "ach.l60.t", new[] { "İlk Dükkân", "First Shop", "Erster Laden", "İlk Dükan" } },
            { "ach.l60.d", new[] { "20 bölüm bitir", "Finish 20 levels", "Schaffe 20 Level", "20 bölmə bitir" } },
            { "ach.l120.t", new[] { "Çarşı Esnafı", "Bazaar Regular", "Basar-Stammgast", "Bazar Əsnafı" } },
            { "ach.l120.d", new[] { "60 bölüm bitir", "Finish 60 levels", "Schaffe 60 Level", "60 bölmə bitir" } },
            { "ach.l240.t", new[] { "Yüz Tezgâh", "A Hundred Counters", "Hundert Theken", "Yüz Piştaxta" } },
            { "ach.l240.d", new[] { "100 bölüm bitir", "Finish 100 levels", "Schaffe 100 Level", "100 bölmə bitir" } },
            { "ach.l480.t", new[] { "Çarşı Ustası", "Bazaar Master", "Basarmeister", "Bazar Ustası" } },
            { "ach.l480.d", new[] { "150 bölüm bitir", "Finish 150 levels", "Schaffe 150 Level", "150 bölmə bitir" } },
            { "ach.s100.t", new[] { "Yıldız Toplayıcı", "Star Collector", "Sternesammler", "Ulduz Toplayan" } },
            { "ach.s100.d", new[] { "100 yıldız kazan", "Earn 100 stars", "Sammle 100 Sterne", "100 ulduz qazan" } },
            { "ach.s500.t", new[] { "Yıldız Yağmuru", "Star Shower", "Sternenregen", "Ulduz Yağışı" } },
            { "ach.s500.d", new[] { "300 yıldız kazan", "Earn 300 stars", "Verdiene 300 Sterne", "300 ulduz qazan" } },
            { "ach.p25.t", new[] { "Üçte Üç", "Three for Three", "Volltreffer", "Üçdə Üç" } },
            { "ach.p25.d", new[] { "25 bölümü 3 yıldızla bitir", "Finish 25 levels with 3 stars", "Schließe 25 Level mit 3 Sternen ab", "25 bölməni 3 ulduzla bitir" } },
            { "ach.d7.t", new[] { "Haftanın Çırağı", "Apprentice of the Week", "Lehrling der Woche", "Həftənin Şagirdi" } },
            { "ach.clean20.t", new[] { "Yardımsız", "No Help Needed", "Ohne Hilfe", "Köməksiz" } },
            { "ach.clean20.d", new[] { "Güçlendirici kullanmadan üst üste 20 bölüm", "20 levels in a row without boosters", "20 Level in Folge ohne Booster", "Gücləndiricisiz dalbadal 20 bölmə" } },
            { "ach.shop8.t", new[] { "Dükkân Açıldı", "Open for Business", "Laden eröffnet", "Dükan Açıldı" } },
            { "ach.shop8.d", new[] { "Dükkâna 8 eşya yerleştir", "Place 8 items in the shop", "Stelle 8 Dinge im Laden auf", "Dükana 8 əşya qoy" } },
            { "ach.album.t", new[] { "Koleksiyoncu", "Collector", "Sammler", "Kolleksiyaçı" } },
            { "ach.album.d", new[] { "Albümde 8 dükkânı tamamla", "Complete all 8 shops in the album", "Vervollständige alle 8 Läden im Album", "Albomda 8 dükanı tamamla" } },
            { "ach.gum.t", new[] { "Sakız Avcısı", "Gum Hunter", "Kaugummijäger", "Saqqız Ovçusu" } },
            { "ach.gum.d", new[] { "50 sakız kazı", "Scrape off 50 pieces of gum", "Kratze 50 Kaugummis ab", "50 saqqız qaşı" } },
            { "ach.items.t", new[] { "Hazine Avcısı", "Treasure Hunter", "Schatzsucher", "Xəzinə Ovçusu" } },
            { "ach.items.d", new[] { "40 kayıp eşya bul", "Find 40 lost treasures", "Finde 40 verlorene Schätze", "40 itmiş əşya tap" } },
            { "ach.knots.t", new[] { "Tarakçı", "Fringe Fixer", "Fransen-Profi", "Daraqçı" } },
            { "ach.knots.d", new[] { "30 saçak düğümü çöz", "Untangle 30 fringe knots", "Löse 30 Fransenknoten", "30 saçaq düyünü aç" } },
            { "ach.tears.t", new[] { "Terzi", "Tailor", "Schneider", "Dərzi" } },
            { "ach.tears.d", new[] { "20 yırtık dik", "Sew up 20 tears", "Nähe 20 Risse", "20 cırıq tik" } },
            { "set.title", new[] { "Ayarlar", "Settings", "Einstellungen", "Parametrlər" } },
            { "set.sfx", new[] { "Ses efektleri", "Sound effects", "Soundeffekte", "Səs effektləri" } },
            { "set.music", new[] { "Müzik", "Music", "Musik", "Musiqi" } },
            { "set.haptics", new[] { "Titreşim", "Haptics", "Vibration", "Vibrasiya" } },
            { "set.motion", new[] { "Hareketi azalt", "Reduce motion", "Bewegung reduzieren", "Hərəkəti azalt" } },
            { "set.remind", new[] { "Günlük hatırlatma", "Daily reminder", "Tägliche Erinnerung", "Gündəlik xatırlatma" } },
            { "set.lang", new[] { "Dil", "Language", "Sprache", "Dil" } },
            { "set.langName", new[] { "Türkçe", "English", "Deutsch", "Azərbaycan" } },
            { "set.stats", new[] { "İstatistikler", "Statistics", "Statistik", "Statistika" } },
            { "set.gc", new[] { "Game Center", "Game Center", "Game Center", "Game Center" } },
            { "set.howto", new[] { "Nasıl oynanır", "How to play", "Spielanleitung", "Necə oynanılır" } },
            { "set.adPrivacy", new[] { "Reklam gizliliği", "Ad privacy", "Werbe-Datenschutz", "Reklam məxfiliyi" } },
            { "set.privacy", new[] { "Gizlilik politikası", "Privacy policy", "Datenschutz", "Məxfilik siyasəti" } },
            { "set.home", new[] { "Ana sayfa", "Home", "Startseite", "Ana səhifə" } },
            { "set.reset", new[] { "İlerlemeyi sıfırla", "Reset progress", "Fortschritt zurücksetzen", "İrəliləyişi sıfırla" } },
            { "set.resetQ", new[] { "Tüm ilerleme ve Akçeler silinecek. Emin misin?", "All progress and coins will be deleted. Are you sure?", "Aller Fortschritt und alle Münzen werden gelöscht. Sicher?", "Bütün irəliləyiş və Axçalar silinəcək. Əminsən?" } },
            { "set.resetYes", new[] { "Evet, sıfırla", "Yes, reset", "Ja, zurücksetzen", "Bəli, sıfırla" } },
            { "set.version", new[] { "Sürüm {0}  ·  D&S Co.", "Version {0}  ·  D&S Co.", "Version {0}  ·  D&S Co.", "Versiya {0}  ·  D&S Co." } },
            { "set.close", new[] { "Kapat", "Close", "Schließen", "Bağla" } },
            { "set.on", new[] { "Açık", "On", "An", "Açıq" } },
            { "set.off", new[] { "Kapalı", "Off", "Aus", "Bağlı" } },
            { "howto.title", new[] { "NASIL OYNANIR", "HOW TO PLAY", "SPIELANLEITUNG", "NECƏ OYNANILIR" } },
            { "st.title", new[] { "İstatistikler", "Statistics", "Statistik", "Statistika" } },
            { "st.levels", new[] { "Bitirilen bölüm", "Levels finished", "Abgeschlossene Level", "Bitirilən bölmə" } },
            { "st.stars", new[] { "Toplam yıldız", "Total stars", "Sterne gesamt", "Ümumi ulduz" } },
            { "st.perfect", new[] { "3 yıldızlı bölüm", "3-star levels", "3-Sterne-Level", "3 ulduzlu bölmə" } },
            { "st.daily", new[] { "Bitirilen günün bulmacası", "Daily puzzles finished", "Geschaffte Tagesrätsel", "Bitirilən günün tapmacası" } },
            { "st.dbest", new[] { "En uzun günlük seri", "Longest daily streak", "Längste Tagesserie", "Ən uzun gündəlik seriya" } },
            { "st.clean", new[] { "En uzun güçlendiricisiz seri", "Longest no-booster run", "Längste Serie ohne Booster", "Ən uzun gücləndiricisiz seriya" } },
            { "st.carpets", new[] { "Bitirilen bölüm", "Levels finished", "Geschaffte Level", "Bitirilən bölmə" } },
            { "st.gum", new[] { "Kazınan sakız", "Gum scraped", "Kaugummi entfernt", "Qaşınan saqqız" } },
            { "st.items", new[] { "Bulunan eşya", "Treasures found", "Gefundene Schätze", "Tapılan əşya" } },
            { "st.tears", new[] { "Dikilen yırtık", "Tears sewn", "Genähte Risse", "Tikilən cırıq" } },
            { "st.album", new[] { "Albüm", "Album", "Album", "Albom" } },
            { "st.hints", new[] { "Hayri Usta'dan ipucu", "Hints from Master Hayri", "Tipps von Meister Hayri", "Hayri Ustadan ipucu" } },
            { "st.badges", new[] { "Rozet", "Badges", "Abzeichen", "Nişan" } },
            { "st.time", new[] { "Oyun süresi", "Time played", "Spielzeit", "Oyun müddəti" } },
            { "st.hm", new[] { "{0} sa {1} dk", "{0}h {1}m", "{0} Std. {1} Min.", "{0} saat {1} dəq" } },
            { "st.m", new[] { "{0} dk", "{0}m", "{0} Min.", "{0} dəq" } },
            { "share.btn", new[] { "Paylaş", "Share", "Teilen", "Paylaş" } },
            { "share.copied", new[] { "Sonuç panoya kopyalandı", "Result copied to clipboard", "Ergebnis kopiert", "Nəticə kopyalandı" } },
            { "share.days", new[] { "{0} gün", "{0} days", "{0} Tage", "{0} gün" } },
            { "share.moves", new[] { "{0} sürtme", "{0} strokes", "{0} Striche", "{0} sürtmə" } },
            { "share.daily", new[] { "Üçte Üç · Günün Bulmacası {0}", "Triple Bazaar · Daily Puzzle {0}", "Triple Bazaar · Tagesrätsel {0}", "Triple Bazaar · Günün Tapmacası {0}" } },
            { "push.title", new[] { "Günün bulmacası hazır", "Today's puzzle is ready", "Das Tagesrätsel ist da", "Günün tapmacası hazırdır" } },
            { "push.body", new[] { "Hayri Usta yeni bir tezgâhla seni bekliyor.", "Master Hayri is waiting with a fresh counter.", "Meister Hayri wartet mit einer neuen Theke.", "Hayri Usta yeni piştaxta ilə səni gözləyir." } },
            { "push.bodyStreak", new[] { "{0} günlük serini bozma, bugünün bulmacasını bitir!", "Keep your {0}-day streak: finish today's puzzle!", "Halte deine {0}-Tage-Serie: schaffe das Tagesrätsel!", "{0} günlük seriyanı pozma, bugünün tapmacasını bitir!" } },
            { "push.askT", new[] { "Hatırlatayım mı?", "Want a reminder?", "Erinnerung gefällig?", "Xatırladım?" } },
            { "push.askB", new[] { "Her akşam 20:00'de günün bulmacasını hatırlatayım, serin bozulmasın.", "I'll remind you of the daily puzzle at 8 pm so your streak stays alive.", "Ich erinnere dich um 20 Uhr an das Tagesrätsel.", "Hər axşam 20:00-da günün tapmacasını xatırladım, seriyan pozulmasın." } },
            { "push.yes", new[] { "Evet, hatırlat", "Yes, remind me", "Ja, erinnern", "Bəli, xatırlat" } },
            { "gc.editor", new[] { "Game Center yalnızca iPhone ve iPad'de", "Game Center works on iPhone and iPad", "Game Center nur auf iPhone und iPad", "Game Center yalnız iPhone və iPad-də" } },
            { "gc.signin", new[] { "Game Center'a giriş yapılıyor…", "Signing in to Game Center…", "Anmeldung bei Game Center…", "Game Center-ə daxil olunur…" } },
            { "order.rugs", new[] { "{0}/{1} bölüm", "{0}/{1} levels", "{0}/{1} Level", "{0}/{1} bölmə" } },
            { "order.done", new[] { "Açıldı", "Opened", "Eröffnet", "Açıldı" } },
            { "order.open", new[] { "Dükkânı gör", "View shop", "Laden ansehen", "Dükana bax" } },
            { "order.next", new[] { "Sıradaki dükkân", "Next shop", "Nächster Laden", "Növbəti dükan" } },
            { "win.stamp", new[] { "ÜÇTE ÜÇ", "3 OF 3", "3 VON 3", "ÜÇDƏ ÜÇ" } },
            { "shopd.tab0", new[] { "Dükkân", "Shop", "Laden", "Dükan" } },
            { "shopd.tab1", new[] { "Avlu", "Courtyard", "Hof", "Həyət" } },
            { "shopd.tab2", new[] { "Nadir", "Rare", "Selten", "Nadir" } },
            { "shopd.buyQ1", new[] { "Avluya yerleştirilsin mi?", "Place it in the courtyard?", "Im Hof aufstellen?", "Həyətə qoyulsun?" } },
            { "shopd.buyQ2", new[] { "Bu nadir halı galeriye asılsın mı?", "Hang this rare rug in the gallery?", "Diesen seltenen Teppich in die Galerie hängen?", "Bu nadir xalça qalereyaya asılsın?" } },
            { "album.earlyT", new[] { "Halıyı şimdi aç", "Unlock this rug now", "Teppich jetzt freischalten", "Xalçanı indi aç" } },
            { "album.earlyB", new[] { "Bu halı türünü albüme hemen eklemek ister misin?", "Add this rug type to your album right away?", "Diese Teppichart sofort ins Album aufnehmen?", "Bu xalça növünü albomuna dərhal əlavə etmək istəyirsən?" } },
            { "shop.y_arch", new[] { "Begonvil kemeri", "Bougainvillea arch", "Bougainvillea-Bogen", "Begonvil tağı" } },
            { "shop.y_fountain", new[] { "Çinili çeşme", "Tiled fountain", "Gekachelter Brunnen", "Kaşılı bulaq" } },
            { "shop.y_lemon", new[] { "Limon ağacı", "Lemon tree", "Zitronenbaum", "Limon ağacı" } },
            { "shop.y_bench", new[] { "Kilim minderli bank", "Bench with kilim cushions", "Bank mit Kelimkissen", "Kilim döşəkçəli skamya" } },
            { "shop.y_lanterns", new[] { "Renkli fenerler", "Colourful lanterns", "Bunte Laternen", "Rəngli fənərlər" } },
            { "shop.y_catbed", new[] { "Pamuk'un yatağı", "Pamuk's bed", "Pamuks Bett", "Pamukun yatağı" } },
            { "shop.y_cauldron", new[] { "Bakır kazan", "Copper cauldron", "Kupferkessel", "Mis qazan" } },
            { "shop.y_awning", new[] { "Çizgili tente", "Striped awning", "Gestreifte Markise", "Zolaqlı çardaq" } },
            { "shop.y_wringer", new[] { "Antika halı sıkacağı", "Antique rug wringer", "Antike Teppichmangel", "Antik xalça sıxacağı" } },
            { "ob.kilit", new[] { "Kilitli! Önce anahtarlı karoyu al.", "Locked! Pick the tile with the key first.", "Verschlossen! Nimm zuerst die Kachel mit dem Schlüssel.", "Kilidlidir! Əvvəl açarlı daşı götür." } },
            { "ob.vitrin", new[] { "Vitrin kapalı: {0} üçlü daha yap.", "Glass case closed: make {0} more triples.", "Vitrine geschlossen: noch {0} Dreier.", "Vitrin bağlıdır: daha {0} üçlük et." } },
            { "ob.ip", new[] { "İpin öbür ucu kapalı, önce onun üstünü aç.", "The other end is covered. Clear what's on top of it first.", "Das andere Ende ist verdeckt. Räum erst frei, was darauf liegt.", "İpin o biri ucu örtülüdür, əvvəl onun üstünü aç." } },
            { "ob.altin", new[] { "Altın karo: +{0} Akçe", "Golden tile: +{0} Akçe", "Goldkachel: +{0} Akçe", "Qızıl daş: +{0} Akçe" } },
            { "mus.memnun", new[] { "Teşekkürler! Rafına bir yuva ekledim.", "Thank you! I've added a slot to your shelf.", "Danke! Dein Regal hat jetzt ein Fach mehr.", "Sağ ol! Rəfinə bir yuva əlavə etdim." } },
            { "mus.gitti", new[] { "Müşteri bekleyemedi, gitti.", "The customer couldn't wait and left.", "Der Kunde konnte nicht warten und ging.", "Müştəri gözləyə bilmədi, getdi." } },
            { "mus.cagir", new[] { "Geri çağır", "Call back", "Zurückrufen", "Geri çağır" } },
            { "tn.mus.t", new[] { "Müşterin var!", "You have a customer!", "Kundschaft!", "Müştərin var!" } },
            { "tn.mus.b", new[] { "Müşterinin istediği eşyayı sabrı bitmeden üçle. Bahşişini alırsın, rafın da bu bölümde 8 yuvalı olur!", "Match three of the item the customer wants before their patience runs out. You get a tip, and your shelf has 8 slots for this level!", "Sammle drei vom gewünschten Stück, bevor die Geduld endet. Du bekommst Trinkgeld und in diesem Level 8 Regalfächer!", "Müştərinin istədiyi əşyanı səbri bitmədən üçlə. Bəxşişini alırsan, rəfin də bu bölmədə 8 yuvalı olur!" } },
            { "tn.kilit.t", new[] { "Zincirli karo", "Chained tile", "Kettenkachel", "Zəncirli daş" } },
            { "tn.kilit.b", new[] { "Zincirli karo alınamaz. Anahtarlı karoyu rafa koyunca kilidi açılır.", "You can't pick a chained tile. Put the tile with the key on the shelf to unlock it.", "Eine Kettenkachel lässt sich nicht nehmen. Leg die Kachel mit dem Schlüssel ins Regal, um sie zu öffnen.", "Zəncirli daş götürülmür. Açarlı daşı rəfə qoyanda kilidi açılır." } },
            { "tn.altin.t", new[] { "Altın karo", "Golden tile", "Goldkachel", "Qızıl daş" } },
            { "tn.altin.b", new[] { "Altın karoyu bir üçlüye kat, keseye +8 Akçe düşsün.", "Use the golden tile in a triple and earn +8 Akçe.", "Nutze die Goldkachel in einem Dreier und kassiere +8 Akçe.", "Qızıl daşı bir üçlüyə qat, kisənə +8 Akçe düşsün." } },
            { "tn.cuval.t", new[] { "Çuvallı karo", "Sacked tile", "Sackkachel", "Kisəli daş" } },
            { "tn.cuval.b", new[] { "İçinde ne olduğunu kimse bilmez! Üstündeki karolar kalkınca çuval da açılır.", "Nobody knows what's inside! Clear the tiles on top and the sack opens.", "Niemand weiß, was drin ist! Räum die Kacheln darauf weg, dann öffnet sich der Sack.", "İçində nə olduğunu heç kim bilmir! Üstündəki daşlar qalxanda kisə də açılır." } },
            { "tn.vitrin.t", new[] { "Vitrin camı", "Glass case", "Vitrine", "Vitrin şüşəsi" } },
            { "tn.vitrin.b", new[] { "Camın üstündeki altın sayısı kadar üçlü yap, vitrin açılsın.", "Make as many triples as there are coins on the glass to open the case.", "Bilde so viele Dreier, wie Münzen auf dem Glas sind, dann öffnet sie sich.", "Şüşənin üstündəki qızıl sayı qədər üçlük et, vitrin açılsın." } },
            { "tn.ip.t", new[] { "İple bağlı ikili", "Tied pair", "Verschnürtes Paar", "İplə bağlı cüt" } },
            { "tn.ip.b", new[] { "Birbirine bağlı iki karo rafa birlikte gider. İki boş yuvan olduğundan emin ol!", "Two tied tiles go to the shelf together. Make sure you have two free slots!", "Zwei verschnürte Kacheln wandern zusammen ins Regal. Achte auf zwei freie Fächer!", "Bir-birinə bağlı iki daş rəfə birlikdə gedir. İki boş yuvan olduğuna əmin ol!" } },
            { "hf.btn", new[] { "Haftalık", "Weekly", "Woche", "Həftəlik" } },
            { "hf.title", new[] { "Haftanın Dükkânı", "Shop of the Week", "Laden der Woche", "Həftənin Dükanı" } },
            { "hf.body", new[] { "Bu hafta çarşının gözdesi: {0}! Onun eşyalarından yaptığın her üçlü pazar tezgâhını doldurur.", "This week's favourite: {0}! Every triple of its items fills the market stall.", "Liebling der Woche: {0}! Jeder Dreier mit seinen Sachen füllt den Marktstand.", "Bu həftə bazarın gözdəsi: {0}! Onun əşyalarından etdiyin hər üçlük piştaxtanı doldurur." } },
            { "hf.left", new[] { "Yeni dükkâna {0} gün", "New shop in {0} days", "Neuer Laden in {0} Tagen", "Yeni dükana {0} gün" } },
            { "hf.last", new[] { "Son gün!", "Last day!", "Letzter Tag!", "Son gün!" } },
            { "hf.full", new[] { "Tezgâh doldu!", "The stall is full!", "Der Stand ist voll!", "Piştaxta doldu!" } },
            { "hf.toast", new[] { "Haftanın Dükkânı: ödülün hazır!", "Shop of the Week: your reward is ready!", "Laden der Woche: deine Belohnung ist da!", "Həftənin Dükanı: mükafatın hazırdır!" } },
            { "hf.iki", new[] { "2 kat ilerleme", "Double progress", "Doppelt so schnell", "2 qat irəliləyiş" } },
            { "hf.ikiAcik", new[] { "2 kat açık: {0} üçlü", "Double on: {0} triples", "Doppelt: noch {0} Dreier", "2 qat açıqdır: {0} üçlük" } },
            { "set.big", new[] { "Büyük yazı", "Larger text", "Größere Schrift", "Böyük yazı" } },
            { "push.t2", new[] { "Çarşı seni özledi", "The bazaar misses you", "Der Basar vermisst dich", "Bazar səni darıxdı" } },
            { "push.b2", new[] { "Müşteriler sepetlerini bekliyor. Bir uğrasan?", "Customers are waiting for their baskets. Drop by?", "Die Kunden warten auf ihre Körbe. Schau vorbei!", "Müştərilər səbətlərini gözləyir. Bir baş çək!" } },
            { "push.t3", new[] { "Hayri Usta tezgâhı topladı", "Master Hayri tidied your counter", "Meister Hayri hat aufgeräumt", "Hayri Usta piştaxtanı yığışdırdı" } },
            { "push.b3", new[] { "{0}. bölüm bıraktığın yerde seni bekliyor.", "Level {0} is right where you left it.", "Level {0} wartet genau dort, wo du aufgehört hast.", "{0}. bölmə qoyduğun yerdə səni gözləyir." } },
            { "shop.free", new[] { "Bedava Akçe", "Free Akçe", "Gratis-Akçe", "Pulsuz Akçe" } },
            { "shop.freeB", new[] { "Kısa bir reklam izle, +{0} Akçe al. Bugün kalan: {1}", "Watch a short ad, get +{0} Akçe. Left today: {1}", "Kurze Werbung ansehen, +{0} Akçe. Heute übrig: {1}", "Qısa reklama bax, +{0} Akçe al. Bu gün qalan: {1}" } },
            { "back.again", new[] { "Çıkmak için bir kez daha bas", "Press back again to exit", "Zum Beenden nochmal Zurück", "Çıxmaq üçün bir də bas" } },
        };

        static readonly string[][] months =
        {
            new[] { "Ocak", "Şubat", "Mart", "Nisan", "Mayıs", "Haziran", "Temmuz", "Ağustos", "Eylül", "Ekim", "Kasım", "Aralık" },
            new[] { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" },
            new[] { "Januar", "Februar", "März", "April", "Mai", "Juni", "Juli", "August", "September", "Oktober", "November", "Dezember" },
            new[] { "yanvar", "fevral", "mart", "aprel", "may", "iyun", "iyul", "avqust", "sentyabr", "oktyabr", "noyabr", "dekabr" },
            new[] { "enero", "febrero", "marzo", "abril", "mayo", "junio", "julio", "agosto", "septiembre", "octubre", "noviembre", "diciembre" },
            new[] { "janvier", "février", "mars", "avril", "mai", "juin", "juillet", "août", "septembre", "octobre", "novembre", "décembre" },
            new[] { "gennaio", "febbraio", "marzo", "aprile", "maggio", "giugno", "luglio", "agosto", "settembre", "ottobre", "novembre", "dicembre" },
            new[] { "janeiro", "fevereiro", "março", "abril", "maio", "junho", "julho", "agosto", "setembro", "outubro", "novembro", "dezembro" },
        };
        static readonly string[][] days =
        {
            new[] { "Pazar", "Pazartesi", "Salı", "Çarşamba", "Perşembe", "Cuma", "Cumartesi" },
            new[] { "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" },
            new[] { "Sonntag", "Montag", "Dienstag", "Mittwoch", "Donnerstag", "Freitag", "Samstag" },
            new[] { "bazar", "bazar ertəsi", "çərşənbə axşamı", "çərşənbə", "cümə axşamı", "cümə", "şənbə" },
            new[] { "domingo", "lunes", "martes", "miércoles", "jueves", "viernes", "sábado" },
            new[] { "dimanche", "lundi", "mardi", "mercredi", "jeudi", "vendredi", "samedi" },
            new[] { "domenica", "lunedì", "martedì", "mercoledì", "giovedì", "venerdì", "sabato" },
            new[] { "domingo", "segunda-feira", "terça-feira", "quarta-feira", "quinta-feira", "sexta-feira", "sábado" },
        };

        // kulturden bagimsiz tarih (iOS'ta kultur verisi kirpilabilir)
        public static string Date(System.DateTime d)
        {
            int dw = (int)d.DayOfWeek, m = d.Month - 1, i = Idx;
            switch (i)
            {
                case 1: return days[1][dw] + ", " + months[1][m] + " " + d.Day;
                case 2: return days[2][dw] + ", " + d.Day + ". " + months[2][m];
                case 3: return d.Day + " " + months[3][m] + ", " + days[3][dw];
                case 4: return days[4][dw] + ", " + d.Day + " de " + months[4][m];
                case 5: return days[5][dw] + " " + d.Day + " " + months[5][m];
                case 6: return days[6][dw] + " " + d.Day + " " + months[6][m];
                case 7: return days[7][dw] + ", " + d.Day + " de " + months[7][m];
                default: return d.Day + " " + months[0][m] + " " + days[0][dw];
            }
        }

        // kisa tarih (paylasim metni)
        public static string DateShort(System.DateTime d)
        {
            int m = d.Month - 1;
            switch (Idx)
            {
                case 1: return months[1][m] + " " + d.Day;
                case 2: return d.Day + ". " + months[2][m];
                case 3: return d.Day + " " + months[3][m];
                case 4: return d.Day + " de " + months[4][m];
                case 5: return d.Day + " " + months[5][m];
                case 6: return d.Day + " " + months[6][m];
                case 7: return d.Day + " de " + months[7][m];
                default: return d.Day + " " + months[0][m];
            }
        }

        public static string T(string key)
        {
            if (!t.TryGetValue(key, out var v)) return key;
            int i = Idx;
            if (i >= 4 && UULocEk.T.TryGetValue(key, out var e)) return e[i - 4];
            return i < v.Length && !string.IsNullOrEmpty(v[i]) ? v[i] : v[1];
        }

        public static string F(string key, params object[] args) => string.Format(T(key), args);

        // Turkce/Azerice'ye uygun kucuk harf (I -> ı, İ -> i); cumle icinde ad kullanirken
        public static string Lower(string s)
        {
            if (!Turkic) return s.ToLowerInvariant();
            return s.Replace('I', 'ı').Replace('İ', 'i').ToLowerInvariant();
        }
    }
}
