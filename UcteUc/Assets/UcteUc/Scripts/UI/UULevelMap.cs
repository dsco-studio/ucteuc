using UnityEngine;
using UnityEngine.UI;

namespace UcteUc
{
    // Dukkanin bolumleri (Ucte Uc'e ozgu): oyundaki karolardan 4x5 bir tezgah. Biten karoda yildizlar,
    // siradaki yesil cerceveli, ilerisi kilitli. Biten ya da siradaki karoya dokununca o bolum oynanir.
    public class UULevelMap : UUModal
    {
        int from = 1, to; int sayfa = -1;
        string head;

        public static void Show() => Show(1, 0, null);

        public static void Show(int from, int to, string title)
        {
            var m = Spawn<UULevelMap>("Bolumler");
            m.from = Mathf.Max(1, from); m.to = to; m.head = title;
            m.Build();
        }

        void Build()
        {
            if (to < from)
            {
                int stop = UUJourney.StopOf(UUSave.level);
                from = UUJourney.StartOf(stop); to = UUJourney.EndOf(stop);
                head = UUJourney.Name(stop);
            }
            to = Mathf.Min(to, UULevels.Count);
            int ilk = from, son = to; bool sayfali = to - from + 1 > 24; const int SB = 20;
            if (sayfali) { int s0 = sayfa >= 0 ? sayfa : Mathf.Clamp((UUSave.level - from) / SB, 0, (to - from) / SB); sayfa = s0; from = ilk + s0 * SB; to = Mathf.Min(son, from + SB - 1); }
            int n = to - from + 1;
            const int cols = 4; const float cell = 196, gap = 14;
            int rows = (n + cols - 1) / cols;
            float h = 250 + rows * (cell + gap) + 110;
            BuildBase(new Vector2(900, h), true);
            var t = Title(head ?? "", -86, 52);
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 28; t.resizeTextMaxSize = 52; t.verticalOverflow = VerticalWrapMode.Truncate;
            int done = Mathf.Clamp(UUSave.level - from, 0, n);
            var sub = UUUI.Txt(cardBg.transform, UULoc.F("map.count", done, n), 30, UUColors.InkSoft);
            UUUI.Place(sub.rectTransform, new Vector2(0.5f, 1), new Vector2(0, -150), new Vector2(760, 44));
            float w = cols * cell + (cols - 1) * gap;
            for (int i = 0; i < n; i++)
            {
                int num = from + i, c = i % cols, r = i / cols;
                Cell(num, new Vector2(-w * 0.5f + cell * 0.5f + c * (cell + gap), -210 - cell * 0.5f - r * (cell + gap)), cell);
            }
            if (sayfali)
            {   // iki yanda sayfa oklari
                void Ok(int yon) { int hedef = sayfa + yon; if (hedef < 0 || ilk + hedef * SB > son) return; var b = UUUI.RoundButton(cardBg.transform, "Ok" + yon, "play", 88, UUColors.Gold, UUColors.Ink, () => { string h0 = head; int a = ilk, z = son; Close(() => { var m = Spawn<UULevelMap>("Bolumler"); m.from = a; m.to = z; m.head = h0; m.sayfa = hedef; m.Build(); }); }); UUUI.Place((RectTransform)b.transform, new Vector2(0.5f, 1), new Vector2(yon * 330, -150), new Vector2(88, 88)); if (yon < 0) b.transform.Find("Yuz").localRotation = Quaternion.Euler(0, 0, 180); }
                Ok(-1); Ok(1); sub.rectTransform.sizeDelta = new Vector2(520, 44); UUUI.Fit(sub, 20); sub.text = from + " – " + to + "  ·  " + UULoc.F("map.count", Mathf.Clamp(UUSave.level - ilk, 0, son - ilk + 1), son - ilk + 1);
            }
            var hint = UUUI.Txt(cardBg.transform, UULoc.T("map.hint"), 26, UUColors.InkSoft);
            UUUI.Place(hint.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 70), new Vector2(780, 70));
            hint.resizeTextForBestFit = true; hint.resizeTextMinSize = 18; hint.resizeTextMaxSize = 26; hint.verticalOverflow = VerticalWrapMode.Truncate;
        }

        void Cell(int num, Vector2 pos, float size)
        {
            bool isDone = num < UUSave.level, current = num == UUSave.level, locked = num > UUSave.level;
            var b = UUUI.Btn(cardBg.transform, "Bolum" + num, new Vector2(size, size), Color.white, () => { if (!locked) Pick(num); }, UUArt.Get("karo"), false);
            var rt = (RectTransform)b.transform;
            UUUI.Place(rt, new Vector2(0.5f, 1), pos, new Vector2(size, size));
            var img = b.GetComponent<Image>();
            if (img != null) { img.type = Image.Type.Simple; img.preserveAspect = true; img.color = locked ? new Color(0.72f, 0.70f, 0.68f, 0.75f) : Color.white; }
            b.interactable = !locked;
            if (current)
            {
                var ring = UUUI.Img(rt, "Sira", UUArt.CardBorder, UUColors.Green);
                ring.pixelsPerUnitMultiplier = 1.2f; ring.raycastTarget = false;
                UUUI.Stretch(ring.rectTransform, -4, -2, -4, -8);
            }
            if (locked)
            {
                var lk = UUUI.Icon(rt, "lock", new Vector2(66, 66), new Color(1, 1, 1, 0.8f));
                UUUI.Place(lk.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, 8), new Vector2(66, 66));
                lk.raycastTarget = false;
                return;
            }
            var tx = UUUI.Txt(rt, num.ToString(), 56, current ? UUColors.GreenDark : UUColors.Ink, true);
            UUUI.Place(tx.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0, isDone ? 28 : 12), new Vector2(size - 30, 70));
            tx.raycastTarget = false;
            if (isDone)
            {
                int st = UUSave.StarsOf(num);
                for (int s = 0; s < 3; s++)
                {
                    var star = UUUI.Icon(rt, "star", new Vector2(40, 40), s < st ? Color.white : new Color(0.3f, 0.3f, 0.35f, 0.25f));
                    UUUI.Place(star.rectTransform, new Vector2(0.5f, 0.5f), new Vector2((s - 1) * 44, -34), new Vector2(40, 40));
                    star.raycastTarget = false;
                }
            }
        }

        void Pick(int i)
        {
            UUAudio.Play("sfx_tap", 0.6f);
            Close(() => UUGecis.Yap(() => UUApp.I.PlayLevel(i)));
        }
    }

    // siradaki ogeyi hafifce buyutup kucultur (Carsi kartlari da kullanir)
    public class UUMapPulse : MonoBehaviour
    {
        void Update()
        {
            float s = 1f + 0.04f * Mathf.Sin(UUTime.T * 3.2f);
            transform.localScale = new Vector3(s, s, 1);
        }
    }
}
