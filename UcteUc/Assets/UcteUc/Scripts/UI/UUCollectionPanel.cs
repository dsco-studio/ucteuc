using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace UcteUc
{
    // v2.0 "Dukkanim": Pamuk'un hali dukkani tam ekran sahne. Alinan esyalar yerinde durur; acilmis ama alinmamis
    // esyalar soluk golge + fiyat rozetiyle gorunur (dokununca satin alma onayi), kilitliler gorunmez.
    public class UUCollectionPanel : UUModal
    {
        RectTransform scene;
        Image sceneBg, veil;
        Text coinText, progText;
        int room;
        readonly Image[] tabs = new Image[3];
        readonly Text[] tabTexts = new Text[3];

        public static void Show()
        {
            var m = Spawn<UUCollectionPanel>("Dukkan");
            m.Build();
        }

        void Build()
        {
            BuildBase(new Vector2(940, 1640), true);
            // sahne: kartin icini dolduran dukkan resmi (9:16), uste yerlestirilen esyalar
            var frame = UUUI.Img(cardBg.transform, "Sahne", UUArt.Round, Color.white);
            UUUI.Place(frame.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -40), new Vector2(860, 1420));
            frame.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            var bg = UUUI.Img(frame.transform, "Zemin", UUArt.Get("bg_shop"), Color.white);
            UUUI.Place(bg.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(860, 1529));
            sceneBg = bg;
            veil = UUUI.Img(frame.transform, "Ortu", UUArt.Px, new Color(0.04f, 0.12f, 0.18f, 0.62f));
            UUUI.Stretch(veil.rectTransform);
            var sc = UUUI.Rect(frame.transform, "Esyalar");
            UUUI.Place(sc, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(860, 1529));
            scene = sc;
            var br = UUUI.Img(cardBg.transform, "Cerceve", UUArt.CardBorder, UUColors.A(UUColors.Wood, 0.8f));
            UUUI.Place(br.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -40), new Vector2(866, 1426));

            var close = UUUI.RoundButton(cardBg.transform, "Kapat", "close", 92, UUColors.CreamDark, UUColors.Ink, () => Close());
            UUUI.Place((RectTransform)close.transform, new Vector2(1, 1), new Vector2(-60, -60), new Vector2(92, 92));
            var t = Title(UULoc2.T("shopd.title"), -54, 56);
            UUUI.Ribbon(cardBg.transform, t, false);

            var pill = UUUI.Img(cardBg.transform, "Jeton", UUArt.Pill, UUColors.CreamDark);
            UUUI.Place(pill.rectTransform, new Vector2(0, 1), new Vector2(150, -165), new Vector2(200, 80));
            var sg = UUUI.Icon(pill.transform, "coin", new Vector2(62, 62), Color.white);
            UUUI.Place(sg.rectTransform, new Vector2(0, 0.5f), new Vector2(40, 2), new Vector2(62, 62));
            coinText = UUUI.Txt(pill.transform, "", 38, UUColors.Ink, true);
            UUUI.Stretch(coinText.rectTransform, 70, 2, 10, 0);

            var prog = UUUI.Img(cardBg.transform, "Ilerleme", UUArt.Pill, UUColors.A(UUColors.Night, 0.85f));
            UUUI.Place(prog.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 90), new Vector2(560, 70));
            progText = UUUI.Txt(prog.transform, "", 30, UUColors.Cream, true);
            UUUI.Stretch(progText.rectTransform, 10, 2, 10, 0);
            // oda sekmeleri: Dukkan / Avlu / Nadir halilar (Usta modu)
            bool rare = UUCollection.CompletedLevels >= 480;
            int nTabs = rare ? 3 : 2;
            for (int r = 0; r < nTabs; r++)
            {
                int rr = r;
                var tb = UUUI.Img(cardBg.transform, "Sekme" + r, UUArt.Pill, UUColors.CreamDark, true);
                UUUI.Place(tb.rectTransform, new Vector2(1, 1), new Vector2(-110 - (nTabs - 1 - r) * 196, -165), new Vector2(186, 72));
                var b = tb.gameObject.AddComponent<Button>();
                b.transition = Selectable.Transition.None;
                b.onClick.AddListener(() => { UUAudio.Tap(); room = rr; Rebuild(-1); });
                tabs[r] = tb;
                tabTexts[r] = UUUI.Txt(tb.transform, UULoc2.T("shopd.tab" + r), 28, UUColors.Ink, true);
                UUUI.Stretch(tabTexts[r].rectTransform, 10, 2, 10, 0);
                UUUI.Fit(tabTexts[r], 18);
            }
            room = 0;
            if (UUCollection.RoomOwned(0) >= UUCollection.RoomCount(0) && UUCollection.CompletedLevels >= 270) room = 1;
            if (rare && UUCollection.RoomOwned(1) >= UUCollection.RoomCount(1)) room = 2;
            Rebuild(-1);
        }

        void Rebuild(int celebrate)
        {
            coinText.text = UUSave.coins.ToString();
            foreach (Transform c in scene) Destroy(c.gameObject);
            sceneBg.sprite = UUArt.Get(room == 1 ? "bg_avlu" : "bg_shop");
            veil.gameObject.SetActive(room == 2);
            for (int r = 0; r < tabs.Length; r++)
            {
                if (tabs[r] == null) continue;
                tabs[r].color = r == room ? UUColors.Green : UUColors.CreamDark;
                tabTexts[r].color = r == room ? UUColors.Cream : UUColors.Ink;
            }
            float W = scene.sizeDelta.x, H = scene.sizeDelta.y;
            UUCollection.Item next = null;
            foreach (var it in UUCollection.ByZ())
            {
                if (it.room != room) continue;
                bool owned = UUCollection.Owned(it), open = UUCollection.Unlocked(it);
                if (!owned && !open) { if (next == null || it.level < next.level) next = it; continue; }
                var spr = UUArt.Get(it.Sprite);
                float w = it.w * W, h = w * spr.rect.height / spr.rect.width;
                if (room == 2)
                {
                    // nadir hali: beyaz paspartulu cerceve + altinda ad
                    var fr = UUUI.Img(scene, "Cerceve", UUArt.CardBg, owned ? Color.white : UUColors.A(Color.white, 0.25f));
                    UUUI.Place(fr.rectTransform, new Vector2(0, 0), new Vector2(it.x * W, it.y * H - 18), new Vector2(w + 36, h + 36), new Vector2(0.5f, 0));
                    var nm = UUUI.Txt(scene, owned ? UUAlbum.Title(it.carpet) : "", 24, UUColors.Cream, true);
                    UUUI.Place(nm.rectTransform, new Vector2(0, 0), new Vector2(it.x * W, it.y * H - 40), new Vector2(w + 40, 36));
                    UUUI.Fit(nm, 16);
                }
                var img = UUUI.Img(scene, it.id, spr, owned ? Color.white : new Color(0.25f, 0.2f, 0.16f, 0.55f), !owned);
                UUUI.Place(img.rectTransform, new Vector2(0, 0), new Vector2(it.x * W, it.y * H), new Vector2(w, h), new Vector2(0.5f, 0));
                if (owned && it.id == "d_sign")
                {
                    var name = UUUI.Txt(img.transform, UULoc2.T("shopd.sign"), 40, new Color(1f, 0.92f, 0.7f), true);
                    UUUI.Place(name.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, -h * 0.08f), new Vector2(w * 0.7f, h * 0.32f));
                    UUUI.Fit(name, 20);
                    var o = name.gameObject.AddComponent<Outline>(); o.effectColor = new Color(0.25f, 0.1f, 0.03f, 0.9f); o.effectDistance = new Vector2(2, -2);
                }
                if (!owned)
                {
                    var item = it;
                    var btn = img.gameObject.AddComponent<Button>();
                    btn.transition = Selectable.Transition.None;
                    btn.onClick.AddListener(() => Buy(item));
                    bool afford = UUSave.coins >= it.price;
                    var badge = UUUI.Img(scene, "Fiyat", UUArt.Pill, afford ? UUColors.Green : UUColors.Gold, true);
                    UUUI.Place(badge.rectTransform, new Vector2(0, 0), new Vector2(it.x * W, it.y * H + h * 0.5f), new Vector2(170, 64));
                    var bb = badge.gameObject.AddComponent<Button>(); bb.onClick.AddListener(() => Buy(item));
                    var ic = UUUI.Icon(badge.transform, "coin", new Vector2(46, 46), Color.white);
                    var pt = UUUI.Txt(badge.transform, it.price.ToString(), 32, afford ? UUColors.Cream : UUColors.Ink, true, TextAnchor.MiddleLeft);
                    UUUI.CenterRow(ic, pt, 6, 150);
                    badge.gameObject.AddComponent<UUMapPulse>();
                }
                if (it.idx == celebrate) StartCoroutine(Celebrate(img.rectTransform));
            }
            int n = UUCollection.RoomOwned(room);
            progText.text = UULoc2.F("shopd.prog", n, UUCollection.RoomCount(room)) + (next != null ? "  ·  " + UULoc2.F("shopd.next", next.level) : "");
            UUUI.Fit(progText, 18);
        }

        void Buy(UUCollection.Item it)
        {
            string nm = it.DisplayName;
            UUConfirm.Show(nm, UULoc2.T(it.room == 0 ? "shopd.buyQ" : it.room == 1 ? "shopd.buyQ1" : "shopd.buyQ2"), "collection", it.price, () =>
            {
                if (!UUApp.I.Spend(it.price)) return;
                UUCollection.Own(it);
                UUAudio.Play("sfx_buy", 0.85f, 0f);
                UUHaptics.Play(UUHaptics.Kind.Success);
                UUAchievements.Check();
                Rebuild(it.idx);
            });
        }

        IEnumerator Celebrate(RectTransform item)
        {
            var glow = UUUI.Img(scene, "Isik", UUArt.Get("fx_glow"), new Color(1f, 0.8f, 0.4f, 0f));
            glow.rectTransform.anchorMin = glow.rectTransform.anchorMax = Vector2.zero;
            glow.rectTransform.anchoredPosition = item.anchoredPosition + new Vector2(0, item.sizeDelta.y * 0.5f);
            glow.rectTransform.sizeDelta = item.sizeDelta * 1.8f;
            glow.transform.SetSiblingIndex(item.GetSiblingIndex());
            yield return UUAnim.Run(0.6f, t =>
            {
                if (item == null) return;
                item.localScale = Vector3.one * Mathf.LerpUnclamped(0.6f, 1f, UUAnim.OutBack(t, 2.4f));
                if (glow) glow.color = new Color(1f, 0.8f, 0.4f, Mathf.Sin(t * Mathf.PI) * 0.85f);
            });
            if (glow) Destroy(glow.gameObject);
        }

        public override void Close(System.Action after = null)
        {
            UUApp.I.RefreshHome();
            base.Close(after);
        }
    }
}
