using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MisafirGeliyor
{
    // Oyun ici arayuz: not kagidi, kapi deligi (misafir + ilerleme), sepet etiketleri, guclendiriciler, ogretici.
    public class MGHud : MonoBehaviour
    {
        MGOyun O; RectTransform ust, alt, et; Text sayac; Image halka, tehlike, delik; float oran, oranH; readonly RectTransform[] guc = new RectTransform[4]; readonly Image[] gZemin = new Image[4], gRozet = new Image[4]; readonly Text[] gYazi = new Text[4]; static readonly int[] Dizi = { 0, 1, 2, 3 };
        public static readonly string[] Ikon = { "ic_terlik", "ic_hali", "ic_supurge", "ic_anne" }; float Olcek => MGApp.I.Tuval.scaleFactor; float SafeUst => Screen.height - Screen.safeArea.yMax; float SafeAlt => Screen.safeArea.yMin;
        bool Gucsuz => O.n < 4 && MGSave.level < 4; public float UstPx => SafeUst + 218 * Olcek; public float AltPx => SafeAlt + (Gucsuz ? 70 : 246) * Olcek;
        sealed class Et { public MGOyun.Sepet s; public RectTransform r; public Text y; public Image z; public CanvasGroup g; public float zip; } readonly List<Et> ets = new List<Et>();

        public static MGHud Kur(MGOyun o) { var kk = MGUI.Doldur(MGUI.Kutu(o.transform, "Hud", Vector2.zero, Vector2.zero)); var h = kk.gameObject.AddComponent<MGHud>(); h.O = o; return h; }
        public void Bitir()
        {
            et = MGUI.Doldur(MGUI.Kutu(transform, "Etiketler", Vector2.zero, Vector2.zero)); tehlike = MGUI.Img(transform, "ui_tehlike", Vector2.zero, Vector2.zero, new Color(1, 1, 1, 0)); MGUI.Doldur(tehlike.rectTransform); tehlike.type = Image.Type.Sliced; tehlike.preserveAspect = false; ust = MGUI.Kutu(transform, "Ust", MGUI.Ust, Vector2.zero, Vector2.zero); alt = MGUI.Kutu(transform, "Alt", MGUI.Alt, Vector2.zero, Vector2.zero);
            MGUI.Yuv(ust, "krem", "s_dur", 142, new Vector2(-450, -92), Duraklat, null, .40f).name = "Duraklat";
            // not kagidi
            var nt = MGUI.Img(ust, "ui_not", new Vector2(-105, -102), new Vector2(560, 214)); nt.name = "Not"; var ic = MGUI.Kutu(nt.transform, "Ic", Vector2.zero, new Vector2(500, 160)); ic.localRotation = Quaternion.Euler(0, 0, 1.6f); int z = O.B.zorluk;
            MGUI.Sigdir(MGUI.Txt(ic, MGLoc.F("bolum", O.n), 58, MGRenk.Lacivert, new Vector2(8, 28), new Vector2(420, 76)), 30); MGUI.Sigdir(MGUI.Txt(ic, MGLoc.T("gelen" + z), 38, z == 0 ? MGRenk.Yesil : MGRenk.Kirmizi, new Vector2(8, -34), new Vector2(430, 56), false), 22); MGUI.Img(nt.transform, "ui_miknatis", new Vector2(-8, 78), new Vector2(72, 72));
            // kapi deligi
            var dl = MGUI.Img(ust, "ui_delik", new Vector2(404, -128), new Vector2(332, 332)); dl.name = "Delik"; halka = MGUI.Img(dl.transform, "ui_halka", Vector2.zero, new Vector2(332, 332), MGRenk.H("35A67C")); halka.type = Image.Type.Filled; halka.fillMethod = Image.FillMethod.Radial360; halka.fillOrigin = (int)Image.Origin360.Top; halka.fillAmount = 0; delik = MGUI.Img(dl.transform, "delik_" + MGMisafirG.Kisiler[MGBolumler.Misafir(O.n)], Vector2.zero, new Vector2(244, 244)); MGUI.Img(dl.transform, "ui_delik_kenar", Vector2.zero, new Vector2(332, 332));
            var hp = MGUI.Img(dl.transform, "ui_hap", new Vector2(0, -136), new Vector2(168, 82)); sayac = MGUI.Txt(hp.transform, "", 36, Color.white, new Vector2(0, 2), new Vector2(140, 50));
            if (!Gucsuz) for (int i = 0; i < 4; i++)
                {
                    int k = Dizi[i]; var im = MGUI.Img(alt, "ui_kare", new Vector2((i - 1.5f) * 250, 122), new Vector2(232, 236), null, null, true); im.name = "Guc" + k; MGUI.Tikla(im.gameObject, () => GucBas(k), false); guc[k] = im.rectTransform; gZemin[k] = im; MGUI.Ikon(im.transform, Ikon[k], 168, new Vector2(0, 8)).name = "Ikon";
                    gRozet[k] = MGUI.Img(im.transform, "ui_rozet", new Vector2(84, 82), new Vector2(92, 92)); gYazi[k] = MGUI.Txt(gRozet[k].transform, "", 38, Color.white, new Vector2(0, 2), new Vector2(80, 60));
                }
            foreach (var s in O.sep) if (s != null) Etiket(s); GucYaz(); Yaz(); oran = oranH; Yerles();
        }
        public void Yerles() { ust.anchoredPosition = new Vector2(0, -SafeUst / Olcek); alt.anchoredPosition = new Vector2(0, SafeAlt / Olcek); }
        void Duraklat() { if (!O.S.kazandi && !O.S.kaybetti) MGPaneller.Duraklat(O); }
        public void Yaz() { int t = O.B.S, b = O.S.biten; sayac.text = b + "/" + t; int top = 0, kal = 0; for (int i = 0; i < O.B.N; i++) if (!O.S.BedavaMi(i)) { top++; if (!O.S.gitti[i]) kal++; } oranH = 1 - (kal + O.S.DolapDolu + O.S.hali.Count) / (float)Mathf.Max(1, top); }

        // ---- sepet etiketleri ----
        public void Etiket(MGOyun.Sepet s)
        {
            var im = MGUI.Img(et, "ui_etiket", Vector2.zero, new Vector2(250, 128), null, Vector2.zero); im.name = "Etiket"; var e = new Et { s = s, r = im.rectTransform, z = im, g = MGUI.Grup(im.gameObject) }; e.g.alpha = 0; MGUI.Ikon(im.transform, MGEsya.Al(s.tip).Simge, 118, new Vector2(-56, 10)); e.y = MGUI.Txt(im.transform, "0/" + s.adet, 50, MGRenk.Lacivert, new Vector2(48, 6), new Vector2(120, 70)); ets.Add(e);
        }
        public void EtiketYaz(MGOyun.Sepet s) { foreach (var e in ets) if (e.s == s) { e.y.text = s.inen + "/" + s.adet; e.zip = 1; if (s.inen >= s.adet) { e.z.sprite = MGArt.Get("ui_etiket_yesil"); } } }
        public void Doldu(MGOyun.Sepet s) { StartCoroutine(MGAnim.Punch(sayac.transform.parent, .2f, .3f)); }

        // ---- guclendiriciler ----
        public void GucYaz()
        {
            for (int k = 0; k < 4; k++)
            {
                if (guc[k] == null) continue; bool kilit = MGSave.level < MGSave.GucBolum[k] && O.n < MGSave.GucBolum[k]; int a = MGSave.Guc(k); gZemin[k].sprite = MGArt.Get(kilit ? "ui_kare_gri" : "ui_kare"); var ik = guc[k].Find("Ikon").GetComponent<Image>(); ik.sprite = MGArt.Get(kilit ? "s_kilit" : Ikon[k]); ik.color = kilit ? MGRenk.H("A79C90") : Color.white; ik.rectTransform.sizeDelta = Vector2.one * (kilit ? 80 : 168); ik.rectTransform.anchoredPosition = new Vector2(0, kilit ? 30 : 8);
                gRozet[k].enabled = !kilit; gRozet[k].sprite = MGArt.Get(a > 0 ? "ui_rozet" : "ui_rozet_yesil"); gRozet[k].rectTransform.anchoredPosition = kilit ? new Vector2(0, -44) : new Vector2(84, 82); gYazi[k].text = kilit ? MGLoc.F("bolumK", MGSave.GucBolum[k]) : a > 0 ? a.ToString() : "+"; gYazi[k].color = kilit ? MGRenk.H("8C8175") : Color.white; gYazi[k].fontSize = kilit ? 28 : 38; gYazi[k].rectTransform.sizeDelta = new Vector2(kilit ? 190 : 80, 60);
            }
        }
        void GucBas(int k)
        {
            if (!O.Hazir || O.S.kazandi || O.S.kaybetti) return; if (MGSave.level < MGSave.GucBolum[k] && O.n < MGSave.GucBolum[k]) { MGAudio.Olmaz(); StartCoroutine(MGAnim.Punch(guc[k], .06f, .2f)); return; }
            if (k == 1 && O.S.DolapDolu == 0) { MGToast.Show(MGLoc.T("dolap.bos"), 1.3f); return; } if (MGSave.Guc(k) <= 0) { MGPaneller.GucAl(O, k); return; }
            if (!O.Guc(k)) return; MGSave.Guc(k, -1); MGSave.Save(); GucYaz(); MGAudio.Tap(); StartCoroutine(MGAnim.Punch(guc[k], .12f, .3f)); MGOlay.Guc(k);
        }

        // ---- ipucu / ogretici ----
        RectTransform isaret; int isaretYuva = -1; MGOyun.Sepet isaretSepet; RectTransform balon;
        public void Ipucu(int i) { Isaretle(i); Konus(MGLoc.T("anne.bulur" + UnityEngine.Random.Range(0, 4)), 2.4f); MGAudio.Konus(i); }
        void Isaretle(int i) { IpucuKapat(); isaretYuva = i; isaret = MGUI.Img(et, "ui_el", Vector2.zero, new Vector2(180, 180), null, Vector2.zero).rectTransform; isaret.pivot = new Vector2(.43f, .93f); O.Y.e[i].isiH = 1; }
        public void IpucuKapat() { if (isaret != null) Destroy(isaret.gameObject); isaret = null; if (isaretYuva >= 0) O.Y.e[isaretYuva].isiH = 0; isaretYuva = -1; }
        // Annenin balonu: ustte, not kagidinin altinda
        public void Konus(string s, float sure)
        {
            if (balon != null) Destroy(balon.gameObject); var im = MGUI.Img(alt, "ui_balon", new Vector2(70, 372), new Vector2(760, 176)); balon = im.rectTransform; im.name = "Balon"; var a = MGUI.Ikon(im.transform, "ic_anne", 236, new Vector2(-440, 6)); a.name = "Anne"; var q = MGUI.Img(im.transform, "ui_balon_kuyruk", new Vector2(-356, -26), new Vector2(56, 44)); q.rectTransform.localRotation = Quaternion.Euler(0, 0, -78);
            MGUI.Sigdir(MGUI.Txt(im.transform, s, 38, MGRenk.Lacivert, new Vector2(6, 4), new Vector2(660, 128), false), 24); StartCoroutine(MGAnim.Pop(balon, .28f, .7f)); if (sure > 0) StartCoroutine(BalonKapat(balon, sure));
        }
        IEnumerator BalonKapat(RectTransform b, float s) { yield return MGTime.Wait(s); if (b == null) yield break; var g = MGUI.Grup(b.gameObject); yield return MGAnim.Run(.2f, t => { if (b != null) g.alpha = 1 - t; }); if (b != null) Destroy(b.gameObject); }
        public void BalonSil() { if (balon != null) Destroy(balon.gameObject); balon = null; }

        int adim = -1;
        public void Basla()
        {
            if (MGDebugTour.Sessiz && !MGDebugTour.OgreticiGoster) return; if (O.n == 1 && MGSave.level <= 1) { adim = 0; OgAdim(); return; }
            if (O.n == MGSave.GucBolum[3] && !MGSave.Ogrendi(4) || O.n == MGSave.GucBolum[1] && !MGSave.Ogrendi(2) || O.n == MGSave.GucBolum[0] && !MGSave.Ogrendi(1) || O.n == MGSave.GucBolum[2] && !MGSave.Ogrendi(3)) { for (int k = 0; k < 4; k++) if (O.n == MGSave.GucBolum[k]) { MGSave.Guc(k, 2); MGSave.OgrendiYaz(k + 1); GucYaz(); MGPaneller.Tanit(Ikon[k], MGLoc.T("g.ad" + k), MGLoc.T("g.metin" + k), MGLoc.F("g.hediye", 2), null); } }
            else if (O.B.zorluk > 0 && !MGSave.Ogrendi(5)) { MGSave.OgrendiYaz(5); Konus(MGLoc.T("og.kaynana"), 5.5f); }
        }
        void OgAdim()
        {
            if (adim == 0) { int i = O.S.Ipucu(); if (i >= 0) Isaretle(i); Konus(MGLoc.T("og.1"), 0); }
            else if (adim == 1) { int i = O.S.Ipucu(); if (i >= 0) Isaretle(i); Konus(MGLoc.T("og.2"), 0); }
            else if (adim == 3) { Konus(MGLoc.T("og.3"), 0); int i = O.S.Ipucu(); if (i >= 0) Isaretle(i); }
            else if (adim == 5) { Konus(MGLoc.T("og.4"), 5f); adim = -1; }
        }
        public void Oynandi(int i) { if (adim < 0) return; adim++; if (adim == 2 || adim == 4) { int k = O.S.Ipucu(); if (k >= 0 && !O.S.kazandi) Isaretle(k); return; } if (!O.S.kazandi) OgAdim(); }
        public void Kapan() { IpucuKapat(); BalonSil(); StartCoroutine(MGAnim.Run(.3f, t => { alt.anchoredPosition = new Vector2(0, SafeAlt / Olcek - 420 * t * t); })); }
        public void Saskin() { StartCoroutine(MGAnim.Punch(delik.transform.parent, .25f, .5f)); }

        void Update()
        {
            float dt = MGTime.Dt, T = MGTime.T; oran = Mathf.MoveTowards(oran, oranH, dt * .5f); halka.fillAmount = oran; float th = !O.S.kaybetti && !O.S.kazandi && O.S.Goz - O.S.DolapDolu <= 1 && O.Hazir ? (O.S.Goz - O.S.DolapDolu == 0 ? .55f : .26f) * (.75f + .25f * Mathf.Sin(T * 5)) : 0; var c = tehlike.color; c.a = Mathf.MoveTowards(c.a, th, dt * 1.2f); tehlike.color = c; tehlike.enabled = c.a > .004f; float o = Olcek;
            for (int i = ets.Count - 1; i >= 0; i--)
            {
                var e = ets[i]; if (e.s.gitti) { Destroy(e.r.gameObject); ets.RemoveAt(i); continue; } var p = MGDunya.I.Ekrana(new Vector3(e.s.x + e.s.Kay.x, .30f + e.s.Kay.y, MGDuzen.SepetZ - 1.05f + e.s.Kay.z)); e.r.anchoredPosition = MGSutun.Yer(p, o); e.g.alpha = Mathf.MoveTowards(e.g.alpha, e.s.Kay.x > 20 ? 0 : 1, dt * 8); if (e.zip > 0) { e.zip = Mathf.Max(0, e.zip - dt * 4); e.r.localScale = Vector3.one * (1 + .14f * Mathf.Sin(e.zip * Mathf.PI)) * Buyuk; } else e.r.localScale = Vector3.one * Buyuk;
            }
            if (isaret != null && isaretYuva >= 0) { if (!O.Y.e[isaretYuva].var) { IpucuKapat(); } else { var p = MGDunya.I.Ekrana(O.Y.e[isaretYuva].orta); float k = MGSave.reduceMotion ? 0 : Mathf.Abs(Mathf.Sin(T * 3.4f)); isaret.anchoredPosition = MGSutun.Yer(p, o) + new Vector2(6, -14 - 26 * k); O.Y.e[isaretYuva].isiH = 1; } }
        }
        float Buyuk => Mathf.Clamp(MGDunya.I.Ppu / (108 * Olcek), .8f, 1.15f);
    }
}
