using System.Collections.Generic;
using UnityEngine;

namespace Vizir
{
    // Ana sayfa: koye alcaktan bakis. Onde Vizir ve kutugun ustunde bal kavanozu, arkada yamaca kurulu kovan koyu, tepeler ve gok.
    // Odak tuval pikseliyle sabit (Od): ekran boyu degisince yalniz ufuk cizgisi ve kamera yuksekligi degisir.
    public partial class VZDunya
    {
        const float Od = 4361f, OnU = 14f;      // odak (piksel), on planin kameraya uzakligi
        Transform evK, evCanli; readonly VZYigin yE = new VZYigin(), yE2 = new VZYigin(); MeshRenderer gokR, araziR; Material gokM, araziM; Transform bulutK, kolT; VZAriG evAri; VZKavanozG kav; readonly List<VZKoylu> evKoylu = new List<VZKoylu>(); readonly List<(Vector3 kapi, float s)> evKapi = new List<(Vector3, float)>(); readonly List<Vector3> evBaca = new List<Vector3>(); string evIz; float ufuk, yerB, camY;
        public VZKavanozG Kavanoz => kav; public VZAriG EvAri => evAri;

        // yamac: z -> yukseklik
        static readonly float[] hz = { -20, 5, 9.5f, 13.5f, 18, 23, 28.5f, 33, 40, 60, 80 }, hy = { 0, 0, .19f, .65f, 1.26f, 1.99f, 2.82f, 3.22f, 3.05f, 1.2f, .5f };
        static float Yamac(float x, float z)
        {
            int i = 0; while (i < hz.Length - 2 && z > hz[i + 1]) i++; float t = Mathf.Clamp01((z - hz[i]) / (hz[i + 1] - hz[i])), a = hy[i], b = hy[i + 1], ma = i > 0 ? (b - hy[i - 1]) / (hz[i + 1] - hz[i - 1]) : 0, mb = i < hz.Length - 2 ? (hy[i + 2] - a) / (hz[i + 2] - hz[i]) : 0, L = hz[i + 1] - hz[i], t2 = t * t, t3 = t2 * t;
            float h = (2 * t3 - 3 * t2 + 1) * a + (t3 - 2 * t2 + t) * L * ma + (-2 * t3 + 3 * t2) * b + (t3 - t2) * L * mb, k = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(6, 16, z)), d = Mathf.Max(0, Mathf.Abs(x) - 5.5f); return h + k * (.16f * Mathf.Sin(x * .55f + z * .21f) + d * d * .018f);
        }
        static readonly float[] lz = { -20, -4, 3, 7, 9.5f, 13.5f, 18, 23, 28, 60 }, lx = { -.35f, -.25f, -.35f, -.80f, -.86f, .02f, 1.10f, .02f, -.30f, -.30f };
        static float YolX(float z) { int i = 0; while (i < lz.Length - 2 && z > lz[i + 1]) i++; return Mathf.Lerp(lx[i], lx[i + 1], Mathf.SmoothStep(0, 1, Mathf.InverseLerp(lz[i], lz[i + 1], z))); }
        Vector3 Yerde(float x, float z) => new Vector3(x, Yamac(x, z), z);
        // sahne duzeni: tuvaldeki x pikseli ve derinlik -> dunya
        static float PxX(float px, float z) => px / (Od / (z + OnU));

        void EvHazirla()
        {
            if (evK != null) return; evK = VZModel.Bos("Ev", transform); gokM = VZModel.Malzeme("VZGok", 1000); gokM.SetColor("uTon", Color.white); gokR = VZModel.Koy(evK, "Gok", VZModel.Orgu("duzlem_y"), gokM, false); gokR.transform.localRotation = Quaternion.Euler(-90, 0, 0);
            araziM = VZModel.Malzeme("VZCimen"); araziR = VZModel.Koy(evK, "Arazi", Arazi(), araziM, false); VZModel.Koy(evK, "Koy", yE.Orgu, VZModel.NesneCift); VZModel.Koy(evK, "Ot", yE2.Orgu, VZModel.NesneCift, false); evCanli = VZModel.Bos("Canli", evK); kav = VZKavanozG.Kur(evK);
            bulutK = VZModel.Bos("Bulutlar", evK); var bm = VZModel.Malzeme("VZNesne"); for (int i = 0; i < 4; i++) { var b = VZModel.Koy(bulutK, "bulut", VZModel.Orgu("bulut"), VZModel.Nesne, false).transform; b.localPosition = new Vector3(-26 + i * 17 + (i % 2) * 5, 6.6f + (i % 3) * 2.1f, 62 + (i % 2) * 6); b.localScale = Vector3.one * (1.5f + (i % 3) * .5f); }
            kolT = VZModel.Koy(evK, "Kol", VZModel.Orgu("degirmen_kol"), VZModel.NesneCift).transform; evAri = VZAriG.Kur(evK, "ari", .40f); evAri.Yatik = 5;
        }
        static Mesh Arazi()
        {
            const int nx = 52; var zs = new List<float>(); for (float z = -13; z < 2; z += .8f) zs.Add(z); for (float z = 2; z < 36; z += .55f) zs.Add(z); for (float z = 36; z <= 78; z += 3) zs.Add(z); int nz = zs.Count; var v = new VZUc[(nx + 1) * nz]; var ix = new int[nx * (nz - 1) * 6]; int q = 0;
            for (int j = 0; j < nz; j++) for (int i = 0; i <= nx; i++)
            {
                float z = zs[j], u = i / (float)nx * 2 - 1, x = u * (4 + 24 * Mathf.Abs(u)) * Mathf.Lerp(.55f, 1.5f, Mathf.InverseLerp(-13, 60, z)), e = .15f, h = Yamac(x, z); var n = new Vector3(Yamac(x - e, z) - Yamac(x + e, z), 2 * e, Yamac(x, z - e) - Yamac(x, z + e)).normalized; float yd = Mathf.Abs(x - YolX(z)), en = Mathf.Lerp(.30f, .42f, Mathf.InverseLerp(0, 20, z)); float yo = z > 30 ? 0 : 1 - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(en * .5f, en * 1.7f, yd));
                v[j * (nx + 1) + i] = new VZUc { x = x, y = h, z = z, nx = (sbyte)(n.x * 127), ny = (sbyte)(n.y * 127), nz = (sbyte)(n.z * 127), r = (byte)(255 * (1 - yo)), g = 255, b = 255, m = 255, ao = 255, par = 30 };
                if (i < nx && j < nz - 1) { int a = j * (nx + 1) + i; ix[q++] = a; ix[q++] = a + nx + 1; ix[q++] = a + nx + 2; ix[q++] = a; ix[q++] = a + nx + 2; ix[q++] = a + 1; }
            }
            var m = new Mesh { name = "Arazi" }; VZModel.Yukle(m, v, v.Length, ix, ix.Length, new Bounds(new Vector3(0, 2, 32), new Vector3(120, 12, 100))); return m;
        }
        // satirlar: (x pikseli, z, olcek, ne). -1 Vizir'in evi, -2 postane
        static readonly (float px, float z, float s, int b)[] Yuva =
        {
            (-352, 9.5f, .76f, 0), (22, 10.3f, .72f, -1), (388, 9.5f, .76f, 1), (-196, 13.9f, .68f, 2), (204, 13.6f, .68f, 3), (-316, 18, .76f, 4), (12, 18.4f, .74f, -2), (322, 18, .76f, 5),
            (-430, 23, .92f, 6), (-150, 22.7f, .84f, 7), (160, 23, .84f, 8), (436, 23.2f, .92f, 9), (-486, 28.8f, 1.0f, 10), (-252, 28.4f, .94f, 11), (4, 28.8f, .94f, 12), (258, 28.4f, .94f, 13), (490, 28.8f, 1.02f, 14),
        };
        // ekranin guvenli kenarlari (tuval pikseli): ust, alt
        Vector2 Kenar { get { var s = Screen.safeArea; float k = Tuval.y / Mathf.Max(1, Screen.height); return new Vector2((Screen.height - s.yMax) * k, s.yMin * k); } }
        void EvGoster()
        {
            EvHazirla(); evK.gameObject.SetActive(true); Isik(EvT, false); Shader.SetGlobalVector(gS, new Vector4(42, .0125f, 0, 0)); Shader.SetGlobalVector(gSR, new Vector4(.70f, .86f, .93f, 1)); GunesYon(new Vector3(-.52f, .74f, -.46f)); KameraEv(); EvYerles();
            string iz = string.Join("", VZSave.ev) + "|" + Surum + "|" + VZSave.EnBolum / 20; if (iz != evIz) { evIz = iz; KoyuKur(); }
            for (int i = 0; i < evKoylu.Count; i++) if (evKoylu[i] != null) evKoylu[i].gameObject.SetActive(true);
        }
        static readonly Tema EvT = new Tema { c1 = "4A9A34", c2 = "92D046", c3 = "E2F2A0", a1 = "agac_yesil", a2 = "agac_kiraz", cali = "cali_yesil", gun = new Vector3(1.28f, 1.12f, .84f), gok = new Vector3(.44f, .50f, .56f), yer = new Vector3(.30f, .33f, .20f) };
        void KameraEv()
        {
            var b = Tuval; var k = Kenar; ufuk = Mathf.Min(b.y / 2 - k.x - 500, 660); yerB = -b.y / 2 + k.y + 556; camY = OnU * (ufuk - yerB) / Od; float p = Mathf.Atan(ufuk / Od) * Mathf.Rad2Deg; Kam.fieldOfView = 2 * Mathf.Atan(b.y * .5f / Od) * Mathf.Rad2Deg; Kam.nearClipPlane = 7; Kam.farClipPlane = 150; Kam.backgroundColor = VZRenk.H("BFE3F5"); kamT.SetPositionAndRotation(new Vector3(0, camY, -OnU) + sarsinti, Quaternion.Euler(p, 0, 0));
        }
        void EvYerles()
        {
            gokR.transform.localPosition = new Vector3(0, camY - 6 + 22, 84); gokR.transform.localScale = new Vector3(150, 1, 44); gokM.SetVector("uGunes", new Vector4(.36f, .52f, .30f, .9f)); gokM.SetColor("uUst", VZRenk.H("4FA8EE")); gokM.SetColor("uAlt", VZRenk.H("D8F0F6"));
            kav.Yerles(new Vector3(PxX(196, 0), 0, 0), .60f, .64f); evAri.Olcek = .385f; ariYuva = new Vector3(PxX(-226, 0), 1.02f, -.1f); if (evAri.Hedef == Vector3.zero) evAri.Isinla(ariYuva); araziM.SetColor("uRenk1", VZRenk.H(EvT.c1)); araziM.SetColor("uRenk2", VZRenk.H(EvT.c2)); araziM.SetColor("uRenk3", VZRenk.H(EvT.c3)); araziM.SetColor("uYol", VZRenk.H("EBCF9A"));
        }
        Vector3 ariYuva;
        Matrix4x4 EvM(float x, float z, float s, float aci = 0) => Matrix4x4.TRS(Yerde(x, z), Quaternion.Euler(0, aci, 0), Vector3.one * s);
        void KoyuKur()
        {
            yE.Temizle(); yE2.Temizle(); evKapi.Clear(); evBaca.Clear(); rs = new System.Random(4); foreach (var k in evKoylu) if (k != null) Destroy(k.gameObject); evKoylu.Clear(); float yar = Tuval.x / 2 + 120; int sira = -1; for (int i = 0; i < 15; i++) if (VZSave.ev[i] == 0) { sira = i; break; } var dolu = new List<Vector3>();
            foreach (var y in Yuva)
            {
                float x = PxX(y.px, y.z); int kat = y.b < 0 ? 1 : VZSave.ev[y.b]; string ad = y.b == -1 ? "ev_vizir" : y.b == -2 ? "ev_posta" : kat > 0 ? "ev_" + y.b : y.b == sira ? "arsa" : null; var p = Yerde(x, y.z); float a = -y.px / 540f * 16; string c = y.b >= 0 ? "k_" + VZLevels.Cicek[y.b] : "k_papatya"; dolu.Add(new Vector3(x, 0, y.z));
                if (ad == null) { yE.Ekle(y.b % 3 == 0 ? "cali_acik" : "cali_yesil", EvM(x + R(-.3f, .3f), y.z, .8f, R(0, 360))); for (int i = 0; i < 7; i++) EvCicek(c, x + R(-1f, 1f), y.z + R(-.9f, .5f), .20f); if (y.b % 2 == 1) yE.Ekle(R(0, 1) < .4f ? "agac_kiraz" : "agac_yesil", EvM(x + .5f, y.z + .4f, .85f, R(0, 360))); continue; }
                yE.Ekle(ad, EvM(x, y.z, y.s, a)); if (ad != "arsa") { evKapi.Add((p + Quaternion.Euler(0, a, 0) * new Vector3(0, .42f, -.86f) * y.s, y.s)); if (ad == "ev_0") evBaca.Add(p + new Vector3(-.45f, 1.6f, .35f) * y.s); else if (ad == "ev_vizir") evBaca.Add(p + new Vector3(-.5f, 1.9f, .25f) * y.s); else if (ad == "ev_6") evBaca.Add(p + new Vector3(.45f, 1.85f, .3f) * y.s); }
                int n = kat > 1 ? 14 : 6; for (int i = 0; i < n; i++) { float t = Mathf.Lerp(-205, 25, i / (n - 1f)) * Mathf.Deg2Rad; EvCicek(c, x + Mathf.Cos(t) * 1.28f * y.s, y.z + Mathf.Sin(t) * 1.15f * y.s, .19f * (kat > 1 ? 1.15f : 1)); } if (kat > 1) { yE.Ekle("fener", EvM(x - .95f * y.s, y.z - .95f * y.s, .62f, 180)); yE.Ekle("fener", EvM(x + .95f * y.s, y.z - .95f * y.s, .62f)); }
            }
            bool Bos(float x, float z, float r) { if (Mathf.Abs(x - YolX(z)) < .55f + r * .5f) return false; foreach (var d in dolu) if ((new Vector2(d.x - x, d.z - z)).sqrMagnitude < (1.15f + r) * (1.15f + r)) return false; return true; }
            // yamacin iki yani ve tepesi: agaclar
            foreach (var (z, px) in new[] { (11.5f, 1f), (15.8f, .98f), (20.5f, 1.02f), (25.8f, 1.05f), (32.5f, .98f), (32.8f, .55f), (33, .18f), (33, -.2f), (32.6f, -.58f), (12f, -1f), (16.2f, -1f), (20.8f, -1.02f), (26, -1.05f), (32.3f, -.98f) }) { float x = PxX(px * (yar - 40), z); string ad = R(0, 1) < .55f ? "agac_yesil" : R(0, 1) < .45f ? "agac_kiraz" : R(0, 1) < .5f ? "agac_ihlamur" : "agac_selvi"; yE.Ekle(ad, EvM(x, z, R(.95f, 1.2f), R(0, 360))); }
            for (float w = yar + 60; w < Tuval.x / 2 + 700 && Tuval.x > 1500; w += 190) for (int yon = -1; yon <= 1; yon += 2) { float z = R(9, 26); yE.Ekle(R(0, 1) < .6f ? "agac_yesil" : "agac_kiraz", EvM(PxX(yon * w, z), z, R(.95f, 1.25f), R(0, 360))); }
            for (int i = 0, k = 0; i < 90 && k < 20; i++) { float z = R(7, 31), x = PxX(R(-yar, yar), z); if (!Bos(x, z, .5f)) continue; dolu.Add(new Vector3(x, 0, z)); k++; yE.Ekle(R(0, 1) < .5f ? "cali_yesil" : R(0, 1) < .5f ? "cali_acik" : "cali_koyu", EvM(x, z, R(.55f, .85f), R(0, 360))); }
            for (int i = 0; i < 150; i++) { float z = R(-3, 30), x = PxX(R(-yar, yar), z); if (Mathf.Abs(x - YolX(z)) > .5f && !(Mathf.Abs(x - PxX(196, 0)) < 1.0f && z > -1.6f && z < 1.4f)) EvCicek("k_" + VZLevels.Cicek[(int)R(0, 14.9f)], x, z, R(.12f, .19f)); }
            for (int i = 0; i < 230; i++) { float z = i < 150 ? R(-5, 7) : R(7, 24), x = PxX(R(-yar, yar), z); if (Mathf.Abs(x - YolX(z)) > .42f && !(Mathf.Abs(x - PxX(196, 0)) < .7f && Mathf.Abs(z) < .7f)) yE2.Ekle(i % 3 == 0 ? "ot2" : "ot", EvM(x, z, R(.55f, .95f), R(0, 360)), null, -1); }
            // cit, kapi, kucuk esyalar
            for (int i = -4; i <= 4; i++) { float x = i * 2.45f + (i <= -1 ? -1.35f : i == 0 ? 1.05f : 1.05f), z = 5.6f; if (Mathf.Abs(x - YolX(z)) < 1.35f) continue; yE.Ekle("cit", EvM(x, z, .80f)); }
            foreach (float yon in new[] { -1f, 1f }) yE.Ekle("fener", EvM(YolX(5.4f) + yon * .78f, 5.4f, .72f, yon < 0 ? 180 : 0));
            yE.Ekle("araba", EvM(PxX(-452, 3), 3, .80f, 28)); for (int i = 0; i < 9; i++) EvCicekY("k_" + VZLevels.Cicek[i], Yerde(PxX(-452, 3), 3) + new Vector3(R(-.24f, .24f), R(.52f, .66f), R(-.25f, .3f)), .19f); yE.Ekle("fici", EvM(PxX(470, 3.4f), 3.4f, .74f, -20)); yE.Ekle("bal_kavanoz", EvM(PxX(395, 2.6f), 2.6f, .42f, 14)); yE.Ekle("mantar", EvM(PxX(-330, 1), 1, .50f)); yE.Ekle("mantar", EvM(PxX(-372, .6f), .6f, .34f)); yE.Ekle("gol", EvM(PxX(300, 16.2f), 16.2f, .62f));
            // uzak tepeler ve degirmen
            foreach (var (x, y, z, gx, gy, c) in new[] { (-20f, -1.5f, 58f, 17f, 6.4f, "8FCB62"), (6f, -2f, 64f, 20f, 7.0f, "9BD36E"), (27f, -1.4f, 58f, 15f, 6.8f, "88C65C"), (-6f, -2f, 72f, 24f, 9.6f, "A9D8A0"), (-34f, -2f, 70f, 20f, 10.0f, "A2D494"), (30f, -2f, 74f, 22f, 10.5f, "AEDBB0") }) yE2.Ekle("tepe", Matrix4x4.TRS(new Vector3(x, y, z), Quaternion.identity, new Vector3(gx, gy, 9)), VZRenk.H(c));
            float dx = PxX(Mathf.Min(yar - 150, 420), 38), dz2 = 38; var dp = Yerde(dx, dz2) - new Vector3(0, .2f, 0); yE.Ekle("degirmen", Matrix4x4.TRS(dp, Quaternion.Euler(0, -12, 0), Vector3.one * 1.7f)); kolT.localPosition = dp + Quaternion.Euler(0, -12, 0) * new Vector3(0, 1.42f, -.74f) * 1.7f; kolT.localScale = Vector3.one * 1.7f; yE.Yukle(); yE2.Yukle();
            string[] kim = { "ari_postaci", "ari_bahcivan", "ari_bebek", "ari_balci", "ari_nine", "ari_kralice" }; int na = Mathf.Clamp(3 + VZSave.EvSayisi / 3, 3, 6); for (int i = 0; i < na; i++)
            {
                float z = 8 + i * 3.1f, x = PxX((i % 2 == 0 ? -1 : 1) * (120 + i * 42), z); var p = Yerde(x, z) + new Vector3(0, .9f, -.6f); var k = VZKoylu.Kur(evCanli, kim[i], i == 2 ? .19f : .25f, p, 1 + i * .9f); k.Kat = .8f; k.Ari.Yatik = 4; evKoylu.Add(k); k.Kapi = () => { var e = evKapi[UnityEngine.Random.Range(0, evKapi.Count)]; return e.kapi; }; k.Gez = () => { float zz = UnityEngine.Random.Range(7f, 24f), xx = PxX(UnityEngine.Random.Range(-430f, 430f), zz); return Yerde(xx, zz) + new Vector3(0, UnityEngine.Random.Range(1.2f, 2.6f), 0); };
            }
        }
        void EvCicek(string ad, float x, float z, float s) => EvCicekY(ad, Yerde(x, z) + new Vector3(0, R(.10f, .22f), 0), s * R(.85f, 1.15f));
        void EvCicekY(string ad, Vector3 p, float s) { bool yonlu = ad == "k_menekse" || ad == "k_akasya" || ad == "k_kestane" || ad == "k_lavanta"; yE.Ekle(ad, Matrix4x4.TRS(p, Quaternion.Euler(R(-62, -34), 0, R(-14, 14)) * Quaternion.Euler(0, yonlu ? R(-14, 14) : R(0, 360), 0), Vector3.one * s), null, .8f, p.y - .2f); }

        // ana sayfa dugmelerinin 3B karsiligi: tuvaldeki yer
        public Vector2 KavanozTuval => TuvalYer(kav.Govde); public Vector2 LevhaTuval => TuvalYer(kav.Levha); public Vector2 AriTuval => TuvalYer(ariYuva);
        public void AriDokun() { evAri.Zipla(1.4f); evAri.Sevin(1.4f); evAri.Selam(1.8f); VZEfekt.Kalp(ariYuva + new Vector3(0, .8f, -.2f), .7f, 4); }
        float evDuman, evBulut, evPol;
        void EvAdim(float dt)
        {
            if (ufukSurum != Surum) { ufukSurum = Surum; EvYerles(); } KameraEv(); float t = VZTime.T; bool sakin = VZSave.reduceMotion; evAri.Hedef = ariYuva + (sakin ? Vector3.zero : new Vector3(Mathf.Sin(t * .9f) * .07f, Mathf.Sin(t * 1.9f) * .06f, 0)); if (sakin) return;
            evBulut += dt * .16f; for (int i = 0; i < bulutK.childCount; i++) { var c = bulutK.GetChild(i); var p = c.localPosition; p.x = Mathf.Repeat(-26 + i * 17 + (i % 2) * 5 + evBulut * (1 + (i % 3) * .3f) + 40, 80) - 40; c.localPosition = p; } kolT.localRotation = Quaternion.Euler(0, -12, 0) * Quaternion.Euler(0, 0, -t * 26);
            evDuman -= dt; if (evDuman <= 0) { evDuman = .5f; foreach (var p in evBaca) VZEfekt.Duman(p, .55f); } evPol -= dt; if (evPol <= 0) { evPol = .6f; VZEfekt.At(new Vector3(Random.Range(-1.8f, 1.8f), Random.Range(.4f, 2.6f), Random.Range(-1f, 3f)), new Vector3(Random.Range(.05f, .2f), Random.Range(-.03f, .08f), 0), VZEfekt.Goz.Polen, .05f, .05f, 4f, new Color(1, .95f, .6f, .8f), 0, 0, 0, .15f); }
        }
        int ufukSurum = -1;
    }
}
