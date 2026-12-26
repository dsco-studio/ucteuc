using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MisafirGeliyor
{
    // Misafir: haciyatmaz bicimli kisi. Kapidan girer, zipir zipir halinin ortasina gelir, saga sola bakar, yorumunu soyler.
    public class MGMisafirG : MonoBehaviour
    {
        public static readonly string[] Kisiler = { "kaynana", "teyze", "amca", "cocuk" }; Transform g; float sal, salG, yon, yonH; Vector3 yer;
        public static MGMisafirG Koy(Transform ust, string ad, Vector3 p, float yon) { var o = new GameObject("Misafir"); o.transform.SetParent(ust, false); var m = o.AddComponent<MGMisafirG>(); m.yer = p; m.yon = m.yonH = yon; m.g = MGModel.Koy(o.transform, "k_" + ad, Vector3.zero).transform; m.Uygula(0); return m; }
        void Uygula(float y) { transform.localPosition = yer + new Vector3(0, y, 0); transform.localRotation = Quaternion.Euler(0, yon, 0) * Quaternion.Euler(0, 0, Mathf.Sin(sal) * salG); }
        void Update() { float dt = MGTime.Dt; sal += dt * 8.5f; salG = Mathf.MoveTowards(salG, 1.6f, dt * 14); yon = Mathf.LerpAngle(yon, yonH, 1 - Mathf.Exp(-dt * 7)); if (!zip) Uygula(0); }
        bool zip; public IEnumerator Zipla(Vector3 h, int n, float sure)
        {
            zip = true; var a = yer; for (int i = 0; i < n; i++) { var b = Vector3.Lerp(a, h, (i + 1f) / n); var o = yer; var d = b - o; if (d.sqrMagnitude > .01f) yonH = Mathf.Atan2(-d.x, -d.z) * Mathf.Rad2Deg; MGAudio.Hop(); for (float t = 0; t < 1; t += MGTime.Dt / sure) { yer = Vector3.Lerp(o, b, t); float k = Mathf.Sin(t * Mathf.PI); g.localScale = new Vector3(1 - .05f * k, 1 + .07f * k, 1 - .05f * k); Uygula(k * .62f); yield return null; } yer = b; g.localScale = Vector3.one; salG = 9; MGEfekt.Toz(transform.position, 2, .4f); } zip = false;
        }
        public void Bak(float a) => yonH = a; public void Salla(float g) => salG = Mathf.Max(salG, g);

        // bolum sonu sahnesi
        public static IEnumerator Gel(MGOyun O)
        {
            int k = MGBolumler.Misafir(O.n); var kok = MGDunya.I.Kok; MGAudio.Zil(); yield return MGTime.Wait(.55f); var m = Koy(kok, Kisiler[k], new Vector3(MGDuzen.KapiX, 0, MGDuzen.DuvarZ + .4f), 0); m.transform.localScale = Vector3.one * .98f; O.Oda.KapiAc(true); MGAudio.KapiSes(); yield return MGTime.Wait(.30f);
            yield return m.Zipla(new Vector3(MGDuzen.KapiX, 0, MGDuzen.DuvarZ - 1.4f), 2, .24f); yield return m.Zipla(new Vector3(.25f, 0, -.9f), 4, .26f); m.Bak(38); yield return MGTime.Wait(.42f); m.Bak(-38); yield return MGTime.Wait(.42f); m.Bak(0); yield return MGTime.Wait(.18f); m.Salla(10); MGAudio.Konus(k);
            // yorum balonu
            var hu = MGApp.I.Oyun != null ? MGApp.I.Oyun.transform : null; if (hu == null) yield break; int say = 6; string s = MGLoc.T("yorum." + Kisiler[k] + (O.n * 7 + k) % say); var im = MGUI.Img(hu, "ui_balon", Vector2.zero, new Vector2(700, 240), null, Vector2.zero); im.name = "Yorum"; MGUI.Img(im.transform, "ui_balon_kuyruk", new Vector2(-10, -122), new Vector2(80, 64)); MGUI.Sigdir(MGUI.Txt(im.transform, s, 44, MGRenk.Lacivert, new Vector2(0, 5), new Vector2(600, 180), false), 26);
            var y = MGSutun.Yer(MGDunya.I.Ekrana(new Vector3(.25f, 2.6f, -.9f)), MGApp.I.Tuval.scaleFactor); im.rectTransform.anchoredPosition = y + new Vector2(0, 190); yield return MGAnim.Pop(im.transform, .3f, .5f); bool gec = false; var b = MGUI.Img(hu, "px", Vector2.zero, Vector2.zero, new Color(0, 0, 0, 0), null, true); MGUI.Doldur(b.rectTransform); b.gameObject.AddComponent<Button>().onClick.AddListener(() => gec = true); for (float t = 0; t < 2.3f && !gec; t += MGTime.Dt) { if (t > .5f && t < .5f + MGTime.Dt * 1.5f) m.Salla(6); yield return null; } if (b != null) Destroy(b.gameObject);
        }
    }
}
