using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UcteUc
{
    // v2.0 test: yazi tasmasi turu. Yalnizca WebGL adresinde "tasma=1" varsa (ya da editorde) calisir.
    // 4 dilde her ekrani acar, her Text'in sigdigi satir sayisini olcer, tasanlari konsola yazar:
    //   TASMA|dil|ekran|yol|satir/kapasite|punto|kutu|metin
    // Sonunda "TASMA_BITTI|adet" yazar. Oyuncu bu modu hic gormez.
    public static class UUDebugTour
    {
        // ekran turu (CI, Linux oyuncusu): -ekranTuru <klasor>  -> her dil/ekran icin PNG
        public static string ShotDir
        {
            get
            {
                var a = Environment.GetCommandLineArgs();
                for (int i = 0; i < a.Length - 1; i++) if (a[i] == "-ekranTuru") return a[i + 1];
                return null;
            }
        }

        public static bool Wanted
        {
            get
            {
#if UNITY_EDITOR
                return false;
#else
                if (ShotDir != null) return true;
                string u = Application.absoluteURL ?? "";
                return u.Contains("tasma=1");
#endif
            }
        }

        // WebGL ekran turu: ?ekran=1 -> her ekranda konsola EKRAN_CEK yazar, disaridaki Chrome goruntuyu alir
        static bool WebShots => (Application.absoluteURL ?? "").Contains("ekran=1");
        // ?yavas=1 : yuksek cozunurluklu magaza goruntuleri icin (yazilim WebGL yavas cizer) bekleme surelerini uzatir
        static bool Slow => (Application.absoluteURL ?? "").Contains("yavas=1");

        static int count;
        static readonly HashSet<string> seen = new HashSet<string>();

        public static IEnumerator Heartbeat()
        {
            while (true)
            {
                Debug.Log("EKRAN_TURU: kalp " + Time.frameCount + " kare, " + Mathf.RoundToInt(Time.realtimeSinceStartup) + " sn");
                yield return new WaitForSecondsRealtime(5f);
            }
        }

        // ?bot=A-B : A..B bolumlerini oyunun kendi tahtasinda bot oynar (dokunus, raf, eslesme, kazanma karti). Sonuc konsolda BOT| satirlari.
        // ?ongu=1 : bolum oncesi guclendirici denemesi (Cirak + Bereket secili oynat, sonucu ONGUC| satirina yaz)
        public static bool PreWanted => (Application.absoluteURL ?? "").Contains("ongu=1");
        public static IEnumerator PreRun()
        {
            yield return new WaitForSecondsRealtime(2.5f);
            var app = UUApp.I; Clean();
            UUSave.level = 30; UUSave.bStartWater = 2; UUSave.bStartWide = 1;
            app.ShowHome();
            yield return new WaitForSecondsRealtime(0.5f);
            UUHome.SelApprentice = true; UUHome.SelSlot = true;
            app.Play();
            yield return null;
            int total = app.Board.G.tiles.Length, cap = app.Board.G.capacity;
            yield return new WaitForSecondsRealtime(4f);
            Debug.Log("ONGUC|raf yuvasi " + cap + "|karo " + total + "|tahtada kalan " + app.Board.G.aliveCount + "|rafta " + app.Board.G.shelf.Count
                + "|Cirak stok " + UUSave.bStartWater + "|Bereket stok " + UUSave.bStartWide + "|secim " + UUHome.SelApprentice + "/" + UUHome.SelSlot + "|kilit " + app.Board.InputLocked);
            Debug.Log("ONGUC_BITTI");
        }

        public static bool BotWanted => (Application.absoluteURL ?? "").Contains("bot=");
        public static IEnumerator BotRun()
        {
            string u = Application.absoluteURL ?? ""; int q = u.IndexOf("bot=");
            if (q < 0) yield break;
            string v = u.Substring(q + 4); int amp = v.IndexOf('&'); if (amp >= 0) v = v.Substring(0, amp);
            var ab = v.Split('-'); int a = 1, b = 0, step = 1;
            if (ab.Length < 2 || !int.TryParse(ab[0], out a) || !int.TryParse(ab[1], out b)) yield break;
            if (ab.Length > 2) int.TryParse(ab[2], out step);
            yield return new WaitForSecondsRealtime(2f);
            var app = UUApp.I; Clean(); UUSave.level = Mathf.Max(UUSave.level, UULevels.Count);
            int won = 0, lost = 0, err = 0;
            for (int n = a; n <= b; n += Mathf.Max(1, step))
            {
                bool ok = true;
                try { app.PlayLevel(n); } catch (Exception e) { ok = false; err++; Debug.Log("BOT|" + n + "|HATA yukleme|" + e.Message); }
                if (!ok) continue;
                yield return null; yield return null;
                app.Board.InputLocked = false;
                float t0 = Time.realtimeSinceStartup;
                var g = app.Board.G;
                while (!app.Board.Won && !g.lost && Time.realtimeSinceStartup - t0 < 120f) yield return app.Board.VideoPlay(4, 0f);
                yield return new WaitForSecondsRealtime(1.2f);
                string res = app.Board.Won ? "kazandi" : g.lost ? "raf doldu" : "ZAMAN ASIMI";
                if (app.Board.Won) won++; else lost++;
                Debug.Log("BOT|" + n + "|" + res + "|pencere " + app.ModalCount() + "|kalan " + g.aliveCount);
                foreach (Transform c in app.ModalRoot) UnityEngine.Object.Destroy(c.gameObject);
                yield return null;
            }
            {   // siparis defteri denetimi: ilerleme yazildi mi, teslim Akce veriyor mu
                var os = UUOrders.All; string line = "";
                foreach (var o in os) line += o.item + " " + o.have + "/" + o.need + "; ";
                int c0 = UUSave.coins, got = 0, d0 = UUOrders.Delivered;
                for (int i = 0; i < os.Length; i++) got += UUOrders.Claim(i);
                Debug.Log("BOT_SIPARIS|" + line + "|teslim odulu " + got + "|Akce farki " + (UUSave.coins - c0) + "|teslim sayisi " + d0 + "->" + UUOrders.Delivered);
            }
            Debug.Log("BOT_BITTI|kazandi " + won + "|kaybetti " + lost + "|hata " + err);
        }

        public static IEnumerator Run()
        {
            yield return new WaitForSecondsRealtime(3f);
            var app = UUApp.I;
            string oldLang = UUSave.lang;
            var steps = new List<KeyValuePair<string, Action>>
            {
                Step("ana_sayfa", () => { }),
                Step("dukkanlar", () => UUJourneyMap.Show()),
                Step("dukkan_karti", () => UUStopCard.Show(2, null)),
                Step("bolum_haritasi", () => UULevelMap.Show(1, 20, UUJourney.Name(0))),
                Step("carsi", () => UUShop.Show()),
                Step("siparis", () => UUOrdersPanel.Show()),
                Step("ayarlar", () => UUSettings.Show(false)),
                Step("istatistik", () => UUStatsPanel.Show()),
                Step("nasil_oynanir", () => UUHowTo.Show()),
                Step("gunun_bulmacasi", () => UUDailyCard.Show()),
                Step("gunun_kazan", () => UUDailyWin.Show(40, 10, 3, null)),
                Step("kazandin", () => UUWin.Show(12, true, 50, 14, 5, 3, null)),
                Step("kutlama", () => UUMilestone.Show(150, null)),
                Step("hafta", () => HaftaAc()), Step("diller", () => UUDilPanel.Show(false)), Step("tanitim0", () => UUTanitim.Show(0, null)), Step("tanitim1", () => UUTanitim.Show(1, null)), Step("tanitim2", () => UUTanitim.Show(2, null)), Step("tanitim3", () => UUTanitim.Show(3, null)), Step("tanitim4", () => UUTanitim.Show(4, null)), Step("tanitim5", () => UUTanitim.Show(5, null)),
                Step("bolum_haritasi2", () => UULevelMap.Show(161, 200, UUJourney.Name(8))), Step("dukkan_karti2", () => UUStopCard.Show(9, null)),
                Step("oyun12_musteri", () => { Clean(); app.PlayLevel(12); }), Step("oyun12_memnun", () => app.Board.DebugMusteri(true)), Step("oyun15_gitti", () => { Clean(); app.PlayLevel(15); app.Board.DebugMusteri(false); }), Step("oyun16_kilit", () => { Clean(); app.PlayLevel(16); }), Step("oyun22_altin", () => { Clean(); app.PlayLevel(22); }), Step("oyun41_vitrin", () => { Clean(); app.PlayLevel(41); }), Step("oyun61_ip", () => { Clean(); app.PlayLevel(61); }), Step("oyun340", () => { Clean(); app.PlayLevel(340); app.Board.DebugShowcase(0.3f); }), Step("oyun420", () => { Clean(); app.PlayLevel(420); app.Board.DebugShowcase(0.15f); }),
                Step("buyuk_ayarlar", () => { UUSave.big = true; UUBuyuk.Yenile(); app.OnLanguageChanged(); app.ShowHome(); UUSettings.Show(false); }), Step("buyuk_carsi", () => UUShop.Show()), Step("buyuk_siparis", () => UUOrdersPanel.Show()), Step("buyuk_hafta", () => HaftaAc()), Step("buyuk_nasil", () => UUHowTo.Show()), Step("buyuk_ana", () => app.ShowHome()), Step("buyuk_son", () => { UUSave.big = false; UUBuyuk.Yenile(); app.OnLanguageChanged(); }),
                Step("oyun5", () => { Clean(); app.PlayLevel(5); }),
                Step("oyun10", () => { Clean(); app.PlayLevel(10); }),
                Step("oyun20", () => { Clean(); app.PlayLevel(20); }),
                Step("oyun75", () => { Clean(); app.PlayLevel(75); }),
                Step("oyun150", () => { Clean(); app.PlayLevel(150); }),
                Step("oyun30_cuval", () => { Clean(); app.PlayLevel(30); }),
                Step("raf_doldu", () => UUOutOfMoves.Show()),
                Step("onay", () => UUConfirm.Show(UULoc2.T("b.bomb.t"), UULoc2.T("b.bomb.b"), "shuffle", 200, () => { }, () => { })),
                Step("ogretici", () => { UUSave.tutorialDone &= ~(1 << 21); app.PlayLevel(1); }),
                Step("ana_on_guc", () => { Clean(); UUSave.level = 30; UUSave.bStartWater = 2; app.ShowHome(); }),
            };
            // magaza gorselleri: ?adim=^mag_ (rafi yari dolu bolumler, ilerlemis oyuncu)
            foreach (var mg in new[] { 34, 36, 75, 190, 225, 268, 300, 345, 385, 430, 480 }) { int no = mg; steps.Add(Step("mag_raf" + no, () => { Clean(); app.PlayLevel(no); app.Board.DebugRaf(); })); }
            steps.Add(Step("mag_ana", () => { Clean(); UUSave.level = 212; UUSave.coins = 2450; UUSave.bStartWater = 2; UUSave.bStartWide = 1; if (UUSave.stars.Length < 211) { var sb = new System.Text.StringBuilder(); for (int i = 0; i < 211; i++) sb.Append(i % 5 == 3 ? '2' : '3'); UUSave.stars = sb.ToString(); } UUSave.InvalidateStars(); app.ShowHome(); }));
            steps.Add(Step("mag_dukkanlar", () => UUJourneyMap.Show())); steps.Add(Step("mag_hafta", () => { UUHafta.DebugSet(52); UUHaftaPanel.Show(); })); steps.Add(Step("mag_siparis", () => UUOrdersPanel.Show())); steps.Add(Step("mag_kazandin", () => UUWin.Show(212, true, 64, 14, 5, 3, null)));
            for (int i = 0; i < 6; i++) UUSave.tutorialDone |= 1 << (22 + i);
            while (GameObject.Find("AcilisKapak") != null) yield return null;      // acilis resmi kalkmadan olcme
            int oldTut = UUSave.tutorialDone, oldM3 = UUSave.bStartWater, oldSG = UUSave.bStartWide, ortu = 0;
            count = 0; seen.Clear();
            string sz = UrlParam("adim"); if (sz != null) { sz = Uri.UnescapeDataString(sz); steps = steps.FindAll(x => System.Text.RegularExpressions.Regex.IsMatch(x.Key, sz)); }
            foreach (var lang in (UrlParam("diller") ?? string.Join(",", UULoc.Langs)).Split(','))
            {
                UUSave.lang = lang;
                app.OnLanguageChanged();
                app.ShowHome();
                yield return new WaitForSecondsRealtime(1.2f);
                foreach (var st in steps)
                {
                    var before = Children(app.ModalRoot);
                    try { st.Value(); } catch (Exception e) { Debug.Log("TASMA_HATA|" + lang + "|" + st.Key + "|" + e.Message); }
                    yield return new WaitForSecondsRealtime(Slow ? 6f : Bekleme(st.Key));
                    Audit(lang, st.Key);
                    AuditOverlap(lang, st.Key);
                    AuditCenter(lang, st.Key); ortu += UUDenetim.Bak(lang, st.Key, app.ModalRoot, seen);
                    if (ShotDir != null) Debug.Log("EKRAN_TURU: " + lang + " " + st.Key);
                    if (WebShots) { Debug.Log("EKRAN_CEK|" + lang + "_" + st.Key); yield return new WaitForSecondsRealtime(Slow ? 9f : 2.5f); }
                    if (ShotDir != null)
                    {
                        System.IO.Directory.CreateDirectory(ShotDir);
                        ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(ShotDir, lang + "_" + st.Key + ".png"));
                        yield return new WaitForEndOfFrame();
                        yield return new WaitForSecondsRealtime(0.4f);
                    }
                    foreach (Transform c in app.ModalRoot) if (!before.Contains(c)) UnityEngine.Object.Destroy(c.gameObject);
                    yield return new WaitForSecondsRealtime(0.25f);
                }
                app.ShowHome();
                yield return new WaitForSecondsRealtime(0.8f);
            }
            UUSave.lang = oldLang;
            UUSave.tutorialDone = oldTut; UUSave.bStartWater = oldM3; UUSave.bStartWide = oldSG;
            UUSave.Save();
            app.OnLanguageChanged();
            Debug.Log("ORTU_BITTI|" + ortu); Debug.Log("TASMA_BITTI|" + count);
            if (sz == null) yield return BotRun();
            if (ShotDir != null) { yield return new WaitForSecondsRealtime(1f); Application.Quit(); }
        }

        // ---------------- v2.0 tanitim videosu ----------------
        // ?video=1&vlang=tr : oyun 30 kare/sn sabit zamanla ilerler (Time.captureFramerate), disaridaki Chrome her kareyi alir.
        // Sahneler: kisa bolum + kazandin -> dolu tezgah + miknatis -> cuvallar -> dukkanlar -> sepetler -> ana sayfa. Sonunda VIDEO_BITTI.
        public static bool VideoMode
        {
            get
            {
#if UNITY_EDITOR
                return false;
#else
                return (Application.absoluteURL ?? "").Contains("video=1");
#endif
            }
        }

        static string UrlParam(string key)
        {
            string u = Application.absoluteURL ?? "";
            int i = u.IndexOf(key + "=");
            if (i < 0) return null;
            int j = u.IndexOfAny(new[] { '&', '#' }, i);
            return j < 0 ? u.Substring(i + key.Length + 1) : u.Substring(i + key.Length + 1, j - i - key.Length - 1);
        }

        static void ClearModals()
        {
            foreach (Transform c in UUApp.I.ModalRoot) UnityEngine.Object.Destroy(c.gameObject);
        }

        public static IEnumerator VideoRun()
        {
            var app = UUApp.I; string lang = UrlParam("vlang") ?? "en"; if (int.TryParse(UrlParam("vust"), out int vu)) UUKenar.DenemeUst = vu / 1000f;      // ustte baslik icin bos yer (binde)
            UUSave.lang = lang; UUSave.sfx = true; Showcase(); UUSave.level = 212; Clean(); app.OnLanguageChanged(); app.ShowHome(); UUAchievements.Check();
            yield return new WaitForSeconds(7f); ClearModals(); yield return null;          // acilis ve bildirimler kayittan once gecsin
            IEnumerator Bolum(int n, float bekle) { ClearModals(); yield return null; Clean(); app.PlayLevel(n); yield return null; if (bekle >= 0) { app.Board.Yerlestir(); yield return new WaitForSeconds(bekle); } }
            // A oncesi: kisa bolumun ilk hamleleri; kayit ucluler uctugu yerden baslar
            UUSave.level = 5; yield return Bolum(5, .4f); yield return app.Board.VideoPlay(5, 0.25f); yield return new WaitForSeconds(0.8f);      // sirasi gelen bolum gibi: kazandin kartinda odul gorunur
            Debug.Log("VIDEO_BASLA"); int kare0 = Time.frameCount;
            void Isaret(string ad) => Debug.Log("VSAHNE|" + ad + "|" + ((Time.frameCount - kare0) / 30f).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));   // kurgu bu saniyeleri kullanir
            Isaret("uclu"); yield return new WaitForSeconds(0.2f); yield return app.Board.VideoPlay(12, 0.40f); yield return app.Board.VideoPlay(999, 0.16f); if (!app.Board.Won) app.Board.DebugWin();
            Isaret("kazandin"); yield return new WaitForSeconds(4.2f);
            // B: raf dolmak uzere, kurtaran hamleler
            Isaret("raf"); UUSave.level = 212; yield return Bolum(36, .3f); app.Board.DebugRaf(); yield return new WaitForSeconds(1.1f); yield return app.Board.VideoPlay(9, 0.44f); yield return new WaitForSeconds(0.6f);
            // C: tezgaha gelen musteri sevinir, raf uzar
            Isaret("musteri"); yield return Bolum(300, 1.4f); yield return app.Board.VideoPlay(3, 0.36f); app.Board.DebugMusteri(true); yield return new WaitForSeconds(2.6f);
            // D: zincir, cam vitrin, cuval + miknatis
            Isaret("engel"); yield return Bolum(190, .3f); app.Board.DebugRaf(); yield return new WaitForSeconds(0.9f); yield return app.Board.VideoPlay(5, 0.36f); app.Board.UseMagnet(); yield return new WaitForSeconds(1.8f);
            // E: dukkanlar, F: Haftanin Dukkani, G: ana sayfa
            Showcase(); UUSave.level = 212; ClearModals(); yield return null; app.ShowHome(); yield return null; ClearModals(); yield return null;
            Isaret("dukkanlar"); UUJourneyMap.Show(); yield return new WaitForSeconds(2.4f);
            Isaret("hafta"); ClearModals(); yield return null; HaftaAc(); yield return new WaitForSeconds(2.4f);
            Isaret("ana"); ClearModals(); yield return null; yield return new WaitForSeconds(2.6f);
            Debug.Log("VIDEO_BITTI");
        }

        // magaza gorselleri icin ilerlemis oyuncu gorunumu (yalniz CI turunda; kayit tarayicida kalir)
        internal static void Showcase()
        {
            UUSave.level = Mathf.Max(UUSave.level, 196); UUSave.coins = 2450; UUSave.decor = 0x1FFF; UUSave.album = 0x2F7B;
            if (UUSave.stars.Length < 195) { var sb = new System.Text.StringBuilder(); for (int i = 0; i < 195; i++) sb.Append(i % 5 == 3 ? '2' : '3'); UUSave.stars = sb.ToString(); }
            UUSave.bookSeen = UUSave.album; UUSave.InvalidateStars(); UUSave.Save(); UUApp.I.RefreshHome();
        }

        // Haftanin Dukkani 10. bolumde acilir: turda gecici olarak acik say
        static void HaftaAc() { int lv = UUSave.level; UUSave.level = Mathf.Max(lv, 30); UUHafta.DebugSet(52); UUHaftaPanel.Show(); UUSave.level = lv; }

        static void Clean() { UUSave.tutorialDone = 0x7FFFFFFF; UUSave.bStartWater = 0; UUSave.bStartWide = 0; }

        static KeyValuePair<string, Action> Step(string n, Action a) => new KeyValuePair<string, Action>(n, a);

        // cekim artik tam bu surenin sonunda donar: yildiz dolmasi gibi uzun canlandirmalar bitmis olsun
        static float Bekleme(string ad) => ad.Contains("raf") ? 6f : ad.Contains("kazan") || ad.Contains("kutla") ? 4.4f : 1.7f;   // raf: taslar rafa insin

        static HashSet<Transform> Children(Transform t)
        {
            var h = new HashSet<Transform>();
            foreach (Transform c in t) h.Add(c);
            return h;
        }

        // Ust uste binen yazilar: cizilen harflerin kutulari (dunya koordinati) kesisiyorsa BINME satiri yazar.
        static void AuditOverlap(string lang, string screen)
        {
            var list = new List<KeyValuePair<Text, Rect>>();
            foreach (var tx in UnityEngine.Object.FindObjectsByType<Text>(FindObjectsSortMode.None))
            {
                if (!tx.isActiveAndEnabled || string.IsNullOrEmpty(tx.text) || tx.color.a < 0.05f) continue;
                bool hidden = false;
                foreach (var cg in tx.GetComponentsInParent<CanvasGroup>()) if (cg.alpha < 0.05f) { hidden = true; break; }
                if (hidden) continue;
                var verts = tx.cachedTextGenerator.verts;
                if (verts == null || verts.Count < 4) continue;
                float ppu = tx.pixelsPerUnit <= 0 ? 1f : tx.pixelsPerUnit;
                float x0 = 1e9f, y0 = 1e9f, x1 = -1e9f, y1 = -1e9f;
                for (int i = 0; i < verts.Count; i++)
                {
                    var w = tx.transform.TransformPoint(verts[i].position / ppu);
                    x0 = Mathf.Min(x0, w.x); x1 = Mathf.Max(x1, w.x); y0 = Mathf.Min(y0, w.y); y1 = Mathf.Max(y1, w.y);
                }
                if (x1 - x0 < 0.5f || y1 - y0 < 0.5f) continue;
                list.Add(new KeyValuePair<Text, Rect>(tx, Rect.MinMaxRect(x0, y0, x1, y1)));
            }
            for (int a = 0; a < list.Count; a++)
                for (int b = a + 1; b < list.Count; b++)
                {
                    Rect A = list[a].Value, B = list[b].Value;
                    float ix = Mathf.Min(A.xMax, B.xMax) - Mathf.Max(A.xMin, B.xMin), iy = Mathf.Min(A.yMax, B.yMax) - Mathf.Max(A.yMin, B.yMin);
                    if (ix <= 0 || iy <= 0) continue;
                    float small = Mathf.Min(A.width * A.height, B.width * B.height);
                    if (ix * iy < small * 0.12f) continue;
                    // ayri pencerelerdeki (ust uste acilan) yazilar sayilmaz: ayni pencere kokunde olmali
                    if (RootOf(list[a].Key.transform) != RootOf(list[b].Key.transform)) continue;
                    string k = "B|" + lang + "|" + Path(list[a].Key.transform) + "|" + Path(list[b].Key.transform);
                    if (seen.Add(k)) { count++; Debug.Log("BINME|" + lang + "|" + screen + "|" + list[a].Key.text.Replace("\n", " ") + " <> " + list[b].Key.text.Replace("\n", " ") + "|" + Path(list[a].Key.transform)); }
                }
        }

        // Ortalama denetimi: pencere kartinin dogrudan cocuklari satir satir gruplanir; her satirin toplam
        // genisliginin ortasi kartin ortasindan 10 birimden fazla kaciksa ORTA satiri yazar.
        static readonly Vector3[] corners = new Vector3[4];
        static Rect WorldRect(RectTransform rt) { rt.GetWorldCorners(corners); return Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y); }
        static void AuditCenter(string lang, string screen)
        {
            foreach (Transform modal in UUApp.I.ModalRoot)
            {
                var zemin = modal.Find("Kart/Zemin") as RectTransform;
                if (zemin == null || !modal.gameObject.activeInHierarchy) continue;
                Rect card = WorldRect(zemin);
                float unit = card.width / Mathf.Max(1f, zemin.rect.width);   // 1 tasarim birimi kac dunya birimi
                var items = new List<KeyValuePair<string, Rect>>();
                foreach (Transform ch in zemin)
                {
                    if (!ch.gameObject.activeInHierarchy) continue;
                    string n = ch.name;
                    if (n == "Kapat" || n == "Kemer" || n == "Isinlar" || n == "Damga" || n == "Gorunum" || n == "Cerceve" || n == "Golge") continue;
                    var rt = ch as RectTransform; if (rt == null) continue;
                    Rect r = WorldRect(rt);
                    var tx = ch.GetComponent<Text>();
                    if (tx != null)
                    {   // yazi: kutusu degil, cizilen harflerin genisligi
                        var verts = tx.cachedTextGenerator.verts; if (verts == null || verts.Count < 4) continue;
                        float ppu = tx.pixelsPerUnit <= 0 ? 1f : tx.pixelsPerUnit, x0 = 1e9f, x1 = -1e9f, y0 = 1e9f, y1 = -1e9f;
                        for (int i = 0; i < verts.Count; i++) { var w = ch.TransformPoint(verts[i].position / ppu); x0 = Mathf.Min(x0, w.x); x1 = Mathf.Max(x1, w.x); y0 = Mathf.Min(y0, w.y); y1 = Mathf.Max(y1, w.y); }
                        r = Rect.MinMaxRect(x0, y0, x1, y1);
                    }
                    if (r.width < 2 * unit || r.width > card.width * 0.97f) continue;
                    items.Add(new KeyValuePair<string, Rect>(n + (tx != null ? ":" + tx.text.Replace("\n", " ") : ""), r));
                }
                var used = new bool[items.Count];
                for (int a = 0; a < items.Count; a++)
                {
                    if (used[a]) continue;
                    Rect u = items[a].Value; string names = items[a].Key; used[a] = true;
                    for (int b = a + 1; b < items.Count; b++)
                    {
                        if (used[b]) continue;
                        Rect B = items[b].Value;
                        float oy = Mathf.Min(u.yMax, B.yMax) - Mathf.Max(u.yMin, B.yMin);
                        if (oy > Mathf.Min(u.height, B.height) * 0.5f) { u = Rect.MinMaxRect(Mathf.Min(u.xMin, B.xMin), Mathf.Min(u.yMin, B.yMin), Mathf.Max(u.xMax, B.xMax), Mathf.Max(u.yMax, B.yMax)); names += " + " + items[b].Key; used[b] = true; }
                    }
                    float off = (u.center.x - card.center.x) / unit;
                    if (Mathf.Abs(off) > 10f)
                    {
                        string k = "O|" + lang + "|" + modal.name + "|" + names;
                        if (seen.Add(k)) { count++; Debug.Log("ORTA|" + lang + "|" + screen + "|" + Mathf.RoundToInt(off) + "|" + names); }
                    }
                }
            }
        }

        static Transform RootOf(Transform t)
        {
            var mr = UUApp.I.ModalRoot;
            while (t.parent != null && t.parent != mr && t.parent.parent != null) t = t.parent;
            return t;
        }

        static void Audit(string lang, string screen)
        {
            foreach (var tx in UnityEngine.Object.FindObjectsByType<Text>(FindObjectsSortMode.None))
            {
                if (!tx.isActiveAndEnabled || string.IsNullOrEmpty(tx.text) || tx.color.a < 0.05f) continue;
                if (tx.GetComponent<UUTapThrough>() != null) continue;
                bool hidden = false;
                foreach (var cg in tx.GetComponentsInParent<CanvasGroup>()) if (cg.alpha < 0.05f) { hidden = true; break; }
                if (hidden) continue;
                var r = tx.rectTransform.rect;
                if (r.width < 4f) continue;
                if (tx.resizeTextForBestFit)
                {
                    // kucultmeli yazi: yalnizca kesilmisse (tum harfler gorunmuyorsa) tasma say
                    var cg2 = new TextGenerator();                      // cizilmemis (kaydirma disi) yazilar icin de olc
                    cg2.Populate(tx.text, tx.GetGenerationSettings(new Vector2(r.width, r.height)));
                    if (tx.verticalOverflow == VerticalWrapMode.Overflow && cg2.lineCount > 1)
                    {
                        float top = 0; foreach (var ln in cg2.lines) top += ln.height; top /= Mathf.Max(0.0001f, tx.pixelsPerUnit);
                        if (top > r.height + tx.fontSize * 0.4f && seen.Add(lang + "|D|" + Path(tx.transform) + "|" + tx.text)) { count++; Debug.Log("TASMA|" + lang + "|" + screen + "|" + Path(tx.transform) + "|dikey " + cg2.lineCount + " satir " + Mathf.RoundToInt(top) + "|" + tx.fontSize + "|" + Mathf.RoundToInt(r.width) + "x" + Mathf.RoundToInt(r.height) + "|" + tx.text.Replace("\n", "⏎")); }
                    }
                    int need = tx.text.Replace("\n", "").Replace(" ", "").Length;
                    int vis = 0;
                    for (int ci = 0; ci < cg2.characterCountVisible && ci < tx.text.Length; ci++) if (tx.text[ci] != ' ' && tx.text[ci] != '\n') vis++;
                    if (vis < need)
                    {
                        string k2 = lang + "|" + Path(tx.transform) + "|" + tx.text;
                        if (seen.Add(k2)) { count++; Debug.Log("TASMA|" + lang + "|" + screen + "|" + Path(tx.transform) + "|kesik " + vis + "/" + need + "|" + tx.fontSize + "|" + Mathf.RoundToInt(r.width) + "x" + Mathf.RoundToInt(r.height) + "|" + tx.text.Replace("\n", "⏎")); }
                    }
                    continue;
                }
                var set = tx.GetGenerationSettings(new Vector2(r.width, r.height));
                set.verticalOverflow = VerticalWrapMode.Overflow;
                set.horizontalOverflow = HorizontalWrapMode.Wrap;
                var gen = new TextGenerator();
                gen.Populate(tx.text, set);
                int lines = gen.lineCount;
                float lh = tx.fontSize * tx.lineSpacing * 1.32f;
                int cap = Mathf.Max(1, Mathf.FloorToInt((r.height + tx.fontSize * 0.45f) / lh));
                string why = null;
                if (lines > cap) why = lines + "/" + cap;
                else
                {
                    // tek bir kelime kutudan genis mi
                    var one = tx.GetGenerationSettings(new Vector2(r.width, r.height));
                    one.horizontalOverflow = HorizontalWrapMode.Overflow;
                    foreach (var w in tx.text.Split(' ', '\n'))
                    {
                        if (w.Length < 2) continue;
                        float pw = gen.GetPreferredWidth(w, one) / Mathf.Max(0.0001f, tx.pixelsPerUnit);
                        if (pw > r.width * 1.02f) { why = "kelime:" + w; break; }
                    }
                }
                if (why == null) continue;
                string key = lang + "|" + Path(tx.transform) + "|" + tx.text;
                if (!seen.Add(key)) continue;
                count++;
                Debug.Log("TASMA|" + lang + "|" + screen + "|" + Path(tx.transform) + "|" + why + "|" + tx.fontSize + "|" +
                          Mathf.RoundToInt(r.width) + "x" + Mathf.RoundToInt(r.height) + "|" + tx.text.Replace("\n", "⏎"));
            }
        }

        static string Path(Transform t)
        {
            string p = t.name;
            for (int i = 0; i < 4 && t.parent != null; i++) { t = t.parent; p = t.name + "/" + p; }
            return p;
        }
    }

    // isaretleyici: olcumden muaf tutulacak yazilar icin (su an kullanilmiyor)
    public class UUTapThrough : MonoBehaviour { }
}
