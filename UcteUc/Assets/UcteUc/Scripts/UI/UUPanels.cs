using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace UcteUc
{
    // Tum modal pencereler icin ortak taban: karartma + kart + acilis/kapanis animasyonu
    public abstract class UUModal : MonoBehaviour
    {
        protected RectTransform card;
        protected Image cardBg;
        protected CanvasGroup group;
        bool closing;

        // geri tusuyla kapatilabilir mi (arka plana dokununca kapanan pencereler)
        public bool BackClosable { get; private set; }
        // arka plana dokununca kapanmayan kartlarda Android geri tusu: kart kapanir, bu is yapilir (cogunda ana sayfa ya da devam); null = geri tusu ise yaramaz
        public Action Geri;

        protected void BuildBase(Vector2 size, bool dimClose)
        {
            BackClosable = dimClose;
            var rt = (RectTransform)transform;
            UUUI.Stretch(rt);
            UUUI.Dim(rt, 0.72f, dimClose ? (Action)(() => Close()) : () => { });
            cardBg = UUUI.Panel(rt, "Kart", size);
            card = (RectTransform)cardBg.transform.parent;
            UUUI.Place(card, new Vector2(0.5f, 0.5f), new Vector2(0, 20), size);
            // 2.0: pencere dev bir karo (fildisi + bambu), ustunde dukkan tentesi; kapatilabilir pencerelerde sag ustte kirmizi carpi
            var tente = UUUI.Img(cardBg.transform, "Tente", UUArt.Get("ui_tente"), Color.white);
            UUUI.Place(tente.rectTransform, new Vector2(0.5f, 1), new Vector2(0, 32), new Vector2(size.x + 62, 164));
            tente.transform.SetAsFirstSibling();
            if (dimClose)
            {
                var x = UUUI.RoundButton(card, "Kapat", "close", 84, UUColors.Cream, UUColors.Ink, () => Close());
                UUUI.Place((RectTransform)x.transform, new Vector2(1, 1), new Vector2(-18, -18), new Vector2(84, 84));
            }
            // kisa ekranda (16:9 telefon, tablet) uzun pencerenin tentesi ust kenardan tasmasin: gerekirse biraz kuculur, sonra asagi kayar
            float H = UUApp.I.ModalRoot.rect.height, tepe = UUKenar.Ust * H + 12, dip = UUKenar.Alt * H + 16, k = Mathf.Min(1, (H - tepe - dip) / (size.y + 114));
            if (H > 600) { card.localScale = Vector3.one * k; card.anchoredPosition = new Vector2(0, Mathf.Min(20, H / 2 - tepe - (size.y / 2 + 114) * k)); }
            group = UUUI.Group(gameObject);
            UUApp.I.Board.InputLocked = true;
            UUApp.Wake();
            StartCoroutine(UUUI.ShowModal(card, group));
        }

        // tam ekran pencere (cerceve yok): cardBg ekrani kaplayan zemindir
        protected void BuildFull(Color bg)
        {
            BackClosable = true;
            var rt = (RectTransform)transform;
            UUUI.Stretch(rt);
            card = UUUI.Rect(rt, "Tam");
            UUUI.Stretch(card);
            cardBg = UUUI.Img(card, "Zemin", UUArt.Px, bg, true);
            UUUI.Stretch(cardBg.rectTransform);
            group = UUUI.Group(gameObject);
            UUApp.I.Board.InputLocked = true;
            UUApp.Wake();
            StartCoroutine(UUUI.ShowModal(card, group));
        }

        protected Text Title(string s, float y, int size = 58)
        {
            var t = UUUI.Txt(cardBg.transform, s, size, UUColors.Ink, true);
            UUUI.Place(t.rectTransform, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(card.sizeDelta.x - 80, 80));
            t.resizeTextForBestFit = true; t.resizeTextMinSize = Mathf.Min(30, size); t.resizeTextMaxSize = size;   // uzun dillerde kutuya sigar
            t.verticalOverflow = VerticalWrapMode.Truncate;
            return t;
        }

        protected Text Body(string s, float y, float h, int size = 36)
        {
            var t = UUUI.Txt(cardBg.transform, s, size, UUColors.InkSoft);
            UUUI.Place(t.rectTransform, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(card.sizeDelta.x - 110, h), new Vector2(0.5f, 1));
            return t;
        }

        protected Button MainButton(string label, Color c, Color tc, float y, float w, Action a)
        {
            var b = UUUI.Btn(cardBg.transform, "Buton", new Vector2(w, 128), c, a);
            if (y < 100) y += 14;   // alt cerceveye binmesin
            UUUI.Place((RectTransform)b.transform, new Vector2(0.5f, 0), new Vector2(0, y), new Vector2(w, 128));
            UUUI.Label(b, label, 44, tc);
            return b;
        }

        public virtual void Close(Action after = null)
        {
            if (closing) return;
            closing = true;
            StartCoroutine(UUUI.HideModal(card, group, () =>
            {
                if (UUApp.I.ModalCount() <= 1) UUApp.I.Board.InputLocked = UUApp.I.HomeOpen;
                Destroy(gameObject);
                after?.Invoke();
            }));
        }

        protected static T Spawn<T>(string name) where T : UUModal
        {
            var rt = UUUI.Rect(UUApp.I.ModalRoot, name);
            return rt.gameObject.AddComponent<T>();
        }
    }

    // Seker harcama onayi
    public class UUConfirm : UUModal
    {
        // onAd verilirse "Reklam izle, ucretsiz al" secenegi de cikar (v1.3)
        public static void Show(string title, string body, string icon, int price, Action onBuy, Action onAd = null)
        {
            var m = Spawn<UUConfirm>("Onay");
            bool hasBody = !string.IsNullOrEmpty(body);
            bool afford = UUSave.coins >= price;
            float extra = onAd != null ? 150 : 0;
            m.BuildBase(new Vector2(820, (hasBody ? 700 : 620) + (afford ? 0 : 60) + extra), true);
            var circle = UUUI.Img(m.cardBg.transform, "IkonZemin", UUArt.Circle, UUColors.CreamDark);
            UUUI.Place(circle.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -130), new Vector2(170, 170));
            var ic = UUUI.Icon(circle.transform, icon, new Vector2(96, 96), UUColors.Ink);
            ic.rectTransform.anchoredPosition = Vector2.zero;
            m.Title(title, -270);
            if (hasBody) m.Body(body, -320, 90, 32);

            var buy = m.MainButton("", afford ? UUColors.Green : UUColors.CreamDark, UUColors.Cream, 190 + extra, 560, () =>
            {
                if (UUSave.coins < price) { UUToast.Show(UULoc.T("buy.short")); UUAudio.Error(); return; }
                m.Close(onBuy);
            });
            var face = buy.transform.Find("Yuz");
            var sg = UUUI.Icon(face, "coin", new Vector2(70, 70), Color.white);
            UUUI.Place(sg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-70, 2), new Vector2(70, 70));
            var pt = UUUI.Txt(face, price.ToString(), 50, afford ? UUColors.Cream : UUColors.InkSoft, true, TextAnchor.MiddleLeft);
            UUUI.Place(pt.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(60, 2), new Vector2(160, 80));

            if (onAd != null)
            {
                var ad = m.MainButton("", UUColors.Gold, UUColors.Ink, 190, 560, () => m.Close(onAd));
                AdLabel(ad.transform.Find("Yuz"), UULoc.T("ad.free"));
            }

            var cancel = UUUI.Btn(m.cardBg.transform, "Vazgec", new Vector2(360, 80), new Color(0, 0, 0, 0), () => m.Close(), null, false);
            UUUI.Place((RectTransform)cancel.transform, new Vector2(0.5f, 0), new Vector2(0, 80), new Vector2(360, 80));
            UUUI.Label(cancel, UULoc.T("buy.cancel"), 36, UUColors.InkSoft, false);
            if (!afford)
            {
                var s = UUUI.Txt(m.cardBg.transform, UULoc.T("buy.short"), 32, UUColors.TeaDark, true);
                UUUI.Place(s.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 290 + extra), new Vector2(700, 50));
            }
        }

        // video simgesi + yazi (odullu reklam butonlari)
        public static void AdLabel(Transform face, string text, int size = 40)
        {
            // reklam: klaket ikonu (yazi yerine gorsel) + kisa yazi
            var vi = UUUI.Icon(face, "adfilm", new Vector2(78, 78), Color.white);
            UUUI.Place(vi.rectTransform, new Vector2(0, 0.5f), new Vector2(66, 6), new Vector2(78, 78));
            var t = UUUI.Txt(face, text, size, UUColors.Ink, true, TextAnchor.MiddleLeft);
            UUUI.Stretch(t.rectTransform, 118, 12, 20, 0);
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 22; t.resizeTextMaxSize = size; t.verticalOverflow = VerticalWrapMode.Truncate;
        }
    }

    // Bolum sonu
    public class UUWin : UUModal
    {
        protected Text rewardText;
        protected RectTransform rewardIcon;

        public static void Show(int level, bool hard, int baseReward, int bonus, int streak, int stars, Action onNext, Action geri = null)
        {
            var m = Spawn<UUWin>("Kazandin"); m.Geri = geri;
            m.Build(level, hard, baseReward, bonus, streak, stars, onNext);
        }

        void Build(int level, bool hard, int baseReward, int bonus, int streak, int stars, Action onNext)
        {
            // Ucte Uc'e ozgu kazanma karti (21 Ara 2026): ustte serit, altinda isinli yildizlar, Hayri Usta'nin sozu, odul, dugme
            BuildBase(new Vector2(860, 1320), false);
            var title = Title(UULoc.T(hard ? "win.hard" : "win.title"), -96, 64);
            UUUI.Ribbon(cardBg.transform, title, !hard);
            var sub = Body(UULevels.Title(null, level), -206, 50, 36);
            sub.alignment = TextAnchor.MiddleCenter;
            var rays = UUUI.Img(cardBg.transform, "Isinlar", UUArt.Get("fx_rays"), new Color(1f, 0.82f, 0.35f, 0.6f));
            UUUI.Place(rays.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -360), new Vector2(620, 620));
            rays.transform.SetAsFirstSibling();
            if (!UUSave.reduceMotion) rays.gameObject.AddComponent<UUSpin>();
            StarRow(-360, stars);
            RewardRow(-760, -872);

            UUUsta.Mood mood; string say;
            if (hard) { mood = UUUsta.Mood.Proud; say = "usta.hard"; }
            else if (stars >= 3) { mood = UUUsta.Mood.Proud; say = "usta.win2"; }
            else
            {
                int r = UnityEngine.Random.Range(0, 3);
                mood = r == 1 ? UUUsta.Mood.Wink : UUUsta.Mood.Smile;
                say = r == 0 ? "usta.win1" : r == 1 ? "usta.win3" : "usta.win4";
            }
            UstaSays(-590, mood, UULoc.T(say));

            float y = -1010;
            if (bonus > 0)
            {
                var b = Body(UULoc2.F("win.water", bonus), y, 44, 30);
                b.alignment = TextAnchor.MiddleCenter;
                b.color = UUColors.GreenDark;
                y -= 44;
            }
            if (streak >= 3)
            {
                var s = Body(UULoc.F("win.streak", streak), y, 44, 28);
                s.alignment = TextAnchor.MiddleCenter;
            }

            Button next = null;
            next = MainButton(UULoc.T("win.next"), UUColors.Green, UUColors.Cream, 90, 600, () =>
            {
                next.interactable = false;
                StartCoroutine(FlyCoins(() => Close(onNext)));
            });
            StartCoroutine(CountUp(baseReward + bonus));
            AdDouble(-872, baseReward + bonus);
        }

        // damga: buyukten kucuge carparak oturur
        IEnumerator StampIn(RectTransform st)
        {
            st.localScale = Vector3.zero;
            yield return UUTime.Wait(0.55f);
            UUAudio.Play("sfx_found", 0.8f);
            UUHaptics.Play(UUHaptics.Kind.Light);
            yield return UUAnim.Run(0.3f, t =>
            {
                float s = t < 0.6f ? Mathf.Lerp(2.2f, 0.92f, t / 0.6f) : Mathf.Lerp(0.92f, 1f, (t - 0.6f) / 0.4f);
                st.localScale = Vector3.one * s;
            });
            st.localScale = Vector3.one;
        }

        // v1.3: odul satirinin saginda "2× (reklam)" butonu: izlenirse ayni odul bir kez daha eklenir
        protected void AdDouble(float rowY, int amount)
        {
            if (amount <= 0 || !UUAds.RewardedReady) return;
            var row = cardBg.transform.Find("OdulSatiri") as RectTransform;
            if (row != null) row.anchoredPosition = new Vector2(-110, rowY);
            Button b = null;
            b = UUUI.Btn(cardBg.transform, "ReklamIkiKat", new Vector2(220, 110), UUColors.Gold, () =>
            {
                b.interactable = false;
                UUAds.ShowRewarded(ok =>
                {
                    if (!ok) { b.interactable = true; return; }
                    UUSave.coins += amount;
                    UUSave.Save();
                    OrtalaOdul(amount * 2);
                    rewardText.text = "+" + (amount * 2);
                    StartCoroutine(UUAnim.Punch(rewardText.transform.parent, 0.18f, 0.35f));
                    UUAudio.Play("sfx_buy", 0.8f);
                    b.gameObject.SetActive(false);
                    if (row != null) row.anchoredPosition = new Vector2(0, rowY);
                }, "double_win");
            });
            UUUI.Place((RectTransform)b.transform, new Vector2(0.5f, 1), new Vector2(200, rowY), new Vector2(220, 110));
            UUConfirm.AdLabel(b.transform.Find("Yuz"), "2×", 46);
        }

        // Caycı Usta portresi + konusma balonu (tek satir)
        protected void UstaSays(float y, UUUsta.Mood mood, string text)
        {
            var row = UUUI.Rect(cardBg.transform, "UstaSatiri");
            UUUI.Place(row, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(720, 124));
            // konusma balonu: ince ceviz cerceveli parsomen + Ustaya bakan kuyruk
            var tail = UUUI.Img(row, "Kuyruk", UUArt.Px, UUColors.Hex("8A5426"));
            UUUI.Place(tail.rectTransform, new Vector2(0, 0.5f), new Vector2(140, -6), new Vector2(30, 30));
            tail.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            var bub = UUUI.Img(row, "Balon", UUArt.Get("ui_balon", 70f), Color.white);
            bub.pixelsPerUnitMultiplier = 2.4f;
            UUUI.Place(bub.rectTransform, new Vector2(0, 0.5f), new Vector2(140, 0), new Vector2(580, 118), new Vector2(0, 0.5f));
            var tailIn = UUUI.Img(row, "KuyrukIc", UUArt.Px, new Color(1f, 0.965f, 0.89f, 1f));
            UUUI.Place(tailIn.rectTransform, new Vector2(0, 0.5f), new Vector2(144, -6), new Vector2(20, 20));
            tailIn.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            var t = UUUI.Txt(bub.transform, text, 32, UUColors.Ink, true, TextAnchor.MiddleCenter);
            UUUI.Stretch(t.rectTransform, 28, 12, 24, 10);
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 22; t.resizeTextMaxSize = 32; t.verticalOverflow = VerticalWrapMode.Truncate;
            t.lineSpacing = 0.92f;
            var p = UUUsta.Portrait(row, mood, 124);
            UUUI.Place(p, new Vector2(0, 0.5f), new Vector2(62, 0), new Vector2(124, 124));
            if (!UUSave.reduceMotion) StartCoroutine(UUAnim.Pop(p, 0.45f, 0.5f));
        }

        // uc yildiz: ortadaki buyuk ve yukarida; kazanilanlar sirayla parlayarak dolar
        void StarRow(float y, int stars)
        {
            var row = UUUI.Rect(cardBg.transform, "Yildizlar");
            UUUI.Place(row, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(520, 160));
            for (int i = 0; i < 3; i++)
            {
                float sz = i == 1 ? 150 : 118;
                var pos = new Vector2((i - 1) * 150, i == 1 ? 14 : -6);
                var empty = UUUI.Icon(row, "star", new Vector2(sz, sz), UUColors.A(UUColors.InkSoft, 0.18f));
                UUUI.Place(empty.rectTransform, new Vector2(0.5f, 0.5f), pos, new Vector2(sz, sz));
                empty.transform.localRotation = Quaternion.Euler(0, 0, (i - 1) * -10f);
                if (i < stars) StartCoroutine(FillStar(row, pos, sz, (i - 1) * -10f, 0.45f + i * 0.28f, i));
            }
        }

        IEnumerator FillStar(RectTransform row, Vector2 pos, float sz, float rot, float delay, int i)
        {
            var glow = UUUI.Img(row, "Isik", UUArt.Get("fx_glow"), new Color(1f, 0.8f, 0.35f, 0f));
            UUUI.Place(glow.rectTransform, new Vector2(0.5f, 0.5f), pos, new Vector2(sz * 2.4f, sz * 2.4f));
            var sh = UUUI.Icon(row, "star", new Vector2(sz, sz), UUColors.A(UUColors.GoldDark, 0.9f));
            UUUI.Place(sh.rectTransform, new Vector2(0.5f, 0.5f), pos + new Vector2(0, -6), new Vector2(sz, sz));
            var st = UUUI.Icon(row, "star", new Vector2(sz, sz), UUColors.Gold);
            UUUI.Place(st.rectTransform, new Vector2(0.5f, 0.5f), pos, new Vector2(sz, sz));
            var hi = UUUI.Icon(st.transform, "star", new Vector2(sz * 0.55f, sz * 0.55f), new Color(1f, 0.93f, 0.7f, 0.85f));
            hi.rectTransform.anchoredPosition = new Vector2(-sz * 0.04f, sz * 0.05f);
            sh.transform.localRotation = st.transform.localRotation = Quaternion.Euler(0, 0, rot);
            sh.transform.localScale = st.transform.localScale = Vector3.zero;
            yield return UUTime.Wait(delay);
            UUAudio.Play("sfx_star", 0.8f, 0f, 1f + 0.12f * i);
            UUHaptics.Play(UUHaptics.Kind.Light);
            yield return UUAnim.Run(0.42f, t =>
            {
                float s = Mathf.LerpUnclamped(1.7f, 1f, UUAnim.OutBack(t, 2.2f));
                if (t < 0.15f) s = Mathf.Lerp(0f, 1.7f, t / 0.15f);
                st.transform.localScale = sh.transform.localScale = Vector3.one * s;
                glow.color = new Color(1f, 0.8f, 0.35f, Mathf.Sin(t * Mathf.PI) * 0.9f);
            });
            st.transform.localScale = sh.transform.localScale = Vector3.one;
            Destroy(glow.gameObject);
        }

        // ust: koyu daire, altin halka, icinde gorsel (karttan tasar)
        protected Image Badge(Color bg, Sprite icon, float iconSize, Color? iconColor = null)
        {
            // arkada yavasca donen altin isinlar (kutlama hissi)
            var rays = UUUI.Img(cardBg.transform, "Isinlar", UUArt.Get("fx_rays"), new Color(1f, 0.85f, 0.45f, 0.55f));
            UUUI.Place(rays.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -110), new Vector2(640, 640));
            if (!UUSave.reduceMotion) rays.gameObject.AddComponent<UUSpin>();
            var badge = UUUI.Img(cardBg.transform, "Rozet", UUArt.Circle, bg);
            UUUI.Place(badge.rectTransform, new Vector2(0.5f, 1), new Vector2(0, 10), new Vector2(240, 240));
            UUUI.GoldRing(badge.transform);
            {
                var cup = UUUI.Img(badge.transform, "Gorsel", icon, iconColor ?? Color.white);
                cup.preserveAspect = true;
                UUUI.Place(cup.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 8), new Vector2(iconSize, iconSize));
            }
            StartCoroutine(UUAnim.Pop(badge.transform, 0.5f, 0.3f));
            return badge;
        }

        protected void RewardRow(float labelY, float rowY)
        {
            var lbl = Body(UULoc.T("win.reward"), labelY, 46, 32);
            lbl.alignment = TextAnchor.MiddleCenter;
            var row = UUUI.Img(cardBg.transform, "OdulSatiri", UUArt.BlokYuz, UUColors.Hex("12958B"), true); row.pixelsPerUnitMultiplier = 1.6f;
            UUUI.Place(row.rectTransform, new Vector2(0.5f, 1), new Vector2(0, rowY), new Vector2(400, 136));
            var sg = UUUI.Icon(row.transform, "coin", new Vector2(96, 96), Color.white);
            UUUI.Place(sg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-92, 4), new Vector2(96, 96));
            rewardIcon = sg.rectTransform;
            rewardText = UUUI.Txt(row.transform, "+0", 60, UUColors.Cream, true, TextAnchor.MiddleLeft);
            UUUI.Place(rewardText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(56, 4), new Vector2(200, 90));
            var rto = rewardText.gameObject.AddComponent<Shadow>();
            rto.effectColor = new Color(0, 0, 0, 0.55f); rto.effectDistance = new Vector2(0, -3);
        }

        // para + sayi birlikte kutunun ortasinda durur (sayi kac haneli olursa olsun)
        protected void OrtalaOdul(int total)
        {
            if (rewardText == null || rewardIcon == null) return;
            var rt = rewardText.rectTransform; string eski = rewardText.text;
            rewardText.text = "+" + total; float w = Mathf.Min(rewardText.preferredWidth, rt.sizeDelta.x), ik = rewardIcon.sizeDelta.x, sol = -(ik + w) * 0.5f; rewardText.text = eski;
            rewardIcon.anchoredPosition = new Vector2(sol + ik * 0.5f, rewardIcon.anchoredPosition.y);
            rt.anchoredPosition = new Vector2(sol + ik + rt.sizeDelta.x * 0.5f, rt.anchoredPosition.y);
        }

        protected IEnumerator CountUp(int total)
        {
            OrtalaOdul(total);
            yield return UUTime.Wait(0.35f);
            int last = 0;
            yield return UUAnim.Run(0.6f, t =>
            {
                int v = Mathf.RoundToInt(total * UUAnim.OutCubic(t));
                if (v != last && v % 3 == 0) UUAudio.Coin();
                last = v;
                rewardText.text = "+" + v;
            });
            StartCoroutine(UUAnim.Punch(rewardText.transform.parent, 0.12f, 0.3f));
        }

        // seker ikonlari sayaca ucar
        protected IEnumerator FlyCoins(Action done)
        {
            var target = UUApp.I.Hud.CoinTarget;
            int n = 8;
            for (int i = 0; i < n; i++)
            {
                var c = UUUI.Icon(UUApp.I.ModalRoot, "coin", new Vector2(80, 80), Color.white);
                c.transform.position = rewardIcon.position;
                UUApp.I.StartCoroutine(Fly(c.rectTransform, target, i == n - 1));
                yield return UUTime.Wait(0.04f);
            }
            UUApp.I.Hud.AnimateCoinsTo(UUSave.coins, 0.4f);
            yield return UUTime.Wait(0.25f);
            done?.Invoke();
        }

        static IEnumerator Fly(RectTransform c, RectTransform target, bool last)
        {
            Vector3 a = c.position;
            Vector3 mid = Vector3.Lerp(a, target.position, 0.5f) + new Vector3(UnityEngine.Random.Range(-220f, 220f), UnityEngine.Random.Range(60f, 220f), 0) * (Screen.height / 1920f);
            yield return UUAnim.Run(0.55f, t =>
            {
                float e = UUAnim.InCubic(t) * 0.6f + t * 0.4f;
                Vector3 p1 = Vector3.Lerp(a, mid, e);
                Vector3 p2 = Vector3.Lerp(mid, target.position, e);
                c.position = Vector3.Lerp(p1, p2, e);
                c.localScale = Vector3.one * Mathf.Lerp(1.1f, 0.6f, t);
            });
            Destroy(c.gameObject);
            UUApp.I.Hud.PunchCoins();
        }
    }

    // 50 / 100 / 150. bolum kutlamasi: hediye seker + konfeti; 150'de Usta modu duyurusu
    public class UUMilestone : UUWin
    {
        public static void Show(int n, Action onDone)
        {
            var m = Spawn<UUMilestone>("KilometreTasi"); m.Geri = onDone;
            m.Build(n, onDone);
        }

        void Build(int n, Action onDone)
        {
            int reward = UUApp.MileReward(n);
            UUSave.coins += reward;
            UUSave.milestones |= UUApp.MileBit(n);
            UUSave.Save();
            BuildBase(new Vector2(860, n >= 150 ? 980 : 900), false);
            Badge(UUColors.TeaDark, UUArt.Icon("trophy"), 130, UUColors.Gold);
            var title = Title(UULoc2.T("mile.t" + n), -178, 60);
            UUUI.Ribbon(cardBg.transform, title);
            Body(UULoc2.T("mile.b" + n), -270, n >= 150 ? 180 : 110, 32).alignment = TextAnchor.UpperCenter;
            float y0 = n >= 150 ? -460 : -390;
            var row = UUUI.Img(cardBg.transform, "OdulSatiri", UUArt.Pill, UUColors.CreamDark);
            UUUI.Place(row.rectTransform, new Vector2(0.5f, 1), new Vector2(0, y0 - 60), new Vector2(360, 120));
            var sg = UUUI.Icon(row.transform, "coin", new Vector2(96, 96), Color.white);
            UUUI.Place(sg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-82, 2), new Vector2(96, 96));
            rewardIcon = sg.rectTransform;
            rewardText = UUUI.Txt(row.transform, "+0", 60, UUColors.Ink, true, TextAnchor.MiddleLeft);
            UUUI.Place(rewardText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(64, 2), new Vector2(190, 90));
            StartCoroutine(CountUp(reward));
            UUAudio.Win();
            UUHaptics.Play(UUHaptics.Kind.Success);
            var b = UUApp.I.Board;
            UUFx.I.Confetti(new Vector3(0, b.ViewTop - b.ViewH * 0.95f, 0), b.ViewW, 140);
            Button btn = null;
            btn = MainButton(UULoc.T("mile.take"), UUColors.Green, UUColors.Cream, 90, 560, () =>
            {
                btn.interactable = false;
                StartCoroutine(FlyCoins(() => Close(onDone)));
            });
        }
    }

    // Gunun cayi: seri gostergesi (7 bardak). Dolu olanlar cay kirmizisi, 7. gun altin.
    public static class UUStreakRow
    {
        public const int Slots = 7;

        // returns: son dolan yuva (yoksa null)
        public static RectTransform Build(Transform parent, float y, int streak)
        {
            var row = UUUI.Rect(parent, "Seri");
            UUUI.Place(row, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(Slots * 100, 96));
            int filled = streak <= 0 ? 0 : ((streak - 1) % Slots) + 1;
            RectTransform last = null;
            for (int i = 0; i < Slots; i++)
            {
                bool on = i < filled;
                bool gold = i == Slots - 1;
                var c = UUUI.Img(row, "Gun" + (i + 1), UUArt.Circle, on ? (gold ? UUColors.Gold : UUColors.Tea) : UUColors.CreamDark);
                UUUI.Place(c.rectTransform, new Vector2(0.5f, 0.5f), new Vector2((i - (Slots - 1) * 0.5f) * 100, 0), new Vector2(84, 84));
                var ic = UUUI.Icon(c.transform, "flame", new Vector2(56, 56), on ? UUColors.Cream : UUColors.A(UUColors.InkSoft, 0.35f));
                ic.rectTransform.anchoredPosition = new Vector2(0, 2);
                if (on && gold) UUUI.Img(c.transform, "Halka", UUArt.Ring, UUColors.GoldDark).rectTransform.sizeDelta = new Vector2(84, 84);
                if (on) last = c.rectTransform;
            }
            return last;
        }

        // son kazanilan gunu vurgula: buyuyerek gelir, arkasinda altin isik
        public static IEnumerator Celebrate(RectTransform slot, float delay)
        {
            if (slot == null) yield break;
            slot.localScale = Vector3.zero;
            var glow = UUUI.Img(slot.parent, "Isik", UUArt.Get("fx_glow"), new Color(1f, 0.8f, 0.4f, 0f));
            glow.rectTransform.anchoredPosition = slot.anchoredPosition;
            glow.rectTransform.sizeDelta = new Vector2(220, 220);
            glow.transform.SetSiblingIndex(slot.GetSiblingIndex());
            yield return UUTime.Wait(delay);
            UUAudio.Play("sfx_star", 0.7f, 0f, 1.2f);
            UUHaptics.Play(UUHaptics.Kind.Light);
            yield return UUAnim.Run(0.45f, t =>
            {
                if (slot == null) return;
                slot.localScale = Vector3.one * UUAnim.OutBack(t, 2.4f);
                if (glow) glow.color = new Color(1f, 0.8f, 0.4f, Mathf.Sin(t * Mathf.PI) * 0.9f);
            });
            if (glow) UnityEngine.Object.Destroy(glow.gameObject);
        }
    }

    // Ana sayfadan acilan "Gunun Cayi" karti: seri, odul, Demle (ya da yeni caya kalan sure)
    public class UUDailyCard : UUModal
    {
        Text countdown;

        public static void Show()
        {
            var m = Spawn<UUDailyCard>("GununCayi");
            m.Build();
        }

        void Build()
        {
            BuildBase(new Vector2(860, 960), true);
            // v1.2: Caycı Usta gunun cayini sunar
            var usta = UUUsta.Portrait(cardBg.transform, UUSave.DailyDoneToday ? UUUsta.Mood.Smile : UUUsta.Mood.Talk, 240);
            UUUI.Place(usta, new Vector2(0.5f, 1), new Vector2(0, 10), new Vector2(240, 240));
            StartCoroutine(UUAnim.Pop(usta, 0.5f, 0.3f));


            Title(UULoc.T("daily.title"), -170, 62);
            Body(UULoc.Date(DateTime.Now), -222, 50, 34).alignment = TextAnchor.MiddleCenter;
            var say = Body("\u201C" + UULoc.T(UUSave.DailyDoneToday ? "usta.dailyDone" : "usta.daily") + "\u201D", -290, 110, 32);
            say.alignment = TextAnchor.UpperCenter;

            int streak = UUSave.DailyStreakNow;
            UUStreakRow.Build(cardBg.transform, -470, streak);
            string st = streak > 0 ? UULoc.F("daily.streak", streak) : UULoc.T("daily.streak0");
            if (UUSave.dailyBest > 1) st += "   ·   " + UULoc.F("daily.best", UUSave.dailyBest);
            var stt = Body(st, -540, 50, 32);
            stt.alignment = TextAnchor.MiddleCenter;
            stt.color = UUColors.Ink;

            // odul: 25 + seri bonusu (yarin/bugun kazanilacak)
            bool done = UUSave.DailyDoneToday;
            int bonus = UUApp.DailyBonus(streak + 1);          // bir sonraki demlemenin bonusu
            var row = UUUI.Img(cardBg.transform, "Odul", UUArt.Pill, UUColors.CreamDark);
            UUUI.Place(row.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -650), new Vector2(540, 104));
            var lbl = UUUI.Txt(row.transform, UULoc.T("daily.reward"), 32, UUColors.InkSoft, true);
            var sg = UUUI.Icon(row.transform, "coin", new Vector2(76, 76), Color.white);
            var val = UUUI.Txt(row.transform, UUApp.DailyBase + (bonus > 0 ? "  +" + bonus : ""), 46, UUColors.Ink, true);
            // "Odul  [seker] 25 +5" tek grup halinde ortada
            UUUI.CenterRow(sg, val, 10);
            lbl.horizontalOverflow = HorizontalWrapMode.Overflow;
            float lw = Mathf.Min(lbl.preferredWidth, 170);
            if (lbl.preferredWidth > 170) lbl.fontSize = Mathf.FloorToInt(lbl.fontSize * 170f / lbl.preferredWidth);
            float shift = (lw + 18) / 2f;
            sg.rectTransform.anchoredPosition += new Vector2(shift, 0);
            val.rectTransform.anchoredPosition += new Vector2(shift, 0);
            UUUI.Place(lbl.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(sg.rectTransform.anchoredPosition.x - 38 - 18 - lw / 2f, 2), new Vector2(lw + 6, 60));

            if (!done)
            {
                MainButton(UULoc.T("daily.play"), UUColors.Green, UUColors.Cream, 90, 560, () => Close(() => UUGecis.Yap(() => UUApp.I.PlayDaily())));
            }
            else
            {
                var b = MainButton("", UUColors.CreamDark, UUColors.InkSoft, 90, 600, () => UUAudio.Error());
                var face = b.transform.Find("Yuz");
                var ck = UUUI.Icon(face, "check", new Vector2(56, 56), UUColors.GreenDark);
                UUUI.Place(ck.rectTransform, new Vector2(0, 0.5f), new Vector2(70, 6), new Vector2(56, 56));
                countdown = UUUI.Txt(face, "", 40, UUColors.Ink, true);
                UUUI.Stretch(countdown.rectTransform, 90, 12, 24, 0);
                UpdateCountdown();
            }
        }

        float tick;
        void Update()
        {
            if (countdown == null) return;
            tick -= UUTime.Dt;
            if (tick <= 0f) { tick = 0.5f; UpdateCountdown(); }
        }

        void UpdateCountdown()
        {
            var left = DateTime.Now.Date.AddDays(1) - DateTime.Now;
            if (left.TotalSeconds < 0) left = TimeSpan.Zero;
            countdown.text = UULoc.F("daily.next", string.Format("{0:00}:{1:00}:{2:00}", (int)left.TotalHours, left.Minutes, left.Seconds));
        }
    }

    // Gunun cayi kazanma penceresi
    public class UUDailyWin : UUWin
    {
        public static void Show(int baseReward, int bonus, int streak, Action onNext)
        {
            var m = Spawn<UUDailyWin>("GununCayiKazandin"); m.Geri = onNext;
            m.Build(baseReward, bonus, streak, onNext);
        }

        void Build(int baseReward, int bonus, int streak, Action onNext)
        {
            BuildBase(new Vector2(860, 940), false);
            var usta = UUUsta.Portrait(cardBg.transform, UUUsta.Mood.Proud, 240);
            UUUI.Place(usta, new Vector2(0.5f, 1), new Vector2(0, 10), new Vector2(240, 240));
            StartCoroutine(UUAnim.Pop(usta, 0.5f, 0.3f));
            var title = Title(UULoc.T("daily.win"), -170, 58);
            title.color = UUColors.TeaDark;
            Body(UULoc.Date(DateTime.Now), -222, 50, 34).alignment = TextAnchor.MiddleCenter;

            RewardRow(-310, -420);
            if (bonus > 0)
            {
                var b = Body(UULoc.F("daily.bonus", bonus), -500, 46, 32);
                b.alignment = TextAnchor.MiddleCenter;
                b.color = UUColors.GreenDark;
            }
            var last = UUStreakRow.Build(cardBg.transform, -620, streak);
            var stt = Body(UULoc.F("daily.streak", streak), -690, 50, 34);
            stt.alignment = TextAnchor.MiddleCenter;
            stt.color = UUColors.Ink;
            StartCoroutine(UUStreakRow.Celebrate(last, 1.1f));

            Button next = null;
            next = MainButton(UULoc.T("win.continue"), UUColors.Green, UUColors.Cream, 90, 450, () =>
            {
                next.interactable = false;
                StartCoroutine(FlyCoins(() => Close(onNext)));
            });
            ((RectTransform)next.transform).anchoredPosition = new Vector2(-135, 90);   // iki dugme birlikte ortali

            // v1.2: Gunun Cayi sonucunu paylas (ekran goruntusu + kisa metin)
            var bd = UUApp.I.Board;
            int stars = UULevels.StarsFor(bd.WaterFrac, false);
            string text = UUShare.DailyText(stars, bd.Strokes, streak);
            var share = UUUI.Btn(cardBg.transform, "Paylas", new Vector2(240, 128), UUColors.CreamDark, null);
            UUUI.Place((RectTransform)share.transform, new Vector2(0.5f, 0), new Vector2(240, 90), new Vector2(240, 128));
            var sf = share.transform.Find("Yuz");
            var sic = UUUI.Icon(sf, "share", new Vector2(54, 54), UUColors.TeaDark);
            UUUI.Place(sic.rectTransform, new Vector2(0, 0.5f), new Vector2(50, 8), new Vector2(50, 50));
            var stx = UUUI.Txt(sf, UULoc.T("share.btn"), 34, UUColors.TeaDark, true, TextAnchor.MiddleLeft);
            UUUI.Place(stx.rectTransform, new Vector2(0, 0.5f), new Vector2(86, 8), new Vector2(140, 56), new Vector2(0, 0.5f));
            stx.resizeTextForBestFit = true; stx.resizeTextMinSize = 22; stx.resizeTextMaxSize = 34; stx.verticalOverflow = VerticalWrapMode.Truncate;
            share.onClick.AddListener(() => UUApp.I.StartCoroutine(UUShare.ShareScreen(text)));
            StartCoroutine(CountUp(baseReward + bonus));
            AdDouble(-420, baseReward + bonus);
        }
    }

    // Ayarlar
    public class UUSettings : UUModal
    {
        bool fromGame;

        public static void Show(bool fromGame)
        {
            var m = Spawn<UUSettings>("Ayarlar");
            m.fromGame = fromGame;
            m.Build();
        }

        RectTransform rows;     // kaydirilabilir satir listesi

        void Build()
        {
            float h = fromGame ? 1500 : 1350;
            // uzun ekranli telefonlarda tum satirlar kaydirmadan sigsin
            float refH = Screen.width > 0 && (float)Screen.width / Screen.height <= 0.6f ? 1080f * Screen.height / Screen.width : 1920f;
            h += Mathf.Clamp(refH - 300 - h, 0, 170);
            BuildBase(new Vector2(880, h), true);
            Title(UULoc.T("set.title"), -80, 60);

            // alt sabit alan: (oyundaysa) ana sayfa, sifirla, surum
            float bottom = fromGame ? 330 : 180;
            var view = UUUI.Img(cardBg.transform, "Gorunum", UUArt.Px, new Color(0, 0, 0, 0), true);
            var vrt = view.rectTransform;
            vrt.anchorMin = Vector2.zero; vrt.anchorMax = Vector2.one;
            vrt.offsetMin = new Vector2(0, bottom); vrt.offsetMax = new Vector2(0, -150);
            view.gameObject.AddComponent<RectMask2D>();
            rows = UUUI.Rect(vrt, "Satirlar");
            rows.anchorMin = new Vector2(0, 1); rows.anchorMax = new Vector2(1, 1);
            rows.pivot = new Vector2(0.5f, 1);
            rows.anchoredPosition = Vector2.zero;
            var sr = view.gameObject.AddComponent<ScrollRect>();
            sr.content = rows; sr.viewport = vrt; sr.horizontal = false;
            sr.movementType = ScrollRect.MovementType.Elastic; sr.scrollSensitivity = 30;

            const float step = 120;
            float y = -60;
            Toggle(UULoc.T("set.sfx"), "sound_on", y, () => UUSave.sfx, v => { UUSave.sfx = v; });
            y -= step;
            Toggle(UULoc.T("set.music"), "music", y, () => UUSave.music, v => { UUSave.music = v; UUAudio.ApplyAmbience(); });
            y -= step;
            Toggle(UULoc.T("set.haptics"), "vibrate", y, () => UUSave.haptics, v => { UUSave.haptics = v; if (v) UUHaptics.Play(UUHaptics.Kind.Medium); });
            y -= step;
            Toggle(UULoc.T("set.motion"), "motion", y, () => UUSave.reduceMotion, v => { UUSave.reduceMotion = v; });
            y -= step;
            Toggle(UULoc.T("set.big"), "book", y, () => UUSave.big, v => { UUSave.big = v; UUSave.Save(); UUBuyuk.Yenile(); UUApp.I.OnLanguageChanged(); Close(() => Show(fromGame)); });
            y -= step;
            Toggle(UULoc.T("set.remind"), "daily", y, () => UUSave.remind, v => { UUSave.remind = v; UUPush.OnSettingChanged(v); });
            y -= step;
            Row(UULoc.T("set.lang"), "globe", y, UULoc.LangNames[UULoc.Idx], () => Close(() => UUDilPanel.Show(fromGame)));
            y -= step;
            Row(UULoc.T("set.stats"), "stats", y, "›", () => Close(() => UUStatsPanel.Show()));
            y -= step;
            if (UUGameCenter.Supported)
            {
                Row(UULoc.T("set.gc"), "trophy", y, "›", () => UUGameCenter.Show(0));
                y -= step;
            }
            Row(UULoc.T("set.howto"), "question", y, "›", () => Close(() => UUHowTo.Show()));
            y -= step;
            // v1.3: reklamlar ve satin alma
            // v2.0: satin almalar (reklamsiz, geri yukleme, paketler) Carsi'da toplandi
            Row(UULoc2.T("shop.title"), "shop", y, "›", () => Close(() => UUShop.Show()));
            y -= step;
            if (UUAds.PrivacyOptionsRequired)
            {
                Row(UULoc.T("set.adPrivacy"), "eye", y, "›", () => UUAds.ShowPrivacyOptions());
                y -= step;
            }
            Row(UULoc.T("set.privacy"), "lock", y, "›", () => Application.OpenURL(UUApp.PrivacyUrl));
            y -= 70;
            rows.sizeDelta = new Vector2(0, -y);

            float by = -(h - bottom) - 20;
            if (fromGame)
            {
                // bastan baslatma 24 Ara'da ust cubuktan buraya tasindi: iki dugme yan yana
                var bas = UUUI.Btn(cardBg.transform, "Bastan", new Vector2(384, 120), UUColors.Gold, () => Close(() => { if (!UUApp.I.Board.Won) UUApp.I.RestartLevel(); }));
                UUUI.Place((RectTransform)bas.transform, new Vector2(0.5f, 1), new Vector2(-202, by - 60), new Vector2(384, 120)); UUUI.Fit(UUUI.Label(bas, UULoc2.T("oom.retry"), 38, UUColors.Ink), 20);
                var home = UUUI.Btn(cardBg.transform, "AnaSayfa", new Vector2(384, 120), UUColors.Tea, () => Close(() => UUGecis.Yap(() => UUApp.I.ShowHome())));
                UUUI.Place((RectTransform)home.transform, new Vector2(0.5f, 1), new Vector2(202, by - 60), new Vector2(384, 120)); UUUI.Fit(UUUI.Label(home, UULoc.T("set.home"), 38, UUColors.Cream), 20);
                by -= 150;
            }

            var reset = UUUI.Btn(cardBg.transform, "Sifirla", new Vector2(520, 76), new Color(0, 0, 0, 0), ConfirmReset, null, false);
            UUUI.Place((RectTransform)reset.transform, new Vector2(0.5f, 1), new Vector2(0, by - 40), new Vector2(520, 76));
            UUUI.Label(reset, UULoc.T("set.reset"), 30, UUColors.TeaDark, false);

            var ver = UUUI.Txt(cardBg.transform, UULoc.F("set.version", Application.version), 26, UUColors.InkSoft);
            UUUI.Place(ver.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 64), new Vector2(700, 40));
        }

        RectTransform RowBase(string label, string icon, float y, float labelW = 330)
        {
            var row = UUUI.Img(rows, "Satir", UUArt.Round, UUColors.A(UUColors.CreamDark, 0.6f));
            UUUI.Place(row.rectTransform, new Vector2(0.5f, 1), new Vector2(0, y), new Vector2(760, 110));
            var ic = UUUI.Icon(row.transform, icon, new Vector2(58, 58), UUColors.InkSoft);
            UUUI.Place(ic.rectTransform, new Vector2(0, 0.5f), new Vector2(60, 0), new Vector2(58, 58));
            var t = UUUI.Txt(row.transform, label, 36, UUColors.Ink, true, TextAnchor.MiddleLeft);
            UUUI.Place(t.rectTransform, new Vector2(0, 0.5f), new Vector2(110, 2), new Vector2(labelW, 70), new Vector2(0, 0.5f));
            // uzun etiket (DE/AZ): tek satirda kalsin, gerekirse yazi kuculsun
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            float pw = t.preferredWidth;
            if (pw > labelW) t.fontSize = Mathf.Max(20, Mathf.FloorToInt(t.fontSize * labelW * .98f / pw));   // buyuk yazi acikken de ayni kutu
            return row.rectTransform;
        }

        void Toggle(string label, string icon, float y, Func<bool> get, Action<bool> set)
        {
            var row = RowBase(label, icon, y);
            Image track = null, knob = null;
            Text state = null;
            Button b = null;
            b = UUUI.Btn(row, "Anahtar", new Vector2(150, 76), UUColors.Green, () =>
            {
                bool v = !get();
                set(v);
                UUSave.Save();
                Apply(v, track, knob, state, true);
            }, null, false);
            UUUI.Place((RectTransform)b.transform, new Vector2(1, 0.5f), new Vector2(-100, 0), new Vector2(150, 76));
            track = b.transform.Find("Yuz").GetComponent<Image>();
            knob = UUUI.Img(track.transform, "Topuz", UUArt.Circle, Color.white);
            knob.rectTransform.sizeDelta = new Vector2(62, 62);
            state = UUUI.Txt(row, "", 26, UUColors.InkSoft, true, TextAnchor.MiddleRight);
            UUUI.Place(state.rectTransform, new Vector2(1, 0.5f), new Vector2(-190, 0), new Vector2(120, 50), new Vector2(1, 0.5f));
            Apply(get(), track, knob, state, false);
        }

        void Apply(bool v, Image track, Image knob, Text state, bool animate)
        {
            track.color = v ? UUColors.Green : new Color(0.58f, 0.70f, 0.74f);
            state.text = UULoc.T(v ? "set.on" : "set.off");
            float to = v ? 37 : -37;
            if (!animate) { knob.rectTransform.anchoredPosition = new Vector2(to, 0); return; }
            float from = knob.rectTransform.anchoredPosition.x;
            StartCoroutine(UUAnim.Run(0.18f, t => knob.rectTransform.anchoredPosition = new Vector2(Mathf.LerpUnclamped(from, to, UUAnim.OutBack(t)), 0)));
        }

        void Row(string label, string icon, float y, string value, Action onClick)
        {
            var row = RowBase(label, icon, y, 270);
            var b = UUUI.Btn(row, "Deger", new Vector2(230, 76), UUColors.Cream, onClick, null, false);
            UUUI.Place((RectTransform)b.transform, new Vector2(1, 0.5f), new Vector2(-140, 0), new Vector2(230, 76));
            UUUI.Label(b, value, value.Length <= 2 ? 52 : value.Length > 10 ? 26 : 32, UUColors.Ink);
        }

        void ConfirmReset()
        {
            Close(() => UUAsk.Show(UULoc.T("set.reset"), UULoc.T("set.resetQ"), UULoc.T("set.resetYes"), () => UUApp.I.ResetProgress()));
        }
    }

    // Evet/hayir sorusu
    public class UUAsk : UUModal
    {
        public static void Show(string title, string body, string yes, Action onYes, bool info = false)
        {
            var m = Spawn<UUAsk>("Soru");
            m.BuildBase(new Vector2(820, info ? 560 : 620), true);
            m.Title(title, -90);
            m.Body(body, -150, 200, 34).alignment = TextAnchor.UpperCenter;
            m.MainButton(yes, UUColors.Tea, UUColors.Cream, info ? 120 : 190, 560, () => m.Close(onYes));
            if (info) return;                                    // v2.0: bilgi karti (vazgec yok)
            var cancel = UUUI.Btn(m.cardBg.transform, "Vazgec", new Vector2(360, 80), new Color(0, 0, 0, 0), () => m.Close(), null, false);
            UUUI.Place((RectTransform)cancel.transform, new Vector2(0.5f, 0), new Vector2(0, 80), new Vector2(360, 80));
            UUUI.Label(cancel, UULoc.T("buy.cancel"), 36, UUColors.InkSoft, false);
        }
    }

    // Yeni mekanik tanitimi (Pamuk anlatir): engel gorseli -> dogru alet(ler) -> temiz. kind = Mech.* ; Basic = ilk bolum, Water = su deposu
    public class UUIntroCard : UUModal
    {
        public const int Basic = 100, Water = 101;

        public static string Key(int kind) => kind == Basic ? "intro.basic" : kind == Water ? "intro.water" : "intro.m" + kind;

        public static void Show(int kind, Action done)
        {
            var m = Spawn<UUIntroCard>("Tanitim"); m.Geri = done;
            m.BuildBase(new Vector2(860, 900), false);
            m.Title(UULoc2.T(Key(kind) + ".t"), -90, 60);
            var pam = UUUsta.Portrait(m.cardBg.transform, UUUsta.Mood.Talk, 140);
            UUUI.Place(pam, new Vector2(0, 1), new Vector2(36, 6), new Vector2(140, 140));
            var stage = UUUI.Rect(m.cardBg.transform, "Gorsel");
            UUUI.Place(stage, new Vector2(0.5f, 1), new Vector2(0, -290), new Vector2(720, 230));
            BuildStage(stage, kind);
            m.Body(UULoc2.T(Key(kind) + ".b"), -440, 240, 34).alignment = TextAnchor.UpperCenter;
            m.MainButton(UULoc.T("intro.ok"), UUColors.Green, UUColors.Cream, 80, 520, () => m.Close(done));
        }

        // engel/kir ornegi (kucuk hali parcasi uzerinde) + ok + alet ikonlari
        static string ObstacleSprite(int kind) => kind switch
        {
            Mech.Dust => "Obj/ob_sand", Mech.Mud => "Obj/ob_sand", Mech.Coffee => "Obj/ob_paint_red", Mech.Hair => "Obj/ob_hair_white",
            Mech.Gum => "Obj/ob_gum_green", Mech.Stubborn => "Obj/ob_paint_red", Mech.Stone => "Obj/ob_stones", Mech.Item => "Obj/it_ring",
            Mech.Mold => "Obj/ob_mold", Mech.Knot => "Obj/ob_knot", Mech.Paint => "Obj/ob_paint_blue", _ => "Obj/ob_sand",
        };

        public static string[] ToolsOf(int kind) => kind switch
        {
            Mech.Dust => new[] { "brush" }, Mech.Mud => new[] { "hose", "brush" }, Mech.Coffee => new[] { "spray" }, Mech.Hair => new[] { "roller" },
            Mech.Gum => new[] { "scraper" }, Mech.Stubborn => new[] { "spray" }, Mech.Stone => new[] { "brush" }, Mech.Item => new[] { "brush" },
            Mech.Mold => new[] { "steam" }, Mech.Knot => new[] { "comb" }, Mech.Paint => new[] { "spray", "brush" }, Mech.Tear => new[] { "needle" },
            _ => new[] { "brush" },
        };

        public static void BuildStage(RectTransform stage, int kind)
        {
            if (kind == Water)
            {
                var tank = UUUI.Icon(stage, "side", new Vector2(190, 190), Color.white);
                tank.rectTransform.anchoredPosition = new Vector2(-150, 0);
                tank.gameObject.AddComponent<UUBob>();
                Arrow(stage, 20);
                var st = UUUI.Icon(stage, "star", new Vector2(150, 150), Color.white);
                st.rectTransform.anchoredPosition = new Vector2(170, 0);
                return;
            }
            // sol: hali parcasi + kir
            var patch = UUUI.Img(stage, "Hali", UUArt.Get("es_hali_00"), Color.white);
            patch.preserveAspect = true;
            UUUI.Place(patch.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(-220, 0), new Vector2(190, 230));
            if (kind != Basic && kind != Mech.Dust && kind != Mech.Tear)
            {
                var ob = UUUI.Img(patch.transform, "Kir", UUArt.Get(ObstacleSprite(kind)), Color.white);
                ob.preserveAspect = true;
                UUUI.Place(ob.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(150, 150));
                ob.gameObject.AddComponent<UUBob>();
            }
            else
            {
                var dust = UUUI.Img(patch.transform, "Toz", UUArt.Circle, new Color(0.62f, 0.54f, 0.42f, kind == Mech.Tear ? 0f : 0.78f));
                UUUI.Place(dust.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(150, 150));
                if (kind == Mech.Tear)
                {
                    var tear = UUUI.Img(patch.transform, "Yirtik", UUArt.Px, new Color(0.05f, 0.14f, 0.19f, 0.95f));
                    UUUI.Place(tear.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(130, 14));
                    tear.rectTransform.localRotation = Quaternion.Euler(0, 0, 25);
                }
            }
            Arrow(stage, -95);
            var tools = ToolsOf(kind == Basic ? Mech.Dust : kind);
            float x0 = tools.Length == 1 ? 40 : -10;
            for (int i = 0; i < tools.Length; i++)
            {
                var ring = UUUI.Img(stage, "Alet", UUArt.Circle, UUColors.Cream);
                UUUI.Place(ring.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(x0 + i * 110, 0), new Vector2(118, 118));
                UUUI.GoldRing(ring.transform);
                var ic = UUUI.Icon(ring.transform, tools[i], new Vector2(92, 92), Color.white);
                ic.rectTransform.anchoredPosition = Vector2.zero;
                if (i == 0) ring.gameObject.AddComponent<UUBob>();
            }
            Arrow(stage, tools.Length == 1 ? 140 : 190);
            var clean = UUUI.Img(stage, "Temiz", UUArt.Get("es_hali_00"), Color.white);
            clean.preserveAspect = true;
            UUUI.Place(clean.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(tools.Length == 1 ? 250 : 290, 0), new Vector2(150, 190));
            var ck = UUUI.Img(clean.transform, "Onay", UUArt.Circle, UUColors.Green);
            UUUI.Place(ck.rectTransform, new Vector2(1, 1), new Vector2(-10, -10), new Vector2(56, 56));
            var cki = UUUI.Icon(ck.transform, "check", new Vector2(38, 38), UUColors.Cream);
            cki.rectTransform.anchoredPosition = Vector2.zero;
        }

        static void Arrow(RectTransform stage, float x)
        {
            var arrow = UUUI.Icon(stage, "play", new Vector2(56, 56), UUColors.InkSoft);
            arrow.rectTransform.anchoredPosition = new Vector2(x, 0);
        }
    }

    // Nasil oynanir: uc adim (esya, ortulu karo, raf). Ucte Uc'e ozgu; eski alet tanitim kartlari kullanilmaz.
    public class UUHowTo : UUModal
    {
        public static void Show()
        {
            var m = Spawn<UUHowTo>("NasilOynanir");
            m.Build();
        }

        void Build()
        {
            BuildBase(new Vector2(900, 1240), true);
            Title(UULoc.T("set.howto"), -120, 56);
            Step(-250, "es_cay_00", "howto.1");
            Step(-520, "karo", "howto.2");
            Step(-790, "ic_magnet", "howto.3");
            MainButton(UULoc.T("intro.ok"), UUColors.Green, UUColors.Cream, 80, 520, () => Close());
        }

        void Step(float y, string art, string key)
        {
            var rowBg = UUUI.Img(cardBg.transform, "Satir", UUArt.Round, UUColors.A(UUColors.CreamDark, 0.45f));   // ortali satir zemini
            UUUI.Place(rowBg.rectTransform, new Vector2(0.5f, 1), new Vector2(0, y - 110), new Vector2(820, 240));
            var disc = UUUI.Img(cardBg.transform, "Daire", UUArt.Circle, UUColors.CreamDark);
            UUUI.Place(disc.rectTransform, new Vector2(0, 1), new Vector2(150, y - 110), new Vector2(190, 190));
            if (art == "karo")
            {   // ortulu karo: altta koyu tas, ustunde onu orten acik tas
                KucukKaro(disc.transform, new Vector2(-24, 20), "es_nazar_00", new Color(0.50f, 0.46f, 0.44f));
                KucukKaro(disc.transform, new Vector2(24, -22), "es_cay_02", Color.white);
            }
            else
            {
                var ic = UUUI.Img(disc.transform, "Gorsel", UUArt.Get(art), Color.white);
                ic.preserveAspect = true;
                UUUI.Place(ic.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(140, 140));
            }
            var t = UUUI.Txt(cardBg.transform, UULoc2.T(key), 34, UUColors.Ink, false, TextAnchor.MiddleLeft);
            UUUI.Place(t.rectTransform, new Vector2(0, 1), new Vector2(270, y - 110), new Vector2(560, 210), new Vector2(0, 0.5f));
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 24; t.resizeTextMaxSize = 34; t.verticalOverflow = VerticalWrapMode.Truncate;
        }

        static void KucukKaro(Transform ust, Vector2 yer, string esya, Color renk)
        {
            var k = UUUI.Img(ust, "Karo", UUArt.Get("karo"), renk); k.preserveAspect = true; UUUI.Place(k.rectTransform, new Vector2(0.5f, 0.5f), yer, new Vector2(108, 118));
            var e = UUUI.Img(k.transform, "Esya", UUArt.Get(esya), renk); e.preserveAspect = true; UUUI.Place(e.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 5), new Vector2(76, 76));
        }
    }

    public class UUBob : MonoBehaviour
    {
        public float Amp = 10f, Speed = 2.2f;
        RectTransform rt;
        Vector2 basePos;
        void Start() { rt = (RectTransform)transform; basePos = rt.anchoredPosition; }
        void Update() { if (rt) rt.anchoredPosition = basePos + new Vector2(0, Mathf.Sin(UUTime.T * Speed) * Amp); }
    }
}
