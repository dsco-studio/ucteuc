using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace MisafirGeliyor
{
    // Oda bakisinin olculeri. Kamera 52 derece yukaridan, dik izdusum: ekran X = x, ekran Y = CE*y + SE*(z - Hz). Birim: ekran genisliginin onda biri.
    public static class MGDuzen
    {
        public const float Egim = 52f; public static readonly float SE = Mathf.Sin(Egim * Mathf.Deg2Rad), CE = Mathf.Cos(Egim * Mathf.Deg2Rad); public const float Hz = -.95f;
        public const float DuvarZ = 6.18f, DolapZ = DuvarZ - 1.66f, DolapX = -1.95f, KapiX = 2.72f, SepetZ = -8.25f, SepetAra = 3.28f, HaliZ = -.55f;
        public const float UstY = 7.55f, AltY = -6.95f;        // dunyanin ekranda kaplamasi gereken aralik (dolap tepesi .. sepet etiketi alti)
        public static float EkranY(float y, float z) => CE * y + SE * (z - Hz);
        public static float SepetX(int k, int acik) => (k - (acik - 1) * .5f) * SepetAra;
        // dolap gozu: 0-2 ust raf, 3-5 alt raf, 6-7 dolabin ustu
        public static Vector3 Goz(int g) => g < 6 ? new Vector3(DolapX + (g % 3 - 1) * 1.76f, g < 3 ? 2.80f : .36f, DolapZ + .74f) : new Vector3(DolapX + (g == 6 ? 1.2f : -.3f), 5.34f, DolapZ + .62f);
    }

    // Tek kamera, tek gunes; oda ve ev sahnesi bunun altina kurulur.
    public class MGDunya : MonoBehaviour
    {
        public static MGDunya I; public Camera Kam; public Light Gunes; public Transform Kok; public float Ppu = 108; const float Uzak = 40, Yakin = 24, Son = 58;
        static readonly int gY = Shader.PropertyToID("uGunY"), gG = Shader.PropertyToID("uGun"), gK = Shader.PropertyToID("uGok"), gYe = Shader.PropertyToID("uYer"), gZ = Shader.PropertyToID("uZaman"), gC = Shader.PropertyToID("uCerez"); Vector3 yer; float cerezG = .55f;
        public static readonly Vector3 GunYonu = new Vector3(-.55f, .86f, -.42f).normalized;

        public static void Kur(Transform ust) { var g = new GameObject("Dunya"); g.transform.SetParent(ust, false); I = g.AddComponent<MGDunya>(); I.Hazirla(); }
        void Hazirla()
        {
            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) l.enabled = false;
            Kam = Camera.main; if (Kam == null) { var k = new GameObject("Kamera", typeof(Camera), typeof(AudioListener)); k.tag = "MainCamera"; Kam = k.GetComponent<Camera>(); }
            Kam.clearFlags = CameraClearFlags.SolidColor; Kam.backgroundColor = MGRenk.H("C98F62"); Kam.cullingMask = ~0; Kam.orthographic = true; Kam.allowHDR = false; Kam.allowMSAA = true; Kam.useOcclusionCulling = false; Kam.nearClipPlane = Yakin; Kam.farClipPlane = Son;
            var ek = Kam.GetUniversalAdditionalCameraData(); if (ek != null) { ek.renderPostProcessing = false; ek.renderShadows = true; ek.antialiasing = AntialiasingMode.None; ek.requiresDepthOption = CameraOverrideOption.Off; ek.requiresColorOption = CameraOverrideOption.Off; }
            if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset ra) { ra.shadowDistance = Son; if (Application.platform == RuntimePlatform.Android) ra.renderScale = .94f; }      // Android'de sahne hep ara dokuya cizilir (surucu renk farki)
            var gg = new GameObject("Gunes"); gg.transform.SetParent(transform, false); Gunes = gg.AddComponent<Light>(); Gunes.type = LightType.Directional; Gunes.shadows = LightShadows.Soft; Gunes.shadowStrength = 1; Gunes.shadowBias = .02f; Gunes.shadowNormalBias = .25f; gg.transform.rotation = Quaternion.LookRotation(-GunYonu); RenderSettings.sun = Gunes;
            Shader.SetGlobalTexture("tGur", MGModel.Doku("gurultu")); Shader.SetGlobalTexture("tOrtam", MGModel.Doku("ortam")); Shader.SetGlobalTexture("tCerez", MGModel.Doku("cerez")); Shader.SetGlobalTexture("tAtlas", MGModel.Doku("atlas")); MGYukseklik.Kur();
            Isik(0); MGEfekt.Kur(transform, Kam); var kk = new GameObject("Sahne"); kk.transform.SetParent(transform, false); Kok = kk.transform;
        }
        // 0 gunduz, 1 aksamustu, 2 gece
        public void Isik(int v)
        {
            Shader.SetGlobalVector(gY, GunYonu); cerezG = v == 0 ? .55f : v == 1 ? .75f : .10f;
            Shader.SetGlobalVector(gG, v == 0 ? new Vector3(1.16f, 1.03f, .85f) : v == 1 ? new Vector3(1.24f, .92f, .62f) : new Vector3(.62f, .60f, .80f)); Shader.SetGlobalVector(gK, v == 0 ? new Vector3(.42f, .43f, .50f) : v == 1 ? new Vector3(.44f, .38f, .46f) : new Vector3(.34f, .36f, .58f)); Shader.SetGlobalVector(gYe, v == 0 ? new Vector3(.32f, .25f, .21f) : v == 1 ? new Vector3(.34f, .23f, .20f) : new Vector3(.24f, .20f, .30f));
        }
        public Transform Temizle() { MGEfekt.Temizle(); MGYukseklik.Sifirla(); if (Kok != null) { Kok.gameObject.SetActive(false); Destroy(Kok.gameObject); } var kk = new GameObject("Sahne"); kk.transform.SetParent(transform, false); return Kok = kk.transform; }

        // oda kadraji: UstY ekranin ustunden ustPx, AltY altindan altPx iceride kalsin; genislik en az 10 birim gorunsun
        public void OdaKadraj(float ustPx, float altPx)
        {
            float H = Screen.height, W = MGSutun.W, b = MGDuzen.UstY - MGDuzen.AltY; Ppu = Mathf.Min(W / 10f, (H - ustPx - altPx) / b); float art = H - ustPx - altPx - b * Ppu;      // artan bosluk: ucte biri uste
            float ustY = H - ustPx - art * .30f, ortaY = MGDuzen.UstY - (ustY - H / 2) / Ppu; Kam.orthographicSize = H / (2 * Ppu); var q = Quaternion.Euler(MGDuzen.Egim, 0, 0); yer = new Vector3(0, 0, MGDuzen.Hz) + q * Vector3.up * ortaY - q * Vector3.forward * Uzak; Kam.transform.SetPositionAndRotation(yer, q);
        }
        public void Kadraj(float ppu, float egim, Vector3 hedef, Vector2 kayPx) { Ppu = ppu; Kam.orthographicSize = Screen.height / (2 * ppu); var q = Quaternion.Euler(egim, 0, 0); yer = hedef - q * Vector3.right * (kayPx.x / ppu) - q * Vector3.up * (kayPx.y / ppu) - q * Vector3.forward * Uzak; Kam.transform.SetPositionAndRotation(yer, q); }
        public Vector2 Ekrana(Vector3 w) => Kam.WorldToScreenPoint(w);
        public Ray Isin(Vector2 px) => Kam.ScreenPointToRay(px);
        // ekran noktasi -> y yuksekligindeki duzlem
        public Vector3 Zemin(Vector2 px, float y = 0) { var r = Isin(px); float t = (y - r.origin.y) / r.direction.y; return r.origin + r.direction * t; }

        float sars, sarsT = 1, sarsG; public void Sars(float guc, float sure = .3f) { if (MGSave.reduceMotion) return; if (sars > 0 && guc < sarsG * sars / sarsT) return; sars = sarsT = sure; sarsG = guc; }
        void LateUpdate()
        {
            float t = MGTime.T % 3600f; Shader.SetGlobalFloat(gZ, t); float s = MGSave.reduceMotion ? 0 : 1; Shader.SetGlobalVector(gC, new Vector4(.060f, .56f + s * (Mathf.Sin(t * .41f) * .012f + Mathf.Sin(t * .77f) * .005f), .44f + s * Mathf.Cos(t * .37f) * .010f, cerezG * (1 + s * .05f * Mathf.Sin(t * 1.1f))));
            Vector3 ek = Vector3.zero; if (sars > 0) { sars -= MGTime.Dt; float k = Mathf.Clamp01(sars / sarsT); ek = Kam.transform.rotation * new Vector3(Mathf.Sin(sars * 71f), Mathf.Cos(sars * 53f), 0) * (sarsG * k * k); } Kam.transform.position = yer + ek;
        }
    }

    // Yiginin yukseklik haritasi: cukurda kalan yerler koyulasir (golgelendiricide yigin()). Islemcide hazirlanir, degistikce yumusakca guncellenir.
    public static class MGYukseklik
    {
        public const int W = 64, H = 88; public const float X0 = -8f, Z0 = -11f, G = .25f;
        static Texture2D t; static readonly float[] ham = new float[W * H], a = new float[W * H], b = new float[W * H], ara = new float[W * H], simA = new float[W * H], simB = new float[W * H]; static readonly ushort[] px = new ushort[W * H * 2]; static float kal;
        public static void Kur() { if (t == null) t = new Texture2D(W, H, TextureFormat.RGHalf, false, true) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, name = "Yukseklik" }; Shader.SetGlobalTexture("tYuk", t); Shader.SetGlobalVector("uYuk", new Vector4(X0, Z0, 1 / (W * G), 1 / (H * G))); Sifirla(); }
        public static void Sifirla() { System.Array.Clear(ham, 0, ham.Length); System.Array.Clear(a, 0, a.Length); System.Array.Clear(b, 0, b.Length); System.Array.Clear(simA, 0, a.Length); System.Array.Clear(simB, 0, b.Length); kal = 0; Yukle(); }
        public static void Basla() { System.Array.Clear(ham, 0, ham.Length); }
        // hucreler: esyanin yukseklik parcasi (ince izgara G/2 degil, ayni G)
        public static void Bas(int i0, int j0, int nx, int nz, float[] h) { for (int i = 0; i < nx; i++) { int x = i0 + i; if (x < 0 || x >= W) continue; for (int j = 0; j < nz; j++) { int z = j0 + j; if (z < 0 || z >= H) continue; float v = h[i * nz + j]; int o = z * W + x; if (v > ham[o]) ham[o] = v; } } }
        public static void Bitir(bool hemen) { Bulanik(ham, a, 1.35f); Bulanik(ham, b, 3.6f); if (hemen) { System.Array.Copy(a, simA, a.Length); System.Array.Copy(b, simB, b.Length); kal = 0; Yukle(); } else kal = .30f; }
        public static void Guncelle(float dt) { if (kal <= 0) return; float k = Mathf.Clamp01(dt / Mathf.Max(kal, dt)); kal -= dt; for (int i = 0; i < simA.Length; i++) { simA[i] += (a[i] - simA[i]) * k; simB[i] += (b[i] - simB[i]) * k; } Yukle(); }
        static void Yukle() { if (t == null) return; for (int i = 0; i < simA.Length; i++) { px[i * 2] = Mathf.FloatToHalf(simA[i]); px[i * 2 + 1] = Mathf.FloatToHalf(simB[i]); } t.SetPixelData(px, 0); t.Apply(false); }
        // iki kez kutu bulanigi (yatay + dikey)
        static void Bulanik(float[] s, float[] d, float r) { int k = Mathf.Max(1, Mathf.RoundToInt(r)); Kutu(s, ara, k, true); Kutu(ara, d, k, false); System.Array.Copy(d, gec, d.Length); Kutu(gec, ara, k, true); Kutu(ara, d, k, false); }
        static readonly float[] gec = new float[W * H];
        static void Kutu(float[] s, float[] d, int r, bool yatay)
        {
            int n = yatay ? W : H, m = yatay ? H : W, ad = yatay ? 1 : W, sat = yatay ? W : 1; float ol = 1f / (2 * r + 1);
            for (int j = 0; j < m; j++) { int o = j * sat; float t = s[o] * (r + 1); for (int i = 1; i <= r; i++) t += s[o + Mathf.Min(i, n - 1) * ad]; for (int i = 0; i < n; i++) { d[o + i * ad] = t * ol; t += s[o + Mathf.Min(i + r + 1, n - 1) * ad] - s[o + Mathf.Max(i - r, 0) * ad]; } }
        }
    }
}
