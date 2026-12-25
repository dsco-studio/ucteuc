using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Vizir
{
    // 2.0: kovan koyunun 3B dunyasi. Tuval ustte (uGUI), dunya altinda gercek 3B cizilir.
    // Bolum: kamera yatayin 60 derece altina bakar; 1 birim = PX tuval pikseli. Tahta duzlemi derinlikte 1/sin60 gerilir, altigenler duzgun gorunur.
    public partial class VZDunya : MonoBehaviour
    {
        public static VZDunya I; public Camera Kam; Light gunes; Transform kamT, gunesT;
        public const float PX = 117f, Uzak = 90f, SE = .8660254f, CE = .5f; public const float PetekY = .05f;
        public enum Bakis { Yok, Bolum, Ev, Koy } public Bakis Simdi { get; private set; } = Bakis.Yok;
        static readonly int gY = Shader.PropertyToID("uGunY"), gG = Shader.PropertyToID("uGun"), gK = Shader.PropertyToID("uGok"), gYe = Shader.PropertyToID("uYer"), gZ = Shader.PropertyToID("uZaman"), gH = Shader.PropertyToID("uHava"), gS = Shader.PropertyToID("uSis"), gSR = Shader.PropertyToID("uSisR");
        static readonly int[] gF = { Shader.PropertyToID("uFen0"), Shader.PropertyToID("uFen1"), Shader.PropertyToID("uFen2"), Shader.PropertyToID("uFen3") };

        // ---------------- bolgeler: cimen tonlari, isik, agac ve calilar (VZLevels.Cicek sirasi) ----------------
        public class Tema { public string c1, c2, c3, a1, a2, cali, dus; public Vector3 gun = new Vector3(1.24f, 1.10f, .84f), gok = new Vector3(.42f, .47f, .52f), yer = new Vector3(.30f, .32f, .18f); public float tas, gol; }
        public static readonly Tema[] Temalar =
        {
            new Tema { c1 = "459130", c2 = "8CCB42", c3 = "DDF09A", a1 = "agac_yesil", a2 = "agac_yesil", cali = "cali_yesil" },
            new Tema { c1 = "478C45", c2 = "8FC65C", c3 = "C9B6F0", a1 = "agac_selvi", a2 = "agac_yesil", cali = "cali_koyu", gun = new Vector3(1.20f, 1.08f, .90f), gok = new Vector3(.44f, .46f, .56f) },
            new Tema { c1 = "599430", c2 = "A8D046", c3 = "F2EBA0", a1 = "agac_ihlamur", a2 = "agac_yesil", cali = "cali_acik", gun = new Vector3(1.30f, 1.12f, .78f) },
            new Tema { c1 = "688E3C", c2 = "AEC65C", c3 = "EBC6E0", a1 = "agac_selvi", a2 = "agac_selvi", cali = "cali_koyu", tas = 1 },
            new Tema { c1 = "659A2A", c2 = "B4D03E", c3 = "FFE27A", a1 = "agac_yesil", a2 = "agac_ihlamur", cali = "cali_acik", gun = new Vector3(1.34f, 1.12f, .74f) },
            new Tema { c1 = "7E8A34", c2 = "C2B24C", c3 = "F0A040", a1 = "agac_kestane", a2 = "agac_kestane", cali = "cali_acik", dus = "F2A23A", gun = new Vector3(1.32f, 1.06f, .74f) },
            new Tema { c1 = "4B9E3C", c2 = "97D658", c3 = "FFFFFF", a1 = "agac_akasya", a2 = "agac_yesil", cali = "cali_yesil", dus = "FFFFFF" },
            new Tema { c1 = "4A9030", c2 = "90C646", c3 = "FF9A80", a1 = "agac_yesil", a2 = "agac_selvi", cali = "cali_yesil" },
            new Tema { c1 = "2C8A3A", c2 = "68C24C", c3 = "F7A8CC", a1 = "agac_yesil", a2 = "agac_yesil", cali = "cali_koyu", gok = new Vector3(.42f, .50f, .50f) },
            new Tema { c1 = "488E48", c2 = "98CB5A", c3 = "9CC0FF", a1 = "agac_selvi", a2 = "agac_yesil", cali = "cali_yesil", tas = .5f },
            new Tema { c1 = "5A9230", c2 = "A4CC42", c3 = "FFB04A", a1 = "agac_portakal", a2 = "agac_yesil", cali = "cali_acik", gun = new Vector3(1.32f, 1.10f, .76f) },
            new Tema { c1 = "579C48", c2 = "A0D668", c3 = "FFD0E0", a1 = "agac_kiraz", a2 = "agac_kiraz", cali = "cali_yesil", dus = "FFC2D8", gun = new Vector3(1.24f, 1.08f, .92f) },
            new Tema { c1 = "468E30", c2 = "8CC43C", c3 = "FFD9A0", a1 = "agac_portakal", a2 = "agac_portakal", cali = "cali_koyu", gun = new Vector3(1.30f, 1.12f, .80f) },
            new Tema { c1 = "3C8048", c2 = "7ABB5A", c3 = "C8B2FF", a1 = "agac_yesil", a2 = "agac_selvi", cali = "cali_koyu", gol = 1, gun = new Vector3(1.16f, 1.06f, .92f), gok = new Vector3(.44f, .48f, .58f) },
            new Tema { c1 = "389A4E", c2 = "82D65A", c3 = "FFB4B0", a1 = "agac_palmiye", a2 = "agac_palmiye", cali = "cali_yesil", gol = .6f, gun = new Vector3(1.32f, 1.14f, .82f) },
        };
        static readonly Tema Gece = new Tema { c1 = "3E7E4C", c2 = "6CB05E", c3 = "9FC8FF", a1 = "agac_yesil", a2 = "agac_selvi", cali = "cali_koyu", gun = new Vector3(.24f, .32f, .60f), gok = new Vector3(.15f, .19f, .37f), yer = new Vector3(.06f, .08f, .13f), gol = 1 };
        public bool GeceMi { get; private set; } public Tema T { get; private set; } = Temalar[0];

        public static VZDunya Kur(Transform ust, Camera k) { var g = new GameObject("Dunya"); g.transform.SetParent(ust, false); I = g.AddComponent<VZDunya>(); I.Kam = k; I.Hazirla(); return I; }
        void Hazirla()
        {
            foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None)) l.enabled = false; kamT = Kam.transform;
            Kam.clearFlags = CameraClearFlags.SolidColor; Kam.backgroundColor = VZRenk.H("8CCB42"); Kam.cullingMask = ~0; Kam.orthographic = false; Kam.allowHDR = false; Kam.allowMSAA = true; Kam.useOcclusionCulling = false;
            var ek = Kam.GetUniversalAdditionalCameraData(); if (ek != null) { ek.renderPostProcessing = false; ek.renderShadows = true; ek.antialiasing = AntialiasingMode.None; ek.requiresDepthOption = CameraOverrideOption.Off; ek.requiresColorOption = CameraOverrideOption.Off; }
            // Android'de sahne hep ara dokuya cizilir (.94, gozle ayirt edilmez): dogrudan ekrana cizimde sanal telefonun Vulkan surucusu renkleri koyu gosterdi
            if (Application.platform == RuntimePlatform.Android && GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset ra) { olcek = .94f; ra.renderScale = olcek; }
            var gg = new GameObject("Gunes"); gg.transform.SetParent(transform, false); gunesT = gg.transform; gunes = gg.AddComponent<Light>(); gunes.type = LightType.Directional; gunes.shadows = LightShadows.Soft; gunes.shadowStrength = 1; gunes.shadowBias = .02f; gunes.shadowNormalBias = .25f; RenderSettings.sun = gunes; RenderSettings.fog = false;
            Shader.SetGlobalTexture("tGur", VZModel.Doku("gurultu")); Shader.SetGlobalTexture("tOrtam", VZModel.Doku("ortam")); GunesYon(new Vector3(-.48f, .78f, -.16f)); Isik(Temalar[0], false); VZEfekt.Kur(transform, Kam);
        }
        void GunesYon(Vector3 y) { y.Normalize(); Shader.SetGlobalVector(gY, y); gunesT.rotation = Quaternion.LookRotation(-y); }
        void Isik(Tema t, bool gece)
        {
            T = t; GeceMi = gece; Shader.SetGlobalVector(gG, t.gun); Shader.SetGlobalVector(gK, t.gok); Shader.SetGlobalVector(gYe, t.yer); Shader.SetGlobalVector(gH, new Vector4(gece ? 0 : .26f, gece ? 1 : 0, VZSave.reduceMotion ? 0 : .10f, 0)); Shader.SetGlobalVector(gS, Vector4.zero); for (int i = 0; i < 4; i++) Shader.SetGlobalVector(gF[i], Vector4.zero);
        }
        void Fener(int i, Vector3 p, float guc) => Shader.SetGlobalVector(gF[i], new Vector4(p.x, p.y, p.z, guc));

        // ---------------- tuval <-> dunya ----------------
        public Vector2 Tuval { get { var r = VZApp.I.TuvalBoy; return r.x > 10 ? r : new Vector2(1080, 1920); } }
        Vector3 KamYer => new Vector3(0, Uzak * SE, -Uzak * CE);
        // tuval noktasi (ortaya gore, piksel) -> y = h duzlemi
        public Vector3 Zemin(Vector2 p, float h = 0) { var c = KamYer; float a = p.x / PX, b = p.y / PX; var d = new Vector3(a, -SE * Uzak + CE * b, CE * Uzak + SE * b); float t = (h - c.y) / d.y; return c + d * t; }
        public Vector3 Zemin(float x, float y, float h = 0) => Zemin(new Vector2(x, y), h);
        // dunya noktasi -> tuval noktasi (ortaya gore); her iki kamera icin
        public Vector2 TuvalYer(Vector3 w) { var v = Kam.WorldToViewportPoint(w); var b = Tuval; return new Vector2((v.x - .5f) * b.x, (v.y - .5f) * b.y); }
        public Vector2 EkranTuval(Vector2 s) { var b = Tuval; return new Vector2((s.x / Mathf.Max(1, Screen.width) - .5f) * b.x, (s.y / Mathf.Max(1, Screen.height) - .5f) * b.y); }

        Vector3 sarsinti; float sars, sarsG; public void Sars(float guc, float sure = .3f) { if (VZSave.reduceMotion) return; sars = sure; sarsG = guc; }
        Vector2Int sonEkran; Vector2 sonTuval; Rect sonKenar; int otur; public int Surum { get; private set; }      // ekran boyu, tuval ya da guvenli alan degisince artar
        public void Olculeri() => sonEkran = default;      // kenar payi degisince yeniden olc (deneme)

        void KameraBolum()
        {
            var b = Tuval; Kam.fieldOfView = 2 * Mathf.Atan(b.y * .5f / PX / Uzak) * Mathf.Rad2Deg; Kam.nearClipPlane = Uzak - 14; Kam.farClipPlane = Uzak + 16; kamT.SetPositionAndRotation(KamYer + sarsinti, Quaternion.Euler(60, 0, 0));
        }

        public void Goster(Bakis b)
        {
            Simdi = b; if (bolumK != null) bolumK.gameObject.SetActive(b == Bakis.Bolum); if (evK != null) evK.gameObject.SetActive(b == Bakis.Ev); if (koyK != null) koyK.gameObject.SetActive(b == Bakis.Koy); VZEfekt.Temizle();
            if (b == Bakis.Bolum) { GunesYon(new Vector3(-.48f, .78f, -.16f)); KameraBolum(); } else if (b == Bakis.Ev) EvGoster(); else if (b == Bakis.Koy) KoyGoster();
        }

        void Update()
        {
            float dt = VZTime.Dt; Shader.SetGlobalFloat(gZ, VZTime.T % 3600f); var e = new Vector2Int(Screen.width, Screen.height); var ka = VZGuvenliAlan.Alan;
            // pencere boyu degisirken tuval, sutun ve kenar payi ayni karede sirayla oturur: iki kare daha olculur, ara halde kalinmaz
            if (e != sonEkran || (Tuval - sonTuval).sqrMagnitude > .5f || ka != sonKenar) { sonEkran = e; sonTuval = Tuval; sonKenar = ka; Surum++; otur = 2; } else if (otur > 0) { otur--; Surum++; }
            if (sars > 0) { sars -= dt; sarsinti = sars <= 0 ? Vector3.zero : (kamT.right * Random.Range(-1f, 1f) + kamT.up * Random.Range(-1f, 1f)) * sarsG * Mathf.Clamp01(sars * 4); }
            if (Simdi == Bakis.Bolum) { KameraBolum(); BolumAdim(dt); } else if (Simdi == Bakis.Ev) EvAdim(dt); else if (Simdi == Bakis.Koy) KoyAdim(dt); HizBak(dt);
        }

        // Yavas telefonda 3B cozunurluk kendiliginden duser (tuval keskin kalir): iki saniyelik ortalama 22 ms'yi asarsa bir basamak
        float hizT, hizN; static float olcek = 1;
        void HizBak(float dt)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (dt > .2f) { hizT = hizN = 0; return; } hizT += dt; hizN++; if (hizT < 2f) return; float o = hizT / hizN; hizT = hizN = 0; if (o > .022f && olcek > .62f) { olcek -= .12f; if (GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset a) a.renderScale = olcek; }
#endif
        }
    }
}
