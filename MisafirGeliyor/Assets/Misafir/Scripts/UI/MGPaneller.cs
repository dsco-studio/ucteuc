using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MisafirGeliyor
{
    public static class MGPaneller
    {
        static string L(string k) => MGLoc.T(k); static readonly Color La = MGRenk.Lacivert, Gr = MGRenk.Gri;
        static Text Metin(Transform t, string s, int p, float y, float w, float h, bool kalin = false, Color? c = null) => MGUI.Sigdir(MGUI.Txt(t, s, p, c ?? La, new Vector2(0, y), new Vector2(w, h), kalin), 20);
        // altin ikonu + sayi, tam ortali
        public static Text Fiyat(Transform t, int n, int p, Vector2 yer, Color c, float en = 300, string on = "") { var k = MGUI.Kutu(t, "Fiyat", yer, new Vector2(en, p * 1.5f)); var y = MGUI.Txt(k, on + Sayi(n), p, c, Vector2.zero, new Vector2(200, p * 1.5f)); MGUI.Sira(k, 10, 0, en, MGUI.Ikon(k, "ic_altin", p * 1.42f), y); return y; }
        static readonly System.Globalization.NumberFormatInfo Kultur = new System.Globalization.NumberFormatInfo { NumberGroupSeparator = " ", NumberDecimalDigits = 0 }; public static string Sayi(int n) => n.ToString("N0", Kultur);

        // ---- bolum sonu ----
        public static void Kazandin(MGOyun o, int odul, int duzen)
        {
            int n = o.n; var p = MGPencere.Ac("Kazandin", new Vector2(880, 940), L("kz.baslik" + (n % 4)), false, -150, "yesil"); var ic = p.ic; var isin = MGUI.Img(p.kart, "ui_isin", new Vector2(0, 560), new Vector2(1000, 1000), new Color(1, 1, 1, .8f)); isin.gameObject.AddComponent<MGSpin>(); isin.transform.SetAsFirstSibling();
            var kr = MGUI.Img(p.kart, "mis_" + MGMisafirG.Kisiler[MGBolumler.Misafir(n)], new Vector2(0, 690), new Vector2(520, 520)); kr.name = "Misafir"; kr.transform.SetSiblingIndex(1); kr.gameObject.AddComponent<MGSuzul>().Baslat();
            // yildizlar: dolabi ne kadar az kullandiysan o kadar cok
            for (int i = 0; i < 3; i++) { bool v = i < duzen; float x = (i - 1) * 176; MGUI.Img(ic, "ui_yildiz_bos", new Vector2(x, 272 + (i == 1 ? 24 : 0)), Vector2.one * (i == 1 ? 178 : 148)); if (v) { var y0 = MGUI.Img(ic, "ui_yildiz", new Vector2(x, 272 + (i == 1 ? 24 : 0)), Vector2.one * (i == 1 ? 178 : 148)); y0.transform.localScale = Vector3.zero; p.StartCoroutine(Yildiz(y0.transform, .35f + i * .28f)); } }
            Metin(ic, L("kz.duzen" + duzen), 36, 134, 760, 56, false, Gr); var ku = MGUI.Img(ic, "ui_cukur", new Vector2(0, 28), new Vector2(430, 128)); var y = Fiyat(ku.transform, odul, 66, new Vector2(0, 2), La, 400, "+");
            bool ikiKat = false; RectTransform b2 = null; b2 = MGUI.Btn(ic, "sari", L("kz.iki"), 44, new Vector2(0, -136), new Vector2(620, 160), () => MGAds.ShowRewarded(ok => { if (!ok || ikiKat || p == null) return; ikiKat = true; MGSave.altin += odul; MGSave.Save(); y.text = "+" + Sayi(odul * 2); p.StartCoroutine(MGAnim.Punch(y.transform, .4f, .5f)); MGAudio.Coin(); MGParca.Sac(ic, new Vector2(-90, 28), "ic_altin", 12, 760, 62); b2.gameObject.SetActive(false); }, "double_win"), "s_video");
            bool gitti = false; void Git(Action a) { if (gitti) return; gitti = true; p.Kapat(() => MGAds.AfterLevel(n, () => { a(); PuanSor(n); })); }
            MGUI.Btn(ic, "yesil", L("kz.sonraki"), 54, new Vector2(74, -316), new Vector2(520, 176), () => Git(() => MGApp.I.Oyna(MGSave.level))); p.geri = () => Git(() => MGApp.I.EvGoster()); MGUI.Yuv(ic, "krem", "s_ev", 158, new Vector2(-278, -316), () => Git(() => MGApp.I.EvGoster()), null, .42f);
            p.StartCoroutine(Say(y, odul)); MGParca.Sac(ic, new Vector2(-90, 28), "ic_altin", 7, 640, 54);
        }
        static IEnumerator Yildiz(Transform t, float bek) { yield return MGTime.Wait(bek); if (t == null) yield break; MGAudio.Play("sfx_sepet", .8f, 0, 1f + bek * .5f); MGHaptics.Play(MGHaptics.Kind.Light); yield return MGAnim.Run(.34f, k => { if (t != null) t.localScale = Vector3.one * MGAnim.OutBack(k, 2.2f); }); }
        static IEnumerator Say(Text t, int n) { yield return MGTime.Wait(.25f); int son = 0; yield return MGAnim.Run(.6f, k => { int v = Mathf.RoundToInt(n * k); if (v != son && t != null) { son = v; t.text = "+" + Sayi(v); } }); MGAudio.Coin(); }
        // magaza puan istegi: 8., 25. ve 80. bolumden sonra birer kez
        static void PuanSor(int n) { int bit = n == 8 ? 6 : n == 25 ? 7 : n == 80 ? 8 : 0; if (bit == 0 || MGSave.Ogrendi(bit)) return; MGSave.OgrendiYaz(bit); MGApp.I.StartCoroutine(MGAnim.Delay(1.2f, () => MGOlay.PuanIste(n))); }

        public static void Kaybettin(MGOyun o)
        {
            var p = MGPencere.Ac("Kaybettin", new Vector2(880, 960), L("kb.baslik"), false, -120); var ic = p.ic; var kr = MGUI.Img(p.kart, "mis_anne_saskin", new Vector2(0, 672), new Vector2(500, 500)); kr.name = "Anne"; kr.transform.SetSiblingIndex(0);
            Metin(ic, L("kb.metin" + Mathf.Min(o.DevamSay, 1)), 40, 288, 740, 130, false); bool bitti = false; void Dev() { if (bitti) return; bitti = true; p.Kapat(() => o.Devam()); }
            MGUI.Btn(ic, "yesil", L("kb.video"), 44, new Vector2(0, 128), new Vector2(720, 166), () => MGAds.ShowRewarded(ok => { if (ok) Dev(); }, "continue"), "s_video");
            var b2 = MGUI.Btn(ic, "sari", "", 44, new Vector2(0, -44), new Vector2(720, 166), () => { if (MGSave.altin < MGSave.DevamFiyat) { Dukkan(true); return; } MGSave.altin -= MGSave.DevamFiyat; MGSave.Save(); MGOlay.Harcadi(MGSave.DevamFiyat, "continue"); MGAudio.Coin(); Dev(); }); var t1 = MGUI.Txt(b2, L("kb.supur"), 44, La, Vector2.zero, new Vector2(300, 70)); var t2 = MGUI.Txt(b2, MGSave.DevamFiyat.ToString(), 44, La, Vector2.zero, new Vector2(100, 70)); SiraUc(b2, t1, MGUI.Ikon(b2, "ic_altin", 72), t2, 620);
            Metin(ic, L("kb.ipucu"), 28, -152, 740, 44, false, Gr); MGUI.Btn(ic, "kirmizi", L("kb.yeniden"), 44, new Vector2(74, -308), new Vector2(560, 166), () => { if (bitti) return; bitti = true; Yenil(); p.Kapat(() => MGAds.AfterLevel(o.n, () => MGApp.I.Oyna(o.n))); }, "s_yenile"); MGUI.Yuv(ic, "krem", "s_ev", 150, new Vector2(-292, -308), p.geri = () => { if (bitti) return; bitti = true; Yenil(); p.Kapat(() => MGApp.I.EvGoster()); }, null, .42f);
        }
        static void Yenil() { MGSave.seri = 0; MGSave.patlama++; MGSave.Save(); }
        static void SiraUc(Transform t, Text a, Image i, Text b, float en) { a.rectTransform.sizeDelta = new Vector2(a.preferredWidth + 2, 70); float dig = i.rectTransform.sizeDelta.x + b.preferredWidth + 30; if (a.preferredWidth + dig > en) a.fontSize = Mathf.FloorToInt(a.fontSize * (en - dig) / a.preferredWidth); MGUI.Sira(t, 12, 6, 0, a, i, b); }

        // ---- mola ve ayarlar ----
        public static void Duraklat(MGOyun o)
        {
            if (MGApp.I.ModalRoot.childCount > 0) return; o.Durdu = true; var p = MGPencere.Ac("Mola", new Vector2(820, 850), L("mola"), true, 0, "mavi"); p.kapaninca = () => { if (o != null) o.Durdu = false; }; var ic = p.ic; SesSatiri(ic, 236);
            MGUI.Btn(ic, "yesil", L("devam"), 50, new Vector2(0, 60), new Vector2(640, 166), () => p.Kapat(), "s_oyna"); MGUI.Btn(ic, "sari", L("kb.yeniden"), 46, new Vector2(0, -108), new Vector2(640, 166), () => { MGSave.seri = 0; p.Kapat(() => MGApp.I.Oyna(o.n)); }, "s_yenile"); MGUI.Btn(ic, "krem", L("ev"), 46, new Vector2(0, -276), new Vector2(640, 166), () => p.Kapat(() => MGApp.I.EvGoster()), "s_ev");
        }
        static void SesSatiri(Transform ic, float y)
        {
            Anahtar(ic, "s_nota", new Vector2(-190, y), () => MGSave.music, v => { MGSave.music = v; MGAudio.ApplyAmbience(); }); Anahtar(ic, "s_ses", new Vector2(0, y), () => MGSave.sfx, v => MGSave.sfx = v); Anahtar(ic, "s_titresim", new Vector2(190, y), () => MGSave.haptics, v => MGSave.haptics = v);
        }
        static void Anahtar(Transform ic, string ikon, Vector2 yer, Func<bool> al, Action<bool> yaz)
        {
            RectTransform b = null; Image cz = null; b = MGUI.Yuv(ic, "yesil", ikon, 160, yer, () => { yaz(!al()); MGSave.Save(); Gor(); }, null, .46f); cz = MGUI.Img(b, "s_kapali", new Vector2(0, 5), new Vector2(104, 104)); void Gor() { b.GetComponent<Image>().sprite = MGArt.Get(al() ? "yb_yesil" : "yb_gri"); cz.enabled = !al(); } Gor();
        }
        public static void Ayarlar()
        {
            bool gizTercih = MGAds.PrivacyOptionsRequired; var p = MGPencere.Ac("Ayarlar", new Vector2(880, 1240), L("ayarlar"), true, 0, "mavi"); var ic = p.ic; SesSatiri(ic, 434);
            Satir(ic, 292, L("ayar.dil"), MGLoc.Ad(MGSave.lang), () => Diller()); Kutucuk(ic, 172, L("ayar.hatirlat"), () => MGSave.remind, v => { MGSave.remind = v; MGPush.Toggle(v); }); Kutucuk(ic, 52, L("ayar.sakin"), () => MGSave.reduceMotion, v => MGSave.reduceMotion = v);
            MGUI.Btn(ic, "krem", L("ayar.geriyukle"), 34, new Vector2(-205, -106), new Vector2(410, 136), () => MGStore.Restore(null)); MGUI.Btn(ic, "krem", L("ayar.destek"), 34, new Vector2(205, -106), new Vector2(410, 136), () => Application.OpenURL("https://dsco-studio.github.io/misafir/destek.html"));
            MGUI.Btn(ic, "krem", L("ayar.gizlilik"), 34, new Vector2(gizTercih ? -205 : 0, -244), new Vector2(410, 136), () => Application.OpenURL("https://dsco-studio.github.io/misafir/gizlilik.html")); if (gizTercih) MGUI.Btn(ic, "krem", L("ayar.reklamtercih"), 34, new Vector2(205, -244), new Vector2(410, 136), () => MGAds.ShowPrivacyOptions());
            MGUI.Img(ic, "dsco_logo", new Vector2(0, -412), new Vector2(150, 150)); Metin(ic, L("ad") + " " + Application.version + "  •  D&S Co.", 28, -520, 700, 40, false, Gr);
        }
        static void Satir(Transform ic, float y, string ad, string deger, Action a) { var k = MGUI.Img(ic, "ui_kart", new Vector2(0, y), new Vector2(790, 112), null, null, true); k.name = "Satir"; MGUI.Tikla(k.gameObject, a); MGUI.Sigdir(MGUI.Txt(k.transform, ad, 36, La, new Vector2(-120, 3), new Vector2(470, 60), false, TextAnchor.MiddleLeft), 22); MGUI.Sigdir(MGUI.Txt(k.transform, deger, 34, MGRenk.Yesil, new Vector2(205, 3), new Vector2(270, 60), true, TextAnchor.MiddleRight), 20); }
        static void Kutucuk(Transform ic, float y, string ad, Func<bool> al, Action<bool> yaz)
        {
            var k = MGUI.Img(ic, "ui_kart", new Vector2(0, y), new Vector2(790, 112), null, null, true); k.name = "Satir"; MGUI.Sigdir(MGUI.Txt(k.transform, ad, 36, La, new Vector2(-75, 3), new Vector2(560, 60), false, TextAnchor.MiddleLeft), 22); var a = MGUI.Img(k.transform, "ui_anahtar_acik", new Vector2(300, 2), new Vector2(136, 76)); var t = MGUI.Img(k.transform, "ui_topuz", new Vector2(330, 4), new Vector2(72, 72));
            void Gor(bool an) { bool v = al(); a.sprite = MGArt.Get(v ? "ui_anahtar_acik" : "ui_anahtar_kapali"); float h = v ? 329 : 271; if (an) MGApp.I.StartCoroutine(MGAnim.Run(.14f, q => { if (t != null) t.rectTransform.anchoredPosition = new Vector2(Mathf.Lerp(600 - h, h, q), 4); })); else t.rectTransform.anchoredPosition = new Vector2(h, 4); } Gor(false); MGUI.Tikla(k.gameObject, () => { yaz(!al()); MGSave.Save(); Gor(true); });
        }
        public static void Diller()
        {
            int n = MGLoc.Langs.Length; var p = MGPencere.Ac("Diller", new Vector2(760, 200 + n * 124), L("ayar.dil"), true, 0, "mavi"); for (int i = 0; i < n; i++) { string l = MGLoc.Langs[i]; MGUI.Btn(p.ic, MGSave.lang == l ? "yesil" : "krem", MGLoc.Ad(l), 40, new Vector2(0, (n - 1) * 62 - i * 124 - 26), new Vector2(580, 134), () => p.Kapat(() => MGApp.I.DilDegis(l))); }
        }

        // ---- bakkal ----
        static MGPencere duk; static Text dukAltin;
        public static void Dukkan(bool eksik = false)
        {
            if (duk != null) return; MGOlay.Gonder("shop_open", "level", MGSave.level, "coins", MGSave.altin); bool rekVar = !MGSave.noAds, paket = !MGStore.MasterOwned; float h = 880 + (paket ? 300 : 0) + (rekVar ? 170 : 0); var p = duk = MGPencere.Ac("Dukkan", new Vector2(940, h), L("dukkan"), true, 0, "mor"); var ic = p.ic; float y = h / 2 - 150;
            var ust = MGUI.Img(ic, "ui_cukur", new Vector2(0, y), new Vector2(420, 96)); dukAltin = Fiyat(ust.transform, MGSave.altin, 50, new Vector2(0, 2), La, 390); y -= 80;
            if (paket)
            {
                y -= 130; var k = MGUI.Img(ic, "ui_kart_sari", new Vector2(0, y), new Vector2(860, 280)); k.name = "Paket"; MGUI.Ikon(k.transform, "ic_paket", 240, new Vector2(-292, 6)); MGUI.Sigdir(MGUI.Txt(k.transform, L("dk.paket"), 44, La, new Vector2(124, 88), new Vector2(540, 60)), 26);
                MGUI.Sigdir(MGUI.Txt(k.transform, L("dk.paketmetin"), 30, MGRenk.H("6B5430"), new Vector2(124, 26), new Vector2(540, 72), false), 20); MGUI.Btn(k.transform, "kirmizi", MGStore.Price(MGStore.MasterId), 44, new Vector2(124, -74), new Vector2(380, 128), () => MGStore.Buy(MGStore.MasterId, null)); y -= 155;
            }
            if (rekVar) { y -= 70; var k = MGUI.Img(ic, "ui_kart", new Vector2(0, y), new Vector2(860, 156)); k.name = "Reklamsiz"; MGUI.Ikon(k.transform, "ic_reklamsiz", 124, new Vector2(-346, 2)); MGUI.Sigdir(MGUI.Txt(k.transform, L("dk.reklamsiz"), 38, La, new Vector2(-70, 2), new Vector2(400, 100)), 24); MGUI.Btn(k.transform, "kirmizi", MGStore.NoAdsPrice == "" ? MGStore.Price(MGStore.NoAdsId) : MGStore.NoAdsPrice, 38, new Vector2(282, 2), new Vector2(266, 124), () => MGStore.BuyNoAds(null)); y -= 95; }
            y -= 170; string[] id = { MGStore.AltinS, MGStore.AltinM, MGStore.AltinL }; for (int i = 0; i < 3; i++) { string q = id[i]; var k = MGUI.Img(ic, "ui_kart", new Vector2((i - 1) * 290, y), new Vector2(284, 336)); k.name = "Altin" + i; MGUI.Ikon(k.transform, "ic_altin" + (i + 1), 178, new Vector2(0, 66)); MGUI.Txt(k.transform, Sayi(MGStore.CoinsOf(q)), 40, La, new Vector2(0, -44), new Vector2(250, 54)); MGUI.Btn(k.transform, "yesil", MGStore.Price(q), 34, new Vector2(0, -112), new Vector2(256, 114), () => MGStore.Buy(q, null)); }
            y -= 252; MGUI.Btn(ic, "sari", MGLoc.F("dk.video", 40), 40, new Vector2(0, y), new Vector2(740, 150), () => MGAds.ShowRewarded(ok => { if (!ok) return; MGSave.altin += 40; MGSave.Save(); MGAudio.Coin(); MGApp.I.Yenile(); }, "shop"), "s_video"); if (eksik) MGToast.Show(L("dk.eksik"));
        }
        public static void Yenile() { if (duk == null) return; bool ac = duk.ic.Find("Reklamsiz") != null == MGSave.noAds || duk.ic.Find("Paket") != null == MGStore.MasterOwned; if (ac) { UnityEngine.Object.Destroy(duk.gameObject); duk = null; Dukkan(); } else if (dukAltin != null) dukAltin.text = Sayi(MGSave.altin); }
        public static void ReklamsizOner()
        {
            if (MGApp.I.ModalRoot.Find("Reklamsiz") != null) return; var p = MGPencere.Ac("Reklamsiz", new Vector2(820, 800), L("dk.reklamsiz"), true); MGUI.Ikon(p.ic, "ic_reklamsiz", 290, new Vector2(0, 150)); Metin(p.ic, L("ro.metin"), 38, -60, 680, 120, false); MGUI.Btn(p.ic, "kirmizi", MGStore.NoAdsPrice, 50, new Vector2(0, -230), new Vector2(520, 166), () => MGStore.BuyNoAds(ok => { if (ok && p != null) p.Kapat(); }));
        }

        // ---- guclendiriciler ----
        public static void GucAl(MGOyun o, int i)
        {
            if (o != null) o.Durdu = true; int f = MGSave.GucFiyat[i]; var p = MGPencere.Ac("GucAl", new Vector2(800, 920), L("g.ad" + i), true, 0, "mor"); p.kapaninca = () => { if (o != null) o.Durdu = false; }; MGUI.Ikon(p.ic, MGHud.Ikon[i], 280, new Vector2(0, 200)); Metin(p.ic, L("g.metin" + i), 38, 0, 660, 130, false);
            var b = MGUI.Btn(p.ic, "yesil", "", 46, new Vector2(0, -150), new Vector2(580, 160), () => { if (MGSave.altin < f) { Dukkan(true); return; } MGSave.altin -= f; MGOlay.Harcadi(f, "helper" + i); MGSave.Guc(i, 1); MGSave.Save(); MGAudio.Coin(); if (o != null) o.Hud.GucYaz(); p.Kapat(); }); Fiyat(b, f, 48, new Vector2(0, 6), Color.white, 480);
            MGUI.Btn(p.ic, "sari", L("g.video"), 44, new Vector2(0, -318), new Vector2(580, 160), () => MGAds.ShowRewarded(ok => { if (!ok) return; MGSave.Guc(i, 1); MGSave.Save(); if (o != null) o.Hud.GucYaz(); if (p != null) p.Kapat(); }, "helper" + i), "s_video");
        }
        // yeni guclendirici ya da yeni oge tanitimi
        public static MGPencere Tanit(string gorsel, string baslik, string metin, string alt, Action a)
        {
            var p = MGPencere.Ac("Tanit", new Vector2(820, 960), baslik, false, 0, "mor"); p.geri = () => p.Kapat(a); MGUI.Img(p.ic, "ui_isin", new Vector2(0, 170), new Vector2(620, 620), new Color(1, 1, 1, .5f)).gameObject.AddComponent<MGSpin>(); MGUI.Ikon(p.ic, gorsel, 400, new Vector2(0, 170)); Metin(p.ic, metin, 40, -112, 690, 130, false); if (alt != null) Metin(p.ic, alt, 34, -216, 690, 50, true, MGRenk.Kirmizi); MGUI.Btn(p.ic, "yesil", L("tamam"), 52, new Vector2(0, -344), new Vector2(500, 166), () => p.Kapat(a)); MGAudio.Odul(); return p;
        }
    }
}
