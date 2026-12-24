using UnityEngine;

namespace UcteUc
{
    // Ana sayfanin dunyasi (2.0, sakin hali): arkada bulunulan dukkanin iki tezgahi, flu ve aydinlik TEK resim (Resources/Ev/arka_<nn>.bytes;
    // tools/art3/uu_arka.py), onde 3B Hayri Usta: nefes alir, sallanir, arada el sallar. Dukkan degisince resim eskisinden yenisine erir.
    // 25 Ara 2026'ya kadar burada 16 dukkanli sokak vardi; "goz yoruyor" diye kalkti. Dukkan listesi levhaya dokununca acilir.
    public class UUEv : MonoBehaviour
    {
        public static readonly Vector3 GunYonu = new Vector3(-.42f, .62f, -.66f);
        const float Egim = 6f, Fov = 24f, ArkaD = 60f, UstaD = 15.5f, ResimOran = .76f, Pay = 1.03f;
        static bool Az => UUSave.reduceMotion; static float R(float a, float b) => Random.Range(a, b);
        static readonly int iYeni = Shader.PropertyToID("_Yeni"), iEski = Shader.PropertyToID("_Eski"), iGecis = Shader.PropertyToID("_Gecis");
        Transform onde, kolT, arkaT; Material arkaM; Texture2D resim, eski; int durak = -1; float gecis = 1, selam = 1.2f, zipla, zerre; Vector3 ustaYer, kamYer; Quaternion kamDon = Quaternion.identity;

        public static UUEv Kur(Transform ust) { var g = new GameObject("Ev"); g.transform.SetParent(ust, false); var s = g.AddComponent<UUEv>(); s.Hazirla(); return s; }
        void Hazirla()
        {
            arkaM = new Material(UUModel.Golgelendirici("UUArka")) { name = "Arka" }; var a = new GameObject("Arka"); arkaT = a.transform; arkaT.SetParent(transform, false); a.AddComponent<MeshFilter>().sharedMesh = Kare();
            var r = a.AddComponent<MeshRenderer>(); r.sharedMaterial = arkaM; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off; r.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
            onde = new GameObject("Usta").transform; onde.SetParent(transform, false);
            var mu = UUModel.Ozel(Color.white, .07f); UUModel.Koy(onde, "usta", Vector3.zero, 0, 1, mu, false).receiveShadows = true; kolT = UUModel.Koy(onde, "usta_kol", new Vector3(.40f, .80f, -.03f), 0, 1, mu, false).transform;
        }
        static Mesh Kare()
        {
            var m = new Mesh { name = "ArkaKare" }; m.vertices = new[] { new Vector3(-.5f, -.5f), new Vector3(.5f, -.5f), new Vector3(.5f, .5f), new Vector3(-.5f, .5f) };
            m.uv = new[] { Vector2.zero, Vector2.right, Vector2.one, Vector2.up }; m.triangles = new[] { 0, 2, 1, 0, 3, 2 }; m.RecalculateBounds(); return m;
        }

        static int Durak => Mathf.Clamp(UUJourney.CurrentStop, 0, 15);
        public void Yenile() { Resim(); if (UUDunya.I != null && UUDunya.I.Simdi == UUDunya.Bakis.Ev) UUDunya.I.Git(UUDunya.Bakis.Ev); }
        void Resim()
        {
            int d = Durak; if (d == durak) return; bool ilk = durak < 0; durak = d;
            var v = Resources.Load<TextAsset>("Ev/arka_" + d.ToString("00")); if (v == null) { Debug.LogError("Ucte Uc: ana sayfa resmi yok: " + d); return; }
            var t = new Texture2D(2, 2, TextureFormat.RGB24, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, name = "Arka" + d }; t.LoadImage(v.bytes, true); Resources.UnloadAsset(v);
            if (eski != null) Destroy(eski); eski = resim; resim = t; gecis = ilk || Az || !gameObject.activeInHierarchy ? 1 : 0; arkaM.SetTexture(iYeni, resim); arkaM.SetTexture(iEski, eski != null ? eski : resim); arkaM.SetFloat(iGecis, gecis);
        }

        public void Kamera(Camera k, out Vector3 yer, out Quaternion don)
        {
            Resim(); float oran = UUSutun.Oran, tan = Mathf.Tan(Fov * .5f * Mathf.Deg2Rad); k.fieldOfView = Fov; k.nearClipPlane = 9; k.farClipPlane = 66; k.backgroundColor = UUModel.H("FBEED6");
            don = Quaternion.Euler(Egim, 0, 0); yer = new Vector3(0, 2, 0); kamYer = yer; kamDon = don;
            float boyA = 2 * ArkaD * tan * Pay; arkaT.SetPositionAndRotation(yer + don * new Vector3(0, 0, ArkaD), don); arkaT.localScale = new Vector3(boyA * ResimOran, boyA, 1);
            // Usta kameranin onunde: beli tezgahin arkasinda, basi logonun altinda kalir
            float ch = oran > .6f ? 1920f : 1080f / oran, bir = 2 * UstaD * tan / ch, boy = Mathf.Min(730, ch * .312f), alt = 610 + UUKenar.Alt * ch;
            onde.localScale = Vector3.one * (boy * bir / 1.92f); onde.rotation = don * Quaternion.Euler(-6, 0, 0); ustaYer = yer + don * new Vector3(0, (alt - ch * .5f) * bir, UstaD); onde.position = ustaYer;
        }

        // ustaya dokununca ziplar, el sallar, kalpler ucar (UUHome cagirir)
        public void Selam() { zipla = .55f; selam = 2.4f; float o = onde.localScale.y; UUEfekt.Kalp(ustaYer + kamDon * new Vector3(0, 1.75f * o, -1.2f * o), 4, o * .9f); }
        void Update()
        {
            float dt = Mathf.Min(.05f, UUTime.Dt), t = UUTime.T, s = Az ? 0 : 1;
            if (gecis < 1) { gecis = Mathf.Min(1, gecis + dt / 1.1f); arkaM.SetFloat(iGecis, gecis * gecis * (3 - 2 * gecis)); if (gecis >= 1 && eski != null) { arkaM.SetTexture(iEski, resim); Destroy(eski); eski = null; } }
            selam -= dt; if (selam < -5.5f) selam = 2.2f; zipla = Mathf.Max(0, zipla - dt); float zz = zipla > 0 ? Mathf.Sin(zipla / .55f * Mathf.PI) : 0;
            kolT.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(-24 + Mathf.Sin(t * 1.3f) * 3 * s, 4 + Mathf.Sin(t * 9.5f) * 17 * Mathf.Max(s, .4f), Mathf.Clamp01(selam > 0 ? 1 : 0) * Mathf.Clamp01(selam * 4) * Mathf.Clamp01((2.4f - selam) * 5)));
            onde.position = ustaYer + kamDon * new Vector3(0, zz * .13f * onde.localScale.y, 0); onde.rotation = kamDon * Quaternion.Euler(-6 + Mathf.Sin(t * 1.1f) * 1.2f * s, Mathf.Sin(t * .7f) * 4f * s, Mathf.Sin(t * 1.6f) * 1.6f * s);
            float n = 1 + Mathf.Sin(t * 2.1f) * .010f * s + zz * .05f; onde.GetChild(0).localScale = new Vector3(1 / Mathf.Sqrt(n), n, 1 / Mathf.Sqrt(n));
            // havada agir agir suzulen birkac isik zerresi (ustanin arkasinda)
            zerre -= dt; if (zerre < 0 && s > 0) { zerre = R(.9f, 1.6f); float D = 24, y = D * Mathf.Tan(Fov * .5f * Mathf.Deg2Rad); UUEfekt.At(kamYer + kamDon * new Vector3(R(-.42f, .42f) * y, R(-.25f, .55f) * y, D), kamDon * new Vector3(R(-.12f, .12f), R(.12f, .28f), 0), UUEfekt.Goz.Isik, R(.10f, .22f), R(.12f, .26f), R(4f, 6.5f), new Color(1f, .98f, .88f, .55f), 0, 0, 0, .35f); }
        }
        void OnDestroy() { if (resim != null) Destroy(resim); if (eski != null) Destroy(eski); if (arkaM != null) Destroy(arkaM); }
    }
}
