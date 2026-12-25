using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PatiVapuru
{
    public static class PVPaneller
    {
        static string L(string k) => PVLoc.T(k); static readonly Color La = PVRenk.Lacivert, Gr = PVRenk.Gri;
        static Text Metin(Transform t, string s, int p, float y, float w, float h, bool kalin = false, Color? c = null) => PVUI.Sigdir(PVUI.Txt(t, s, p, c ?? La, new Vector2(0, y), new Vector2(w, h), kalin), 20);
        // balik ikonu + sayi, tam ortali
        static Text Fiyat(Transform t, int n, int p, Vector2 yer, Color c, float en = 300, string on = "") { var k = PVUI.Kutu(t, "Fiyat", yer, new Vector2(en, p * 1.5f)); var y = PVUI.Txt(k, on + n.ToString("N0", Kultur), p, c, Vector2.zero, new Vector2(200, p * 1.5f)); PVUI.Sira(k, 10, 0, en, PVUI.Ikon(k, "ic_balik", p * 1.5f), y); return y; }
        static readonly System.Globalization.NumberFormatInfo Kultur = new System.Globalization.NumberFormatInfo { NumberGroupSeparator = " ", NumberDecimalDigits = 0 };
        public static string Sayi(int n) => n.ToString("N0", Kultur);

        // ---- bolum sonu ----
        public static void Kazandin(PVOyun o)
        {
            if (o.Gece) { PVGunluk.GeceKazandin(o); return; }
            int n = o.n, odul = PVSave.Odul(o.B.zorluk) + Mathf.Min(PVSave.seri, 5) * 2; if (n >= PVSave.level) PVSave.level = n + 1; PVSave.seri++; PVSave.enSeri = Mathf.Max(PVSave.enSeri, PVSave.seri); PVSave.tasinan += o.B.KediSayisi; PVSave.balik += odul; PVSave.kazanilan++; PVSave.Save(); PVSave.PushCloud(); PVOlay.BolumBitti(true, o.Sefer, 0, o.yardimli);
            var p = PVPencere.Ac("Kazandin", new Vector2(900, 1010), L("kz.baslik" + (n % 3)), false, -70); var ic = p.ic; PVUI.Img(p.kart, "ui_isin", new Vector2(0, 560), new Vector2(980, 980), new Color(1, 1, 1, .85f)).gameObject.AddComponent<PVSpin>(); p.kart.Find("ui_isin")?.SetAsFirstSibling();
            var kap = PVUI.Img(p.kart, "kap_mutlu", new Vector2(0, 724), new Vector2(560, 560)); kap.name = "Kemer"; kap.transform.SetSiblingIndex(1); kap.gameObject.AddComponent<PVSuzul>().Baslat();
            var y = Bilet(p, 262, PVLoc.F("kz.tasindi", o.B.KediSayisi), "#" + n, odul, false);
            // siradaki yapi: Kedi Sahili ilerlemesi
            bool hazir = Siradaki(out int m, out int k); float dy = 0; if (hazir)
            {
                int f = PVSave.YapiFiyat(m, k); var kart = PVUI.Img(ic, "ui_kart", new Vector2(0, 20), new Vector2(760, 170)); PVUI.Ikon(kart.transform, "yapi_" + m + "_" + k, 150, new Vector2(-290, 2)); bool yet = PVSave.balik >= f;
                PVUI.Sigdir(PVUI.Txt(kart.transform, L(yet ? "kz.yapihazir" : "kz.yapi"), 34, La, new Vector2(80, 38), new Vector2(520, 50), false), 20); PVUI.Img(kart.transform, "ui_bar", new Vector2(80, -30), new Vector2(520, 54)); float oran = Mathf.Clamp01((float)PVSave.balik / f), once = Mathf.Clamp01((float)(PVSave.balik - odul) / f); var d = PVUI.Img(kart.transform, yet ? "ui_dolgu_yesil" : "ui_dolgu", new Vector2(80 - 254, -30), new Vector2(60, 42)); d.rectTransform.pivot = new Vector2(0, .5f);
                p.StartCoroutine(PVAnim.Run(1.1f, t => { if (d != null) d.rectTransform.sizeDelta = new Vector2(Mathf.Max(46, 508 * Mathf.Lerp(once, oran, PVAnim.OutCubic(Mathf.Clamp01(t * 1.6f - .6f)))), 42); })); PVUI.Txt(kart.transform, Sayi(Mathf.Min(PVSave.balik, f)) + " / " + Sayi(f), 30, La, new Vector2(80, -29), new Vector2(500, 44));
            }
            else dy = 90;
            bool ikiKat = false; RectTransform b2 = null; b2 = PVUI.Btn(ic, "sari", L("kz.iki"), 46, new Vector2(0, -170 + dy), new Vector2(620, 142), () => PVAds.ShowRewarded(ok => { if (!ok || ikiKat || p == null) return; ikiKat = true; PVSave.balik += odul; PVSave.Save(); y.text = "+" + Sayi(odul * 2); p.StartCoroutine(PVAnim.Punch(y.transform, .4f, .5f)); PVAudio.Coin(); PVParca.Sac(ic, new Vector2(-140, 248), "ic_balik", 12, 760, 62); b2.gameObject.SetActive(false); }, "double_win"), "s_video");
            bool gitti = false; void Git(Action a) { if (gitti) return; gitti = true; p.Kapat(() => PVAds.AfterLevel(n, () => { a(); PuanSor(n); })); }
            bool yapVar = hazir && PVSave.balik >= PVSave.YapiFiyat(m, k); var bd = PVUI.Btn(ic, "kirmizi", L(yapVar ? "kz.insa" : "kz.sonraki"), 54, new Vector2(-72, -340 + dy), new Vector2(476, 156), () => Git(() => { if (yapVar) PVApp.I.EvGoster(); else PVApp.I.Oyna(PVSave.level); }));
            p.geri = () => Git(() => PVApp.I.EvGoster()); PVUI.Yuv(ic, "krem", yapVar ? "s_ok" : "s_ev", 134, new Vector2(243, -338 + dy), () => Git(() => { if (yapVar) PVApp.I.Oyna(PVSave.level); else PVApp.I.EvGoster(); }));
            p.StartCoroutine(Say(y, odul)); PVParca.Sac(ic, new Vector2(-140, 248), "ic_balik", 8, 640, 54);
        }
        // sefer bileti: solda yazi ve odul, koparma yerinin saginda sefer numarasi (gece: tarih); pati muhru sonradan vurulur. Gorseller: tools/art/bilet.py
        public static Text Bilet(PVPencere p, float yer, string yazi, string kocan, int odul, bool gece)
        {
            var b = PVUI.Img(p.ic, gece ? "ui_bilet_gece" : "ui_bilet", new Vector2(0, yer), new Vector2(740, 244)); var t = b.transform; b.name = "Bilet";
            PVUI.Sigdir(PVUI.Txt(t, yazi, 34, Gr, new Vector2(-118, 60), new Vector2(450, 50), false), 20); var y = Fiyat(t, odul, 74, new Vector2(-140, -14), La, 330, "+"); PVUI.Sigdir(PVUI.Txt(t, kocan, 50, La, new Vector2(269, 10), new Vector2(164, 80)), 26);
            var m = PVUI.Img(t, gece ? "ui_muhur_ay" : "ui_muhur", new Vector2(116, -14), new Vector2(124, 124), new Color(1, 1, 1, 0)); m.name = "Kemer"; m.transform.localEulerAngles = new Vector3(0, 0, 14); p.StartCoroutine(Muhurle(t, m)); return y;
        }
        static IEnumerator Muhurle(Transform b, Image m)
        {
            yield return PVTime.Wait(1f); if (m == null) yield break; bool sakin = PVSave.reduceMotion;
            yield return PVAnim.Run(sakin ? .25f : .16f, k => { if (m == null) return; m.color = new Color(1, 1, 1, .92f * Mathf.Clamp01(k * 1.6f)); m.transform.localScale = Vector3.one * (sakin ? 1f : Mathf.Lerp(2.2f, 1f, PVAnim.InCubic(k))); });
            if (m == null) yield break; PVAudio.Play("sfx_pat", .85f, .02f, .8f); PVHaptics.Play(PVHaptics.Kind.Light); if (!sakin) yield return PVAnim.Punch(b, .035f, .2f);
        }
        static IEnumerator Say(Text t, int n) { yield return PVTime.Wait(.25f); int son = 0; yield return PVAnim.Run(.6f, k => { int v = Mathf.RoundToInt(n * k); if (v != son && t != null) { son = v; t.text = "+" + Sayi(v); } }); PVAudio.Coin(); }
        public static bool Siradaki(out int m, out int k) { for (m = 0; m < PVSave.MahalleSay; m++) for (k = 0; k < PVSave.YapiSay; k++) if (!PVSave.YapiVar(m, k)) return true; m = k = 0; return false; }

        // magaza puan istegi: 8., 25. ve 80. bolumden sonra birer kez (Apple yilda en fazla 3 kez gosterir)
        static void PuanSor(int n)
        {
            int bit = n == 8 ? 1 : n == 25 ? 2 : n == 80 ? 4 : 0; if (bit == 0 || (PVSave.puan & bit) != 0) return;
            PVSave.puan |= bit; PVSave.Save(); PVApp.I.StartCoroutine(PVAnim.Delay(1.2f, () => PVOlay.PuanIste(n)));
        }

        public static void Kaybettin(PVOyun o)
        {
            bool olur = o.DevamOlur; var p = PVPencere.Ac("Kaybettin", new Vector2(880, olur ? 940 : 700), L("kb.baslik"), false, -90); var ic = p.ic; float u = olur ? 0 : -140; var kap = PVUI.Img(p.kart, "kap_uzgun", new Vector2(0, 672 + u), new Vector2(500, 500)); kap.name = "Kemer"; kap.transform.SetSiblingIndex(0);
            Metin(ic, L("kb.metin"), 40, 290 + u, 740, 120); var kn = PVUI.Img(ic, "ui_hap", new Vector2(0, 186 + u), new Vector2(330, 80)); kn.color = PVRenk.H("E7F1FA"); PVUI.Sira(kn.transform, 12, 2, 300, PVUI.Ikon(kn.transform, "ic_kedi", 84), PVUI.Txt(kn.transform, PVLoc.F("kb.kalan", o.S.KalanKedi), 34, La, Vector2.zero, new Vector2(200, 50)));
            bool bitti = false; void Dev() { if (bitti) return; bitti = true; p.Kapat(() => o.Devam()); }
            if (olur)
            {
                var b1 = PVUI.Btn(ic, "sari", L("kb.video"), 44, new Vector2(0, 70), new Vector2(700, 146), () => PVAds.ShowRewarded(ok => { if (ok) Dev(); }, "continue"), "s_video");
                var b2 = PVUI.Btn(ic, "turkuaz", "", 44, new Vector2(0, -94), new Vector2(700, 146), () => { if (PVSave.balik < PVSave.DevamFiyat) { PVPaneller.Dukkan(true); return; } PVSave.balik -= PVSave.DevamFiyat; PVSave.Save(); PVOlay.Harcadi(PVSave.DevamFiyat, "continue"); PVAudio.Coin(); Dev(); }); var t1 = PVUI.Txt(b2, L("kb.ek"), 44, Color.white, Vector2.zero, new Vector2(300, 70)); var t2 = PVUI.Txt(b2, PVSave.DevamFiyat.ToString(), 44, Color.white, Vector2.zero, new Vector2(100, 70)); SiraUc(b2, t1, PVUI.Ikon(b2, "ic_balik", 70), t2, 620);
            }
            PVUI.Btn(ic, "kirmizi", L("kb.yeniden"), 44, new Vector2(66, olur ? -258 : -60 + u + 60), new Vector2(568, 146), () => { if (bitti) return; bitti = true; if (!o.Gece) PVSave.seri = 0; PVSave.Save(); p.Kapat(() => PVAds.AfterLevel(o.Gece ? PVSave.level : o.n, () => PVApp.I.Oyna(o.n))); }, "s_yenile").name = "Kemer"; PVUI.Yuv(ic, "krem", "s_ev", 126, new Vector2(-287, olur ? -258 : -60 + u + 60), p.geri = () => { if (bitti) return; bitti = true; if (!o.Gece) PVSave.seri = 0; PVSave.Save(); p.Kapat(() => PVApp.I.EvGoster()); }).name = "Kemer";
        }
        static void SiraUc(Transform t, Text a, Image i, Text b, float en) { a.rectTransform.sizeDelta = new Vector2(a.preferredWidth + 2, 70); float dig = i.rectTransform.sizeDelta.x + b.preferredWidth + 30; if (a.preferredWidth + dig > en) { a.fontSize = Mathf.FloorToInt(a.fontSize * (en - dig) / a.preferredWidth); } PVUI.Sira(t, 12, 7, 0, a, i, b); }

        // ---- mola ve ayarlar ----
        public static void Duraklat(PVOyun o)
        {
            if (PVApp.I.ModalRoot.childCount > 0) return; var p = PVPencere.Ac("Mola", new Vector2(820, 850), L("mola"), true); var ic = p.ic; SesSatiri(ic, 260);
            PVUI.Btn(ic, "turkuaz", L("devam"), 50, new Vector2(0, 90), new Vector2(620, 146), () => p.Kapat(), "s_oynat"); PVUI.Btn(ic, "sari", L("kb.yeniden"), 46, new Vector2(0, -80), new Vector2(620, 146), () => { if (!o.Gece) PVSave.seri = 0; p.Kapat(() => PVApp.I.Oyna(o.n)); }, "s_yenile"); PVUI.Btn(ic, "krem", L("ev"), 46, new Vector2(0, -250), new Vector2(620, 146), () => p.Kapat(() => PVApp.I.EvGoster()), "s_ev");
        }
        static void SesSatiri(Transform ic, float y)
        {
            Anahtar(ic, "s_muzik", new Vector2(-190, y), () => PVSave.music, v => { PVSave.music = v; PVAudio.ApplyAmbience(); }); Anahtar(ic, "s_ses", new Vector2(0, y), () => PVSave.sfx, v => PVSave.sfx = v); Anahtar(ic, "s_titresim", new Vector2(190, y), () => PVSave.haptics, v => PVSave.haptics = v);
        }
        static void Anahtar(Transform ic, string ikon, Vector2 yer, Func<bool> al, Action<bool> yaz)
        {
            RectTransform b = null; Image cz = null; b = PVUI.Yuv(ic, "turkuaz", ikon, 138, yer, () => { yaz(!al()); PVSave.Save(); Gor(); }); cz = PVUI.Img(b, "s_kapali", new Vector2(0, 3), new Vector2(104, 104)); void Gor() { b.GetComponent<Image>().sprite = PVArt.Get(al() ? "yb_turkuaz" : "yb_gri"); cz.enabled = !al(); } Gor();
        }
        public static void Ayarlar()
        {
            bool gizTercih = PVAds.PrivacyOptionsRequired; var p = PVPencere.Ac("Ayarlar", new Vector2(900, 1330), L("ayarlar"), true); var ic = p.ic; SesSatiri(ic, 480);
            Satir(ic, 350, L("ayar.dil"), PVLoc.Ad(PVSave.lang), () => Diller()); Kutucuk(ic, 238, L("ayar.hatirlat"), () => PVSave.remind, v => { PVSave.remind = v; PVPush.Toggle(v); }); Kutucuk(ic, 126, L("ayar.renkkoru"), () => PVSave.renkKoru, v => { PVSave.renkKoru = v; }); Kutucuk(ic, 14, L("ayar.sakin"), () => PVSave.reduceMotion, v => PVSave.reduceMotion = v);
            PVUI.Btn(ic, "krem", L("ayar.geriyukle"), 34, new Vector2(-205, -130), new Vector2(390, 116), () => PVStore.Restore(null)); PVUI.Btn(ic, "krem", L("ayar.destek"), 34, new Vector2(205, -130), new Vector2(390, 116), () => Application.OpenURL("https://dsco-studio.github.io/pativapuru/destek.html"));
            PVUI.Btn(ic, "krem", L("ayar.gizlilik"), 34, new Vector2(gizTercih ? -205 : 0, -262), new Vector2(390, 116), () => Application.OpenURL("https://dsco-studio.github.io/pativapuru/gizlilik.html")); if (gizTercih) PVUI.Btn(ic, "krem", L("ayar.reklamtercih"), 34, new Vector2(205, -262), new Vector2(390, 116), () => PVAds.ShowPrivacyOptions());
            PVUI.Img(ic, "dsco_logo", new Vector2(0, -420), new Vector2(150, 150)); Metin(ic, "Pati Vapuru " + Application.version + "  •  D&S Co.", 28, -528, 700, 40, false, Gr);
        }
        static void Satir(Transform ic, float y, string ad, string deger, Action a) { var k = PVUI.Img(ic, "ui_kart", new Vector2(0, y), new Vector2(790, 100), null, null, true); k.name = "Satir"; PVUI.Tikla(k.gameObject, a); PVUI.Sigdir(PVUI.Txt(k.transform, ad, 36, La, new Vector2(-130, 2), new Vector2(480, 60), false, TextAnchor.MiddleLeft), 22); PVUI.Sigdir(PVUI.Txt(k.transform, deger, 34, PVRenk.Turkuaz, new Vector2(200, 2), new Vector2(250, 60), true, TextAnchor.MiddleRight), 20); PVUI.Ikon(k.transform, "s_ok", 38, new Vector2(354, 0), PVRenk.Turkuaz); }
        static void Kutucuk(Transform ic, float y, string ad, Func<bool> al, Action<bool> yaz)
        {
            var k = PVUI.Img(ic, "ui_kart", new Vector2(0, y), new Vector2(790, 100), null, null, true); k.name = "Satir"; PVUI.Sigdir(PVUI.Txt(k.transform, ad, 36, La, new Vector2(-80, 2), new Vector2(580, 60), false, TextAnchor.MiddleLeft), 22); var a = PVUI.Img(k.transform, "ui_anahtar_acik", new Vector2(302, 0), new Vector2(130, 70)); var t = PVUI.Img(k.transform, "ui_topuz", new Vector2(330, 2), new Vector2(62, 62));
            void Gor(bool an) { bool v = al(); a.sprite = PVArt.Get(v ? "ui_anahtar_acik" : "ui_anahtar_kapali"); float h = v ? 330 : 274; if (an) PVApp.I.StartCoroutine(PVAnim.Run(.14f, q => { if (t != null) t.rectTransform.anchoredPosition = new Vector2(Mathf.Lerp(604 - h, h, q), 2); })); else t.rectTransform.anchoredPosition = new Vector2(h, 2); } Gor(false); PVUI.Tikla(k.gameObject, () => { yaz(!al()); PVSave.Save(); Gor(true); });
        }
        public static void Diller()
        {
            int n = PVLoc.Langs.Length; var p = PVPencere.Ac("Diller", new Vector2(760, 210 + n * 118), L("ayar.dil"), true); for (int i = 0; i < n; i++) { string l = PVLoc.Langs[i]; PVUI.Btn(p.ic, PVSave.lang == l ? "turkuaz" : "krem", PVLoc.Ad(l), 40, new Vector2(0, (n - 1) * 59 - i * 118 - 24), new Vector2(560, 112), () => p.Kapat(() => PVApp.I.DilDegis(l))); }
        }

        // ---- dukkan ----
        static PVPencere duk; static Text dukBalik;
        public static void Dukkan(bool eksik = false)
        {
            if (duk != null) return; PVOlay.Gonder("shop_open", "level", PVSave.level, "coins", PVSave.balik); bool rekVar = !PVSave.noAds, paket = !PVStore.MasterOwned; float h = 900 + (paket ? 300 : 0) + (rekVar ? 170 : 0); var p = duk = PVPencere.Ac("Dukkan", new Vector2(940, h), L("dukkan"), true); var ic = p.ic; float y = h / 2 - 150;
            var ust = PVUI.Img(ic, "ui_cukur", new Vector2(0, y), new Vector2(420, 96)); dukBalik = Fiyat(ust.transform, PVSave.balik, 50, new Vector2(0, 2), La, 390); y -= 80;
            if (paket)
            {
                y -= 130; var k = PVUI.Img(ic, "ui_kart_mavi", new Vector2(0, y), new Vector2(850, 270)); k.name = "Paket"; PVUI.Ikon(k.transform, "ic_paket", 250, new Vector2(-292, 8)); PVUI.Sigdir(PVUI.Txt(k.transform, L("dk.paket"), 44, Color.white, new Vector2(124, 88), new Vector2(540, 60)), 26);
                PVUI.Sigdir(PVUI.Txt(k.transform, L("dk.paketmetin"), 30, PVRenk.H("CFE4FF"), new Vector2(124, 26), new Vector2(540, 72), false), 20); PVUI.Btn(k.transform, "sari", PVStore.Price(PVStore.MasterId), 44, new Vector2(124, -72), new Vector2(360, 110), () => PVStore.Buy(PVStore.MasterId, null)); y -= 155;
            }
            if (rekVar) { y -= 70; var k = PVUI.Img(ic, "ui_kart", new Vector2(0, y), new Vector2(850, 150)); k.name = "Reklamsiz"; PVUI.Ikon(k.transform, "ic_reklamsiz", 124, new Vector2(-346, 2)); PVUI.Sigdir(PVUI.Txt(k.transform, L("dk.reklamsiz"), 38, La, new Vector2(-70, 2), new Vector2(400, 100)), 24); PVUI.Btn(k.transform, "kirmizi", PVStore.NoAdsPrice, 38, new Vector2(282, 0), new Vector2(250, 104), () => PVStore.BuyNoAds(null)); y -= 95; }
            y -= 170; string[] id = { PVStore.BalikS, PVStore.BalikM, PVStore.BalikL }; for (int i = 0; i < 3; i++) { string q = id[i]; var k = PVUI.Img(ic, "ui_kart", new Vector2((i - 1) * 288, y), new Vector2(274, 330)); k.name = "Balik" + i; PVUI.Ikon(k.transform, "ic_balik" + (i + 1), 178, new Vector2(0, 62)); PVUI.Txt(k.transform, Sayi(PVStore.CoinsOf(q)), 40, La, new Vector2(0, -46), new Vector2(250, 54)); PVUI.Btn(k.transform, "turkuaz", PVStore.Price(q), 34, new Vector2(0, -112), new Vector2(236, 96), () => PVStore.Buy(q, null)); }
            y -= 250; PVUI.Btn(ic, "sari", PVLoc.F("dk.video", 40), 40, new Vector2(0, y), new Vector2(720, 130), () => PVAds.ShowRewarded(ok => { if (!ok) return; PVSave.balik += 40; PVSave.Save(); PVAudio.Coin(); PVApp.I.Yenile(); }, "shop"), "s_video"); Metin(ic, L("dk.not"), 26, y - 104, 780, 60, false, Gr); if (eksik) PVToast.Show(L("dk.eksik"));
        }
        public static void Yenile() { if (duk == null) return; bool ac = duk.ic.Find("Reklamsiz") != null == PVSave.noAds || duk.ic.Find("Paket") != null == PVStore.MasterOwned; if (ac) { UnityEngine.Object.Destroy(duk.gameObject); duk = null; Dukkan(); } else if (dukBalik != null) dukBalik.text = Sayi(PVSave.balik); }
        public static void ReklamsizOner()
        {
            if (PVApp.I.ModalRoot.Find("Reklamsiz") != null) return; var p = PVPencere.Ac("Reklamsiz", new Vector2(820, 800), L("dk.reklamsiz"), true); PVUI.Ikon(p.ic, "ic_reklamsiz", 290, new Vector2(0, 150)); Metin(p.ic, L("ro.metin"), 38, -60, 680, 120, false); PVUI.Btn(p.ic, "kirmizi", PVStore.NoAdsPrice, 50, new Vector2(0, -230), new Vector2(520, 146), () => PVStore.BuyNoAds(ok => { if (ok && p != null) p.Kapat(); }));
        }

        // ---- yardimcilar ve ogeler ----
        public static void YardimciAl(PVOyun o, int i)
        {
            int f = PVSave.YardimciFiyat[i]; var p = PVPencere.Ac("YardimciAl", new Vector2(800, 900), L("y.ad" + i), true); PVUI.Ikon(p.ic, PVHud.Ikon[i], 270, new Vector2(0, 200)); Metin(p.ic, L("y.metin" + i), 38, 10, 660, 130, false);
            var b = PVUI.Btn(p.ic, "turkuaz", "", 46, new Vector2(0, -140), new Vector2(560, 142), () => { if (PVSave.balik < f) { Dukkan(true); return; } PVSave.balik -= f; PVOlay.Harcadi(f, "helper" + i); PVSave.Yardimci(i, 1); PVSave.Save(); PVAudio.Coin(); o.Hud.YardimciYaz(); p.Kapat(); }); Fiyat(b, f, 48, new Vector2(0, 7), Color.white, 480);
            PVUI.Btn(p.ic, "sari", L("y.video"), 44, new Vector2(0, -304), new Vector2(560, 142), () => PVAds.ShowRewarded(ok => { if (!ok) return; PVSave.Yardimci(i, 1); PVSave.Save(); if (o != null) o.Hud.YardimciYaz(); if (p != null) p.Kapat(); }, "helper" + i), "s_video");
        }
        // yeni oge ya da yeni yardimci tanitimi
        public static PVPencere Tanit(string gorsel, string baslik, string metin, string dugme, Action a)
        {
            var p = PVPencere.Ac("Tanit", new Vector2(840, 960), baslik, false); p.geri = () => p.Kapat(a); PVUI.Img(p.ic, "ui_isin", new Vector2(0, 160), new Vector2(620, 620), new Color(1, 1, 1, .55f)).gameObject.AddComponent<PVSpin>(); PVUI.Ikon(p.ic, gorsel, 440, new Vector2(0, 160)); Metin(p.ic, metin, 40, -160, 700, 170, false); PVUI.Btn(p.ic, "kirmizi", dugme, 52, new Vector2(0, -345), new Vector2(480, 146), () => p.Kapat(a)); PVAudio.Odul(); return p;
        }
        public static void BolumBasi(PVOyun o)
        {   // bolume girince: once yeni yardimci hediyesi, sonra yeni oge
            for (int i = 0; i < 4; i++) if (o.n == PVSave.YardimciBolum[i] && !PVSave.Ogrendi(16 + i)) { int k = i; PVSave.OgrendiYaz(16 + i); PVSave.Yardimci(i, 2); PVSave.Save(); Tanit(PVHud.Ikon[i], L("y.ad" + i), L("y.metin" + i) + "\n" + PVLoc.F("y.hediye", 2), L("tamam"), () => { if (o != null) o.Hud.YardimciYaz(); }); return; }
            for (int i = 0; i < PVBolumler.Oge.Length; i++) if ((o.Gece ? OgeVar(o.B, PVBolumler.Oge[i].Value) : o.n >= PVBolumler.Oge[i].Key && o.n < PVBolumler.Oge[i].Key + 3) && !PVSave.Ogrendi(i)) { string a = PVBolumler.Oge[i].Value; PVSave.OgrendiYaz(i); Tanit("og_" + a, L("oge." + a), L("oge." + a + "M"), L("tamam"), null); return; }
        }
        // Gece Seferi'nde henuz tanitilmamis bir oge varsa karti gosterilir
        static bool OgeVar(Bolum b, string a)
        {
            foreach (var i in b.iskele) { if (a == "turnike" && i.turnike > 0 || a == "sis" && i.sis) return true; foreach (var k in i.kuyruk) if (a == "semsiye" && k.tur == 1 || a == "uyku" && k.tur == 2 || a == "kardes" && k.tur == 3) return true; }
            foreach (var s in b.serit) foreach (var v in s) if (a == "ortu" && v.ortulu || a == "halat" && v.halat > 0 || a == "cift" && v.cift) return true; return false;
        }
        public static void MahalleBitti(int m, Action a)
        {
            var p = PVPencere.Ac("Mahalle", new Vector2(860, 900), L("mh." + m), false, -60); PVUI.Img(p.kart, "ui_isin", new Vector2(0, 500), new Vector2(980, 980), new Color(1, 1, 1, .85f)).gameObject.AddComponent<PVSpin>(); var kap = PVUI.Img(p.kart, "kap_mutlu", new Vector2(0, 664), new Vector2(540, 540)); kap.name = "Kemer"; kap.transform.SetAsFirstSibling(); p.kart.Find("ui_isin").SetAsFirstSibling();
            Metin(p.ic, L(m < PVSave.MahalleSay - 1 ? "mh.bitti" : "mh.hepsi"), 42, 180, 720, 170, false); int od = 100 + m * 50; var ku = PVUI.Img(p.ic, "ui_cukur", new Vector2(0, -10), new Vector2(480, 140)); Fiyat(ku.transform, od, 70, new Vector2(0, 2), La, 440, "+"); PVSave.balik += od; PVSave.Save(); PVSave.PushCloud(); PVAudio.Win(); PVUI.Btn(p.ic, "kirmizi", L(m < PVSave.MahalleSay - 1 ? "mh.sonraki" : "tamam"), 48, new Vector2(0, -260), new Vector2(560, 150), () => p.Kapat(a)); p.geri = () => p.Kapat(a);
        }
    }
}
