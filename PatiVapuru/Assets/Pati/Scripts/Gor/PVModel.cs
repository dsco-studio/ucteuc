using System;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace PatiVapuru
{
    // Modeller: tools/art/model/disa.py ciktisi (Resources/Model/*.bytes). Ucgen/uc nokta duzeni dogrudan GPU'ya yuklenir.
    public static class PVModel
    {
        static readonly Dictionary<string, Mesh> cep = new Dictionary<string, Mesh>();
        static readonly VertexAttributeDescriptor[] duzen =
        {
            new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3), new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.SNorm8, 4),
            new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4), new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.UNorm8, 4),
        };
        public static Mesh Al(string ad)
        {
            if (cep.TryGetValue(ad, out var m)) return m; var ta = Resources.Load<TextAsset>("Model/" + ad); if (ta == null) { Debug.LogError("PVModel yok: " + ad); return cep[ad] = null; }
            var b = ta.bytes; int n = BitConverter.ToInt32(b, 4), t = BitConverter.ToInt32(b, 8); const int bas = 12, adim = 24; bool kisa = n < 65535; int ib = t * (kisa ? 2 : 4);
            m = new Mesh { name = ad }; m.SetVertexBufferParams(n, duzen); m.SetVertexBufferData(b, bas, 0, n * adim, 0, MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices);
            m.SetIndexBufferParams(t, kisa ? IndexFormat.UInt16 : IndexFormat.UInt32); m.SetIndexBufferData(b, bas + n * adim, 0, ib, MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices);
            Vector3 lo = Vector3.one * 1e9f, hi = -lo; for (int i = 0; i < n; i++) { int o = bas + i * adim; var p = new Vector3(BitConverter.ToSingle(b, o), BitConverter.ToSingle(b, o + 4), BitConverter.ToSingle(b, o + 8)); lo = Vector3.Min(lo, p); hi = Vector3.Max(hi, p); }
            var sm = new SubMeshDescriptor(0, t) { bounds = new Bounds((lo + hi) / 2, hi - lo), firstVertex = 0, vertexCount = n }; m.subMeshCount = 1; m.SetSubMesh(0, sm, MeshUpdateFlags.DontRecalculateBounds | MeshUpdateFlags.DontValidateIndices); m.bounds = sm.bounds; m.UploadMeshData(true);
            Resources.UnloadAsset(ta); return cep[ad] = m;
        }

        // malzemeler: ayni gorunum = ayni malzeme (SRP toplu cizim)
        static readonly Dictionary<string, Material> mal = new Dictionary<string, Material>(); static Shader oy;
        static readonly int iTon = Shader.PropertyToID("_Ton"), iTon2 = Shader.PropertyToID("_Ton2"), iIki = Shader.PropertyToID("_Iki"), iNefes = Shader.PropertyToID("_Nefes"), iSalla = Shader.PropertyToID("_Salla"), iVurgu = Shader.PropertyToID("_Vurgu");
        public static Material Malzeme(Color ton, Color? ton2 = null, float nefes = 0, float salla = 0, float vurgu = 0, bool desen = false)
        {
            string k = ColorUtility.ToHtmlStringRGB(ton) + (ton2.HasValue ? "+" + ColorUtility.ToHtmlStringRGB(ton2.Value) : "") + "|" + nefes.ToString("0.000") + "|" + salla.ToString("0.000") + "|" + vurgu.ToString("0.00") + (desen ? "|d" : "");
            if (mal.TryGetValue(k, out var m) && m != null) return m; if (oy == null) oy = Resources.Load<Shader>("Shader/PVOyuncak");
            m = new Material(oy) { name = k, enableInstancing = true }; m.SetColor(iTon, ton); m.SetColor(iTon2, ton2 ?? ton); m.SetFloat(iIki, ton2.HasValue ? 1 : 0); m.SetFloat(iNefes, nefes); m.SetFloat(iSalla, salla); m.SetFloat(iVurgu, vurgu); m.SetFloat("_Desen", desen ? 1 : 0); return mal[k] = m;
        }
        public static MeshRenderer Koy(Transform ust, string model, Vector3 yer, float aci = 0, float olcek = 1, Material m = null, bool golge = true)
        {
            var g = new GameObject(model); var t = g.transform; t.SetParent(ust, false); t.localPosition = yer; t.localRotation = Quaternion.Euler(0, aci, 0); t.localScale = Vector3.one * olcek;
            g.AddComponent<MeshFilter>().sharedMesh = Al(model); var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = m != null ? m : Malzeme(Color.white); r.shadowCastingMode = golge ? ShadowCastingMode.On : ShadowCastingMode.Off; r.receiveShadows = true;
            r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; r.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion; return r;
        }
    }

    public static class PVPalet
    {
        // 0 kirmizi 1 turuncu 2 sari 3 yesil 4 mavi 5 mor 6 pembe 7 kara 8 beyaz
        public static readonly Color[] Renk = { PVRenk.H("EF4444"), PVRenk.H("FF8A1F"), PVRenk.H("FFC928"), PVRenk.H("37B34A"), PVRenk.H("2F80FF"), PVRenk.H("8B52E8"), PVRenk.H("FF7DB4"), PVRenk.H("454A63"), PVRenk.H("F7EFE2") };
        public static readonly Color Gizli = PVRenk.H("AEB9CF"), Tekir = PVRenk.H("F2A65A");
        // renk koru modunda ek isaret: atlas gozu
        public static readonly int[] Isaret = { 3, 13, 2, 11, 7, 6, 5, 4, 10 };
    }
}
