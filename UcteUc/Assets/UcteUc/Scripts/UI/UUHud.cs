using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UcteUc
{
    // Oyun ici arayuz: ustte ayarlar / bastan / bolum plakasi / Akce; altta 4 guclendirici (Geri Al, Karistir, Miknatis, Yan Tezgah).
    public class UUHud : MonoBehaviour
    {
        public const int UndoPrice = 60, ShufflePrice = 90, MagnetPrice = 120, SidePrice = 100;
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
            var set = UUUI.RoundButton(root, "Ayarlar", "settings", 100, UUColors.Cream, UUColors.Ink, () => UUApp.I.OpenSettings(true));
            UUUI.Place((RectTransform)set.transform, new Vector2(1, 1), new Vector2(-440, -86), new Vector2(100, 100));
            var rs = UUUI.RoundButton(root, "Bastan", "restart", 92, UUColors.Cream, UUColors.TeaDark, () => { if (!board.Won) UUApp.I.RestartLevel(); });
            UUUI.Place((RectTransform)rs.transform, new Vector2(1, 1), new Vector2(-328, -86), new Vector2(92, 92));

            var plate = UUUI.Img(root, "BolumPlakasi", UUArt.Pill, UUColors.A(UUColors.Night, 0.86f));
            UUUI.Place(plate.rectTransform, new Vector2(0, 1), new Vector2(206, -86), new Vector2(340, 96));
            UUUI.Stretch(UUUI.Img(plate.transform, "Cerceve", UUArt.PillBorder, UUColors.A(UUColors.Cream, 0.55f)).rectTransform);
            levelText = UUUI.Txt(plate.transform, "", 42, UUColors.Cream, true);
            UUUI.Stretch(levelText.rectTransform, 10, 2, 10, 0);
            UUUI.Fit(levelText, 24);

            hardBadge = UUUI.Img(root, "ZorRozeti", UUArt.Pill, UUColors.Tea);
            UUUI.Place(hardBadge.rectTransform, new Vector2(0, 1), new Vector2(206, -24), new Vector2(150, 44));
            hardText = UUUI.Txt(hardBadge.transform, "", 26, UUColors.Cream, true);
            UUUI.Stretch(hardText.rectTransform, 0, 1, 0, 0);
            hardText.horizontalOverflow = HorizontalWrapMode.Overflow;

            var coin = UUUI.Img(root, "Akce", UUArt.Pill, UUColors.A(UUColors.Night, 0.86f));
            coinPill = coin.rectTransform;
            UUUI.Place(coinPill, new Vector2(1, 1), new Vector2(-140, -86), new Vector2(220, 92));
            UUUI.Stretch(UUUI.Img(coin.transform, "Cerceve", UUArt.PillBorder, UUColors.A(UUColors.Cream, 0.55f)).rectTransform);
            var ci = UUUI.Icon(coin.transform, "coin", new Vector2(74, 74), Color.white);
            UUUI.Place(ci.rectTransform, new Vector2(0, 0.5f), new Vector2(44, 2), new Vector2(74, 74));
            coinText = UUUI.Txt(coin.transform, "0", 42, UUColors.Cream, true);
            UUUI.Stretch(coinText.rectTransform, 78, 2, 12, 0);

            boostRow = UUUI.Rect(root, "Guclendiriciler");
            UUUI.Place(boostRow, new Vector2(0.5f, 0), new Vector2(0, 150), new Vector2(1000, 170));
            float gap = 220, d = 136;
            Boost("undo", "undo", -1.5f * gap, d, () => Use("undo", UndoPrice, () => UUSave.bUndo, v => UUSave.bUndo = v, () => board.UseUndo()));
            Boost("shuffle", "sparkle2", -0.5f * gap, d, () => Use("shuffle", ShufflePrice, () => UUSave.bStrainer, v => UUSave.bStrainer = v, () => board.UseShuffle()));
            Boost("magnet", "magnet", 0.5f * gap, d, () => Use("magnet", MagnetPrice, () => UUSave.bMagnet, v => UUSave.bMagnet = v, () => board.UseMagnet() > 0));
            Boost("side", "chest", 1.5f * gap, d, () => Use("side", SidePrice, () => UUSave.bGlass, v => UUSave.bGlass = v, () => board.CanSide && board.UseSide()));

            board.Changed += Refresh;
            Refresh();
        }

        void Boost(string key, string icon, float x, float d, System.Action a)
        {
            var b = UUUI.RoundButton(boostRow, key, icon, d, UUColors.Cream, UUColors.TeaDark, a);
            UUUI.Place((RectTransform)b.transform, new Vector2(0.5f, 0.5f), new Vector2(x, 10), new Vector2(d, d));
            var t = UUUI.Badge(b.transform.Find("Yuz"), UUColors.Gold, UUColors.Ink, out var badge);
            badges[key] = (badge, t); btns[key] = b;
            var lab = UUUI.Txt(b.transform, UULoc2.T("b." + key), 26, UUColors.Ink, true);
            UUUI.Place(lab.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -26), new Vector2(210, 40));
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
            if (board.Def == null || board.G == null) return;
            levelText.text = UULevels.Title(board.Def, board.LevelNumber);
            bool hard = UULevels.IsHard(board.Def);
            hardBadge.gameObject.SetActive(hard);
            hardText.text = UULevels.IsVeryHard(board.Def) ? UULoc2.T("hud.vhard") : UULoc.T("hud.hard");
            hardBadge.color = UULevels.IsVeryHard(board.Def) ? UUColors.TeaDark : UUColors.Tea;
            hardBadge.rectTransform.sizeDelta = new Vector2(Mathf.Max(150, hardText.preferredWidth + 40), 44);
            if (coinCo == null) { shownCoins = UUSave.coins; coinText.text = shownCoins.ToString(); }
            SetBadge("undo", UUSave.bUndo, UndoPrice, 5);
            SetBadge("shuffle", UUSave.bStrainer, ShufflePrice, 8);
            SetBadge("magnet", UUSave.bMagnet, MagnetPrice, 12);
            SetBadge("side", UUSave.bGlass, SidePrice, 16);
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
