using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace UcteUc
{
    // Ana sayfa (20 Ara 2026, Cay Ocagi duzeninden ayrildi): tam ekran yikama avlusu, ortada Pamuk.
    // Sol ustte logo, sag ustte jeton/yildiz; solda dikey raf (ayarlar, rozetler, album, dukkanim),
    // sagda dikey raf (gunun halisi, hediye, carsi). Sol altta musterinin siparis karti, sag altta buyuk yuvarlak "Yika".
    public class UUHome : MonoBehaviour
    {
        RectTransform root, inner, heroRt, titleRt, playRt, coinPill, orderRt;
        Image dailyBadge, dailyGlow, colBadge, bookBadge, giftDot, washGlow;
        Text dailyBadgeText, colBadgeText, bookBadgeText;
        Text dailyLabel, colLabel, giftLabel, shopLabel, setLabel, troLabel, bookLabel;
        Image dailyCheck;
        Text playText, levelText, coinText, starText;
        CanvasGroup group;
        RawImage yard;
        // siparis karti
        Image custImg;
        Text custName, orderTitle, orderCount, orderStep;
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

            // avlu (ekrani kaplar) + ust/alt okunurluk gecisi
            yard = new GameObject("Avlu", typeof(RectTransform)).AddComponent<RawImage>();
            yard.transform.SetParent(root, false);
            UUUI.Stretch(yard.rectTransform);
            yard.raycastTarget = false;
            var spr = UUArt.Get("bg_home");
            if (spr != null) yard.texture = spr.texture;
            var shade = new GameObject("Golgelendirme", typeof(RectTransform)).AddComponent<RawImage>();
            shade.transform.SetParent(root, false);
            UUUI.Stretch(shade.rectTransform);
            shade.raycastTarget = false;
            shade.texture = ShadeTex();

            inner = UUUI.Rect(root, "Guvenli");
            UUUI.Stretch(inner);
            inner.gameObject.AddComponent<UUSafeArea>();

            // Pamuk: avlunun ortasinda, havuzun kenarinda
            var pam = UUUI.Img(inner, "Pamuk", UUArt.Get("pamuk_cheer"), Color.white);
            pam.preserveAspect = true;
            heroRt = pam.rectTransform;
            UUUI.Place(heroRt, new Vector2(0.5f, 0), new Vector2(-20, 640), new Vector2(380, 380), new Vector2(0.5f, 0));
            heroRt.gameObject.AddComponent<UUBob>().Amp = 10f;
            var pamSh = UUUI.Img(inner, "PamukGolge", UUArt.Circle, new Color(0.02f, 0.12f, 0.16f, 0.28f));
            UUUI.Place(pamSh.rectTransform, new Vector2(0.5f, 0), new Vector2(-20, 640), new Vector2(240, 46));
            pamSh.transform.SetSiblingIndex(heroRt.GetSiblingIndex());

            // logo: sol ust, hafif egik (asili tabela gibi)
            var title = UUUI.Img(inner, "Baslik", UUArt.Get("logo_tr"), Color.white);
            title.preserveAspect = true;
            titleRt = title.rectTransform;
            UUUI.Place(titleRt, new Vector2(0, 1), new Vector2(300, -210), new Vector2(540, 330));
            titleRt.localRotation = Quaternion.Euler(0, 0, 4f);

            // sag ust: jeton ve yildiz alt alta
            coinPill = Chip("Jeton", "coin", new Vector2(-150, -84), out coinText);
            Chip("Yildiz", "star", new Vector2(-150, -190), out starText);

            // sol raf
            float rx = 104, ry = -470, gap = 178, d = 124;
            var set = RailButton("Ayarlar", "settings", new Vector2(0, 1), new Vector2(rx, ry), d, () => UUApp.I.OpenSettings(false), out setLabel);
            var tro = RailButton("Rozetler", "trophy", new Vector2(0, 1), new Vector2(rx, ry - gap), d, () => UUApp.I.OpenAchievements(), out troLabel);
            var book = RailButton("HaliAlbumu", "book", new Vector2(0, 1), new Vector2(rx, ry - gap * 2), d, () => UUApp.I.OpenBook(), out bookLabel);
            bookBadgeText = UUUI.Badge(book.transform.Find("Yuz"), UUColors.Tea, UUColors.Cream, out bookBadge);
            var col = RailButton("Koleksiyon", "collection", new Vector2(0, 1), new Vector2(rx, ry - gap * 3), d, () => UUApp.I.OpenCollection(), out colLabel);
            colBadgeText = UUUI.Badge(col.transform.Find("Yuz"), UUColors.Tea, UUColors.Cream, out colBadge);

            // sag raf
            dailyGlow = UUUI.Img(inner, "GunlukIsik", UUArt.Get("fx_glow"), new Color(0.6f, 0.95f, 1f, 0f));
            UUUI.Place(dailyGlow.rectTransform, new Vector2(1, 1), new Vector2(-rx, ry), new Vector2(280, 280));
            var daily = RailButton("GunlukHali", "daily", new Vector2(1, 1), new Vector2(-rx, ry), d, () => UUDailyCard.Show(), out dailyLabel);
            dailyBadge = UUUI.Img(daily.transform.Find("Yuz"), "Durum", UUArt.Pill, UUColors.Gold);
            UUUI.Place(dailyBadge.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, 6), new Vector2(110, 44));
            dailyBadgeText = UUUI.Txt(dailyBadge.transform, "", 24, UUColors.Ink, true);
            UUUI.Stretch(dailyBadgeText.rectTransform, 0, 2, 0, 0);
            dailyCheck = UUUI.Icon(dailyBadge.transform, "check", new Vector2(32, 32), UUColors.Cream);
            var gift = RailButton("Hediye", "gift", new Vector2(1, 1), new Vector2(-rx, ry - gap), d, () => { if (UUApp.I.ModalCount() == 0) UUGift.Show(); }, out giftLabel);
            giftDot = UUUI.Img(gift.transform.Find("Yuz"), "Nokta", UUArt.Circle, UUColors.Tea);
            UUUI.Place(giftDot.rectTransform, new Vector2(1, 1), new Vector2(-10, -10), new Vector2(38, 38));
            RailButton("Carsi", "shop", new Vector2(1, 1), new Vector2(-rx, ry - gap * 2), d, () => { if (UUApp.I.ModalCount() == 0) UUShop.Show(); }, out shopLabel);

            BuildOrderCard();
            BuildWash();
            Refresh();
        }

        // sag ust bilgi cipi (jeton / yildiz)
        RectTransform Chip(string name, string icon, Vector2 pos, out Text label)
        {
            var c = UUUI.Img(inner, name, UUArt.Pill, UUColors.A(UUColors.Night, 0.82f));
            UUUI.Place(c.rectTransform, new Vector2(1, 1), pos, new Vector2(240, 88));
            var b = UUUI.Img(c.transform, "Cerceve", UUArt.PillBorder, UUColors.A(UUColors.Cream, 0.55f));
            UUUI.Stretch(b.rectTransform);
            var i = UUUI.Icon(c.transform, icon, new Vector2(74, 74), Color.white);
            UUUI.Place(i.rectTransform, new Vector2(0, 0.5f), new Vector2(42, 2), new Vector2(74, 74));
            label = UUUI.Txt(c.transform, "0", 42, UUColors.Cream, true);
            UUUI.Stretch(label.rectTransform, 80, 2, 16, 0);
            return c.rectTransform;
        }

        Button RailButton(string name, string icon, Vector2 anchor, Vector2 pos, float d, System.Action a, out Text label)
        {
            var b = UUUI.RoundButton(inner, name, icon, d, UUColors.Cream, UUColors.TeaDark, a);
            UUUI.Place((RectTransform)b.transform, anchor, pos, new Vector2(d, d));
            label = UUUI.Txt(b.transform, "", 27, UUColors.Cream, true);
            UUUI.Place(label.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -26), new Vector2(200, 40));
            UUUI.Fit(label, 18);
            var o = label.gameObject.AddComponent<Outline>();
            o.effectColor = new Color(0.03f, 0.13f, 0.18f, 0.85f);
            o.effectDistance = new Vector2(2, -2);
            return b;
        }

        // sol alt: siradaki musterinin siparisi (dokununca siparis defteri)
        void BuildOrderCard()
        {
            orderRt = UUUI.Rect(inner, "SiparisKarti");
            UUUI.Place(orderRt, new Vector2(0, 0), new Vector2(330, 250), new Vector2(620, 300));
            var sh = UUUI.Img(orderRt, "Golge", UUArt.Shadow, new Color(0, 0, 0, 0.4f));
            UUUI.Stretch(sh.rectTransform, -26, -40, -26, -14);
            var bg = UUUI.Img(orderRt, "Kagit", UUArt.CardBg, UUColors.Cream, true);
            UUUI.Stretch(bg.rectTransform);
            var br = UUUI.Img(bg.transform, "Dikis", UUArt.CardBorder, UUColors.A(UUColors.Wood, 0.85f));
            UUUI.Stretch(br.rectTransform);
            orderRt.localRotation = Quaternion.Euler(0, 0, -2f);
            var btn = orderRt.gameObject.AddComponent<Button>();
            btn.targetGraphic = bg;
            btn.transition = Selectable.Transition.None;
            btn.onClick.AddListener(() => { UUAudio.Tap(); StartCoroutine(UUAnim.Punch(orderRt, 0.06f)); UUApp.I.OpenMap(); });
            // ustte mandal: kagit ipe asili
            var pin = UUUI.Img(orderRt, "Mandal", UUArt.Round, UUColors.Tea);
            UUUI.Place(pin.rectTransform, new Vector2(0.5f, 1), new Vector2(0, 6), new Vector2(46, 70));
            pin.pixelsPerUnitMultiplier = 3f;
            // musteri portresi (yuvarlak)
            var face = UUUI.Img(bg.transform, "Portre", UUArt.Circle, UUColors.CreamDark);
            UUUI.Place(face.rectTransform, new Vector2(0, 0.5f), new Vector2(118, 8), new Vector2(184, 184));
            face.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            custImg = UUUI.Img(face.transform, "Musteri", UUArt.Px, Color.white);
            custImg.preserveAspect = true;
            UUUI.Place(custImg.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -4), new Vector2(196, 196), new Vector2(0.5f, 0));
            var ring = UUUI.Img(bg.transform, "Halka", UUArt.Ring, UUColors.Tea);
            UUUI.Place(ring.rectTransform, new Vector2(0, 0.5f), new Vector2(118, 8), new Vector2(196, 196));
            orderStep = UUUI.Txt(bg.transform, "", 24, UUColors.TeaDark, true, TextAnchor.MiddleLeft);
            UUUI.Place(orderStep.rectTransform, new Vector2(0, 1), new Vector2(232, -28), new Vector2(370, 34), new Vector2(0, 1));
            custName = UUUI.Txt(bg.transform, "", 40, UUColors.Ink, true, TextAnchor.MiddleLeft);
            UUUI.Place(custName.rectTransform, new Vector2(0, 1), new Vector2(232, -62), new Vector2(370, 52), new Vector2(0, 1));
            UUUI.Fit(custName, 26);
            orderTitle = UUUI.Txt(bg.transform, "", 28, UUColors.InkSoft, true, TextAnchor.MiddleLeft);
            UUUI.Place(orderTitle.rectTransform, new Vector2(0, 1), new Vector2(232, -116), new Vector2(370, 40), new Vector2(0, 1));
            UUUI.Fit(orderTitle, 20);
            var bar = UUUI.Img(bg.transform, "Cubuk", UUArt.Pill, UUColors.CreamDark);
            UUUI.Place(bar.rectTransform, new Vector2(0, 0), new Vector2(232, 40), new Vector2(360, 50), new Vector2(0, 0));
            var fill = UUUI.Img(bar.transform, "Dolu", UUArt.Pill, UUColors.Green);
            orderFill = fill.rectTransform;
            orderFill.anchorMin = Vector2.zero; orderFill.anchorMax = new Vector2(0.1f, 1);
            orderFill.offsetMin = new Vector2(4, 4); orderFill.offsetMax = new Vector2(-4, -4);
            orderCount = UUUI.Txt(bar.transform, "", 28, UUColors.Ink, true);
            UUUI.Stretch(orderCount.rectTransform, 0, 2, 0, 0);
        }

        // sag alt: buyuk yuvarlak "Yika"
        void BuildWash()
        {
            washGlow = UUUI.Img(inner, "YikaIsik", UUArt.Get("fx_glow"), new Color(0.6f, 0.95f, 1f, 0.5f));
            UUUI.Place(washGlow.rectTransform, new Vector2(1, 0), new Vector2(-196, 400), new Vector2(520, 520));
            var play = UUUI.Btn(inner, "Yika", new Vector2(330, 330), UUColors.Green, () => UUApp.I.Play(), UUArt.BtnCircle);
            playRt = (RectTransform)play.transform;
            UUUI.Place(playRt, new Vector2(1, 0), new Vector2(-196, 400), new Vector2(330, 330));
            var face = play.transform.Find("Yuz");
            var ring = UUUI.Img(face, "Halka", UUArt.Ring, UUColors.A(UUColors.Cream, 0.9f));
            UUUI.Stretch(ring.rectTransform, 10, 18, 10, 6);
            var ic = UUUI.Icon(face, "sponge", new Vector2(120, 120), Color.white);
            UUUI.Place(ic.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 70), new Vector2(120, 120));
            playText = UUUI.Txt(face, "", 66, UUColors.Cream, true);
            UUUI.Place(playText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -24), new Vector2(290, 80));
            var s1 = playText.gameObject.AddComponent<Shadow>();
            s1.effectColor = new Color(0, 0, 0, 0.3f); s1.effectDistance = new Vector2(0, -3);
            levelText = UUUI.Txt(face, "", 30, UUColors.A(UUColors.Cream, 0.92f), true);
            UUUI.Place(levelText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -84), new Vector2(280, 44));
        }

        // ustte %22 ve altta %24 hafif koyu, orta acik (avlu acik renkli: daha hafif)
        static Texture2D shadeTex;
        static Texture2D ShadeTex()
        {
            if (shadeTex != null) return shadeTex;
            const int H = 256;
            shadeTex = new Texture2D(1, H, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            for (int y = 0; y < H; y++)
            {
                float v = y / (H - 1f);
                float a = Mathf.Max(Mathf.Clamp01((0.24f - v) / 0.24f) * 0.45f, Mathf.Clamp01((v - 0.78f) / 0.22f) * 0.40f);
                shadeTex.SetPixel(0, y, new Color(0.02f, 0.10f, 0.14f, a));
            }
            shadeTex.Apply();
            return shadeTex;
        }

        Vector2 lastRootSize;

        void FitYard()
        {
            var sz = root.rect.size;
            if (yard.texture == null || sz.x < 1f || sz.y < 1f) return;
            lastRootSize = sz;
            float a = sz.x / sz.y, ta = (float)yard.texture.width / yard.texture.height;
            yard.uvRect = a < ta ? new Rect(0.5f - a / ta * 0.5f, 0, a / ta, 1) : new Rect(0, 0.5f - ta / a * 0.5f, 1, ta / a);
        }

        void RefreshOrder()
        {
            int stop = UUJourney.CurrentStop;
            var spr = UUArt.Get(UUJourney.Image(stop));
            if (spr != null) custImg.sprite = spr;
            custName.text = UUJourney.Name(stop);
            orderTitle.text = UUJourney.Order(stop);
            orderStep.text = UULoc2.F("home.stop", stop + 1, UUJourney.Count);
            int a0 = UUJourney.StartOf(stop), b0 = UUJourney.EndOf(stop);
            int doneHere = Mathf.Clamp(UUJourney.CompletedLevels - a0 + 1, 0, b0 - a0 + 1);
            orderCount.text = UULoc2.F("order.rugs", doneHere, b0 - a0 + 1);
            orderFill.anchorMax = new Vector2(Mathf.Max(0.08f, UUJourney.Progress(stop)), 1);
        }

        public void Refresh()
        {
            ((Image)titleRt.GetComponent<Image>()).sprite = UUArt.Get(UULoc.Idx == 0 ? "logo_tr" : "logo_en");
            RefreshOrder();
            giftLabel.text = UULoc2.T("home.gift");
            shopLabel.text = UULoc2.T("home.shop");
            setLabel.text = UULoc.T("set.title");
            troLabel.text = UULoc2.T("st.badges");
            bookLabel.text = UULoc2.T("st.album");
            giftDot.gameObject.SetActive(UUGift.Ready);
            colLabel.text = UULoc.T("col.btn");
            int nc = UUCollection.NewCount();
            colBadge.gameObject.SetActive(nc > 0);
            colBadgeText.text = nc.ToString();
            int nb = UUAlbum.UnseenCount();
            bookBadge.gameObject.SetActive(nb > 0);
            bookBadgeText.text = nb.ToString();
            bool dd = UUSave.DailyDoneToday;
            dailyLabel.text = UULoc.T("daily.btn");
            dailyBadge.color = dd ? UUColors.Green : UUColors.Gold;
            dailyBadgeText.text = dd ? "" : UULoc.T("daily.ready");
            dailyCheck.gameObject.SetActive(dd);
            dailyBadge.rectTransform.sizeDelta = dd ? new Vector2(60, 44) : new Vector2(Mathf.Max(100, dailyBadgeText.preferredWidth + 32), 44);
            playText.text = UULoc.T("home.play");
            int n = UUSave.level;
            levelText.text = UULevels.IsMaster(n) ? UULoc.F("master", n - UULevels.Count) : UULoc.F("level", n);
            coinText.text = UUSave.coins.ToString();
            starText.text = UUSave.TotalStars().ToString();
        }

        void Update()
        {
            if (group.alpha < 0.05f) return;
            if (root.rect.size != lastRootSize) FitYard();
            // Yika butonunun arkasinda su isigi nabzi
            float k = 0.35f + 0.18f * Mathf.Sin(UUTime.T * 2.0f);
            washGlow.color = new Color(0.6f, 0.95f, 1f, k);
            float s = 1f + 0.025f * Mathf.Sin(UUTime.T * 2.0f);
            if (!UUSave.reduceMotion) playRt.localScale = new Vector3(s, s, 1);
            float dk = UUSave.DailyDoneToday ? 0f : 0.25f + 0.2f * Mathf.Sin(UUTime.T * 2.4f);
            dailyGlow.color = new Color(0.6f, 0.95f, 1f, dk);
        }

        public bool IsOpen => gameObject.activeSelf && group.alpha > 0.01f;

        public void Show(bool animate)
        {
            Refresh();
            gameObject.SetActive(true);
            group.blocksRaycasts = true;
            StopAllCoroutines();
            FitYard();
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
                titleRt.anchoredPosition = tp + new Vector2(-60f * (1 - e), 0);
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
