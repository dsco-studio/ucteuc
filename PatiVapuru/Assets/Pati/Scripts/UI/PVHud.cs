using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PatiVapuru
{
    // Oyun ust ve alt cubugu, secim bandi, ogretici balonu.
    public class PVHud : MonoBehaviour
    {
        PVOyun O; public Transform Etiket; RectTransform ust, alt; Text kediY, balikY; readonly RectTransform[] yard = new RectTransform[4]; readonly Image[] yZemin = new Image[4]; readonly Text[] yYazi = new Text[4]; readonly Image[] yRozet = new Image[4]; RectTransform bant; Image tehlike; int kedi;
        public float Olcek => PVApp.I.Tuval.scaleFactor; float SafeUst => Screen.height - Screen.safeArea.yMax; float SafeAlt => Screen.safeArea.yMin;
        bool Yardimsiz => O.n < PVSave.YardimciBolum[0] && PVSave.level < PVSave.YardimciBolum[0];
        public float UstPx => SafeUst + 186 * Olcek; public float AltPx => SafeAlt + (Yardimsiz ? 40 : 214) * Olcek;
        public static readonly string[] Ikon = { "ic_duduk", "ic_iskele", "ic_lodos", "ic_kova" };

        public static PVHud Kur(PVOyun o)
        {
            var kk = PVUI.Doldur(PVUI.Kutu(o.transform, "Hud", Vector2.zero, Vector2.zero)); var h = kk.gameObject.AddComponent<PVHud>(); h.O = o; h.Etiket = PVUI.Doldur(PVUI.Kutu(kk, "Etiketler", Vector2.zero, Vector2.zero)); return h;
        }
        public void Bitir()
        {
            tehlike = PVUI.Img(transform, "ui_tehlike", Vector2.zero, Vector2.zero, new Color(1, 1, 1, 0)); PVUI.Doldur(tehlike.rectTransform); tehlike.type = Image.Type.Sliced; tehlike.preserveAspect = false;
            ust = PVUI.Kutu(transform, "Ust", PVUI.Ust, Vector2.zero, Vector2.zero); alt = PVUI.Kutu(transform, "Alt", PVUI.Alt, Vector2.zero, Vector2.zero);
            // zincirle asili bolum tabelasi
            int z = O.Gece ? 0 : O.B.zorluk; var tb = PVUI.Img(ust, z == 0 ? "ui_tabela" : z == 1 ? "ui_tabela_sari" : "ui_tabela_kirmizi", new Vector2(0, -74), new Vector2(430, 124)); tb.name = "Tabela"; for (int i = -1; i <= 1; i += 2) { var c = PVUI.Img(ust, "ui_zincir", new Vector2(i * 130, 8), new Vector2(30, 74)); c.transform.SetAsFirstSibling(); }
            PVUI.Sigdir(PVUI.Txt(tb.transform, O.Gece ? PVLoc.T("gece.ad") : PVLoc.F("bolumB", O.n), 50, z == 1 ? PVRenk.Lacivert : Color.white, new Vector2(0, z == 0 ? 5 : 18), new Vector2(340, 62)), 26);
            if (z > 0) PVUI.Sigdir(PVUI.Txt(tb.transform, PVLoc.T(z == 1 ? "zor" : "cokzor"), 27, z == 1 ? PVRenk.Lacivert : PVRenk.H("FFE3A0"), new Vector2(0, -24), new Vector2(330, 36)), 18);
            PVUI.Yuv(ust, "lacivert", "s_dur", 112, new Vector2(-462, -78), Duraklat);
            // sag: kalan kedi sayaci
            var kd = PVUI.Img(ust, "ui_hap", new Vector2(424, -78), new Vector2(196, 88)); kd.name = "Kedi"; PVUI.Ikon(kd.transform, "ic_kedi", 100, new Vector2(-66, 6)); kedi = O.S.KalanKedi; kediY = PVUI.Txt(kd.transform, kedi.ToString(), 44, PVRenk.Lacivert, new Vector2(34, 3), new Vector2(120, 60));
            if (!Yardimsiz) for (int i = 0; i < 4; i++)
                {
                    int k = i; var im = PVUI.Img(alt, "ui_kare_lacivert", new Vector2((i - 1.5f) * 232, 108), new Vector2(190, 178), null, null, true); im.name = "Yardimci" + i; PVUI.Tikla(im.gameObject, () => O.Yardimci(k), false); yard[i] = im.rectTransform; yZemin[i] = im; PVUI.Ikon(im.transform, Ikon[i], 136, new Vector2(0, 10)).name = "Ikon";
                    yRozet[i] = PVUI.Img(im.transform, "ui_can", new Vector2(72, 66), new Vector2(66, 66)); yYazi[i] = PVUI.Txt(yRozet[i].transform, "", 36, PVRenk.Lacivert, new Vector2(0, 1), new Vector2(66, 60));
                }
            YardimciYaz(); Yerles(); PVOgretici.Baslat(O, this);
        }
        public void Yerles() { ust.anchoredPosition = new Vector2(0, -SafeUst / Olcek); alt.anchoredPosition = new Vector2(0, SafeAlt / Olcek); }
        void Duraklat() { if (O.Hazir || O.Kaybetti == false && !O.Bitti) PVPaneller.Duraklat(O); }
        public void KediYaz() { int v = Mathf.Max(0, ToplamKedi - O.binen); if (v == kedi) return; kedi = v; kediY.text = v.ToString(); StartCoroutine(PVAnim.Punch(kediY.transform, .22f, .2f)); }
        int ToplamKedi => O.B.KediSayisi;
        public void YardimciYaz()
        {
            for (int i = 0; i < 4; i++)
            {
                if (yard[i] == null) continue; bool kilit = PVSave.level < PVSave.YardimciBolum[i] && (O.Gece || O.n < PVSave.YardimciBolum[i]); int a = PVSave.Yardimci(i); yZemin[i].sprite = PVArt.Get(kilit ? "ui_kare_gri" : O.secim == i + 1 ? "ui_kare_sari" : "ui_kare_lacivert");
                var ik = yard[i].Find("Ikon").GetComponent<Image>(); ik.sprite = PVArt.Get(kilit ? "s_kilit" : Ikon[i]); ik.color = kilit ? PVRenk.H("8094B4") : Color.white; ik.rectTransform.sizeDelta = Vector2.one * (kilit ? 74 : 136); ik.rectTransform.anchoredPosition = new Vector2(0, kilit ? 26 : 10);
                yRozet[i].rectTransform.anchoredPosition = kilit ? new Vector2(0, -46) : new Vector2(72, 66); yRozet[i].enabled = !kilit; yYazi[i].text = kilit ? PVLoc.F("bolumK", PVSave.YardimciBolum[i]) : a > 0 ? a.ToString() : "+"; yYazi[i].color = kilit ? PVRenk.H("5D7396") : a > 0 ? PVRenk.Lacivert : Color.white; yYazi[i].fontSize = kilit ? 27 : 36; yYazi[i].rectTransform.sizeDelta = new Vector2(kilit ? 170 : 66, 60); yRozet[i].color = a > 0 || kilit ? Color.white : PVRenk.H("43B94B");
            }
        }
        public void Secim(string s, int i)
        {
            if (bant != null) { Destroy(bant.gameObject); bant = null; } foreach (var y in yard) if (y != null) y.gameObject.SetActive(s == null);   // secim surerken dugmeler cekilir: arkadaki vapurlar gorunsun
            if (s == null) return; var im = PVUI.Img(alt, "ui_hap", new Vector2(0, 100), new Vector2(940, 118), null, null, true); bant = im.rectTransform; im.name = "Bant"; PVUI.Ikon(bant, Ikon[i], 118, new Vector2(-402, 6));
            PVUI.Sigdir(PVUI.Txt(bant, s, 36, PVRenk.Lacivert, new Vector2(0, 2), new Vector2(660, 84), false), 22); PVUI.Yuv(bant, "kirmizi", "s_x", 84, new Vector2(404, 0), () => O.SecimBitir(false)); StartCoroutine(PVAnim.Pop(bant, .25f, .8f));
        }
        public void Uyar(bool v) => uyar = v; bool uyar; float uy;
        void Update()
        {   // baglama yerleri dolmaya yaklasinca kenarlar hafif kizarir
            float h = uyar ? .95f : O.S.BosYuva == 0 && !O.Bitti ? .55f + .2f * Mathf.Sin(PVTime.T * 5) : 0; uy = Mathf.MoveTowards(uy, h, PVTime.Dt * 2.5f); if (tehlike != null) { tehlike.color = new Color(1, 1, 1, uy); tehlike.enabled = uy > .01f; }
        }
        public void Oynandi() => PVOgretici.Oynandi(); public void VapurGitti() { }
        public void Kapat() { StartCoroutine(PVAnim.Run(.3f, k => { ust.anchoredPosition = new Vector2(0, -SafeUst / Olcek + 260 * k); alt.anchoredPosition = new Vector2(0, SafeAlt / Olcek - 300 * k); })); PVOgretici.Kapat(); }
    }

    // Ilk bolumlerde Kaptan Tekir'in kisa yonlendirmesi (balon + el)
    public class PVOgretici : MonoBehaviour
    {
        static PVOgretici I; PVOyun O; int adim; RectTransform balon, el; Text t; Func<Vector3> nokta; float gor;
        public static void Baslat(PVOyun o, PVHud h)
        {
            if (I != null) Destroy(I.gameObject); I = null; if (o.n > 2 || PVSave.level > o.n) return; var rt = PVUI.Doldur(PVUI.Kutu(h.transform, "Ogretici", Vector2.zero, Vector2.zero)); I = rt.gameObject.AddComponent<PVOgretici>(); I.O = o; I.Yap();
        }
        void Yap()
        {
            balon = PVUI.Kutu(transform, "Balon", PVUI.Alt, new Vector2(0, 210), new Vector2(980, 230)); PVUI.Img(balon, "ui_kart", new Vector2(60, 0), new Vector2(860, 190)).name = "Zemin"; PVUI.Img(balon, "kap_isaret", new Vector2(-370, 34), new Vector2(290, 290)); t = PVUI.Txt(balon, "", 40, PVRenk.Lacivert, new Vector2(120, 0), new Vector2(660, 160), false); PVUI.Sigdir(t, 26);
            Yer();
            el = PVUI.Kutu(transform, "El", Vector2.zero, Vector2.zero, new Vector2(170, 170)); PVUI.Img(el, "ic_el", new Vector2(36, -70), new Vector2(170, 170)); Adim(0);
        }
        // tablette vapurlar ekranin altina iner: balon ustteki bos denize gecer, el ve vapur kapanmasin
        bool genis; static bool Genis => PVSutun.W > Screen.height * .62f;
        void Yer() { genis = Genis; balon.anchorMin = balon.anchorMax = genis ? PVUI.Ust : PVUI.Alt; balon.anchoredPosition = genis ? new Vector2(0, -300 - (Screen.height - Screen.safeArea.yMax) / PVApp.I.Tuval.scaleFactor) : new Vector2(0, 210); }
        void Adim(int a)
        {
            adim = a; string k = O.n == 1 ? (a == 0 ? "og.1" : "og.2") : a == 0 ? "og.3" : "og.4"; t.text = PVLoc.T(k); StartCoroutine(PVAnim.Pop(balon, .3f, .9f));
            nokta = () => { if (O.n == 2 && adim == 1) { for (int y = 0; y < O.S.yuva.Length; y++) if (O.S.yuva[y] != null && O.S.Dene(-1, y, out _, out _) > 0) return O.YuvaNokta(y); } int en = -1, sec = -1; for (int s = 0; s < O.S.serit.Length; s++) if (O.SeritSayi(s) > 0) { int v = O.S.Dene(s, -1, out bool d, out _) + (d ? 5 : 0); if (v > en) { en = v; sec = s; } } return sec < 0 ? new Vector3(0, -99, 0) : O.SeritNokta(sec); };
        }
        public static void Oynandi() { if (I != null) { if (I.adim == 0) I.Adim(1); I.gor = -1.2f; } }
        public static void Kapat() { if (I != null) Destroy(I.gameObject); I = null; }
        void Update()
        {
            if (genis != Genis) Yer();
            gor += PVTime.Dt; bool v = O.Hazir && O.Bos && gor > 0; el.gameObject.SetActive(v); if (!v) return; var p = nokta(); if (p.y < -50) { el.gameObject.SetActive(false); return; } Vector2 e = PVDunya.I.Kam.WorldToScreenPoint(p + Vector3.up * .6f); float b = Mathf.Abs(Mathf.Sin(PVTime.T * 3.2f)); el.anchoredPosition = PVSutun.Yer(e, PVApp.I.Tuval.scaleFactor) + new Vector2(18 + b * 20, -10 - b * 26); el.localScale = Vector3.one * (1 + .08f * b);
        }
    }
}
