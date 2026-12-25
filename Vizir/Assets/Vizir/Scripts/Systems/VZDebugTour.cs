using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Vizir
{
    // Test turlari (yalniz WebGL adresinde istenirse): ?tasma=1[&ekran=1][&yavas=1] ekran + yazi denetimi, ?bot=A-B[-adim] bolumleri oynar,
    // ?video=1&vlang=tr tanitim videosu. Satirlar: TASMA (kesik yazi), BINME (ust uste yazi), ORTA (ortalanmamis satir).
    public static class VZDebugTour
    {
        static string Url => Application.absoluteURL ?? "";
#if UNITY_EDITOR
        public static bool Wanted => false; public static bool VideoMode => false; public static bool BotWanted => false;
#else
        public static bool Wanted => Url.Contains("tasma=1"); public static bool VideoMode => Url.Contains("video=1"); public static bool BotWanted => Url.Contains("bot=");
#endif
        static bool WebShots => Url.Contains("ekran=1"); static bool Slow => Url.Contains("yavas=1");
        static int count; static readonly HashSet<string> seen = new HashSet<string>();
        static string Param(string k) { var m = System.Text.RegularExpressions.Regex.Match(Url, k + "=([^&#]+)"); return m.Success ? m.Groups[1].Value : null; }
        static KeyValuePair<string, Action> Step(string n, Action a) => new KeyValuePair<string, Action>(n, a);

        public static void Vitrin(int bolum)
        {
            VZSave.level = bolum; VZSave.bal = 1240; VZSave.ogretici = 0x7FFFFFFF; VZSave.sonsuzRekor = 1385; VZSave.kavanoz = 74; VZSave.kavanozSira = 3; var r = new System.Random(5); for (int i = 1; i < bolum; i++) VZSave.YildizYaz(i, r.Next(10) < 6 ? 3 : r.Next(10) < 7 ? 2 : 1);
            VZSave.mkSeri = 4; VZSave.mkGun = VZSave.Bugun - 1; VZSave.mkEn = 7; VZSave.mkGizli = 6; VZSave.mkToplam = 12; VZSave.ciySeri = 2; VZSave.ciyGun = VZSave.Bugun - 1; VZSave.ciyToplam = 9; VZSave.nisan = 1 | 2 | 16; for (int i = 0; i < 15; i++) VZSave.ev[i] = i < 3 ? 2 : i < 6 ? 1 : 0;
            var d = VZLevels.Yaygin; var k = VZSave.Kelimeler(); for (int i = 0; i < d.Count; i += 9) k.Add(d[i]); foreach (char c in "ABKSTMECDR") VZSave.HarfOdulYaz(c, 1 + r.Next(2));
        }
        static VZOyun O => VZApp.I.Oyun;
        static IEnumerator Bekle(float s) { yield return new WaitForSecondsRealtime(s); }

        public static IEnumerator Run()
        {
            yield return new WaitForSecondsRealtime(1.5f); var app = VZApp.I; if (Url.Contains("sakin=1")) VZSave.reduceMotion = true;   // Hareketi Azalt ile tur (yavas makinede de pencere animasyonu cekime karismaz)
            var adimlar = new List<KeyValuePair<string, Action>>
            {
                Step("ana", () => app.EvGoster()), Step("harita", () => VZHarita.Ac()), Step("bolge", () => VZHarita.Bolge(2)), Step("petek", () => VZHarfPetegi.Ac()), Step("balci", () => VZDukkan.Ac()), Step("ayarlar", () => VZPaneller.Ayarlar()), Step("nasil", () => VZPaneller.Nasil()), Step("sonsuzkart", () => VZPaneller.SonsuzKart()), Step("odul", () => VZPaneller.Odul(VZLoc.T("ev.kavanozAc"), 80, 1)), Step("bilgi", () => VZPaneller.Bilgi("ev.kavanoz", "ic_kavanoz", VZLoc.T("ev.kavanozBilgi"))), Step("reklamsiz", () => VZPaneller.ReklamsizOner()),
                Step("oyun1", () => app.Oyna(1)), Step("oyun12", () => app.Oyna(12)), Step("oyun45", () => app.Oyna(45)), Step("oyun56", () => app.Oyna(56)), Step("oyun97", () => app.Oyna(97)), Step("oyun150", () => app.Oyna(150)), Step("mola", () => VZPaneller.Duraklat(O)), Step("kaybettin", () => VZPaneller.Kaybettin(O)), Step("oyun320", () => app.Oyna(320)), Step("sonsuz", () => app.SonsuzOyna()), Step("sonsuzson", () => VZPaneller.SonsuzSon(1385, 41, "KARABİBER", true, 69, true, null)),
                Step("oyun81", () => app.Oyna(81)), Step("oyun141", () => app.Oyna(141)), Step("oyun165", () => app.Oyna(165)), Step("mektup_oyun", () => app.MektupOyna()), Step("ana2", () => app.EvGoster()), Step("mektup", () => VZGunluk.Mektup()), Step("ciy", () => VZGunluk.Ciy()), Step("koy", () => VZKoy.Ac()), Step("nisanlar", () => VZGunluk.Nisanlar()),
                Step("koy_alt", () => { VZKoy.Ac(); var ic = (RectTransform)VZApp.I.ModalRoot.Find("Koy").GetComponentInChildren<ScrollRect>().content; app.StartCoroutine(VZAnim.Delay(0.5f, () => ic.anchoredPosition = new Vector2(0, 9999))); }), Step("mektup_kazan", () => { app.MektupOyna(); O.GizliBulundu = true; VZGunluk.MektupKazandin(O); }), Step("mektup_tamam", () => { app.EvGoster(); VZGunluk.Mektup(); }), Step("ciy_tamam", () => { VZSave.ciyGun = VZSave.Bugun; VZGunluk.Ciy(); }), Step("nasil", () => VZPaneller.Nasil()),
                Step("ogretici81", () => VZPaneller.Ogretici("ic_zambak", VZLoc.T("og.81"), null)), Step("ogretici141", () => VZPaneller.Ogretici("c_unutmabeni", VZLoc.T("og.141"), null)), Step("buyuk_ayar", () => { VZSave.buyuk = true; app.EvGoster(); VZPaneller.Ayarlar(); }), Step("buyuk_balci", () => VZDukkan.Ac()), Step("buyuk_petek", () => VZHarfPetegi.Ac()), Step("buyuk_harita", () => VZHarita.Ac()), Step("buyuk_nisan", () => VZGunluk.Nisanlar()), Step("buyuk_mektup", () => VZGunluk.Mektup()), Step("buyuk_oyun", () => app.Oyna(97)), Step("buyuk_son", () => { VZSave.buyuk = false; app.EvGoster(); }),
                Step("ogretici", () => VZPaneller.Ogretici("ic_gonca", VZLoc.T("og.1"), null)), Step("ogretici56", () => VZPaneller.Ogretici("ic_kovan", VZLoc.T("og.56"), null)),
                Step("rehber", () => { VZSave.level = 1; VZSave.OgrendiYaz(0); app.Oyna(1); app.StartCoroutine(IlkKelime()); }),   // en sonda: kayitli bolumu 1 yapar
            };
            var diller = (Param("diller") ?? string.Join(",", VZLoc.Langs)).Split(','); string sz = Param("adim"); if (sz != null) { sz = Uri.UnescapeDataString(sz); adimlar = adimlar.FindAll(x => System.Text.RegularExpressions.Regex.IsMatch(x.Key, sz)); }
            IEnumerator IlkKelime() { yield return Bekle(2.2f); if (O != null && O.n == 1) O.StartCoroutine(O.BotUc(O.S.L.cozum[0], 0)); }
            foreach (var lang in diller)
            {
                VZSave.lang = VZDil.Kod = lang; Vitrin(148); app.EvGoster(); yield return Bekle(1f);
                foreach (var st in adimlar)
                {
                    try { st.Value(); } catch (Exception e) { Debug.Log("TASMA_HATA|" + lang + "|" + st.Key + "|" + e.Message + " " + e.StackTrace.Split('\n')[0]); }
                    yield return Bekle(Slow ? 5f : 1.2f); if (st.Key == "oyun45" || st.Key == "oyun97") { O.OrnekSec(); yield return Bekle(0.6f); }
                    Audit(lang, st.Key); AuditOverlap(lang, st.Key); AuditCenter(lang, st.Key);
                    if (WebShots) { Debug.Log("EKRAN_CEK|" + lang + "_" + st.Key); yield return Bekle(Slow ? 9f : 2.5f); }
                    VZUI.Sil(app.ModalRoot); yield return Bekle(0.2f);
                }
                // yarim oynanmis + kazandin
                foreach (int b in new[] { 34, 74, 131, 140 })
                {
                    if (sz != null && !System.Text.RegularExpressions.Regex.IsMatch("yarim" + b, sz)) continue;
                    app.Oyna(b); yield return Bekle(1f); var c = O.S.L.cozum; int m = b == 34 || b == 140 ? c.Count : c.Count / 2 + 1; for (int i = 0; i < m; i++) yield return O.BotUc(c[i], 0); yield return Bekle(Slow ? 6f : 3f);
                    Audit(lang, "yarim" + b); AuditOverlap(lang, "yarim" + b); AuditCenter(lang, "yarim" + b); if (WebShots) { Debug.Log("EKRAN_CEK|" + lang + "_yarim" + b); yield return Bekle(Slow ? 9f : 2.5f); } VZUI.Sil(app.ModalRoot);
                }
            }
            Debug.Log("TASMA_BITTI|" + count);
        }

        // bolumleri kayitli cozumle, gercek oyun tahtasinda oynar; her bolumde ipucu ve geri almayi da sinar
        public static IEnumerator BotRun()
        {
            var ab = (Param("bot") ?? "1-5").Split('-'); int a = int.Parse(ab[0]), b = int.Parse(ab[1]), step = ab.Length > 2 ? int.Parse(ab[2]) : 1; int ok = 0, kotu = 0; VZSave.ogretici = 0x7FFFFFFF; VZSave.reduceMotion = true; if (Param("bdil") != null) VZSave.lang = VZDil.Kod = Param("bdil"); VZSave.Guc(0, 9999);
            for (int n = a; n <= b; n += step)
            {
                VZApp.I.Oyna(n); yield return null; yield return null; string not = ""; var c = O.S.L.cozum; float t0 = Time.realtimeSinceStartup;
                for (int i = 0; i < c.Count; i++)
                {
                    var ip = O.IpucuBul(out int g); if (ip == null) not += " ipucuYok@" + i; yield return O.BotUc(c[i], 0);
                    if (i == 1 && c.Count > 2) { while (!O.Hazir) yield return null; O.GeriAl(); yield return null; while (!O.Hazir) yield return null; if (O.IpucuBul(out _) == null) not += " geriSonrasiIpucuYok"; yield return O.BotUc(c[i], 0); }
                }
                float t = Time.realtimeSinceStartup; while (VZApp.I.ModalRoot.childCount == 0 && Time.realtimeSinceStartup - t < 6) yield return null; bool kaz = VZApp.I.ModalRoot.Find("Kazandin") != null; if (kaz) ok++; else kotu++; Debug.Log("BOT|" + n + "|" + (kaz ? "kazandi" : "KAZANAMADI") + "|" + O.S.ucus + "/" + O.S.sinir + not + "|" + (Time.realtimeSinceStartup - t0).ToString("0.0") + "sn");
            }
            {   // hak bitti -> +2 ucus -> kazan -> siradaki bolum; ve hak bitti -> son ucusu geri al
                IEnumerator Panel(string ad) { float t = Time.realtimeSinceStartup; while (VZApp.I.ModalRoot.Find(ad) == null && Time.realtimeSinceStartup - t < 8) yield return null; yield return new WaitForSecondsRealtime(0.5f); }
                void Bas(string pencere, string dugme) { foreach (var bt in VZApp.I.ModalRoot.Find(pencere).GetComponentsInChildren<Button>()) if (bt.name == "Dugme:" + VZLoc.T(dugme)) { bt.onClick.Invoke(); return; } Debug.Log("BOT|dugme yok " + dugme); }
                VZSave.bal = 500; VZApp.I.Oyna(20); yield return null; yield return null; O.S.sinir = 1; var c = O.S.L.cozum; yield return O.BotUc(c[0], 0); yield return Panel("Kaybettin"); Bas("Kaybettin", "kb.geri"); yield return new WaitForSecondsRealtime(1f); bool g1 = O.S.ucus == 0 && O.Hazir && !O.Bitti && VZApp.I.ModalRoot.childCount == 0;
                yield return O.BotUc(c[0], 0); yield return Panel("Kaybettin"); int once = VZSave.bal; Bas("Kaybettin", "kb.iki"); yield return new WaitForSecondsRealtime(1f); bool g2 = O.S.Kalan == 2 && O.Hazir && VZSave.bal < once; O.S.sinir = 9; for (int i = 1; i < c.Count; i++) yield return O.BotUc(c[i], 0); yield return Panel("Kazandin"); Bas("Kazandin", "kz.sonraki"); yield return new WaitForSecondsRealtime(1f);
                Debug.Log("BOT|akis|geri " + g1 + "|arti2 " + g2 + "|sonraki " + (O != null && O.n == 21)); int kb = VZSave.bal; VZSave.kavanoz = VZSave.KavanozHedef + 5; VZApp.I.EvGoster(); yield return null; VZApp.I.Ev.KavanozTik(); Debug.Log("BOT|kavanoz|odul " + (VZSave.bal - kb) + "|kalan " + VZSave.kavanoz);
            }
            // Uzun Ucus: ipucuyla bitene kadar
            for (int sn = 0; sn < 4; sn++) { VZApp.I.SonsuzOyna(); yield return null; yield return null; int k = 0; while (!O.Bitti && k < 60) { while (!O.Hazir) yield return null; var y = O.BotSonsuzYol(); if (y == null) { Debug.Log("BOT|sonsuz|kelime yok"); break; } yield return O.BotUc(y, 0); k++; } Debug.Log("BOT|sonsuz|" + k + " ucus|puan " + O.puan + "|nektar " + O.nektar); }
            Debug.Log("BOT_BITTI|" + ok + "|kotu " + kotu);
        }

        // Tanitim videosu: 30 kare/sn sabit zaman (Time.captureFramerate); disaridaki Chrome her kareyi alir.
        public static IEnumerator VideoRun()
        {
            var app = VZApp.I; string l = Param("vlang") ?? "tr"; if (int.TryParse(Param("vust"), out int vu)) { VZGuvenliAlan.DenemeUst = vu / 1000f; VZDunya.I.Olculeri(); }      // ustte baslik icin bos yer (binde)
            VZSave.lang = VZDil.Kod = l; VZSave.sfx = true; VZSave.reduceMotion = false; Vitrin(212); app.EvGoster(); yield return new WaitForSeconds(3f); VZUI.Sil(app.ModalRoot);
            IEnumerator Uc(int n, float adim, float ara) { for (int i = 0; i < n && O != null && !O.Bitti; i++) { while (!O.Hazir) yield return null; var y = O.sonsuz ? O.BotSonsuzYol() : O.IpucuBul(out _); if (y == null) yield break; yield return O.BotUc(y, adim); yield return new WaitForSeconds(ara); } }
            // dile gore guzel kelimeli bolumler: (bolum, once ucurulacak kelime). kovan / blossom / honig / abeja ve cicek / rainbow / sonne / naranja
            (int n, int k) a1 = l == "tr" ? (149, 1) : l == "de" ? (230, 3) : l == "es" ? (143, 3) : (125, 2), a2 = l == "tr" ? (250, 5) : l == "de" ? (299, 4) : l == "es" ? (261, 5) : (200, 4);
            // A oncesi: kisa bolumun ilk kelimesi kayittan once ucar
            VZSave.level = 5; app.Oyna(5); yield return new WaitForSeconds(1.2f); yield return Uc(1, 0, .3f);      // sirasi gelen bolum gibi: kazandin kartinda odul gorunur
            Debug.Log("VIDEO_BASLA"); int kare0 = Time.frameCount;
            void Isaret(string ad) => Debug.Log("VSAHNE|" + ad + "|" + ((Time.frameCount - kare0) / 30f).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));   // kurgu bu saniyeleri kullanir
            Isaret("bas"); yield return new WaitForSeconds(0.2f); yield return Uc(9, 0.13f, .1f);
            Isaret("kazandin"); yield return new WaitForSeconds(4.0f);
            // B, C: buyuk tahtalar; hazir kelimeler hizla ucar, sonra guzel kelime parmakla cizilir
            Isaret("on1"); Vitrin(212); app.Oyna(a1.n); yield return new WaitForSeconds(0.8f); yield return Uc(a1.k, 0, 0); Isaret("kelime"); yield return Uc(2, 0.14f, .15f);
            Isaret("on2"); app.Oyna(a2.n); yield return new WaitForSeconds(0.8f); yield return Uc(a2.k, 0, 0); Isaret("cicek"); yield return Uc(2, 0.14f, .15f);
            // D: Gunun Mektubu
            Isaret("mektup"); app.MektupOyna(); yield return new WaitForSeconds(1.0f); yield return Uc(2, 0.12f, .1f);
            // E: Uzun Ucus (gece)
            Isaret("gece"); app.SonsuzOyna(); yield return new WaitForSeconds(1.0f); yield return Uc(2, 0.11f, .1f);
            // F: Kovan Koyu, yeni ev kurulur
            Vitrin(212); app.EvGoster(); yield return new WaitForSeconds(0.4f); Isaret("koy"); VZKoy.Ac(); yield return new WaitForSeconds(2.0f);
            foreach (var b in app.ModalRoot.GetComponentsInChildren<Button>()) if (b.name == "Dugme:" + VZLoc.T("ky.kur")) { b.onClick.Invoke(); break; }
            yield return new WaitForSeconds(2.8f);
            // G: ana sayfa
            Isaret("ana"); app.EvGoster(); yield return new WaitForSeconds(2.8f);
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
            foreach (Transform modal in VZApp.I.ModalRoot)
            {
                var zemin = modal.Find("Kart/Ic") as RectTransform;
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
            var mr = VZApp.I.ModalRoot;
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
                float lh = tx.fontSize * tx.lineSpacing * 1.6f;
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
