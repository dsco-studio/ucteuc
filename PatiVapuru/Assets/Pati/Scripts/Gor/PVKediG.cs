using System;
using System.Collections;
using UnityEngine;

namespace PatiVapuru
{
    // Tek kedi gorseli. tur: 0 normal, 1 semsiyeli (rengi gizli), 2 uykucu, 3-4 kardes (ayni ponponlu bere)
    public class PVKediG : MonoBehaviour
    {
        public int renk, tur, mutlak; public bool gizli, uyuyor, bindi; MeshRenderer g, bere; Transform sems; float zz; Coroutine hareket; public float taban; public float olcek = .76f; bool gorunur = true;
        public static PVKediG Koy(Transform ust, Vector3 yer, int renk, int tur, float aci, float olcek = .76f)
        {
            var go = new GameObject("Kedi"); var t = go.transform; t.SetParent(ust, false); t.localPosition = yer; t.localRotation = Quaternion.Euler(0, aci, 0); var k = go.AddComponent<PVKediG>(); k.renk = renk; k.tur = tur; k.taban = aci; k.olcek = olcek; t.localScale = Vector3.one * olcek;
            k.gizli = tur == 1; k.uyuyor = tur == 2; k.g = PVModel.Koy(t, k.uyuyor ? "kedi_uyku" : "kedi", Vector3.zero, 0, 1, k.Mal()); if (k.uyuyor) k.g.transform.localRotation = Quaternion.Euler(0, -aci, 0);
            if (k.gizli) { k.sems = PVModel.Koy(t, "semsiye", new Vector3(.16f, .20f, -.02f), UnityEngine.Random.Range(0, 45), .80f).transform; k.sems.localRotation = Quaternion.Euler(6, UnityEngine.Random.Range(0, 45), -8); }
            if (tur >= 3) { k.bere = PVModel.Koy(t, "bere", new Vector3(0, .985f, -.03f), 0, 1.12f); k.bere.transform.localRotation = Quaternion.Euler(-8, 0, 0); }
            return k;
        }
        // Kaptan Tekir: ince model + sapka
        public void KaptanYap() { Destroy(g.gameObject); g = PVModel.Koy(transform, "kedi_hd", Vector3.zero, 0, 1, PVModel.Malzeme(PVPalet.Tekir, null, .022f, 0, 0, true)); PVModel.Koy(transform, "sapka", new Vector3(0, .93f, -.03f), 0, 1.25f).transform.localRotation = Quaternion.Euler(-6, 0, 7); }
        Material Mal() => PVModel.Malzeme(gizli ? PVPalet.Gizli : PVPalet.Renk[renk], null, uyuyor ? .02f : .022f, 0, 0, !uyuyor);
        public bool Gorunuyor => gorunur;
        public void Gorun(bool v) { if (gorunur == v) return; gorunur = v; g.enabled = v; if (sems != null) sems.GetComponent<Renderer>().enabled = v; if (bere != null) bere.enabled = v; }
        void Update()
        {
            if (bindi || !gorunur) return; var p = transform.position; PVEfekt.Izle(new Vector3(p.x, taban0 + .012f, p.z), .66f * olcek / .76f, .52f * olcek / .76f, 0, new Color(.16f, .10f, .22f, .30f), PVEfekt.Goz.Nokta);
            if (PVSave.renkKoru && !gizli && PVApp.I.Oyun != null) PVEfekt.Isaret(p + new Vector3(0, uyuyor ? .62f : 1.0f, 0), .36f, PVRenk.Lacivert, PVPalet.Isaret[renk]);
            if (uyuyor) { zz -= Mathf.Min(PVTime.Dt, .05f); if (zz < 0) { zz = 1.1f; PVEfekt.Hava(p + new Vector3(.1f, .45f, 0), new Vector3(.18f, .5f, 0), PVEfekt.Goz.Z, .12f, .27f, 1.5f, PVRenk.H("3B5B9A")); } }
        }
        public float taban0 = .305f;
        void Tek(IEnumerator e) { if (hareket != null) StopCoroutine(hareket); hareket = StartCoroutine(e); }

        // yerinde ziplayarak yeni noktaya (kuyruk ilerlemesi)
        public void Ilerle(Vector3 hedef, float gecik) => Tek(IlerleC(hedef, gecik));
        IEnumerator IlerleC(Vector3 h, float gec)
        {
            if (gec > 0) yield return PVTime.Wait(gec); var t = transform; Vector3 a = t.localPosition; if (uyuyor) { yield return PVAnim.Run(.22f, k => t.localPosition = Vector3.Lerp(a, h, PVAnim.InOutCubic(k))); yield break; }
            float s = Mathf.Clamp(Vector3.Distance(a, h) * .32f, .15f, .3f); yield return PVAnim.Run(s, k => { t.localPosition = Vector3.Lerp(a, h, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * .16f; Ez(1 + Mathf.Sin(k * Mathf.PI) * .10f); }); yield return Yaylan(.10f, .16f);
        }
        void Ez(float y) => transform.localScale = new Vector3(olcek * (1.5f - y * .5f), olcek * y, olcek * (1.5f - y * .5f));
        IEnumerator Yaylan(float m, float s) { yield return PVAnim.Run(s, k => Ez(1 - m * Mathf.Sin(k * Mathf.PI))); Ez(1); }
        public void Hopla(float y = .22f) => Tek(HoplaC(y));
        IEnumerator HoplaC(float y) { var t = transform; var a = t.localPosition; a.y = taban0 + (t.parent != null ? 0 : 0); yield return PVAnim.Run(.26f, k => { t.localPosition = a + Vector3.up * Mathf.Sin(k * Mathf.PI) * y; Ez(1 + Mathf.Sin(k * Mathf.PI) * .08f); }); yield return Yaylan(.12f, .15f); }

        // vapurdaki koltuga atlama; hedef vapurla birlikte hareket edebilir
        public IEnumerator Bin(PVVapurG v, Vector3 koltuk, Action inince, float sure = .30f, float yuk = .95f)
        {
            if (hareket != null) StopCoroutine(hareket); bindi = true; var t = transform; Vector3 a = t.position; Quaternion q0 = t.rotation; float o0 = olcek, o1 = PVVapurG.KediOlcek; float yan = v.transform.position.x > a.x ? 1 : -1;
            yield return PVAnim.Run(.07f, k => Ez(1 - .20f * k));
            t.SetParent(v.Ic, true);
            yield return PVAnim.Run(sure, k =>
            {
                var h = v.Ic.TransformPoint(koltuk); float y = 4 * k * (1 - k) * yuk; t.position = Vector3.LerpUnclamped(a, h, k) + Vector3.up * y; olcek = Mathf.Lerp(o0, o1, k); Ez(1 + .14f * Mathf.Sin(k * Mathf.PI));
                t.rotation = Quaternion.Slerp(q0, Quaternion.Euler(0, UnityEngine.Random.Range(-1f, 1f), 0), k) * Quaternion.Euler(0, 0, -yan * Mathf.Sin(k * Mathf.PI) * 16);
            });
            t.localPosition = koltuk; olcek = o1; aciHedef = UnityEngine.Random.Range(-14f, 14f); inince?.Invoke(); yield return Yaylan(.26f, .18f);
        }
        float aciHedef; void LateUpdate() { if (bindi && transform.parent != null) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(0, aciHedef, 0), 1 - Mathf.Exp(-8 * PVTime.Dt)); }

        public void Sevin() { StartCoroutine(SevinC()); }
        IEnumerator SevinC() { var t = transform; var a = t.localPosition; yield return PVTime.Wait(UnityEngine.Random.Range(0, .18f)); for (int i = 0; i < 2; i++) yield return PVAnim.Run(.22f, k => { t.localPosition = a + Vector3.up * Mathf.Sin(k * Mathf.PI) * .20f; Ez(1 + Mathf.Sin(k * Mathf.PI) * .10f); }); t.localPosition = a; Ez(1); }

        // semsiyeyi kapat, rengini goster
        public void Ac()
        {
            if (!gizli) return; gizli = false; g.sharedMaterial = Mal(); var p = transform.position; PVEfekt.Pirilti(p + Vector3.up * .5f, 5, Color.white, .4f); if (sems != null) StartCoroutine(SemsC()); Hopla(.18f); PVAudio.Play("sfx_ac", .5f);
        }
        IEnumerator SemsC() { var s = sems; sems = null; s.SetParent(transform.parent, true); Vector3 a = s.position, o = s.localScale; yield return PVAnim.Run(.45f, k => { s.position = a + new Vector3(0, k * 1.5f, k * .4f); s.localScale = new Vector3(o.x * (1 - k), o.y, o.z * (1 - k)); s.Rotate(0, 700 * PVTime.Dt, 0); }); Destroy(s.gameObject); }
        public void Uyandir()
        {
            if (!uyuyor) return; uyuyor = false; Destroy(g.gameObject); g = PVModel.Koy(transform, "kedi", Vector3.zero, 0, 1, Mal()); PVEfekt.Pirilti(transform.position + Vector3.up * .5f, 4, PVRenk.H("FFE066"), .4f); Hopla(.4f);
        }
        public void Tasi(Vector3 yer) { if (hareket != null) StopCoroutine(hareket); transform.localPosition = yer; Ez(1); }
    }
}
