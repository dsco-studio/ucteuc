using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Vizir
{
    public static class VZPaneller
    {
        public const int SonsuzBolum = 10;
        static Text Yazi(Transform t, string s, int p, float y, Vector2 boy, Color? c = null, bool kalin = false) => VZUI.Sigdir(VZUI.Txt(t, s, p, c ?? VZRenk.Kahve, new Vector2(0, y), boy, kalin), Mathf.Min(24, p));

        // tek dugmeli bilgi karti
        public static void Bilgi(string baslik, string ikon, string metin)
        {
            var p = VZPencere.Ac("Bilgi", new Vector2(860, 760), VZLoc.T(baslik), true); VZUI.Ikon(p.ic, ikon, 250, new Vector2(0, 135)); Yazi(p.ic, metin, 44, -90, new Vector2(740, 220)); VZUI.Btn(p.ic, "yesil", VZLoc.T("tamam"), 54, new Vector2(0, -275), new Vector2(400, 130), () => p.Kapat());
        }
        public static void Ogretici(string ikon, string metin, Action bitti)
        {
            var p = VZPencere.Ac("Ogretici", new Vector2(900, 880), null, false); p.kapaninca = bitti; p.geri = () => p.Kapat(); VZUI.Img(p.ic, "fx_isik", new Vector2(0, 235), new Vector2(480, 480), VZRenk.H("FFD75A", 0.7f)); VZUI.Ikon(p.ic, ikon, 300, new Vector2(0, 235)); Yazi(p.ic, metin, 48, -90, new Vector2(780, 340)); VZUI.Btn(p.ic, "yesil", VZLoc.T("og.gir"), 56, new Vector2(0, -335), new Vector2(440, 136), () => p.Kapat());
        }
        public static void Odul(string baslik, int bal, int guc)
        {
            var p = VZPencere.Ac("Odul", new Vector2(860, 820), baslik, false); p.geri = () => { VZAudio.Coin(); p.Kapat(); }; Isin(p.ic, new Vector2(0, 90), 640); VZUI.Ikon(p.ic, "ari_kavanoz", 380, new Vector2(0, 120)).gameObject.AddComponent<VZSuzul>().Baslat();
            string[] ik = { "ic_ipucu", "ic_joker", "ic_kanat" }; var a = VZUI.Ikon(p.ic, "ic_bal", 96); var t = VZUI.Txt(p.ic, "+" + bal, 68, VZRenk.Kahve, Vector2.zero, new Vector2(200, 90)); var b = VZUI.Ikon(p.ic, ik[guc], 96); var t2 = VZUI.Txt(p.ic, "+1", 68, VZRenk.Kahve, Vector2.zero, new Vector2(120, 90));
            VZUI.Sira(p.ic, 14, -135, 0, a, t, b, t2); VZUI.Btn(p.ic, "yesil", VZLoc.T("al"), 58, new Vector2(0, -300), new Vector2(420, 136), () => { VZAudio.Coin(); p.Kapat(); });
        }
        static void Isin(Transform t, Vector2 yer, float boy) { var i = VZUI.Img(t, "fx_isin", yer, Vector2.one * boy, VZRenk.H("FFD75A", 0.75f)); i.name = "Isinlar"; i.gameObject.AddComponent<VZSpin>(); }

        // ---------------- kazandin ----------------
        public static void Kazandin(VZOyun o, int yildiz, int odul, bool bolgeBitti)
        {
            VZOlay.BolumBitti(true, o.S.ucus, yildiz, o.yardimli);
            var kel = o.Kelimeler; float ek = bolgeBitti ? 70 : 0; var p = VZPencere.Ac("Kazandin", new Vector2(940, 1280 + ek), VZLoc.T("kz.baslik" + (yildiz - 1)), false, 20); p.geri = () => VZGecis.Yap(() => VZApp.I.EvGoster()); float u = 640 + ek / 2; Isin(p.ic, new Vector2(0, u - 290), 760);
            for (int i = 0; i < 3; i++) { var m = VZUI.Ikon(p.ic, i < yildiz ? "ic_yildiz" : "ic_yildiz0", i == 1 ? 230 : 180, new Vector2((i - 1) * 215, u - (i == 1 ? 215 : 245))); if (i < yildiz && !VZSave.reduceMotion) p.StartCoroutine(Belir(m.transform, 0.25f + 0.22f * i)); }
            VZUI.Ikon(p.ic, "ari_sevinc", 300, new Vector2(0, u - 465)).gameObject.AddComponent<VZSuzul>().Baslat();
            Yazi(p.ic, VZLoc.F("kz.ucus", o.S.ucus), 50, u - 645, new Vector2(800, 70), null, true); Yazi(p.ic, string.Join("   ", kel), 38, u - 725, new Vector2(800, 110), VZRenk.KahveAcik);
            if (bolgeBitti) { var s = VZUI.Img(p.ic, "ui_btn_yesil", new Vector2(0, u - 825), new Vector2(760, 84)); VZUI.Kontur(VZUI.Sigdir(VZUI.Txt(s.transform, VZLoc.F("kz.bolge", VZLevels.BolgeAdi((o.n - 1) / VZLevels.BolgeBoy)), 44, Color.white, new Vector2(0, 5), new Vector2(700, 66)), 24), VZRenk.Kahve, 2); }
            var od = VZUI.Kutu(p.ic, "OdulSatiri", new Vector2(0, u - 850 - ek), new Vector2(600, 100)); var ib = VZUI.Ikon(od, "ic_bal", 96); var tb = VZUI.Txt(od, "+" + odul, 70, VZRenk.Kahve, Vector2.zero, new Vector2(200, 90)); VZUI.Sira(od, 12, 0, 0, ib, tb);
            bool video = VZAds.RewardedReady && odul >= 10; int n = o.n; float yy = u - 990 - ek;
            Action git = () => { var sonra = (Action)(() => VZGecis.Yap(() => VZApp.I.Oyna(n + 1))); VZAds.AfterLevel(n, sonra); Incele(n, yildiz); };
            if (video)
            {
                RectTransform vb = null; vb = VZUI.Btn(p.ic, "mavi", VZLoc.T("kz.ikikat"), 46, new Vector2(-222, yy), new Vector2(410, 136), () => VZAds.ShowRewarded(ok => { if (!ok || vb == null) return; VZSave.bal += odul; VZSave.Save(); tb.text = "+" + odul * 2; VZUI.Sira(od, 12, 0, 0, ib, tb); VZAudio.Coin(); vb.gameObject.SetActive(false); o.Yenile(); }, "double_win"), "ic_video");
                VZUI.Btn(p.ic, "yesil", VZLoc.T("kz.sonraki"), 48, new Vector2(222, yy), new Vector2(410, 136), git);
            }
            else VZUI.Btn(p.ic, "yesil", VZLoc.T("kz.sonraki"), 58, new Vector2(0, yy), new Vector2(560, 144), git);
            VZUI.Btn(p.ic, "krem", VZLoc.T("du.cik"), 38, new Vector2(0, yy - 128), new Vector2(400, 96), () => VZGecis.Yap(() => VZApp.I.EvGoster()));
        }
        static IEnumerator Belir(Transform t, float bekle) { t.localScale = Vector3.zero; yield return VZTime.Wait(bekle); if (t == null) yield break; VZAudio.Harf(3 + Mathf.RoundToInt(bekle * 10)); yield return VZAnim.Run(0.35f, k => { if (t != null) t.localScale = Vector3.one * VZAnim.OutBack(k, 2.4f); }); }
        static void Incele(int n, int y)
        {
            // 8., 25. ve 80. bolumden sonra birer kez, yalniz 2-3 yildizla bitince (Apple yilda en fazla 3 kez gosterir)
            int bit = n >= 80 ? 4 : n >= 25 ? 2 : n >= 8 ? 1 : 0; if (bit == 0 || y < 2 || (VZSave.puan & bit) != 0) return;
            VZSave.puan |= bit | (bit - 1); VZSave.Save(); VZApp.I.StartCoroutine(VZAnim.Delay(1.2f, () => VZOlay.PuanIste(n)));
        }

        // ---------------- ucus bitti ----------------
        const int EkFiyat = 90;
        public static void Kaybettin(VZOyun o)
        {
            var p = VZPencere.Ac("Kaybettin", new Vector2(900, 1180), VZLoc.T("kb.baslik"), false); p.geri = () => VZGecis.Yap(() => VZApp.I.EvGoster()); VZUI.Ikon(p.ic, "ari_uzgun", 330, new Vector2(0, 305)); Yazi(p.ic, o.S.kalanCicek > 0 ? VZLoc.F("kb.kalan", o.S.kalanCicek) : VZLoc.T("kb.kovan"), 44, 75, new Vector2(800, 130));
            bool video = o.EkVideoVar && VZAds.RewardedReady; float y = -70;
            if (video) VZUI.Btn(p.ic, "mavi", VZLoc.T("kb.iki"), 54, new Vector2(-205, y), new Vector2(390, 140), () => VZAds.ShowRewarded(ok => { if (!ok) return; o.EkVideoVar = false; p.Kapat(() => o.UcusEkle(2)); }, "continue"), "ic_video");
            var b = VZUI.Btn(p.ic, "amber", VZLoc.T("kb.iki"), 54, new Vector2(video ? 205 : 0, y), new Vector2(video ? 390 : 520, 140), () => { if (VZSave.bal < EkFiyat) { VZToast.Show(VZLoc.T("balYok")); VZDukkan.Ac(); return; } VZSave.bal -= EkFiyat; VZSave.Save(); VZOlay.Harcadi(EkFiyat, "continue"); VZAudio.Coin(); p.Kapat(() => o.UcusEkle(2)); });
            var bt = b.GetComponentInChildren<Text>(); var bi = VZUI.Ikon(b, "ic_bal", 62); var bf = VZUI.Txt(b, EkFiyat.ToString(), 50, VZRenk.Kahve, Vector2.zero, new Vector2(100, 90)); bt.resizeTextForBestFit = false; bt.fontSize = video ? 46 : 54; VZUI.Sira(b, 12, 6, video ? 340 : 470, bt, bi, bf);
            VZUI.Btn(p.ic, "krem", VZLoc.T("kb.geri"), 46, new Vector2(0, y - 155), new Vector2(560, 124), () => p.Kapat(() => o.GeriAl()), "ic_geri");
            VZUI.Btn(p.ic, "yesil", VZLoc.T("kb.yeniden"), 50, new Vector2(0, y - 300), new Vector2(560, 130), () => VZGecis.Yap(() => VZApp.I.Tekrar(o))); VZUI.Btn(p.ic, "krem", VZLoc.T("du.cik"), 38, new Vector2(0, y - 412), new Vector2(400, 92), () => VZGecis.Yap(() => VZApp.I.EvGoster()));
        }

        // ---------------- mola ----------------
        public static void Duraklat(VZOyun o)
        {
            var p = VZPencere.Ac("Mola", new Vector2(860, 1030), VZLoc.T("du.baslik"), true); AcKapa(p.ic, new Vector2(0, 285));
            VZUI.Btn(p.ic, "yesil", VZLoc.T("du.devam"), 56, new Vector2(0, 105), new Vector2(600, 136), () => p.Kapat());
            VZUI.Btn(p.ic, "krem", VZLoc.T("du.yeniden"), 48, new Vector2(0, -50), new Vector2(600, 124), () => { if (o.sonsuz) o.SonsuzKaydet(); VZGecis.Yap(() => VZApp.I.Tekrar(o)); });
            VZUI.Btn(p.ic, "krem", VZLoc.T("du.nasil"), 48, new Vector2(0, -190), new Vector2(600, 124), () => Nasil()); VZUI.Btn(p.ic, "krem", VZLoc.T("du.cik"), 48, new Vector2(0, -330), new Vector2(600, 124), () => { if (o.sonsuz) o.SonsuzKaydet(); VZGecis.Yap(() => VZApp.I.EvGoster()); });
        }
        // muzik / ses / titresim uclusu
        static void AcKapa(Transform t, Vector2 yer)
        {
            string[] ik = { "ic_muzik", "ic_ses", "ic_titresim" }, ad = { "ayar.muzik", "ayar.ses", "ayar.titresim" };
            for (int i = 0; i < 3; i++)
            {
                int j = i; float x = yer.x + (i - 1) * 230; RectTransform h = null; Image ikon = null; Func<bool> al = () => j == 0 ? VZSave.music : j == 1 ? VZSave.sfx : VZSave.haptics;
                Action boya = () => { bool a = al(); h.GetComponent<Image>().sprite = VZArt.Get(a ? "hb_amber" : "hb_gri"); ikon.color = a ? Color.white : new Color(1, 1, 1, 0.4f); };
                h = VZUI.Hex(t, "amber", ik[i], 156, new Vector2(x, yer.y + 20), () => { if (j == 0) VZSave.music = !VZSave.music; else if (j == 1) VZSave.sfx = !VZSave.sfx; else VZSave.haptics = !VZSave.haptics; VZSave.Save(); VZAudio.ApplyAmbience(); boya(); }); ikon = h.GetChild(0).GetComponent<Image>(); boya();
                VZUI.Sigdir(VZUI.Txt(t, VZLoc.T(ad[i]), 36, VZRenk.KahveAcik, new Vector2(x, yer.y - 84), new Vector2(220, 50)), 22);
            }
        }
        public static void Nasil()
        {
            var p = VZPencere.Ac("Nasil", new Vector2(980, 1660), VZLoc.T("du.nasil"), true); string[] ik = { "ari_uc", "ic_kanat", "ari_dusun", "hex_mum", "ic_gonca", "ic_joker", "ic_kovan", "ic_zambak", "c_unutmabeni" }; int[] b = { 1, 2, 3, 9, 21, 36, 56, 81, 141 };
            for (int i = 0; i < 9; i++) { float y = 664 - i * 169; var k = VZUI.Img(p.ic, "ui_kart", new Vector2(0, y), new Vector2(890, 159)); VZUI.Ikon(k.transform, ik[i], 124, new Vector2(-355, 0)); VZUI.Sigdir(VZUI.Txt(k.transform, VZLoc.T("og." + b[i]).Replace("\n\n", " "), 36, VZRenk.Kahve, new Vector2(80, 0), new Vector2(700, 146), false, TextAnchor.MiddleLeft), 24); }
        }

        // ---------------- ayarlar ----------------
        public static void Ayarlar()
        {
            int dil = VZLoc.Langs.Length; float dk = dil > 2 ? 116 : 0; var p = VZPencere.Ac("Ayarlar", new Vector2(920, 1450 + dk), VZLoc.T("ayar.baslik"), true); var kok = VZUI.Kutu(p.ic, "Icerik", new Vector2(0, 60 + dk / 2), new Vector2(900, 1330)); AcKapa(kok, new Vector2(0, 450));
            Anahtar(kok, "ayar.hatirlat", 265, () => VZSave.remind, v => { VZSave.remind = v; VZSave.Save(); VZPush.OnSettingChanged(v); }); Anahtar(kok, "ayar.hareket", 145, () => VZSave.reduceMotion, v => { VZSave.reduceMotion = v; VZSave.Save(); }); Anahtar(kok, "ayar.buyuk", 25, () => VZSave.buyuk, v => { VZSave.buyuk = v; VZSave.Save(); p.Kapat(() => { VZApp.I.EvGoster(); Ayarlar(); }); });
            var d = VZUI.Img(kok, "ui_kart", new Vector2(0, -162 - dk / 2), new Vector2(800, 220 + dk)); float du = 44 + dk / 2; VZUI.Ikon(d.transform, "ic_dil", 84, new Vector2(-330, du)); VZUI.Sigdir(VZUI.Txt(d.transform, VZLoc.T("ayar.dil"), 40, VZRenk.Kahve, new Vector2(-155, du), new Vector2(240, 60), true, TextAnchor.MiddleLeft), 24);
            for (int i = 0; i < dil; i++) { string l = VZLoc.Langs[i]; bool s = VZSave.lang == l; VZUI.Btn(d.transform, s ? "yesil" : "krem", VZLoc.Adlar[i], 38, new Vector2(78 + i % 2 * 206, du - i / 2 * 108), new Vector2(200, 92), () => { if (!s) VZApp.I.DilDegis(l); }); }
            VZUI.Sigdir(VZUI.Txt(d.transform, VZLoc.T("ayar.dilNot"), 32, VZRenk.KahveAcik, new Vector2(0, -58 - dk / 2), new Vector2(740, 60), false), 22);
            float y0 = -345 - dk; VZUI.Btn(kok, "krem", VZLoc.T("du.nasil"), 42, new Vector2(0, y0), new Vector2(620, 108), () => Nasil()); VZUI.Btn(kok, "krem", VZLoc.T("dk.geriYukle"), 42, new Vector2(0, y0 - 120), new Vector2(620, 108), () => VZStore.Restore(null));
            bool izin = VZAds.PrivacyOptionsRequired; VZUI.Btn(kok, "krem", VZLoc.T("ayar.gizlilik"), 40, new Vector2(izin ? -160 : 0, y0 - 240), new Vector2(izin ? 300 : 620, 108), () => Application.OpenURL(GizlilikUrl)); if (izin) VZUI.Btn(kok, "krem", VZLoc.T("ayar.izin"), 40, new Vector2(160, y0 - 240), new Vector2(300, 108), () => VZAds.ShowPrivacyOptions());
            VZUI.Txt(kok, "v" + Application.version + "  ·  D&S Co.", 30, VZRenk.KahveAcik, new Vector2(0, y0 - 340), new Vector2(600, 44), false);
        }
        public static string GizlilikUrl => "https://dsco-studio.github.io/vizir/" + (VZSave.lang == "tr" ? "gizlilik.html" : "privacy.html");
        static void Anahtar(Transform t, string ad, float y, Func<bool> al, Action<bool> yaz)
        {
            var k = VZUI.Img(t, "ui_kart", new Vector2(0, y), new Vector2(800, 108)); VZUI.Sigdir(VZUI.Txt(k.transform, VZLoc.T(ad), 42, VZRenk.Kahve, new Vector2(-90, 1), new Vector2(540, 70), true, TextAnchor.MiddleLeft), 24);
            var b = VZUI.Img(k.transform, "ui_bar", new Vector2(300, 0), new Vector2(132, 72), null, null, true); var y1 = VZUI.Img(b.transform, "ui_duz", Vector2.zero, new Vector2(52, 52), Color.white); y1.pixelsPerUnitMultiplier = 1.6f; Action boya = () => { b.color = al() ? VZRenk.H("8FE04A") : Color.white; y1.rectTransform.anchoredPosition = new Vector2(al() ? 30 : -30, 0); };
            VZUI.Tikla(b.gameObject, () => { yaz(!al()); boya(); }); boya();
        }

        // ---------------- Uzun Ucus ----------------
        public static void SonsuzKart()
        {
            var p = VZPencere.Ac("SonsuzKart", new Vector2(920, 1080), VZLoc.T("ss.baslik"), true); VZUI.Img(p.ic, "fx_isik", new Vector2(0, 245), new Vector2(560, 560), VZRenk.H("7CC9F2", 0.6f)); VZUI.Ikon(p.ic, "ari_uc", 380, new Vector2(0, 245)).gameObject.AddComponent<VZSuzul>().Baslat();
            Yazi(p.ic, VZLoc.T("ss.metin"), 42, -85, new Vector2(830, 260)); if (VZSave.sonsuzRekor > 0) Yazi(p.ic, VZLoc.F("ss.rekor", VZSave.sonsuzRekor), 50, -255, new Vector2(700, 70), VZRenk.BalKoyu, true); VZUI.Btn(p.ic, "amber", VZLoc.T("ss.basla"), 58, new Vector2(0, -395), new Vector2(560, 144), () => VZGecis.Yap(() => VZApp.I.SonsuzOyna()));
        }
        public static void SonsuzSon(int puan, int kelime, string uzun, bool rekor, int odul, bool video, Action devam)
        {
            var o = VZApp.I.Oyun; var p = VZPencere.Ac("SonsuzSon", new Vector2(900, 1190), VZLoc.T(rekor ? "ss.yeni" : "ss.bitti"), false); p.geri = () => { o.SonsuzKaydet(); VZGecis.Yap(() => VZApp.I.EvGoster()); }; if (rekor) Isin(p.ic, new Vector2(0, 300), 640); VZUI.Ikon(p.ic, rekor ? "ari_sevinc" : "ari_uzgun", 310, new Vector2(0, 320));
            Yazi(p.ic, puan.ToString(), 130, 92, new Vector2(700, 160), VZRenk.BalKoyu, true); Yazi(p.ic, VZLoc.F("ss.kelime", kelime, uzun.Length > 0 ? uzun : "-"), 42, -10, new Vector2(780, 70)); var a = VZUI.Ikon(p.ic, "ic_bal", 82); var t = VZUI.Txt(p.ic, "+" + odul, 60, VZRenk.Kahve, Vector2.zero, new Vector2(200, 90)); VZUI.Sira(p.ic, 12, -100, 0, a, t);
            float y = -225; if (video) VZUI.Btn(p.ic, "mavi", VZLoc.T("ss.can"), 50, new Vector2(0, y), new Vector2(560, 128), () => VZAds.ShowRewarded(ok => { if (ok) p.Kapat(devam); }, "endless_continue"), "ic_video");
            VZUI.Btn(p.ic, "yesil", VZLoc.T("ss.tekrar"), 54, new Vector2(0, video ? y - 142 : y - 40), new Vector2(560, 134), () => { o.SonsuzKaydet(); VZGecis.Yap(() => VZApp.I.SonsuzOyna()); }); VZUI.Btn(p.ic, "krem", VZLoc.T("du.cik"), 40, new Vector2(0, video ? y - 262 : y - 185), new Vector2(400, 96), () => { o.SonsuzKaydet(); VZGecis.Yap(() => VZApp.I.EvGoster()); });
        }

        public static void ReklamsizOner()
        {
            var p = VZPencere.Ac("Reklamsiz", new Vector2(900, 1000), null, true); VZUI.Ikon(p.ic, "ic_tac", 260, new Vector2(0, 285)); Yazi(p.ic, VZLoc.T("rk.baslik"), 56, 90, new Vector2(780, 130), null, true); Yazi(p.ic, VZLoc.T("rk.metin"), 42, -55, new Vector2(760, 180));
            VZUI.Btn(p.ic, "yesil", VZStore.Price(VZStore.NoAdsId), 56, new Vector2(0, -230), new Vector2(480, 136), () => VZStore.BuyNoAds(ok => { if (ok) p.Kapat(); })); VZUI.Btn(p.ic, "krem", VZLoc.T("rk.hayir"), 42, new Vector2(0, -370), new Vector2(400, 104), () => p.Kapat());
        }
    }

    // ---------------- Cayirlar (bolge ve bolum secimi) ----------------
    public static class VZHarita
    {
        public static RectTransform Kaydir(Transform t, Vector2 yer, Vector2 boy, float icBoy)
        {
            var k = VZUI.Img(t, "ui_cukur", yer, boy, null, null, true); k.name = "Liste"; var m = VZUI.Doldur(VZUI.Kutu(k.transform, "Gorunum", Vector2.zero, Vector2.zero), 12, 14, 12, 14); m.gameObject.AddComponent<RectMask2D>();
            var ic = VZUI.Kutu(m, "Icerik", Vector2.zero, new Vector2(0, icBoy)); ic.anchorMin = new Vector2(0, 1); ic.anchorMax = new Vector2(1, 1); ic.pivot = new Vector2(0.5f, 1); ic.sizeDelta = new Vector2(0, icBoy);
            var s = k.gameObject.AddComponent<ScrollRect>(); s.viewport = m; s.content = ic; s.horizontal = false; s.movementType = ScrollRect.MovementType.Elastic; s.scrollSensitivity = 40; s.decelerationRate = 0.12f; return ic;
        }
        public static void Ac()
        {
            int say = VZLevels.BolgeSayisi; float sat = 196; var p = VZPencere.Ac("Harita", new Vector2(980, 1520), VZLoc.T("hr.baslik"), true); bool usta = VZSave.level > VZLevels.Count; float ust = usta ? 90 : 0; if (usta) VZUI.Sigdir(VZUI.Txt(p.ic, VZLoc.F("hr.usta", VZSave.level), 40, VZRenk.BalKoyu, new Vector2(0, 610), new Vector2(840, 70)), 24);
            var ic = Kaydir(p.ic, new Vector2(0, -35 - ust / 2), new Vector2(900, 1370 - ust), say * sat + 16); int simdi = Mathf.Min(say - 1, (VZSave.level - 1) / VZLevels.BolgeBoy);
            for (int b = 0; b < say; b++)
            {
                int j = b, ilk = b * VZLevels.BolgeBoy + 1; bool acik = VZSave.level >= ilk; var k = VZUI.Img(ic, "ui_kart", new Vector2(0, -8 - sat * (b + 0.5f)), new Vector2(850, sat - 14), acik ? Color.white : new Color(0.86f, 0.84f, 0.8f), VZUI.Ust, true); k.name = "Bolge" + b;
                VZUI.Ikon(k.transform, VZLevels.CicekAdi(b), 146, new Vector2(-330, 0), acik ? Color.white : new Color(1, 1, 1, 0.45f)); VZUI.Sigdir(VZUI.Txt(k.transform, VZLevels.BolgeAdi(b), 46, VZRenk.Kahve, new Vector2(22, 34), new Vector2(520, 70), true, TextAnchor.MiddleLeft), 26);
                if (!acik) { VZUI.Sigdir(VZUI.Txt(k.transform, VZLoc.F("hr.kilit", ilk), 34, VZRenk.KahveAcik, new Vector2(22, -36), new Vector2(520, 50), false, TextAnchor.MiddleLeft), 22); VZUI.Ikon(k.transform, "ic_kilit", 92, new Vector2(345, 0)); continue; }
                int y = 0; for (int i = 0; i < VZLevels.BolgeBoy; i++) y += VZSave.Yildiz(ilk + i); var bar = VZUI.Img(k.transform, "ui_bar", new Vector2(-73, -38), new Vector2(330, 44)); float o = y / (float)(VZLevels.BolgeBoy * 3); if (o > 0) { var dl = VZUI.Img(bar.transform, "ui_dolgu", new Vector2(6, 0), new Vector2(Mathf.Max(34, 318 * o), 32), null, new Vector2(0, 0.5f)); dl.pixelsPerUnitMultiplier = 1.4f; dl.rectTransform.pivot = new Vector2(0, 0.5f); }
                VZUI.Ikon(k.transform, "ic_yildiz", 56, new Vector2(134, -38)); VZUI.Txt(k.transform, y + "/" + VZLevels.BolgeBoy * 3, 36, VZRenk.Kahve, new Vector2(240, -37), new Vector2(140, 50), true, TextAnchor.MiddleLeft);
                if (b == simdi && !usta) VZUI.Ikon(k.transform, "ari_uc", 130, new Vector2(345, 14)); VZUI.Tikla(k.gameObject, () => Bolge(j));
            }
            ic.anchoredPosition = new Vector2(0, Mathf.Clamp((simdi - 2) * sat, 0, Mathf.Max(0, say * sat + 16 - 1340 + ust)));
        }
        public static void Bolge(int b)
        {
            var p = VZPencere.Ac("BolgeKarti", new Vector2(960, 1290), VZLevels.BolgeAdi(b), true); int ilk = b * VZLevels.BolgeBoy + 1; VZUI.Ikon(p.ic, VZLevels.CicekAdi(b), 170, new Vector2(0, 450));
            for (int i = 0; i < VZLevels.BolgeBoy; i++)
            {   // petek duzeni: 4-3-4-3-4... yerine 4'lu bes satir (tek satirlar kaymaz, hepsi ortali)
                int m = ilk + i; bool acik = m <= VZSave.level; int y = VZSave.Yildiz(m); float x = (i % 4 - 1.5f) * 212, yy = 260 - (i / 4) * 196; bool simdi = m == VZSave.level;
                var h = VZUI.Hex(p.ic, !acik ? "gri" : simdi ? "amber" : y > 0 ? "yesil" : "krem", null, 178, new Vector2(x, yy), () => { if (acik) VZGecis.Yap(() => VZApp.I.Oyna(m)); else VZToast.Show(VZLoc.F("hr.kilit", m)); }); var t = VZUI.Txt(h, m.ToString(), 56, y > 0 && !simdi ? Color.white : VZRenk.Kahve, new Vector2(0, y > 0 ? 22 : 4), new Vector2(140, 80)); if (y > 0 && !simdi) VZUI.Kontur(t, VZRenk.YesilKoyu, 2); if (!acik) t.color = VZRenk.A(VZRenk.Kahve, 0.45f);
                if (y > 0) for (int s = 0; s < 3; s++) VZUI.Ikon(h, s < y ? "ic_yildiz" : "ic_yildiz0", 42, new Vector2((s - 1) * 38, -36));
            }
        }
    }

    // ---------------- Harf Petegi: her harfle bulunan farkli kelimeler ----------------
    public static class VZHarfPetegi
    {
        static readonly int[] Hedef = { 5, 20, 60 }, OdulB = { 15, 40, 100 }; static Dictionary<char, int> sozluk; static string sozDil;
        static string Harfler { get { switch (VZSave.lang) { case "tr": return "ABCÇDEFGHIİJKLMNOÖPRSŞTUÜVYZ"; case "de": return "ABCDEFGHIJKLMNOPQRSTUVWZÄÖÜ"; case "es": return "ABCDEFGHIJLMNOPQRSTUVYZ"; default: return "ABCDEFGHIJKLMNOPQRSTUVWXYZ"; } } }
        static int HedefOf(char c, int k) { if (sozluk == null || sozDil != VZSave.lang) { sozDil = VZSave.lang; sozluk = new Dictionary<char, int>(); var d = VZLevels.Yaygin; for (int i = 0; i < d.Count; i++) { sozluk.TryGetValue(d[i][0], out int n); sozluk[d[i][0]] = n + 1; } } sozluk.TryGetValue(c, out int az); return Mathf.Min(Hedef[k], Mathf.Max(k + 1, az * (k + 1) / 4)); }
        static Dictionary<char, int> Say() { var d = new Dictionary<char, int>(); foreach (var w in VZSave.Kelimeler()) { d.TryGetValue(w[0], out int n); d[w[0]] = n + 1; } return d; }
        public static bool OdulVar() { var s = Say(); foreach (char c in Harfler) { int o = VZSave.HarfOdul(c); s.TryGetValue(c, out int n); if (o < 3 && n >= HedefOf(c, o)) return true; } return false; }
        public static void Ac()
        {
            var p = VZPencere.Ac("HarfPetegi", new Vector2(1000, 1500), VZLoc.T("hp.baslik"), true); int top = VZSave.Kelimeler().Count; VZUI.Sigdir(VZUI.Txt(p.ic, VZLoc.T("hp.metin"), 38, VZRenk.KahveAcik, new Vector2(0, 595), new Vector2(840, 110), false), 24);
            string enU = ""; foreach (var w in VZSave.Kelimeler()) if (w.Length > enU.Length) enU = w; var alt = VZUI.Img(p.ic, "ui_kart", new Vector2(0, -630), new Vector2(880, 120)); var altT = VZUI.Sigdir(VZUI.Txt(alt.transform, top == 0 ? VZLoc.T("hp.toplam0") : VZLoc.F("hp.toplam", top, enU), 40, VZRenk.Kahve, new Vector2(0, 1), new Vector2(820, 90)), 24);
            string hs = Harfler; int[] sira = hs.Length == 28 ? new[] { 5, 4, 5, 4, 5, 5 } : hs.Length == 27 ? new[] { 5, 4, 5, 4, 5, 4 } : hs.Length == 23 ? new[] { 5, 4, 5, 4, 5 } : new[] { 5, 4, 5, 4, 5, 3 }; float h = 182, w0 = h * 0.875f + 6, y0 = 440; int i = 0; var say = Say();
            for (int r = 0; r < sira.Length; r++) for (int k = 0; k < sira[r]; k++, i++)
            {
                char c = hs[i]; int o = VZSave.HarfOdul(c); say.TryGetValue(c, out int n); int hd = o < 3 ? HedefOf(c, o) : 0; bool al = o < 3 && n >= hd; float ek = r == sira.Length - 1 && sira[r] == sira[r - 1] ? h * 0.24f : 0; string[] renk = { "krem", "yesil", "amber", "amber" };
                RectTransform x = null; Text ht = null, nt = null; Action doldur = null; x = VZUI.Hex(p.ic, renk[o], null, h, new Vector2((k - (sira[r] - 1) / 2f) * w0, y0 - r * h * 0.86f - ek), () =>
                {
                    int oo = VZSave.HarfOdul(c); say.TryGetValue(c, out int nn);
                    if (oo < 3 && nn >= HedefOf(c, oo)) { VZSave.HarfOdulYaz(c, oo + 1); VZSave.bal += OdulB[oo]; VZSave.Save(); VZAudio.Odul(); VZParca.Sac(x, Vector2.zero, "ic_bal", 10, 520, 44); x.GetComponent<Image>().sprite = VZArt.Get("hb_" + renk[oo + 1]); VZToast.Show("+" + OdulB[oo] + " " + VZLoc.F("dk.adet", "").Trim()); VZApp.I.Yenile(); doldur(); return; }
                    altT.text = oo >= 3 ? VZLoc.F("hp.bitti", c) : VZLoc.F("hp.harf", c, nn, HedefOf(c, oo));
                });
                ht = VZUI.Txt(x, c.ToString(), 74, VZRenk.Kahve, new Vector2(0, 22), new Vector2(120, 100)); nt = VZUI.Txt(x, "", 30, VZRenk.KahveAcik, new Vector2(0, -40), new Vector2(120, 40)); var nokta = VZUI.Ikon(x, "ic_hediye", 62, new Vector2(52, 62));
                doldur = () => { int oo = VZSave.HarfOdul(c); say.TryGetValue(c, out int nn); nt.text = oo >= 3 ? nn.ToString() : nn + "/" + HedefOf(c, oo); nt.color = oo == 0 ? VZRenk.KahveAcik : VZRenk.Kahve; nokta.gameObject.SetActive(oo < 3 && nn >= HedefOf(c, oo)); }; doldur();
            }
        }
    }

    // ---------------- Balci (dukkan) ----------------
    public class VZDukkan : MonoBehaviour
    {
        static VZDukkan acik; Text bal; readonly List<Action> tazele = new List<Action>(); const int BedavaBal = 40;
        public static void Yenile() { if (acik != null) { acik.bal.text = VZSave.bal.ToString(); foreach (var t in acik.tazele) t(); } }
        public static void Ac()
        {
            if (acik != null) return; VZOlay.Gonder("shop_open", "level", VZSave.level, "coins", VZSave.bal); var p = VZPencere.Ac("Dukkan", new Vector2(1000, 1540), VZLoc.T("dk.baslik"), true); var d = p.gameObject.AddComponent<VZDukkan>(); acik = d; var ust = VZUI.Kutu(p.ic, "BalSatiri", new Vector2(0, 620), new Vector2(500, 90)); var ib = VZUI.Ikon(ust, "ic_bal", 84); d.bal = VZUI.Txt(ust, VZSave.bal.ToString(), 58, VZRenk.Kahve, Vector2.zero, new Vector2(240, 80)); Action dz = () => VZUI.Sira(ust, 10, 0, 0, ib, d.bal); dz(); d.tazele.Add(dz);
            float sat = 176, y = 0; var ic = VZHarita.Kaydir(p.ic, new Vector2(0, -70), new Vector2(930, 1290), 9 * sat + 20);
            RectTransform Satir(string ikon, string ad, string alt, string dugme, string renk, string dIkon, Action a, out Text dT)
            {
                var k = VZUI.Img(ic, "ui_kart", new Vector2(0, -10 - sat * (y + 0.5f)), new Vector2(886, sat - 14), null, VZUI.Ust, true); y++; VZUI.Ikon(k.transform, ikon, 128, new Vector2(-355, 0)); VZUI.Sigdir(VZUI.Txt(k.transform, ad, 42, VZRenk.Kahve, new Vector2(-62, 34), new Vector2(430, 60), true, TextAnchor.MiddleLeft), 24); VZUI.Sigdir(VZUI.Txt(k.transform, alt, 33, VZRenk.KahveAcik, new Vector2(-62, -30), new Vector2(430, 78), false, TextAnchor.MiddleLeft), 20);
                var b = VZUI.Btn(k.transform, renk, dugme, 40, new Vector2(302, 0), new Vector2(236, 104), a, dIkon); dT = b.GetComponentInChildren<Text>(); return b;
            }
            Satir("ic_kavanoz", VZLoc.T("dk.bedava"), VZLoc.F("dk.bedavaAlt", BedavaBal), "+" + BedavaBal, "mavi", "ic_video", () => VZAds.ShowRewarded(ok => { if (ok) { VZSave.bal += BedavaBal; VZSave.Save(); VZAudio.Coin(); VZApp.I.Yenile(); } }, "shop"), out _);
            string[] gi = { "ic_ipucu", "ic_joker", "ic_kanat" }; for (int i = 0; i < 3; i++) { int j = i; Text at = null; Satir(gi[i], VZLoc.T("dk.guc" + i), VZLoc.T("dk.guc" + i + "Alt"), VZOyun.Fiyat(i).ToString(), "amber", "ic_bal", () => { if (VZSave.bal < VZOyun.Fiyat(j)) { VZToast.Show(VZLoc.T("balYok")); return; } VZSave.bal -= VZOyun.Fiyat(j); VZOlay.Harcadi(VZOyun.Fiyat(j), "shop_helper" + j); VZSave.Guc(j, 1); VZSave.Save(); VZAudio.Coin(); VZApp.I.Yenile(); }, out _); var kart = ic.GetChild(ic.childCount - 1); var rz = VZUI.Img(kart, "ui_duz", new Vector2(-326, 54), new Vector2(60, 50), VZRenk.Yesil); rz.name = "Rozet"; at = VZUI.Txt(rz.transform, "", 30, Color.white, new Vector2(0, 1), new Vector2(110, 52)); Action ry = () => { at.text = "x" + VZSave.Guc(j); rz.rectTransform.sizeDelta = new Vector2(Mathf.Max(60, 28 + 17 * at.text.Length), 50); }; ry(); d.tazele.Add(ry); }
            var ur = new[] { (VZStore.NoAdsId, "ari_uc", "dk.reklamsiz", VZLoc.T("dk.reklamsizAlt")), (VZStore.MasterId, "ic_tac", "dk.usta", VZLoc.F("dk.ustaAlt", VZStore.MasterCoins, VZStore.MasterBoosters)), (VZStore.BalS, "ic_bal1", "dk.bal1", VZLoc.F("dk.adet", VZStore.CoinsOf(VZStore.BalS))), (VZStore.BalM, "ic_bal2", "dk.bal2", VZLoc.F("dk.adet", VZStore.CoinsOf(VZStore.BalM))), (VZStore.BalL, "ic_bal3", "dk.bal3", VZLoc.F("dk.adet", VZStore.CoinsOf(VZStore.BalL))) };
            foreach (var u in ur)
            {
                string id = u.Item1; Func<bool> var = () => id == VZStore.NoAdsId ? VZSave.noAds : id == VZStore.MasterId && VZStore.MasterOwned; var b = Satir(u.Item2, VZLoc.T(u.Item3), u.Item4, var() ? VZLoc.T("dk.alindi") : VZStore.Price(id), var() ? "gri" : "yesil", null, () => { if (!var()) VZStore.Buy(id, ok => VZApp.I.Yenile()); }, out var dt); d.tazele.Add(() => { dt.text = var() ? VZLoc.T("dk.alindi") : VZStore.Price(id); b.GetComponent<Image>().sprite = VZArt.Get(var() ? "ui_btn_gri" : "ui_btn_yesil"); });
            }
        }
        void OnDestroy() { if (acik == this) acik = null; }
    }
}
