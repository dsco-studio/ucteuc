using System;
using System.Collections;
using UnityEngine;

namespace Vizir
{
    // WebGL sinama kancasi: yalniz adreste ?test=1 varken kurulur. Disaridaki betik SendMessage("Sinama", "Komut", "bolum 24") ile
    // istedigi ekrani acar, kayitli cozumle ucurur. Oyuncu surumunde hic calismaz.
    public class VZTest : MonoBehaviour
    {
        public static void Kur() { if (!(Application.absoluteURL ?? "").Contains("test=1")) return; new GameObject("Sinama").AddComponent<VZTest>(); }
        static VZOyun O => VZApp.I.Oyun;
        public void Komut(string k)
        {
            var p = k.Split(' '); int n = p.Length > 1 && int.TryParse(p[1], out int q) ? q : 0; string s = p.Length > 1 ? p[1] : ""; float F(int i) => p.Length > i ? float.Parse(p[i], System.Globalization.CultureInfo.InvariantCulture) : 0; var a = VZApp.I;
            try
            {
                switch (p[0])
                {
                    case "temiz": VZSave.ogretici = 0x7FFFFFFF; Kapat(); break;
                    case "kapat": Kapat(); break;
                    case "vitrin": VZDebugTour.Vitrin(Mathf.Max(1, n)); a.EvGoster(); break;
                    case "seviye": VZSave.level = n; a.Yenile(); break;
                    case "bal": VZSave.bal = n; a.Yenile(); break;
                    case "kavanoz": VZSave.kavanoz = n; a.Yenile(); break;
                    case "evler": for (int i = 0; i < 15; i++) VZSave.ev[i] = i < n ? (p.Length > 2 && i < (int)F(2) ? 2 : 1) : 0; break;
                    case "ev": Kapat(); a.EvGoster(); break;
                    case "bolum": Kapat(); a.Oyna(n); break;
                    case "mektup": Kapat(); a.MektupOyna(); break;
                    case "sonsuz": Kapat(); a.SonsuzOyna(); break;
                    case "uc": StartCoroutine(Uc(Mathf.Max(1, n), p.Length > 2 ? F(2) : .1f)); break;                 // n kelime ucur
                    case "sec": O.OrnekSec(); break;
                    case "guzel": StartCoroutine(Guzel(Mathf.Max(4, n), p.Length > 2 ? (int)F(2) : 2)); break;      // Uzun Ucus: sirada en az n harfli kelime cikana dek ucar, sonra onu cizili birakir
                    case "hata": O.HataDene(); break;
                    case "ipucu": StartCoroutine(O.BotIpucu()); break;
                    case "geri": O.GeriAl(); break;
                    case "guc": O.GucDene(n); break;
                    case "ekran": Ekran(s); break;
                    case "koy": VZKoy.Ac(); break;
                    case "dil": VZSave.lang = VZDil.Kod = s; a.EvGoster(); break;
                    case "sakin": VZSave.reduceMotion = n == 1; break;
                    case "buyuk": VZSave.buyuk = n == 1; break;
                    case "kenar": VZGuvenliAlan.DenemeUst = n / 1000f; VZGuvenliAlan.DenemeAlt = F(2) / 1000f; VZDunya.I.Olculeri(); break;      // centik ve alt cizgi payi (binde)
                    case "u": Shader.SetGlobalVector(s, new Vector4(F(2), F(3), F(4), F(5))); break;                      // isik denemesi
                    case "durum": Debug.Log("DURUM|" + (O != null ? O.n + "|" + O.S.ucus + "/" + O.S.sinir + "|cicek " + O.S.kalanCicek + "|bitti " + O.Bitti + "|hazir " + O.Hazir : "ev")); break;
                    case "say": Say(); break;
                    case "arayuz": foreach (var c in FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None)) if (c.isRootCanvas) c.enabled = n == 1; break;      // 0: yalniz 3B sahne (gorsel zemini)
                    default: Debug.Log("KOMUT?|" + k); break;
                }
            }
            catch (Exception e) { Debug.Log("KOMUT_HATA|" + k + "|" + e); }
        }
        static void Ekran(string s)
        {
            switch (s)
            {
                case "harita": VZHarita.Ac(); break; case "bolge": VZHarita.Bolge(2); break; case "petek": VZHarfPetegi.Ac(); break; case "balci": VZDukkan.Ac(); break; case "ayarlar": VZPaneller.Ayarlar(); break; case "nasil": VZPaneller.Nasil(); break; case "sonsuzkart": VZPaneller.SonsuzKart(); break;
                case "odul": VZPaneller.Odul(VZLoc.T("ev.kavanozAc"), 80, 1); break; case "bilgi": VZPaneller.Bilgi("ev.kavanoz", "ic_kavanoz", VZLoc.T("ev.kavanozBilgi")); break; case "reklamsiz": VZPaneller.ReklamsizOner(); break; case "mola": VZPaneller.Duraklat(O); break; case "kaybettin": VZPaneller.Kaybettin(O); break;
                case "mektup": VZGunluk.Mektup(); break; case "ciy": VZGunluk.Ciy(); break; case "nisan": VZGunluk.Nisanlar(); break; case "ogretici": VZPaneller.Ogretici("ic_gonca", VZLoc.T("og.21"), null); break;
            }
        }
        static IEnumerator Guzel(int n, int enAz) { for (int dene = 0; dene < 5; dene++) { VZApp.I.SonsuzOyna(); yield return null; yield return null; var o = O; for (int k = 0; k < 9; k++) { while (o != null && !o.Hazir) yield return null; if (o == null || o.Bitti) break; var y = o.BotSonsuzYol(); if (y == null) break; if (k >= enAz && y.Length >= n) { yield return new WaitForSecondsRealtime(1.2f); o.OrnekSec(); Debug.Log("GUZEL|" + dene + "|" + k + "|" + y.Length); yield break; } yield return o.StartCoroutine(o.BotUc(y, 0)); } } }
        static IEnumerator Uc(int n, float adim) { var o = O; for (int i = 0; i < n && o != null && !o.Bitti; i++) { while (o != null && !o.Hazir) yield return null; if (o == null) yield break; int[] y; if (o.sonsuz) y = o.BotSonsuzYol(); else { y = o.IpucuBul(out _); } if (y == null) yield break; yield return o.StartCoroutine(o.BotUc(y, adim)); } }
        // cizilen ucgen/orgu dokumu (bellek ve basarim denetimi)
        static void Say() { long u = 0; int r = 0; foreach (var m in FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None)) { if (!m.enabled || !m.gameObject.activeInHierarchy) continue; var f = m.GetComponent<MeshFilter>(); if (f == null || f.sharedMesh == null) continue; r++; u += f.sharedMesh.GetIndexCount(0) / 3; } Debug.Log("SAY|cizici " + r + "|ucgen " + u + "|orgu " + Resources.FindObjectsOfTypeAll<Mesh>().Length + "|malzeme " + Resources.FindObjectsOfTypeAll<Material>().Length + "|doku " + Resources.FindObjectsOfTypeAll<Texture2D>().Length + "|bellek " + (UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() >> 20) + "MB"); }
        static void Kapat() { foreach (Transform c in VZApp.I.ModalRoot) Destroy(c.gameObject); }
    }
}
