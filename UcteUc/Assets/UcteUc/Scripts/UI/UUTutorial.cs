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
            UUUI.Place(bubble, new Vector2(0.5f, 0), new Vector2(0, 360), new Vector2(960, 200));
            var bsh = UUUI.Img(bubble, "Golge", UUArt.Shadow, new Color(0.08f, 0.03f, 0.01f, 0.45f));
            UUUI.Place(bsh.rectTransform, new Vector2(1, 0.5f), new Vector2(-350, -10), new Vector2(760, 230));
            var bg = UUUI.Img(bubble, "Zemin", UUArt.Panel, Color.white);
            bg.pixelsPerUnitMultiplier = 1.8f;
            UUUI.Place(bg.rectTransform, new Vector2(1, 0.5f), new Vector2(-350, 0), new Vector2(700, 190));
            var tail = UUUI.Img(bubble, "Kuyruk", UUArt.Px, new Color(0.11f, 0.31f, 0.40f, 1f));
            UUUI.Place(tail.rectTransform, new Vector2(1, 0.5f), new Vector2(-700, -8), new Vector2(44, 44));
            tail.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            tail.transform.SetSiblingIndex(bg.transform.GetSiblingIndex());
            var tailIn = UUUI.Img(bubble, "KuyrukIc", UUArt.Px, new Color(0.84f, 0.94f, 0.95f, 1f));
            UUUI.Place(tailIn.rectTransform, new Vector2(1, 0.5f), new Vector2(-694, -8), new Vector2(30, 30));
            tailIn.rectTransform.localRotation = Quaternion.Euler(0, 0, 45);
            bubbleText = UUUI.Txt(bg.transform, "", 36, UUColors.Ink, true);
            UUUI.Stretch(bubbleText.rectTransform, 40, 24, 36, 24);
            bubbleText.resizeTextForBestFit = true; bubbleText.resizeTextMinSize = 24; bubbleText.resizeTextMaxSize = 36;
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
            var br = UUUI.Icon(ghost, "brush", new Vector2(190, 190), Color.white);
            br.rectTransform.anchoredPosition = new Vector2(0, 40);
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
            var cr = board.CarpetRect;
            Vector3 a = cam.WorldToScreenPoint(new Vector3(cr.xMin + cr.width * 0.2f, cr.center.y, 0));
            Vector3 b = cam.WorldToScreenPoint(new Vector3(cr.xMin + cr.width * 0.8f, cr.center.y, 0));
            float t = 0;
            while (step == 0)
            {
                t += UUTime.Dt;
                ghostGroup.alpha = Mathf.Min(1f, ghostGroup.alpha + UUTime.Dt * 3f);
                float k = 0.5f - 0.5f * Mathf.Cos(t * 2.4f);
                ghost.position = Vector3.Lerp(a, b, k);
                ghost.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 2.4f) * 12f);
                yield return null;
            }
            yield return UUAnim.Run(0.25f, x => ghostGroup.alpha = 1f - x);
        }

        void OnFirst()
        {
            if (step != 0) return;
            step = 1;
            Say("tut.2");
        }

        void OnChanged()
        {
            if (board.C == null) return;
            if (step == 1 && board.C.CleanFrac > 0.55f) { step = 2; Say("tut.3"); }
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
