using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MisafirGeliyor
{
    // Test turlari (yalniz WebGL adresinde istenirse): ?tasma=1[&ekran=1][&diller=tr,de][&kisa=1] ekran + yazi denetimi, ?bot=A-B[-adim][&hiz=3] bolumleri oynar,
    // ?video=1&vlang=tr tanitim videosu, ?test=1 disaridan komut (MGSinama). Satirlar: TASMA (kesik yazi), BINME (ust uste yazi), ORTA (ortalanmamis satir).
    public static class MGDebugTour
    {
        static string Url => Application.absoluteURL ?? "";
#if UNITY_EDITOR
        public static bool Wanted => false; public static bool VideoMode => false; public static bool BotWanted => false; public static bool MagazaWanted => false; public static bool TestWanted => false;
#else
        public static bool Wanted => Url.Contains("tasma=1"); public static bool VideoMode => Url.Contains("video=1"); public static bool BotWanted => Url.Contains("bot="); public static bool MagazaWanted => false; public static bool TestWanted => Url.Contains("test=1");
#endif
        public static bool Sessiz => Wanted || BotWanted || VideoMode || TestWanted; public static bool OgreticiGoster;
        static int count; static readonly HashSet<string> seen = new HashSet<string>(); static string Param(string k) { var m = System.Text.RegularExpressions.Regex.Match(Url, k + "=([^&#]+)"); return m.Success ? m.Groups[1].Value : null; }
        static KeyValuePair<string, Action> Step(string n, Action a) => new KeyValuePair<string, Action>(n, a); static MGOyun O => MGApp.I.Oyun; static IEnumerator Bekle(float s) { yield return new WaitForSecondsRealtime(s); }
        public static void Vitrin(int bolum) { MGSave.level = bolum; MGSave.altin = 1240; MGSave.ogretici = 0x7FFFFFFF; for (int i = 0; i < 4; i++) MGSave.Guc(i, 3 - MGSave.Guc(i)); }
        static IEnumerator Resim(string ad) { yield return null; yield return null; Debug.Log("EKRAN_CEK|" + ad); yield return Bekle(5f); }

        public static IEnumerator Run()
        {
            yield return Bekle(1.5f); var app = MGApp.I; bool kisa = Url.Contains("kisa=1"), web = Url.Contains("ekran=1"); var adimlar = new List<KeyValuePair<string, Action>> { Step("ev", () => app.EvGoster()), Step("ayarlar", MGPaneller.Ayarlar), Step("diller", MGPaneller.Diller), Step("dukkan", () => MGPaneller.Dukkan()), Step("oyun12", () => app.Oyna(12)), Step("mola", () => MGPaneller.Duraklat(O)), Step("kaybettin", () => MGPaneller.Kaybettin(O)), Step("gucal", () => MGPaneller.GucAl(O, 2)), Step("oyun20", () => app.Oyna(20)), Step("kazandin", () => MGPaneller.Kazandin(O, 45, 2)) };
            for (int i = 0; i < 4; i++) { int k = i; adimlar.Add(Step("tanit" + i, () => MGPaneller.Tanit(MGHud.Ikon[k], MGLoc.T("g.ad" + k), MGLoc.T("g.metin" + k), MGLoc.F("g.hediye", 2), null))); } string istek = Param("diller"); var diller = istek != null ? istek.Split(',') : MGLoc.Langs;
            foreach (var lang in diller)
            {
                MGSave.lang = lang; Vitrin(29); app.EvGoster(); yield return Bekle(1f);
                foreach (var st in adimlar)
                {
                    try { st.Value(); } catch (Exception e) { Debug.Log("TASMA_HATA|" + lang + "|" + st.Key + "|" + e.Message + " " + e.StackTrace.Split('\n')[0]); }
                    yield return Bekle(st.Key.StartsWith("oyun") || st.Key == "ev" ? 2.6f : 1.6f); Denetle(lang, st.Key); if (web && (lang == diller[0] || !kisa)) yield return Resim(lang + "_" + st.Key); MGUI.Sil(app.ModalRoot); if (O != null) O.Durdu = false; yield return Bekle(0.25f);
                }
            }
            Debug.Log("TASMA_BITTI|" + count);
        }

        // ---- yazi denetimi ----
        public static void Denetle(string lang, string ekran)
        {
            foreach (var t in MGApp.I.GetComponentsInChildren<Text>())
            {
                if (!t.isActiveAndEnabled || string.IsNullOrEmpty(t.text) || t.canvasRenderer.GetInheritedAlpha() < .05f) continue; var r = t.rectTransform.rect; if (r.width < 4 || r.height < 4) continue; int pt = t.resizeTextForBestFit ? t.cachedTextGenerator.fontSizeUsedForBestFit : t.fontSize; if (pt <= 0) pt = t.fontSize; float o = t.pixelsPerUnit; if (t.resizeTextForBestFit) pt = Mathf.RoundToInt(pt / o);
                var s = t.GetGenerationSettings(new Vector2(r.width, 0)); s.resizeTextForBestFit = false; s.fontSize = pt; s.scaleFactor = o; var g = new TextGenerator(); float h = g.GetPreferredHeight(t.text, s) / o; var s2 = t.GetGenerationSettings(Vector2.zero); s2.resizeTextForBestFit = false; s2.fontSize = pt; float w = 0; foreach (var k in t.text.Split(' ', '\n')) w = Mathf.Max(w, g.GetPreferredWidth(k, s2) / o);
                if (h > r.height * 1.28f + 4 || w > r.width + 3) Yaz("TASMA", lang, ekran, t, Mathf.RoundToInt(w) + "x" + Mathf.RoundToInt(h) + " kutu " + Mathf.RoundToInt(r.width) + "x" + Mathf.RoundToInt(r.height) + " punto " + pt); else if (t.resizeTextForBestFit && pt <= t.resizeTextMinSize + 1 && t.fontSize > t.resizeTextMinSize + 6) Yaz("KUCUK", lang, ekran, t, "punto " + pt);
            }
        }
        static void Yaz(string tur, string lang, string ekran, Text t, string ek) { string a = tur + "|" + lang + "|" + ekran + "|" + t.transform.parent.name + "|" + t.text.Replace("\n", " ") + "|" + ek; if (!seen.Add(a)) return; count++; Debug.Log(a); }

        // bolumleri botla gercek oyunda oynar
        public static IEnumerator BotRun()
        {
            var ab = (Param("bot") ?? "1-5").Split('-'); int a = int.Parse(ab[0]), b = int.Parse(ab[1]), step = ab.Length > 2 ? int.Parse(ab[2]) : 1, ok = 0, kotu = 0; MGSave.reduceMotion = true; if (Param("hiz") != null) MGTime.Kat = float.Parse(Param("hiz"), System.Globalization.CultureInfo.InvariantCulture); yield return Bekle(1f);
            for (int n = a; n <= b; n += step)
            {
                Vitrin(500); MGApp.I.Oyna(n); yield return null; yield return null; float t0 = Time.realtimeSinceStartup; int h = 0; while (!O.S.kazandi && !O.S.kaybetti && h++ < 400) { int i = O.S.Ipucu(); if (i < 0) break; yield return O.BotHamle(i); yield return null; } string s = O.S.kazandi ? "kazandi" : O.S.kaybetti ? "kaybetti" : "TAKILDI"; float t = Time.realtimeSinceStartup; while (MGApp.I.ModalRoot.childCount == 0 && Time.realtimeSinceStartup - t < 25) yield return null; bool p = MGApp.I.ModalRoot.Find(O.S.kazandi ? "Kazandin" : "Kaybettin") != null; if (p) ok++; else kotu++; Debug.Log("BOT|" + n + "|" + s + "|" + (p ? "pencere var" : "PENCERE YOK") + "|" + h + " hamle|" + (Time.realtimeSinceStartup - t0).ToString("0.0") + " sn"); yield return Bekle(.4f);
            }
            Debug.Log("BOT_BITTI|" + ok + "|kotu " + kotu);
        }
        public static IEnumerator VideoRun() { yield break; } public static IEnumerator MagazaRun() { yield break; }
    }

    // disaridan komut: SendMessage('Sinama','Komut','...')  (?test=1)
    public class MGSinama : MonoBehaviour
    {
        public static void Kur() { var g = new GameObject("Sinama"); g.AddComponent<MGSinama>(); }
        public void Komut(string k)
        {
            var p = k.Split(' '); int I(int i, int v = 0) => p.Length > i ? int.Parse(p[i]) : v; var A = MGApp.I; var O = A.Oyun;
            switch (p[0])
            {
                case "bolum": MGDebugTour.Vitrin(I(1)); A.Oyna(I(1)); break; case "ev": A.EvGoster(); break; case "dil": MGSave.lang = p[1]; break; case "ipucu": if (O != null) { int i = O.S.Ipucu(); if (i >= 0) O.Dokun(i); } break;
                case "oyna": A.StartCoroutine(Oyna(I(1, 10), p.Length > 2 ? float.Parse(p[2], System.Globalization.CultureInfo.InvariantCulture) : .25f)); break; case "guc": O.Guc(I(1)); break; case "dolap": A.StartCoroutine(Doldur(I(1, 3))); break; case "pencere": Pencere(p[1]); break; case "sil": MGUI.Sil(A.ModalRoot); if (O != null) O.Durdu = false; break; case "hiz": MGTime.Kat = float.Parse(p[1], System.Globalization.CultureInfo.InvariantCulture); break;
                case "bitir": while (!O.S.kazandi && !O.S.kaybetti) { int i = O.S.Ipucu(); if (i < 0) break; O.S.Dokun(i, null); } A.BolumKazanildi(O); break; case "altin": MGSave.altin = I(1); A.Yenile(); break; case "ogretici": MGDebugTour.OgreticiGoster = true; MGSave.ogretici = 0; MGSave.level = I(1, 1); A.Oyna(I(1, 1)); break; case "sakin": MGSave.reduceMotion = I(1) == 1; break; case "denet": MGDebugTour.Denetle(MGSave.lang, p.Length > 1 ? p[1] : "?"); break; case "konus": O.Hud.Konus(MGLoc.T(p[1]), 0); break;
            }
            Debug.Log("KOMUT|" + k);
        }
        static IEnumerator Oyna(int n, float b) { var O = MGApp.I.Oyun; for (int k = 0; k < n && O != null && !O.S.kazandi && !O.S.kaybetti; k++) { int i = O.S.Ipucu(); if (i < 0) break; yield return O.BotHamle(i); yield return MGTime.Wait(b); } Debug.Log("OYNA_BITTI"); }
        // sepete gitmeyen esyalarla dolabi doldur
        static IEnumerator Doldur(int n) { var O = MGApp.I.Oyun; for (int k = 0; k < n; k++) { int en = -1; for (int i = 0; i < O.B.N; i++) if (O.S.Konabilir(i) && !O.S.Uyar(i)) { en = i; break; } if (en < 0) break; yield return O.BotHamle(en); yield return MGTime.Wait(.2f); } Debug.Log("DOLAP_BITTI"); }
        static void Pencere(string a) { var O = MGApp.I.Oyun; switch (a) { case "mola": MGPaneller.Duraklat(O); break; case "ayarlar": MGPaneller.Ayarlar(); break; case "diller": MGPaneller.Diller(); break; case "dukkan": MGPaneller.Dukkan(); break; case "kaybettin": MGPaneller.Kaybettin(O); break; case "kazandin": MGPaneller.Kazandin(O, 45, 2); break; case "gucal": MGPaneller.GucAl(O, 0); break; case "tanit": MGPaneller.Tanit(MGHud.Ikon[1], MGLoc.T("g.ad1"), MGLoc.T("g.metin1"), MGLoc.F("g.hediye", 2), null); break; } }
    }
}
