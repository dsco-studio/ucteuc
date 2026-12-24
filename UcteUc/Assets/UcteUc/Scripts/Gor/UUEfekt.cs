using System.Collections.Generic;
using UnityEngine;

namespace UcteUc
{
    // 2.0 parcaciklari: tek dinamik orgu, atlas Resources/Doku/parca (tools/art3/doku_uu.py). Dunya konumunda dogar, kameraya bakar.
    // Hareketi Azalt acikken sayilar yariya iner. Hicbir parcacik yokken cizim de yapilmaz.
    public class UUEfekt : MonoBehaviour
    {
        public static UUEfekt I;
        public enum Goz { Nokta, Halka, Toz, Pirilti, Kagit, Yildiz, Akce, Tuy, Kalp, Talas, Yaprak, Cizgi, Isik, Nota, Elmas, Simit }
        public enum Tur { Kamera, Yer, Uzan }
        struct P { public Vector3 p, v, g; public float t, omur, boy, boy2, aci, don, sur, sal; public Color c; public byte goz, tur; }
        readonly List<P> l = new List<P>(600); Mesh m; MeshRenderer r_; Camera cam; bool bos = true;
        readonly List<Vector3> v1 = new List<Vector3>(2400); readonly List<Color32> c1 = new List<Color32>(2400); readonly List<Vector2> u1 = new List<Vector2>(2400); readonly List<int> i1 = new List<int>(3600);
        const int Cok = 700;

        public static void Kur(Transform ust, Camera k)
        {
            var g = new GameObject("Parcaciklar"); g.transform.SetParent(ust, false); I = g.AddComponent<UUEfekt>(); I.cam = k; I.m = new Mesh { name = "Parca" }; I.m.MarkDynamic(); g.AddComponent<MeshFilter>().sharedMesh = I.m;
            var mal = new Material(UUModel.Golgelendirici("UUEfekt")) { renderQueue = 3100 }; mal.SetTexture("_Atlas", UUModel.Doku("parca")); I.r_ = g.AddComponent<MeshRenderer>(); UUModel.Ayar(I.r_, mal, false); I.r_.receiveShadows = false; I.r_.enabled = false;
        }
        public static float R(float a, float b) => Random.Range(a, b);
        static bool Az => UUSave.reduceMotion;
        static int Say(int n) => Az ? (n + 1) / 2 : n;
        public static void Temizle() { if (I != null) I.l.Clear(); }
        public static Vector3 Yukari => I != null ? I.cam.transform.up : Vector3.up;
        public static Vector3 Sag => Vector3.right;

        public static void At(Vector3 p, Vector3 v, Goz g, float boy, float boy2, float omur, Color c, float agir = 0, float don = 0, float sur = 0, float sal = 0, Tur tur = Tur.Kamera, float aci = -999) => AtG(p, v, new Vector3(0, -9.8f * agir, 0), g, boy, boy2, omur, c, don, sur, sal, tur, aci);
        static void AtG(Vector3 p, Vector3 v, Vector3 gv, Goz g, float boy, float boy2, float omur, Color c, float don, float sur, float sal, Tur tur, float aci)
        {
            if (I == null || I.l.Count >= Cok) return; I.l.Add(new P { p = p, v = v, g = gv, goz = (byte)g, tur = (byte)tur, boy = boy, boy2 = boy2, omur = omur, c = c, don = don, sur = sur, sal = sal, aci = aci > -900 ? aci : don != 0 ? R(0, 360) : 0 });
        }
        static Vector3 Yatay(float a, float h) => new Vector3(Mathf.Cos(a) * h, 0, Mathf.Sin(a) * h);

        // karo yere / rafa oturunca kenarlarindan kalkan ince toz
        public static void Toz(Vector3 p, float o, int n = 6) { n = Say(n); for (int i = 0; i < n; i++) { float a = (i + R(0, 1)) * 6.283f / n; At(p + Yatay(a, .42f * o) + Vector3.up * .05f, Yatay(a, R(.5f, 1.1f) * o) + Vector3.up * R(.1f, .4f), Goz.Toz, .24f * o, .62f * o, R(.30f, .50f), new Color(1f, .95f, .84f, .42f), 0, R(-40, 40), 2.6f); } }
        // yildiz pirilti
        public static void Pirilti(Vector3 p, Color c, int n, float yay) { n = Say(n); for (int i = 0; i < n; i++) { float a = R(0, 6.283f), h = R(1.0f, 2.6f); At(p + Yatay(a, R(0, yay * .5f)), Yatay(a, h) + Vector3.up * R(1.0f, 3.0f), Goz.Pirilti, R(.34f, .62f), .02f, R(.45f, .85f), Color.Lerp(c, Color.white, .45f), .28f, R(-160, 160), 2.0f); } }
        // uclu birlesince: halka, isik, talas, yildiz, toz
        public static void Uclu(Vector3 p, float o, int kombo, bool altin)
        {
            var sari = altin ? UUModel.H("FFC93A") : UUModel.H("FFE08A"); At(p, Vector3.zero, Goz.Isik, 1.2f * o, 2.9f * o, .34f, new Color(1f, .93f, .70f, .85f)); At(p - Vector3.up * .1f * o, Vector3.zero, Goz.Halka, .5f * o, 2.5f * o, .38f, new Color(1f, .96f, .82f, .75f), 0, 0, 0, 0, Tur.Yer);
            int n = Say(9 + Mathf.Min(kombo, 6)); for (int i = 0; i < n; i++) { float a = (i + R(-.3f, .3f)) * 6.283f / n, h = R(2.0f, 3.6f) * o; At(p, Yatay(a, h) + Vector3.up * R(1.4f, 3.4f) * o, i % 3 == 0 ? Goz.Yildiz : Goz.Pirilti, R(.26f, .42f) * o, .04f, R(.45f, .75f), i % 3 == 0 ? Color.white : Color.Lerp(sari, Color.white, R(0, .5f)), .75f, R(-280, 280), 1.4f); }
            n = Say(7); for (int i = 0; i < n; i++) { float a = R(0, 6.283f), h = R(1.2f, 2.6f) * o; At(p, Yatay(a, h) + Vector3.up * R(1.8f, 3.6f) * o, Goz.Talas, R(.13f, .22f) * o, .10f * o, R(.5f, .8f), Color.Lerp(UUModel.H("D9A566"), UUModel.H("F3D9A8"), R(0, 1)), 1f, R(-420, 420), .8f); }
            Toz(p - Vector3.up * .15f, o * 1.25f, 7);
            if (altin) Akce(p, 7, o);
        }
        public static void Akce(Vector3 p, int n, float o) { for (int i = 0; i < Say(n); i++) { float a = R(0, 6.283f); At(p, Yatay(a, R(.5f, 1.4f) * o) + Vector3.up * R(3.0f, 4.8f) * o, Goz.Akce, .42f * o, .36f * o, R(.7f, 1.0f), Color.white, 1.0f, R(-260, 260), .3f); } }
        public static void Kalp(Vector3 p, int n, float o) { for (int i = 0; i < Say(n); i++) At(p + new Vector3(R(-.3f, .3f), R(0, .2f), 0) * o, (Yukari * R(.8f, 1.5f) + Vector3.right * R(-.35f, .35f)) * o, Goz.Kalp, .16f * o, R(.28f, .42f) * o, R(.8f, 1.3f), UUModel.H("E8455A"), 0, 0, .6f, .6f, Tur.Kamera, R(-14, 14)); }
        public static void Nota(Vector3 p, float o) => At(p, (Yukari * R(.5f, .9f) + Vector3.right * R(-.3f, .3f)) * o, Goz.Nota, .22f * o, .42f * o, R(1.2f, 1.8f), new Color(1, .95f, .80f, .95f), 0, 0, .4f, .9f, Tur.Kamera, R(-16, 16));
        public static void Tuyler(Vector3 p, int n) { for (int i = 0; i < Say(n); i++) At(p + new Vector3(R(-.2f, .2f), R(.2f, .5f), R(-.2f, .2f)), new Vector3(R(-.8f, .8f), R(.8f, 1.8f), R(-.5f, .5f)), Goz.Tuy, .22f, .20f, R(1.0f, 1.8f), Color.white, .16f, R(-120, 120), 1.6f, .7f); }
        public static void Isik(Vector3 p, float boy, Color c, float omur) => At(p, Vector3.zero, Goz.Isik, boy * .6f, boy, omur, c);
        public static void Halka(Vector3 p, float boy, Color c, float omur) => At(p, Vector3.zero, Goz.Halka, boy * .3f, boy, omur, c, 0, 0, 0, 0, Tur.Yer);
        static readonly string[] KR = { "D8402F", "F6B73C", "1F9A8E", "8E4EC6", "FFF1D8", "2E6FD0", "F58FB0" };
        // kagit yagmuru: kameranin onunde, ekranin altindan yukari firlar (merkez: ekran duzleminde nokta)
        public static void Konfeti(Vector3 merkez, float en, int n)
        {
            if (I == null) return; if (Az) n = Mathf.Max(8, n / 4); var y = I.cam.transform.up; var g = y * -9f; float uz = Vector3.Distance(I.cam.transform.position, merkez), k = I.cam.orthographic ? 1 : uz * Mathf.Tan(I.cam.fieldOfView * .5f * Mathf.Deg2Rad) / 10f;
            for (int i = 0; i < n; i++) { float a = R(62, 118) * Mathf.Deg2Rad, h = R(8.5f, 17f) * k; AtG(merkez + (Vector3.right * R(-en, en) * .5f + y * R(-.4f, .4f)) * k, (Vector3.right * Mathf.Cos(a) * .7f + y * Mathf.Sin(a)) * h, g * k, i % 8 == 0 ? Goz.Yildiz : i % 11 == 0 ? Goz.Yaprak : Goz.Kagit, R(.24f, .42f) * k, .24f * k, R(1.8f, 3.0f), i % 8 == 0 ? Color.white : UUModel.H(KR[Random.Range(0, KR.Length)]), R(-460, 460), .95f, 0, Tur.Kamera, -999); }
        }

        void LateUpdate()
        {
            if (l.Count == 0) { if (!bos) { bos = true; m.Clear(true); r_.enabled = false; } return; }
            float dt = Mathf.Min(UUTime.Dt, .05f); v1.Clear(); c1.Clear(); u1.Clear(); i1.Clear(); Vector3 X = cam.transform.right, Y = cam.transform.up;
            for (int i = l.Count - 1; i >= 0; i--)
            {
                var p = l[i]; p.t += dt; if (p.t >= p.omur) { l[i] = l[l.Count - 1]; l.RemoveAt(l.Count - 1); continue; }
                float k = p.t / p.omur; p.v += p.g * dt; if (p.sur > 0) p.v *= Mathf.Max(0, 1 - p.sur * dt); p.p += p.v * dt; if (p.sal > 0) p.p.x += Mathf.Sin(p.t * 3.1f + i * 1.7f) * p.sal * dt; p.aci += p.don * dt; l[i] = p;
                bool isik = p.goz == (byte)Goz.Isik || p.goz == (byte)Goz.Halka; float b = Mathf.Lerp(p.boy, p.boy2, isik ? 1 - (1 - k) * (1 - k) : k); var c = p.c; c.a *= isik ? 1 - k : Mathf.Clamp01((1 - k) * (p.goz == (byte)Goz.Toz ? 1.5f : 3.2f)) * Mathf.Clamp01(k * 14 + .05f);
                Vector3 x, y; if (p.tur == (byte)Tur.Yer) { x = Vector3.right; y = Vector3.forward; } else if (p.tur == (byte)Tur.Uzan && p.v.sqrMagnitude > .01f) { var d = new Vector2(Vector3.Dot(p.v, X), Vector3.Dot(p.v, Y)); float h = d.magnitude; if (h < .01f) { x = X; y = Y; } else { d /= h; y = X * d.x + Y * d.y; x = X * d.y - Y * d.x; y *= 1 + Mathf.Min(h * .2f, 1.2f); } }
                else { float a = p.aci * Mathf.Deg2Rad, cs = Mathf.Cos(a), sn = Mathf.Sin(a); x = X * cs + Y * sn; y = Y * cs - X * sn; if (p.goz == (byte)Goz.Kagit) y *= Mathf.Abs(Mathf.Cos(p.t * 8 + i)) * .85f + .15f; else if (p.goz == (byte)Goz.Akce) x *= Mathf.Abs(Mathf.Cos(p.t * 9 + i)) * .8f + .2f; }
                x *= b * .5f; y *= b * .5f; int o = v1.Count; v1.Add(p.p - x - y); v1.Add(p.p + x - y); v1.Add(p.p + x + y); v1.Add(p.p - x + y); Color32 q = c; c1.Add(q); c1.Add(q); c1.Add(q); c1.Add(q);
                float ux = (p.goz % 4) / 4f, uy = 1 - (p.goz / 4 + 1) / 4f; const float e = .004f, w = .25f - 2 * e; u1.Add(new Vector2(ux + e, uy + e)); u1.Add(new Vector2(ux + e + w, uy + e)); u1.Add(new Vector2(ux + e + w, uy + e + w)); u1.Add(new Vector2(ux + e, uy + e + w)); i1.Add(o); i1.Add(o + 3); i1.Add(o + 2); i1.Add(o); i1.Add(o + 2); i1.Add(o + 1);
            }
            m.Clear(true); if (v1.Count > 0) { m.SetVertices(v1); m.SetColors(c1); m.SetUVs(0, u1); m.SetTriangles(i1, 0, false); } m.bounds = new Bounds(Vector3.zero, Vector3.one * 400); r_.enabled = v1.Count > 0; bos = false;
        }
        void OnDestroy() { if (m != null) Destroy(m); if (I == this) I = null; }
    }
}
