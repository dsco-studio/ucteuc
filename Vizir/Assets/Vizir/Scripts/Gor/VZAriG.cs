using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Vizir
{
    // 3B ari (Vizir ve koyluler). Kanat, kafa, kol, goz kirpma, anten: hepsi VZAri/VZKanat golgelendiricisinde, burada yalniz acilar verilir.
    public class VZAriG : MonoBehaviour
    {
        static readonly int iBas = Shader.PropertyToID("uBas"), iKol = Shader.PropertyToID("uKol"), iYuz = Shader.PropertyToID("uYuz"), iGov = Shader.PropertyToID("uGov"), iKan = Shader.PropertyToID("uKan");
        public Transform T; Material mg, mk; public string Ad; public float Olcek = 1, Yatik = 34;           // Yatik: yuzu kameraya donsun diye geriye yatma
        public Vector3 Hedef; public bool Ucuyor;                                                           // govde ortasinin dunyadaki yeri
        Vector3 yer, hiz; bool ilk = true; float faz, kirpT, kirp, kan, ruhM, ruhU, yaw, roll, pit, kolS, kolG, kafaX, kafaY, kafaZ, bakT, bakY, bakX, zip = 1, zipV, tut; int sallaN; float sallaT, sevT, uzT, selT, gor = 1, gorH = 1;
        const float OrtaY = 1.35f;

        public static VZAriG Kur(Transform ust, string model, float olcek)
        {
            var t = VZModel.Bos(model, ust); var a = t.gameObject.AddComponent<VZAriG>(); a.T = t; a.Ad = model; a.Olcek = olcek; a.mg = VZModel.Malzeme("VZAri"); a.mg.SetColor("uTon", Color.white); a.mk = VZModel.Malzeme("VZKanat", 3050); a.mk.SetColor("uTon", Color.white);
            VZModel.Koy(t, "Govde", VZModel.Orgu(model), a.mg); VZModel.Koy(t, "Kanat", VZModel.Orgu("kanatlar"), a.mk); a.faz = UnityEngine.Random.value * 20; a.kirpT = UnityEngine.Random.Range(1f, 4f); a.bakT = UnityEngine.Random.Range(1f, 3f); a.selT = -1; return a;
        }
        void OnDestroy() { if (mg != null) Destroy(mg); if (mk != null) Destroy(mk); }

        public void Isinla(Vector3 p) { Hedef = yer = p; hiz = Vector3.zero; ilk = false; Uygula(0); }
        public void Sevin(float s = 1.6f) { sevT = Mathf.Max(sevT, s); uzT = 0; }
        public void Uzul(float s = 1.0f) { uzT = Mathf.Max(uzT, s); sevT = 0; }
        public void HayirDe() { sallaT = .55f; Uzul(1.1f); }                                                  // yanlis kelime: basini iki yana sallar
        public void Selam(float s = 1.4f) { selT = s; }
        public void Zipla(float g = 1) { zipV = -4.6f * g; }
        public void Gorun(float g) { gorH = g; } public bool Gizli => gor < .02f;
        public Vector3 Yer => yer;
        public bool Sakin => sevT <= 0 && uzT <= 0;

        void LateUpdate() { Uygula(Mathf.Min(VZTime.Dt, .05f)); }
        void Uygula(float dt)
        {
            if (ilk) { yer = Hedef; ilk = false; } var once = yer; yer = Hedef; if (dt > 0) hiz = Vector3.Lerp(hiz, (yer - once) / dt, 1 - Mathf.Exp(-16 * dt)); float t = VZTime.T + faz; bool sakin = VZSave.reduceMotion;
            sevT -= dt; uzT -= dt; sallaT -= dt; selT -= dt; ruhM = Mathf.MoveTowards(ruhM, sevT > 0 ? 1 : 0, dt * 9); ruhU = Mathf.MoveTowards(ruhU, uzT > 0 ? 1 : 0, dt * 9); gor = Mathf.MoveTowards(gor, gorH, dt * 3.4f);
            kirpT -= dt; if (kirpT <= 0) { kirpT = UnityEngine.Random.value < .2f ? .18f : UnityEngine.Random.Range(1.8f, 4.6f); kirp = 1; } kirp = Mathf.MoveTowards(kirp, 0, dt * 7);
            bakT -= dt; if (bakT <= 0) { bakT = UnityEngine.Random.Range(1.2f, 3.6f); bakY = UnityEngine.Random.Range(-.42f, .42f); bakX = UnityEngine.Random.Range(-.14f, .16f); if (UnityEngine.Random.value < .35f) bakY = bakX = 0; }
            float yon = Mathf.Clamp(hiz.x / (Olcek * 14f), -1, 1), hv = Mathf.Clamp01(hiz.magnitude / (Olcek * 14f)), f = 1 - Mathf.Exp(-10 * dt); yaw = Mathf.Lerp(yaw, -yon * 38, f); roll = Mathf.Lerp(roll, -yon * 24, f); pit = Mathf.Lerp(pit, hv * 12, f);
            // kanat: ucarken hizli, dururken yumusak
            kan += dt * Mathf.Lerp(46, 74, hv) * (sakin ? .45f : 1); float kc = Mathf.Sin(kan), gen = Mathf.Lerp(.42f, .62f, Mathf.Max(hv, ruhM)); if (sakin) gen *= .5f; mk.SetVector(iKan, new Vector4(.22f + kc * gen, -.20f + Mathf.Sin(kan - .7f) * gen * .8f, .12f, 0));
            // kafa: hareketin tersine kalir, bakinir; yanlista iki yana sallanir
            float sl = sallaT > 0 ? Mathf.Sin((.55f - sallaT) * 34) * .55f * Mathf.Clamp01(sallaT * 4) : 0; kafaY = Mathf.Lerp(kafaY, Sakin ? bakY * (1 - hv) : 0, 1 - Mathf.Exp(-6 * dt)); kafaX = Mathf.Lerp(kafaX, uzT > 0 ? -.20f : bakX * (1 - hv), 1 - Mathf.Exp(-6 * dt)); kafaZ = Mathf.Lerp(kafaZ, sevT > 0 ? Mathf.Sin(t * 9) * .16f : -yon * .16f + Mathf.Sin(t * 1.3f) * .05f, 1 - Mathf.Exp(-9 * dt));
            mg.SetVector(iBas, new Vector4(kafaX, kafaY + sl, kafaZ, sakin ? .3f : 1)); float kh = selT > 0 ? -.20f + Mathf.Sin(t * 12) * .27f : sevT > 0 ? -.04f + Mathf.Sin(t * 14) * .28f : Mathf.Sin(t * 1.9f) * .12f - .75f * (1 - hv) - .1f; kolS = Mathf.Lerp(kolS, kh, 1 - Mathf.Exp(-12 * dt)); kolG = Mathf.Lerp(kolG, sevT > 0 ? (Ad == "ari" || Ad == "ari_kralice" || Ad == "ari_bebek" || Ad == "ari_nine" ? 1.7f : .45f) + Mathf.Sin(t * 14) * .3f : Mathf.Sin(t * 1.7f + 1) * .10f, 1 - Mathf.Exp(-10 * dt));
            mg.SetVector(iKol, new Vector4(-kolS, kolG, Mathf.Sin(t * 3.1f) * .12f, .18f + hv * .5f)); mg.SetVector(iYuz, new Vector4(ruhM, ruhM > .5f ? 0 : Mathf.Sin(Mathf.Clamp01(kirp) * Mathf.PI), ruhU, 0));
            // esneme (zipla)
            if (dt > 0) { zipV += ((1 - zip) * 260 - zipV * 15) * dt; zip += zipV * dt; zip = Mathf.Clamp(zip, .6f, 1.4f); } float ys = zip, xs = 1 / Mathf.Sqrt(Mathf.Max(.4f, zip)); mg.SetVector(iGov, new Vector4(ys, xs, 0, 0));
            float o = Olcek * Mathf.Max(.0001f, VZAnim.OutBack(gor, 1.2f)); if (gor <= 0) o = .0001f; var q = Quaternion.AngleAxis(Yatik, Vector3.right) * Quaternion.Euler(pit, yaw, roll); T.localScale = new Vector3(o, o, o); T.localRotation = q; T.position = yer - q * new Vector3(0, OrtaY * o, 0);
        }
    }

    // ---------------- koyluler: evlerin onunde dolasir, kapidan girer cikar, kelime olunca sevinir ----------------
    public class VZKoylu : MonoBehaviour
    {
        public VZAriG Ari; public Vector3 Yuva; public Func<Vector3> Kapi; public Func<Vector3> Gez; public float Kat = 1; float bekle, faz; bool isi; Coroutine co;
        public static VZKoylu Kur(Transform ust, string model, float olcek, Vector3 yuva, float gec) { var a = VZAriG.Kur(ust, model, olcek); var k = a.gameObject.AddComponent<VZKoylu>(); k.Ari = a; k.Yuva = yuva; k.faz = UnityEngine.Random.value * 9; k.bekle = gec; a.Isinla(yuva); return k; }
        Vector3 Salin(Vector3 p) { if (VZSave.reduceMotion) return p; float t = VZTime.T + faz; return p + new Vector3(Mathf.Sin(t * 1.1f) * .07f, Mathf.Sin(t * 2.3f) * .06f, Mathf.Cos(t * .9f) * .04f) * Kat; }
        static readonly List<VZKoylu> hepsi = new List<VZKoylu>(); void OnEnable() => hepsi.Add(this); void OnDisable() => hepsi.Remove(this);
        // ust uste durmasinlar: yakin duran komsudan yana kayar
        void Ayril(float dt) { foreach (var o in hepsi) { if (o == this || o.transform.parent != transform.parent) continue; var d = yer - o.Ari.Hedef; if (Mathf.Abs(d.y) > 1.6f * Kat) continue; d.y = 0; d.z *= .4f; float m = 2.35f * Ari.Olcek, u = d.magnitude; if (u < m) yer += (u < .02f ? Vector3.right * (faz > 4.5f ? 1 : -1) : d / u) * (m - u) * Mathf.Min(1, dt * 5); } yer.x = Mathf.Clamp(yer.x, Yuva.x - 1.7f * Kat, Yuva.x + 1.7f * Kat); }
        // gidilecek yer: oteki koylulerin durdugu (ya da gittigi) yerlerden uzak olan
        Vector3 BosYer(Func<Vector3> f) { Vector3 en = Yuva; float eu = -1; for (int i = 0; i < 6; i++) { var h = f(); float u = 99; foreach (var o in hepsi) if (o != this && o.transform.parent == transform.parent) { var d = h - o.yer; d.y *= .3f; u = Mathf.Min(u, d.magnitude); } if (u > eu) { eu = u; en = h; } } return en; }
        Vector3 yer; bool var; void Start() { yer = Yuva; var = true; }
        void Update()
        {
            if (!var) return; if (!isi) { if (!VZSave.reduceMotion) Ayril(VZTime.Dt); Ari.Hedef = Salin(yer); } if (isi || VZSave.reduceMotion) return; bekle -= VZTime.Dt; if (bekle > 0) return;
            float r = UnityEngine.Random.value; bekle = UnityEngine.Random.Range(2.6f, 6.5f); if (r < .30f && Kapi != null) co = StartCoroutine(Eve()); else if (r < .62f) co = StartCoroutine(Git(Gez != null && r < .5f ? BosYer(Gez) : Yuva)); else if (r < .85f) Ari.Selam(); else { Ari.Zipla(.8f); Ari.Sevin(.9f); }
        }
        IEnumerator Yol(Vector3 h, float hiz = 3.2f)
        {
            var a = Ari.Hedef; float u = Vector3.Distance(a, h), s = Mathf.Clamp(u / (hiz * Kat), .35f, 1.8f), yay = Mathf.Min(.9f, u * .22f); for (float t = 0; t < 1; t += VZTime.Dt / s) { float e = VZAnim.InOutCubic(t); Ari.Hedef = Vector3.Lerp(a, h, e) + Vector3.up * Mathf.Sin(e * Mathf.PI) * yay; yield return null; } Ari.Hedef = h;
        }
        IEnumerator Git(Vector3 h) { isi = true; yer = h; yield return Yol(h); isi = false; }
        IEnumerator Eve()
        {
            isi = true; var k = Kapi(); yield return Yol(k + new Vector3(0, .25f, -.75f) * Kat); yield return Yol(k, 2.2f); Ari.Gorun(0); yield return new WaitForSeconds(UnityEngine.Random.Range(1.6f, 4f)); Ari.Gorun(1); yield return Yol(k + new Vector3(0, .35f, -.9f) * Kat, 2.4f); Ari.Selam(1.1f); yield return new WaitForSeconds(.8f); yield return Yol(Yuva); yer = Yuva; isi = false;
        }
        public void Sevin(float s) { Ari.Gorun(1); Ari.Sevin(s); Ari.Zipla(1.1f); }
    }
}
