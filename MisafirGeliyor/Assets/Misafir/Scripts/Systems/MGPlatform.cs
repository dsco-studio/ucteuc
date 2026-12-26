using System.Collections;
using UnityEngine;
#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif

namespace MisafirGeliyor
{
    // v1.2: platforma ozel kucuk koprüler (Plugins/iOS/MGPlatform.mm).
    //  - cihazin "Hareketi Azalt" ayari
    //  - paylasim sayfasi (UIActivityViewController)
    //  - Game Center (giris, siralama tablosu, basarim)
    // Editor'de ve diger platformlarda guvenli bos davranis gosterir.
    public static class MGPlatform
    {
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport("__Internal")] [return: MarshalAs(UnmanagedType.U1)] static extern bool co_reduce_motion();
        [DllImport("__Internal")] static extern void co_share(string text, string path);
#endif

        public static bool SystemReduceMotion()
        {
#if UNITY_IOS && !UNITY_EDITOR
            try { return co_reduce_motion(); } catch { return false; }
#else
            return false;
#endif
        }

        // metin + (varsa) resim dosyasini sistemin paylasim sayfasiyla paylas
        public static void Share(string text, string imagePath)
        {
#if UNITY_IOS && !UNITY_EDITOR
            co_share(text, imagePath ?? "");
#elif UNITY_ANDROID && !UNITY_EDITOR
            // Android: sistemin paylasim penceresi (yalnizca metin; resim icin FileProvider gerekir)
            try
            {
                using (var ic = new AndroidJavaClass("android.content.Intent"))
                using (var intent = new AndroidJavaObject("android.content.Intent"))
                using (var up = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var act = up.GetStatic<AndroidJavaObject>("currentActivity"))
                {
                    intent.Call<AndroidJavaObject>("setAction", ic.GetStatic<string>("ACTION_SEND"));
                    intent.Call<AndroidJavaObject>("setType", "text/plain");
                    intent.Call<AndroidJavaObject>("putExtra", ic.GetStatic<string>("EXTRA_TEXT"), text);
                    using (var chooser = ic.CallStatic<AndroidJavaObject>("createChooser", intent, MGLoc.T("paylas")))
                        act.Call("startActivity", chooser);
                }
            }
            catch (System.Exception e) { Debug.LogWarning("MisafirGeliyor paylasim: " + e.Message); }
#else
            GUIUtility.systemCopyBuffer = text;
            Debug.Log("MisafirGeliyor paylasim (editor): metin panoya kopyalandi -> " + text + (string.IsNullOrEmpty(imagePath) ? "" : "\nresim: " + imagePath));
            MGToast.Show(MGLoc.T("kopyalandi"), 1.6f);
#endif
        }
    }

}
