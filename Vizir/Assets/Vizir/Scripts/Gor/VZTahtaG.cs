using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace Vizir
{
    // Bir petek gozunun gorunusu (VZOyun.Ciz doldurur; renk, bal ve muhur gecisleri burada yumusatilir)
    public struct VZGozHal { public byte tur; public bool dolu, kapali, sonuk; public char harf; public string sus; public Vector2 harfYer; public float harfBoy, susY, susBoy; public Color harfRenk; }

    // Tahtanin 3B hali: arici cercevesi VZDunya'da, burada petek gozleri (tek orgu), harfler (atlas dikdortgenleri), cicekler (tek yigin) ve secim izi.
    // Konum ve olcek uGUI'deki bos RectTransform'lardan okunur: var olan zipla/ac/kapan animasyonlari oldugu gibi calisir.
    public class VZTahtaG : MonoBehaviour
    {
        [StructLayout(LayoutKind.Sequential, Pack = 1)] struct Uc { public float x, y, z; public sbyte nx, ny, nz, nw; public byte r, g, b, m, ao, w, par, mal, tr, tg, tb, ta, dx, dy, dz, dw; public float lx, lz; }
        static readonly VertexAttributeDescriptor[] duzen =
        {
            new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord2, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord3, VertexAttributeFormat.Float32, 2),
        };
        class G
        {
            public RectTransform ka, us; public Vector2 yer; public VZGozHal h; public Color renk = Bos, harfR; public float dol, muh, isi, son, dolH; public bool kirli = true, ilk = true; public Vector3 ko, uo; public int sus = -1; public string susAd; public float susT = 1; public Vector3 sonU;
        }
        G[] g; Uc[] v; int[] ix; int tn; VZKalip kal; Mesh orgu, harfM, izM; Material gozMat, harfMat; VZYigin sus = new VZYigin(); MeshRenderer susR; bool susKur, harfKirli; float hc; Vector3 O; Transform ku;
        readonly List<Vector3> hv = new List<Vector3>(); readonly List<Color32> hcR = new List<Color32>(); readonly List<Vector2> hu = new List<Vector2>(); readonly List<int> hi = new List<int>();
        static readonly Color Bos = VZRenk.H("FFF1D0"), Ari = VZRenk.H("86D0FF"), Secili = VZRenk.H("8ADC52"), Ipucu = VZRenk.H("FFC04A"), Hata = VZRenk.H("FF735A");
        const string HARF = "ABCÇDEFGĞHIİJKLMNOÖPQRSŞTUÜVWXYZÄÑ?";
        public float HC => hc; public Vector3 Orta => O; public float KapakY => VZDunya.PetekY + .29f * hc;

        public static VZTahtaG Kur(Transform ust)
        {
            var k = VZModel.Bos("Tahta3", ust); var t = k.gameObject.AddComponent<VZTahtaG>(); t.ku = k; t.kal = VZModel.Kalip("goz"); t.gozMat = VZModel.Malzeme("VZGoz"); t.orgu = Yeni("Petek"); VZModel.Koy(k, "Petek", t.orgu, t.gozMat);
            t.susR = VZModel.Koy(k, "Susler", t.sus.Orgu, VZModel.NesneCift); t.izM = Yeni("Iz"); t.izMat = VZModel.Malzeme("VZNesne"); t.izMat.SetFloat("_Cull", 2); VZModel.Koy(k, "Iz", t.izM, t.izMat, false); t.harfM = Yeni("Harf"); t.harfMat = VZModel.Malzeme("VZHarf", 3010); t.harfMat.SetTexture("tHarf", VZModel.Doku("harf")); VZModel.Koy(k, "Harfler", t.harfM, t.harfMat, false); return t;
        }
        static Mesh Yeni(string ad) { var m = new Mesh { name = ad }; m.MarkDynamic(); return m; }
        void OnDestroy() { Destroy(orgu); Destroy(harfM); Destroy(izM); sus.Yoket(); if (gozMat != null) Destroy(gozMat); if (izMat != null) Destroy(izMat); if (harfMat != null) Destroy(harfMat); }

        public void Goz(int i, RectTransform ka, RectTransform us) { g[i] = new G { ka = ka, us = us }; }
        public void Basla(int n) { g = new G[n]; }
        // hucre: tuval pikseli; orta: tahta alaninin ortasi (tuval, ortaya gore)
        public void Yerlestir(float hucre, Vector2 orta, System.Func<int, Vector2> yer)
        {
            hc = hucre / VZDunya.PX; var o = VZDunya.I.Zemin(orta, KapakY); O = new Vector3(o.x, 0, o.z); gozMat.SetVector("uOlc", new Vector4(hc, 0, 0, 0)); int say = 0; for (int i = 0; i < g.Length; i++) if (g[i] != null) { g[i].yer = yer(i); g[i].kirli = true; say++; }
            tn = kal.v.Length; int t = kal.ix.Length; if (v == null || v.Length != say * tn) { v = new Uc[say * tn]; ix = new int[say * t]; for (int k = 0; k < say; k++) for (int j = 0; j < t; j++) ix[k * t + j] = kal.ix[j] + k * tn; orgu.Clear(); orgu.SetVertexBufferParams(v.Length, duzen); orgu.SetIndexBufferParams(ix.Length, IndexFormat.UInt32); orgu.SetIndexBufferData(ix, 0, 0, ix.Length, VZModel.Sessiz); orgu.subMeshCount = 1; }
            var b = new Bounds(O, new Vector3(30, 6, 40)); orgu.SetSubMesh(0, new SubMeshDescriptor(0, ix.Length) { bounds = b, vertexCount = v.Length }, VZModel.Sessiz); orgu.bounds = b; susKur = true; harfKirli = true;
        }
        // tahta duzlemi (piksel, tahta ortasina gore) <-> dunya
        public Vector3 Dunya(Vector2 p, float h) => new Vector3(O.x + p.x / VZDunya.PX, h, O.z + p.y / VZDunya.PX / VZDunya.SE);
        public Vector3 Kapak(int i) => Dunya(g[i].yer, KapakY);
        // ekrandaki nokta -> tahta duzlemi (isin kapak duzlemiyle kesisir: dokunma tam altindaki goze duser)
        public Vector2 Tahta(Vector2 tuval) { var w = VZDunya.I.Zemin(tuval, KapakY) - O; return new Vector2(w.x, w.z * VZDunya.SE) * VZDunya.PX; }

        public void Hal(int i, VZGozHal h) { var q = g[i]; if (q == null) return; if (q.h.sus != h.sus) susKur = true; if (q.ilk) { q.ilk = false; q.renk = Renk(h); q.dol = h.dolu ? 1 : 0; q.muh = h.kapali ? 1 : 0; q.harfR = h.harfRenk; } q.h = h; q.kirli = harfKirli = true; }
        static Color Renk(VZGozHal h) => h.tur == 1 ? Ari : h.tur == 2 ? Secili : h.tur == 3 ? Ipucu : h.tur == 4 ? Hata : Bos;
        // bal hemen dolsun (geri alma / yeniden kurma)
        public void Atla() { foreach (var q in g) if (q != null) { q.dol = q.h.dolu ? 1 : 0; q.muh = q.h.kapali ? 1 : 0; q.renk = Renk(q.h); q.harfR = q.h.harfRenk; q.kirli = true; } }

        static float Git(float a, float h, float d) => Mathf.MoveTowards(a, h, d);
        static byte B(float x) => (byte)(Mathf.Clamp01(x) * 255 + .5f);
        void LateUpdate()
        {
            if (g == null || v == null || hc <= 0) return; float dt = Mathf.Min(VZTime.Dt, .05f); int k = 0, lo = int.MaxValue, hiX = -1; float k1 = 1 - Mathf.Exp(-14 * dt);
            for (int i = 0; i < g.Length; i++)
            {
                var q = g[i]; if (q == null) continue; int o = k++ * tn; var hr = Renk(q.h); var ks = q.ka.localScale; var kp = q.ka.anchoredPosition;
                float isiH = q.h.tur == 2 ? 1 : q.h.tur == 1 ? .35f : q.h.tur == 3 ? .8f : q.h.tur == 4 ? .6f : 0, sonH = q.h.sonuk ? 1 : 0, dolH = q.h.dolu && q.h.tur != 1 ? 1 : 0, muhH = q.h.kapali ? 1 : 0;
                bool ayni = !q.kirli && ks == q.ko && Mathf.Abs(q.dol - dolH) < .001f && Mathf.Abs(q.muh - muhH) < .001f && Mathf.Abs(q.isi - isiH) < .004f && Mathf.Abs(q.son - sonH) < .004f && Mathf.Abs(q.renk.r - hr.r) + Mathf.Abs(q.renk.g - hr.g) + Mathf.Abs(q.renk.b - hr.b) < .006f; if (!ayni)
                {
                    if (Mathf.Abs(q.renk.r - hr.r) + Mathf.Abs(q.renk.g - hr.g) + Mathf.Abs(q.renk.b - hr.b) < .012f) q.renk = hr; else q.renk = Color.Lerp(q.renk, hr, k1); q.isi = Git(q.isi, isiH, dt * 6); q.son = Git(q.son, sonH, dt * 6); q.dol = Git(q.dol, dolH, dt * (dolH > q.dol ? 2.6f : 4.5f)); q.muh = Git(q.muh, muhH, dt * 7); q.ko = ks; q.kirli = false; GozYaz(q, o, kp, ks); lo = Mathf.Min(lo, o); hiX = Mathf.Max(hiX, o + tn);
                }
                var us = q.us.localScale; if (us != q.uo) { q.uo = us; harfKirli = true; if (q.sus >= 0) SusYaz(q); }
                if ((q.harfR.r - q.h.harfRenk.r) * (q.harfR.r - q.h.harfRenk.r) + (q.harfR.g - q.h.harfRenk.g) * (q.harfR.g - q.h.harfRenk.g) + (q.harfR.a - q.h.harfRenk.a) * (q.harfR.a - q.h.harfRenk.a) > .00002f) { q.harfR = Color.Lerp(q.harfR, q.h.harfRenk, k1); harfKirli = true; }
            }
            if (hiX > lo) orgu.SetVertexBufferData(v, lo, lo, hiX - lo, 0, VZModel.Sessiz); if (susKur) SusKur(); sus.Yukle(); if (harfKirli) HarfYaz();
        }
        void GozYaz(G q, int o, Vector2 kp, Vector3 s)
        {
            const float SE = VZDunya.SE; float sx = hc * .988f * s.x, sy = hc * Mathf.Max(0, (s.x + s.y) * .5f), sz = hc * .988f / SE * s.y, X = O.x + q.yer.x / VZDunya.PX, Z = O.z + q.yer.y / VZDunya.PX / SE; byte tr = B(q.renk.r), tg = B(q.renk.g), tb = B(q.renk.b), ta = B(q.dol), dx = B(q.muh), dy = B(q.isi), dz = B(q.son); var t = kal.v;
            for (int j = 0; j < t.Length; j++)
            {
                var a = t[j]; Uc u; u.x = X + a.x * sx; u.y = VZDunya.PetekY + a.y * sy; u.z = Z + a.z * sz; u.nx = a.nx; u.ny = a.ny; u.nz = a.nz; u.nw = 0; u.r = a.r; u.g = a.g; u.b = a.b; u.m = a.m; u.ao = a.ao; u.w = a.w; u.par = a.par; u.mal = a.mal; u.tr = tr; u.tg = tg; u.tb = tb; u.ta = ta; u.dx = dx; u.dy = dy; u.dz = dz; u.dw = 0; u.lx = a.x; u.lz = a.z; v[o + j] = u;
            }
        }

        // ---------------- cicekler ----------------
        static readonly Dictionary<string, (float boy, float yat, float dik)> susOlc = new Dictionary<string, (float, float, float)> { ["c_gonca"] = (.178f, 26, .02f), ["c_gece0"] = (.178f, 26, .02f), ["c_kovan"] = (.200f, 30, .02f), ["c_joker"] = (.36f, 0, .02f), ["c_zambak"] = (.235f, -26, .10f), ["c_lavanta"] = (.225f, -20, .05f), ["c_akasya"] = (.225f, -28, .08f), ["c_kestane"] = (.215f, -14, .04f), ["c_yonca"] = (.215f, -16, .04f) };
        void SusKur() { susKur = false; sus.Temizle(); foreach (var q in g) if (q != null) { q.sus = -1; q.susAd = q.h.sus; if (q.h.sus != null) { q.sus = sus.Ekle(q.h.sus, SusM(q), null, 0); } } susR.enabled = sus.Sayi > 0; }
        Matrix4x4 SusM(G q)
        {
            if (!susOlc.TryGetValue(q.h.sus, out var m)) m = (.218f, -24, .09f); float s = m.boy * hc * q.h.susBoy * Mathf.Max(0, q.us.localScale.x), y = VZDunya.PetekY + (.295f + m.dik) * hc; var p = Dunya(q.yer + new Vector2(0, q.h.susY), 0); p.z -= m.dik * hc * .4f; if (m.yat > 0) p.z -= s * .62f;
            if (m.yat > 0) return VZModel.Dik(new Vector3(p.x, y, p.z), 0, new Vector3(s, s, s), .42f); return Matrix4x4.TRS(new Vector3(p.x, y, p.z), Quaternion.Euler(m.yat, 0, 0), new Vector3(s, s, s));
        }
        void SusYaz(G q) { if (q.sus >= 0 && q.h.sus == q.susAd) sus.Degis(q.sus, SusM(q)); }

        // ---------------- harfler ----------------
        void HarfYaz()
        {
            harfKirli = false; hv.Clear(); hcR.Clear(); hu.Clear(); hi.Clear(); foreach (var q in g)
            {
                if (q == null || q.h.harf == '\0') continue; int k = HARF.IndexOf(q.h.harf); if (k < 0) k = HARF.Length - 1; float b = q.h.harfBoy * hc * .5f; var s = q.us.localScale; if (s.x <= .01f) continue; var p = Dunya(q.yer + q.h.harfYer, VZDunya.PetekY + (.302f + .068f * q.dol) * hc); float x = b * s.x, z = b * s.y / VZDunya.SE;
                float u0 = (k % 8) / 8f, v0 = 1 - (k / 8 + 1) / 5f; int o = hv.Count; hv.Add(p + new Vector3(-x, 0, -z)); hv.Add(p + new Vector3(x, 0, -z)); hv.Add(p + new Vector3(x, 0, z)); hv.Add(p + new Vector3(-x, 0, z)); Color32 c = q.harfR; if (q.h.sonuk) c.a = (byte)(c.a * .45f); for (int j = 0; j < 4; j++) hcR.Add(c);
                hu.Add(new Vector2(u0, v0)); hu.Add(new Vector2(u0 + .125f, v0)); hu.Add(new Vector2(u0 + .125f, v0 + .2f)); hu.Add(new Vector2(u0, v0 + .2f)); hi.Add(o); hi.Add(o + 2); hi.Add(o + 1); hi.Add(o); hi.Add(o + 3); hi.Add(o + 2);
            }
            harfM.Clear(true); if (hv.Count == 0) return; harfM.SetVertices(hv); harfM.SetColors(hcR); harfM.SetUVs(0, hu); harfM.SetTriangles(hi, 0, false); harfM.bounds = new Bounds(O, new Vector3(30, 6, 40));
        }

        // ---------------- secim izi: kapaklarin ustunde yassi, parlak serit (mat orgu; ust uste binen ekler gorunmez) ----------------
        VZUc[] iv = new VZUc[2048]; int[] ix2 = new int[4096]; Material izMat; static readonly float[] kx = { -1, -.62f, 0, .62f, 1 }, ky = { 0, .72f, 1, .72f, 0 }, jt = { .370f, .405f, .445f, .5f, .555f, .595f, .630f }, jh = { .004f, .022f, .038f, .046f, .038f, .022f, .004f }, jn = { .30f, .35f, .25f, 0, -.25f, -.35f, -.30f };
        public float IzParla { set { if (izMat != null) izMat.SetFloat("_Isi", value); } }
        public void Iz(IList<int> yol, int bas, Color c)
        {
            int n = yol == null ? 0 : yol.Count - bas; if (n < 2) { izM.Clear(true); return; } float en = hc * .100f, yk = hc * .034f, y0 = VZDunya.PetekY + .290f * hc; const float SE = VZDunya.SE; int nv = 0, ni = 0; byte r = B(c.r), gg = B(c.g), b8 = B(c.b);
            int Ek(Vector2 p, float y, Vector3 nn) { nn.Normalize(); iv[nv] = new VZUc { x = O.x + p.x, y = y0 + y, z = O.z + p.y / SE, nx = (sbyte)(nn.x * 127), ny = (sbyte)(nn.y * 127), nz = (sbyte)(nn.z * 127), r = r, g = gg, b = b8, ao = 255, par = 140, mal = 5 }; return nv++; }
            void Uc3(int a, int b, int d) { ix2[ni++] = a; ix2[ni++] = b; ix2[ni++] = d; }
            // yalniz gozlerin ARASINI baglar (harfin ustunden gecmez): kenarin ustunden kavislenen, uclari yuvarlak kopru
            for (int i = 0; i < n - 1 && nv < 1960; i++)
            {
                Vector2 a = g[yol[bas + i]].yer / VZDunya.PX, b = g[yol[bas + i + 1]].yer / VZDunya.PX, d = (b - a).normalized, w = new Vector2(-d.y, d.x); int o = nv;
                for (int j = 0; j < 7; j++) { var m2 = Vector2.Lerp(a, b, jt[j]); float ek = jh[j] * hc; for (int k = 0; k < 5; k++) Ek(m2 + w * kx[k] * en, ek + ky[k] * yk, new Vector3(w.x * kx[k] - d.x * jn[j], .55f + ky[k], w.y * kx[k] - d.y * jn[j])); }
                for (int j = 0; j < 6; j++) for (int k = 0; k < 4; k++) { int q = o + j * 5 + k; Uc3(q, q + 1, q + 6); Uc3(q, q + 6, q + 5); }
                for (int u = 0; u < 2; u++)
                {
                    var c0 = Vector2.Lerp(a, b, u == 0 ? jt[0] : jt[6]); float ek = jh[0] * hc; int m = Ek(c0, ek + yk, Vector3.up), h0 = nv; for (int j = 0; j < 9; j++) { float t = (j - 4) * Mathf.PI / 8; var e = (u == 0 ? -d : d) * Mathf.Cos(t) + w * Mathf.Sin(t); Ek(c0 + e * en * .62f, ek + yk * .72f, new Vector3(e.x * .6f, 1.2f, e.y * .6f)); Ek(c0 + e * en, ek, new Vector3(e.x, .5f, e.y)); }
                    for (int j = 0; j < 8; j++) { int p = h0 + 2 * j, q = p + 2; if (u == 0) { Uc3(m, p, q); Uc3(p, p + 1, q + 1); Uc3(p, q + 1, q); } else { Uc3(m, q, p); Uc3(p, q, q + 1); Uc3(p, q + 1, p + 1); } }
                }
            }
            izM.Clear(true); VZModel.Yukle(izM, iv, nv, ix2, ni, new Bounds(O, new Vector3(30, 6, 40)));
        }
    }
}
