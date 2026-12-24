using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace UcteUc
{
    // Ana sayfa (2.0, 24 Ara 2026): tam ekran 3B carsi sokagi; ustte logo, ortada Hayri Usta. Altta cizgili kumasli pazar tezgahi (Usta arkasinda durur):
    // tezgahin ustunde buyuk OYNA blogu (iki yaninda bolum oncesi guclendiriciler), onunde dukkan levhasi ve dort karo (Carsi, Sepetler, Haftalik, Gunluk).
    // Butun parcalar boyali ahsap oyuncak dilinde: Resources/Art/ab_*.png, uretim tools/art/arayuz.
    public class UUHome : MonoBehaviour
    {
        RectTransform root, inner, heroRt, titleRt, playRt, coinPill, orderRt;
        Image washGlow, hfIkon, hfKilit, dailyCheck;
        RectTransform ordBadge, hfNokta, dailyBadge;
        Text dailyLabel, shopLabel, ordLabel, ordBadgeText, hfLabel, dailyBadgeText;
        Text playText, levelText, coinText, starText;
        CanvasGroup group;
        // siparis karti
        Image custImg;
        Text custName, orderCount;
        RectTransform orderFill;

        public static UUHome Create(RectTransform canvasRoot, RectTransform safe)
        {
            var rt = UUUI.Rect(canvasRoot, "AnaSayfa");
            UUUI.Stretch(rt);
            var h = rt.gameObject.AddComponent<UUHome>();
            h.root = rt;
            h.Build();
            return h;
        }

        void Build()
        {
            group = UUUI.Group(gameObject);

            // carsi sokagi dunyada (UUEv); burada yalniz ust/alt okunurluk gecisi
            var shade = new GameObject("Golgelendirme", typeof(RectTransform)).AddComponent<RawImage>();
            shade.transform.SetParent(root, false);
            UUUI.Stretch(shade.rectTransform);
            shade.raycastTarget = false;
            shade.texture = ShadeTex();

            inner = UUUI.Rect(root, "Guvenli");
            UUUI.Stretch(inner);
            inner.gameObject.AddComponent<UUSafeArea>();

            // pazar tezgahi: kumas ekranin altina tasar, ortasi hep ekranin ortasinda (karolarin arasina kirmizi serit gelir)
            var tz = UUUI.Rect(inner, "Tezgah"); tz.anchorMin = Vector2.zero; tz.anchorMax = new Vector2(1, 0); tz.pivot = new Vector2(0.5f, 1); tz.anchoredPosition = new Vector2(0, TezgahY + 40); tz.sizeDelta = new Vector2(0, 800);
            var ti = tz.gameObject.AddComponent<RawImage>(); ti.texture = UUArt.Get("ab_tezgah").texture; ti.raycastTarget = false; tz.gameObject.AddComponent<UUSerit>().en = 1500;

            // ust serit: solda ayarlar, sagda yildiz ve Akce yan yana
            UUUI.Topuz(inner, "Ayarlar", "settings", new Vector2(0, 1), new Vector2(84, -98), () => UUApp.I.OpenSettings(false));
            coinPill = Chip("Akce", "coin", -140, out coinText);
            Chip("Yildiz", "star", -396, out starText);

            // logo: ustte ortada, duz
            var title = UUUI.Img(inner, "Baslik", UUArt.Get("logo_tr"), Color.white);
            title.preserveAspect = true;
            titleRt = title.rectTransform;
            UUUI.Place(titleRt, new Vector2(0.5f, 1), new Vector2(0, -LogoY), LogoBoyu);

            // Hayri Usta dunyada durur (UUEv); burada yalniz dokunma alani: dokununca ziplar, el sallar
            heroRt = UUUI.Rect(inner, "Usta"); UUUI.Place(heroRt, new Vector2(0.5f, 0), new Vector2(0, 680), new Vector2(460, 520), new Vector2(0.5f, 0)); var hi = heroRt.gameObject.AddComponent<Image>(); hi.color = new Color(1, 1, 1, 0); var hb = heroRt.gameObject.AddComponent<Button>(); hb.targetGraphic = hi; hb.transition = Selectable.Transition.None; hb.onClick.AddListener(() => { UUAudio.Play("sfx_found", .5f, .04f, 1.25f); UUHaptics.Play(UUHaptics.Kind.Light); if (UUDunya.I != null) UUDunya.I.Ev.Selam(); });

            BuildOrderCard();
            BuildWash();

            // tezgahin onunde dort karo
            Karo(0, "Carsi", "ic_shop", () => { if (UUApp.I.ModalCount() == 0) UUShop.Show(); }, out shopLabel);
            var ord = Karo(1, "Siparis", "ic_book", () => { if (UUApp.I.ModalCount() == 0) UUOrdersPanel.Show(); }, out ordLabel); ordBadge = UUUI.Rozet(ord, new Vector2(92, 100), UUColors.Green, 26, out ordBadgeText);
            var hf = Karo(2, "Hafta", "ic_medal", () => { if (UUApp.I.ModalCount() == 0) UUHaftaPanel.Show(); }, out hfLabel); hfIkon = hf.Find("Ikon").GetComponent<Image>(); hfKilit = UUUI.Icon(hf, "ic_lock", new Vector2(62, 62), Color.white); hfKilit.rectTransform.anchoredPosition = new Vector2(44, 6); hfKilit.raycastTarget = false; hfNokta = UUUI.Rozet(hf, new Vector2(92, 100), UUColors.Tea, 26, out var hu); hu.text = "!";
            var daily = Karo(3, "Gunluk", "ic_daily", () => UUDailyCard.Show(), out dailyLabel); dailyBadge = UUUI.Rozet(daily, new Vector2(92, 100), UUColors.Tea, 26, out dailyBadgeText); dailyBadgeText.text = "!";
            dailyCheck = UUUI.Icon(dailyBadge, "check", new Vector2(40, 40), Color.white); dailyCheck.rectTransform.anchoredPosition = Vector2.zero;
            Refresh();
        }

        // acilis perdesi logoyu ayni resimle, ayni yere tasir (UUApp.BootCover)
        public Sprite LogoResmi => UUArt.Get(UULoc.Idx == 0 ? "logo_tr" : "logo_en");
        public Vector2 LogoBoyu => new Vector2(620, 470);
        public float LogoY => 400;
        public void LogoGoster(bool g) => titleRt.GetComponent<Image>().enabled = g;

        public const float TezgahY = 452;      // tezgah tablasinin ust kenari: guvenli alanin altindan

        // ust bilgi cipi (Akce / yildiz): krem ahsap hap, solunda tasan simge
        RectTransform Chip(string name, string icon, float x, out Text label)
        {
            var c = UUUI.Parca(inner, name, "ab_hap"); c.rectTransform.anchorMin = c.rectTransform.anchorMax = new Vector2(1, 1); c.rectTransform.anchoredPosition = new Vector2(x, -100);
            var i = UUUI.Icon(c.transform, icon, new Vector2(82, 82), Color.white); i.rectTransform.anchoredPosition = new Vector2(-86, 8);
            label = UUUI.Txt(c.transform, "0", 42, UUColors.Ink, true); UUUI.Place(label.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(26, 9), new Vector2(132, 60)); UUUI.Fit(label, 22);
            return c.rectTransform;
        }

        // tezgahin onundeki karo: oyunun taslari gibi krem yuz + ahsap yan; simge ustte, adi altinda
        RectTransform Karo(int i, string name, string resim, System.Action a, out Text label)
        {
            var rt = UUUI.Rect(inner, name); UUUI.Place(rt, new Vector2(0.5f, 0), new Vector2((i - 1.5f) * 250f, 110), new Vector2(222, 236));
            var yuz = UUUI.Parca(rt, "Zemin", "ab_karo", 1f, true); var b = UUUI.Bas(rt, yuz, a, 9);
            var ic = UUUI.Img(yuz.transform, "Ikon", UUArt.Get(resim), Color.white); ic.preserveAspect = true; UUUI.Place(ic.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 38), new Vector2(136, 136));
            label = UUUI.Txt(yuz.transform, "", 33, UUColors.Ink, true); UUUI.Place(label.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -60), new Vector2(198, 48)); UUUI.Fit(label, 18);
            return yuz.rectTransform;
        }

        // dukkan levhasi: tezgahin onune cakili ahsap cerceveli tabela (dokununca carsi yolu)
        void BuildOrderCard()
        {
            orderRt = UUUI.Rect(inner, "DukkanLevhasi"); UUUI.Place(orderRt, new Vector2(0.5f, 0), new Vector2(0, TezgahY - 132), new Vector2(900, 158));
            var bg = UUUI.Parca(orderRt, "Plaka", "ab_levha", 1f, true); UUUI.Bas(orderRt, bg, () => UUApp.I.OpenMap(), 7);
            custImg = UUUI.Img(bg.transform, "Esya", UUArt.Px, Color.white); custImg.preserveAspect = true; UUUI.Place(custImg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-380, 12), new Vector2(108, 108));
            custName = UUUI.Txt(bg.transform, "", 40, UUColors.Ink, true, TextAnchor.MiddleLeft); UUUI.Place(custName.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-308, 39), new Vector2(560, 54), new Vector2(0, 0.5f)); UUUI.Fit(custName, 24);
            var bar = UUUI.Img(bg.transform, "Cubuk", UUArt.Pill, UUColors.Hex("DEC296")); UUUI.Place(bar.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-44, -10), new Vector2(528, 40));
            var fill = UUUI.Img(bar.transform, "Dolu", UUArt.Pill, UUColors.Hex("12958B")); orderFill = fill.rectTransform; orderFill.anchorMin = Vector2.zero; orderFill.anchorMax = new Vector2(0.1f, 1); orderFill.offsetMin = new Vector2(4, 4); orderFill.offsetMax = new Vector2(-4, -4);
            orderCount = UUUI.Txt(bar.transform, "", 28, UUColors.Cream, true); UUUI.Stretch(orderCount.rectTransform, 0, 2, 0, 0); UUUI.Kalin(orderCount, UUColors.Hex("3C1E0E"), 2.5f);
            var od = UUUI.Icon(bg.transform, "chest", new Vector2(110, 110), Color.white); od.rectTransform.anchoredPosition = new Vector2(346, 14);
        }

        // tezgahin ustunde duran buyuk OYNA blogu
        void BuildWash()
        {
            washGlow = UUUI.Img(inner, "OynaIsik", UUArt.Get("fx_glow"), new Color(1f, 0.85f, 0.4f, 0.5f));
            UUUI.Place(washGlow.rectTransform, new Vector2(0.5f, 0), new Vector2(0, TezgahY + 118), new Vector2(980, 460));
            playRt = UUUI.Rect(inner, "Oyna"); UUUI.Place(playRt, new Vector2(0.5f, 0), new Vector2(0, TezgahY + 104), new Vector2(620, 226));
            var yuz = UUUI.Parca(playRt, "Yuz", "ab_oyna", 0.94f, true); UUUI.Bas(playRt, yuz, () => UUGecis.Yap(() => UUApp.I.Play()), 12);
            playText = UUUI.Txt(yuz.transform, "", 104, UUColors.Cream, true); UUUI.Place(playText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 46), new Vector2(560, 124)); UUUI.Fit(playText, 48); UUUI.Kalin(playText, UUColors.Hex("B05408"), 6f, 9f);
            levelText = UUUI.Txt(yuz.transform, "", 44, UUColors.Hex("7A3A08"), true); UUUI.Place(levelText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -40), new Vector2(540, 58)); UUUI.Fit(levelText, 26);
            // bolum oncesi guclendiriciler: OYNA'nin iki yaninda (20. bolumden sonra gorunur)
            preA = PreChip("Cirak", "apprentice", "ab_geri", -412, 0);
            preS = PreChip("Bereket", "slot", "ab_miknatis", 412, 1);
        }

        // ---- bolum oncesi guclendiriciler (Cirak: basta 2 ucluyu toplar; Bereket: raf 8 yuva) ----
        public const int ApprenticeLevel = 20, SlotLevel = 25, ApprenticePrice = 150, SlotPrice = 200;
        public static bool SelApprentice, SelSlot;
        class Pre { public RectTransform rt, badge; public Image ring, kenar, icon; public Text badgeText, label; }
        Pre preA, preS;

        Pre PreChip(string name, string icon, string blok, float x, int kind)
        {
            var p = new Pre(); p.rt = UUUI.Rect(inner, name); UUUI.Place(p.rt, new Vector2(0.5f, 0), new Vector2(x, TezgahY + 78), new Vector2(174, 188));
            var yuz = UUUI.Parca(p.rt, "Yuz", blok, 0.80f, true); UUUI.Bas(p.rt, yuz, () => TogglePre(kind), 8);
            p.ring = UUUI.Img(yuz.transform, "Secili", UUArt.CardBorder, UUColors.Cream); p.ring.raycastTarget = false; UUUI.Place(p.ring.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 17), new Vector2(186, 178));
            p.icon = UUUI.Icon(yuz.transform, icon, new Vector2(112, 112), Color.white); p.icon.rectTransform.anchoredPosition = new Vector2(0, 30);
            p.label = UUUI.Txt(yuz.transform, "", 27, UUColors.Cream, true); UUUI.Place(p.label.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -42), new Vector2(158, 40)); UUUI.Fit(p.label, 15); UUUI.Kalin(p.label, UUColors.Hex("4A2614"), 3f);
            p.badge = UUUI.Rozet(yuz.transform, new Vector2(74, 82), UUColors.Tea, 28, out p.badgeText); p.kenar = p.badge.GetComponent<Image>();
            return p;
        }

        void TogglePre(int kind)
        {
            if (UUApp.I.ModalCount() > 0) return;
            int need = kind == 0 ? ApprenticeLevel : SlotLevel;
            if (UUSave.level < need) { UUToast.Show(UULoc.F("pre.locked", need), 2f); return; }
            bool sel = kind == 0 ? SelApprentice : SelSlot;
            int stock = kind == 0 ? UUSave.bStartWater : UUSave.bStartWide;
            if (!sel && stock <= 0)
            {
                int price = kind == 0 ? ApprenticePrice : SlotPrice;
                if (UUSave.coins < price) { UUShop.Show(); return; }
                if (!UUApp.I.Spend(price, kind == 0 ? "apprentice" : "slot")) return;
                if (kind == 0) UUSave.bStartWater++; else UUSave.bStartWide++;
                UUSave.Save();
                UUAudio.Play("sfx_buy", 0.8f);
            }
            sel = !sel;
            if (kind == 0) SelApprentice = sel; else SelSlot = sel;
            if (sel) UUToast.Show(UULoc.T(kind == 0 ? "pre.apprentice.d" : "pre.slot.d"), 2.4f); else UUAudio.Tap();
            Refresh();
        }

        void RefreshPre(Pre p, int kind)
        {
            bool show = UUSave.level >= ApprenticeLevel;
            p.rt.gameObject.SetActive(show);
            if (!show) return;
            bool locked = UUSave.level < (kind == 0 ? ApprenticeLevel : SlotLevel);
            int stock = kind == 0 ? UUSave.bStartWater : UUSave.bStartWide;
            bool sel = !locked && (kind == 0 ? SelApprentice : SelSlot);
            p.ring.gameObject.SetActive(sel);
            p.badge.gameObject.SetActive(!locked);
            p.badge.GetChild(0).GetComponent<Image>().color = sel ? UUColors.Green : stock > 0 ? UUColors.Tea : UUColors.GoldDark;
            p.badgeText.text = stock > 0 ? stock.ToString() : "+";
            p.label.text = locked ? UULoc.F("pre.lockedShort", kind == 0 ? ApprenticeLevel : SlotLevel) : UULoc.T(kind == 0 ? "pre.apprentice" : "pre.slot");
            UUUI.Group(p.rt.gameObject).alpha = locked ? 0.55f : 1f;
        }

        // ustte hafif sicak golge: haplar ve logo okunur
        static Texture2D shadeTex;
        static Texture2D ShadeTex()
        {
            if (shadeTex != null) return shadeTex;
            const int H = 256;
            shadeTex = new Texture2D(1, H, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            for (int y = 0; y < H; y++)
            {
                float v = y / (H - 1f);
                float a = Mathf.Clamp01((v - 0.80f) / 0.20f) * 0.26f;                       // yalniz ustte; alti tezgah kapatiyor
                shadeTex.SetPixel(0, y, new Color(0.24f, 0.12f, 0.05f, a));
            }
            shadeTex.Apply();
            return shadeTex;
        }

        void RefreshOrder()
        {
            int stop = UUJourney.CurrentStop;
            var spr = UUArt.Get(UUJourney.Image(stop));
            if (spr != null) custImg.sprite = spr;
            custName.text = UUJourney.Name(stop);
            int a0 = UUJourney.StartOf(stop), b0 = UUJourney.EndOf(stop);
            int doneHere = Mathf.Clamp(UUJourney.CompletedLevels - a0 + 1, 0, b0 - a0 + 1);
            orderCount.text = doneHere + " / " + (b0 - a0 + 1);
            orderFill.anchorMax = new Vector2(Mathf.Max(0.08f, UUJourney.Progress(stop)), 1);
        }

        public void Refresh()
        {
            ((Image)titleRt.GetComponent<Image>()).sprite = LogoResmi;
            RefreshOrder();
            RefreshPre(preA, 0); RefreshPre(preS, 1);
            ordLabel.text = UULoc.T("ord.btn"); shopLabel.text = UULoc2.T("home.shop"); hfLabel.text = UULoc.T("hf.btn"); dailyLabel.text = UULoc.T("daily.btn");
            hfNokta.gameObject.SetActive(UUHafta.OdulVar); if (hfIkon != null) { hfIkon.sprite = UUArt.Get(UULevels.ItemName(UUHafta.Dukkan, 0)); hfIkon.color = UUHafta.Acik ? Color.white : new Color(1, 1, 1, 0.45f); hfKilit.gameObject.SetActive(!UUHafta.Acik); }
            int no = UUOrders.ReadyCount(); ordBadge.gameObject.SetActive(no > 0); ordBadgeText.text = no.ToString();
            bool dd = UUSave.DailyDoneToday; dailyBadge.GetChild(0).GetComponent<Image>().color = dd ? UUColors.Green : UUColors.Tea; dailyBadgeText.gameObject.SetActive(!dd); dailyCheck.gameObject.SetActive(dd);
            playText.text = UUUI.Buyult(UULoc.T("home.play"));
            int n = UUSave.level;
            levelText.text = UULevels.IsMaster(n) ? UULoc.F("master", n - UULevels.Count) : UULoc.F("level", n);
            coinText.text = UUSave.coins.ToString();
            starText.text = UUSave.TotalStars().ToString();
        }

        void Update()
        {
            if (group.alpha < 0.05f) return;
            // Yika butonunun arkasinda su isigi nabzi
            float k = 0.35f + 0.18f * Mathf.Sin(UUTime.T * 2.0f);
            washGlow.color = new Color(1f, 0.85f, 0.4f, k);
            float s = 1f + 0.025f * Mathf.Sin(UUTime.T * 2.0f);
            if (!UUSave.reduceMotion) playRt.localScale = new Vector3(s, s, 1);
        }

        public bool IsOpen => gameObject.activeSelf && group.alpha > 0.01f;

        public void Show(bool animate)
        {
            Refresh();
            gameObject.SetActive(true); if (UUDunya.I != null) UUDunya.I.Ev.Yenile();
            group.blocksRaycasts = true;
            StopAllCoroutines();
            if (!animate) { group.alpha = 1; return; }
            StartCoroutine(Enter());
        }

        IEnumerator Enter()
        {
            group.alpha = 0;
            Vector2 tp = titleRt.anchoredPosition, op = orderRt.anchoredPosition;
            Vector3 ps = playRt.localScale;
            yield return UUAnim.Run(0.55f, t =>
            {
                float e = UUAnim.OutCubic(t);
                group.alpha = Mathf.Clamp01(t * 2.2f);
                titleRt.anchoredPosition = tp + new Vector2(0, 80f * (1 - e));
                orderRt.anchoredPosition = op + new Vector2(0, -60f * (1 - UUAnim.OutBack(t)));
                playRt.localScale = Vector3.one * Mathf.LerpUnclamped(0.6f, 1f, UUAnim.OutBack(t));
            });
            titleRt.anchoredPosition = tp; orderRt.anchoredPosition = op; playRt.localScale = Vector3.one;
        }

        public void Hide()
        {
            group.blocksRaycasts = false;
            if (!gameObject.activeInHierarchy) return;
            StopAllCoroutines();
            StartCoroutine(HideRoutine());
        }

        IEnumerator HideRoutine()
        {
            float a0 = group.alpha;
            yield return UUAnim.Run(0.3f, t => group.alpha = Mathf.Lerp(a0, 0f, UUAnim.OutCubic(t)));
            gameObject.SetActive(false);
        }
    }
}
