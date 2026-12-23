using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace UcteUc
{
    // Ana sayfa (Ucte Uc'e ozgu duzen, 21 Ara 2026): tam ekran carsi sokagi; ustte ortada logo, altinda Hayri Usta,
    // dukkan levhasi (lacivert plaka), genis "Oyna" dugmesi ve en altta 6 dugmeli rihtim. Ust seritte ayarlar, yildiz, Akce.
    public class UUHome : MonoBehaviour
    {
        RectTransform root, inner, heroRt, titleRt, playRt, coinPill, orderRt;
        Image dailyBadge, dailyGlow, colBadge, bookBadge, giftDot, washGlow;
        Text dailyBadgeText, colBadgeText, bookBadgeText;
        Text dailyLabel, colLabel, giftLabel, shopLabel, setLabel, troLabel, bookLabel;
        Text ordLabel, ordBadgeText; Image ordBadge;
        Text hfLabel; Image hfIkon, hfNokta;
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

            // carsi sokagi (ekrani kaplar) + ust/alt okunurluk gecisi
            yard = new GameObject("Carsi", typeof(RectTransform)).AddComponent<RawImage>();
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

            // ust serit: solda ayarlar, sagda yildiz ve Akce yan yana
            var set = UUUI.RoundButton(inner, "Ayarlar", "settings", 96, UUColors.Cream, UUColors.Ink, () => UUApp.I.OpenSettings(false));
            UUUI.Place((RectTransform)set.transform, new Vector2(0, 1), new Vector2(84, -84), new Vector2(96, 96));
            setLabel = UUUI.Txt(set.transform, "", 1, new Color(0, 0, 0, 0));
            coinPill = Chip("Akce", "coin", new Vector2(-136, -84), out coinText);
            Chip("Yildiz", "star", new Vector2(-376, -84), out starText);

            // logo: ustte ortada, duz
            var title = UUUI.Img(inner, "Baslik", UUArt.Get("logo_tr"), Color.white);
            title.preserveAspect = true;
            titleRt = title.rectTransform;
            UUUI.Place(titleRt, new Vector2(0.5f, 1), new Vector2(0, -400), new Vector2(620, 470));

            // Hayri Usta: logonun altinda, ortada
            var pam = UUUI.Img(inner, "Usta", UUArt.Get("pamuk_cheer"), Color.white);
            pam.preserveAspect = true;
            heroRt = pam.rectTransform;
            UUUI.Place(heroRt, new Vector2(0.5f, 0), new Vector2(0, 706), new Vector2(490, 490), new Vector2(0.5f, 0));   // beli dukkan levhasinin arkasinda kalsin (kesik kenar gorunmesin)
            heroRt.gameObject.AddComponent<UUBob>().Amp = 8f;

            BuildOrderCard();
            BuildWash();

            // alt rihtim: 6 dugme yan yana (carsi, album, dukkanim, gunun bulmacasi, hediye, rozetler)
            var dock = UUUI.Img(inner, "Rihtim", UUArt.Round, UUColors.A(UUColors.Night, 0.92f));
            dock.pixelsPerUnitMultiplier = 1.4f;
            UUUI.Place(dock.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 104), new Vector2(1040, 196));
            var dline = UUUI.Img(dock.transform, "Cizgi", UUArt.CardBorder, UUColors.A(UUColors.Gold, 0.9f));
            dline.pixelsPerUnitMultiplier = 1.4f;
            UUUI.Stretch(dline.rectTransform, 6, 6, 6, 6);
            float step = 375, ara = 125, x0 = -step * 2f, d = 124;   // dort dugme: Carsi, Sepetler, Haftanin Dukkani, Gunun Bulmacasi
            RailButton(dock.transform, "Carsi", "shop", -step, d, () => { if (UUApp.I.ModalCount() == 0) UUShop.Show(); }, out shopLabel);
            var book = RailButton(dock.transform, "Album", "book", x0 + step, d, () => UUApp.I.OpenBook(), out bookLabel);
            bookBadgeText = UUUI.Badge(book.transform.Find("Yuz"), UUColors.Tea, UUColors.Cream, out bookBadge);
            book.gameObject.SetActive(false);   // Album bu oyunda yok
            var ord = RailButton(dock.transform, "Siparis", "book", -ara, d, () => { if (UUApp.I.ModalCount() == 0) UUOrdersPanel.Show(); }, out ordLabel);
            ordBadgeText = UUUI.Badge(ord.transform.Find("Yuz"), UUColors.Green, UUColors.Cream, out ordBadge);
            var hf = RailButton(dock.transform, "Hafta", "medal", ara, d, () => { if (UUApp.I.ModalCount() == 0) UUHaftaPanel.Show(); }, out hfLabel); hfIkon = hf.transform.Find("Yuz").GetComponentInChildren<Image>(); foreach (var q in hf.transform.Find("Yuz").GetComponentsInChildren<Image>()) if (q.name.StartsWith("Ikon") || q.name.StartsWith("ic_") || q.sprite == UUArt.Get("ic_medal")) hfIkon = q;
            hfNokta = UUUI.Img(hf.transform.Find("Yuz"), "Nokta", UUArt.Circle, UUColors.Tea); UUUI.Place(hfNokta.rectTransform, new Vector2(1, 1), new Vector2(-8, -8), new Vector2(36, 36));
            var col = RailButton(dock.transform, "Dukkanim", "collection", x0 + step * 2, d, () => UUApp.I.OpenCollection(), out colLabel);
            colBadgeText = UUUI.Badge(col.transform.Find("Yuz"), UUColors.Tea, UUColors.Cream, out colBadge);
            col.gameObject.SetActive(false);   // Dukkanim ekrani yeniden tasarlanana kadar gizli (icerigi eski oyuna aitti)
            dailyGlow = UUUI.Img(dock.transform, "GunlukIsik", UUArt.Get("fx_glow"), new Color(1f, 0.85f, 0.4f, 0f));
            UUUI.Place(dailyGlow.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(step, 14), new Vector2(240, 240));
            var daily = RailButton(dock.transform, "Gunluk", "daily", step, d, () => UUDailyCard.Show(), out dailyLabel);
            dailyBadge = UUUI.Img(daily.transform.Find("Yuz"), "Durum", UUArt.Pill, UUColors.Gold);
            UUUI.Place(dailyBadge.rectTransform, new Vector2(0.5f, 1f), new Vector2(0, 8), new Vector2(110, 40));
            dailyBadgeText = UUUI.Txt(dailyBadge.transform, "", 22, UUColors.Ink, true);
            UUUI.Stretch(dailyBadgeText.rectTransform, 0, 2, 0, 0);
            dailyCheck = UUUI.Icon(dailyBadge.transform, "check", new Vector2(30, 30), UUColors.Cream);
            var gift = RailButton(dock.transform, "Hediye", "gift", x0 + step * 3, d, () => { if (UUApp.I.ModalCount() == 0) UUGift.Show(); }, out giftLabel);
            giftDot = UUUI.Img(gift.transform.Find("Yuz"), "Nokta", UUArt.Circle, UUColors.Tea);
            UUUI.Place(giftDot.rectTransform, new Vector2(1, 1), new Vector2(-8, -8), new Vector2(34, 34));
            gift.gameObject.SetActive(false);   // hediye takvimi bu oyunda yok
            RailButton(dock.transform, "Rozetler", "trophy", x0 + step * 4, d, () => UUApp.I.OpenAchievements(), out troLabel).gameObject.SetActive(false);   // rozetler bu oyunda yok
            Refresh();
        }

        // ust bilgi cipi (Akce / yildiz)
        RectTransform Chip(string name, string icon, Vector2 pos, out Text label)
        {
            var c = UUUI.Img(inner, name, UUArt.Pill, UUColors.A(UUColors.Night, 0.88f));
            UUUI.Place(c.rectTransform, new Vector2(1, 1), pos, new Vector2(224, 84));
            var b = UUUI.Img(c.transform, "Cerceve", UUArt.PillBorder, UUColors.A(UUColors.Gold, 0.9f));
            UUUI.Stretch(b.rectTransform);
            var i = UUUI.Icon(c.transform, icon, new Vector2(70, 70), Color.white);
            UUUI.Place(i.rectTransform, new Vector2(0, 0.5f), new Vector2(40, 0), new Vector2(70, 70));
            label = UUUI.Txt(c.transform, "0", 40, UUColors.Cream, true);
            UUUI.Stretch(label.rectTransform, 76, 2, 14, 0);
            return c.rectTransform;
        }

        // rihtim dugmesi: ikon ustte, adi altinda (rihtimin icinde)
        Button RailButton(Transform dock, string name, string icon, float x, float d, System.Action a, out Text label)
        {
            var b = UUUI.RoundButton(dock, name, icon, d, UUColors.Cream, UUColors.Ink, a);
            UUUI.Place((RectTransform)b.transform, new Vector2(0.5f, 0.5f), new Vector2(x, 22), new Vector2(d, d));
            label = UUUI.Txt(b.transform, "", 22, UUColors.Cream, true);
            UUUI.Place(label.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -22), new Vector2(170, 34));
            UUUI.Fit(label, 14);
            return b;
        }

        // dukkan levhasi: Usta'nin altinda ortada, lacivert plaka (dokununca carsi yolu)
        void BuildOrderCard()
        {
            orderRt = UUUI.Rect(inner, "DukkanLevhasi");
            UUUI.Place(orderRt, new Vector2(0.5f, 0), new Vector2(0, 640), new Vector2(880, 210));
            var bg = UUUI.Img(orderRt, "Plaka", UUArt.Get("ui_plaque", 70f), Color.white, true);
            UUUI.Stretch(bg.rectTransform);
            var btn = orderRt.gameObject.AddComponent<Button>();
            btn.targetGraphic = bg;
            btn.transition = Selectable.Transition.None;
            btn.onClick.AddListener(() => { UUAudio.Tap(); StartCoroutine(UUAnim.Punch(orderRt, 0.05f)); UUApp.I.OpenMap(); });
            // dukkanin simge esyasi (krem madalyon icinde)
            var face = UUUI.Img(bg.transform, "Madalyon", UUArt.Circle, UUColors.Cream);
            UUUI.Place(face.rectTransform, new Vector2(0, 0.5f), new Vector2(112, 6), new Vector2(150, 150));
            var ring = UUUI.Img(bg.transform, "Halka", UUArt.Ring, UUColors.Gold);
            UUUI.Place(ring.rectTransform, new Vector2(0, 0.5f), new Vector2(112, 6), new Vector2(162, 162));
            custImg = UUUI.Img(face.transform, "Esya", UUArt.Px, Color.white);
            custImg.preserveAspect = true;
            UUUI.Place(custImg.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(118, 118));
            orderStep = UUUI.Txt(bg.transform, "", 24, UUColors.Gold, true, TextAnchor.MiddleLeft);
            UUUI.Place(orderStep.rectTransform, new Vector2(0, 1), new Vector2(214, -30), new Vector2(360, 32), new Vector2(0, 1));
            custName = UUUI.Txt(bg.transform, "", 44, UUColors.Cream, true, TextAnchor.MiddleLeft);
            UUUI.Place(custName.rectTransform, new Vector2(0, 1), new Vector2(214, -60), new Vector2(380, 56), new Vector2(0, 1));
            UUUI.Fit(custName, 26);
            orderTitle = UUUI.Txt(bg.transform, "", 26, UUColors.CreamDark, false, TextAnchor.MiddleLeft);
            UUUI.Place(orderTitle.rectTransform, new Vector2(0, 1), new Vector2(214, -118), new Vector2(380, 38), new Vector2(0, 1));
            UUUI.Fit(orderTitle, 18);
            var bar = UUUI.Img(bg.transform, "Cubuk", UUArt.Pill, UUColors.A(UUColors.Night, 1f));
            UUUI.Place(bar.rectTransform, new Vector2(1, 0.5f), new Vector2(-152, 6), new Vector2(246, 56));
            var fill = UUUI.Img(bar.transform, "Dolu", UUArt.Pill, UUColors.Gold);
            orderFill = fill.rectTransform;
            orderFill.anchorMin = Vector2.zero; orderFill.anchorMax = new Vector2(0.1f, 1);
            orderFill.offsetMin = new Vector2(4, 4); orderFill.offsetMax = new Vector2(-4, -4);
            orderCount = UUUI.Txt(bar.transform, "", 26, UUColors.Cream, true);
            UUUI.Stretch(orderCount.rectTransform, 0, 2, 0, 0);
            var oo = orderCount.gameObject.AddComponent<Outline>(); oo.effectColor = new Color(0.1f, 0.1f, 0.3f, 0.9f); oo.effectDistance = new Vector2(2, -2);
        }

        // ortada genis "Oyna" dugmesi (levha ile rihtim arasinda)
        void BuildWash()
        {
            washGlow = UUUI.Img(inner, "OynaIsik", UUArt.Get("fx_glow"), new Color(1f, 0.85f, 0.4f, 0.5f));
            UUUI.Place(washGlow.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 372), new Vector2(900, 420));
            var play = UUUI.Btn(inner, "Oyna", new Vector2(640, 190), UUColors.Green, () => UUApp.I.Play());
            playRt = (RectTransform)play.transform;
            UUUI.Place(playRt, new Vector2(0.5f, 0), new Vector2(0, 372), new Vector2(640, 190));
            var face = play.transform.Find("Yuz");
            var ic = UUUI.Icon(face, "play", new Vector2(96, 96), Color.white);
            UUUI.Place(ic.rectTransform, new Vector2(0, 0.5f), new Vector2(104, 8), new Vector2(96, 96));
            playText = UUUI.Txt(face, "", 72, UUColors.Cream, true, TextAnchor.MiddleLeft);
            UUUI.Place(playText.rectTransform, new Vector2(0, 0.5f), new Vector2(180, 30), new Vector2(420, 84), new Vector2(0, 0.5f));
            UUUI.Fit(playText, 40);
            var s1 = playText.gameObject.AddComponent<Shadow>();
            s1.effectColor = new Color(0, 0, 0, 0.3f); s1.effectDistance = new Vector2(0, -3);
            levelText = UUUI.Txt(face, "", 32, UUColors.A(UUColors.Cream, 0.95f), true, TextAnchor.MiddleLeft);
            UUUI.Place(levelText.rectTransform, new Vector2(0, 0.5f), new Vector2(184, -36), new Vector2(420, 44), new Vector2(0, 0.5f));
            // bolum oncesi guclendiriciler: Oyna dugmesinin iki yaninda, simetrik (20. bolumden sonra gorunur)
            preA = PreChip("Cirak", "apprentice", -430, 0);
            preS = PreChip("Bereket", "slot", 430, 1);
        }

        // ---- bolum oncesi guclendiriciler (Cirak: basta 2 ucluyu toplar; Bereket: raf 8 yuva) ----
        public const int ApprenticeLevel = 20, SlotLevel = 25, ApprenticePrice = 150, SlotPrice = 200;
        public static bool SelApprentice, SelSlot;
        class Pre { public RectTransform rt; public Image ring, badge, zemin; public Text badgeText, label; public Image icon; }
        Pre preA, preS;

        Pre PreChip(string name, string icon, float x, int kind)
        {
            var p = new Pre();
            var b = UUUI.RoundButton(inner, name, icon, 140, UUColors.Cream, UUColors.Ink, () => TogglePre(kind));
            p.rt = (RectTransform)b.transform;
            UUUI.Place(p.rt, new Vector2(0.5f, 0), new Vector2(x, 392), new Vector2(140, 140));
            p.ring = UUUI.Img(p.rt, "Secili", UUArt.Ring, UUColors.Green);
            p.ring.raycastTarget = false;
            UUUI.Stretch(p.ring.rectTransform, -12, -12, -12, -12);
            p.badgeText = UUUI.Badge(b.transform.Find("Yuz"), UUColors.Tea, UUColors.Cream, out p.badge);
            // etiket acik tas zeminde soluk kaliyordu: altina lacivert hap
            p.zemin = UUUI.Img(p.rt, "EtiketZemin", UUArt.Pill, UUColors.A(UUColors.Night, 0.88f));
            p.zemin.raycastTarget = false;
            UUUI.Place(p.zemin.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -28), new Vector2(150, 42));
            p.label = UUUI.Txt(p.rt, "", 26, UUColors.Cream, true);
            UUUI.Place(p.label.rectTransform, new Vector2(0.5f, 0), new Vector2(0, -27), new Vector2(176, 40));
            p.label.resizeTextForBestFit = true; p.label.resizeTextMinSize = 16; p.label.resizeTextMaxSize = 26;
            var sh = p.label.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0, 0, 0, 0.6f); sh.effectDistance = new Vector2(0, -2);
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
            p.badge.color = stock > 0 ? UUColors.Tea : UUColors.GoldDark;
            p.badgeText.text = stock > 0 ? stock.ToString() : "+";
            p.label.text = locked ? UULoc.F("pre.lockedShort", kind == 0 ? ApprenticeLevel : SlotLevel) : UULoc.T(kind == 0 ? "pre.apprentice" : "pre.slot");
            p.zemin.rectTransform.sizeDelta = new Vector2(Mathf.Clamp(p.label.preferredWidth + 34, 96, 206), 42);
            UUUI.Group(p.rt.gameObject).alpha = locked ? 0.55f : 1f;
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
                shadeTex.SetPixel(0, y, new Color(0.08f, 0.07f, 0.22f, a));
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
            RefreshPre(preA, 0); RefreshPre(preS, 1);
            ordLabel.text = UULoc.T("ord.btn");
            hfLabel.text = UULoc.T("hf.btn"); hfNokta.gameObject.SetActive(UUHafta.OdulVar); if (hfIkon != null) { hfIkon.sprite = UUArt.Get(UULevels.ItemName(UUHafta.Dukkan, 0)); hfIkon.preserveAspect = true; hfIkon.color = UUHafta.Acik ? Color.white : new Color(1, 1, 1, 0.45f); }
            int no = UUOrders.ReadyCount();
            ordBadge.gameObject.SetActive(no > 0);
            ordBadgeText.text = no.ToString();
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
            washGlow.color = new Color(1f, 0.85f, 0.4f, k);
            float s = 1f + 0.025f * Mathf.Sin(UUTime.T * 2.0f);
            if (!UUSave.reduceMotion) playRt.localScale = new Vector3(s, s, 1);
            float dk = UUSave.DailyDoneToday ? 0f : 0.25f + 0.2f * Mathf.Sin(UUTime.T * 2.4f);
            dailyGlow.color = new Color(1f, 0.85f, 0.4f, dk);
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
