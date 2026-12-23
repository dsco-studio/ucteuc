using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UcteUc
{
    // Oyun ici arayuz: ustte ayarlar / bastan / bolum plakasi / Akce; altta 4 guclendirici (Geri Al, Karistir, Miknatis, Yan Tezgah).
    public class UUHud : MonoBehaviour
    {
        public const int UndoPrice = 120, ShufflePrice = 160, MagnetPrice = 200, SidePrice = 180;
        public const int WidePrice = UndoPrice, BombPrice = ShufflePrice, WaterPrice = SidePrice;      // (eski adlar: Carsi paneli kullaniyor)
        public const int HintCooldown = 12;

        UUBoard board;
        RectTransform root, coinPill, boostRow;
        Text levelText, coinText, hardText;
        Image hardBadge;
        CanvasGroup group;
        int shownCoins;
        Coroutine coinCo;
        readonly Dictionary<string, (Image badge, Text text)> badges = new Dictionary<string, (Image, Text)>();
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
            // ust: solda ayarlar, ortada bolum plakasi (altinda zor rozeti), sagda Akce
            var set = UUUI.RoundButton(root, "Ayarlar", "settings", 96, UUColors.Cream, UUColors.Ink, () => UUApp.I.OpenSettings(true));
            UUUI.Place((RectTransform)set.transform, new Vector2(0, 1), new Vector2(84, -84), new Vector2(96, 96));

            var plate = UUUI.Img(root, "BolumPlakasi", UUArt.Get("ui_plaque", 70f), Color.white);
            UUUI.Place(plate.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -88), new Vector2(380, 116));
            levelText = UUUI.Txt(plate.transform, "", 42, UUColors.Cream, true);
            UUUI.Stretch(levelText.rectTransform, 44, 10, 44, 4);
            UUUI.Fit(levelText, 24);

            hardBadge = UUUI.Img(root, "ZorRozeti", UUArt.Pill, UUColors.Tea);
            UUUI.Place(hardBadge.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -166), new Vector2(150, 44));
            hardText = UUUI.Txt(hardBadge.transform, "", 26, UUColors.Cream, true);
            UUUI.Stretch(hardText.rectTransform, 0, 1, 0, 0);
            hardText.horizontalOverflow = HorizontalWrapMode.Overflow;

            var coin = UUUI.Img(root, "Akce", UUArt.Pill, UUColors.A(UUColors.Night, 0.9f));
            coinPill = coin.rectTransform;
            UUUI.Place(coinPill, new Vector2(1, 1), new Vector2(-136, -84), new Vector2(224, 84));
            UUUI.Stretch(UUUI.Img(coin.transform, "Cerceve", UUArt.PillBorder, UUColors.A(UUColors.Gold, 0.9f)).rectTransform);
            var ci = UUUI.Icon(coin.transform, "coin", new Vector2(70, 70), Color.white);
            UUUI.Place(ci.rectTransform, new Vector2(0, 0.5f), new Vector2(40, 0), new Vector2(70, 70));
            coinText = UUUI.Txt(coin.transform, "0", 40, UUColors.Cream, true);
            UUUI.Stretch(coinText.rectTransform, 76, 2, 14, 0);

            // alt rihtim: solda bastan, sonra 4 guclendirici
            var dock = UUUI.Img(root, "Rihtim", UUArt.Round, UUColors.A(UUColors.Night, 0.92f));
            dock.pixelsPerUnitMultiplier = 1.4f;
            UUUI.Place(dock.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 110), new Vector2(1040, 200));
            var dline = UUUI.Img(dock.transform, "Cizgi", UUArt.CardBorder, UUColors.A(UUColors.Gold, 0.9f));
            dline.pixelsPerUnitMultiplier = 1.4f;
            UUUI.Stretch(dline.rectTransform, 6, 6, 6, 6);
            boostRow = dock.rectTransform;
            var rs = UUUI.RoundButton(boostRow, "Bastan", "restart", 96, UUColors.CreamDark, UUColors.TeaDark, () => { if (!board.Won) UUApp.I.RestartLevel(); });
            UUUI.Place((RectTransform)rs.transform, new Vector2(0, 0.5f), new Vector2(96, 0), new Vector2(96, 96));
            float gap = 196, d = 120, x0 = -180;
            Boost("undo", "undo", x0, d, () => Use("undo", UndoPrice, () => UUSave.bUndo, v => UUSave.bUndo = v, () => board.UseUndo()));
            Boost("shuffle", "shuffle", x0 + gap, d, () => Use("shuffle", ShufflePrice, () => UUSave.bStrainer, v => UUSave.bStrainer = v, () => board.UseShuffle()));
            Boost("magnet", "magnet", x0 + gap * 2, d, () => Use("magnet", MagnetPrice, () => UUSave.bMagnet, v => UUSave.bMagnet = v, () => board.UseMagnet() > 0));
            Boost("side", "side", x0 + gap * 3, d, () => Use("side", SidePrice, () => UUSave.bGlass, v => UUSave.bGlass = v, () => board.CanSide && board.UseSide()));

            board.Changed += Refresh; board.CoinGift += _ => AnimateCoinsTo(UUSave.coins);
            Refresh();
        }

        // ---------------- bolumun musterisi: portre + istedigi esya + kalan sabir + odul ----------------
        RectTransform musKart; UUMusteri musSon; UUMusteri.Hal musHal; Text musSabir, musYazi; Image musDolgu; CanvasGroup musGrup; RectTransform musIstek;
        void MusteriKur(UUMusteri m)
        {
            if (musKart != null) Destroy(musKart.gameObject); musKart = null; musSon = m; if (m == null) return; musHal = UUMusteri.Hal.Bekliyor;
            var k = UUUI.Img(root, "MusteriKarti", UUArt.CardBg, UUColors.Cream); musKart = k.rectTransform; UUUI.Place(musKart, new Vector2(0.5f, 1), new Vector2(40, -264), new Vector2(660, 128)); musGrup = UUUI.Group(k.gameObject);
            UUUI.Stretch(UUUI.Img(k.transform, "Cerceve", UUArt.CardBorder, UUColors.Gold).rectTransform);
            var por = UUUI.Img(k.transform, "Portre", UUArt.Get("mus_" + m.yuz), Color.white); por.preserveAspect = true; UUUI.Place(por.rectTransform, new Vector2(0, 0.5f), new Vector2(-4, 16), new Vector2(178, 178));
            musIstek = UUUI.Rect(k.transform, "Istek"); UUUI.Stretch(musIstek, 92, 0, 0, 0);
            string esya = board.EsyaAdi(m.kind); var es = UUUI.Img(musIstek, "Esya", esya != null ? UUArt.Get(esya) : UUArt.Circle, Color.white); es.preserveAspect = true; UUUI.Place(es.rectTransform, new Vector2(0, 0.5f), new Vector2(72, 0), new Vector2(104, 104));
            var uc = UUUI.Txt(musIstek, "x3", 44, UUColors.Ink, true); UUUI.Place(uc.rectTransform, new Vector2(0, 0.5f), new Vector2(160, 0), new Vector2(80, 70));
            var kum = UUUI.Icon(musIstek, "hourglass", new Vector2(58, 58), Color.white); UUUI.Place(kum.rectTransform, new Vector2(0, 0.5f), new Vector2(244, 0), new Vector2(58, 58));
            musSabir = UUUI.Txt(musIstek, "", 46, UUColors.TeaDark, true); UUUI.Place(musSabir.rectTransform, new Vector2(0, 0.5f), new Vector2(306, 0), new Vector2(80, 70));
            var ok = UUUI.Icon(musIstek, "hintarrow", new Vector2(44, 44), UUColors.A(UUColors.InkSoft, 0.8f)); UUUI.Place(ok.rectTransform, new Vector2(0, 0.5f), new Vector2(370, 0), new Vector2(44, 44)); ok.rectTransform.localRotation = Quaternion.Euler(0, 0, 0);
            var yu = UUUI.Icon(musIstek, "slot", new Vector2(80, 80), Color.white); UUUI.Place(yu.rectTransform, new Vector2(0, 0.5f), new Vector2(440, 0), new Vector2(80, 80)); var ar = UUUI.Txt(musIstek, "+1", 38, UUColors.Green, true); UUUI.Place(ar.rectTransform, new Vector2(0, 0.5f), new Vector2(512, 0), new Vector2(70, 60));
            musYazi = UUUI.Txt(k.transform, "", 38, UUColors.Ink, true); UUUI.Stretch(musYazi.rectTransform, 170, 8, 24, 8); UUUI.Fit(musYazi, 22); musYazi.gameObject.SetActive(false); StartCoroutine(UUAnim.Punch(musKart, 0.12f, 0.4f));
        }
        void MusteriGuncelle()
        {
            var m = board.Musteri; if (m != musSon) MusteriKur(m); if (m == null || musKart == null) return;
            musSabir.text = Mathf.Max(0, m.sabir).ToString(); musSabir.color = m.sabir <= 3 ? UUColors.Tea : UUColors.TeaDark;
            if (m.hal == musHal) return; musHal = m.hal; musIstek.gameObject.SetActive(false); musYazi.gameObject.SetActive(true); musYazi.text = UULoc.T(m.hal == UUMusteri.Hal.Memnun ? "mus.memnun" : "mus.gitti");
            if (m.hal == UUMusteri.Hal.Memnun) UUAudio.Play("sfx_found", 0.7f, 0f, 1.2f); bool cagri = m.hal == UUMusteri.Hal.Gitti && !m.cagrildi && UUAds.RewardedReady && board.G != null && KalanVar(m.kind); UUUI.Stretch(musYazi.rectTransform, 170, 8, cagri ? 270 : 24, 8);
            if (cagri) { var b = UUUI.Btn(musKart, "Cagir", new Vector2(236, 92), UUColors.Gold, () => UUAds.ShowRewarded(ok => { if (!ok || board.Musteri != m || m.hal != UUMusteri.Hal.Gitti) return; m.GeriCagir(); musSon = null; MusteriGuncelle(); }, "customer_back")); UUUI.Place((RectTransform)b.transform, new Vector2(1, 0.5f), new Vector2(-136, 0), new Vector2(236, 92)); var l = UUUI.Label(b, UULoc.T("mus.cagir"), 28, UUColors.Ink); UUUI.Fit(l, 18); var v = UUUI.Icon(b.transform.Find("Yuz"), "adfilm", new Vector2(44, 44), Color.white); UUUI.CenterRow(v, l, 8, 206); }
            StartCoroutine(MusteriGit(m, m.hal == UUMusteri.Hal.Memnun ? 2.6f : cagri ? 5.5f : 1.8f)); if (m.hal == UUMusteri.Hal.Memnun) StartCoroutine(UUAnim.Punch(musKart, 0.16f, 0.5f));
        }
        // istenen esyadan oyunda hala en az uc tane var mi?
        bool KalanVar(int kind) { int n = board.G.CountInShelf(kind); for (int i = 0; i < board.G.tiles.Length; i++) if (board.G.alive[i] && board.G.tiles[i].kind == kind) n++; return n >= 3; }
        IEnumerator MusteriGit(UUMusteri m, float bekle)
        {
            yield return UUTime.Wait(bekle); if (musSon != m || musKart == null || m.hal == UUMusteri.Hal.Bekliyor) yield break; var k = musKart; var g = musGrup; yield return UUAnim.Run(0.3f, t => { if (g != null) g.alpha = 1 - t; }); if (k != null) k.gameObject.SetActive(false);
        }

        void Boost(string key, string icon, float x, float d, System.Action a)
        {
            var b = UUUI.RoundButton(boostRow, key, icon, d, UUColors.Cream, UUColors.TeaDark, a);
            UUUI.Place((RectTransform)b.transform, new Vector2(0.5f, 0.5f), new Vector2(x, 20), new Vector2(d, d));
            var t = UUUI.Badge(b.transform.Find("Yuz"), UUColors.Gold, UUColors.Ink, out var badge);
            badges[key] = (badge, t); btns[key] = b;
            var lab = UUUI.Txt(b.transform, UULoc2.T("b." + key), 22, UUColors.Cream, true);
            UUUI.Place(lab.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -22), new Vector2(190, 34));
            UUUI.Fit(lab, 16); lab.name = "Yazi";
        }

        // stokta varsa kullan; yoksa Akce ile al ve kullan; Akce de yoksa Carsi'yi ac
        void Use(string key, int price, System.Func<int> get, System.Action<int> set, System.Func<bool> act)
        {
            if (board.Won || board.InputLocked || board.TutorialMode) return;
            bool owned = get() > 0;
            if (!owned && UUSave.coins < price) { UUAudio.Error(); if (FindAnyObjectByType<UUShop>() == null) UUShop.Show(); return; }
            if (!act()) { UUAudio.Error(); return; }
            if (owned) set(get() - 1); else { UUSave.coins -= price; AnimateCoinsTo(UUSave.coins); }
            UUSave.Save();
            StartCoroutine(UUAnim.Punch(btns[key].transform, 0.14f, 0.25f));
            Refresh();
        }

        void OnDestroy() { if (board != null) board.Changed -= Refresh; }

        public void RefreshTexts()
        {
            foreach (var kv in btns) { var y = kv.Value.transform.Find("Yazi"); if (y) y.GetComponent<Text>().text = UULoc2.T("b." + kv.Key); }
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
            btns[key].gameObject.SetActive(open && !board.TutorialMode);
            var (badge, text) = badges[key];
            text.text = n > 0 ? n.ToString() : price.ToString();
            badge.color = n > 0 ? UUColors.Green : UUColors.Gold;
            text.color = n > 0 ? UUColors.Cream : UUColors.Ink;
            badge.rectTransform.sizeDelta = new Vector2(Mathf.Max(54, text.preferredWidth + 26), 50);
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
