using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace Vizir
{
    // 2.0: modeller tools/art3/*.py ciktisi (Resources/Model/*.bytes, PVM1). Uc nokta: yer, normal, renk + ton maskesi, (golge, salinim/parca, parlaklik, malzeme).
    [StructLayout(LayoutKind.Sequential, Pack = 1)] public struct VZUc { public float x, y, z; public sbyte nx, ny, nz, nw; public byte r, g, b, m, ao, w, par, mal; }
    public class VZKalip { public VZUc[] v; public int[] ix; public Vector3 lo, hi; }

    public static class VZModel
    {
        public static readonly VertexAttributeDescriptor[] Duzen =
        {
            new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4),
            new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.UNorm8, 4),
        };
        public const MeshUpdateFlags Sessiz = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontNotifyMeshUsers;
        static readonly Dictionary<string, VZKalip> kalip = new Dictionary<string, VZKalip>(); static readonly Dictionary<string, Mesh> orgu = new Dictionary<string, Mesh>();

        public static VZKalip Kalip(string ad)
        {
            if (kalip.TryGetValue(ad, out var k)) return k; var ta = Resources.Load<TextAsset>("Model/" + ad); if (ta == null) { Debug.LogError("Model yok: " + ad); return kalip[ad] = null; }
            var b = ta.bytes; int n = BitConverter.ToInt32(b, 4), t = BitConverter.ToInt32(b, 8); const int bas = 12, adim = 24; k = new VZKalip { v = MemoryMarshal.Cast<byte, VZUc>(new ReadOnlySpan<byte>(b, bas, n * adim)).ToArray(), ix = new int[t] }; int o = bas + n * adim;
            if (n < 65535) for (int i = 0; i < t; i++) k.ix[i] = b[o + 2 * i] | b[o + 2 * i + 1] << 8; else for (int i = 0; i < t; i++) k.ix[i] = BitConverter.ToInt32(b, o + 4 * i);
            k.lo = Vector3.one * 1e9f; k.hi = -k.lo; foreach (var u in k.v) { var p = new Vector3(u.x, u.y, u.z); k.lo = Vector3.Min(k.lo, p); k.hi = Vector3.Max(k.hi, p); } Resources.UnloadAsset(ta); return kalip[ad] = k;
        }
        public static Mesh Orgu(string ad)
        {
            if (orgu.TryGetValue(ad, out var m) && m != null) return m; var k = Kalip(ad); if (k == null) return null; m = new Mesh { name = ad }; Yukle(m, k.v, k.v.Length, k.ix, k.ix.Length, new Bounds((k.lo + k.hi) / 2, k.hi - k.lo + Vector3.one * .4f)); m.UploadMeshData(true); return orgu[ad] = m;
        }
        public static void Yukle(Mesh m, VZUc[] v, int nv, int[] ix, int ni, Bounds b)
        {
            m.SetVertexBufferParams(nv, Duzen); m.SetVertexBufferData(v, 0, 0, nv, 0, Sessiz); m.SetIndexBufferParams(ni, IndexFormat.UInt32); m.SetIndexBufferData(ix, 0, 0, ni, Sessiz); m.subMeshCount = 1; m.SetSubMesh(0, new SubMeshDescriptor(0, ni) { bounds = b, firstVertex = 0, vertexCount = nv }, Sessiz); m.bounds = b;
        }

        static readonly Dictionary<string, Shader> golg = new Dictionary<string, Shader>(); static Material nesne, nesneCift;
        public static Shader Golgelendirici(string ad) { if (golg.TryGetValue(ad, out var s) && s != null) return s; s = Resources.Load<Shader>("Shader/" + ad); if (s == null) Debug.LogError("Shader yok: " + ad); return golg[ad] = s; }
        public static Material Malzeme(string ad, int kuyruk = -1) { var m = new Material(Golgelendirici(ad)); if (kuyruk > 0) m.renderQueue = kuyruk; return m; }
        // hareketsiz her sey bu iki malzemeyle cizilir (cift: tac yaprak, yaprak gibi ince yuzeyler icin arka yuz de cizilir)
        public static Material Nesne { get { if (nesne == null) { nesne = Malzeme("VZNesne"); nesne.SetColor("uTon", Color.white); nesne.SetFloat("_Cull", 2); } return nesne; } }
        public static Material NesneCift { get { if (nesneCift == null) { nesneCift = Malzeme("VZNesne"); nesneCift.SetColor("uTon", Color.white); nesneCift.SetFloat("_Cull", 0); } return nesneCift; } }
        public static Texture2D Doku(string ad) { var t = Resources.Load<Texture2D>("Doku/" + ad); if (t == null) Debug.LogError("Doku yok: " + ad); return t; }

        public static MeshRenderer Koy(Transform ust, string ad, Mesh m, Material mal, bool golge = true)
        {
            var g = new GameObject(ad); g.transform.SetParent(ust, false); g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mal; r.shadowCastingMode = golge ? ShadowCastingMode.On : ShadowCastingMode.Off; r.receiveShadows = true; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; r.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion; return r;
        }
        public static Transform Bos(string ad, Transform ust) { var g = new GameObject(ad); g.transform.SetParent(ust, false); return g.transform; }
        // ayakta duran nesne: tabani yerde kalir, ustu geriye yatirilir (kamera 60 derece tepeden bakarken on yuzu gorunsun)
        public static Matrix4x4 Dik(Vector3 yer, float aci, Vector3 olcek, float yatik)
        {
            var m = Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(0, aci, 0), olcek); for (int c = 0; c < 3; c++) m[2, c] += yatik * m[1, c]; m[0, 3] = yer.x; m[1, 3] = yer.y; m[2, 3] = yer.z; return m;
        }
    }

    // Cok sayida modeli tek orguye toplar (tek cizim). Parcalar sonradan tek tek yerinden oynatilabilir (cicek acmasi, evin ziplamasi).
    public class VZYigin
    {
        struct Parca { public VZKalip k; public int v0; public Color c; public float sal, taban; }
        VZUc[] v = new VZUc[8192]; int[] ix = new int[16384]; int nv, ni, d0 = int.MaxValue, d1 = -1; readonly List<Parca> parca = new List<Parca>(); Mesh orgu; Bounds sinir; bool yapisal;
        public int Sayi => parca.Count; public int Ucgen => ni / 3; public Mesh Orgu { get { if (orgu == null) { orgu = new Mesh { name = "Yigin" }; orgu.MarkDynamic(); } return orgu; } }
        public void Temizle() { nv = ni = 0; parca.Clear(); d0 = int.MaxValue; d1 = -1; yapisal = true; }

        // sal: 0 durur, >0 yerden yukseklikle orantili salinir, <0 modelin kendi agirligi
        public int Ekle(string model, Matrix4x4 m, Color? ton = null, float sal = 0, float taban = 0)
        {
            var k = VZModel.Kalip(model); return k == null ? -1 : EkleK(k, m, ton, sal, taban);
        }
        public int EkleK(VZKalip k, Matrix4x4 m, Color? ton = null, float sal = 0, float taban = 0)
        {
            int n = k.v.Length, t = k.ix.Length;
            if (nv + n > v.Length) Array.Resize(ref v, Mathf.Max(v.Length * 2, nv + n)); if (ni + t > ix.Length) Array.Resize(ref ix, Mathf.Max(ix.Length * 2, ni + t));
            var q = k.ix; for (int i = 0; i < t; i++) ix[ni + i] = q[i] + nv; parca.Add(new Parca { k = k, v0 = nv, c = ton ?? Color.white, sal = sal, taban = taban }); nv += n; ni += t; yapisal = true; Yaz(parca.Count - 1, m); return parca.Count - 1;
        }
        public void Degis(int i, Matrix4x4 m) { if (i >= 0 && i < parca.Count) Yaz(i, m); }
        void Yaz(int i, Matrix4x4 m)
        {
            var p = parca[i]; var s = p.k.v; int o = p.v0; float a = m.m00, b = m.m01, c = m.m02, d = m.m10, e = m.m11, f = m.m12, g = m.m20, h = m.m21, l = m.m22, tx = m.m03, ty = m.m13, tz = m.m23;
            // normal: ters-devrik (kofaktor)
            float A = e * l - f * h, B = f * g - d * l, C = d * h - e * g, D = c * h - b * l, E = a * l - c * g, F = b * g - a * h, G = b * f - c * e, H = c * d - a * f, I = a * e - b * d; float det = a * A + b * B + c * C; float isr = det < 0 ? -1 : 1;
            float cr = p.c.r, cg = p.c.g, cb = p.c.b; bool boya = cr < .999f || cg < .999f || cb < .999f;
            for (int j = 0; j < s.Length; j++)
            {
                var u = s[j]; float x = u.x, y = u.y, z = u.z; u.x = a * x + b * y + c * z + tx; u.y = d * x + e * y + f * z + ty; u.z = g * x + h * y + l * z + tz;
                float nx = u.nx, ny = u.ny, nz = u.nz, X = A * nx + B * ny + C * nz, Y = D * nx + E * ny + F * nz, Z = G * nx + H * ny + I * nz, q = X * X + Y * Y + Z * Z; q = q > 1e-12f ? isr * 127f / Mathf.Sqrt(q) : 0; u.nx = (sbyte)(X * q); u.ny = (sbyte)(Y * q); u.nz = (sbyte)(Z * q);
                if (boya) { float w = u.m / 255f; if (w > 0) { u.r = (byte)(u.r * (1 - w + w * cr)); u.g = (byte)(u.g * (1 - w + w * cg)); u.b = (byte)(u.b * (1 - w + w * cb)); } } u.m = 0;
                if (p.sal >= 0) u.w = p.sal > 0 ? (byte)(255 * Mathf.Clamp01((u.y - p.taban) * p.sal)) : (byte)0; v[o + j] = u;
            }
            d0 = Mathf.Min(d0, o); d1 = Mathf.Max(d1, o + s.Length);
        }
        public void Yukle()
        {
            var m = Orgu; if (yapisal) { sinir = new Bounds(); if (nv > 0) { Vector3 lo = Vector3.one * 1e9f, hi = -lo; for (int i = 0; i < nv; i++) { var p = new Vector3(v[i].x, v[i].y, v[i].z); lo = Vector3.Min(lo, p); hi = Vector3.Max(hi, p); } sinir = new Bounds((lo + hi) / 2, hi - lo + Vector3.one * 2); } m.Clear(); if (nv > 0) VZModel.Yukle(m, v, nv, ix, ni, sinir); yapisal = false; }
            else if (d1 > d0) m.SetVertexBufferData(v, d0, d0, d1 - d0, 0, VZModel.Sessiz); d0 = int.MaxValue; d1 = -1;
        }
        // bir daha degismeyecekse islemci kopyasini birak
        public void Dondur() { Yukle(); v = new VZUc[0]; ix = new int[0]; parca.Clear(); nv = ni = 0; yapisal = false; }
        public void Yoket() { if (orgu != null) UnityEngine.Object.Destroy(orgu); orgu = null; }
    }
}
