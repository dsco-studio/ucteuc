using System.Collections.Generic;
using UnityEngine;

namespace Vizir
{
    // 3B sahnenin parcaciklari: tek dinamik orgu, atlas Resources/Doku/parca (tools/art3/vz_parca.py). Kameraya donuk kareler.
    // Hareketi Azalt acikken sayilar dusurulur. parla: 1 = ekleyerek parlar (isik, pirilti).
    public class VZEfekt : MonoBehaviour
    {
        public static VZEfekt I;
        public enum Goz { Nokta, Halka, Damla, Pirilti, Tac, Toz, Konfeti, Kalp, Yildiz, Isik, Bocek, Duman, Mum, Polen, Kabarcik, Yaprak }
        struct P { public Vector3 p, v; public float t, omur, boy, boy2, aci, don, yer, sur, sal, taban, parla; public Color c; public byte goz; public bool uzan, uzun; }
        readonly List<P> l = new List<P>(600); Mesh m; Transform kam; readonly List<Vector3> v1 = new List<Vector3>(); readonly List<Color32> c1 = new List<Color32>(); readonly List<Vector3> u1 = new List<Vector3>(); readonly List<int> i1 = new List<int>(); const int Cok = 700;

        public static void Kur(Transform ust, Camera k)
        {
            var mal = VZModel.Malzeme("VZEfekt", 3100); mal.SetTexture("_Atlas", VZModel.Doku("parca")); var m = new Mesh { name = "Parca" }; m.MarkDynamic(); var r = VZModel.Koy(ust, "Efekt3", m, mal, false); r.receiveShadows = false; I = r.gameObject.AddComponent<VZEfekt>(); I.m = m; I.kam = k.transform;
        }
        public static float R(float a, float b) => Random.Range(a, b);
        static bool Az => VZSave.reduceMotion;
        public static void Temizle() { if (I != null) I.l.Clear(); }
        public static void At(Vector3 p, Vector3 v, Goz g, float boy, float boy2, float omur, Color c, float yer = 0, float don = 0, float sur = 0, float sal = 0, bool uzan = false, float parla = 0, float taban = -99)
        {
            if (I == null || I.l.Count >= Cok) return; I.l.Add(new P { p = p, v = v, goz = (byte)g, boy = boy, boy2 = boy2, omur = omur, c = c, yer = yer, don = don, sur = sur, sal = sal, uzan = uzan, aci = don != 0 ? R(0, 360) : 0, parla = parla, taban = taban });
        }
        static Vector3 Yon(float yukari) { float a = R(0, 6.283f); return new Vector3(Mathf.Cos(a), yukari, Mathf.Sin(a)); }
        // bal sicramasi: goze damla dusunce
        public static void BalSicra(Vector3 p, float o, int n) { if (Az) n = 1; for (int i = 0; i < n; i++) { var d = Yon(R(1.6f, 2.8f)); At(p + d * .05f * o, new Vector3(d.x * R(.6f, 1.3f), d.y, d.z * R(.6f, 1.3f)) * o * 1.5f, Goz.Damla, R(.16f, .28f) * o, .08f * o, R(.35f, .55f), Color.white, .8f, 0, .4f, 0, true, 0, p.y - .02f); } At(p + Vector3.up * .06f * o, Vector3.zero, Goz.Halka, .3f * o, 1.15f * o, .32f, new Color(1, .78f, .25f, .75f)); }
        public static void Tac(Vector3 p, float o, int n, params Color[] r) { if (Az) n = Mathf.Min(n, 3); for (int i = 0; i < n; i++) { var d = Yon(R(1.4f, 3.2f)); At(p, new Vector3(d.x * R(.5f, 1.6f), d.y, d.z * R(.5f, 1.6f)) * o * 1.5f, i % 5 == 4 ? Goz.Yaprak : Goz.Tac, R(.20f, .34f) * o, R(.14f, .2f) * o, R(.7f, 1.3f), r.Length > 0 ? r[i % r.Length] : Color.white, .42f, R(-300, 300), 1.2f, 1.2f); } }
        public static void MumKir(Vector3 p, float o) { int n = Az ? 3 : 9; for (int i = 0; i < n; i++) { var d = Yon(R(1.5f, 3.0f)); At(p + new Vector3(d.x, 0, d.z) * .22f * o, new Vector3(d.x * R(.5f, 1.5f), d.y, d.z * R(.5f, 1.5f)) * o * 1.6f, Goz.Mum, R(.22f, .40f) * o, .16f * o, R(.5f, .85f), Color.white, .85f, R(-420, 420), .3f); } }
        public static void Pirilti(Vector3 p, Color c, int n, float yay) { if (Az) n = (n + 1) / 2; for (int i = 0; i < n; i++) { var d = Yon(R(.5f, 1.6f)); At(p + d * R(0, yay * .5f), d * R(.4f, 1.2f), Goz.Pirilti, R(.28f, .55f), .05f, R(.45f, .9f), c, .10f, R(-120, 120), 2.0f, 0, false, .85f); } }
        public static void Isik(Vector3 p, float boy, Color c, float omur) => At(p, Vector3.zero, Goz.Isik, boy * .6f, boy, omur, c, 0, 0, 0, 0, false, .8f);
        public static void Halka(Vector3 p, float boy, Color c, float omur) => At(p, Vector3.zero, Goz.Halka, boy * .3f, boy, omur, c);
        public static void Kalp(Vector3 p, float o, int n) { if (Az) n = 1; for (int i = 0; i < n; i++) At(p + new Vector3(R(-.4f, .4f), R(0, .2f), 0) * o, new Vector3(R(-.3f, .3f), R(1.1f, 1.8f), 0) * o, Goz.Kalp, .18f * o, R(.30f, .44f) * o, R(.8f, 1.2f), VZRenk.H("F0486A"), 0, 0, .8f, .8f); }
        public static void Duman(Vector3 p, float o) => At(p, new Vector3(R(.05f, .16f), R(.35f, .5f), 0) * o, Goz.Duman, .16f * o, .62f * o, R(2.0f, 2.8f), new Color(1, 1, 1, .42f), 0, R(-16, 16), .15f, .22f);
        static readonly string[] KR = { "FF9EC4", "FFD75A", "8FD64A", "7CC9F2", "FFFFFF", "FF8A4C" };
        public static void Kutla(Vector3 p, float en, int n) { if (Az) n /= 4; for (int i = 0; i < n; i++) At(p + new Vector3(R(-en, en) * .5f, R(-.2f, .3f), R(-.4f, .4f)), new Vector3(R(-2.2f, 2.2f), R(5.5f, 10f), R(-1f, 1.6f)), i % 3 == 0 ? Goz.Tac : i % 7 == 0 ? Goz.Yildiz : Goz.Konfeti, R(.22f, .38f), .2f, R(1.5f, 2.5f), VZRenk.H(KR[Random.Range(0, KR.Length)]), .62f, R(-460, 460), .9f, .8f); }

        void LateUpdate()
        {
            float dt = Mathf.Min(VZTime.Dt, .05f); v1.Clear(); c1.Clear(); u1.Clear(); i1.Clear(); Vector3 kx = kam.right, ky = kam.up;
            for (int i = l.Count - 1; i >= 0; i--)
            {
                var p = l[i]; p.t += dt; if (p.t >= p.omur) { l[i] = l[l.Count - 1]; l.RemoveAt(l.Count - 1); continue; }
                float k = p.t / p.omur; if (p.yer != 0) p.v.y -= 9.5f * dt * p.yer; if (p.sur > 0) p.v *= Mathf.Max(0, 1 - p.sur * dt); p.p += p.v * dt; if (p.p.y < p.taban) { p.p.y = p.taban; p.v = Vector3.zero; } if (p.sal > 0) p.p.x += Mathf.Sin(p.t * 3.1f + i * 1.7f) * p.sal * dt; p.aci += p.don * dt; l[i] = p;
                var g = (Goz)p.goz; bool isik = g == Goz.Isik || g == Goz.Halka; float b = Mathf.Lerp(p.boy, p.boy2, isik ? 1 - (1 - k) * (1 - k) : k); var c = p.c; c.a *= isik ? 1 - k : g == Goz.Bocek ? Mathf.Clamp01(k * 4) * Mathf.Clamp01((1 - k) * 4) * (.55f + .45f * Mathf.Sin(p.t * 5 + i)) : Mathf.Clamp01((1 - k) * (g == Goz.Duman ? 1.5f : 3)) * Mathf.Clamp01(k * (g == Goz.Duman ? 5 : 14) + .05f);
                Vector3 x, y; float hx = Vector3.Dot(p.v, kx), hy = Vector3.Dot(p.v, ky); if (p.uzan && hx * hx + hy * hy > .01f) { float h = Mathf.Sqrt(hx * hx + hy * hy); y = (kx * hx + ky * hy) / h; x = (kx * hy - ky * hx) / h * .74f; y *= 1 + Mathf.Min(h * .10f, .7f); } else { float a = p.aci * Mathf.Deg2Rad, cs = Mathf.Cos(a), sn = Mathf.Sin(a); x = kx * cs + ky * sn; y = ky * cs - kx * sn; if (g == Goz.Konfeti || g == Goz.Tac || g == Goz.Mum || g == Goz.Yaprak) y *= Mathf.Abs(Mathf.Cos(p.t * 6 + i)) * .8f + .2f; }
                x *= b * .5f; y *= b * .5f; int o = v1.Count; v1.Add(p.p - x - y); v1.Add(p.p + x - y); v1.Add(p.p + x + y); v1.Add(p.p - x + y); Color32 q = c.linear; q.a = (byte)(c.a * 255); c1.Add(q); c1.Add(q); c1.Add(q); c1.Add(q);
                float ux = (p.goz % 4) / 4f, uy = 1 - (p.goz / 4 + 1) / 4f; const float e = .004f, w = .25f - 2 * e; u1.Add(new Vector3(ux + e, uy + e, p.parla)); u1.Add(new Vector3(ux + e + w, uy + e, p.parla)); u1.Add(new Vector3(ux + e + w, uy + e + w, p.parla)); u1.Add(new Vector3(ux + e, uy + e + w, p.parla)); i1.Add(o); i1.Add(o + 3); i1.Add(o + 2); i1.Add(o); i1.Add(o + 2); i1.Add(o + 1);
            }
            m.Clear(true); if (v1.Count > 0) { m.SetVertices(v1); m.SetColors(c1); m.SetUVs(0, u1); m.SetTriangles(i1, 0, false); m.bounds = new Bounds(Vector3.zero, Vector3.one * 4000); }
        }
    }
}
