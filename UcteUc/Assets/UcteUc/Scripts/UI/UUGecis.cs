using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace UcteUc
{
    // Ev ile bolum arasinda dukkan tentesi gibi inen cizgili perde: iner, arkasinda sahne degisir, kalkar.
    public class UUGecis : MonoBehaviour
    {
        static UUGecis I; RectTransform rt; RawImage im; Image pervaz; static float acilis; static Texture2D serit;
        public static float Kalan => Mathf.Max(0, acilis - UUTime.T);          // perdenin acilmasina kalan sure (karolar buna gore iner)
        public static bool Var => I != null;

        static Texture2D Serit()
        {   // 16 cizgi, alt kenari dilimli
            if (serit != null) return serit; const int W = 512, H = 128; serit = new Texture2D(W, H, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; var px = new Color32[W * H]; int g = W / 8;
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { int i = x / g; float u = (x % g + .5f) / g * 2 - 1, yy = (y + .5f) / g * 2, d = yy >= 1 ? 1 : 1 - Mathf.Sqrt(u * u + (1 - yy) * (1 - yy)); float a = yy >= 1 ? 1 : Mathf.Clamp01(d * g * .5f); float go = .86f + .14f * Mathf.Cos(u * 1.35f); var c = i % 2 == 0 ? UUColors.Hex("D8402F") : UUColors.Hex("FFF3DC"); if (yy < 1.35f && yy > 1.12f) c = Color.Lerp(c, UUColors.Hex("E8B44C"), .9f); px[y * W + x] = new Color(c.r * go, c.g * go, c.b * go, a); }
            serit.SetPixels32(px); serit.Apply(false, true); return serit;
        }
        public static void Yap(Action ortada)
        {
            if (I != null) return; if (UUDebugTour.ShotDir != null || UUApp.I == null) { ortada?.Invoke(); return; }
            var k = UUApp.I.PerdeKok; var rt = UUUI.Rect(k, "Gecis"); UUUI.Stretch(rt); rt.SetAsLastSibling(); I = rt.gameObject.AddComponent<UUGecis>(); I.rt = rt; var kapat = rt.gameObject.AddComponent<Image>(); kapat.color = new Color(0, 0, 0, 0); kapat.raycastTarget = true;
            var g = UUUI.Rect(rt, "Tente"); I.im = g.gameObject.AddComponent<RawImage>(); I.im.texture = Serit(); I.im.raycastTarget = false; g.anchorMin = new Vector2(0, 0); g.anchorMax = new Vector2(1, 1); I.StartCoroutine(I.Oyna(g, ortada));
        }
        IEnumerator Oyna(RectTransform g, Action ortada)
        {
            float H = rt.rect.height, pay = rt.rect.width / 8f * 1.1f; void Yer(float k) { g.offsetMax = new Vector2(0, 0); g.offsetMin = new Vector2(0, Mathf.Lerp(H, -pay, k)); float boy = H - g.offsetMin.y, birim = rt.rect.width / 512f * 128f; im.uvRect = new Rect(0, 0, 1, Mathf.Max(.01f, boy / birim)); }
            bool az = UUSave.reduceMotion; float T = az ? .12f : .24f; Yer(0); UUAudio.Play("sfx_cuval", .35f, .05f, .8f); yield return UUAnim.Run(T, t => Yer(1 - (1 - t) * (1 - t))); Yer(1); yield return null; acilis = UUTime.T + .16f; try { ortada?.Invoke(); } catch (Exception e) { Debug.LogException(e); }
            yield return null; yield return null; acilis = UUTime.T + .10f; yield return UUAnim.Run(az ? .14f : .32f, t => Yer(1 - t * t)); I = null; Destroy(gameObject);
        }
        void OnDestroy() { if (I == this) I = null; }
    }
}
