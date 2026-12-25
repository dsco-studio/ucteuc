using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace UcteUc
{
    // Ilk bolum ogreticisi (Pamuk anlatir): firca halinin ustunde gidip gelerek nasil surtulecegini gosterir.
    // Ilk surtmeden sonra yazi degisir; temizlik ilerledikce cesaretlendirir. Bolum bitince bir daha cikmaz.
    public class UUTutorial : MonoBehaviour
    {
        UUBoard board;
        Camera cam;
        RectTransform root, bubble, ghost;
        Text bubbleText;
        CanvasGroup bubbleGroup, ghostGroup;
        string bubbleKey;
        int step;
        bool saidMatch;

        public static UUTutorial Run(RectTransform parent, UUBoard board, Camera cam)
        {
            var rt = UUUI.Rect(parent, "Ogretici");
            UUUI.Stretch(rt);
            var t = rt.gameObject.AddComponent<UUTutorial>();
            t.root = rt; t.board = board; t.cam = cam;
            t.Build();
            return t;
        }

        public void RefreshLanguage()
        {
            if (bubbleKey != null && bubbleText != null) bubbleText.text = UULoc2.T(bubbleKey);
        }

        void Build()
        {
            // konusma balonu (alt cubugun ustunde), solda Pamuk
            bubble = UUUI.Rect(root, "Balon");
            UUUI.Place(bubble, new Vector2(0.5f, 0), new Vector2(0, 118), new Vector2(960, 200));
            var bsh = UUUI.Img(bubble, "Golge", UUArt.Shadow, new Color(0.08f, 0.03f, 0.01f, 0.45f));
            UUUI.Place(bsh.rectTransform, new Vector2(1, 0.5f), new Vector2(-350, -10), new Vector2(760, 230));
            var bg = UUUI.Img(bubble, "Zemin", UUArt.Get("ui_balon", 70f), Color.white);
            bg.pixelsPerUnitMultiplier = 1.8f;
            UUUI.Place(bg.rectTransform, new Vector2(1, 0.5f), new Vector2(-350, 0), new Vector2(700, 190));
            var tail = UUUI.Img(bubble, "Kuyruk", UUArt.Px, UUColors.Hex("8A5426"));
            UUUI.Place(tail.rectTransform, new Vector2(1, 0.5f), new Vector2(-700, -8), new Vector2(44, 44));
            tail.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            tail.transform.SetSiblingIndex(bg.transform.GetSiblingIndex());
            var tailIn = UUUI.Img(bubble, "KuyrukIc", UUArt.Px, new Color(1f, 0.965f, 0.89f, 1f));
            UUUI.Place(tailIn.rectTransform, new Vector2(1, 0.5f), new Vector2(-694, -8), new Vector2(30, 30));
            tailIn.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            bubbleText = UUUI.Txt(bg.transform, "", 36, UUColors.Ink, true);
            UUUI.Stretch(bubbleText.rectTransform, 40, 24, 36, 24);
            bubbleText.resizeTextForBestFit = true; bubbleText.resizeTextMinSize = 22; bubbleText.resizeTextMaxSize = 36; bubbleText.verticalOverflow = VerticalWrapMode.Truncate;
            bubbleText.lineSpacing = 0.95f;
            var pam = UUUsta.Portrait(bubble, UUUsta.Mood.Talk, 200);
            UUUI.Place(pam, new Vector2(0, 0.5f), new Vector2(112, 0), new Vector2(200, 200));
            bubbleGroup = UUUI.Group(bubble.gameObject);
            bubbleGroup.blocksRaycasts = false;
            bubbleGroup.alpha = 0;

            // hayalet firca: halinin ortasinda gidip gelir
            ghost = UUUI.Rect(root, "Hayalet");
            ghost.sizeDelta = new Vector2(220, 220);
            var ring = UUUI.Img(ghost, "Halka", UUArt.Circle, UUColors.A(UUColors.Gold, 0.35f));
            ring.rectTransform.sizeDelta = new Vector2(220, 220);
            ring.gameObject.AddComponent<UUPulse>();
            ghostGroup = UUUI.Group(ghost.gameObject);
            ghostGroup.blocksRaycasts = false;
            ghostGroup.alpha = 0;

            board.TutorialMode = true;
            board.FirstStroke += OnFirst;
            board.Changed += OnChanged;
            var hud = FindAnyObjectByType<UUHud>();
            if (hud != null) hud.Refresh();
            StartCoroutine(Begin());
        }

        void OnDestroy()
        {
            if (board == null) return;
            board.FirstStroke -= OnFirst;
            board.Changed -= OnChanged;
            board.TutorialMode = false;
        }

        IEnumerator Begin()
        {
            yield return UUTime.Wait(0.8f);
            Say("tut.1");
            StartCoroutine(Ghost());
        }

        void Say(string key)
        {
            bubbleKey = key;
            bubbleText.text = UULoc2.T(key);
            StartCoroutine(UUAnim.Run(0.3f, t => bubbleGroup.alpha = Mathf.Max(bubbleGroup.alpha, t)));
            StartCoroutine(UUAnim.Pop(bubble, 0.35f, 0.85f));
        }

        IEnumerator Ghost()
        {
            float t = 0;
            while (step < 2 && !board.Won)
            {
                t += UUTime.Dt;
                ghostGroup.alpha = Mathf.Min(1f, ghostGroup.alpha + UUTime.Dt * 3f);
                ghost.position = cam.WorldToScreenPoint(board.HintPos());   // alinmasi en mantikli karoyu isaret eder
                yield return null;
            }
            yield return UUAnim.Run(0.25f, x => ghostGroup.alpha = 1f - x);
        }

        void OnFirst()
        {
            if (step != 0) return;
            step = 1;   // "uclu kayboldu" yazisi ilk eslesmede cikar (OnChanged)
        }

        void OnChanged()
        {
            if (board.C == null) return;
            if (step == 1 && !saidMatch && board.Combo >= 1) { saidMatch = true; Say("tut.2"); }
            if (step == 1 && board.G.aliveCount * 2 < board.G.tiles.Length) { step = 2; Say("tut.3"); }
            if (board.Won && step < 3)
            {
                step = 3;
                UUSave.tutorialDone |= 1 << 21;
                UUSave.Save();
                StartCoroutine(UUAnim.Run(0.3f, t => bubbleGroup.alpha = 1f - t));
            }
        }
    }

    public class UUPulse : MonoBehaviour
    {
        void Update()
        {
            float t = Mathf.Repeat(UUTime.T * 1.2f, 1f);
            transform.localScale = Vector3.one * Mathf.Lerp(0.55f, 1.15f, t);
            var img = GetComponent<Image>();
            if (img) { var c = img.color; c.a = 0.55f * (1f - t); img.color = c; }
        }
    }
}
