using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Vizir
{
    // Oyun ekrani: altigen harf cayiri (bolum) ve gece cayiri (Uzun Ucus).
    public class VZOyun : MonoBehaviour
    {
        public VZState S; public int n; public bool sonsuz, mektup; public bool Bitti, yardimli;
        // Gunun Mektubu: gizli kelimenin acilan harfleri
        public bool GizliBulundu; bool[] gizliAcik; RectTransform gizliK; string Gizli => S.L.gizli;
        class Goz { public RectTransform karoRt, ustRt; public Image karo, sus; public Text harf; public Vector2 yer; }
        Goz[] goz; RectTransform alan, karoK, cizgiK, harfK, efektK, ari; float hucre; Vector2 alanBoy;
        Image hap; Text hapT, ucusT, cicekT, balT, baslikT, puanT; Image[] madalya; Image ucusIkon, cicekIkon, nektarDolgu; RectTransform cicekHedef;
        readonly List<int> yol = new List<int>(); readonly List<Image> cizgi = new List<Image>(); readonly HashSet<int> ipucu = new HashSet<int>(); List<int> ipucuYol; string ipucuKelime;
        bool mesgul, suruk; int secMod = -1; int geriHak = 3; bool ekUcusVideo; VZSozluk kabul;
        class GucD { public RectTransform rt; public Text rozet; public Image rozetZ, damla; public bool kilit; public int bolum; public string ad; }
        readonly GucD[] guc = new GucD[4];
        // sonsuz
        public int puan, nektar = 12, ucusSay; const int NektarAzami = 16; string enUzun = ""; bool canVideo; System.Random rs = new System.Random();
        static readonly int[] GucFiyat = { 40, 60, 80 }; const int GeriFiyat = 15;
        public static int Fiyat(int i) => GucFiyat[i];

        public static VZOyun Kur(Transform ust, int n, bool sonsuz)
        {
            var rt = VZUI.Doldur(VZUI.Kutu(ust, "Oyun", Vector2.zero, Vector2.zero)); var o = rt.gameObject.AddComponent<VZOyun>(); o.n = n; o.sonsuz = sonsuz; o.mektup = n >= VZLevels.GunTaban; o.kabul = VZLevels.Kabul;
            o.S = new VZState(sonsuz ? o.SonsuzAlan() : VZLevels.Get(n)); o.Ekran(rt); o.StartCoroutine(o.Giris()); return o;
        }

        // ---------------- ekran ----------------
        void Ekran(RectTransform kok)
        {
            VZUI.Zemin(kok, sonsuz ? "bg_6" : VZLevels.ZeminOf(n));
            var g = VZUI.Doldur(VZUI.Kutu(kok, "Guvenli", Vector2.zero, Vector2.zero)); g.gameObject.AddComponent<VZGuvenliAlan>();
            VZUI.Hex(g, "krem", "s_duraklat", 118, new Vector2(-84, -84), Duraklat, Vector2.one); balT = VZBalHap.Kur(g, new Vector2(170, -84), new Vector2(0, 1));
            baslikT = VZUI.Kontur(VZUI.Sigdir(VZUI.Txt(g, sonsuz ? VZLoc.T("ss.baslik") : mektup ? VZLoc.T("mk.ad") : VZLoc.F("bolum", n), 60, Color.white, new Vector2(74, -84), new Vector2(430, 84), true, TextAnchor.MiddleCenter, VZUI.Ust), 32), VZRenk.Kahve, 3);
            // durum seridi
            var d = VZUI.Img(g, "ui_kart", new Vector2(0, -216), new Vector2(980, 124), null, VZUI.Ust); d.name = "Durum";
            if (!sonsuz)
            {
                bool k = S.kovanli; float x1 = -330, x2 = 0, x3 = 330;
                ucusIkon = VZUI.Ikon(d.transform, "ic_kanat", 96, new Vector2(x1 - 62, 0)); ucusT = VZUI.Txt(d.transform, "", 66, VZRenk.Kahve, new Vector2(x1 + 44, 2), new Vector2(110, 96));
                cicekIkon = VZUI.Ikon(d.transform, VZLevels.CicekOf(n), 90, new Vector2(x2 - (k ? 104 : 62), 0)); cicekHedef = cicekIkon.rectTransform; cicekT = VZUI.Txt(d.transform, "", 66, VZRenk.Kahve, new Vector2(x2 + (k ? 0 : 44), 2), new Vector2(110, 96));
                if (k) VZUI.Ikon(d.transform, "ic_kovan", 92, new Vector2(x2 + 104, 0));
                madalya = new Image[3]; for (int i = 0; i < 3; i++) madalya[i] = VZUI.Ikon(d.transform, "ic_yildiz", 78, new Vector2(x3 + (i - 1) * 82, 0));
                foreach (float x in new[] { -178f, 178f }) VZUI.Img(d.transform, "px", new Vector2(x, 0), new Vector2(4, 72), VZRenk.H("E6CB92"));
                if (mektup)
                {   // yildiz yerine gizli kelimenin harfleri: serit altinda ayri kart
                    foreach (var m in madalya) m.gameObject.SetActive(false); VZUI.Ikon(d.transform, "ic_mektup", 104, new Vector2(x3 - 86, 0)); VZUI.Sigdir(VZUI.Txt(d.transform, Gizli.Length + "", 66, VZRenk.Kahve, new Vector2(x3 + 28, 2), new Vector2(90, 96)), 30); VZUI.Ikon(d.transform, "hex_bal", 58, new Vector2(x3 + 96, 0));
                    gizliAcik = new bool[Gizli.Length]; gizliAcik[0] = true; gizliK = VZUI.Img(g, "ui_kart", new Vector2(0, -456), new Vector2(900, 118), null, VZUI.Ust).rectTransform; gizliK.name = "GizliKelime"; GizliCiz();
                }
            }
            else
            {
                VZUI.Ikon(d.transform, "ic_bal", 88, new Vector2(-420, 2)); var b = VZUI.Img(d.transform, "ui_bar", new Vector2(-150, 0), new Vector2(430, 60)); nektarDolgu = VZUI.Img(b.transform, "ui_dolgu", Vector2.zero, new Vector2(46, 46), null, new Vector2(0, 0.5f)); nektarDolgu.rectTransform.pivot = new Vector2(0, 0.5f); nektarDolgu.rectTransform.anchoredPosition = new Vector2(7, 0);
                ucusT = VZUI.Txt(b.transform, "", 34, VZRenk.Kahve, new Vector2(0, 1), new Vector2(300, 52)); cicekHedef = nektarDolgu.rectTransform;
                VZUI.Txt(d.transform, VZLoc.T("ss.puan"), 34, VZRenk.KahveAcik, new Vector2(170, 1), new Vector2(150, 60)); puanT = VZUI.Sigdir(VZUI.Txt(d.transform, "0", 62, VZRenk.Kahve, new Vector2(346, 2), new Vector2(200, 92)), 30);
            }
            // kelime hapi
            hap = VZUI.Img(g, "ui_hap", new Vector2(0, -344), new Vector2(900, 104), null, VZUI.Ust); hap.name = "KelimeHap"; hapT = VZUI.Sigdir(VZUI.Txt(hap.transform, "", 56, VZRenk.Kahve, new Vector2(0, 2), new Vector2(830, 92)), 24);
            // tahta
            alan = VZUI.Doldur(VZUI.Kutu(g, "Tahta", Vector2.zero, Vector2.zero), 0, 300, 0, mektup ? 528 : 412); var dok = alan.gameObject.AddComponent<VZDokun>(); dok.color = new Color(0, 0, 0, 0); dok.bas = Bas; dok.surukle = Surukle; dok.birak = Birak;
            karoK = VZUI.Kutu(alan, "Karolar", Vector2.zero, Vector2.zero); cizgiK = VZUI.Kutu(alan, "Cizgiler", Vector2.zero, Vector2.zero); harfK = VZUI.Kutu(alan, "Harfler", Vector2.zero, Vector2.zero); efektK = VZUI.Kutu(alan, "Efektler", Vector2.zero, Vector2.zero);
            goz = new Goz[S.L.N];
            for (int i = 0; i < S.L.N; i++)
            {
                if (S.L.cell[i] == VZCell.Yok) continue; var q = goz[i] = new Goz(); q.karo = VZUI.Img(karoK, "hex_bos", Vector2.zero, Vector2.one); q.karo.name = "K" + i; q.karoRt = q.karo.rectTransform;
                q.ustRt = VZUI.Kutu(harfK, "H" + i, Vector2.zero, Vector2.one); q.sus = VZUI.Img(q.ustRt, "ic_gonca", Vector2.zero, Vector2.one); q.harf = VZUI.Txt(q.ustRt, "", 60, VZRenk.Kahve, Vector2.zero, Vector2.one);
            }
            ari = VZUI.Img(efektK, "ari_uc", Vector2.zero, Vector2.one).rectTransform; ari.name = "Ari";
            // gucler
            int[] kilit = { 1, 2, 6, 12 }; string[] ik = { "ic_geri", "ic_ipucu", "ic_joker", "ic_kanat" }, ad = { "g.geri", "g.ipucu", "g.joker", "g.kanat" }; int bas = sonsuz ? 1 : 0; float ar = sonsuz ? 280 : 250;
            for (int i = bas; i < 4; i++)
            {
                int j = i; float x = (i - bas - (3 - bas) / 2f) * ar; var q = guc[i] = new GucD { bolum = kilit[i], kilit = !sonsuz && VZSave.level < kilit[i], ad = ad[i] };
                q.rt = VZUI.Hex(g, q.kilit ? "gri" : "krem", ik[i], 160, new Vector2(x, 176), () => GucBas(j), VZUI.Alt, q.kilit ? new Color(1, 1, 1, 0.45f) : (Color?)null, 0.6f); q.rt.name = "Guc" + i;
                if (q.kilit) VZUI.Ikon(q.rt, "ic_kilit", 64, new Vector2(0, -4));
                else { q.rozetZ = VZUI.Img(q.rt, "ui_duz", new Vector2(52, 52), new Vector2(60, 56), VZRenk.Yesil); q.rozet = VZUI.Txt(q.rozetZ.transform, "", 36, Color.white, new Vector2(0, 1), new Vector2(110, 52)); q.damla = VZUI.Ikon(q.rozetZ.transform, "ic_bal", 40); }
                VZUI.Kontur(VZUI.Sigdir(VZUI.Txt(g, VZLoc.T(ad[i]), 40, Color.white, new Vector2(x, 62), new Vector2(ar - 20, 60), true, TextAnchor.MiddleCenter, VZUI.Alt), 24), VZRenk.Kahve, 2.5f);
            }
            Yenile(); Hap();
        }

        void GizliCiz() { VZUI.Sil(gizliK); VZGunluk.Harfler(gizliK, Gizli, i => gizliAcik[i], 0, 850, 92); }
        // her ucustan sonra bir harf acilir; kelimeyi oyuncu kendisi yazarsa hepsi acilir
        void GizliIlerlet(string w)
        {
            if (!mektup || GizliBulundu) return; if (w == Gizli) { GizliBulundu = true; for (int i = 0; i < gizliAcik.Length; i++) gizliAcik[i] = true; GizliCiz(); VZAudio.Odul(); VZToast.Show(VZLoc.T("mk.buldun"), 2f); VZParca.Sac(gizliK, Vector2.zero, "ic_bal", 14, 700, 48); for (int i = 0; i < gizliK.childCount; i++) StartCoroutine(VZAnim.Punch(gizliK.GetChild(i), 0.3f, 0.5f)); return; }
            for (int i = 1; i < gizliAcik.Length - 1; i++) if (!gizliAcik[i]) { gizliAcik[i] = true; GizliCiz(); StartCoroutine(VZAnim.Punch(gizliK.GetChild(gizliK.childCount - gizliAcik.Length + i), 0.35f, 0.45f)); return; }
        }

        void Yerlestir()
        {
            var r = alan.rect; if (r.width < 10 || goz == null) return; alanBoy = r.size; int w = S.L.w, h = S.L.h;
            int x0 = 99, x1 = -1, y0 = 99, y1 = -1; for (int i = 0; i < S.L.N; i++) if (goz[i] != null) { int xx = (i % w) * 2 + (i / w & 1); x0 = Mathf.Min(x0, xx); x1 = Mathf.Max(x1, xx); y0 = Mathf.Min(y0, i / w); y1 = Mathf.Max(y1, i / w); }
            float enS = (x1 - x0) / 2f + 1, boyS = (y1 - y0) * 0.866f + 1.1547f; hucre = Mathf.Min((r.width - 56) / enS, (r.height - 30) / boyS, 188f);
            for (int i = 0; i < S.L.N; i++)
            {
                var q = goz[i]; if (q == null) continue; float gx = (i % w) + (i / w & 1) * 0.5f, gy = i / w; q.yer = new Vector2((gx - (x0 + x1) / 4f) * hucre, -(gy - (y0 + y1) / 2f) * hucre * 0.866f);
                float s = hucre / 200f; q.karoRt.anchoredPosition = q.yer + new Vector2(0, -4 * s); q.karoRt.sizeDelta = new Vector2(224, 256) * s; q.ustRt.anchoredPosition = q.yer; q.ustRt.sizeDelta = Vector2.one * hucre; Ciz(i);
            }
            ari.sizeDelta = Vector2.one * hucre * 0.64f; ari.anchoredPosition = AriYer(S.ari); CizgiCiz();
        }
        Vector2 AriYer(int i) => goz[i].yer + new Vector2(hucre * 0.2f, hucre * 0.24f);

        void Ciz(int i)
        {
            var q = goz[i]; if (q == null) return; bool sec = yol.Contains(i) && yol.Count > 1, aribu = S.ari == i; string k;
            if (S.kapali[i]) k = "hex_mum"; else if (sec) k = "hex_secili"; else if (aribu) k = "hex_ari"; else if (S.dolu[i]) k = "hex_bal"; else if (ipucu.Contains(i)) k = "hex_joker"; else k = "hex_bos";
            q.karo.sprite = VZArt.Get(k); bool ac = secMod < 0 || Hedef(i); q.karo.color = ac ? Color.white : new Color(0.62f, 0.62f, 0.62f, 1);
            var oz = S.ozel[i]; bool joker = S.harf[i] == '*'; string sus = joker ? "ic_joker" : oz == VZOzel.Cicek ? (sonsuz ? "c_unutmabeni" : VZLevels.CicekOf(n)) : oz == VZOzel.Gonca ? "ic_gonca" : oz == VZOzel.Zambak ? "ic_zambak" : oz == VZOzel.Gece ? (S.GeceAcik ? "c_unutmabeni" : "ic_gece0") : S.L.ozel[i] == VZOzel.Kovan ? "ic_kovan" : null;
            if (S.kapali[i] && joker) sus = null;
            q.sus.gameObject.SetActive(sus != null); if (sus != null) q.sus.sprite = VZArt.Get(sus);
            bool alt = sus != null && !joker; q.sus.rectTransform.sizeDelta = Vector2.one * hucre * (joker ? 0.72f : oz == VZOzel.Zambak ? 0.56f : 0.5f); q.sus.rectTransform.anchoredPosition = new Vector2(0, joker ? 0 : S.kapali[i] ? 0 : -hucre * 0.25f);
            q.harf.text = joker || S.kapali[i] ? "" : S.harf[i].ToString(); q.harf.fontSize = Mathf.RoundToInt(hucre * (alt ? 0.46f : 0.56f)); q.harf.rectTransform.sizeDelta = Vector2.one * hucre; q.harf.rectTransform.anchoredPosition = new Vector2(0, alt ? hucre * 0.19f : hucre * 0.02f);
            if (aribu) { q.harf.fontSize = Mathf.RoundToInt(hucre * 0.46f); q.harf.rectTransform.anchoredPosition = new Vector2(-hucre * 0.17f, -hucre * 0.15f); if (alt) q.sus.gameObject.SetActive(false); }
            q.harf.color = sec ? VZRenk.H("1F4A06") : aribu ? VZRenk.H("0E4766") : S.dolu[i] ? VZRenk.H("7A430A", 0.42f) : VZRenk.Kahve; if (secMod >= 0 && !ac) q.harf.color = VZRenk.A(q.harf.color, 0.4f);
        }
        void HepsiniCiz() { for (int i = 0; i < goz.Length; i++) Ciz(i); }

        void CizgiCiz()
        {
            IList<int> y = yol.Count > 1 ? yol : ipucuYol; bool ip = yol.Count <= 1; int m = y == null ? 0 : y.Count - 1;
            for (int i = 0; i < Mathf.Max(m, cizgi.Count); i++)
            {
                if (i >= cizgi.Count) { var im = VZUI.Img(cizgiK, "ui_duz", Vector2.zero, Vector2.one); cizgi.Add(im); }
                var c = cizgi[i]; c.gameObject.SetActive(i < m); if (i >= m) continue; Vector2 a = goz[y[i]].yer, b = goz[y[i + 1]].yer, d = b - a;
                c.rectTransform.anchoredPosition = (a + b) / 2; c.rectTransform.sizeDelta = new Vector2(d.magnitude, hucre * 0.17f); c.pixelsPerUnitMultiplier = 84f / Mathf.Max(1, hucre * 0.17f); c.rectTransform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg); c.color = ip ? VZRenk.H("F08A00", 0.55f) : VZRenk.H("2F8A10", 0.55f);
            }
        }

        public void Yenile()
        {
            balT.text = VZSave.bal.ToString();
            if (!sonsuz)
            {
                ucusT.text = S.Kalan.ToString(); ucusT.color = S.Kalan <= 1 && !S.Kazandi ? VZRenk.Kirmizi : VZRenk.Kahve; cicekT.text = S.kalanCicek.ToString();
                int y = VZState.Yildiz(Mathf.Max(1, S.ucus + (S.Kazandi ? 0 : 1)), S.L.par, S.L.limit); for (int i = 0; i < 3; i++) madalya[i].sprite = VZArt.Get(i < y ? "ic_yildiz" : "ic_yildiz0");
            }
            else { ucusT.text = VZLoc.T("ss.nektar") + " " + nektar; nektarDolgu.rectTransform.sizeDelta = new Vector2(Mathf.Clamp(416f * nektar / NektarAzami, 46, 416), 46); nektarDolgu.enabled = nektar > 0; puanT.text = puan.ToString(); }
            for (int i = 0; i < 4; i++)
            {
                var q = guc[i]; if (q == null || q.kilit) continue; int c = i == 0 ? geriHak : VZSave.Guc(i - 1), f = i == 0 ? GeriFiyat : GucFiyat[i - 1]; bool para = c <= 0;
                q.rozet.text = para ? f.ToString() : c.ToString(); q.damla.gameObject.SetActive(para); q.rozetZ.color = secMod == i ? VZRenk.Kirmizi : para ? VZRenk.BalKoyu : VZRenk.Yesil;
                q.rozetZ.rectTransform.sizeDelta = new Vector2(para ? 104 : Mathf.Max(56, 26 + 24 * q.rozet.text.Length), 56);
                if (para) VZUI.Sira(q.rozetZ.transform, 2, 1, 0, q.damla, q.rozet); else { q.rozet.rectTransform.anchoredPosition = new Vector2(0, 1); }
            }
        }

        void Hap(string s = null, int renk = 0)
        {
            hap.sprite = VZArt.Get(renk == 1 ? "ui_btn_yesil" : renk == 2 ? "ui_btn_amber" : "ui_hap"); hapT.rectTransform.anchoredPosition = new Vector2(0, renk == 0 ? 2 : 6); hapT.color = renk == 1 ? Color.white : VZRenk.Kahve;
            if (s == null)
            {
                if (secMod == 2) s = VZLoc.T("g.jokerSec"); else if (secMod == 3) s = VZLoc.T("g.kanatSec"); else if (ipucuKelime != null) s = ipucuKelime;
                else s = !sonsuz && S.kovanli && S.kalanCicek == 0 && !S.Kazandi ? VZLoc.T("oyun.kovan") : VZLoc.F("oyun.basla", S.BasHarf); hapT.fontSize = 44; hapT.resizeTextMaxSize = ipucuKelime != null && secMod < 0 ? 60 : 44;
            }
            else hapT.resizeTextMaxSize = hapT.fontSize = 60; hapT.text = s;
        }

        IEnumerator Giris()
        {
            mesgul = true; yield return null; Yerlestir();
            if (!VZSave.reduceMotion && !VZDebugTour.Wanted)
            {
                foreach (var q in goz) if (q != null) { q.karoRt.localScale = q.ustRt.localScale = Vector3.zero; } ari.localScale = Vector3.zero;
                float top = alanBoy.y / 2; yield return VZAnim.Run(0.55f, t => { foreach (var q in goz) if (q != null) { float g = Mathf.Clamp01((t * 0.55f - (top - q.yer.y) / alanBoy.y * 0.3f) / 0.24f); q.karoRt.localScale = q.ustRt.localScale = Vector3.one * Mathf.Max(0, VZAnim.OutBack(g)); } });
                VZAudio.Play("sfx_ucus", 0.6f); Vector2 h = AriYer(S.ari); yield return VZAnim.Run(0.4f, t => { ari.localScale = Vector3.one; ari.anchoredPosition = h + new Vector2(-700, 420) * (1 - VZAnim.OutCubic(t)); });
            }
            HepsiniCiz(); mesgul = false;
            if (!sonsuz && !VZDebugTour.VideoMode) Ogret();
        }
        void Ogret()
        {
            if (mektup) { if (!VZSave.Ogrendi(20)) { mesgul = true; VZPaneller.Ogretici("ic_mektup", VZLoc.T("og.mektup"), () => { VZSave.OgrendiYaz(20); mesgul = false; }); } return; }
            int[] b = { 1, 2, 3, 9, 21, 36, 56, 81, 141 }; string[] ik = { "ari_selam", "ic_kanat", "ari_dusun", "hex_mum", "ic_gonca", "ic_joker", "ic_kovan", "ic_zambak", "c_unutmabeni" };
            for (int i = 0; i < b.Length; i++) if (n == b[i] && !VZSave.Ogrendi(i)) { int j = i; mesgul = true; VZPaneller.Ogretici(ik[i], VZLoc.T("og." + b[i]), () => { VZSave.OgrendiYaz(j); mesgul = false; Goster(); }); return; }
            Goster();
        }
        // zincir kurali gorerek ogrenilir: 1. bolumde her kelimenin yolu, 2. ve 3. bolumde oyuncu duralarsa
        void Goster() { if (!mektup && n <= 3 && VZSave.level <= n) StartCoroutine(ParmakGoster(n == 1 ? 1.4f : 7f)); }
        // ilk bolumler: siradaki kelimenin yolunda gezen isik (simdiki durumdan hesaplanir, ipucu hakki harcamaz)
        IEnumerator ParmakGoster(float bekle)
        {
            var isik = VZUI.Img(efektK, "fx_isik", Vector2.zero, Vector2.one * hucre * 1.1f, VZRenk.H("5FAF26", 0.85f)).rectTransform; isik.gameObject.SetActive(false);
            int son = -1; float bos = 0; int[] y = null;
            while (!Bitti && S.kalanCicek > 0)
            {
                if (S.ucus != son) { son = S.ucus; bos = 0; y = son == 0 ? S.L.cozum[0] : IpucuBul(out _); }
                if (suruk || mesgul || y == null) { bos = 0; yield return null; continue; }
                bos += VZTime.Dt; if (bos < (n == 1 && son == 0 ? 0 : bekle)) { yield return null; continue; }
                isik.anchoredPosition = goz[y[0]].yer; isik.gameObject.SetActive(true);
                for (int k = 0; k < y.Length - 1 && !suruk && !mesgul && S.ucus == son; k++) { Vector2 a = goz[y[k]].yer, b = goz[y[k + 1]].yer; yield return VZAnim.Run(0.34f, t => isik.anchoredPosition = Vector2.Lerp(a, b, VZAnim.InOutCubic(t))); }
                isik.gameObject.SetActive(false); yield return VZTime.Wait(0.6f);
            }
            Destroy(isik.gameObject);
        }

        // ---------------- dokunma ----------------
        Vector2 sonP;
        int GozBul(Vector2 p, float k = 0.47f) { int en = -1; float ed = hucre * k; for (int i = 0; i < goz.Length; i++) if (goz[i] != null) { float d = Vector2.Distance(p, goz[i].yer); if (d < ed) { ed = d; en = i; } } return en; }
        void Bas(Vector2 p)
        {
            if (mesgul || Bitti || hucre <= 0) return; int i = GozBul(p, 0.56f);
            if (secMod >= 0) { if (i >= 0) Sec(i); return; }
            suruk = true; sonP = p; yol.Clear(); yol.Add(S.ari); if (i < 0) { Tazele(); return; }
            if (i != S.ari) { if (S.KomsuMu(S.ari, i)) Ekle(i); else { suruk = false; yol.Clear(); Hap(VZLoc.T(S.kapali[i] ? "h.mum" : "h.baslangic"), 2); hapT.resizeTextMaxSize = 40; StartCoroutine(VZAnim.Punch(goz[S.ari].karoRt, 0.18f)); return; } }
            Tazele();
        }
        void Surukle(Vector2 p)
        {
            if (!suruk || mesgul) return; float d = Vector2.Distance(p, sonP); int m = Mathf.Max(1, Mathf.CeilToInt(d / (hucre * 0.2f)));
            bool deg = false; for (int k = 1; k <= m; k++) { int i = GozBul(Vector2.Lerp(sonP, p, k / (float)m), 0.42f); if (i >= 0 && Ekle(i)) deg = true; } sonP = p; if (deg) Tazele();
        }
        bool Ekle(int i)
        {
            int son = yol[yol.Count - 1]; if (i == son) return false;
            if (yol.Count >= 2 && yol[yol.Count - 2] == i) { yol.RemoveAt(yol.Count - 1); VZAudio.Harf(yol.Count - 1); return true; }
            if (yol.Contains(i) || !S.Gecilir(i) || !S.KomsuMu(son, i) || yol.Count >= 10) return false;
            yol.Add(i); VZAudio.Harf(yol.Count - 1); VZHaptics.Play(VZHaptics.Kind.Light); if (!VZSave.reduceMotion) { StartCoroutine(VZAnim.Punch(goz[i].karoRt, 0.12f, 0.2f)); StartCoroutine(VZAnim.Punch(goz[i].ustRt, 0.12f, 0.2f)); } return true;
        }
        void Tazele()
        {
            HepsiniCiz(); CizgiCiz(); if (yol.Count < 2) { Hap(); return; }
            var h = S.Denetle(yol, kabul, out string w); string ham = S.Ham(yol).Replace('*', '?'); if (h == VZHata.Yok) Hap(w, 1); else if (h == VZHata.GoncaKisa || h == VZHata.KovanErken || h == VZHata.Tekrar || h == VZHata.ZambakKon || h == VZHata.GeceKapali) Hap(w, 2); else Hap(ham);
        }
        void Birak()
        {
            if (!suruk) { if (!mesgul && secMod < 0 && !Bitti) StartCoroutine(VZAnim.Delay(1.1f, () => { if (!suruk && !mesgul && yol.Count == 0) Hap(); })); return; }
            suruk = false; if (mesgul) return; if (yol.Count < 2) { yol.Clear(); Tazele(); return; }
            var h = S.Denetle(yol, kabul, out string w);
            if (h == VZHata.Yok) { StartCoroutine(Uc(yol.ToArray(), w)); return; }
            string m = h == VZHata.Kisa ? VZLoc.T("h.kisa") : h == VZHata.SozlukteYok ? VZLoc.F("h.yok", S.Ham(yol).Replace('*', '?')) : h == VZHata.Tekrar ? VZLoc.F("h.tekrar", w) : VZLoc.T(h == VZHata.GoncaKisa ? "h.gonca" : h == VZHata.ZambakKon ? "h.zambak" : h == VZHata.GeceKapali ? "h.gece" : "h.kovan");
            StartCoroutine(Yanlis(m));
        }
        IEnumerator Yanlis(string m)
        {
            mesgul = true; VZAudio.Error(); VZHaptics.Play(VZHaptics.Kind.Error); foreach (int i in yol) goz[i].karo.sprite = VZArt.Get("hex_hata"); Hap(m, 2); hapT.resizeTextMaxSize = 42; Vector2 a = hap.rectTransform.anchoredPosition;
            yield return VZAnim.Run(0.3f, t => hap.rectTransform.anchoredPosition = a + new Vector2(VZSave.reduceMotion ? 0 : Mathf.Sin(t * 28) * 16 * (1 - t), 0)); hap.rectTransform.anchoredPosition = a; yol.Clear(); HepsiniCiz(); CizgiCiz(); mesgul = false;
            yield return VZTime.Wait(1.5f); if (!suruk && !mesgul && yol.Count == 0 && hapT.text == m) Hap();
        }

        // ---------------- ucus ----------------
        public IEnumerator Uc(int[] y, string w)
        {
            mesgul = true; yol.Clear(); yol.AddRange(y); HepsiniCiz(); CizgiCiz(); Hap(w, 1); foreach (var c in cizgi) if (c.gameObject.activeSelf) c.color = VZRenk.H("2F8A10", 0.35f);
            VZAudio.Play("sfx_ucus", 0.7f, 0.06f); VZHaptics.Play(VZHaptics.Kind.Medium); int kovanGoz = -1; for (int i = 0; i < S.L.N; i++) if (S.L.ozel[i] == VZOzel.Kovan) kovanGoz = i;
            var h = S.Uc(y, w); ipucu.Clear(); ipucuYol = null; ipucuKelime = null; float ad = VZSave.reduceMotion ? 0.05f : 0.095f; int cs = 0; yol.Clear();
            for (int k = 1; k < y.Length; k++)
            {
                int i = y[k]; Vector2 a = ari.anchoredPosition, b = AriYer(i); ari.localScale = new Vector3(b.x < a.x - 1 ? -1 : 1, 1, 1); yield return VZAnim.Run(ad, t => ari.anchoredPosition = Vector2.Lerp(a, b, t) + new Vector2(0, Mathf.Sin(t * Mathf.PI) * hucre * 0.12f));
                int on = y[k - 1]; Ciz(on); if (k > 0) StartCoroutine(VZAnim.Punch(goz[on].karoRt, 0.14f, 0.25f)); Ciz(i); VZParca.Sac(efektK, goz[i].yer, "ic_bal", 2, 260, hucre * 0.2f);
                if (h.cicek.Contains(i)) { VZAudio.Play("sfx_cicek", 0.8f, 0, 1 + 0.12f * cs++); StartCoroutine(CicekUcur(i, S.L.ozel[i])); }
                foreach (int m in h.mum) if (S.KomsuMu(m, i) && goz[m] != null && goz[m].karo.sprite == VZArt.Get("hex_mum")) { VZAudio.Play("sfx_mum", 0.8f); Ciz(m); StartCoroutine(VZAnim.Punch(goz[m].karoRt, 0.2f)); VZParca.Sac(efektK, goz[m].yer, "fx_yaprak", 6, 420, hucre * 0.18f, VZRenk.H("CF9743"), VZRenk.H("9A6521")); }
            }
            ari.localScale = Vector3.one; HepsiniCiz(); CizgiCiz(); KelimeYaz(w); if (sonsuz) yield return SonsuzUcus(h, w); Yenile(); mesgul = false; Hap();
            if (sonsuz) { if (nektar <= 0) SonsuzBitti(); yield break; }
            VZSave.kavanoz += w.Length; GizliIlerlet(w);
            if (S.Kazandi) { StartCoroutine(Kazan(kovanGoz)); yield break; }
            if (S.Bitti) { Bitti = true; yield return VZTime.Wait(0.5f); VZAudio.Fail(); VZPaneller.Kaybettin(this); yield break; }
            if (!S.KelimeVar(kabul)) { VZToast.Show(VZLoc.T("cikmaz"), 2.6f); if (guc[0] != null) StartCoroutine(VZAnim.Punch(guc[0].rt, 0.25f, 0.6f)); }
        }
        IEnumerator CicekUcur(int i, VZOzel tur)
        {
            var im = VZUI.Img(efektK, sonsuz ? "c_unutmabeni" : VZLevels.CicekOf(n), goz[i].yer, Vector2.one * hucre * 0.6f); VZParca.Sac(efektK, goz[i].yer, "fx_yaprak", 7, 480, hucre * 0.16f, VZRenk.H("FFFFFF"), VZRenk.H("FFD75A"), VZRenk.H("8FD64A"));
            Vector2 a = goz[i].yer, b = efektK.InverseTransformPoint(cicekHedef.position); yield return VZAnim.Run(0.16f, t => im.rectTransform.localScale = Vector3.one * (1 + 0.7f * VZAnim.OutBack(t)));
            yield return VZAnim.Run(0.5f, t => { float e = t * t * (3 - 2 * t); im.rectTransform.anchoredPosition = Vector2.Lerp(a, b, e) + new Vector2(Mathf.Sin(t * Mathf.PI) * -90, 0); im.rectTransform.localScale = Vector3.one * Mathf.Lerp(1.7f, 0.9f, t); }); Destroy(im.gameObject); if (!sonsuz) StartCoroutine(VZAnim.Punch(cicekHedef, 0.3f)); Yenile();
        }
        void KelimeYaz(string w)
        {
            var k = VZSave.Kelimeler(); if (k.Add(w)) { } VZSave.toplamKelime++;
            if (w.Length > VZSave.enUzun.Length) { bool ilk = VZSave.enUzun.Length == 0; VZSave.enUzun = w; if (!ilk && w.Length >= 6 && !VZDebugTour.VideoMode) VZToast.Show(VZLoc.F("enuzun", w), 1.6f); }
        }

        IEnumerator Kazan(int kovan)
        {
            if (mektup) { Bitti = true; mesgul = true; VZAudio.Win(); VZHaptics.Play(VZHaptics.Kind.Success); ari.GetComponent<Image>().sprite = VZArt.Get("ari_sevinc"); Hap(VZLoc.T("kz.baslik2"), 1); yield return VZTime.Wait(0.9f); VZGunluk.MektupKazandin(this); yield break; }
            Bitti = true; mesgul = true; int y = VZState.Yildiz(S.ucus, S.L.par, S.L.limit), once = VZSave.Yildiz(n); bool ilk = once == 0; bool zor = n % 10 == 0 && n > 5;
            int od = ilk ? 10 + 5 * y + (zor ? 10 : 0) : y > once ? 5 * (y - once) + 3 : 3; VZSave.YildizYaz(n, y); VZSave.bal += od; if (n >= VZSave.level) VZSave.level = n + 1; VZSave.Save(); VZSave.PushCloud(); VZAudio.Win(); VZHaptics.Play(VZHaptics.Kind.Success);
            ari.GetComponent<Image>().sprite = VZArt.Get("ari_sevinc"); Hap(VZLoc.T("kz.baslik" + (y - 1)), 1); for (int i = 0; i < 3; i++) VZParca.Sac(efektK, new Vector2(UnityEngine.Random.Range(-300, 300), 200), "fx_yaprak", 14, 900, 34, VZRenk.H("FFFFFF"), VZRenk.H("FF9EC4"), VZRenk.H("FFD75A"), VZRenk.H("8FD64A"), VZRenk.H("7CC9F2"));
            yield return VZAnim.Run(0.9f, t => { foreach (var q in goz) if (q != null) { float d = Vector2.Distance(q.yer, goz[S.ari].yer) / hucre; float e = Mathf.Clamp01((t * 9 - d) / 1.6f); q.karoRt.localScale = Vector3.one * (1 + (VZSave.reduceMotion ? 0 : 0.14f) * Mathf.Sin(e * Mathf.PI)); } });
            yield return VZTime.Wait(0.35f); VZPaneller.Kazandin(this, y, od, ilk && n % VZLevels.BolgeBoy == 0);
        }
        public void UcusEkle(int k) { S.sinir += k; Bitti = false; Yenile(); Hap(); StartCoroutine(VZAnim.Punch(ucusIkon.transform, 0.35f, 0.5f)); if (!S.KelimeVar(kabul)) VZToast.Show(VZLoc.T("cikmaz"), 2.6f); }
        public bool EkVideoVar { get => !ekUcusVideo; set => ekUcusVideo = !value; }

        // ---------------- gucler ----------------
        bool Hedef(int i) => S.Gecilir(i) && S.harf[i] != '*' && (secMod != 3 || S.ozel[i] != VZOzel.Kovan);
        void GucBas(int i)
        {
            if (mesgul || Bitti) return; var q = guc[i]; if (q.kilit) { VZToast.Show(VZLoc.F("g.kilit", q.bolum)); return; }
            if (secMod >= 0) { bool ayni = secMod == i; secMod = -1; HepsiniCiz(); Yenile(); Hap(); if (ayni) return; }
            if (i == 0) { Geri(); return; } if (i == 1) { Ipucu(); return; }
            if (VZSave.Guc(i - 1) <= 0 && VZSave.bal < GucFiyat[i - 1]) { BalYok(); return; }
            secMod = i; HepsiniCiz(); Yenile(); Hap();
        }
        void BalYok() { VZToast.Show(VZLoc.T("balYok")); VZDukkan.Ac(); }
        bool Ode(int i) { yardimli = true; if (VZSave.Guc(i) > 0) { VZSave.Guc(i, -1); return true; } if (VZSave.bal >= GucFiyat[i]) { VZSave.bal -= GucFiyat[i]; VZOlay.Harcadi(GucFiyat[i], "helper" + i); VZAudio.Coin(); return true; } yardimli = false; BalYok(); return false; }
        void Sec(int i)
        {
            if (!Hedef(i)) { VZAudio.Error(); return; } int m = secMod; secMod = -1; if (!Ode(m - 1)) { HepsiniCiz(); Yenile(); Hap(); return; } ipucu.Clear(); ipucuYol = null; ipucuKelime = null;
            if (m == 2) { S.Joker(i); VZAudio.Play("sfx_cicek", 0.8f); VZParca.Sac(efektK, goz[i].yer, "fx_yaprak", 10, 420, hucre * 0.16f, VZRenk.H("FFD75A"), VZRenk.H("FFF3A8")); HepsiniCiz(); StartCoroutine(VZAnim.Punch(goz[i].karoRt, 0.25f)); Son(); }
            else StartCoroutine(KanatUc(i));
        }
        void Son() { VZSave.Save(); Yenile(); Hap(); CizgiCiz(); }
        IEnumerator KanatUc(int i)
        {
            mesgul = true; int eski = S.ari; var h = S.Kanat(i); VZAudio.Play("sfx_ucus", 0.8f); HepsiniCiz(); CizgiCiz(); Vector2 a = ari.anchoredPosition, b = AriYer(i); ari.localScale = new Vector3(b.x < a.x ? -1 : 1, 1, 1);
            yield return VZAnim.Run(0.5f, t => ari.anchoredPosition = Vector2.Lerp(a, b, VZAnim.InOutCubic(t)) + new Vector2(0, Mathf.Sin(t * Mathf.PI) * hucre * 0.8f)); ari.localScale = Vector3.one;
            foreach (int c in h.cicek) { VZAudio.Play("sfx_cicek", 0.8f); StartCoroutine(CicekUcur(c, S.L.ozel[c])); if (sonsuz) { nektar = Mathf.Min(NektarAzami, nektar + 1); puan += 15; } } if (h.mum.Count > 0) VZAudio.Play("sfx_mum", 0.8f);
            if (sonsuz) YenidenEk(new[] { eski }); HepsiniCiz(); mesgul = false; Son(); if (!sonsuz && S.Kazandi) StartCoroutine(Kazan(-1)); else if (!S.KelimeVar(kabul)) VZToast.Show(VZLoc.T("cikmaz"), 2.6f);
        }
        void Geri()
        {
            if (S.gecmis.Count == 0) { VZToast.Show(VZLoc.T("g.geriYok")); return; }
            var sonH = S.gecmis[S.gecmis.Count - 1];   // guc kullanimi geri alinirsa guc de geri gelir (hak harcanmaz)
            if (sonH.jokerGoz >= 0 || sonH.kanat) { VZSave.Guc(sonH.kanat ? 2 : 1, 1); GeriAl(); return; }
            if (geriHak > 0) geriHak--; else if (VZSave.bal >= GeriFiyat) { VZSave.bal -= GeriFiyat; VZOlay.Harcadi(GeriFiyat, "undo"); VZAudio.Coin(); }
            else if (VZAds.RewardedReady) { VZAds.ShowRewarded(ok => { if (ok) { geriHak += 3; Yenile(); } }, "undo"); return; } else { BalYok(); return; }
            GeriAl();
        }
        public void GeriAl()
        {
            S.Geri(); Bitti = false; ipucu.Clear(); ipucuYol = null; ipucuKelime = null; yol.Clear(); VZToast.Gizle(); VZAudio.Play("sfx_ucus", 0.5f, 0, 0.8f); HepsiniCiz(); Son(); StartCoroutine(AriDon());
        }
        IEnumerator AriDon() { mesgul = true; Vector2 a = ari.anchoredPosition, b = AriYer(S.ari); ari.localScale = new Vector3(b.x < a.x ? -1 : 1, 1, 1); yield return VZAnim.Run(0.25f, t => ari.anchoredPosition = Vector2.Lerp(a, b, VZAnim.OutCubic(t))); ari.localScale = Vector3.one; mesgul = false; }

        // Ipucu her zaman SU ANKI durumdan hesaplanir (geri aldiktan sonra eski cevap kalmaz)
        void Ipucu()
        {
            if (ipucuYol != null) { Hap(); return; }
            if (VZSave.Guc(0) <= 0 && VZSave.bal < GucFiyat[0]) { BalYok(); return; }
            var y = sonsuz ? SonsuzIpucu() : IpucuBul(out int geri); if (!sonsuz && y == null) { IpucuBul(out int g2); if (g2 > 0) VZToast.Show(g2 >= S.gecmis.Count ? VZLoc.T("ip.bastan") : VZLoc.F("ip.geri", g2), 2.8f); else { if (!S.KelimeVar(kabul)) VZToast.Show(VZLoc.T("cikmaz"), 2.6f); else VZToast.Show(VZLoc.T("ip.bastan"), 2.6f); } if (guc[0] != null) StartCoroutine(VZAnim.Punch(guc[0].rt, 0.25f, 0.6f)); return; }
            if (y == null) { VZToast.Show(VZLoc.T("cikmaz"), 2.4f); return; }
            if (!Ode(0)) return; ipucuYol = new List<int>(y); ipucu.Clear(); for (int i = 1; i < y.Length; i++) ipucu.Add(y[i]); ipucuKelime = S.Kelime(y, kabul); VZAudio.Odul(); HepsiniCiz(); Son(); StartCoroutine(IpucuDalga(y));
        }
        IEnumerator IpucuDalga(int[] y) { foreach (int i in y) { if (ipucuYol == null) yield break; StartCoroutine(VZAnim.Punch(goz[i].karoRt, 0.2f, 0.3f)); StartCoroutine(VZAnim.Punch(goz[i].ustRt, 0.2f, 0.3f)); yield return VZTime.Wait(0.09f); } }
        // geri = 0: buradan cozum var; geri > 0: bu kadar ucus geri alininca cozum var
        public int[] IpucuBul(out int geri)
        {
            geri = 0; var c = S.L.cozum; int k = S.gecmis.Count; bool onde = k < c.Count && S.Kalan >= c.Count - k; for (int i = 0; i < k && onde; i++) onde = !S.gecmis[i].kanat && S.gecmis[i].jokerGoz < 0 && S.gecmis[i].yol.SequenceEqual(c[i]);
            if (onde && S.Denetle(c[k], kabul, out _) == VZHata.Yok) return c[k];
            var r = CozDene(S); if (r != null) return r[0];
            var t = new VZState(S.L) { sinir = S.sinir }; var ara = new List<VZState>(); foreach (var h in S.gecmis) { ara.Add(t.Kopya()); if (h.jokerGoz >= 0) t.Joker(h.jokerGoz); else if (h.kanat) t.Kanat(h.yol[1]); else t.Uc(h.yol, h.kelime); }
            for (int i = ara.Count - 1; i >= 0; i--) if (i == 0 || CozDene(ara[i]) != null) { geri = ara.Count - i; return null; }
            return null;
        }
        static List<int[]> CozDene(VZState s) => s.Kalan <= 0 ? null : s.Coz(VZLevels.Yaygin, 16, s.Kalan, 40) ?? s.Coz(VZLevels.Kabul, 14, s.Kalan, 40);

        public void Duraklat() { if (Bitti && !sonsuz) return; if (VZApp.I.ModalRoot.childCount > 0) return; VZPaneller.Duraklat(this); }

        // ---------------- Uzun Ucus (bitmeyen cayir) ----------------
        VZLevel SonsuzAlan()
        {
            var v = new VZLevel { id = 0, w = 6, h = 7, limit = 9999, par = 9999 }; v.harf = new char[v.N]; v.cell = new VZCell[v.N]; v.ozel = new VZOzel[v.N]; v.start = 20; for (int i = 0; i < v.N; i++) { v.cell[i] = VZCell.Normal; v.harf[i] = RastHarf(); }
            foreach (int i in new[] { 3, 13, 28, 39 }) v.ozel[i] = VZOzel.Cicek;
            for (int d = 0; d < 60; d++) { var s = new VZState(v); if (s.Kelimeler(VZLevels.Yaygin, 40).Count >= 8) break; for (int i = 0; i < v.N; i++) v.harf[i] = RastHarf(); } return v;
        }
        static string torba, torbaDil; char RastHarf()
        {
            if (torba == null || torbaDil != VZSave.lang) { torbaDil = VZSave.lang; var sb = new System.Text.StringBuilder(); var y = VZLevels.Yaygin; for (int i = 0; i < y.Count; i += 3) sb.Append(y[i]); torba = sb.ToString(); }
            char c; do c = torba[rs.Next(torba.Length)]; while (c == 'Ğ' || c == 'J' && rs.Next(3) > 0); return c;
        }
        void YenidenEk(int[] gozler)
        {
            foreach (int i in gozler) if (i != S.ari) { S.dolu[i] = false; S.harf[i] = RastHarf(); }
            for (int d = 0; d < 40 && S.Kelimeler(VZLevels.Yaygin, 12).Count < 6; d++) foreach (int i in gozler) if (i != S.ari) S.harf[i] = RastHarf();
            if (S.Kelimeler(VZLevels.Yaygin, 6).Count < 3) KelimeEk();   // hala dar ise arinin onune yaygin bir kelime ek
            int say = S.ozel.Count(o => o == VZOzel.Cicek); for (int d = 0; d < 80 && say < 4; d++) { int i = rs.Next(S.L.N); if (S.dolu[i] || S.ozel[i] != VZOzel.Yok || S.KomsuMu(S.ari, i)) continue; S.ozel[i] = S.L.ozel[i] = VZOzel.Cicek; S.kalanCicek++; say++; }
        }
        // arinin harfiyle baslayan yaygin bir kelimeyi bos gozlere doser; o harfle yaygin kelime yoksa arinin harfini degistirir
        void KelimeEk()
        {
            for (int tur = 0; tur < 4; tur++)
            {
                var d = VZLevels.Yaygin; var sb = new System.Text.StringBuilder(); sb.Append(S.BasHarf); int p = d.Prefix(sb); var aday = new List<string>();
                if (p >= 0) for (int i = p; i < d.Count && d[i][0] == sb[0]; i++) if (d[i].Length <= 6 && !S.kullanilan.Contains(d[i])) aday.Add(d[i]);
                for (int t = 0; t < 60 && aday.Count > 0; t++)
                {
                    string w = aday[rs.Next(aday.Count)]; var y = new List<int> { S.ari };
                    while (y.Count < w.Length) { var k = Enumerable.Range(0, 6).Select(j => VZState.Komsu(S.L.w, S.L.h, y[y.Count - 1], j)).Where(j => S.Gecilir(j) && !y.Contains(j)).ToList(); if (k.Count == 0) break; y.Add(k[rs.Next(k.Count)]); }
                    if (y.Count < w.Length) continue; for (int i = 1; i < y.Count; i++) S.harf[y[i]] = w[i]; return;
                }
                S.harf[S.ari] = RastHarf();
            }
        }
        int Bedel => 1 + ucusSay / 18;
        IEnumerator SonsuzUcus(VZHamle h, string w)
        {
            int b0 = Bedel; ucusSay++; int kaz = (w.Length >= 7 ? 3 : w.Length == 6 ? 2 : w.Length == 5 ? 1 : 0) + h.cicek.Count; nektar = Mathf.Min(NektarAzami, nektar - b0 + kaz); int p = w.Length * w.Length + 15 * h.cicek.Count; puan += p; if (w.Length > enUzun.Length) enUzun = w;
            var pt = VZUI.Kontur(VZUI.Txt(efektK, "+" + p, 64, VZRenk.H("FFE27A"), goz[S.ari].yer + new Vector2(0, hucre), new Vector2(300, 90)), VZRenk.Kahve, 3); StartCoroutine(VZAnim.Run(0.9f, t => { if (pt == null) return; pt.rectTransform.anchoredPosition += new Vector2(0, 2); pt.color = VZRenk.A(pt.color, 1 - t * t); if (t >= 1) Destroy(pt.gameObject); }));
            Yenile(); yield return VZTime.Wait(0.12f); var ol = h.yol.Where(i => i != S.ari).ToArray(); YenidenEk(ol);
            yield return VZAnim.Run(0.14f, t => { foreach (int i in ol) goz[i].karoRt.localScale = goz[i].ustRt.localScale = new Vector3(1 - t, 1, 1); }); HepsiniCiz(); yield return VZAnim.Run(0.2f, t => { foreach (int i in ol) goz[i].karoRt.localScale = goz[i].ustRt.localScale = new Vector3(VZAnim.OutBack(t), 1, 1); });
            if (Bedel > b0) VZToast.Show(VZLoc.F("ss.zor", Bedel), 1.8f); HepsiniCiz();
        }
        int[] SonsuzIpucu() { int[] en = null; float ep = -1; foreach (var y in S.Kelimeler(VZLevels.Yaygin, 4000)) { float p = y.Length * y.Length + 22 * y.Count(i => S.ozel[i] == VZOzel.Cicek); if (p > ep) { ep = p; en = y; } } return en; }
        void SonsuzBitti()
        {
            Bitti = true; mesgul = true; VZAudio.Fail(); bool rekor = puan > VZSave.sonsuzRekor; int od = Mathf.Min(80, puan / 20); 
            VZPaneller.SonsuzSon(puan, S.kullanilan.Count, enUzun, rekor, od, !canVideo && VZAds.RewardedReady, () => { canVideo = true; nektar += 5; Bitti = false; mesgul = false; Yenile(); Hap(); });
        }
        public void SonsuzKaydet() { VZSave.sonsuzOyun++; if (puan > VZSave.sonsuzRekor) VZSave.sonsuzRekor = puan; VZSave.bal += Mathf.Min(80, puan / 20); VZSave.Save(); }

        public bool Hazir => !mesgul; public void Kilitle(bool k) => mesgul = k;
        public List<string> Kelimeler => S.gecmis.Where(h => h.kelime != null).Select(h => h.kelime).ToList();
        // tanitim videosu / bot: yolu parmakla ciziyormus gibi goster, sonra uc
        public IEnumerator BotUc(int[] y, float adim)
        {
            while (mesgul) yield return null; suruk = true; yol.Clear(); yol.Add(y[0]); for (int k = 1; k < y.Length; k++) { Ekle(y[k]); Tazele(); if (adim > 0) yield return new WaitForSeconds(adim); }
            suruk = false; if (S.Denetle(yol, kabul, out string w) != VZHata.Yok) { Debug.Log("BOT|gecersiz yol " + S.Ham(yol)); yol.Clear(); Tazele(); yield break; } if (adim > 0) yield return new WaitForSeconds(0.15f); yield return Uc(y, w);
        }
        public int[] BotSonsuzYol() => SonsuzIpucu();
        // magaza goruntusu icin: siradaki dogru kelimeyi secili goster
        public void OrnekSec() { yol.Clear(); yol.AddRange(S.L.cozum[0]); Tazele(); }
        public IEnumerator BotIpucu() { while (mesgul) yield return null; Ipucu(); }
        void Update()
        {
            if (alan != null && hucre > 0 && (alan.rect.size - alanBoy).sqrMagnitude > 1) Yerlestir();
            if (ari != null && !mesgul && hucre > 0 && !VZSave.reduceMotion) { float t = VZTime.T; ari.anchoredPosition = AriYer(S.ari) + new Vector2(0, Mathf.Sin(t * 3.2f) * hucre * 0.045f); }
            if (ipucuYol != null && !VZSave.reduceMotion) { var c = VZRenk.H("F08A00", 0.4f + 0.25f * Mathf.Sin(VZTime.T * 5)); if (yol.Count <= 1) foreach (var l in cizgi) l.color = c; }
        }
    }

    // tahta dokunma alani (saydam)
    public class VZDokun : Graphic, IPointerDownHandler, IDragHandler, IPointerUpHandler, IInitializePotentialDragHandler
    {
        public Action<Vector2> bas, surukle; public Action birak; int id = -99;
        protected override void OnPopulateMesh(VertexHelper vh) => vh.Clear();
        Vector2 Yer(PointerEventData e) { RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, e.position, e.pressEventCamera, out var p); return p - rectTransform.rect.center; }
        public void OnInitializePotentialDrag(PointerEventData e) => e.useDragThreshold = false;
        public void OnPointerDown(PointerEventData e) { if (id != -99) return; id = e.pointerId; bas?.Invoke(Yer(e)); }
        public void OnDrag(PointerEventData e) { if (e.pointerId == id) surukle?.Invoke(Yer(e)); }
        public void OnPointerUp(PointerEventData e) { if (e.pointerId != id) return; id = -99; birak?.Invoke(); }
        protected override void OnDisable() { base.OnDisable(); id = -99; }
    }
}
