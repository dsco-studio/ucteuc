using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace PatiVapuru
{
    // Test turlari (yalniz WebGL adresinde istenirse): ?tasma=1[&ekran=1][&yavas=1][&diller=tr,de][&kisa=1] ekran + yazi denetimi, ?bot=A-B[-adim][&hiz=3][&yard=1] bolumleri oynar,
    // ?video=1&vlang=tr tanitim videosu. Satirlar: TASMA (kesik yazi), BINME (ust uste yazi), ORTA (ortalanmamis satir).
    public static class PVDebugTour
    {
        static string Url => Application.absoluteURL ?? "";
#if UNITY_EDITOR
        public static bool Wanted => false; public static bool VideoMode => false; public static bool BotWanted => false; public static bool MagazaWanted => false;
#else
        public static bool Wanted => Url.Contains("tasma=1"); public static bool VideoMode => Url.Contains("video=1"); public static bool BotWanted => Url.Contains("bot="); public static bool MagazaWanted => Url.Contains("sahne=");
#endif
        static bool WebShots => Url.Contains("ekran=1"); static bool Slow => Url.Contains("yavas=1");
        static float Cek { get { var b = Param("bek"); return b == null ? 5f : float.Parse(b, System.Globalization.CultureInfo.InvariantCulture); } }
        static int count; static readonly HashSet<string> seen = new HashSet<string>();
        static string Param(string k) { var m = System.Text.RegularExpressions.Regex.Match(Url, k + "=([^&#]+)"); return m.Success ? m.Groups[1].Value : null; }
        static KeyValuePair<string, Action> Step(string n, Action a) => new KeyValuePair<string, Action>(n, a);

        public static bool Sessiz => Wanted || BotWanted || VideoMode || MagazaWanted;   // tanitim kartlari kendiliginden acilmasin
        static void Vitrin(int bolum, int yapi = 13)
        {
            PVSave.level = bolum; PVSave.balik = 1240; PVSave.ogretici = 0x7FFFFFFF; for (int i = 0; i < 4; i++) PVSave.Yardimci(i, 3 - PVSave.Yardimci(i)); PVSave.TestYapi(yapi); PVSave.mahalle = Mathf.Min(4, yapi / 5);
        }
        static PVOyun O => PVApp.I.Oyun;
        static IEnumerator Bekle(float s) { yield return new WaitForSecondsRealtime(s); }

        // goruntu anina kadar 3B cizim kapali (yazilim WebGL'de her kare saniyeler suruyor)
        static IEnumerator Resim(string ad) { PVDunya.I.Kam.enabled = true; yield return null; yield return null; yield return null; Debug.Log("EKRAN_CEK|" + ad); yield return Bekle(Slow ? 9f : Cek); PVDunya.I.Kam.enabled = false; }
        public static IEnumerator Run()
        {
            yield return new WaitForSecondsRealtime(1.5f); PVDunya.I.Kam.enabled = false; var app = PVApp.I; bool kisa = Url.Contains("kisa=1");
            var adimlar = new List<KeyValuePair<string, Action>>
            {
                Step("ev", () => app.EvGoster()), Step("sandik", () => { PVSave.sandikGun = PVSave.Bugun - 1; PVSave.sandikSeri = 3; PVGunluk.Sandik(); }), Step("sandik7", () => { PVSave.sandikGun = PVSave.Bugun - 1; PVSave.sandikSeri = 6; PVGunluk.Sandik(); }), Step("gece", () => { PVSave.geceGun = PVSave.Bugun - 1; PVSave.geceSeri = 3; PVGunluk.Gece(); }), Step("gece_tamam", () => { PVSave.geceGun = PVSave.Bugun; PVSave.geceSeri = 9; PVGunluk.Gece(); }), Step("defter", () => { PVSave.tasinan = 1280; PVSave.enSeri = 6; PVSave.muhur = 0x1021; PVGunluk.Defter(); }), Step("ayarlar", () => PVPaneller.Ayarlar()), Step("diller", () => PVPaneller.Diller()), Step("dukkan", () => PVPaneller.Dukkan()), Step("reklamsiz", () => PVPaneller.ReklamsizOner()), Step("mahalle", () => PVPaneller.MahalleBitti(1, null)),
                Step("oyun7", () => app.Oyna(7)), Step("oyun28", () => app.Oyna(28)), Step("oyun40", () => app.Oyna(40)), Step("mola", () => PVPaneller.Duraklat(O)), Step("kaybettin", () => PVPaneller.Kaybettin(O)), Step("yardimci", () => PVPaneller.YardimciAl(O, 3)), Step("secim", () => O.Yardimci(0)), Step("oyun99", () => app.Oyna(99)), Step("oyun149", () => app.Oyna(149)), Step("kazandin", () => PVPaneller.Kazandin(O)), Step("oyun399", () => app.Oyna(399)), Step("oyungece", () => app.Oyna(PVBolumler.GeceTaban + 34)), Step("gece_kazan", () => { PVSave.geceGun = PVSave.Bugun - 1; PVSave.geceSeri = 4; PVGunluk.GeceKazandin(O); }),
            };
            for (int i = 0; i < 4; i++) { int k = i; adimlar.Add(Step("ytanit" + i, () => PVPaneller.Tanit(PVHud.Ikon[k], PVLoc.T("y.ad" + k), PVLoc.T("y.metin" + k) + "\n" + PVLoc.F("y.hediye", 2), PVLoc.T("tamam"), null))); } foreach (var o in PVBolumler.Oge) { string a = o.Value; adimlar.Add(Step("oge_" + a, () => PVPaneller.Tanit("og_" + a, PVLoc.T("oge." + a), PVLoc.T("oge." + a + "M"), PVLoc.T("tamam"), null))); }
            string istek = Param("diller"); var diller = istek != null ? istek.Split(',') : PVLoc.Langs;
            foreach (var lang in diller)
            {
                PVSave.lang = lang; Vitrin(149); app.EvGoster(); yield return Bekle(1f);
                foreach (var st in adimlar)
                {
                    if (kisa && lang != diller[0] && st.Key.StartsWith("oyun") && st.Key != "oyun40" && st.Key != "oyun149") continue;
                    try { st.Value(); } catch (Exception e) { Debug.Log("TASMA_HATA|" + lang + "|" + st.Key + "|" + e.Message + " " + e.StackTrace.Split('\n')[0]); }
                    yield return Bekle(st.Key.StartsWith("oyun") || st.Key == "ev" ? 2.2f : 1.2f); if (Slow) yield return Bekle(3f);
                    Audit(lang, st.Key); AuditOverlap(lang, st.Key); AuditCenter(lang, st.Key);
                    if (WebShots && (lang == diller[0] || !kisa)) yield return Resim(lang + "_" + st.Key);
                    PVUI.Sil(app.ModalRoot); if (O != null && O.secim != 0) O.SecimBitir(false); yield return Bekle(0.25f);
                }
                if (lang != diller[0]) continue;
                for (int m = 0; m < 5; m++) { Vitrin(30 + m * 40, m * 5 + (m == 4 ? 5 : 3)); app.EvGoster(); yield return Bekle(2f); if (WebShots) yield return Resim(lang + "_sahil" + m); }
                foreach (int bl in new[] { 1, 2 })
                {   // ilk acilis: ogretici
                    PVSave.level = bl; app.Oyna(bl); yield return Bekle(2f); yield return Resim(lang + "_ilk" + bl); O.Kaldir(0, 0, false); yield return Bekle(5f); while (!O.Bos) yield return null; yield return Bekle(1.6f); yield return Resim(lang + "_ilk" + bl + "b");
                }
                Vitrin(200); PVSave.renkKoru = true; app.Oyna(99); for (int i = 0; i < 2; i++) { O.Yardimci(1); yield return Bekle(.8f); } yield return Bekle(1.5f); yield return Resim(lang + "_renkkoru"); PVSave.renkKoru = false;
                foreach (int bl in new[] { 9, 58, 77 })
                {   // yarim oynanmis tahta
                    app.Oyna(bl); yield return Bekle(1f); var c = Cozucu.Coz(new Durum(O.B), 60000); int m = c == null ? 0 : c.Count / 2; for (int i = 0; i < m; i++) yield return O.BotHamle(c[i]); yield return Bekle(.9f); if (WebShots) yield return Resim(lang + "_yarim" + bl); PVUI.Sil(app.ModalRoot);
                }
            }
            Debug.Log("TASMA_BITTI|" + count);
        }

        // bolumleri cozucuyle gercek oyunda oynar; goruntu ile kurallarin ayni sonuca vardigini denetler
        public static IEnumerator BotRun()
        {
            var ab = (Param("bot") ?? "1-5").Split('-'); int a = int.Parse(ab[0]), b = int.Parse(ab[1]), step = ab.Length > 2 ? int.Parse(ab[2]) : 1; int ok = 0, kotu = 0; Vitrin(500, 10); PVSave.reduceMotion = true; float hizli = 1; if (Param("hiz") != null) hizli = float.Parse(Param("hiz"), System.Globalization.CultureInfo.InvariantCulture); PVTime.Kat = hizli; if (!Url.Contains("goster=1")) PVDunya.I.Kam.enabled = false; var hepsi = Url.Contains("yard=1");
            for (int n = a; n <= b; n += step)
            {
                PVApp.I.Oyna(n); yield return null; yield return null; float t0 = Time.realtimeSinceStartup; string not = ""; List<int> c = null;
                if (hepsi)
                {   // yardimcilar: her birini kullan, sonra o durumdan coz
                    for (int i = 0; i < 4; i++) PVSave.Yardimci(i, 5); O.Yardimci(2); yield return Bekle(1.2f); O.Yardimci(1); yield return Bekle(.6f); O.Yardimci(3); yield return Bekle(.2f); O.TestSec(0); yield return Bekle(.3f); while (!O.Bos || !O.Hazir) { if (O.Bitti) break; yield return null; } O.Yardimci(0); yield return Bekle(.2f); O.TestSec(1); yield return Bekle(.3f); while (!O.Bos) yield return null;
                }
                c = Cozucu.Coz(O.S.Kopya(), 200000); if (c == null) { not += " cozumYok"; } else foreach (int h in c) { yield return O.BotHamle(h); if (O.Kaybetti) { not += " kaybetti"; break; } }
                float t = Time.realtimeSinceStartup; while (PVApp.I.ModalRoot.childCount == 0 && Time.realtimeSinceStartup - t < 25) yield return null; bool kaz = PVApp.I.ModalRoot.Find("Kazandin") != null; string tut = O.Denetle(); if (kaz && tut == "") ok++; else kotu++; Debug.Log("BOT|" + n + "|" + (kaz ? "kazandi" : "KAZANAMADI") + tut + not + "|" + (c?.Count ?? 0) + " hamle|" + (Time.realtimeSinceStartup - t0).ToString("0.0") + "sn");
            }
            {   // kaybet -> +1 yer (balikla) -> devam -> kazan
                PVSave.balik = 500; PVApp.I.Oyna(30); yield return null; yield return null; int k = 0; var r = new System.Random(3); while (!O.Kaybetti && !O.S.Kazandi && k++ < 60) { while (!O.Bos) yield return null; if (O.Kaybetti) break; int s = -1; double en = 99; for (int i = 0; i < O.S.serit.Length; i++) if (O.S.SeritHazir(i, out _)) { double v = O.S.Dene(i, -1, out bool d, out _) + (d ? 20 : 0) + r.NextDouble(); if (v < en) { en = v; s = i; } } if (s < 0) break; O.Kaldir(s, 0, false); yield return null; }
                float t = Time.realtimeSinceStartup; while (PVApp.I.ModalRoot.Find("Kaybettin") == null && Time.realtimeSinceStartup - t < 20) yield return null; bool g1 = PVApp.I.ModalRoot.Find("Kaybettin") != null; yield return Bekle(.6f); if (g1) foreach (var bt in PVApp.I.ModalRoot.Find("Kaybettin").GetComponentsInChildren<Button>()) if (bt.name == "Dugme:") bt.onClick.Invoke(); yield return Bekle(1.6f); bool g2 = g1 && O.S.yuva.Length == 6 && O.Hazir && PVSave.balik == 500 - PVSave.DevamFiyat; Debug.Log("BOT|akis|kaybet " + g1 + "|devam " + g2 + "|yer " + O.S.yuva.Length + "|" + O.Denetle());
            }
            Debug.Log("BOT_BITTI|" + ok + "|kotu " + kotu);
        }

        // Magaza goruntuleri: ?sahne=58:9:0.6,ev:1:10,kz:149&vlang=tr   bolum:hamle:bekleme | ev:mahalle:toplam yapi | kz:bolum | gs:hamle:bekleme (gece seferi) | df (seyir defteri) | sd (sandik). vlang birden cok olabilir (tr,en). Goruntu alinirken oyun saati durur.
        public static IEnumerator MagazaRun()
        {
            var app = PVApp.I; PVDunya.I.Kam.enabled = false; PVSave.reduceMotion = false; yield return Bekle(1f);
            foreach (var l in (Param("vlang") ?? "tr").Split(',')) foreach (var sh in Param("sahne").Split(','))
            {
                PVSave.lang = l;
                var q = sh.Split(':'); UnityEngine.Random.InitState(7); PVUI.Sil(app.ModalRoot); string ad = l + "_" + sh.Replace(':', '_');
                if (q[0] == "ev") { Vitrin(38, int.Parse(q[2])); PVSave.balik = 860; PVSave.mahalle = int.Parse(q[1]); app.EvGoster(); yield return Bekle(5f); }
                else if (q[0] == "kz") { Vitrin(int.Parse(q[1]), 13); app.Oyna(int.Parse(q[1])); yield return Bekle(1.5f); PVPaneller.Kazandin(O); yield return Bekle(2.4f); }
                else if (q[0] == "df") { Vitrin(149); app.EvGoster(); yield return Bekle(2f); PVSave.tasinan = 1280; PVSave.enSeri = 6; PVSave.muhur = 0x1021; PVGunluk.Defter(); yield return Bekle(1.6f); }
                else if (q[0] == "sd") { Vitrin(149); app.EvGoster(); yield return Bekle(2f); PVSave.sandikGun = PVSave.Bugun - 1; PVSave.sandikSeri = 4; PVGunluk.Sandik(); yield return Bekle(1.6f); }
                else
                {
                    bool gs = q[0] == "gs"; int n = gs ? PVBolumler.GeceTaban + 34 : int.Parse(q[0]), m = int.Parse(q[1]); Vitrin(gs ? 149 : n); app.Oyna(n); yield return Bekle(1.2f); var c = Cozucu.Coz(new Durum(O.B), 60000); for (int i = 0; i < m && i < c.Count; i++) { yield return O.BotHamle(c[i]); if (i < m - 5) while (O.S != null && !O.Bos) yield return null; else yield return Bekle(.42f); }
                    yield return Bekle(float.Parse(q[2], System.Globalization.CultureInfo.InvariantCulture));
                }
                PVTime.Kat = .0001f; yield return Resim(ad); PVTime.Kat = 1;
            }
            Debug.Log("TASMA_BITTI|0");
        }

        // Tanitim videosu: 30 kare/sn sabit zaman (Time.captureFramerate); disaridaki Chrome her kareyi alir.
        public static IEnumerator VideoRun()
        {
            var app = PVApp.I; string l = Param("vlang") ?? "tr"; PVSave.lang = l; PVSave.sfx = true; PVSave.reduceMotion = false; Vitrin(34, 8); app.EvGoster(); yield return new WaitForSeconds(2.5f);
            Debug.Log("VIDEO_BASLA"); yield return new WaitForSeconds(1.8f);
            foreach (int bl in new[] { 6, 21, 58 }) { app.Oyna(bl); yield return new WaitForSeconds(1.1f); var c = Cozucu.Coz(new Durum(O.B), 60000); int m = bl == 6 ? c.Count : Mathf.Min(9, c.Count); for (int i = 0; i < m; i++) { yield return O.BotHamle(c[i]); yield return new WaitForSeconds(.55f); } yield return new WaitForSeconds(bl == 6 ? 5.5f : 2.2f); PVUI.Sil(app.ModalRoot); }
            Vitrin(60, 9); app.EvGoster(); yield return new WaitForSeconds(1.2f); app.Ev.TestKur(4); yield return new WaitForSeconds(3.2f); PVUI.Sil(app.ModalRoot); yield return new WaitForSeconds(1.5f);
            Debug.Log("VIDEO_BITTI");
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
            foreach (Transform modal in PVApp.I.ModalRoot)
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
                    if (n == "Kapat" || n == "Kemer" || n == "Isinlar" || n == "Serit" || n == "Gorunum" || n == "Cerceve" || n == "Golge") continue;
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
            var mr = PVApp.I.ModalRoot;
            while (t.parent != null && t.parent != mr && t.parent.parent != null) t = t.parent;
            return t;
        }

        static void Audit(string lang, string screen)
        {
            foreach (var tx in UnityEngine.Object.FindObjectsByType<Text>(FindObjectsSortMode.None))
            {
                if (!tx.isActiveAndEnabled || string.IsNullOrEmpty(tx.text) || tx.color.a < 0.05f) continue;
                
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
                float lh = tx.fontSize * tx.lineSpacing * 1.35f;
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
}
