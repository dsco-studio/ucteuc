using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace PatiVapuru
{
    // Tek kamera, tek gunes, su duzlemi ve kiyi uzaklik haritasi. Oyun ve Kedi Sahili sahneleri bunun altina kurulur.
    public class PVDunya : MonoBehaviour
    {
        public static PVDunya I; public Camera Kam; public Light Gunes; public Transform Kok; Texture2D kiyi; MeshRenderer su; Material suM;
        static readonly int gGun = Shader.PropertyToID("_PVGun"), gGok = Shader.PropertyToID("_PVGok"), gYer = Shader.PropertyToID("_PVYer"), gZaman = Shader.PropertyToID("_PVZaman"), gKiyi = Shader.PropertyToID("_PVKiyi"), gKiyiST = Shader.PropertyToID("_PVKiyiST");
        public const float Egim = 58;

        public static void Kur(Transform ust)
        {
            var g = new GameObject("Dunya"); g.transform.SetParent(ust, false); I = g.AddComponent<PVDunya>(); I.Hazirla();
        }
        void Hazirla()
        {
            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) l.enabled = false;
            Kam = Camera.main; if (Kam == null) { var k = new GameObject("Kamera", typeof(Camera), typeof(AudioListener)); k.tag = "MainCamera"; Kam = k.GetComponent<Camera>(); }
            Kam.clearFlags = CameraClearFlags.SolidColor; Kam.backgroundColor = PVRenk.H("33B9D6"); Kam.cullingMask = ~0; Kam.orthographic = true; Kam.allowHDR = false; Kam.allowMSAA = true; Kam.useOcclusionCulling = false; Kam.transform.rotation = Quaternion.Euler(Egim, 0, 0); Kam.nearClipPlane = 1; Kam.farClipPlane = 70;
            var ek = Kam.GetUniversalAdditionalCameraData(); if (ek != null) { ek.renderPostProcessing = false; ek.renderShadows = true; ek.antialiasing = AntialiasingMode.None; ek.requiresDepthOption = CameraOverrideOption.Off; ek.requiresColorOption = CameraOverrideOption.Off; }
            // Android'de sahne hep ara dokuya cizilir (.94, gozle ayirt edilmez): dogrudan ekrana cizimde sanal telefonun Vulkan surucusu renkleri koyu gosterdi
            if (Application.platform == RuntimePlatform.Android && GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset ra) ra.renderScale = .94f;
            var gg = new GameObject("Gunes"); gg.transform.SetParent(transform, false); Gunes = gg.AddComponent<Light>(); Gunes.type = LightType.Directional; Gunes.shadows = LightShadows.Soft; Gunes.shadowStrength = 1; Gunes.shadowBias = 0.02f; Gunes.shadowNormalBias = 0.35f; gg.transform.rotation = Quaternion.Euler(52, -34, 0); RenderSettings.sun = Gunes;
            Isik(false);
            suM = new Material(Resources.Load<Shader>("Shader/PVSu")); suM.SetTexture("_Isik", Resources.Load<Texture2D>("Art/su_isik"));
            var m = new Mesh { name = "Su" }; m.SetVertices(new List<Vector3> { new Vector3(-60, 0, -60), new Vector3(60, 0, -60), new Vector3(60, 0, 60), new Vector3(-60, 0, 60) }); m.SetTriangles(new[] { 0, 3, 2, 0, 2, 1 }, 0); m.RecalculateBounds();
            var s = new GameObject("Su"); s.transform.SetParent(transform, false); s.AddComponent<MeshFilter>().sharedMesh = m; su = s.AddComponent<MeshRenderer>(); su.sharedMaterial = suM; su.shadowCastingMode = ShadowCastingMode.Off;
            kiyi = new Texture2D(KW, KH, TextureFormat.R8, false, true) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear }; PVEfekt.Kur(transform, Kam);
            var kk = new GameObject("Sahne"); kk.transform.SetParent(transform, false); Kok = kk.transform;
        }
        // gunduz / gun batimi isigi
        public void Isik(bool aksam)
        {
            Shader.SetGlobalColor(gGun, aksam ? new Color(.80f, .49f, .34f) : new Color(.75f, .70f, .61f)); Shader.SetGlobalColor(gGok, aksam ? new Color(.36f, .34f, .54f) : new Color(.40f, .45f, .54f)); Shader.SetGlobalColor(gYer, aksam ? new Color(.27f, .20f, .30f) : new Color(.27f, .29f, .31f));
        }
        // Gece Seferi: ay isigi (kedi renkleri ayirt edilecek kadar aydinlik)
        public void Gece() { Shader.SetGlobalColor(gGun, new Color(.40f, .43f, .66f)); Shader.SetGlobalColor(gGok, new Color(.27f, .29f, .54f)); Shader.SetGlobalColor(gYer, new Color(.20f, .19f, .38f)); }
        void Update() { Shader.SetGlobalFloat(gZaman, PVTime.T % 3600f); }
        public Transform Temizle() { PVEfekt.Temizle(); if (Kok != null) { Kok.gameObject.SetActive(false); Destroy(Kok.gameObject); } var kk = new GameObject("Sahne"); kk.transform.SetParent(transform, false); return Kok = kk.transform; }

        // ---- kiyi haritasi ----
        const int KW = 96, KH = 160; public struct Kutu { public float x0, z0, x1, z1; public Kutu(float a, float b, float c, float d) { x0 = a; z0 = b; x1 = c; z1 = d; } }
        public void Kiyi(List<Kutu> k, List<Vector3> daire, Rect alan)
        {
            var px = new byte[KW * KH];
            for (int j = 0; j < KH; j++) for (int i = 0; i < KW; i++)
                {
                    float x = alan.xMin + (i + .5f) / KW * alan.width, z = alan.yMin + (j + .5f) / KH * alan.height, d = 9;
                    foreach (var q in k) { float dx = Mathf.Max(q.x0 - x, 0, x - q.x1), dz = Mathf.Max(q.z0 - z, 0, z - q.z1); float e = Mathf.Sqrt(dx * dx + dz * dz); if (e < d) d = e; }
                    if (daire != null) foreach (var c in daire) { float e = Mathf.Sqrt((x - c.x) * (x - c.x) + (z - c.y) * (z - c.y)) - c.z; if (e < d) d = Mathf.Max(0, e); }
                    px[j * KW + i] = (byte)Mathf.Clamp(Mathf.RoundToInt(d / 3f * 255), 0, 255);
                }
            kiyi.LoadRawTextureData(px); kiyi.Apply(false); Shader.SetGlobalTexture(gKiyi, kiyi); Shader.SetGlobalVector(gKiyiST, new Vector4(alan.xMin, alan.yMin, 1 / alan.width, 1 / alan.height));
        }
        // ekran noktasi -> y yuksekligindeki duzlem
        public Vector3 Zemin(Vector2 ekran, float y = 0) { var r = Kam.ScreenPointToRay(ekran); float t = (y - r.origin.y) / r.direction.y; return r.origin + r.direction * t; }
        // Kedi Sahili kadraji: on rihtim ekranda onPx yuksekliginde; genislik 11.6 birim
        public float EvPpu = 90; public const float EvEgim = 40;
        public void EvKadraj(float onPx, float sf)
        {
            EvPpu = Mathf.Min(PVSutun.W / 11.3f, Screen.height / 19.5f); Kam.orthographic = true; Kam.orthographicSize = Screen.height / (2 * EvPpu); Kam.transform.rotation = Quaternion.Euler(EvEgim, 0, 0); var t = Kam.transform; float f = (onPx - Screen.height / 2f) / EvPpu; t.position = new Vector3(0, .36f, -4.4f) - t.up * f - t.forward * 34;
        }
        // kamera: verilen zemin noktasi ekranin (px) noktasina gelsin; olcek px/birim
        public void Yerlestir(float pxBirim, Vector2 ekranPx, Vector3 zeminNokta)
        {
            Kam.orthographic = true; Kam.orthographicSize = Screen.height / (2 * pxBirim); Kam.transform.rotation = Quaternion.Euler(Egim, 0, 0); var t = Kam.transform; Vector2 f = (ekranPx - new Vector2(Screen.width, Screen.height) / 2) / pxBirim; t.position = zeminNokta - t.right * f.x - t.up * f.y - t.forward * 34;
        }
    }

    // gece feneri: direk + yumusak isik halesi
    public class PVFener : MonoBehaviour
    {
        float t; public static void Koy(Transform ust, Vector3 yer) { PVModel.Koy(ust, "fener", yer, 0, .92f).gameObject.AddComponent<PVFener>().t = Random.value * .6f; }
        void Update() { t -= PVTime.Dt; if (t > 0) return; t = .7f; var p = transform.position; PVEfekt.Hava(p + new Vector3(0, 1.12f, -.05f), Vector3.zero, PVEfekt.Goz.Nokta, 1.7f, 1.9f, 1.5f, new Color(1, .84f, .45f, .5f)); PVEfekt.Hava(p + new Vector3(0, 1.12f, -.08f), Vector3.zero, PVEfekt.Goz.Nokta, .34f, .36f, 1.5f, new Color(1, .95f, .72f, .75f)); }
    }

    // suda hafif yuzme
    public class PVYuz : MonoBehaviour
    {
        public float gen = .035f, egim = 2.2f; float f; Vector3 ilk; Quaternion q; void Awake() { f = Random.value * 9; } void Start() { ilk = transform.localPosition; q = transform.localRotation; }
        void Update() { float t = PVTime.T * 1.5f + f; transform.localPosition = ilk + new Vector3(0, Mathf.Sin(t) * gen, 0); transform.localRotation = q * Quaternion.Euler(Mathf.Sin(t * .8f) * egim, 0, Mathf.Cos(t * .9f) * egim); }
    }

    // marti: gokyuzunde suzulur ya da bir yere konar
    public class PVMarti : MonoBehaviour
    {
        Transform sag, sol; float f, t, sure; Vector3 a, b; bool kon; float cirp;
        public static PVMarti Koy(Transform ust, Vector3 yer, float olcek, bool konmus, float aci = 150)
        {
            var g = new GameObject("Marti"); g.transform.SetParent(ust, false); g.transform.localPosition = yer; g.transform.localScale = Vector3.one * olcek; g.transform.localRotation = Quaternion.Euler(0, aci, 0); var m = g.AddComponent<PVMarti>(); PVModel.Koy(g.transform, "marti", Vector3.zero);
            m.sag = PVModel.Koy(g.transform, "kanat_sag", new Vector3(.06f, .24f, 0)).transform; m.sol = PVModel.Koy(g.transform, "kanat_sol", new Vector3(-.06f, .24f, 0)).transform; m.kon = konmus; m.f = Random.value * 9; m.sure = -Random.Range(1f, 6f); if (konmus) { m.sag.gameObject.SetActive(false); m.sol.gameObject.SetActive(false); } return m;
        }
        void Update()
        {
            float T = PVTime.T + f; if (kon) { transform.localRotation *= Quaternion.Euler(0, Mathf.Sin(T * .7f) > .96f ? 90 * PVTime.Dt : 0, 0); return; }
            if (sure <= 0) { sure += PVTime.Dt; GorunurYap(false); if (sure > 0) { float s = Random.value < .5f ? 1 : -1; float z = Random.Range(0f, 9f); a = new Vector3(-9 * s, 3.4f, z); b = new Vector3(9 * s, 3.8f, z + Random.Range(-3f, 4f)); sure = 7; t = 0; GorunurYap(true); } return; }
            t += PVTime.Dt / 7; if (t > 1) { sure = -Random.Range(6f, 16f); return; }
            var p = Vector3.Lerp(a, b, t) + new Vector3(0, Mathf.Sin(t * 9) * .3f, Mathf.Sin(t * 5) * 1.0f); var d = p - transform.localPosition; if (d.sqrMagnitude > 1e-6f && t > .01f) transform.localRotation = Quaternion.Slerp(transform.localRotation, Quaternion.LookRotation(new Vector3(d.x, 0, d.z)), .2f); transform.localPosition = p;
            float k = Mathf.Sin(T * 7) * (Mathf.Sin(T * .9f) > -.2f ? 1 : .15f) * 28; sag.localRotation = Quaternion.Euler(0, 0, k); sol.localRotation = Quaternion.Euler(0, 0, -k);
        }
        void GorunurYap(bool v) { foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = v; }
    }
}
