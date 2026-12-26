using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace MisafirGeliyor
{
    // Orgu + islemcideki kopyasi (dokunma isini ve yukseklik haritasi icin)
    public sealed class MGOrgu { public string ad; public Mesh m; public Vector3[] P; public ushort[] F; public Vector3 lo, hi; public Vector3 Orta => (lo + hi) * .5f; public Vector3 Boy => hi - lo; }

    // Modeller: tools/art3/*.py ciktisi (Resources/Model/*.bytes, MGM1, 28 bayt/uc). Uc nokta duzeni dogrudan GPU'ya yuklenir.
    public static class MGModel
    {
        static readonly Dictionary<string, MGOrgu> cep = new Dictionary<string, MGOrgu>(); const MeshUpdateFlags MF = MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices;
        static readonly VertexAttributeDescriptor[] duzen =
        {
            new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4),
            new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.UNorm16, 2),
        };
        public static Mesh Al(string ad) => Orgu(ad, false)?.m;
        // islemci: dokunma/yukseklik icin konum ve ucgenler de tutulsun mu
        public static MGOrgu Orgu(string ad, bool islemci = true)
        {
            if (cep.TryGetValue(ad, out var o) && (o == null || !islemci || o.P != null)) return o; var ta = Resources.Load<TextAsset>("Model/" + ad); if (ta == null) { Debug.LogError("Misafir: model yok: " + ad); return cep[ad] = null; }
            var b = ta.bytes; int n = BitConverter.ToInt32(b, 4), t = BitConverter.ToInt32(b, 8); const int bas = 12, adim = 28; bool kisa = n < 65535; int ib = t * (kisa ? 2 : 4); bool yeni = o == null; if (yeni) o = new MGOrgu { ad = ad };
            var P = new Vector3[n]; Vector3 lo = Vector3.one * 1e9f, hi = -lo; for (int i = 0; i < n; i++) { int k = bas + i * adim; var p = new Vector3(BitConverter.ToSingle(b, k), BitConverter.ToSingle(b, k + 4), BitConverter.ToSingle(b, k + 8)); P[i] = p; lo = Vector3.Min(lo, p); hi = Vector3.Max(hi, p); } o.lo = lo; o.hi = hi;
            if (islemci && kisa) { o.P = P; o.F = new ushort[t]; Buffer.BlockCopy(b, bas + n * adim, o.F, 0, t * 2); }
            if (yeni)
            {
                var m = new Mesh { name = ad }; m.SetVertexBufferParams(n, duzen); m.SetVertexBufferData(b, bas, 0, n * adim, 0, MF); m.SetIndexBufferParams(t, kisa ? IndexFormat.UInt16 : IndexFormat.UInt32); m.SetIndexBufferData(b, bas + n * adim, 0, ib, MF);
                var sm = new SubMeshDescriptor(0, t) { bounds = new Bounds((lo + hi) / 2, hi - lo + Vector3.one * .2f), firstVertex = 0, vertexCount = n }; m.subMeshCount = 1; m.SetSubMesh(0, sm, MF); m.bounds = sm.bounds; m.UploadMeshData(true); o.m = m;
            }
            Resources.UnloadAsset(ta); return cep[ad] = o;
        }

        static Shader nesne; static readonly Dictionary<string, Material> mal = new Dictionary<string, Material>(); public static readonly int iTon = Shader.PropertyToID("_Ton"), iEk = Shader.PropertyToID("_Ek");
        public static Shader Golgelendirici(string ad) { var s = Resources.Load<Shader>("Shader/" + ad); if (s == null) Debug.LogError("Misafir: golgelendirici yok: " + ad); return s; }
        public static Material Yeni(Color ton) { if (nesne == null) nesne = Golgelendirici("MGNesne"); var m = new Material(nesne) { enableInstancing = true, name = "Nesne" }; m.SetColor(iTon, ton); return m; }
        public static Material Malzeme(Color ton) { string k = ColorUtility.ToHtmlStringRGB(ton); if (mal.TryGetValue(k, out var m) && m != null) return m; return mal[k] = Yeni(ton); }
        // zemin, duvar, hali: olcek+kayma, (parlaklik, hav, yigin golgesi, dik mi)
        public static Material Yuzey(string doku, Vector4 olcek, Vector4 oz, Color ton) { var m = new Material(Golgelendirici("MGYuzey")) { name = "Yuzey " + doku }; m.SetTexture("tYuz", Doku(doku)); m.SetVector("uYz", olcek); m.SetVector("uYo", oz); m.SetColor(iTon, ton); return m; }
        public static Texture2D Doku(string ad) { var t = Resources.Load<Texture2D>("Doku/" + ad); if (t == null) Debug.LogError("Misafir: doku yok: " + ad); return t; }

        public static MeshRenderer Koy(Transform ust, string model, Vector3 yer, float aci = 0, float olcek = 1, Material m = null, bool golge = true) => KoyDon(ust, model, yer, Quaternion.Euler(0, aci, 0), Vector3.one * olcek, m, golge);
        public static MeshRenderer KoyDon(Transform ust, string model, Vector3 yer, Quaternion don, Vector3 olcek, Material m = null, bool golge = true)
        {
            var g = new GameObject(model); var t = g.transform; t.SetParent(ust, false); t.localPosition = yer; t.localRotation = don; t.localScale = olcek; g.AddComponent<MeshFilter>().sharedMesh = Al(model); var r = g.AddComponent<MeshRenderer>();
            r.sharedMaterial = m != null ? m : Malzeme(Color.white); r.shadowCastingMode = golge ? ShadowCastingMode.On : ShadowCastingMode.Off; r.receiveShadows = true; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; r.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion; return r;
        }
    }

    // Toplu cizim: her model tek cagri. Kare basina Basla() -> Ekle(..) -> Ciz(). Diziler sabit boydadir, bellek ayrilmaz.
    public sealed class MGToplu
    {
        const int Cok = 160;
        sealed class Grup
        {
            public Mesh orgu; public int n; public readonly Matrix4x4[] m = new Matrix4x4[Cok]; public readonly Vector4[] ton = new Vector4[Cok], ek = new Vector4[Cok]; public readonly MaterialPropertyBlock b = new MaterialPropertyBlock();
        }
        readonly Dictionary<string, Grup> g = new Dictionary<string, Grup>(); readonly List<Grup> l = new List<Grup>(); readonly Material mal = MGModel.Yeni(Color.white); static readonly Bounds sinir = new Bounds(Vector3.zero, Vector3.one * 60);
        public void Basla() { for (int i = 0; i < l.Count; i++) l[i].n = 0; }
        public void Ekle(string ad, in Matrix4x4 m, Color ton, Vector4 ek)
        {
            if (!g.TryGetValue(ad, out var q)) { g[ad] = q = new Grup { orgu = MGModel.Al(ad) }; l.Add(q); } if (q.n >= Cok || q.orgu == null) return; q.m[q.n] = m; q.ton[q.n] = ton; q.ek[q.n++] = ek;
        }
        public void Ciz()
        {
            for (int i = 0; i < l.Count; i++)
            {
                var q = l[i]; if (q.n == 0) continue; q.b.SetVectorArray(MGModel.iTon, q.ton); q.b.SetVectorArray(MGModel.iEk, q.ek);
                var rp = new RenderParams(mal) { worldBounds = sinir, matProps = q.b, shadowCastingMode = ShadowCastingMode.On, receiveShadows = true, lightProbeUsage = LightProbeUsage.Off, reflectionProbeUsage = ReflectionProbeUsage.Off, motionVectorMode = MotionVectorGenerationMode.ForceNoMotion }; Graphics.RenderMeshInstanced(rp, q.orgu, 0, q.m, q.n);
            }
        }
    }
}
