using System.Collections.Generic;
using UnityEngine;

namespace MisafirGeliyor
{
    // Yigindaki esyalarin goruntusu: yerleri, dokunma isini, karartma, dusme. Kurallar MGDurum'da.
    public sealed class MGYigin
    {
        public sealed class E
        {
            public int tip, renk; public MGOrgu o; public Vector3 p; public Quaternion q; public Matrix4x4 m, ters; public bool var; public float kar, karH, isi, isiH, sal, gir = 1, girBek, kay, hiz, kayH, bos0; public int i0, j0, nx, nz; public float[] ust, alt; public Vector3 orta;
        }
        public readonly E[] e; readonly MGDurum S; readonly List<int> sira = new List<int>(); static readonly float[] yer = new float[MGYukseklik.W * MGYukseklik.H];
        public MGYigin(MGDurum s)
        {
            S = s; var B = s.B; e = new E[B.N]; for (int i = 0; i < B.N; i++) { var x = e[i] = new E { var = true, p = new Vector3(B.poz[i * 7], B.poz[i * 7 + 1], B.poz[i * 7 + 2]), q = new Quaternion(B.poz[i * 7 + 3], B.poz[i * 7 + 4], B.poz[i * 7 + 5], B.poz[i * 7 + 6]).normalized }; Doldur(i); }
            for (int i = 0; i < e.Length; i++) sira.Add(i); sira.Sort((a, b) => e[a].p.y.CompareTo(e[b].p.y)); Bosluk((i, g) => e[i].bos0 = g); Karart(true); Harita(true);
        }
        // yuvadaki esya degisince (terlik) yeniden hesapla
        public void Doldur(int i)
        {
            var x = e[i]; x.tip = S.tip[i]; x.renk = S.renk[i]; x.o = MGModel.Orgu(MGEsya.Al(x.tip).ad); Yaz(x); Raster(x);
        }
        // terlik: yuvalarin icindekiler degisti; yeni esya eskisinin oturdugu yukseklige dogal durusuyla konur
        public void Karistir(int[] k) { for (int i = 0; i < e.Length; i++) { var x = e[i]; if (!x.var || k[i] == i && x.tip == S.tip[i] && x.renk == S.renk[i]) continue; float dip = 99; foreach (float a in x.alt) if (a < dip) dip = a; var or = x.orta; x.tip = S.tip[i]; x.renk = S.renk[i]; x.o = MGModel.Orgu(MGEsya.Al(x.tip).ad); float ya = Mathf.Atan2((x.q * Vector3.forward).x, (x.q * Vector3.forward).z) * Mathf.Rad2Deg; x.q = Quaternion.Euler(0, ya * .5f, 0) * Quaternion.Euler(MGEsya.Al(x.tip).dur); x.p = or - x.q * x.o.Orta; Yaz(x); Raster(x); float yd = 99; foreach (float a in x.alt) if (a < yd) yd = a; x.p.y += Mathf.Max(dip, .02f) - yd; x.kay = x.kayH = x.hiz = 0; Yaz(x); Raster(x); } sira.Sort((a, b) => e[a].p.y.CompareTo(e[b].p.y)); Bosluk((i, g) => e[i].bos0 = Mathf.Max(g, -.4f)); Karart(false); Harita(false); }
        static void Yaz(E x) { x.m = Matrix4x4.TRS(x.p, x.q, Vector3.one); x.ters = x.m.inverse; x.orta = x.m.MultiplyPoint3x4(x.o.Orta); }
        static void Raster(E x)
        {
            const float G = MGYukseklik.G; var P = x.o.P; var F = x.o.F; Vector3 lo = Vector3.one * 1e9f, hi = -lo; var W = gecici; if (W.Length < P.Length) W = gecici = new Vector3[P.Length + 512]; for (int i = 0; i < P.Length; i++) { var w = x.m.MultiplyPoint3x4(P[i]); W[i] = w; lo = Vector3.Min(lo, w); hi = Vector3.Max(hi, w); }
            x.i0 = Mathf.FloorToInt((lo.x - MGYukseklik.X0) / G); x.j0 = Mathf.FloorToInt((lo.z - MGYukseklik.Z0) / G); x.nx = Mathf.FloorToInt((hi.x - MGYukseklik.X0) / G) - x.i0 + 1; x.nz = Mathf.FloorToInt((hi.z - MGYukseklik.Z0) / G) - x.j0 + 1; int n = x.nx * x.nz; x.ust = new float[n]; x.alt = new float[n]; for (int i = 0; i < n; i++) { x.ust[i] = -99; x.alt[i] = 99; }
            float ox = MGYukseklik.X0 + x.i0 * G, oz = MGYukseklik.Z0 + x.j0 * G; for (int i = 0; i < P.Length; i++) { var w = W[i]; int c = (int)((w.x - ox) / G) * x.nz + (int)((w.z - oz) / G); if (c < 0 || c >= n) continue; if (w.y > x.ust[c]) x.ust[c] = w.y; if (w.y < x.alt[c]) x.alt[c] = w.y; }
            for (int f = 0; f < F.Length; f += 3)
            {   // hucre merkezlerini ucgenlerle doldur
                var a = W[F[f]]; var b = W[F[f + 1]]; var c = W[F[f + 2]]; float ax = (a.x - ox) / G - .5f, az = (a.z - oz) / G - .5f, bx = (b.x - ox) / G - .5f, bz = (b.z - oz) / G - .5f, cx = (c.x - ox) / G - .5f, cz = (c.z - oz) / G - .5f, d = (bx - ax) * (cz - az) - (cx - ax) * (bz - az); if (d > -1e-6f && d < 1e-6f) continue;
                int u0 = Mathf.Max(0, Mathf.CeilToInt(Mathf.Min(ax, Mathf.Min(bx, cx)))), u1 = Mathf.Min(x.nx - 1, Mathf.FloorToInt(Mathf.Max(ax, Mathf.Max(bx, cx)))), v0 = Mathf.Max(0, Mathf.CeilToInt(Mathf.Min(az, Mathf.Min(bz, cz)))), v1 = Mathf.Min(x.nz - 1, Mathf.FloorToInt(Mathf.Max(az, Mathf.Max(bz, cz))));
                for (int u = u0; u <= u1; u++) for (int v = v0; v <= v1; v++) { float w1 = ((bx - u) * (cz - v) - (cx - u) * (bz - v)) / d, w2 = ((cx - u) * (az - v) - (ax - u) * (cz - v)) / d, w3 = 1 - w1 - w2; if (w1 < 0 || w2 < 0 || w3 < 0) continue; float y = w1 * a.y + w2 * b.y + w3 * c.y; int k = u * x.nz + v; if (y > x.ust[k]) x.ust[k] = y; if (y < x.alt[k]) x.alt[k] = y; }
            }
        }
        static Vector3[] gecici = new Vector3[8192];
        void Bosluk(System.Action<int, float> f)
        {   // alttan uste: her esyanin altindaki en kucuk bosluk
            System.Array.Clear(yer, 0, yer.Length); foreach (int i in sira)
            {
                var x = e[i]; if (!x.var) continue; float g = 9; for (int a = 0; a < x.nx; a++) for (int b = 0; b < x.nz; b++) { float al = x.alt[a * x.nz + b]; if (al > 50) continue; int o = Hucre(x.i0 + a, x.j0 + b); if (o >= 0) g = Mathf.Min(g, al + x.kayH - yer[o]); } f(i, g); for (int a = 0; a < x.nx; a++) for (int b = 0; b < x.nz; b++) { float us = x.ust[a * x.nz + b]; if (us < -50) continue; int o = Hucre(x.i0 + a, x.j0 + b); if (o >= 0) yer[o] = Mathf.Max(yer[o], us + x.kayH); }
            }
        }
        static int Hucre(int i, int j) => i < 0 || j < 0 || i >= MGYukseklik.W || j >= MGYukseklik.H ? -1 : j * MGYukseklik.W + i;
        // alttan esya alininca havada kalanlar iner
        public void Dusur() { Bosluk((i, g) => { float d = g - e[i].bos0; if (d > .10f) e[i].kayH -= d; }); }
        public void Harita(bool hemen) { MGYukseklik.Basla(); for (int i = 0; i < e.Length; i++) { var x = e[i]; if (x.var) MGYukseklik.Bas(x.i0, x.j0, x.nx, x.nz, x.ust); } MGYukseklik.Bitir(hemen); }
        public void Karart(bool hemen) { for (int i = 0; i < e.Length; i++) { var x = e[i]; if (!x.var) continue; x.karH = S.Serbest(i) ? 0 : Mathf.Min(.40f, .20f + .07f * S.engel[i]); if (hemen) x.kar = x.karH; } }
        public void Al(int i) { e[i].var = false; e[i].isi = e[i].isiH = 0; }

        // ---- cizim ----
        public void Guncelle(float dt)
        {
            for (int i = 0; i < e.Length; i++)
            {
                var x = e[i]; if (!x.var) continue; x.kar = Mathf.MoveTowards(x.kar, x.karH, dt * 1.6f); x.isi = Mathf.MoveTowards(x.isi, x.isiH, dt * 3.2f); if (x.sal > 0) x.sal = Mathf.Max(0, x.sal - dt); if (x.girBek > 0) { x.girBek -= dt; if (x.girBek < 0) x.girBek = 0; } else if (x.gir < 1) x.gir = Mathf.Min(1, x.gir + dt / .42f);
                if (x.kay > x.kayH) { x.hiz += 16 * dt; x.kay -= x.hiz * dt; if (x.kay <= x.kayH) { x.kay = x.kayH; if (x.hiz > 2.2f) { x.hiz *= -.22f; } else x.hiz = 0; Oturt(x); } }
            }
        }
        void Oturt(E x) { if (x.kay != x.kayH || x.hiz != 0) return; x.p.y += x.kay; for (int i = 0; i < x.ust.Length; i++) { if (x.ust[i] > -50) x.ust[i] += x.kay; if (x.alt[i] < 50) x.alt[i] += x.kay; } x.kay = x.kayH = 0; Yaz(x); }
        public void Ciz(MGToplu t)
        {
            for (int i = 0; i < e.Length; i++)
            {
                var x = e[i]; if (!x.var || x.girBek > 0) continue; var m = x.m; if (x.gir < 1 || x.sal > 0 || x.kay != 0 || x.isi > 0)
                {
                    var p = x.p; var q = x.q; float s = 1; p.y += x.kay; if (x.gir < 1) { float k = x.gir; float z = 1 - Mathf.Pow(k / .72f, 2); float y = k < .72f ? 7.5f * z : .35f * Mathf.Sin((k - .72f) / .28f * Mathf.PI); p.y += y; q = Quaternion.Euler(0, (1 - k) * 60, (1 - k) * 25) * q; }
                    if (x.sal > 0) { float w = Mathf.Sin(x.sal * 46) * x.sal * .32f; p.x += w; q = Quaternion.Euler(0, 0, -w * 34) * q; } if (x.isi > 0) { s = 1 + .07f * x.isi; p.y += .10f * x.isi; }
                    m = Matrix4x4.TRS(p, q, Vector3.one * s);
                }
                t.Ekle(x.o.ad, m, MGEsya.Al(x.tip).Ton(x.renk), new Vector4(x.kar, x.isi * .34f, 0, 0));
            }
        }

        // ---- dokunma ----
        static readonly Vector2[] halka = Halka(); static Vector2[] Halka() { var l = new List<Vector2> { Vector2.zero }; for (int i = 0; i < 6; i++) l.Add(new Vector2(Mathf.Cos(i * Mathf.PI / 3), Mathf.Sin(i * Mathf.PI / 3)) * .20f); for (int i = 0; i < 10; i++) l.Add(new Vector2(Mathf.Cos(i * Mathf.PI / 5 + .3f), Mathf.Sin(i * Mathf.PI / 5 + .3f)) * .42f); return l.ToArray(); }
        readonly int[] oy = new int[256];
        public int Bul(MGDunya d, Vector2 px)
        {   // tam altindaki serbest esya; yoksa parmagin altindaki en cok yer kaplayan serbest; yoksa altindaki kilitli
            int il = Isin(d.Isin(px)); if (il >= 0 && S.Serbest(il)) return il; System.Array.Clear(oy, 0, oy.Length); int en = -1, eo = 0; for (int k = 1; k < halka.Length; k++) { int i = Isin(d.Isin(px + halka[k] * d.Ppu)); if (i < 0) continue; if (!S.Serbest(i)) { if (il < 0) il = i; continue; } oy[i] += k <= 6 ? 3 : 1; if (oy[i] > eo) { eo = oy[i]; en = i; } }
            return en >= 0 && (eo >= 3 || il < 0) ? en : il;
        }
        int Isin(Ray r)
        {
            int en = -1; float et = 1e9f; for (int i = 0; i < e.Length; i++)
            {
                var x = e[i]; if (!x.var) continue; Vector3 o = x.ters.MultiplyPoint3x4(r.origin), d = x.ters.MultiplyVector(r.direction); if (!KutuVar(o, d, x.o.lo, x.o.hi, et)) continue; var P = x.o.P; var F = x.o.F;
                for (int f = 0; f < F.Length; f += 3)
                {
                    Vector3 a = P[F[f]], e1 = P[F[f + 1]] - a, e2 = P[F[f + 2]] - a, h = Vector3.Cross(d, e2); float k = Vector3.Dot(e1, h); if (k > -1e-9f && k < 1e-9f) continue; float iv = 1 / k; Vector3 s = o - a; float u = Vector3.Dot(s, h) * iv; if (u < 0 || u > 1) continue; Vector3 q = Vector3.Cross(s, e1); float v = Vector3.Dot(d, q) * iv; if (v < 0 || u + v > 1) continue; float t = Vector3.Dot(e2, q) * iv; if (t > 0 && t < et) { et = t; en = i; }
                }
            }
            return en;
        }
        static bool KutuVar(Vector3 o, Vector3 d, Vector3 lo, Vector3 hi, float et) { float t0 = 0, t1 = et; for (int i = 0; i < 3; i++) { if (Mathf.Abs(d[i]) < 1e-8f) { if (o[i] < lo[i] || o[i] > hi[i]) return false; continue; } float a = (lo[i] - o[i]) / d[i], b = (hi[i] - o[i]) / d[i]; if (a > b) { float c = a; a = b; b = c; } if (a > t0) t0 = a; if (b < t1) t1 = b; if (t0 > t1) return false; } return true; }
    }
}
