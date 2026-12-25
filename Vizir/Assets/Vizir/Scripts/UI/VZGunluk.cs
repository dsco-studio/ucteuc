using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Vizir
{
    // Gunluk isler: Gunun Mektubu (gizli kelimeli bolum + seri), Sabah Ciyi (bes yaprakli gunluk hediye),
    // Kovan Koyu (gecilen her cayir icin bir ev), Ari Nisanlari (petek duzeninde 14 nisan).
    public static class VZGunluk
    {
        static string L(string k) => VZLoc.T(k);
        static Text Yazi(Transform t, string s, int p, Vector2 yer, Vector2 boy, Color? c = null, bool kalin = true) => VZUI.Sigdir(VZUI.Txt(t, s, p, c ?? VZRenk.Kahve, yer, boy, kalin), 22);
        // bal ikonu + sayi, ortali
        static Text Bal(Transform t, string s, int p, Vector2 yer, float en) { var k = VZUI.Kutu(t, "Bal", yer, new Vector2(en, p * 1.5f)); var a = VZUI.Ikon(k, "ic_bal", p * 1.4f); var y = VZUI.Txt(k, s, p, VZRenk.Kahve, Vector2.zero, new Vector2(200, p * 1.5f)); VZUI.Sira(k, 10, 0, en, a, y); return y; }
        public static GameObject Nokta(Transform t, float x = -16, float y = -20) { var n = VZUI.Img(t, "ui_duz", new Vector2(x, y), new Vector2(42, 42), VZRenk.Kirmizi, Vector2.one); n.name = "Nokta"; return n.gameObject; }

        // ---------------- Gunun Mektubu ----------------
        // seri: yedi petek gozu
        static void SeriSatiri(Transform t, float y, int seri, VZPencere p)
        {
            int dolu = seri == 0 ? 0 : (seri - 1) % 7 + 1; for (int i = 0; i < 7; i++) { bool v = i < dolu; var h = VZUI.Img(t, v ? "hex_bal" : "hex_yuva", new Vector2((i - 3) * 98, y), new Vector2(94, 108)); h.name = "Seri" + i; if (i == 6) VZUI.Ikon(h.transform, "ic_tac", 56, new Vector2(0, 4), v ? Color.white : new Color(1, 1, 1, 0.45f)); if (v && i == dolu - 1 && !VZSave.reduceMotion) p.StartCoroutine(VZAnim.Punch(h.transform, 0.3f, 0.5f)); }
            Yazi(t, seri > 0 ? VZLoc.F("mk.seri", seri) : L("mk.seri0"), 40, new Vector2(0, y - 92), new Vector2(760, 58), VZRenk.BalKoyu);
        }
        // gizli kelimenin harf gozleri (acik olanlar yazili)
        public static RectTransform[] Harfler(Transform t, string w, Func<int, bool> acik, float y, float en, float enCok)
        {
            float b = Mathf.Min(enCok, en / w.Length); var r = new RectTransform[w.Length];
            for (int i = 0; i < w.Length; i++) { bool a = acik(i); var h = VZUI.Img(t, a ? "hex_bal" : "hex_yuva", new Vector2((i - (w.Length - 1) / 2f) * b, y), new Vector2(b * 0.95f, b * 0.95f * 256 / 224f)); h.name = "Gizli" + i; VZUI.Txt(h.transform, a ? w[i].ToString() : "", Mathf.RoundToInt(b * 0.56f), VZRenk.Kahve, new Vector2(0, b * 0.03f), new Vector2(b, b)); r[i] = h.rectTransform; }
            return r;
        }
        public static int MektupOdul(int seri, bool buldu) => 30 + 5 * Mathf.Min(seri, 7) + (buldu ? 40 : 0);
        public static void Mektup()
        {
            if (!VZSave.MektupAcik) { VZToast.Show(VZLoc.F("mk.kilit", VZSave.MektupBolum)); return; }
            bool bitti = VZSave.MektupBitti; float h = bitti ? 1010 : 1180, u = h / 2; VZAudio.Play("sfx_mektup", 0.7f, 0.02f); var p = VZPencere.Ac("Mektup", new Vector2(920, h), L("mk.ad"), true); var ic = p.ic;
            VZUI.Img(ic, "fx_isik", new Vector2(0, u - 270), new Vector2(560, 560), VZRenk.H("FFD75A", 0.7f)); VZUI.Ikon(ic, bitti ? "ic_mektup2" : "ic_mektup", 300, new Vector2(-70, u - 265)); VZUI.Ikon(ic, "ari_kralice", 250, new Vector2(190, u - 300)).gameObject.AddComponent<VZSuzul>().Baslat();
            if (bitti)
            {
                var w = VZLevels.Get(VZLevels.GunNo()).gizli; Yazi(ic, L("mk.bitti"), 42, new Vector2(0, u - 475), new Vector2(760, 60)); Harfler(ic, w, _ => true, u - 570, 800, 104);
                SeriSatiri(ic, u - 715, VZSave.MektupSeri, p); Yazi(ic, L("mk.yarin"), 36, new Vector2(0, u - 885), new Vector2(760, 54), VZRenk.KahveAcik, false); return;
            }
            Yazi(ic, L("mk.metin"), 40, new Vector2(0, u - 530), new Vector2(790, 200), null, false); SeriSatiri(ic, u - 710, VZSave.MektupSeri, p); Bal(ic, "+" + MektupOdul(VZSave.MektupSeri + 1, false), 52, new Vector2(0, u - 885), 420);
            VZUI.Btn(ic, "amber", L("mk.oyna"), 60, new Vector2(0, u - 1040), new Vector2(600, 150), () => p.Kapat(() => VZGecis.Yap(() => VZApp.I.MektupOyna())));
        }
        public static void MektupKazandin(VZOyun o)
        {
            bool ilk = !VZSave.MektupBitti; if (ilk) { VZSave.mkSeri = VZSave.MektupSeri + 1; VZSave.mkGun = VZSave.Bugun; VZSave.mkEn = Mathf.Max(VZSave.mkEn, VZSave.mkSeri); VZSave.mkToplam++; if (o.GizliBulundu) VZSave.mkGizli++; }
            int od = ilk ? MektupOdul(VZSave.mkSeri, o.GizliBulundu) : 5; VZSave.bal += od; VZSave.Save(); VZSave.PushCloud(); VZOlay.BolumBitti(true, o.S.ucus, o.GizliBulundu ? 1 : 0, o.yardimli); VZPush.Reschedule();
            var p = VZPencere.Ac("MektupKazandin", new Vector2(940, 1230), L("mk.ad"), false, 10); var ic = p.ic; float u = 615; var isn = VZUI.Img(ic, "fx_isin", new Vector2(0, u - 270), Vector2.one * 760, VZRenk.H("FFD75A", 0.75f)); isn.name = "Isinlar"; isn.gameObject.AddComponent<VZSpin>();
            VZUI.Ikon(ic, "ic_mektup2", 270, new Vector2(-150, u - 270)); VZUI.Ikon(ic, "ari_sevinc", 300, new Vector2(140, u - 275)).gameObject.AddComponent<VZSuzul>().Baslat();
            Yazi(ic, L(o.GizliBulundu ? "mk.buldun" : "mk.bitti"), 46, new Vector2(0, u - 480), new Vector2(800, 66), o.GizliBulundu ? VZRenk.YesilKoyu : VZRenk.Kahve); var hr = Harfler(ic, o.S.L.gizli, _ => true, u - 585, 820, 112); if (!VZSave.reduceMotion) for (int i = 0; i < hr.Length; i++) { int j = i; p.StartCoroutine(VZAnim.Delay(0.25f + 0.07f * i, () => { if (hr[j] != null) p.StartCoroutine(VZAnim.Punch(hr[j], 0.35f, 0.4f)); })); }
            SeriSatiri(ic, u - 735, VZSave.mkSeri, p); var y = Bal(ic, "+" + od, 66, new Vector2(0, u - 915), 460); bool gitti = false; Action git = () => { if (gitti) return; gitti = true; p.Kapat(() => VZAds.AfterLevel(VZSave.level, () => VZGecis.Yap(() => VZApp.I.EvGoster()))); }; p.geri = git;
            if (ilk && VZAds.RewardedReady)
            {
                RectTransform vb = null; vb = VZUI.Btn(ic, "mavi", L("kz.ikikat"), 46, new Vector2(-222, u - 1090), new Vector2(410, 136), () => VZAds.ShowRewarded(ok => { if (!ok || vb == null || !vb.gameObject.activeSelf) return; vb.gameObject.SetActive(false); VZSave.bal += od; VZSave.Save(); VZSave.PushCloud(); y.text = "+" + od * 2; p.StartCoroutine(VZAnim.Punch(y.transform, 0.4f, 0.5f)); VZAudio.Coin(); VZParca.Sac(ic, new Vector2(0, u - 915), "ic_bal", 10, 620, 50); }, "letter_double"), "ic_video");
                VZUI.Btn(ic, "yesil", L("tamam"), 50, new Vector2(222, u - 1090), new Vector2(410, 136), git);
            }
            else VZUI.Btn(ic, "yesil", L("tamam"), 56, new Vector2(0, u - 1090), new Vector2(520, 140), git);
            VZAudio.Odul(); VZParca.Sac(ic, new Vector2(0, u - 585), "fx_yaprak", 16, 820, 34, VZRenk.H("FFFFFF"), VZRenk.H("FF9EC4"), VZRenk.H("FFD75A"), VZRenk.H("8FD64A"));
        }

        // ---------------- Sabah Ciyi ----------------
        public static readonly int[] CiyOdul = { 15, 20, 25, 30, 60 }; public const int EvBonus = 3;
        public static void Ciy()
        {
            if (VZSave.EnBolum < VZSave.CiyBolum) { VZToast.Show(VZLoc.F("cy.kilit", VZSave.CiyBolum)); return; }
            bool var = VZSave.CiyVar; int g = VZSave.CiyGunu, ek = VZSave.EvSayisi * EvBonus, od = CiyOdul[g - 1] + ek; var p = VZPencere.Ac("Ciy", new Vector2(920, 1200), L("cy.ad"), true); var ic = p.ic; Yazi(ic, L("cy.metin"), 38, new Vector2(0, 425), new Vector2(790, 160), null, false);
            // bes yapraklı cicek: her yaprak bir gun
            var orta = VZUI.Kutu(ic, "Cicek", new Vector2(0, 42), new Vector2(620, 560)); float R = 205;
            for (int i = 0; i < 5; i++)
            {
                float a = Mathf.PI / 2 - i * Mathf.PI * 2 / 5; bool al = i < g - 1 || (i == g - 1 && !var), bugun = i == g - 1 && var; var h = VZUI.Img(orta, al ? "hb_amber" : bugun ? "hb_yesil" : "hb_krem", new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * R, new Vector2(i == 4 ? 200 : 178, i == 4 ? 228 : 204)); h.name = "Yaprak" + i;
                VZUI.Ikon(h.transform, i == 4 ? "ic_kavanoz" : "ic_ciy", i == 4 ? 104 : 88, new Vector2(0, 30), al || bugun ? Color.white : new Color(1, 1, 1, 0.75f)); var ty = VZUI.Txt(h.transform, "+" + CiyOdul[i], 38, bugun ? Color.white : VZRenk.Kahve, new Vector2(0, i == 4 ? -48 : -44), new Vector2(140, 50)); if (bugun) VZUI.Kontur(ty, VZRenk.YesilKoyu, 2); if (al) VZUI.Ikon(h.transform, "s_tik", 60, new Vector2(52, 62), VZRenk.YesilKoyu); if (bugun && !VZSave.reduceMotion) p.StartCoroutine(Nabiz(h.transform));
            }
            VZUI.Ikon(orta, "c_papatya", 170, Vector2.zero);
            if (!var) { Yazi(ic, L("cy.yarin"), 40, new Vector2(0, -330), new Vector2(760, 60), VZRenk.KahveAcik, false); VZUI.Btn(ic, "krem", L("tamam"), 50, new Vector2(0, -470), new Vector2(420, 128), () => p.Kapat()); return; }
            if (ek > 0) Yazi(ic, VZLoc.F("cy.koy", ek), 36, new Vector2(0, -280), new Vector2(760, 52), VZRenk.BalKoyu); Bal(ic, "+" + od, 56, new Vector2(0, ek > 0 ? -352 : -320), 420);
            bool bitti = false; void Al(int kat)
            {
                if (bitti) return; bitti = true; VZSave.ciySeri = g; VZSave.ciyGun = VZSave.Bugun; VZSave.ciyToplam++; VZSave.bal += od * kat; if (g == 5) VZSave.Guc(VZSave.ciyToplam / 5 % 3, 1); VZSave.Save(); VZSave.PushCloud(); VZOlay.Gonder("daily_gift", "day", g, "double", kat - 1); VZPush.Reschedule();
                VZAudio.Play("sfx_ciy", 0.85f, 0.02f); VZHaptics.Play(VZHaptics.Kind.Success); VZParca.Sac(ic, new Vector2(0, 60), "ic_ciy", 12, 760, 60); VZApp.I.Yenile(); p.StartCoroutine(VZAnim.Delay(0.8f, () => p.Kapat()));
            }
            VZUI.Btn(ic, "mavi", "x2", 50, new Vector2(-212, -480), new Vector2(390, 136), () => VZAds.ShowRewarded(ok => { if (ok) Al(2); }, "daily_gift"), "ic_video"); VZUI.Btn(ic, "yesil", L("cy.topla"), 54, new Vector2(212, -480), new Vector2(390, 136), () => Al(1));
        }
        static IEnumerator Nabiz(Transform t) { while (t != null) { yield return VZAnim.Punch(t, 0.1f, 0.4f); yield return VZTime.Wait(0.9f); } }

        // ---------------- Ari Nisanlari ----------------
        class N { public string ikon; public int hedef, odul; public Func<int> al; public N(string i, int h, int o, Func<int> a) { ikon = i; hedef = h; odul = o; al = a; } }
        static int EnUzunHarf { get { int m = VZSave.enUzun.Length; foreach (var w in VZSave.Kelimeler()) if (w.Length > m) m = w.Length; return m; } }
        static readonly N[] Ns =
        {
            new N("ic_kanat", 10, 30, () => VZSave.level - 1), new N("c_papatya", 60, 80, () => VZSave.level - 1), new N("ic_kovan", 150, 150, () => VZSave.level - 1), new N("ic_tac", 300, 300, () => VZSave.level - 1),
            new N("ic_defter", 100, 40, () => VZSave.Kelimeler().Count), new N("ic_defter", 500, 150, () => VZSave.Kelimeler().Count), new N("ic_yildiz", 30, 60, () => VZSave.UcYildizli()),
            new N("ari_uc", 7, 40, () => EnUzunHarf), new N("ari_dusun", 9, 120, () => EnUzunHarf), new N("c_unutmabeni", 1000, 60, () => VZSave.sonsuzRekor), new N("ic_mektup", 7, 100, () => VZSave.mkEn),
            new N("ic_mektup2", 10, 100, () => VZSave.mkGizli), new N("ic_koy", 5, 100, () => VZSave.EvSayisi), new N("ic_ciy", 15, 80, () => VZSave.ciyToplam),
        };
        static bool Alindi(int i) => (VZSave.nisan & (1 << i)) != 0; static bool Hazir(int i) => !Alindi(i) && Ns[i].al() >= Ns[i].hedef;
        public static bool NisanHazir { get { for (int i = 0; i < Ns.Length; i++) if (Hazir(i)) return true; return false; } }
        public static void Nisanlar()
        {
            var p = VZPencere.Ac("Nisanlar", new Vector2(1000, 1500), L("ns.ad"), true); var ic = p.ic;
            var ust = VZUI.Kutu(ic, "Sayac", new Vector2(0, 565), new Vector2(500, 150)); var ui = VZUI.Ikon(ust, "ic_nisan", 140); var us = VZUI.Txt(ust, "", 54, VZRenk.Kahve, Vector2.zero, new Vector2(240, 80)); Action say2 = () => { int s2 = 0; for (int j = 0; j < Ns.Length; j++) if (Alindi(j)) s2++; us.text = s2 + " / " + Ns.Length; VZUI.Sira(ust, 18, 0, 0, ui, us); }; say2();
            var alt = VZUI.Img(ic, "ui_kart", new Vector2(0, -592), new Vector2(880, 190)); alt.name = "Aciklama"; var ab = Yazi(alt.transform, L("ns.dokun"), 40, new Vector2(0, 0), new Vector2(820, 150), VZRenk.Kahve);
            int[] sira = { 4, 3, 4, 3 }; float hb = 238, w0 = hb * 0.875f + 6; int k = 0;
            for (int r = 0; r < sira.Length; r++) for (int c = 0; c < sira[r]; c++, k++)
            {
                int i = k; RectTransform x = null; Action ciz = null; x = VZUI.Hex(ic, "krem", null, hb, new Vector2((c - (sira[r] - 1) / 2f) * w0, 325 - r * hb * 0.86f), () =>
                {
                    if (Hazir(i))
                    {
                        VZSave.nisan |= 1 << i; VZSave.bal += Ns[i].odul; VZSave.Save(); VZSave.PushCloud(); VZOlay.Gonder("badge", "id", i); VZAudio.Play("sfx_nisan", 0.8f, 0f); VZHaptics.Play(VZHaptics.Kind.Success); VZParca.Sac(x, Vector2.zero, "ic_bal", 10, 520, 46); VZApp.I.Yenile(); say2(); ciz(); ab.text = "<b>" + L("ns." + i) + "</b>  +" + Ns[i].odul + " " + VZLoc.F("dk.adet", "").Trim(); return;
                    }
                    ab.text = "<color=#B4660A>" + L("ns." + i) + "</color>\n" + VZLoc.F("ns.a" + i, Ns[i].hedef); if (!VZSave.reduceMotion) p.StartCoroutine(VZAnim.Punch(x, 0.1f, 0.3f));
                }); x.name = "Nisan" + i; var im = x.GetComponent<Image>(); var iko = VZUI.Ikon(x, Ns[i].ikon, 104, new Vector2(0, 30)); var yz = VZUI.Sigdir(VZUI.Txt(x, "", 34, VZRenk.Kahve, new Vector2(0, -52), new Vector2(150, 46)), 20); var hd = VZUI.Ikon(x, "ic_hediye", 74, new Vector2(64, 78)); var tk = VZUI.Ikon(x, "s_tik", 62, new Vector2(64, 74), VZRenk.YesilKoyu);
                ciz = () => { bool al = Alindi(i), hz = Hazir(i); im.sprite = VZArt.Get(al ? "hb_amber" : hz ? "hb_yesil" : "hb_krem"); iko.color = al || hz ? Color.white : new Color(1, 1, 1, 0.5f); int v = Mathf.Min(Ns[i].al(), Ns[i].hedef); yz.text = al || hz ? "+" + Ns[i].odul : v + "/" + Ns[i].hedef; yz.color = hz ? Color.white : VZRenk.Kahve; hd.gameObject.SetActive(hz); tk.gameObject.SetActive(al); }; ciz();
                if (Hazir(i) && !VZSave.reduceMotion) p.StartCoroutine(Nabiz(hd.transform));
            }
        }
    }

    // ---------------- Kovan Koyu: gercek 3B bahce (Gor/VZDunya.Koy), asagi kaydirilir; gecilen her cayir icin bir ev ----------------
    public static class VZKoy
    {
        static string L(string k) => VZLoc.T(k); public static int Fiyat(int b, int kat) => kat == 0 ? 60 + b * 25 : 90 + b * 35;   // kat 0: kur, 1: susle
        public static bool Acik(int b) => VZSave.EnBolum > b * VZLevels.BolgeBoy; public const float Satir = 590;
        public static bool Yapilabilir { get { for (int b = 0; b < VZSave.ev.Length; b++) if (Acik(b) && VZSave.ev[b] < 2 && VZSave.bal >= Fiyat(b, VZSave.ev[b]) && VZSave.ev[b] == 0) return true; return false; } }
        public static void Ac() { if (VZSave.EnBolum < VZSave.KoyBolum) { VZToast.Show(VZLoc.F("ky.kilitli", VZSave.KoyBolum)); return; } VZGecis.Yap(Kur); }
        static void Kur()
        {
            VZOlay.Gonder("village_open", "level", VZSave.level, "homes", VZSave.EvSayisi); var p = VZPencere.TamEkran("Koy"); var ev = VZApp.I.EkranRoot.gameObject; ev.SetActive(false); VZDunya.I.KoyAc(Satir); var k = p.gameObject.AddComponent<VZKoyEkran>(); k.Kur(p, () => { p.kapaninca = null; UnityEngine.Object.Destroy(p.gameObject); ev.SetActive(true); VZDunya.I.Goster(VZDunya.Bakis.Ev); VZApp.I.Yenile(); });
        }
    }

    // koyun ustundeki arayuz: baslik levhasi, bal, evlerin adi ve dugmeleri. Etiketler 3B arsalarin tuvaldeki yerini izler.
    public class VZKoyEkran : MonoBehaviour
    {
        static string L(string k) => VZLoc.T(k); RectTransform ic, gorus; ScrollRect kay; readonly RectTransform[] h = new RectTransform[15]; Text bt, et; VZPencere p; Action cik; float ustY, levhaAlt; int surum = -1; readonly CanvasGroup[] hg = new CanvasGroup[15]; RectTransform balS; Image bi, ei; bool kapandi;
        public void Kur(VZPencere pn, Action kapat)
        {
            p = pn; cik = kapat; p.kapatGecis = Kapat; gorus = VZUI.Img(p.ic, "px", Vector2.zero, Vector2.zero, new Color(0, 0, 0, 0), null, true).rectTransform; VZUI.Doldur(gorus); gorus.name = "Gorunum"; ic = VZUI.Kutu(gorus, "Icerik", Vector2.zero, Vector2.zero); ic.anchorMin = new Vector2(0, 1); ic.anchorMax = new Vector2(1, 1); ic.pivot = new Vector2(.5f, 1);
            kay = gorus.gameObject.AddComponent<ScrollRect>(); kay.viewport = gorus; kay.content = ic; kay.horizontal = false; kay.movementType = ScrollRect.MovementType.Elastic; kay.scrollSensitivity = 40; kay.decelerationRate = .12f; for (int b = 0; b < 15; b++) Hucre(b);
            var g = VZUI.Doldur(VZUI.Kutu(p.ic, "Guvenli", Vector2.zero, Vector2.zero)); g.gameObject.AddComponent<VZGuvenliAlan>(); foreach (float x in new[] { -130f, 130f }) { var ip = VZUI.Img(g, "ui_ip", new Vector2(x, 86), new Vector2(15, 256), null, VZUI.Ust); ip.preserveAspect = false; ip.type = Image.Type.Tiled; }
            var lv = VZUI.Img(g, "ui_levha", new Vector2(0, -84), new Vector2(440, 112), null, VZUI.Ust); lv.name = "Levha"; VZUI.Kontur(VZUI.Sigdir(VZUI.Txt(lv.transform, L("ky.ad"), 52, Color.white, new Vector2(0, 5), new Vector2(370, 78)), 26), VZRenk.Kahve, 3); var x2 = VZUI.Hex(g, "amber", "s_x", 118, new Vector2(-84, -84), Kapat, Vector2.one, null, .5f); x2.name = "Kapat";
            var kr = VZUI.Img(g, "ui_durum", new Vector2(0, -216), new Vector2(980, 128), null, VZUI.Ust); kr.name = "Bilgi"; balS = VZUI.Kutu(kr.transform, "BalSatiri", new Vector2(-306, 3), new Vector2(330, 80)); bi = VZUI.Ikon(balS, "ic_bal", 58); bt = VZUI.Txt(balS, "", 42, VZRenk.Kahve, Vector2.zero, new Vector2(200, 70)); ei = VZUI.Ikon(balS, "ic_koy", 66); et = VZUI.Txt(balS, "", 42, VZRenk.Kahve, Vector2.zero, new Vector2(200, 70)); VZUI.Sigdir(VZUI.Txt(kr.transform, VZLoc.F("ky.metin", VZGunluk.EvBonus), 32, VZRenk.KahveAcik, new Vector2(166, 3), new Vector2(596, 98), false), 18); Ust(); Olc(); int son = 0; for (int b = 0; b < 15; b++) if (VZSave.ev[b] > 0) son = b; for (int b = 14; b >= 0; b--) if (VZKoy.Acik(b) && VZSave.ev[b] == 0) son = b; ic.anchoredPosition = new Vector2(0, Mathf.Clamp(-VZDunya.KoyYer(son, VZKoy.Satir).y - 260, 0, Mathf.Max(0, ic.sizeDelta.y - gorus.rect.height))); LateUpdate();
        }
        void Kapat() { if (kapandi) return; kapandi = true; VZGecis.Yap(cik); }
        void Ust() { bt.text = VZSave.bal.ToString(); et.text = VZSave.EvSayisi + "/" + VZSave.ev.Length; VZUI.Sira(balS, 8, 0, 330, bi, bt, ei, et); }
        void Olc() { surum = VZDunya.I.Surum; Canvas.ForceUpdateCanvases(); var b = VZDunya.I.Tuval; float k = b.y / Mathf.Max(1, Screen.height), us = (Screen.height - VZGuvenliAlan.Alan.yMax) * k, al = VZGuvenliAlan.Alan.yMin * k; ustY = b.y / 2 - us - 300 - 250; levhaAlt = b.y / 2 - us - 280; float enAlt = -b.y / 2 + al + 400; ic.sizeDelta = new Vector2(0, b.y + Mathf.Max(0, enAlt - ustY - VZDunya.KoyYer(14, VZKoy.Satir).y)); }
        void LateUpdate()
        {
            if (ic == null || VZDunya.I.Simdi != VZDunya.Bakis.Koy) return; if (surum != VZDunya.I.Surum) Olc(); VZDunya.I.KoyKay = ic.anchoredPosition.y + ustY; VZDunya.I.KoyKamera(); float yar = VZDunya.I.Tuval.y / 2 + 420; for (int b = 0; b < 15; b++) { var q = VZDunya.I.TuvalYer(VZDunya.I.KoyArsa(b)); bool gor = Mathf.Abs(q.y) < yar; if (h[b].gameObject.activeSelf != gor) h[b].gameObject.SetActive(gor); if (!gor) continue; h[b].position = VZApp.I.TuvalDunya(q); float a = Mathf.Clamp01((levhaAlt - (q.y - 108)) / 60); hg[b].alpha = a; hg[b].blocksRaycasts = a > .5f; }   // ustteki levhanin altina giren etiket yarim gorunmesin, solsun
        }
        void Hucre(int b)
        {
            if (h[b] != null) DestroyImmediate(h[b].gameObject); var k = h[b] = VZUI.Kutu(ic, "Ev" + b, VZUI.Ust, Vector2.zero, new Vector2(420, 400)); hg[b] = VZUI.Grup(k.gameObject); bool acik = VZKoy.Acik(b); int kat = VZSave.ev[b];
            var gv = VZUI.Img(k, "px", new Vector2(0, 40), new Vector2(330, 300), new Color(0, 0, 0, 0), null, true); gv.name = "Gorsel"; var gb = gv.gameObject.AddComponent<Button>(); gb.transition = Selectable.Transition.None; gb.onClick.AddListener(() => { VZAudio.Play(kat > 0 ? "sfx_bal" : "sfx_tap", 0.7f); VZDunya.I.KoyDokun(b); });
            var e = VZUI.Img(k, "ui_hap", new Vector2(0, -146), new Vector2(340, 66)); e.name = "Etiket"; VZUI.Sigdir(VZUI.Txt(e.transform, L("ky.ev" + b), 36, VZRenk.Kahve, new Vector2(0, 2), new Vector2(306, 54)), 20);
            if (!acik) { VZUI.Ikon(k, "ic_kilit", 88, new Vector2(0, 26)); var kl = VZUI.Img(k, "ui_durum", new Vector2(0, -212), new Vector2(330, 64)); VZUI.Sigdir(VZUI.Txt(kl.transform, VZLoc.F("hr.kilit", b * VZLevels.BolgeBoy + 1), 30, VZRenk.KahveAcik, new Vector2(0, 2), new Vector2(286, 48)), 18); return; }
            if (kat >= 2) return; int f = VZKoy.Fiyat(b, kat); var d = VZUI.Img(k, kat == 0 ? "ui_btn_yesil" : "ui_btn_amber", new Vector2(0, -226), new Vector2(340, 100), null, null, true); d.name = "Dugme:" + L(kat == 0 ? "ky.kur" : "ky.susle"); Color yr = kat == 0 ? Color.white : VZRenk.Kahve;
            var t = VZUI.Txt(d.transform, L(kat == 0 ? "ky.kur" : "ky.susle"), 42, yr, Vector2.zero, new Vector2(200, 70)); if (t.preferredWidth > 152) t.fontSize = Mathf.FloorToInt(t.fontSize * 152 / t.preferredWidth); var ik = VZUI.Ikon(d.transform, "ic_bal", 54); var ft = VZUI.Txt(d.transform, f.ToString(), 42, yr, Vector2.zero, new Vector2(120, 70)); if (kat == 0) { VZUI.Kontur(t, VZRenk.A(VZRenk.Kahve, 0.75f), 2.5f); VZUI.Kontur(ft, VZRenk.A(VZRenk.Kahve, 0.75f), 2.5f); } VZUI.Sira(d.transform, 8, 5, 304, t, ik, ft);
            VZUI.Tikla(d.gameObject, () =>
            {
                if (VZSave.bal < f) { VZToast.Show(L("balYok")); return; }
                VZSave.bal -= f; VZSave.ev[b] = kat + 1; VZSave.Save(); VZSave.PushCloud(); VZOlay.Harcadi(f, "village" + b + "_" + kat); VZAudio.Play("sfx_insa", 0.85f, 0.02f); VZHaptics.Play(VZHaptics.Kind.Success); VZDunya.I.KoyKuruldu(b); VZApp.I.Yenile(); Ust(); StartCoroutine(Yeni(b)); if (kat == 0) VZToast.Show(VZLoc.F("ky.yeni", L("ky.ev" + b)), 2.2f);
            });
        }
        IEnumerator Yeni(int b) { yield return null; Hucre(b); StartCoroutine(VZAnim.Pop(h[b].Find("Etiket"), .4f, .4f)); }
    }
}
