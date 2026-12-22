using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace PatiVapuru
{
    // Vapur gorseli: govde + yolcular; halka uzerindeki hareketi u (yol boyu uzaklik) ile surer.
    public class PVVapurG : MonoBehaviour
    {
        public const float SIRA = .50f, YAN = .275f, GZ = .68f, KediOlcek = .57f; public Vapur V; public Transform Ic; MeshRenderer govde; public float Boy; public bool ortulu, yolda, ziplayan, bekliyor, gorundu, kalkista; public PVEtiket etiket; public float sallan; float faz, duman; int yolcu;
        public static float BoyOf(int kap) => kap / 2 * SIRA + 1.62f;
        public static PVVapurG Koy(Transform ust, Vapur v, Vector3 yer, bool ortulu)
        {
            var g = new GameObject("Vapur"); g.transform.SetParent(ust, false); g.transform.localPosition = yer; var s = g.AddComponent<PVVapurG>(); s.V = v; s.Boy = BoyOf(v.kap); s.ortulu = ortulu; s.faz = UnityEngine.Random.value * 9; var ic = new GameObject("Ic"); ic.transform.SetParent(g.transform, false); s.Ic = ic.transform; s.Giydir(); return s;
        }
        Material Mal() { float v = soluk ? -.17f : 0; return ortulu ? PVModel.Malzeme(Color.white, null, 0, 0, v) : V.cift ? PVModel.Malzeme(PVPalet.Renk[V.renk], PVPalet.Renk[V.renk2], 0, 0, v) : PVModel.Malzeme(PVPalet.Renk[V.renk], null, 0, 0, v); }
        void Giydir()
        {
            if (govde != null) Destroy(govde.gameObject);
            govde = PVModel.Koy(Ic, (ortulu ? "ortu" : "vapur") + V.kap, Vector3.zero, 0, 1, Mal());
        }
        bool soluk; public void Soluk(bool v) { if (soluk == v) return; soluk = v; govde.sharedMaterial = Mal(); }   // sirada arkada bekleyen: hafif golgede
        public void OrtuAc()
        {
            if (!ortulu) return; ortulu = false; EtiketYaz(); var eski = govde.transform; govde = null; Giydir(); eski.SetParent(transform.parent, true); StartCoroutine(Uc(eski)); StartCoroutine(PVAnim.Punch(Ic, .16f, .35f)); PVEfekt.Pirilti(transform.position + Vector3.up * .6f, 8, Color.white, .8f); PVAudio.Play("sfx_ac", .6f);
        }
        IEnumerator Uc(Transform t) { Vector3 a = t.position; yield return PVAnim.Run(.5f, k => { t.position = a + new Vector3(k * k * 2.2f, Mathf.Sin(k * 1.8f) * 1.9f, k * .6f); t.rotation = Quaternion.Euler(k * 70, k * 40, -k * 60); t.localScale = Vector3.one * (1 - k * k); }); Destroy(t.gameObject); }

        // siradaki bos koltuk. iki renklide sol yari renk1, sag yari renk2; arkadan one dolar
        public Vector3 Koltuk(int renk, int sira)
        {
            float a = -Boy / 2, y0 = a + .36f + SIRA / 2; if (V.cift) return new Vector3(renk == V.renk2 ? YAN : -YAN, GZ, y0 + sira * SIRA); return new Vector3(sira % 2 == 0 ? -YAN : YAN, GZ, y0 + sira / 2 * SIRA);
        }
        int dA, dB; public Vector3 YeniKoltuk(int renk) { if (V.cift && renk == V.renk2) return Koltuk(renk, dB++); return Koltuk(renk, dA++); }
        public int GorunenBos => V.kap - dA - dB;
        public void HazirDoldur(Vapur v) { for (int i = 0; i < v.dolu; i++) YolcuKoy(v.renk); for (int i = 0; i < v.dolu2; i++) YolcuKoy(v.renk2); }
        void YolcuKoy(int r) { var k = PVKediG.Koy(Ic, YeniKoltuk(r), r, 0, UnityEngine.Random.Range(-14f, 14f), KediOlcek); k.bindi = true; }

        public void EtiketYaz() { if (etiket == null) return; etiket.Yaz(ortulu ? "?" : GorunenBos.ToString()); etiket.Bagla(Ic, new Vector3(0, .50f, Boy / 2 - .17f)); }
        void OnDestroy() { if (etiket != null) Destroy(etiket.gameObject); }

        // ---- yol ----
        public class Yol { public List<Vector3> n = new List<Vector3>(); public float boy; const float A = .08f;
            public static Yol Yap(float r, params Vector3[] k)
            {   // koseleri yuvarlatilmis cizgi, esit aralikli ornekler
                var ham = new List<Vector3> { k[0] }; for (int i = 1; i < k.Length - 1; i++) { Vector3 a = (k[i - 1] - k[i]).normalized, b = (k[i + 1] - k[i]).normalized; Vector3 p = k[i] + a * r, q = k[i] + b * r; for (int j = 0; j <= 14; j++) { float t = j / 14f; ham.Add(Vector3.Lerp(Vector3.Lerp(p, k[i], t), Vector3.Lerp(k[i], q, t), t)); } } ham.Add(k[k.Length - 1]);
                var y = new Yol(); float kal = 0; y.n.Add(ham[0]); for (int i = 1; i < ham.Count; i++) { float d = Vector3.Distance(ham[i - 1], ham[i]), s = A - kal; while (s <= d) { y.n.Add(Vector3.Lerp(ham[i - 1], ham[i], s / d)); s += A; } kal = d - (s - A); } y.boy = (y.n.Count - 1) * A; return y;
            }
            public Vector3 Al(float u) { float f = Mathf.Clamp(u / A, 0, n.Count - 1.001f); int i = (int)f; return Vector3.Lerp(n[i], n[i + 1], f - i); } }
        public Yol yol; public float u, hiz, dur; public PVVapurG on; public const float EnHiz = 7.6f, Ivme = 26f;
        int sefer, onSefer;   // ondeki vapur yeniden kalkarsa artik ondeki sayilmaz
        public void YolaKoy(Yol y, PVVapurG onde) { yol = y; u = 0; hiz = 2; on = onde == this ? null : onde; onSefer = on != null ? on.sefer : 0; sefer++; yolda = true; dur = y.boy; }
        public float ayrik = 1e9f;   // dolu vapur bu noktadan sonra halkadan ayrilir
        float Onum()
        {   // halkada onumde kalan ilk vapur (ayrilan ya da baglanan atlanir)
            var x = on; int xs = onSefer; for (int i = 0; i < 12 && !(x is null); i++) { if (x.sefer != xs) break; if (x != null && x.yolda && x.u < x.ayrik) return x.u - (x.Boy + Boy) / 2 - .22f; xs = x.onSefer; x = x.on; } return 1e9f;
        }
        void Ilerle(float dt)   // kucuk adimlar: dusuk kare hizinda da ayni hareket
        {
            float h = Mathf.Min(dur, Onum()); float kal = h - u; float vmax = kal <= 0 ? 0 : Mathf.Min(EnHiz * (V.Tam ? 1.35f : 1), Mathf.Sqrt(2 * Ivme * kal)); hiz = Mathf.MoveTowards(hiz, vmax, (vmax < hiz ? Ivme * 1.6f : Ivme * .7f) * dt); if (kal > 0) u = Mathf.Min(h, u + hiz * dt); else hiz = 0;
        }
        void Update()
        {
            float dt = PVTime.Dt, T = PVTime.T * 1.6f + faz; bool sakin = PVSave.reduceMotion;
            if (yolda)
            {
                for (int ad = 0; ad < 12 && dt > 0; ad++, dt -= .04f) Ilerle(Mathf.Min(dt, .04f)); dt = PVTime.Dt;
                var p = yol.Al(u); var ile = yol.Al(u + .34f) - yol.Al(Mathf.Max(0, u - .34f)); transform.position = p; if (ile.sqrMagnitude > .001f) { var q = Quaternion.LookRotation(ile); float don = Mathf.DeltaAngle(transform.eulerAngles.y, q.eulerAngles.y); transform.rotation = q; yat = Mathf.Lerp(yat, Mathf.Clamp(-don * 5, -11, 11), .2f); }
                iz -= hiz * dt; if (iz < 0 && hiz > .6f) { iz = .30f; var ar = transform.position - transform.forward * (Boy / 2 - .2f); PVEfekt.Yer(ar + transform.right * UnityEngine.Random.Range(-.25f, .25f), PVEfekt.Goz.Nokta, .55f, 1.25f, 1.0f, new Color(.70f, .96f, 1, .42f)); if (!sakin) { var bo = transform.position + transform.forward * (Boy / 2 - .55f); PVEfekt.Yer(bo + transform.right * .62f, PVEfekt.Goz.Nokta, .22f, .75f, .55f, new Color(.70f, .96f, 1, .5f)); PVEfekt.Yer(bo - transform.right * .62f, PVEfekt.Goz.Nokta, .22f, .75f, .55f, new Color(.70f, .96f, 1, .5f)); } }
                duman -= dt; if (duman < 0 && !sakin) { duman = V.Tam ? .09f : .26f; PVEfekt.Duman(Ic.TransformPoint(new Vector3(0, 1.25f, Boy / 2 - .98f)), V.Tam ? 1.25f : .8f); }
            }
            else yat = Mathf.Lerp(yat, 0, .1f);
            if (PVSave.renkKoru && !ortulu && PVApp.I.Oyun != null) { PVEfekt.Isaret(Ic.TransformPoint(new Vector3(V.cift ? -.26f : 0, 1.0f, Boy / 2 - 1.25f)), .42f, PVRenk.Lacivert, PVPalet.Isaret[V.renk]); if (V.cift) PVEfekt.Isaret(Ic.TransformPoint(new Vector3(.26f, 1.0f, Boy / 2 - 1.25f)), .42f, PVRenk.Lacivert, PVPalet.Isaret[V.renk2]); }
            if (!ziplayan) { float g = sakin ? .2f : 1; Ic.localPosition = new Vector3(0, Mathf.Sin(T) * .03f * g, 0); Ic.localRotation = Quaternion.Euler(Mathf.Sin(T * .77f) * 1.3f * g - Mathf.Clamp(hiz, 0, 8) * .35f, 0, Mathf.Cos(T * .9f) * 1.6f * g + yat + sallan); float ol = transform.localScale.x; PVEfekt.Izle(transform.position + Vector3.up * .012f, 1.36f * 1.32f * ol, Boy * 1.20f * ol, transform.eulerAngles.y, new Color(.66f, .95f, 1, .26f), PVEfekt.Goz.Kare); }
        }
        float yat, iz;

        // sudan ziplayip baska yere dalma
        public IEnumerator Zipla(Vector3 h, float aci, float hedefOlcek = 1, float sure = .42f, float yuk = 2.1f)
        {
            ziplayan = true; yolda = false; hiz = 0; float ol0 = transform.localScale.x; Vector3 a = transform.position; Quaternion q0 = transform.rotation, q1 = Quaternion.Euler(0, aci, 0); PVEfekt.Sicrama(a, .7f); PVAudio.Zipla();
            Quaternion ic0 = Ic.localRotation; yield return PVAnim.Run(.08f, k => Ic.localScale = new Vector3(1 + .08f * k, 1 - .16f * k, 1 + .05f * k));
            float yon = Mathf.Sign(h.z - a.z + .001f); yield return PVAnim.Run(sure, k => { float e = k; transform.position = Vector3.Lerp(a, h, e) + Vector3.up * 4 * e * (1 - e) * yuk; transform.rotation = Quaternion.Slerp(q0, q1, PVAnim.InOutCubic(k)); transform.localScale = Vector3.one * Mathf.Lerp(ol0, hedefOlcek, k); Ic.localRotation = Quaternion.Slerp(ic0, Quaternion.identity, k * 3) * Quaternion.Euler(-Mathf.Cos(k * Mathf.PI) * 22 * yon * (Mathf.Abs(aci) < 90 ? 1 : -1), 0, 0); float s = Mathf.Sin(k * Mathf.PI); Ic.localScale = new Vector3(1 - .05f * s, 1 + .10f * s, 1); });
            transform.position = h; transform.rotation = q1; ziplayan = false; PVEfekt.Sicrama(h, 1); PVAudio.Suya(); PVHaptics.Play(PVHaptics.Kind.Medium);
            yield return PVAnim.Run(.26f, k => { float s = Mathf.Sin(k * Mathf.PI) * (1 - k); Ic.localScale = new Vector3(1 + .16f * s, 1 - .30f * s, 1 + .10f * s); }); Ic.localScale = Vector3.one;
        }
        public void Titre() { StartCoroutine(TitreC()); }
        IEnumerator TitreC() { yield return PVAnim.Run(.35f, k => sallan = Mathf.Sin(k * 26) * 9 * (1 - k)); sallan = 0; }
        public void Kay(Vector3 h, float s = .32f) { StartCoroutine(KayC(h, s)); }
        public bool Icinde(Vector3 p) { var q = transform.InverseTransformPoint(p); return Mathf.Abs(q.x) < .86f && Mathf.Abs(q.z) < Boy / 2 + .12f; }
        int surum; IEnumerator KayC(Vector3 h, float s) { int b = ++surum; var a = transform.localPosition; yield return PVAnim.Run(s, k => { if (!yolda && !ziplayan && surum == b) transform.localPosition = Vector3.LerpUnclamped(a, h, PVAnim.OutBack(k, 1.1f)); }); }
    }
}
