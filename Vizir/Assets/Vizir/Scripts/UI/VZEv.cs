using UnityEngine;
using UnityEngine.UI;

namespace Vizir
{
    // Ana ekran: 3B kovan koyu (Gor/VZDunya.Ev). Onde Vizir ve bal kavanozu, altta oyna dugmesi ve dort yer. Buradaki alanlar saydam dokunma yerleridir.
    public class VZEv : MonoBehaviour
    {
        Transform g; Text balT, kavT; RectTransform kavTik, ariTik, levha; Image levhaIm; Image levhaIk; GameObject harfNokta, mkNokta, ciyNokta, koyNokta, nsNokta; int surum = -1; Vector3 gYer; bool dolu;

        public static VZEv Kur(Transform ust)
        {
            VZDunya.I.Goster(VZDunya.Bakis.Ev); var rt = VZUI.Doldur(VZUI.Kutu(ust, "Ev", Vector2.zero, Vector2.zero)); var e = rt.gameObject.AddComponent<VZEv>();
            var s = VZUI.Doldur(VZUI.Kutu(rt, "Guvenli", Vector2.zero, Vector2.zero)); s.gameObject.AddComponent<VZGuvenliAlan>(); e.g = s; e.Ciz(); return e;
        }
        public static RectTransform Logo(Transform ust)
        {
            var l = VZUI.Img(ust, "logo_" + (VZSave.lang == "tr" ? "tr" : "en"), new Vector2(0, -282), new Vector2(660, 350), null, VZUI.Ust); l.name = "Logo"; return l.rectTransform;
        }
        void Ciz()
        {
            var bal = VZBalHap.Kur(g, new Vector2(164, -84), new Vector2(0, 1)); balT = bal;
            VZUI.Hex(g, "krem", "ic_ayar", 122, new Vector2(-84, -84), () => VZPaneller.Ayarlar(), Vector2.one);
            Logo(g);
            // 3B Vizir ve kavanozun ustunde saydam dokunma alanlari; kutugun onunde sayac levhasi
            ariTik = Alan("Vizir", new Vector2(300, 420), () => { VZAudio.Play("sfx_ucus", 0.8f); VZDunya.I.AriDokun(); }); kavTik = Alan("Kavanoz", new Vector2(320, 380), KavanozTik);
            levhaIm = VZUI.Img(g, "ui_durum", Vector2.zero, new Vector2(262, 82), null, null, true); levhaIm.name = "KavanozLevha"; levha = levhaIm.rectTransform; VZUI.Tikla(levhaIm.gameObject, KavanozTik); levhaIk = VZUI.Ikon(levha, "ic_bal", 52); kavT = VZUI.Txt(levha, "", 38, VZRenk.Kahve, Vector2.zero, new Vector2(180, 60));
            // oyna
            int n = VZSave.level; bool zor = n % 10 == 0 && n > 5;
            var o = VZUI.Btn(g, "amber", VZLoc.F("bolumB", n), 74, new Vector2(0, 345), new Vector2(640, 176), () => VZGecis.Yap(() => VZApp.I.Oyna(n)), null, VZUI.Alt); o.name = "Oyna";
            var cic = VZUI.Img(o, VZLevels.CicekOf(n), new Vector2(18, -10), new Vector2(116, 116), null, new Vector2(0, 1)); cic.name = "Cicek";
            if (zor) { var z = VZUI.Img(o, "ui_btn_yesil", new Vector2(-40, 0), new Vector2(150, 70), null, Vector2.one); z.sprite = VZArt.Get("ui_btn_mavi"); VZUI.Kontur(VZUI.Txt(z.transform, VZLoc.T("zor"), 36, Color.white, new Vector2(0, 5), new Vector2(120, 56)), VZRenk.Kahve, 2); }
            // dort yer
            Yer(-390, "bg", VZLevels.CicekOf(n), "ev.harita", () => VZHarita.Ac());
            Yer(-130, "bg", "ic_kanat", "ev.sonsuz", () => { if (VZSave.level > VZPaneller.SonsuzBolum) VZPaneller.SonsuzKart(); else VZToast.Show(VZLoc.F("ss.acilir", VZPaneller.SonsuzBolum)); }, VZSave.level <= VZPaneller.SonsuzBolum);
            var hp = Yer(130, "bg", "ic_defter", "ev.harf", () => VZHarfPetegi.Ac());
            harfNokta = VZUI.Img(hp, "ui_duz", new Vector2(-14, -22), new Vector2(40, 40), VZRenk.Kirmizi, Vector2.one).gameObject;
            Yer(390, "bg", "ic_dukkan", "ev.dukkan", () => VZDukkan.Ac());
            // yanlarda dort gunluk yer: Mektup, Koy (sol) - Ciy, Nisanlar (sag)
            mkNokta = VZGunluk.Nokta(Yan(-1, 0, "ic_mektup", "ev.mektup", VZGunluk.Mektup, !VZSave.MektupAcik)); koyNokta = VZGunluk.Nokta(Yan(-1, 1, "ic_koy", "ev.koy", VZKoy.Ac, VZSave.EnBolum < VZSave.KoyBolum));
            ciyNokta = VZGunluk.Nokta(Yan(1, 0, "ic_ciy", "ev.ciy", VZGunluk.Ciy, VZSave.EnBolum < VZSave.CiyBolum)); nsNokta = VZGunluk.Nokta(Yan(1, 1, "ic_nisan", "ev.nisan", VZGunluk.Nisanlar, false));
            Yenile();
        }
        RectTransform Yan(int yon, int sira, string ikon, string ad, System.Action a, bool kilit)
        {
            var capa = new Vector2(yon < 0 ? 0 : 1, 1); float x = -yon * 104, y = -640 - sira * 196; var h = VZUI.Hex(g, kilit ? "gri" : "krem", ikon, 150, new Vector2(x, y), a, capa, kilit ? new Color(1, 1, 1, 0.5f) : (Color?)null, 0.66f); if (kilit) VZUI.Ikon(h, "ic_kilit", 58, new Vector2(36, -34));
            var et = VZUI.Img(g, "ui_hap", new Vector2(x, y - 98), new Vector2(190, 52), null, capa); et.name = "Et:" + ad; VZUI.Sigdir(VZUI.Txt(et.transform, VZLoc.T(ad), 30, VZRenk.Kahve, new Vector2(0, 2), new Vector2(166, 44)), 20); return h;
        }
        RectTransform Yer(float x, string _, string ikon, string ad, System.Action a, bool kilit = false)
        {
            var h = VZUI.Hex(g, kilit ? "gri" : "krem", ikon, 158, new Vector2(x, 168), a, VZUI.Alt, kilit ? new Color(1, 1, 1, 0.55f) : (Color?)null, 0.62f);
            if (kilit) VZUI.Ikon(h, "ic_kilit", 62, new Vector2(38, -34));
            var et = VZUI.Img(g, "ui_hap", new Vector2(x, 62), new Vector2(236, 60), null, VZUI.Alt); VZUI.Sigdir(VZUI.Txt(et.transform, VZLoc.T(ad), 32, VZRenk.Kahve, new Vector2(0, 2), new Vector2(208, 50)), 22); return h;
        }
        public void Yenile()
        {
            balT.text = VZSave.bal.ToString(); int h = VZSave.KavanozHedef; float o = Mathf.Clamp01(VZSave.kavanoz / (float)h); dolu = VZSave.kavanoz >= h; var k = VZDunya.I.Kavanoz; k.Seviye(o); k.Dolu = dolu;
            kavT.color = dolu ? Color.white : VZRenk.Kahve; kavT.text = dolu ? VZLoc.T("al") : VZSave.kavanoz + "/" + h; levhaIm.sprite = VZArt.Get(dolu ? "ui_btn_yesil" : "ui_durum"); VZUI.Sira(levha, 8, dolu ? 7 : 3, 214, levhaIk, kavT); harfNokta.SetActive(VZHarfPetegi.OdulVar()); if (mkNokta == null) return;
            mkNokta.SetActive(VZSave.MektupAcik && !VZSave.MektupBitti); ciyNokta.SetActive(VZSave.CiyVar); koyNokta.SetActive(VZSave.EnBolum >= VZSave.KoyBolum && VZKoy.Yapilabilir); nsNokta.SetActive(VZGunluk.NisanHazir);
        }
        RectTransform Alan(string ad, Vector2 boy, System.Action a) { var im = VZUI.Img(g, "px", Vector2.zero, boy, new Color(0, 0, 0, 0), null, true); im.name = ad; var b = im.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.None; b.onClick.AddListener(() => { VZHaptics.Play(VZHaptics.Kind.Light); a(); }); return im.rectTransform; }
        public void KavanozTik()
        {
            if (VZSave.kavanoz < VZSave.KavanozHedef) { VZDunya.I.Kavanoz.Zipla(); VZPaneller.Bilgi("ev.kavanoz", "ic_kavanoz", VZLoc.T("ev.kavanozBilgi")); return; }
            VZDunya.I.Kavanoz.Bosalt(); int od = VZSave.KavanozOdul; VZSave.kavanoz -= VZSave.KavanozHedef; VZSave.kavanozSira++; VZSave.bal += od; int gc = VZSave.kavanozSira % 3; VZSave.Guc(gc, 1); VZSave.Save(); VZAudio.Odul();
            VZPaneller.Odul(VZLoc.T("ev.kavanozAc"), od, gc); Yenile();
        }
        void LateUpdate()
        {
            var d = VZDunya.I; if ((surum != d.Surum || gYer != g.position) && d.Simdi == VZDunya.Bakis.Ev) { surum = d.Surum; gYer = g.position;      // guvenli alan sonradan oturunca kutu kayar: levha kutugun ustunde kalsin
                ariTik.position = VZApp.I.TuvalDunya(d.AriTuval); kavTik.position = VZApp.I.TuvalDunya(d.KavanozTuval); levha.position = VZApp.I.TuvalDunya(d.LevhaTuval); }
            if (dolu && !VZSave.reduceMotion) levha.localScale = Vector3.one * (1 + 0.05f * Mathf.Sin(VZTime.T * 5));
        }
    }

    // sol ustteki bal sayaci (dokununca dukkan)
    public static class VZBalHap
    {
        public static Text Kur(Transform ust, Vector2 yer, Vector2 capa)
        {
            var h = VZUI.Img(ust, "ui_hap", yer, new Vector2(280, 92), null, capa, true); h.name = "BalHap"; VZUI.Tikla(h.gameObject, () => VZDukkan.Ac());
            VZUI.Ikon(h.transform, "ic_bal", 104, new Vector2(-112, 6)); var t = VZUI.Sigdir(VZUI.Txt(h.transform, VZSave.bal.ToString(), 46, VZRenk.Kahve, new Vector2(12, 2), new Vector2(130, 72)), 24);
            var a = VZUI.Img(h.transform, "ui_duz", new Vector2(104, 0), new Vector2(56, 56), VZRenk.Yesil); VZUI.Ikon(a.transform, "s_arti", 40, Vector2.zero, Color.white); return t;
        }
    }
}
