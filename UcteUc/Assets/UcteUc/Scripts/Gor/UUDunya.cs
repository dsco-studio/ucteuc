using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace UcteUc
{
    // 2.0: tek kamera, tek gunes, ahsap oyuncak carsi. Iki bakis: Tahta (sergiye 60 derece yukaridan, neredeyse paralel) ve Ev (flu carsi resminin onunde Hayri Usta).
    // Tahta bakisinda ekran 20 birim yuksek sayilir; Ekr(X, Y, h) ekrandaki noktanin dunyada h yuksekligindeki yerini verir.
    public class UUDunya : MonoBehaviour
    {
        public static UUDunya I { get; private set; }
        public Camera Kam; public Light Gunes; public UUSokak Sokak; public UUEv Ev; Transform gunesT;
        public enum Bakis { Tahta, Ev } public Bakis Simdi { get; private set; } = Bakis.Ev;
        public const float SE = .8660254f, CE = .5f, Uzak = 90f;
        static readonly int gY = Shader.PropertyToID("uGunY"), gG = Shader.PropertyToID("uGun"), gK = Shader.PropertyToID("uGok"), gYe = Shader.PropertyToID("uYer"), gZ = Shader.PropertyToID("uZaman"), gC = Shader.PropertyToID("uCerez");

        public static UUDunya Kur(Transform ust, Camera k) { var g = new GameObject("Dunya"); g.transform.SetParent(ust, false); I = g.AddComponent<UUDunya>(); I.Kam = k; I.Hazirla(); return I; }
        void Hazirla()
        {
            foreach (var b in Object.FindObjectsByType<Behaviour>(FindObjectsSortMode.None)) if (b is Light l0) l0.enabled = false; else if (b.GetType().Name == "Light2D") b.enabled = false;
            Kam.clearFlags = CameraClearFlags.SolidColor; Kam.cullingMask = ~0; Kam.orthographic = false; Kam.allowHDR = false; Kam.allowMSAA = true; Kam.useOcclusionCulling = false;
            var ek = Kam.GetUniversalAdditionalCameraData(); if (ek != null) { ek.renderPostProcessing = false; ek.renderShadows = true; ek.antialiasing = AntialiasingMode.None; ek.requiresDepthOption = CameraOverrideOption.Off; ek.requiresColorOption = CameraOverrideOption.Off; }
            var gg = new GameObject("Gunes"); gg.transform.SetParent(transform, false); gunesT = gg.transform; Gunes = gg.AddComponent<Light>(); Gunes.type = LightType.Directional; Gunes.shadows = LightShadows.Soft; Gunes.shadowStrength = 1; Gunes.shadowBias = .02f; Gunes.shadowNormalBias = .25f; RenderSettings.sun = Gunes;
            Shader.SetGlobalTexture("tGur", UUModel.Doku("gurultu")); Shader.SetGlobalTexture("tOrtam", UUModel.Doku("ortam")); Shader.SetGlobalTexture("tCerez", UUModel.Doku("cerez"));
            UUEfekt.Kur(transform, Kam); Sokak = UUSokak.Kur(transform); Ev = UUEv.Kur(transform); Git(Bakis.Ev);
        }
        void Isik(Bakis b)
        {
            Vector3 y = (b == Bakis.Tahta ? new Vector3(-.50f, .80f, -.12f) : UUEv.GunYonu).normalized; Shader.SetGlobalVector(gY, y); gunesT.rotation = Quaternion.LookRotation(-y);
            bool ev = b == Bakis.Ev; Shader.SetGlobalVector(gG, ev ? new Vector3(1.24f, 1.07f, .82f) : new Vector3(1.22f, 1.05f, .80f)); Shader.SetGlobalVector(gK, ev ? new Vector3(.46f, .47f, .54f) : new Vector3(.40f, .42f, .50f)); Shader.SetGlobalVector(gYe, ev ? new Vector3(.36f, .28f, .22f) : new Vector3(.30f, .22f, .16f));
        }

        // ---------------- tahta bakisi: ekran <-> dunya ----------------
        public static float Derin(Vector3 w) => Uzak - SE * w.y + CE * w.z;
        public static Vector3 Ekr(float X, float Y, float h = 0) { float z = (Y * (Uzak - SE * h) - CE * h * Uzak) / (SE * Uzak - Y * CE); return new Vector3(X * (Uzak - SE * h + CE * z) / Uzak, h, z); }
        public static Vector2 Ekrana(Vector3 w) { float d = Derin(w); return new Vector2(w.x, CE * w.y + SE * w.z) * (Uzak / d); }
        // kameranin hemen onunde, ekranin (X, Y) noktasinda (iki bakista da): kagit yagmuru gibi seyler icin
        public Vector3 EkranNoktasi(float X, float Y) { var t = Kam.transform; float D = Kam.nearClipPlane + 1.5f, s = D * Mathf.Tan(Kam.fieldOfView * .5f * Mathf.Deg2Rad) / 10f; return t.position + t.forward * D + (t.right * X + t.up * Y) * s; }
        public Vector2 EkranaPiksel(Vector3 w) => Kam.WorldToScreenPoint(w);

        Vector3 yer; Quaternion don;
        public void Git(Bakis b)
        {
            Simdi = b; bool tahta = b == Bakis.Tahta; Sokak.gameObject.SetActive(tahta); Ev.gameObject.SetActive(!tahta); UUEfekt.Temizle(); Isik(b);
            if (tahta) { don = Quaternion.LookRotation(new Vector3(0, -SE, CE), new Vector3(0, CE, SE)); yer = -(don * Vector3.forward) * Uzak; Kam.fieldOfView = 2 * Mathf.Atan(10f / Uzak) * Mathf.Rad2Deg; Kam.nearClipPlane = 77; Kam.farClipPlane = 101; Kam.backgroundColor = UUModel.H("8F7148"); }
            else Ev.Kamera(Kam, out yer, out don); Kam.transform.SetPositionAndRotation(yer, don);
        }

        float sars, sarsT, sarsG; public void Sars(float guc, float sure = .25f) { if (UUSave.reduceMotion) return; sars = sarsT = sure; sarsG = guc; }
        int sonW, sonH; float sonUst = -1;
        void Update()
        {
            float t = UUTime.T % 3600f; Shader.SetGlobalFloat(gZ, t); float s = UUSave.reduceMotion ? 0 : 1; Shader.SetGlobalVector(gC, new Vector4(.075f, .31f + s * (Mathf.Sin(t * .52f) * .016f + Mathf.Sin(t * .83f) * .007f), .42f + s * Mathf.Cos(t * .43f) * .013f, .62f + s * .05f * Mathf.Sin(t * 1.3f)));
            if (Screen.width != sonW || Screen.height != sonH || UUKenar.Ust != sonUst) { sonW = Screen.width; sonH = Screen.height; sonUst = UUKenar.Ust; if (Simdi == Bakis.Ev) { Ev.Kamera(Kam, out yer, out don); } }
            Vector3 ek = Vector3.zero; if (Simdi == Bakis.Ev && s > 0) ek = don * new Vector3(Mathf.Sin(t * .31f) * .045f, Mathf.Sin(t * .23f) * .025f, 0);
            if (sars > 0) { sars -= UUTime.Dt; float k = Mathf.Clamp01(sars / sarsT); ek += don * new Vector3(Mathf.Sin(sars * 71f), Mathf.Cos(sars * 53f), 0) * (sarsG * k * k); }
            Kam.transform.SetPositionAndRotation(yer + ek, don);
        }
        void OnDestroy() { if (I == this) I = null; }
    }
}
