// Sahne surucusu: dotnet out/mini.dll <cikis klasoru> <komut...>   komutlar: bolum N | sonsuz | ev | koy K ; secenekler: w= h= us= as= ev=0..15 kat2=N ari=ad sn=saniye oyna=K sec=1
using System; using System.Collections.Generic; using System.Globalization; using System.IO; using System.Linq; using System.Text; using UnityEngine;
namespace Vizir
{
    public static class VZRenk { public static Color H(string s, float a = 1f) { ColorUtility.TryParseHtmlString("#" + s, out var c); c.a = a; return c; } public static Color A(Color c, float a) { c.a = a; return c; } }
    public static class VZTime { public static float Dt => Time.deltaTime; public static float T => Time.time; public static object Wait(float s) => new WaitForSeconds(s); }
    public static class VZSave { public static string lang = "tr"; public static int[] ev = new int[15]; public static bool reduceMotion; public static int EnBolum = 150, level = 150; public static int EvSayisi => ev.Count(e => e > 0); public static int Bugun = 100; }
    public static class VZLoc { public static string T(string k) => k; }
    public class VZApp : MonoBehaviour { public static VZApp I; public Vector2 TuvalBoy => Surucu.Tuval; }
    public static class Surucu
    {
        public static Vector2 Tuval; static float US, AS; static readonly CultureInfo IC = CultureInfo.InvariantCulture;
        static VZTahtaG T; static VZState S; static RectTransform[] ka, us; static Vector2[] yer; static float hucre; static Vector2 orta; static readonly List<int> yol = new List<int>(); static int n; static bool sonsuz;
        public static void Main(string[] a)
        {
            var sec = a.Skip(1).Where(x => x.Contains('=')).ToDictionary(x => x.Split('=')[0], x => x.Split('=')[1]); var kom = a.Skip(1).Where(x => !x.Contains('=')).ToArray(); float F(string k, float v) => sec.TryGetValue(k, out var s) ? float.Parse(s, IC) : v; int px = (int)F("w", 828), py = (int)F("h", 1792);
            Screen.width = px; Screen.height = py; float ol = sec.ContainsKey("th") ? py / F("th", 2337) : Math.Min(px / 1080f, py / 1920f); Tuval = new Vector2(px / ol, py / ol); US = F("us", 125); AS = F("as", 89); Screen.safeArea = new Rect(0, AS * ol, px, py - (US + AS) * ol); Resources.Kok = sec.TryGetValue("res", out var rk) ? rk : "/home/claude/vizir/Vizir/Assets/Vizir/Resources"; int en = (int)F("ev", 6), k2 = (int)F("kat2", 2); for (int i = 0; i < 15; i++) VZSave.ev[i] = i < k2 ? 2 : i < en ? 1 : 0;
            if (sec.TryGetValue("dil", out var dl)) VZSave.lang = dl; VZApp.I = new GameObject("App").AddComponent<VZApp>(); var kam = new GameObject("Kam").AddComponent<Camera>(); VZDunya.Kur(VZApp.I.transform, kam); var w = VZDunya.I; float sn = F("sn", 2.2f); UnityEngine.Random.r = new System.Random((int)F("toh", 3));
            if (kom[0] == "bolum" || kom[0] == "sonsuz") { sonsuz = kom[0] == "sonsuz"; n = sonsuz ? 0 : int.Parse(kom[1]); var L = sonsuz ? Alan() : VZLevels.Get(n); S = new VZState(L); Kur(F("ek", 0)); int oy = (int)F("oyna", 0); for (int i = 0; i < oy; i++) { var y = L.cozum[i]; S.Uc(y, S.Kelime(y, VZLevels.Kabul) ?? "X"); } if (F("sec", 0) > 0) yol.AddRange(L.cozum[oy]); Hepsi(); T.Atla(); if (yol.Count > 1) { T.Iz(yol, 0, VZRenk.H("FFE788")); T.IzParla = .12f; } }
            else if (kom[0] == "ev") { if (sec.ContainsKey("acilis")) { var gz = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static; var zz = (float[])typeof(VZDunya).GetField("lz", gz).GetValue(null); var xx = (float[])typeof(VZDunya).GetField("lx", gz).GetValue(null); for (int i = 0; i < zz.Length; i++) if (zz[i] < 3) xx[i] = F("yol", 0); }   /* acilis resminde yol ortada (amblemin arkasi) */ w.Goster(VZDunya.Bakis.Ev); w.Kavanoz.Seviye(F("bal", .6f), false); w.Kavanoz.Dolu = F("bal", .6f) >= 1; }
            else if (kom[0] == "koy") { w.KoyAc(590); w.KoyKay = F("kay", 0) + Tuval.y / 2 - US - 550; }
            if (sec.ContainsKey("acilis")) { foreach (var g in GameObject.hepsi) if (g.name == "Kav") g.SetActive(false); }
            for (float t = 0; t < sn; t += 1 / 30f) { Dongu.Kare(1 / 30f); if (T != null) Vizir(); if (sec.ContainsKey("acilis")) { if (t > sn - F("selam", .75f) && t <= sn - F("selam", .75f) + 1 / 30f) w.EvAri.Selam(9); typeof(VZDunya).GetField("ariYuva", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(w, new Vector3(F("ax", 0), F("ay", .93f), F("az", -.55f))); w.EvAri.Olcek = F("aol", .50f); w.Kavanoz.Yerles(new Vector3(F("kx", 0), 0, F("kz", -.45f)), F("kol", .84f), .64f); } }
            Dok(a[0], w);
        }
        static VZLevel Alan() { var rs = new System.Random(4); var v = new VZLevel { id = 0, w = 6, h = 7, limit = 9999, par = 9999 }; v.harf = new char[v.N]; v.cell = new VZCell[v.N]; v.ozel = new VZOzel[v.N]; v.start = 20; for (int i = 0; i < v.N; i++) { v.cell[i] = VZCell.Normal; v.harf[i] = "AEİKLMNRSTUYBOÜ"[rs.Next(15)]; } foreach (int i in new[] { 3, 13, 28, 39 }) v.ozel[i] = VZOzel.Cicek; return v; }
        // VZOyun.Yerlestir ile ayni hesap
        static void Kur(float ek)
        {
            var L = S.L; T = VZDunya.I.BolumAc(); T.Basla(L.N); ka = new RectTransform[L.N]; us = new RectTransform[L.N]; yer = new Vector2[L.N]; for (int i = 0; i < L.N; i++) if (L.cell[i] != VZCell.Yok) { ka[i] = Rt(); us[i] = Rt(); T.Goz(i, ka[i], us[i]); }
            float g = Tuval.y / 2, ustB = g - US - 262 - ek, altB = -g + AS + 424, rh = ustB - altB, rw = Tuval.x; if (Tuval.x > 1460) rw = 1459; int w = L.w; int x0 = 99, x1 = -1, y0 = 99, y1 = -1; for (int i = 0; i < L.N; i++) if (ka[i] != null) { int xx = (i % w) * 2 + (i / w & 1); x0 = Math.Min(x0, xx); x1 = Math.Max(x1, xx); y0 = Math.Min(y0, i / w); y1 = Math.Max(y1, i / w); }
            const float cU = 48, cA = 40, cY = 42; float enS = (x1 - x0) / 2f + 1, boyS = (y1 - y0) * 0.866f + 1.1547f, sokak = Mathf.Clamp(rh * .13f, 120, 190); hucre = Mathf.Min((rw - 58) / (enS + .16f), (rh - sokak - cU - cA - 44) / boyS, 188f); float D = boyS * hucre + cU + cA; orta = new Vector2(0, altB + 34 + cA + boyS * hucre / 2);
            for (int i = 0; i < L.N; i++) { if (ka[i] == null) continue; float gx = (i % w) + (i / w & 1) * 0.5f, gy = i / w; yer[i] = new Vector2((gx - (x0 + x1) / 4f) * hucre, -(gy - (y0 + y1) / 2f) * hucre * 0.866f); } T.Yerlestir(hucre, orta, i => yer[i]); float hap = -g + AS + 368;
            VZDunya.I.BolumKur(new VZDunya.Duzen { tahta = orta + new Vector2(0, (cU - cA) / 2), W = enS * hucre + 2 * cY, D = D, ust = ustB, levha = sonsuz ? 400 : S.kovanli ? 330 : 290, hapUst = hap + 47, hapAlt = hap - 47, hapEn = 800, gucUst = hap - 368 + 176 + 80, tohum = sonsuz ? 5 : n, bolge = sonsuz ? 0 : VZLevels.Bolge(n), gece = sonsuz }); Console.WriteLine($"hucre {hucre:0.0} tahta {enS}x{boyS:0.0} sokak {ustB - (orta.y + boyS * hucre / 2 + cU):0}");
        }
        static RectTransform Rt() { var g = new GameObject("rt"); GameObject.hepsi.Remove(g); return new RectTransform { gameObject = g }; }
        static void Hepsi() { for (int i = 0; i < S.L.N; i++) if (ka[i] != null) Ciz(i); }
        static readonly Color hKahve = VZRenk.H("381A07"), hSec = VZRenk.H("1C4806"), hAri = VZRenk.H("0C4260"), hBal = VZRenk.H("7A3C04", .58f);
        static void Ciz(int i)
        {
            bool sec = yol.Contains(i) && yol.Count > 1, aribu = S.ari == i; var oz = S.ozel[i]; bool joker = S.harf[i] == '*'; string sus = joker ? "c_joker" : oz == VZOzel.Cicek ? (sonsuz ? "c_unutmabeni" : VZLevels.CicekOf(n)) : oz == VZOzel.Gonca ? "c_gonca" : oz == VZOzel.Zambak ? "c_zambak" : oz == VZOzel.Gece ? (S.GeceAcik ? "c_unutmabeni" : "c_gece0") : S.L.ozel[i] == VZOzel.Kovan ? "c_kovan" : null; if (S.kapali[i] && joker) sus = null; bool alt = sus != null && !joker; if (aribu && alt) sus = null;
            var h = new VZGozHal { kapali = S.kapali[i], dolu = S.dolu[i] && !sec && !aribu, sus = sus, susBoy = S.kapali[i] ? 1.2f : 1, susY = joker || S.kapali[i] ? 0 : -hucre * .195f, harf = joker || S.kapali[i] ? '\0' : S.harf[i] }; h.tur = (byte)(S.kapali[i] ? 0 : sec ? 2 : aribu ? 1 : 0);
            h.harfBoy = aribu ? .57f : alt ? .54f : .72f; h.harfYer = aribu ? new Vector2(-hucre * .15f, -hucre * .12f) : new Vector2(0, alt ? hucre * .222f : hucre * .01f); h.harfRenk = sec ? hSec : aribu ? hAri : S.dolu[i] ? hBal : hKahve; T.Hal(i, h);
        }
        static void Vizir() { var v = VZDunya.I.Vizir; float hc = T.HC, h = .5f; v.Olcek = .212f * hc; v.Hedef = T.Dunya(yer[S.ari] + new Vector2(hucre * .21f, hucre * .25f), T.KapakY) + new Vector3(0, h * hc, -h * hc * VZDunya.CE / VZDunya.SE); }

        // ---------------- dokum ----------------
        static string N(float f) => f.ToString("0.#####", IC); static string V(Vector4 v) => $"[{N(v.x)},{N(v.y)},{N(v.z)},{N(v.w)}]"; static string V(Vector3 v) => $"[{N(v.x)},{N(v.y)},{N(v.z)}]";
        static void Dok(string cik, VZDunya w)
        {
            Directory.CreateDirectory(cik); foreach (var f in Directory.GetFiles(cik, "*.bin")) File.Delete(f); var s = new StringBuilder(); var k = w.Kam; s.Append("{\"w\":" + Screen.width + ",\"h\":" + Screen.height + ",\"goz\":" + V(k.transform.position) + ",\"ileri\":" + V(k.transform.forward) + ",\"ust\":" + V(k.transform.up) + ",\"fov\":" + N(k.fieldOfView) + ",\"yakin\":" + N(k.nearClipPlane) + ",\"uzak\":" + N(k.farClipPlane) + ",\"arka\":" + V((Vector4)k.backgroundColor) + ",\"g\":{"); s.Append(string.Join(",", Shader.kv.Select(q => "\"" + q.Key + "\":" + V(q.Value)))); s.Append("},\"n\":["); var no = new Dictionary<Mesh, int>(); bool ilk = true; long uc = 0; int ciz = 0;
            foreach (var g in GameObject.hepsi) { var r = g.GetComponent<MeshRenderer>(); var f = g.GetComponent<MeshFilter>(); if (r == null || f == null || !r.enabled || !g.activeInHierarchy || f.sharedMesh == null || f.sharedMesh.ni == 0) continue; var m = f.sharedMesh; if (!no.TryGetValue(m, out int j)) { no[m] = j = no.Count; Yaz(cik + "/" + j + ".bin", m); } uc += m.ni / 3; ciz++; if (!ilk) s.Append(","); ilk = false; s.Append("{\"m\":" + j + ",\"ad\":\"" + g.name + "\",\"s\":\"" + r.sharedMaterial.shader.name + "\",\"q\":" + r.sharedMaterial.renderQueue + ",\"gol\":" + (r.shadowCastingMode == UnityEngine.Rendering.ShadowCastingMode.On ? 1 : 0) + ",\"mt\":[" + string.Join(",", r.transform.localToWorldMatrix.D().Select(N)) + "],\"u\":{" + string.Join(",", r.sharedMaterial.kv.Select(q => "\"" + q.Key + "\":" + V(q.Value))) + "}}"); }
            s.Append("]}"); File.WriteAllText(cik + "/sahne.json", s.ToString()); Console.WriteLine($"ucgen {uc} cizim {ciz}");
        }
        static void Yaz(string y, Mesh m)
        {
            using var b = new BinaryWriter(File.Create(y)); if (m.lv != null) { bool uc = m.lu is List<Vector3>; int ad = uc ? 28 : 24; b.Write(m.nv); b.Write(m.ni); b.Write(ad); for (int i = 0; i < m.nv; i++) { var p = m.lv[i]; b.Write(p.x); b.Write(p.y); b.Write(p.z); var c = m.lc[i]; b.Write(c.r); b.Write(c.g); b.Write(c.b); b.Write(c.a); if (uc) { var u = (Vector3)m.lu[i]; b.Write(u.x); b.Write(u.y); b.Write(u.z); } else { var u = (Vector2)m.lu[i]; b.Write(u.x); b.Write(u.y); } } } else { b.Write(m.nv); b.Write(m.ni); b.Write(m.adim); b.Write(m.vb, 0, m.nv * m.adim); } for (int i = 0; i < m.ni; i++) b.Write(m.ix[i]);
        }
    }
}
