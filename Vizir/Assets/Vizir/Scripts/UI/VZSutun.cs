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
}
