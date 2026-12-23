using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace UcteUc
{
    // Haftanin Dukkani penceresi: levha, esyalarla dolan pazar tezgahi (12 esya), ilerleme ve uc odul
    public class UUHaftaPanel : UUModal
    {
        public static void Show() { if (!UUHafta.Acik) { UUToast.Show(UULoc.F("pre.locked", UUHafta.AcilisBolum)); return; } var m = Spawn<UUHaftaPanel>("Hafta"); m.Build(); }
        RectTransform odul; Text ikiYazi; Button ikiDugme;

        void Build()
        {
            BuildBase(new Vector2(960, 1500), true); int d = UUHafta.Dukkan; string ad = UUJourney.Name(d); var t = Title(UULoc.T("hf.title"), -92, 56); UUUI.Fit(t, 32); t.rectTransform.sizeDelta = new Vector2(740, 80);
            var b = Body(UULoc.F("hf.body", ad), -146, 124, 34); b.alignment = TextAnchor.UpperCenter; UUUI.Fit(b, 22);
            var kal = UUUI.Txt(cardBg.transform, UUHafta.KalanGun <= 1 ? UULoc.T("hf.last") : UULoc.F("hf.left", UUHafta.KalanGun), 30, UUColors.TeaDark, true); UUUI.Place(kal.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -292), new Vector2(760, 44)); UUUI.Fit(kal, 20);
            // tezgah: ahsap raf + levha + 3x4 esya
            var raf = UUUI.Img(cardBg.transform, "Tezgah", UUArt.Get("ui_raf", 70f), Color.white); UUUI.Place(raf.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -652), new Vector2(820, 610));
            var lev = UUUI.Img(cardBg.transform, "Levha", UUArt.Get("ui_tabela"), Color.white); lev.preserveAspect = true; UUUI.Place(lev.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -372), new Vector2(430, 430)); var lt = UUUI.Txt(lev.transform, ad, 36, UUColors.Gold, true); UUUI.Place(lt.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -40), new Vector2(330, 90)); UUUI.Fit(lt, 20);
            int say = UUHafta.Say, dolu = Mathf.FloorToInt(say * 12f / UUHafta.Esik[2]);
            for (int i = 0; i < 12; i++)
            {
                var g = UUUI.Img(raf.transform, "Goz" + i, UUArt.Get("ui_yuva"), Color.white); UUUI.Place(g.rectTransform, new Vector2(0.5f, 0.5f), new Vector2((i % 4 - 1.5f) * 180, 118 - i / 4 * 150), new Vector2(150, 140)); g.preserveAspect = false;
                var e = UUUI.Img(g.transform, "Esya", UUArt.Get(UULevels.ItemName(d, i)), i < dolu ? Color.white : new Color(0, 0, 0, 0.35f)); e.preserveAspect = true; UUUI.Place(e.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(116, 116));
            }
            var bar = UUUI.Img(cardBg.transform, "Cubuk", UUArt.Pill, UUColors.CreamDark); UUUI.Place(bar.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -1002), new Vector2(780, 58)); var f = UUUI.Img(bar.transform, "Dolu", UUArt.Pill, UUColors.Green); f.rectTransform.anchorMin = Vector2.zero; f.rectTransform.anchorMax = new Vector2(Mathf.Max(0.07f, say / (float)UUHafta.Esik[2]), 1); f.rectTransform.offsetMin = new Vector2(4, 4); f.rectTransform.offsetMax = new Vector2(-4, -4); f.enabled = say > 0;
            var s = UUUI.Txt(bar.transform, UUHafta.Bitti ? UULoc.T("hf.full") : say + " / " + UUHafta.Esik[2], 32, UUColors.Ink, true); UUUI.Stretch(s.rectTransform, 10, 2, 10, 0); UUUI.Fit(s, 20);
            odul = UUUI.Rect(cardBg.transform, "Oduller"); UUUI.Place(odul, new Vector2(0.5f, 1), new Vector2(0, -1160), new Vector2(860, 230)); Oduller();
            ikiDugme = UUUI.Btn(cardBg.transform, "Iki", new Vector2(620, 116), UUColors.Gold, () => UUAds.ShowRewarded(ok => { if (!ok || this == null) return; UUHafta.IkiKat(); UUAudio.Play("sfx_coin", 0.8f); Iki(); }, "weekly_double")); UUUI.Place((RectTransform)ikiDugme.transform, new Vector2(0.5f, 0), new Vector2(0, 96), new Vector2(620, 116)); ikiYazi = UUUI.Label(ikiDugme, "", 38, UUColors.Ink); Iki();
        }
        void Iki()
        {
            bool acik = UUHafta.Iki > 0; ikiDugme.gameObject.SetActive(!UUHafta.Bitti); ikiDugme.interactable = !acik; ikiYazi.text = acik ? UULoc.F("hf.ikiAcik", UUHafta.Iki) : UULoc.T("hf.iki"); UUUI.Fit(ikiYazi, 22);
            var yz = ikiDugme.transform.Find("Yuz"); var eski = yz.Find("Video"); if (eski != null) Destroy(eski.gameObject); if (!acik) { var v = UUUI.Icon(yz, "adfilm", new Vector2(62, 62), Color.white); v.name = "Video"; UUUI.CenterRow(v, ikiYazi, 14, 560); }
        }
        void Oduller()
        {
            for (int i = odul.childCount - 1; i >= 0; i--) Destroy(odul.GetChild(i).gameObject); string[] ik = { "coin", "purse", "chest" };
            for (int i = 0; i < 3; i++)
            {
                int k = i; bool al = UUHafta.Alindi(i), hz = UUHafta.Hazir(i); var c = UUUI.Img(odul, "Odul" + i, UUArt.Round, hz ? UUColors.A(UUColors.Gold, 0.55f) : UUColors.A(UUColors.CreamDark, 0.85f)); UUUI.Place(c.rectTransform, new Vector2(0.5f, 0.5f), new Vector2((i - 1) * 288, 0), new Vector2(272, 226));
                var ic = UUUI.Icon(c.transform, ik[i], new Vector2(88, 88), Color.white); UUUI.Place(ic.rectTransform, new Vector2(0, 1), new Vector2(66, -62), new Vector2(88, 88)); var e = UUUI.Txt(c.transform, UUHafta.Esik[i].ToString(), 44, UUColors.Ink, true); UUUI.Place(e.rectTransform, new Vector2(1, 1), new Vector2(-84, -62), new Vector2(130, 60));
                if (al) { var o = UUUI.Img(c.transform, "Onay", UUArt.Circle, UUColors.Green); UUUI.Place(o.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 58), new Vector2(82, 82)); var ck = UUUI.Icon(o.transform, "check", new Vector2(50, 50), UUColors.Cream); ck.rectTransform.anchoredPosition = Vector2.zero; continue; }
                var b = UUUI.Btn(c.transform, "Al", new Vector2(236, 96), hz ? UUColors.Green : UUColors.Cream, () => { int a = UUHafta.Al(k); if (a <= 0) return; if (k == 2) UUAudio.Win(); else UUAudio.Play("sfx_coin", 0.9f); UUHaptics.Play(UUHaptics.Kind.Success); UUApp.I.RefreshHome(); Oduller(); }, null, hz); UUUI.Place((RectTransform)b.transform, new Vector2(0.5f, 0), new Vector2(0, 58), new Vector2(236, 96)); UUUI.IconRow(b.transform.Find("Yuz"), 46, hz ? UUColors.Cream : UUColors.InkSoft, "@coin", "+" + UUHafta.Akce[i]); b.interactable = hz; if (hz) StartCoroutine(Nabiz(b.transform));
            }
        }
        IEnumerator Nabiz(Transform t) { while (t != null) { yield return UUAnim.Punch(t, 0.05f, 0.5f); yield return UUTime.Wait(0.9f); } }
    }

    // dil secimi: dilin kendi adiyla
    public class UUDilPanel : UUModal
    {
        public static void Show(bool fromGame) { var m = Spawn<UUDilPanel>("Diller"); m.Build(fromGame); }
        void Build(bool fromGame)
        {
            int n = UULoc.Langs.Length, satir = (n + 1) / 2; BuildBase(new Vector2(880, 270 + satir * 146), true); var t = Title(UULoc.T("set.lang"), -100, 58); t.rectTransform.sizeDelta = new Vector2(660, 80);
            for (int i = 0; i < n; i++)
            {
                string kod = UULoc.Langs[i]; bool secili = UUSave.lang == kod; var b = UUUI.Btn(cardBg.transform, "Dil_" + kod, new Vector2(372, 122), secili ? UUColors.Green : UUColors.Cream, () => { UUSave.lang = kod; UUSave.Save(); UUApp.I.OnLanguageChanged(); Close(() => UUSettings.Show(fromGame)); });
                UUUI.Place((RectTransform)b.transform, new Vector2(0.5f, 1), new Vector2(i % 2 == 0 ? -196 : 196, -240 - i / 2 * 146), new Vector2(372, 122)); UUUI.Label(b, UULoc.LangNames[i], 38, secili ? UUColors.Cream : UUColors.Ink);
            }
        }
    }

    // yeni ogeyi ilk kez goruldugu bolumde anlatan kart: musteri, zincir, altin, cuval, vitrin, ip
    public class UUTanitim : UUModal
    {
        static readonly string[] Ad = { "mus", "kilit", "altin", "cuval", "vitrin", "ip" }; const int Bit = 22;
        static bool Goruldu(int k) => (UUSave.tutorialDone & (1 << (Bit + k))) != 0;
        // bu bolumde gosterilecek ilk tanitim (yoksa -1)
        public static int Sirada(UUBoard b)
        {
            if (b.G == null || b.IsDaily) return -1; if (b.Musteri != null && !Goruldu(0)) return 0;
            foreach (var t in b.G.tiles) { if (t.ob == UUOb.Kilit && !Goruldu(1)) return 1; if (t.ob == UUOb.Altin && !Goruldu(2)) return 2; if (t.ob == UUOb.Vitrin && !Goruldu(4)) return 4; if (t.ob == UUOb.Ip && !Goruldu(5)) return 5; }
            return b.LevelNumber >= UUBoard.SackLevel && !Goruldu(3) ? 3 : -1;
        }
        public static void Goster(UUBoard b, Action bitti)
        {
            int k = Sirada(b); if (k < 0) { bitti?.Invoke(); return; }
            Show(k, () => { UUSave.tutorialDone |= 1 << (Bit + k); UUSave.Save(); Goster(b, bitti); });
        }
        public static void Show(int k, Action done)
        {
            var m = Spawn<UUTanitim>("Tanitim"); m.BuildBase(new Vector2(880, 1010), false); var t = m.Title(UULoc.T("tn." + Ad[k] + ".t"), -110, 60); UUUI.Fit(t, 34);
            var g = UUUI.Rect(m.cardBg.transform, "Gorsel"); UUUI.Place(g, new Vector2(0.5f, 1), new Vector2(0, -345), new Vector2(720, 330)); var isik = UUUI.Img(g, "Isik", UUArt.Get("fx_glow"), new Color(1f, 0.86f, 0.45f, 0.55f)); UUUI.Place(isik.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(560, 400)); m.Sahne(g, k);
            var b = m.Body(UULoc.T("tn." + Ad[k] + ".b"), -540, 230, 38); b.alignment = TextAnchor.UpperCenter; UUUI.Fit(b, 24); m.MainButton(UULoc.T("intro.ok"), UUColors.Green, UUColors.Cream, 92, 520, () => m.Close(done));
        }
        // ornek karolar
        RectTransform Karo(Transform g, float x, string esya, string ust = null, bool altin = false, float boy = 210)
        {
            var k = UUUI.Img(g, "Karo", UUArt.Get("karo"), altin ? new Color(1f, 0.86f, 0.50f) : Color.white); k.preserveAspect = true; UUUI.Place(k.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(x, 0), new Vector2(boy, boy * 1.09f)); if (esya != null) { var e = UUUI.Img(k.transform, "Esya", UUArt.Get(esya), Color.white); e.preserveAspect = true; UUUI.Place(e.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, boy * 0.06f), Vector2.one * boy * 0.72f); }
            if (ust != null) { var u = UUUI.Img(k.transform, "Ust", UUArt.Get(ust), Color.white); u.preserveAspect = true; UUUI.Place(u.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, boy * 0.045f), Vector2.one * boy * 0.96f); } return k.rectTransform;
        }
        void Rozet(RectTransform k, string ad, float boy) { var r = UUUI.Img(k, "Rozet", UUArt.Get(ad), Color.white); r.preserveAspect = true; UUUI.Place(r.rectTransform, new Vector2(1, 1), new Vector2(-16, -22), Vector2.one * boy); }
        void Sahne(RectTransform g, int k)
        {
            switch (k)
            {
                case 0: var p = UUUI.Img(g, "Portre", UUArt.Get("mus_0"), Color.white); p.preserveAspect = true; UUUI.Place(p.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-170, 6), new Vector2(330, 330)); Karo(g, 150, "es_cay_03", null, false, 190); var u = UUUI.Txt(g, "x3", 76, UUColors.Ink, true); UUUI.Place(u.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(300, 0), new Vector2(120, 100)); break;
                case 1: Karo(g, -150, "es_nazar_00", "ob_zincir"); Rozet(Karo(g, 150, "es_lokum_05"), "ob_anahtar", 104); break;
                case 2: Rozet(Karo(g, 0, "es_bakir_01", null, true, 240), "ob_altin", 104); break;
                case 3: Karo(g, 0, "ob_cuval", null, false, 240); break;
                case 4: var v = Karo(g, 0, "es_cini_00", "ob_vitrin", false, 250); for (int i = 0; i < 3; i++) { var c = UUUI.Img(v, "Sayac", UUArt.Get("ob_altin"), Color.white); UUUI.Place(c.rectTransform, new Vector2(0.5f, 0.5f), new Vector2((i - 1) * 46, -78), new Vector2(42, 42)); } break;
                case 5: Karo(g, -104, "es_kahve_00"); Karo(g, 104, "es_baharat_00"); var ip = UUUI.Img(g, "Ip", UUArt.Get("ob_ip"), Color.white); ip.preserveAspect = true; UUUI.Place(ip.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 8), new Vector2(270, 270)); break;
            }
        }
    }
}
