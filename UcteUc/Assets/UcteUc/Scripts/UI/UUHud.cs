using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UcteUc
{
    // Oyun ici arayuz (2.0): ustte tentenin ustunde ayarlar / bastan / bolum plakasi / Akce; altta dunyadaki dort karo blogunun
    // (Geri Al, Karistir, Miknatis, Yan Tezgah) dokunma alani, adi ve sayaci. Musterinin istegi sokaktaki bebekten cikan baloncuktadir.
    public class UUHud : MonoBehaviour
    {
        public const int UndoPrice = 120, ShufflePrice = 160, MagnetPrice = 200, SidePrice = 180;
        public const int WidePrice = UndoPrice, BombPrice = ShufflePrice, WaterPrice = SidePrice;      // (eski adlar: Carsi paneli kullaniyor)
        public const int HintCooldown = 12;

        UUBoard board;
        RectTransform root, coinPill, setRt, basRt, plakaRt;
        Text levelText, coinText, hardText;
        Image hardBadge;
        CanvasGroup group;
        int shownCoins, surum = -1;
        Coroutine coinCo;
        static readonly string[] Guc = { "undo", "shuffle", "magnet", "side" };
        readonly Dictionary<string, (Image badge, Text text, Image kenar)> badges = new Dictionary<string, (Image, Text, Image)>();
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
            // ust: solda ayarlar + bastan, ortada bolum plakasi (altinda zor rozeti), sagda Akce
            var set = UUUI.RoundButton(root, "Ayarlar", "settings", 96, UUColors.Cream, UUColors.Ink, () => UUApp.I.OpenSettings(true)); setRt = (RectTransform)set.transform;
            var rs = UUUI.RoundButton(root, "Bastan", "restart", 82, UUColors.Cream, UUColors.TeaDark, () => { if (!board.Won) UUApp.I.RestartLevel(); }); basRt = (RectTransform)rs.transform;

            var plate = UUUI.Img(root, "BolumPlakasi", UUArt.Get("ui_plaque", 70f), Color.white); plakaRt = plate.rectTransform;
            levelText = UUUI.Txt(plate.transform, "", 42, UUColors.Cream, true);
            UUUI.Stretch(levelText.rectTransform, 44, 10, 44, 4);
            UUUI.Fit(levelText, 24);

            hardBadge = UUUI.Img(root, "ZorRozeti", UUArt.Pill, UUColors.Tea);
            hardText = UUUI.Txt(hardBadge.transform, "", 26, UUColors.Cream, true);
            UUUI.Stretch(hardText.rectTransform, 0, 1, 0, 0);
            hardText.horizontalOverflow = HorizontalWrapMode.Overflow;

            var coin = UUUI.Img(root, "Akce", UUArt.Pill, UUColors.A(UUColors.Night, 0.92f));
            coinPill = coin.rectTransform;
            UUUI.Stretch(UUUI.Img(coin.transform, "Cerceve", UUArt.PillBorder, UUColors.A(UUColors.Gold, 0.9f)).rectTransform);
            var ci = UUUI.Icon(coin.transform, "coin", new Vector2(70, 70), Color.white);
            UUUI.Place(ci.rectTransform, new Vector2(0, 0.5f), new Vector2(40, 0), new Vector2(70, 70));
            coinText = UUUI.Txt(coin.transform, "0", 40, UUColors.Cream, true);
            UUUI.Stretch(coinText.rectTransform, 76, 2, 14, 0);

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
            surum = UUDuzen.Surum; float ust = UUKenar.Ust * UUDuzen.CH, alt = UUKenar.Alt * UUDuzen.CH, y = -(UUDuzen.HudY - ust);
            UUUI.Place(setRt, new Vector2(0, 1), new Vector2(76, y), new Vector2(96, 96)); UUUI.Place(basRt, new Vector2(0, 1), new Vector2(180, y), new Vector2(82, 82)); UUUI.Place(plakaRt, new Vector2(0.5f, 1), new Vector2(0, y - 2), new Vector2(380, 116));
            UUUI.Place(hardBadge.rectTransform, new Vector2(0.5f, 1), new Vector2(0, y - 80), new Vector2(hardBadge.rectTransform.sizeDelta.x, 44)); UUUI.Place(coinPill, new Vector2(1, 1), new Vector2(-132, y), new Vector2(224, 84));
            for (int i = 0; i < 4; i++)
            {
                var rt = (RectTransform)btns[Guc[i]].transform; float b = UUDuzen.GucBoy; UUUI.Place(rt, new Vector2(0.5f, 0), new Vector2(UUDuzen.GucX(i), UUDuzen.GucOrta - alt), new Vector2(b + 12, b + 30));
                UUUI.Place((RectTransform)rt.Find("Ad"), new Vector2(0.5f, 0.5f), new Vector2(0, -b * .5f - 4), new Vector2(Mathf.Min(b + 28, UUDuzen.GucX(1) - UUDuzen.GucX(0) - 14), 46)); UUUI.Place((RectTransform)rt.Find("Sayac"), new Vector2(0.5f, 0.5f), new Vector2(b * .5f - 14, b * .5f - 6), ((RectTransform)rt.Find("Sayac")).sizeDelta);
            }
        }
        void LateUpdate() { if (surum != UUDuzen.Surum) Yerles(); BalonYeri(); }

        // ---------------- bolumun musterisi: sokaktaki bebekten cikan baloncuk (istedigi esya + kalan sabir + odul) ----------------
        RectTransform balon, balonIc; UUMusteri musSon; UUMusteri.Hal musHal; Text musSabir, musYazi; CanvasGroup musGrup; RectTransform musIstek; bool balonAcik; float balonBekle; Vector2 balonSon;
        void MusteriKur(UUMusteri m)
        {
            if (balon != null) Destroy(balon.gameObject); balon = null; musSon = m; balonAcik = false; balonBekle = 0; if (m == null) return; musHal = UUMusteri.Hal.Bekliyor;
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
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(root, px, null, out var y)) { balon.anchoredPosition = y + new Vector2(20, 12); }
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

        // dunyadaki karo blogunun ustune: gorunmez dugme + ad + sayac
        void Boost(int i, System.Action a)
        {
            string key = Guc[i]; var rt = UUUI.Rect(root, "Guc_" + key); var im = rt.gameObject.AddComponent<Image>(); im.color = new Color(1, 1, 1, 0); im.raycastTarget = true; var b = rt.gameObject.AddComponent<Button>(); b.targetGraphic = im; b.transition = Selectable.Transition.None; var nav = b.navigation; nav.mode = Navigation.Mode.None; b.navigation = nav; b.onClick.AddListener(() => a()); var bas = rt.gameObject.AddComponent<UUGucBas>(); bas.board = board; bas.i = i;
            var ad = UUUI.Img(rt, "Ad", UUArt.Pill, UUColors.A(UUColors.Night, .94f)); var lab = UUUI.Txt(ad.transform, UULoc2.T("b." + key), 26, UUColors.Cream, true); lab.name = "Yazi"; UUUI.Stretch(lab.rectTransform, 10, 1, 10, 0); UUUI.Fit(lab, 15);
            var kenar = UUUI.Img(rt, "Sayac", UUArt.Pill, UUColors.Cream); kenar.rectTransform.sizeDelta = new Vector2(62, 58); var badge = UUUI.Img(kenar.transform, "Rozet", UUArt.Pill, UUColors.Green); UUUI.Stretch(badge.rectTransform, 5, 5, 5, 5); var t = UUUI.Txt(badge.transform, "0", 30, UUColors.Cream, true); UUUI.Stretch(t.rectTransform, 0, 2, 0, 0); t.horizontalOverflow = HorizontalWrapMode.Overflow; badges[key] = (badge, t, kenar); btns[key] = b;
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
            board.GucZipla(System.Array.IndexOf(Guc, key)); UUHaptics.Play(UUHaptics.Kind.Light);
            Refresh();
        }

        void OnDestroy() { if (board != null) board.Changed -= Refresh; }

        public void RefreshTexts()
        {
            foreach (var kv in btns) { var y = kv.Value.transform.Find("Ad/Yazi"); if (y) y.GetComponent<Text>().text = UULoc2.T("b." + kv.Key); }
            Refresh();
        }

        public void Refresh()
        {
            if (board.Def == null || board.G == null) return; MusteriGuncelle();
            levelText.text = UULevels.Title(board.Def, board.LevelNumber);
            bool hard = UULevels.IsHard(board.Def);
            hardBadge.gameObject.SetActive(hard);
            hardText.text = UULevels.IsVeryHard(board.Def) ? UULoc2.T("hud.vhard") : UULoc.T("hud.hard");
            hardBadge.color = UULevels.IsVeryHard(board.Def) ? UUColors.TeaDark : UUColors.Tea;
            hardBadge.rectTransform.sizeDelta = new Vector2(Mathf.Max(150, hardText.preferredWidth + 40), 44);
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
            bool gor = open && !board.TutorialMode; btns[key].gameObject.SetActive(gor); board.GucVar[System.Array.IndexOf(Guc, key)] = gor;
            var (badge, text, kenar) = badges[key];
            text.text = n > 0 ? n.ToString() : price.ToString();
            badge.color = n > 0 ? UUColors.Green : UUColors.Gold;
            text.color = n > 0 ? UUColors.Cream : UUColors.Ink;
            kenar.rectTransform.sizeDelta = new Vector2(Mathf.Max(62, text.preferredWidth + 34), 58);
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

    // guclendirici karosuna basinca blok hafifce coker
    public class UUGucBas : MonoBehaviour, UnityEngine.EventSystems.IPointerDownHandler, UnityEngine.EventSystems.IPointerUpHandler, UnityEngine.EventSystems.IPointerExitHandler
    {
        public UUBoard board; public int i; float hedef;
        public void OnPointerDown(UnityEngine.EventSystems.PointerEventData e) => hedef = 1;
        public void OnPointerUp(UnityEngine.EventSystems.PointerEventData e) => hedef = 0;
        public void OnPointerExit(UnityEngine.EventSystems.PointerEventData e) => hedef = 0;
        void OnDisable() { hedef = 0; if (board != null) board.GucBas[i] = 0; }
        void Update() { if (board != null) board.GucBas[i] = Mathf.MoveTowards(board.GucBas[i], hedef, UUTime.Dt * 9); }
    }
}
