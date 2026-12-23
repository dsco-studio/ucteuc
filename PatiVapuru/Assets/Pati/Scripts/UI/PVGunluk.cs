using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace PatiVapuru
{
    // Gunluk isler: Balikci Sandigi (her gun iskeleye gelen hediye), Gece Seferi (gunun gece bolumu + seri), Seyir Defteri (15 muhur)
    public static class PVGunluk
    {
        static readonly Color La = PVRenk.Lacivert, Gr = PVRenk.Gri; static string L(string k) => PVLoc.T(k);
        static Text Metin(Transform t, string s, int p, float y, float w, float h, bool kalin = false, Color? c = null) => PVUI.Sigdir(PVUI.Txt(t, s, p, c ?? La, new Vector2(0, y), new Vector2(w, h), kalin), 20);
        // balik ikonu + sayi yan yana, ortali
        static Text Balik(Transform t, string s, int p, Vector2 yer, Color c, float en) { var k = PVUI.Kutu(t, "Fiyat", yer, new Vector2(en, p * 1.5f)); var y = PVUI.Txt(k, s, p, c, Vector2.zero, new Vector2(200, p * 1.5f)); PVUI.Sira(k, 8, 0, en, PVUI.Ikon(k, "ic_balik", p * 1.45f), y); return y; }
        // kucuk kirmizi unlem rozeti
        public static GameObject Rozet(Transform d, float x = 40, float y = 42) { var r = PVUI.Img(d, "ui_can", new Vector2(x, y), new Vector2(50, 50), PVRenk.H("EF4444")); r.name = "Rozet"; PVUI.Txt(r.transform, "!", 34, Color.white, new Vector2(0, 1), new Vector2(50, 50)); return r.gameObject; }

        // ---- Balikci Sandigi ----
        public static readonly int[] SandikOdul = { 25, 35, 45, 55, 70, 85, 120 };
        public static void Sandik(Action alindi = null)
        {
            if (!PVSave.SandikVar) return; int g = PVSave.SandikGunu, od = SandikOdul[g - 1]; var p = PVPencere.Ac("Sandik", new Vector2(940, 1090), L("sandik.ad"), true); var ic = p.ic; Metin(ic, L("sandik.metin"), 36, 400, 780, 96, false, Gr);
            for (int i = 0; i < 7; i++)
            {
                bool son = i == 6, bugun = i == g - 1, alinmis = i < g - 1; var yer = i < 4 ? new Vector2((i - 1.5f) * 214, 222) : son ? new Vector2(214, -14) : new Vector2((i - 4 - 1.5f) * 214, -14); var k = PVUI.Img(ic, bugun ? "ui_kart_mavi" : "ui_kart", yer, new Vector2(son ? 414 : 200, 222)); k.name = "Gun" + i; Color c = bugun ? Color.white : La;
                PVUI.Sigdir(PVUI.Txt(k.transform, PVLoc.F("sandik.gun", i + 1), 30, c, new Vector2(0, 74), new Vector2(son ? 380 : 172, 44)), 18); PVUI.Ikon(k.transform, "ic_balik" + (i < 2 ? "" : i < 5 ? "1" : "2"), son ? 118 : 100, new Vector2(son ? -80 : 0, 8)); if (son) PVUI.Ikon(k.transform, "ic_kova", 112, new Vector2(80, 8));
                var y = PVUI.Txt(k.transform, "+" + SandikOdul[i] + (son ? "  +1" : ""), 34, c, new Vector2(0, -72), new Vector2(son ? 360 : 180, 50)); if (alinmis) { PVUI.Grup(k.gameObject).alpha = .55f; var ok = PVUI.Img(k.transform, "yb_yesil", new Vector2(0, 8), new Vector2(92, 92)); PVUI.Ikon(ok.transform, "s_tik", 54, new Vector2(0, 2)); }
            }
            bool bitti = false; void Al(int kat)
            {
                if (bitti) return; bitti = true; PVSave.sandikSeri = g; PVSave.sandikGun = PVSave.Bugun; PVSave.balik += od * kat; if (g == 7) { int y = UnityEngine.Random.Range(0, PVSave.YardimciSay); PVSave.Yardimci(PVSave.level >= PVSave.YardimciBolum[3] ? y : 0, 1); } PVSave.Save(); PVSave.PushCloud(); PVOlay.Gonder("daily_gift", "day", g, "double", kat - 1);
                PVAudio.Coin(); PVHaptics.Play(PVHaptics.Kind.Success); PVParca.Sac(ic, new Vector2(0, 100), "ic_balik", 14, 760, 62); PVApp.I.Yenile(); alindi?.Invoke(); p.StartCoroutine(PVAnim.Delay(.75f, () => p.Kapat()));
            }
            PVUI.Btn(ic, "sari", "x2", 50, new Vector2(-206, -250), new Vector2(386, 150), () => PVAds.ShowRewarded(ok => { if (ok) Al(2); }, "daily_gift"), "s_video"); PVUI.Btn(ic, "kirmizi", L("sandik.al"), 54, new Vector2(206, -250), new Vector2(386, 150), () => Al(1)); Balik(ic, "+" + od, 46, new Vector2(0, -400), La, 400);
        }

        // ---- Gece Seferi ----
        static void SeriSatiri(Transform ic, float y, int seri, PVPencere p)
        {
            int dolu = seri == 0 ? 0 : (seri - 1) % 7 + 1; for (int i = 0; i < 7; i++) { bool v = i < dolu; var d = PVUI.Img(ic, v ? "yb_sari" : "yb_gri", new Vector2((i - 3) * 100, y), new Vector2(84, 84)); d.name = "Gece" + i; PVUI.Ikon(d.transform, "s_ay", 48, new Vector2(0, 2), v ? La : new Color(1, 1, 1, .55f)); if (v && i == dolu - 1) p.StartCoroutine(PVAnim.Punch(d.transform, .3f, .5f)); }
            Metin(ic, seri > 0 ? PVLoc.F("gece.seri", seri) : L("gece.serisiz"), 36, y - 78, 740, 54, true, La);
        }
        static void GeceResmi(Transform ic, float y)
        {
            var k = PVUI.Img(ic, "ui_kart_mavi", new Vector2(0, y), new Vector2(770, 330)); k.name = "Gok"; var r = new System.Random(PVSave.Bugun); for (int i = 0; i < 12; i++) PVUI.Img(k.transform, "ui_nokta_dolu", new Vector2(r.Next(-350, 340), r.Next(20, 140)), Vector2.one * r.Next(8, 18), new Color(1, 1, .85f, .8f)); PVUI.Ikon(k.transform, "s_ay", 190, new Vector2(-190, 24), PVRenk.H("FFE9A0")); var kp = PVUI.Img(k.transform, "kap_isaret", new Vector2(150, 34), new Vector2(390, 390)); kp.name = "Kemer";
        }
        public static void Gece()
        {
            if (!PVSave.GeceAcik) { PVAudio.Kilit(); PVToast.Show(PVLoc.F("y.kilit", PVBolumler.GeceBas)); return; }
            bool bitti = PVSave.GeceBitti; float h = bitti ? 930 : 1080, u = h / 2; var p = PVPencere.Ac("Gece", new Vector2(880, h), L("gece.ad"), true); var ic = p.ic; GeceResmi(ic, u - 270); Metin(ic, L(bitti ? "gece.tamam" : "gece.metin"), 36, u - 510, 760, 130, false, Gr); SeriSatiri(ic, u - 640, PVSave.GeceSeri, p);
            if (bitti) { PVUI.Btn(ic, "turkuaz", L("tamam"), 46, new Vector2(0, u - 830), new Vector2(420, 126), () => p.Kapat()); return; }
            Balik(ic, "+" + PVSave.GeceOdul(PVSave.GeceSeri + 1), 46, new Vector2(0, u - 800), La, 420); PVUI.Btn(ic, "kirmizi", L("gece.kalk"), 62, new Vector2(0, u - 940), new Vector2(560, 160), () => p.Kapat(() => PVApp.I.Oyna(PVBolumler.GeceNo())));
        }
        public static void GeceKazandin(PVOyun o)
        {
            if (!PVSave.GeceBitti) { PVSave.geceSeri = PVSave.GeceSeri + 1; PVSave.geceGun = PVSave.Bugun; PVSave.geceEn = Mathf.Max(PVSave.geceEn, PVSave.geceSeri); PVSave.geceToplam++; }
            int od = PVSave.GeceOdul(PVSave.geceSeri); PVSave.tasinan += o.B.KediSayisi; PVSave.balik += od; PVSave.Save(); PVSave.PushCloud(); PVOlay.BolumBitti(true, o.Sefer, 0, o.yardimli); PVPush.Reschedule();
            var p = PVPencere.Ac("GeceKazandin", new Vector2(900, 960), L("gece.ad"), false, -70); var ic = p.ic; PVUI.Img(p.kart, "ui_isin", new Vector2(0, 540), new Vector2(980, 980), new Color(.78f, .84f, 1, .8f)).gameObject.AddComponent<PVSpin>(); p.kart.Find("ui_isin")?.SetAsFirstSibling(); var kap = PVUI.Img(p.kart, "kap_mutlu", new Vector2(0, 700), new Vector2(560, 560)); kap.name = "Kemer"; kap.transform.SetSiblingIndex(1); kap.gameObject.AddComponent<PVSuzul>().Baslat();
            Metin(ic, L("gece.bitti"), 40, 312, 780, 64, false, Gr); var ku = PVUI.Img(ic, "ui_cukur", new Vector2(0, 190), new Vector2(560, 146)); var y = Balik(ku.transform, "+" + od, 74, new Vector2(0, 2), La, 520); SeriSatiri(ic, 46, PVSave.geceSeri, p);
            bool iki = false; RectTransform b2 = null; b2 = PVUI.Btn(ic, "sari", L("kz.iki"), 46, new Vector2(0, -160), new Vector2(620, 140), () => PVAds.ShowRewarded(ok => { if (!ok || iki || p == null) return; iki = true; PVSave.balik += od; PVSave.Save(); y.text = "+" + od * 2; p.StartCoroutine(PVAnim.Punch(y.transform, .4f, .5f)); PVAudio.Coin(); PVParca.Sac(ic, new Vector2(0, 190), "ic_balik", 12, 760, 62); b2.gameObject.SetActive(false); }, "night_double"), "s_video");
            bool gitti = false; PVUI.Btn(ic, "kirmizi", L("kz.sonraki"), 54, new Vector2(0, -330), new Vector2(560, 154), () => { if (gitti) return; gitti = true; p.Kapat(() => PVAds.AfterLevel(PVSave.level, () => PVApp.I.EvGoster())); }); PVParca.Sac(ic, new Vector2(0, 190), "ic_balik", 10, 680, 56); PVAudio.Odul();
        }

        // ---- Seyir Defteri ----
        class Muhur { public string ikon; public int hedef, odul; public Func<int> al; public Muhur(string i, int h, int o, Func<int> a) { ikon = i; hedef = h; odul = o; al = a; } }
        static int Mahalle() { int t = 0; for (int i = 0; i < PVSave.MahalleSay; i++) if (PVSave.MahalleBitti(i)) t++; return t; }
        static readonly Muhur[] M =
        {
            new Muhur("ic_duduk", 10, 40, () => PVSave.level - 1), new Muhur("ic_iskele", 50, 80, () => PVSave.level - 1), new Muhur("kap_isaret", 150, 150, () => PVSave.level - 1), new Muhur("kap_mutlu", 300, 250, () => PVSave.level - 1), new Muhur("kap_mutlu", 500, 400, () => PVSave.level - 1),
            new Muhur("ic_kedi", 500, 40, () => PVSave.tasinan), new Muhur("ic_kedi", 5000, 120, () => PVSave.tasinan), new Muhur("ic_kedi", 20000, 300, () => PVSave.tasinan), new Muhur("ic_lodos", 5, 60, () => PVSave.enSeri), new Muhur("ic_lodos", 15, 200, () => PVSave.enSeri),
            new Muhur("yapi_0_0", 1, 60, Mahalle), new Muhur("yapi_4_4", 5, 300, Mahalle), new Muhur("s_ay", 1, 40, () => PVSave.geceToplam), new Muhur("s_ay", 7, 150, () => PVSave.geceEn), new Muhur("s_ay", 30, 300, () => PVSave.geceToplam),
        };
        static bool Alindi(int i) => (PVSave.muhur & (1 << i)) != 0; static bool Hazir(int i) => !Alindi(i) && M[i].al() >= M[i].hedef;
        public static bool MuhurHazir { get { for (int i = 0; i < M.Length; i++) if (Hazir(i)) return true; return false; } }
        public static void Defter()
        {
            var p = PVPencere.Ac("Defter", new Vector2(980, 1610), L("defter"), true); int al = 0; for (int i = 0; i < M.Length; i++) if (Alindi(i)) al++; var ust = PVUI.Img(p.ic, "ui_cukur", new Vector2(0, 674), new Vector2(260, 74)); var us = PVUI.Txt(ust.transform, al + " / " + M.Length, 36, La, new Vector2(0, 2), new Vector2(240, 60)); for (int i = 0; i < M.Length; i++) Hucre(p, i, us);
        }
        static void Hucre(PVPencere p, int i, Text sayac)
        {
            var m = M[i]; bool al = Alindi(i), hz = Hazir(i); var k = PVUI.Img(p.ic, hz ? "ui_kart_mavi" : "ui_kart", new Vector2((i % 3 - 1) * 304, 498 - i / 3 * 282), new Vector2(290, 268), null, null, hz); k.name = "Muhur" + i; Color c = hz ? Color.white : La;
            var d = PVUI.Img(k.transform, al ? "yb_sari" : hz ? "yb_yesil" : "yb_gri", new Vector2(0, 58), new Vector2(126, 126)); d.name = "Daire"; bool glif = m.ikon.StartsWith("s_"); var ik = PVUI.Ikon(d.transform, m.ikon, glif ? 70 : 104, new Vector2(0, 3), al || hz ? (glif && al ? La : Color.white) : new Color(1, 1, 1, .5f)); if (al) { var t = PVUI.Img(k.transform, "yb_yesil", new Vector2(56, 14), new Vector2(54, 54)); PVUI.Ikon(t.transform, "s_tik", 32, new Vector2(0, 1)); }
            PVUI.Sigdir(PVUI.Txt(k.transform, L("df." + i), 28, c, new Vector2(0, -36), new Vector2(262, 46)), 17);
            if (hz)
            {
                var b = PVUI.Img(k.transform, "ui_hap", new Vector2(0, -92), new Vector2(190, 62)); Balik(b.transform, "+" + m.odul, 32, new Vector2(0, 1), La, 170);
                PVUI.Tikla(k.gameObject, () => { if (!Hazir(i)) return; PVSave.muhur |= 1 << i; PVSave.balik += m.odul; PVSave.Save(); PVSave.PushCloud(); PVOlay.Gonder("badge", "id", i); PVAudio.Odul(); PVHaptics.Play(PVHaptics.Kind.Success); PVParca.Sac(p.ic, k.rectTransform.anchoredPosition, "ic_balik", 9, 420, 50); PVApp.I.Yenile(); UnityEngine.Object.Destroy(k.gameObject); int al2 = 0; for (int j = 0; j < M.Length; j++) if (Alindi(j)) al2++; sayac.text = al2 + " / " + M.Length; Hucre(p, i, sayac); }); p.StartCoroutine(Nabiz(d.transform));
            }
            else
            {
                PVUI.Img(k.transform, "ui_bar", new Vector2(0, -92), new Vector2(228, 40)); int var = al ? m.hedef : Mathf.Min(m.al(), m.hedef); float o = Mathf.Clamp01((float)var / m.hedef); if (o > 0) { var f = PVUI.Img(k.transform, al ? "ui_dolgu_yesil" : "ui_dolgu", new Vector2(-109, -92), new Vector2(Mathf.Max(32, 218 * o), 30)); f.rectTransform.pivot = new Vector2(0, .5f); } PVUI.Txt(k.transform, PVPaneller.Sayi(var) + " / " + PVPaneller.Sayi(m.hedef), 24, La, new Vector2(0, -91), new Vector2(220, 36));
            }
        }
        static IEnumerator Nabiz(Transform t) { while (t != null) { yield return PVAnim.Punch(t, .10f, .4f); yield return PVTime.Wait(.8f); } }
    }
}
