using UnityEngine;
using UnityEngine.UI;

namespace Vizir
{
    // Genis pencere (iPad yatay, iPad pencere kipi, katlanan telefon, Android bolunmus ekran): oyun ortada dikey bir sutunda kalir,
    // yanlari oyunun kendi bulanik cayiri doldurur. Dikey telefonda ve dikey iPad'de hicbir sey degismez.
    public static class VZSutun
    {
        public const float EnGenis = 0.76f;                          // sutunun en buyuk en/boy orani (dikey iPad: 0.75)
        public static float W => Mathf.Min(Screen.width, Screen.height * EnGenis);
        public static float X0 => (Screen.width - W) * 0.5f;
        public static bool Var => Screen.width - W > 2f;

        // iPad pencere ve yon kurallari: dort yone de doner (Apple zorunlu tutuyor). Telefonda yalniz dikey.
        public static void Yonler()
        {
#if UNITY_IOS && !UNITY_EDITOR
            if (!SystemInfo.deviceModel.StartsWith("iPad")) return;
            Screen.autorotateToPortrait = Screen.autorotateToPortraitUpsideDown = Screen.autorotateToLandscapeLeft = Screen.autorotateToLandscapeRight = true;
            Screen.orientation = ScreenOrientation.AutoRotation;
#endif
        }
    }

    // Butun ekranlarin icinde durdugu sutun: tuvalin ortasinda, genisligi pencereyle birlikte degisir.
    public class VZSutunAlan : MonoBehaviour
    {
        int w = -1, h = -1;
        public static RectTransform Kur(Transform tuval)
        {
            var r = VZUI.Doldur(VZUI.Kutu(tuval, "Sutun", Vector2.zero, Vector2.zero)); r.gameObject.AddComponent<VZSutunAlan>().Uygula(); return r;
        }
        void Update() => Uygula();
        void Uygula()
        {
            if ((w == Screen.width && h == Screen.height) || Screen.width <= 0) return; w = Screen.width; h = Screen.height; var r = (RectTransform)transform;
            r.anchorMin = new Vector2(VZSutun.X0 / w, 0); r.anchorMax = new Vector2((VZSutun.X0 + VZSutun.W) / w, 1); r.offsetMin = r.offsetMax = Vector2.zero;
        }
    }

    // Sutunun iki yanini orten perdeler. Her seyin ustunde durur: sutundan tasan parcalari da orter, dokunusu keser.
    public class VZPerde : MonoBehaviour
    {
        RectTransform tuval; readonly RectTransform[] yan = new RectTransform[2], resim = new RectTransform[2]; Vector2 son; float oran = 4f / 3f;
        public static void Kur(RectTransform tuval)
        {
            var p = VZUI.Doldur(VZUI.Kutu(tuval, "Perde", Vector2.zero, Vector2.zero)).gameObject.AddComponent<VZPerde>(); p.tuval = tuval; var sp = VZArt.Get("perde"); if (sp != null) p.oran = sp.rect.width / sp.rect.height;
            for (int i = 0; i < 2; i++)
            {
                var y = VZUI.Kutu(p.transform, i == 0 ? "Sol" : "Sag", Vector2.zero, Vector2.zero); y.gameObject.AddComponent<RectMask2D>(); p.yan[i] = y;
                var im = VZUI.Kutu(y, "Cayir", Vector2.zero, Vector2.zero).gameObject.AddComponent<Image>(); im.sprite = sp; im.raycastTarget = true; p.resim[i] = im.rectTransform; if (sp == null) im.color = VZRenk.H("8DBE6A");
                var g = VZUI.Kutu(y, "Golge", new Vector2(i == 0 ? 1 : 0, 0.5f), Vector2.zero, Vector2.zero).gameObject.AddComponent<RawImage>(); g.texture = Golge(); g.raycastTarget = false; g.uvRect = i == 0 ? new Rect(0, 0, 1, 1) : new Rect(1, 0, -1, 1);
                var gr = g.rectTransform; gr.anchorMin = new Vector2(i == 0 ? 1 : 0, 0); gr.anchorMax = new Vector2(i == 0 ? 1 : 0, 1); gr.pivot = new Vector2(i == 0 ? 1 : 0, 0.5f); gr.sizeDelta = new Vector2(70, 0); gr.anchoredPosition = Vector2.zero;
            }
            p.Uygula();
        }
        static Texture2D golge;
        static Texture2D Golge()                                     // sutunun kenarina dusen yumusak golge
        {
            if (golge != null) return golge; golge = new Texture2D(32, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int x = 0; x < 32; x++) { float t = x / 31f; golge.SetPixel(x, 0, new Color(0.12f, 0.08f, 0.02f, 0.55f * t * t)); } golge.Apply(false, true); return golge;
        }
        void LateUpdate() => Uygula();
        void Uygula()
        {
            var b = tuval.rect.size; if (b == son || b.x <= 0) return; son = b; bool var = VZSutun.Var; float k = var ? VZSutun.X0 / Screen.width : 0;
            for (int i = 0; i < 2; i++)
            {
                yan[i].gameObject.SetActive(var); if (!var) continue;
                yan[i].anchorMin = new Vector2(i == 0 ? 0 : 1 - k, 0); yan[i].anchorMax = new Vector2(i == 0 ? k : 1, 1); yan[i].offsetMin = yan[i].offsetMax = Vector2.zero;
                float s = Mathf.Max(b.x / oran, b.y); resim[i].sizeDelta = new Vector2(s * oran, s); resim[i].anchoredPosition = new Vector2((i == 0 ? 1 : -1) * b.x * (1 - k) * 0.5f, 0);   // iki yan ayni resmin parcasi
            }
        }
    }
}
