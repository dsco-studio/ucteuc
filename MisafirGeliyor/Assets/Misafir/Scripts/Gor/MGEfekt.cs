using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace MisafirGeliyor
{
    // Butun parcaciklar iki dinamik orguyle cizilir (yer: kopuk/golge, hava: sicrama/konfeti/kalp/duman) = 2 cizim cagrisi.
    public class MGEfekt : MonoBehaviour
    {
        public static MGEfekt I;
        public enum Goz { Nokta, Halka, Yildiz, Kalp, Konfeti, Terlik, Z, Damla, Duman, Pirilti, Daire, Altin, Kare, Ok, Nota, Unlem }
        struct P { public Vector3 p, v; public float t, omur, boy, boy2, aci, don, yer, uzat; public Color c; public byte goz; public bool havada, sabit; }
        readonly List<P> l = new List<P>(512); Mesh yerM, havaM; Material mal; Camera cam;
        readonly List<Vector3> v1 = new List<Vector3>(), v2 = new List<Vector3>(); readonly List<Color32> c1 = new List<Color32>(), c2 = new List<Color32>(); readonly List<Vector2> u1 = new List<Vector2>(), u2 = new List<Vector2>(); readonly List<int> i1 = new List<int>(), i2 = new List<int>();
        // kalici izler: golgeler (vapur alti kopugu, kedi golgesi) her kare sahipleri ekler
        struct Iz { public Vector3 p; public float bx, bz, aci; public Color c; public byte goz; }
        readonly List<Iz> iz = new List<Iz>(256);

        public static void Kur(Transform ust, Camera k)
        {
            var g = new GameObject("Efekt"); g.transform.SetParent(ust, false); I = g.AddComponent<MGEfekt>(); I.cam = k; I.mal = new Material(Resources.Load<Shader>("Shader/MGEfekt")); I.mal.mainTexture = null; I.mal.SetTexture("_Atlas", MGModel.Doku("parca"));
            I.yerM = I.Parca("Yer", 0); I.havaM = I.Parca("Hava", 10);
        }
        Mesh Parca(string ad, int sira)
        {
            var g = new GameObject(ad); g.transform.SetParent(transform, false); var m = new Mesh { name = ad }; m.MarkDynamic(); m.bounds = new Bounds(Vector3.zero, Vector3.one * 200); g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>();
            r.sharedMaterial = new Material(mal) { renderQueue = 3000 + sira }; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = LightProbeUsage.Off; return m;
        }
        public static void Temizle() { if (I != null) { I.l.Clear(); I.iz.Clear(); I.ustu.Clear(); } }
        public static void Izle(Vector3 p, float bx, float bz, float aci, Color c, Goz g) { if (I != null) I.iz.Add(new Iz { p = p, bx = bx, bz = bz, aci = aci, c = c, goz = (byte)g }); }

        // kare kare eklenen dik isaretler (renk isaretleri)
        readonly List<Iz> ustu = new List<Iz>(64); public static void Isaret(Vector3 p, float boy, Color c, int goz) { if (I != null) I.ustu.Add(new Iz { p = p, bx = boy, c = c, goz = (byte)goz }); }
        void Ekle(P p) { if (l.Count < 900) l.Add(p); }
        static float R(float a, float b) => Random.Range(a, b);
        public static void Yer(Vector3 p, Goz g, float boy, float boy2, float omur, Color c, float aci = 0) { if (I != null) I.Ekle(new P { p = p, goz = (byte)g, boy = boy, boy2 = boy2, omur = omur, c = c, aci = aci, uzat = 1 }); }
        public static void Hava(Vector3 p, Vector3 v, Goz g, float boy, float boy2, float omur, Color c, float yer = 0, float don = 0) { if (I != null) I.Ekle(new P { p = p, v = v, goz = (byte)g, boy = boy, boy2 = boy2, omur = omur, c = c, havada = true, yer = yer, don = don, aci = R(0, 360) * (don != 0 ? 1 : 0), uzat = 1 }); }

        static readonly Color[] kr = { MGRenk.H("E8503A"), MGRenk.H("F6B432"), MGRenk.H("2F9E8F"), MGRenk.H("3C7DD9"), MGRenk.H("F2709C"), MGRenk.H("FFF3DC") };
        public static void Konfeti(Vector3 p, int n, float guc = 1)
        {
            if (MGSave.reduceMotion) n /= 4;
            for (int i = 0; i < n; i++) Hava(p, new Vector3(R(-3.4f, 3.4f), R(3.5f, 8.5f), R(-2.4f, 2.4f)) * guc, i % 7 == 0 ? Goz.Yildiz : Goz.Konfeti, R(.18f, .34f), .14f, R(1.0f, 1.9f), kr[Random.Range(0, kr.Length)], 1, R(-420, 420));
        }
        // toz bulutu; kivilcim: sepete dusen esya
        public static void Toz(Vector3 p, int n, float yay = .5f) { if (MGSave.reduceMotion) n = (n + 1) / 2; for (int i = 0; i < n; i++) Hava(p + new Vector3(R(-yay, yay), R(0, yay * .6f), R(-yay, yay)), new Vector3(R(-1f, 1f) * yay, R(.5f, 1.3f), R(-.6f, .3f)), Goz.Duman, R(.4f, .7f), R(1.0f, 1.7f), R(.5f, .9f), new Color(1, .95f, .86f, .72f), 0, R(-40, 40)); }
        public static void Kivilcim(Vector3 p, int n) { if (MGSave.reduceMotion) n /= 2; for (int i = 0; i < n; i++) Hava(p, new Vector3(R(-2.4f, 2.4f), R(1.5f, 4.2f), R(-1.4f, 1.4f)), Goz.Yildiz, R(.18f, .32f), .04f, R(.35f, .65f), new Color(1, .86f, .38f, 1), .55f, R(-300, 300)); }
        public static void Kalp(Vector3 p, Color c, int n = 3) { for (int i = 0; i < n; i++) Hava(p + new Vector3(R(-.3f, .3f), R(0, .3f), 0), new Vector3(R(-.5f, .5f), R(1.2f, 2f), 0), Goz.Kalp, .12f, R(.26f, .38f), R(.7f, 1.1f), c); }
        public static void Duman(Vector3 p, float k = 1) { Hava(p + new Vector3(R(-.03f, .03f), 0, 0), new Vector3(R(-.15f, .15f), R(.7f, 1.0f), R(-.1f, .15f)), Goz.Duman, .16f * k, .52f * k, R(.8f, 1.2f), new Color(1, 1, 1, .62f), 0, R(-30, 30)); }
        public static void Pirilti(Vector3 p, int n, Color c, float yay = .7f) { for (int i = 0; i < n; i++) Hava(p + new Vector3(R(-yay, yay), R(.1f, yay), R(-yay, yay)), new Vector3(0, R(.2f, .8f), 0), Goz.Pirilti, R(.2f, .42f), .02f, R(.4f, .9f), c, 0, R(-90, 90)); }

        void LateUpdate()
        {
            float dt = Mathf.Min(MGTime.Dt, .05f); v1.Clear(); v2.Clear(); c1.Clear(); c2.Clear(); u1.Clear(); u2.Clear(); i1.Clear(); i2.Clear(); if (cam == null) return; Vector3 sag = cam.transform.right, yuk = cam.transform.up, one = -cam.transform.forward * 1.6f;   // hava parcaciklari kameraya dogru kaydirilir (cisimlere batmasin)
            foreach (var z in iz) { float a = z.aci * Mathf.Deg2Rad; var x = new Vector3(Mathf.Cos(a), 0, -Mathf.Sin(a)) * z.bx / 2; var y = new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a)) * z.bz / 2; Dort(v1, c1, u1, i1, z.p, x, y, z.c, z.goz); }
            iz.Clear();
            for (int i = l.Count - 1; i >= 0; i--)
            {
                var p = l[i]; p.t += dt; if (p.t >= p.omur) { l[i] = l[l.Count - 1]; l.RemoveAt(l.Count - 1); continue; }
                float k = p.t / p.omur; if (p.havada) { if (p.yer > 0) { p.v += new Vector3(0, -13, 0) * dt * p.yer; if (p.goz == (byte)Goz.Konfeti || p.goz == (byte)Goz.Terlik) p.v *= 1 - 1.9f * dt; } p.p += p.v * dt; if (p.yer > 0 && p.p.y < 0 && p.v.y < 0 && p.goz == (byte)Goz.Damla) { p.t = p.omur; } p.aci += p.don * dt; }
                l[i] = p; float b = Mathf.Lerp(p.boy, p.boy2, p.havada ? k : 1 - (1 - k) * (1 - k)); var c = p.c; c.a *= p.havada ? Mathf.Clamp01((1 - k) * 3) * Mathf.Clamp01(k * 12) : (1 - k); float a = p.aci * Mathf.Deg2Rad, cs = Mathf.Cos(a), sn = Mathf.Sin(a);
                if (p.havada) { float ince = p.goz == (byte)Goz.Konfeti ? Mathf.Abs(Mathf.Cos(p.t * 9 + i)) * .8f + .2f : 1; Dort(v2, c2, u2, i2, p.p + one, (sag * cs + yuk * sn) * b / 2, (yuk * cs - sag * sn) * b / 2 * ince, c, p.goz); }
                else Dort(v1, c1, u1, i1, p.p + Vector3.up * .02f, new Vector3(cs, 0, -sn) * b / 2, new Vector3(sn, 0, cs) * b / 2, c, p.goz);
            }
            foreach (var z in ustu) { Dort(v2, c2, u2, i2, z.p + one, sag * z.bx * .62f, yuk * z.bx * .62f, new Color(1, 1, 1, .95f), (byte)Goz.Daire); Dort(v2, c2, u2, i2, z.p + one * 1.02f, sag * z.bx * .42f, yuk * z.bx * .42f, z.c, z.goz); } ustu.Clear();
            Yaz(yerM, v1, c1, u1, i1); Yaz(havaM, v2, c2, u2, i2);
        }
        static void Dort(List<Vector3> v, List<Color32> c, List<Vector2> u, List<int> t, Vector3 p, Vector3 x, Vector3 y, Color k, byte g)
        {
            int o = v.Count; v.Add(p - x - y); v.Add(p + x - y); v.Add(p + x + y); v.Add(p - x + y); Color32 q = k; c.Add(q); c.Add(q); c.Add(q); c.Add(q);
            float ux = (g % 4) / 4f, uy = 1 - (g / 4 + 1) / 4f; const float e = .004f, w = .25f - 2 * e; u.Add(new Vector2(ux + e, uy + e)); u.Add(new Vector2(ux + e + w, uy + e)); u.Add(new Vector2(ux + e + w, uy + e + w)); u.Add(new Vector2(ux + e, uy + e + w));
            t.Add(o); t.Add(o + 3); t.Add(o + 2); t.Add(o); t.Add(o + 2); t.Add(o + 1);
        }
        static void Yaz(Mesh m, List<Vector3> v, List<Color32> c, List<Vector2> u, List<int> t) { m.Clear(true); if (v.Count == 0) return; m.SetVertices(v); m.SetColors(c); m.SetUVs(0, u); m.SetTriangles(t, 0, false); m.bounds = new Bounds(Vector3.zero, Vector3.one * 200); }
    }
}
