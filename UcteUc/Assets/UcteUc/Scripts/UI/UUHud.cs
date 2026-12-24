using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UcteUc
{
    // Oyun ici arayuz (2.0, 24 Ara 2026): ustte tenteden iple sarkan bolum tabelasi (zor bolumde kirmizi), solda ayarlar topuzu (bastan baslatma ayarlarda), sagda Akce;
    // altta ahsap tezgah ve dort renkli blok (Geri Al, Karistir, Miknatis, Yan Tezgah). Musterinin istegi sokaktaki bebekten cikan baloncuktadir.
    public class UUHud : MonoBehaviour
    {
        public const int UndoPrice = 120, ShufflePrice = 160, MagnetPrice = 200, SidePrice = 180;
        public const int WidePrice = UndoPrice, BombPrice = ShufflePrice, WaterPrice = SidePrice;      // (eski adlar: Carsi paneli kullaniyor)
        public const int HintCooldown = 12;

        UUBoard board;
        RectTransform root, coinPill, setRt, plakaRt, tezgahRt;
        Text levelText, coinText, hardText;
        Image hardBadge, plaka; readonly RectTransform[] ip = new RectTransform[2];
        CanvasGroup group;
        int shownCoins, surum = -1;
        Coroutine coinCo;
        static readonly string[] Guc = { "undo", "shuffle", "magnet", "side" };
        readonly Dictionary<string, (Image badge, Text text, Image kenar)> badges = new Dictionary<string, (Image, Text, Image)>(); static readonly string[] Blok = { "ab_geri", "ab_karistir", "ab_miknatis", "ab_yantez" };
        readonly Dictionary<string, Button> btns = new Dictionary<string, Button>();

        public RectTransform CoinTarget => coinPill;

        public static UUHud Create(RectTransform safe, UUBoard board)
        {
            var rt = UUUI.Rect(safe, "Hud");
            UUUI.Stretch(rt);
            var h = rt.gameObject.AddComponent<UUHud>();
            h.root = rt; h.board = board; h.Build();
            return h;
        }

        void Build()
        {
            group = UUUI.Group(gameObject);
            // alt tezgah: raftan sonra baslar, ekranin altina tasar
            tezgahRt = UUUI.Rect(root, "Tezgah"); tezgahRt.anchorMin = Vector2.zero; tezgahRt.anchorMax = new Vector2(1, 0); tezgahRt.pivot = new Vector2(0.5f, 1); tezgahRt.sizeDelta = new Vector2(0, 600);
            var ti = tezgahRt.gameObject.AddComponent<RawImage>(); ti.texture = UUArt.Get("ab_tezgah2").texture; ti.raycastTarget = false; tezgahRt.gameObject.AddComponent<UUSerit>().en = 1440;

            var set = UUUI.Topuz(root, "Ayarlar", "settings", new Vector2(0, 1), Vector2.zero, () => UUApp.I.OpenSettings(true)); setRt = (RectTransform)set.transform;

            for (int k = 0; k < 2; k++) { var c = UUUI.Img(root, "Ip", UUArt.Px, UUColors.Hex("8A5A30")); ip[k] = c.rectTransform; UUUI.Stretch(UUUI.Img(c.transform, "Isik", UUArt.Px, UUColors.Hex("D9A868")).rectTransform, 2, 0, 4, 0); }
            plaka = UUUI.Parca(root, "BolumTabelasi", "ab_bolum"); plakaRt = plaka.rectTransform;
            levelText = UUUI.Txt(plaka.transform, "", 54, UUColors.Cream, true); UUUI.Place(levelText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 17), new Vector2(392, 76)); UUUI.Fit(levelText, 24);

            hardBadge = UUUI.Img(root, "ZorRozeti", UUArt.Pill, UUColors.Cream);
            hardText = UUUI.Txt(hardBadge.transform, "", 30, UUColors.Tea, true);
            UUUI.Stretch(hardText.rectTransform, 0, 1, 0, 0);
            hardText.horizontalOverflow = HorizontalWrapMode.Overflow;

            coinPill = UUUI.Parca(root, "Akce", "ab_hap").rectTransform;
            var ci = UUUI.Icon(coinPill, "coin", new Vector2(82, 82), Color.white); ci.rectTransform.anchoredPosition = new Vector2(-86, 8);
            coinText = UUUI.Txt(coinPill, "0", 42, UUColors.Ink, true); UUUI.Place(coinText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(26, 9), new Vector2(132, 60)); UUUI.Fit(coinText, 22);

            Boost(0, () => Use("undo", UndoPrice, () => UUSave.bUndo, v => UUSave.bUndo = v, () => board.UseUndo()));
            Boost(1, () => Use("shuffle", ShufflePrice, () => UUSave.bStrainer, v => UUSave.bStrainer = v, () => board.UseShuffle()));
            Boost(2, () => Use("magnet", MagnetPrice, () => UUSave.bMagnet, v => UUSave.bMagnet = v, () => board.UseMagnet() > 0));
            Boost(3, () => Use("side", SidePrice, () => UUSave.bGlass, v => UUSave.bGlass = v, () => board.CanSide && board.UseSide()));

            board.Changed += Refresh; board.CoinGift += _ => AnimateCoinsTo(UUSave.coins);
            Yerles(); Refresh();
        }

        // yerler dunyayla ayni olcuden gelir (UUDuzen); ekran ya da raf degisince yenilenir
        void Yerles()
        {
            surum = UUDuzen.Surum; float ust = UUKenar.Ust * UUDuzen.CH, alt = UUKenar.Alt * UUDuzen.CH, y = -(UUDuzen.HudY - ust), o = UUDuzen.CH < 2050 ? 0.88f : 1f;
            setRt.anchoredPosition = new Vector2(84, y - 6); setRt.localScale = Vector3.one * o; coinPill.anchorMin = coinPill.anchorMax = new Vector2(1, 1); coinPill.anchoredPosition = new Vector2(-140, y - 8); coinPill.localScale = Vector3.one * o;
            plakaRt.anchorMin = plakaRt.anchorMax = new Vector2(0.5f, 1); plakaRt.anchoredPosition = new Vector2(0, y - 6); plakaRt.localScale = Vector3.one * o;
            for (int k = 0; k < 2; k++) UUUI.Place(ip[k], new Vector2(0.5f, 1), new Vector2(k == 0 ? -140 : 140, ust + 6), new Vector2(10, ust + 6 - y - 40 * o), new Vector2(0.5f, 1));
            UUUI.Place(hardBadge.rectTransform, new Vector2(0.5f, 1), new Vector2(0, y - 72 * o), new Vector2(hardBadge.rectTransform.sizeDelta.x, 46)); hardBadge.rectTransform.localScale = Vector3.one * o;
            tezgahRt.anchoredPosition = new Vector2(0, UUDuzen.TezgahUst - alt + 40);
            for (int i = 0; i < 4; i++) { var rt = (RectTransform)btns[Guc[i]].transform; rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0); rt.anchoredPosition = new Vector2(UUDuzen.GucX(i), UUDuzen.GucOrta - alt); rt.localScale = Vector3.one * (UUDuzen.GucBoy / 206f); }
        }
        void LateUpdate() { if (surum != UUDuzen.Surum) Yerles(); BalonYeri(); }

        // ---------------- bolumun musterisi: sokaktaki bebekten cikan baloncuk (istedigi esya + kalan sabir + odul) ----------------
        RectTransform balon, balonIc; UUMusteri musSon; UUMusteri.Hal musHal; Text musSabir, musYazi; CanvasGroup musGrup; RectTransform musIstek; bool balonAcik; float balonBekle, balonKay; static readonly string[] KuyrukAd = { "Kuyruk", "KuyrukIc" }; Vector2 balonSon;
        void MusteriKur(UUMusteri m)
        {
            if (balon != null) Destroy(balon.gameObject); balon = null; musSon = m; balonAcik = false; balonBekle = 0; balonKay = 0; if (m == null) return; musHal = UUMusteri.Hal.Bekliyor;
            balon = UUUI.Rect(root, "MusteriBalonu"); balon.anchorMin = balon.anchorMax = new Vector2(.5f, .5f); balon.pivot = new Vector2(0, .5f); balon.sizeDelta = new Vector2(540, 116); musGrup = UUUI.Group(balon.gameObject); musGrup.alpha = 0; musGrup.blocksRaycasts = false; balonIc = balon;
            var ku = UUUI.Img(balon, "Kuyruk", UUArt.Px, UUColors.Gold); UUUI.Place(ku.rectTransform, new Vector2(0, .5f), new Vector2(4, -10), new Vector2(40, 40)); ku.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            var k = UUUI.Img(balon, "Zemin", UUArt.CardBg, UUColors.Cream); k.pixelsPerUnitMultiplier = 1.3f; UUUI.Stretch(k.rectTransform); var ce = UUUI.Img(k.transform, "Cerceve", UUArt.CardBorder, UUColors.Gold); ce.pixelsPerUnitMultiplier = 1.3f; UUUI.Stretch(ce.rectTransform);
            var ki = UUUI.Img(balon, "KuyrukIc", UUArt.Px, UUColors.Cream); UUUI.Place(ki.rectTransform, new Vector2(0, .5f), new Vector2(11, -10), new Vector2(34, 34)); ki.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            musIstek = UUUI.Rect(balon, "Istek"); UUUI.Stretch(musIstek);
            string esya = board.EsyaAdi(m.kind); var es = UUUI.Img(musIstek, "Esya", esya != null ? UUArt.Get(esya) : UUArt.Circle, Color.white); es.preserveAspect = true; UUUI.Place(es.rectTransform, new Vector2(0, 0.5f), new Vector2(72, 0), new Vector2(98, 98));
            var uc = UUUI.Txt(musIstek, "x3", 42, UUColors.Ink, true); UUUI.Place(uc.rectTransform, new Vector2(0, 0.5f), new Vector2(156, 0), new Vector2(76, 66));
            var kum = UUUI.Icon(musIstek, "hourglass", new Vector2(54, 54), Color.white); UUUI.Place(kum.rectTransform, new Vector2(0, 0.5f), new Vector2(232, 0), new Vector2(54, 54));
            musSabir = UUUI.Txt(musIstek, "", 44, UUColors.TeaDark, true); UUUI.Place(musSabir.rectTransform, new Vector2(0, 0.5f), new Vector2(292, 0), new Vector2(76, 66));
            var ok = UUUI.Txt(musIstek, "›", 60, UUColors.InkSoft, true); UUUI.Place(ok.rectTransform, new Vector2(0, 0.5f), new Vector2(348, 6), new Vector2(46, 76));
            var yu = UUUI.Icon(musIstek, "slot", new Vector2(76, 76), Color.white); UUUI.Place(yu.rectTransform, new Vector2(0, 0.5f), new Vector2(410, 0), new Vector2(76, 76)); var ar = UUUI.Txt(musIstek, "+1", 38, UUColors.Green, true); UUUI.Place(ar.rectTransform, new Vector2(0, 0.5f), new Vector2(480, 0), new Vector2(66, 58));
            musYazi = UUUI.Txt(balon, "", 34, UUColors.Ink, true); UUUI.Stretch(musYazi.rectTransform, 34, 10, 24, 10); UUUI.Fit(musYazi, 20); musYazi.gameObject.SetActive(false); BalonYeri();
        }
        void BalonYeri()
        {
            if (balon == null || musSon == null || UUDunya.I == null) return; bool var = UUDunya.I.Sokak.MusteriNoktasi(out var px); balonBekle += UUTime.Dt; if (!var) { if (!balonAcik && balonBekle < 2.6f) return; if (balonAcik) return; px = UUDunya.I.Kam.WorldToScreenPoint(UUDunya.Ekr(-UUDuzen.VW * .5f + 1.3f, UUDuzen.OrtuUst + .5f) + Vector3.up * 1.15f); }
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(root, px, null, out var y)) 
            {   // baloncuk musterinin basinin yaninda; dar ustte (centikli telefon) zorluk etiketine binmesin diye asagi kayar, kuyrugu musteride kalir
                float by = y.y + 12, tavan = root.rect.yMax + (hardBadge.gameObject.activeSelf ? hardBadge.rectTransform.anchoredPosition.y - 23 * hardBadge.rectTransform.localScale.y : plakaRt.anchoredPosition.y - 74 * plakaRt.localScale.y) - 12 - 58, kay = Mathf.Max(0, by - tavan);
                balon.anchoredPosition = new Vector2(y.x + 20, by - kay); if (Mathf.Abs(kay - balonKay) > .5f) { balonKay = kay; float ky = Mathf.Min(30, -10 + kay); foreach (var ad in KuyrukAd) { var k = balon.Find(ad) as RectTransform; if (k != null) k.anchoredPosition = new Vector2(k.anchoredPosition.x, ky); } }
            }
            if (!balonAcik) { balonAcik = true; UUAudio.Play("sfx_musteri", 0.55f, 0.02f); var b = balon; var g = musGrup; StartCoroutine(UUAnim.Run(.34f, t => { if (b == null) return; g.alpha = Mathf.Clamp01(t * 3); b.localScale = Vector3.one * Mathf.LerpUnclamped(.35f, 1, UUAnim.OutBack(t)); })); }
        }
        void MusteriGuncelle()
        {
            var m = board.Musteri; if (m != musSon) MusteriKur(m); if (m == null || balon == null) return;
            musSabir.text = Mathf.Max(0, m.sabir).ToString(); musSabir.color = m.sabir <= 3 ? UUColors.Tea : UUColors.TeaDark;
            if (m.hal == musHal) return; musHal = m.hal; balonBekle = 99; musIstek.gameObject.SetActive(false); musYazi.gameObject.SetActive(true); musYazi.text = UULoc.T(m.hal == UUMusteri.Hal.Memnun ? "mus.memnun" : "mus.gitti");
            if (m.hal == UUMusteri.Hal.Memnun) UUAudio.Play("sfx_found", 0.7f, 0f, 1.2f); bool cagri = m.hal == UUMusteri.Hal.Gitti && !m.cagrildi && UUAds.RewardedReady && board.G != null && KalanVar(m.kind); balon.sizeDelta = new Vector2(cagri ? 640 : 540, 116); UUUI.Stretch(musYazi.rectTransform, 34, 10, cagri ? 256 : 24, 10); musGrup.blocksRaycasts = cagri;
            if (cagri) { var b = UUUI.Btn(balon, "Cagir", new Vector2(226, 86), UUColors.Gold, () => UUAds.ShowRewarded(ok => { if (!ok || board.Musteri != m || m.hal != UUMusteri.Hal.Gitti) return; m.GeriCagir(); musSon = null; UUDunya.I.Sokak.MusteriDondu(); MusteriGuncelle(); }, "customer_back")); UUUI.Place((RectTransform)b.transform, new Vector2(1, 0.5f), new Vector2(-128, 0), new Vector2(226, 86)); var l = UUUI.Label(b, UULoc.T("mus.cagir"), 28, UUColors.Ink); UUUI.Fit(l, 18); var v = UUUI.Icon(b.transform.Find("Yuz"), "adfilm", new Vector2(42, 42), Color.white); UUUI.CenterRow(v, l, 8, 196); }
            StartCoroutine(MusteriGit(m, balon, musGrup, m.hal == UUMusteri.Hal.Memnun ? 2.4f : cagri ? 5.5f : 1.8f)); if (m.hal == UUMusteri.Hal.Memnun) StartCoroutine(UUAnim.Punch(balon, 0.14f, 0.5f));
        }
        // istenen esyadan oyunda hala en az uc tane var mi?
        bool KalanVar(int kind) { int n = board.G.CountInShelf(kind); for (int i = 0; i < board.G.tiles.Length; i++) if (board.G.alive[i] && board.G.tiles[i].kind == kind) n++; return n >= 3; }
        IEnumerator MusteriGit(UUMusteri m, RectTransform k, CanvasGroup g, float bekle)
        {
            yield return UUTime.Wait(bekle); if (k == null || m.hal == UUMusteri.Hal.Bekliyor || board.Musteri != m) yield break; UUDunya.I.Sokak.MusteriGitti(); yield return UUAnim.Run(0.3f, t => { if (g != null) g.alpha = 1 - t; }); if (k != null) k.gameObject.SetActive(false);
        }

        // renkli ahsap blok: simge ustte, adi altinda, kosede sayac (stok bitince fiyat)
        void Boost(int i, System.Action a)
        {
            string key = Guc[i]; var rt = UUUI.Rect(root, "Guc_" + key); rt.sizeDelta = new Vector2(216, 232); var yuz = UUUI.Parca(rt, "Yuz", Blok[i], 1f, true); var b = UUUI.Bas(rt, yuz, () => a(), 10);
            var ic = UUUI.Icon(yuz.transform, key, new Vector2(138, 138), Color.white); ic.rectTransform.anchoredPosition = new Vector2(0, 38);
            var lab = UUUI.Txt(yuz.transform, UULoc2.T("b." + key), 33, UUColors.Cream, true); lab.name = "Ad"; UUUI.Place(lab.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -53), new Vector2(194, 48)); UUUI.Fit(lab, 16); UUUI.Kalin(lab, UUColors.Hex("4A2614"), 3.5f);
            var kenar = UUUI.Img(yuz.transform, "Sayac", UUArt.Pill, UUColors.Cream); UUUI.Place(kenar.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(92, 104), new Vector2(68, 68)); var badge = UUUI.Img(kenar.transform, "Rozet", UUArt.Pill, UUColors.Tea); UUUI.Stretch(badge.rectTransform, 5, 5, 5, 5);
            var t = UUUI.Txt(badge.transform, "0", 35, UUColors.Cream, true); UUUI.Stretch(t.rectTransform, 0, 2, 0, 0); badges[key] = (badge, t, kenar); btns[key] = b;
        }

        // stokta varsa kullan; yoksa Akce ile al ve kullan; Akce de yoksa Carsi'yi ac
        void Use(string key, int price, System.Func<int> get, System.Action<int> set, System.Func<bool> act)
        {
            if (board.Won || board.InputLocked || board.TutorialMode) return; UUAudio.Tap();
            bool owned = get() > 0;
            if (!owned && UUSave.coins < price) { UUAudio.Error(); if (FindAnyObjectByType<UUShop>() == null) UUShop.Show(); return; }
            if (!act()) { UUAudio.Error(); return; }
            if (owned) set(get() - 1); else { UUSave.coins -= price; AnimateCoinsTo(UUSave.coins); }
            UUSave.Save();
            StartCoroutine(UUAnim.Punch((RectTransform)btns[key].transform.Find("Yuz"), 0.12f, 0.35f));
            Refresh();
        }

        void OnDestroy() { if (board != null) board.Changed -= Refresh; }

        public void RefreshTexts()
        {
            foreach (var kv in btns) { var y = kv.Value.transform.Find("Yuz/Ad"); if (y) y.GetComponent<Text>().text = UULoc2.T("b." + kv.Key); }
            Refresh();
        }

        public void Refresh()
        {
            if (board.Def == null || board.G == null) return; MusteriGuncelle();
            levelText.text = UULevels.Title(board.Def, board.LevelNumber);
            bool hard = UULevels.IsHard(board.Def);
            hardBadge.gameObject.SetActive(hard); plaka.sprite = UUArt.Get(hard ? "ab_bolum_zor" : "ab_bolum");
            hardText.text = UULevels.IsVeryHard(board.Def) ? UULoc2.T("hud.vhard") : UULoc.T("hud.hard");
            hardBadge.rectTransform.sizeDelta = new Vector2(Mathf.Max(150, hardText.preferredWidth + 48), 46);
            if (coinCo == null) { shownCoins = UUSave.coins; coinText.text = shownCoins.ToString(); }
            SetBadge("undo", UUSave.bUndo, UndoPrice, 2);
            SetBadge("shuffle", UUSave.bStrainer, ShufflePrice, 3);
            SetBadge("magnet", UUSave.bMagnet, MagnetPrice, 4);
            SetBadge("side", UUSave.bGlass, SidePrice, 5);
        }

        // acilma bolumunden once dugme gizli; stok varsa adet, yoksa fiyat
        void SetBadge(string key, int n, int price, int unlock)
        {
            bool open = board.IsDaily || board.LevelNumber >= unlock || UUSave.level >= unlock;
            bool gor = open && !board.TutorialMode; btns[key].gameObject.SetActive(gor);
            var (badge, text, kenar) = badges[key];
            text.text = n > 0 ? n.ToString() : price.ToString();
            badge.color = n > 0 ? UUColors.Tea : UUColors.Gold;
            text.color = n > 0 ? UUColors.Cream : UUColors.Ink;
            float en = Mathf.Max(68, text.preferredWidth + 40); kenar.rectTransform.sizeDelta = new Vector2(en, 68); kenar.rectTransform.anchoredPosition = new Vector2(92 - (en - 68) * 0.5f, 104);
        }

        public void AnimateCoinsTo(int target, float delay = 0f)
        {
            if (coinCo != null) StopCoroutine(coinCo);
            coinCo = StartCoroutine(CoinRoutine(target, delay));
        }

        IEnumerator CoinRoutine(int target, float delay)
        {
            if (delay > 0) yield return UUTime.Wait(delay);
            int from = shownCoins, last = from;
            float dur = Mathf.Clamp(Mathf.Abs(target - from) * 0.04f, 0.25f, 0.9f);
            yield return UUAnim.Run(dur, t =>
            {
                int v = Mathf.RoundToInt(Mathf.Lerp(from, target, UUAnim.OutCubic(t)));
                if (v != last && target > from && (v % 2 == 0)) UUAudio.Coin();
                last = v; coinText.text = v.ToString();
            });
            shownCoins = target; coinText.text = target.ToString();
            StartCoroutine(UUAnim.Punch(coinPill, 0.15f, 0.3f));
            coinCo = null;
        }

        public void PunchCoins() => StartCoroutine(UUAnim.Punch(coinPill, 0.2f, 0.35f));

        public void SetVisible(bool v, bool animate = true)
        {
            StopCoroutine(nameof(FadeTo));
            if (!animate) { group.alpha = v ? 1 : 0; group.blocksRaycasts = v; return; }
            StartCoroutine(FadeTo(v ? 1f : 0f));
        }

        IEnumerator FadeTo(float a)
        {
            group.blocksRaycasts = a > 0.5f;
            float from = group.alpha;
            yield return UUAnim.Run(0.25f, t => group.alpha = Mathf.Lerp(from, a, t));
        }
    }
}
