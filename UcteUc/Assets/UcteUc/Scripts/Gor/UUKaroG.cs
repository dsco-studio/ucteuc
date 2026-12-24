using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace UcteUc
{
    // Karolarin ve ustlerindeki kabartma esyalarin toplu cizimi: her tur (blok, esya resmi, engel modeli) tek cizim cagrisi.
    // Her karede: Basla() -> Ekle(..) -> Ciz(). Dizi boylari sabittir (Cok), bellek ayrilmaz.
    public sealed class UUKaroG
    {
        public const int Cok = 192;
        static readonly int iEk = Shader.PropertyToID("_Ek"), iEs = Shader.PropertyToID("tEs"), iKb = Shader.PropertyToID("tKb"), iKab = Shader.PropertyToID("uKab");
        public sealed class Grup
        {
            public Mesh orgu; public Material mal; public int n; public bool golge, ozel; readonly Matrix4x4[] m = new Matrix4x4[Cok]; readonly Vector4[] ek; readonly MaterialPropertyBlock b;
            public Grup(Mesh orgu, Material mal, bool golge, bool ekli) { this.orgu = orgu; this.mal = mal; this.golge = golge; if (ekli) { ek = new Vector4[Cok]; b = new MaterialPropertyBlock(); } }
            public void Ekle(in Matrix4x4 x) { if (n < Cok) m[n++] = x; }
            public void Ekle(in Matrix4x4 x, in Vector4 e) { if (n < Cok) { ek[n] = e; m[n++] = x; } }
            public void Ciz(in Bounds sinir)
            {
                if (n == 0 || orgu == null || mal == null) return; if (b != null) b.SetVectorArray(iEk, ek);
                var rp = new RenderParams(mal) { worldBounds = sinir, matProps = b, shadowCastingMode = golge ? ShadowCastingMode.On : ShadowCastingMode.Off, receiveShadows = true, lightProbeUsage = LightProbeUsage.Off, reflectionProbeUsage = ReflectionProbeUsage.Off, motionVectorMode = MotionVectorGenerationMode.ForceNoMotion };
                Graphics.RenderMeshInstanced(rp, orgu, 0, m, n);
            }
        }
        public readonly Grup Blok; readonly Dictionary<string, Grup> esya = new Dictionary<string, Grup>(), model = new Dictionary<string, Grup>(); readonly List<Grup> hepsi = new List<Grup>(); readonly Shader esG; readonly Mesh izgara;

        public UUKaroG()
        {
            Blok = new Grup(UUModel.Al("karo"), new Material(UUModel.Golgelendirici("UUKaro")) { enableInstancing = true, name = "Karo" }, true, true); hepsi.Add(Blok); esG = UUModel.Golgelendirici("UUEsya"); izgara = UUModel.Al("izgara");
        }
        // esya / ikon kabartmasi: renk Resources/Art/<ad>, kabartma Resources/Kabart/<ad>
        public Grup Esya(string ad)
        {
            if (ad == null) return null; if (esya.TryGetValue(ad, out var g)) return g; var t = Resources.Load<Texture2D>("Art/" + ad); if (t == null) return esya[ad] = null;
            var m = new Material(esG) { enableInstancing = true, name = ad }; m.SetTexture(iEs, t); var k = Resources.Load<Texture2D>("Kabart/" + ad); if (k != null) m.SetTexture(iKb, k); m.SetVector(iKab, ad.StartsWith("ob_zincir") ? new Vector4(.17f, .62f, .9f, 0) : ad.StartsWith("ob_cuval") ? new Vector4(.17f, .55f, .15f, 0) : ad.StartsWith("ic_") ? new Vector4(.15f, .55f, .8f, 0) : new Vector4(.13f, .52f, .7f, 0));
            if (ad.StartsWith("ob_") && !ad.StartsWith("ob_cuval")) m.renderQueue = 3010; g = new Grup(izgara, m, false, true); esya[ad] = g; hepsi.Add(g); return g;
        }
        public Grup Model(string ad, bool golge = true, float isi = 0) { string k = ad + isi; if (model.TryGetValue(k, out var g)) return g; g = new Grup(UUModel.Al(ad), UUModel.Malzeme(Color.white, isi), golge, false); model[k] = g; hepsi.Add(g); return g; }
        public Grup Cam() { if (model.TryGetValue("cam", out var g)) return g; g = new Grup(UUModel.Al("cam"), new Material(UUModel.Golgelendirici("UUCam")) { enableInstancing = true, name = "Cam" }, false, true); model["cam"] = g; hepsi.Add(g); return g; }

        public void Basla() { for (int i = 0; i < hepsi.Count; i++) hepsi[i].n = 0; }
        public void Ciz(in Bounds sinir) { for (int i = 0; i < hepsi.Count; i++) hepsi[i].Ciz(sinir); }
        // yeni bolumde kullanilmayan esyalarin malzemesi birakilir (bellek buyumesin)
        public void Birak(HashSet<string> kalan)
        {
            var sil = new List<string>(); foreach (var kv in esya) if (kv.Value == null || kv.Key.StartsWith("es_") && !kalan.Contains(kv.Key)) sil.Add(kv.Key);
            foreach (var k in sil) { var g = esya[k]; esya.Remove(k); if (g != null) { hepsi.Remove(g); Object.Destroy(g.mal); } }
        }
    }
}
