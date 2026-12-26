using System.Collections.Generic;
using UnityEngine;

namespace MisafirGeliyor
{
    // Oda: zemin, duvar, hali, dolap, kapi. Her dairenin kendi rengi vardir (palet).
    public class MGOda : MonoBehaviour
    {
        public struct Palet { public string duvar, dolap, kapi; public string hali; public Color haliTon, zeminTon; public Palet(string d, string o, string k, string h, string ht, string zt) { duvar = d; dolap = o; kapi = k; hali = h; haliTon = MGRenk.H(ht); zeminTon = MGRenk.H(zt); } }
        public static readonly Palet[] Paletler =
        {
            new Palet("F7C9A0", "6FC3B2", "D9694A", "hali", "FFFFFF", "FFFFFF"), new Palet("A9D3C4", "F2B45A", "3F7F8C", "hali", "FFFFFF", "F2DCC0"),
            new Palet("F6B9B0", "8FB6E0", "7A5A9C", "hali", "FFFFFF", "FFF0DC"), new Palet("F3DC9A", "E2816B", "4E8C6A", "hali", "FFFFFF", "E9CFAE"),
        };
        public Transform Kapi, KapiKok; public MeshRenderer Dolap; Material dolapM; Color dolapR; float kapiAci, kapiHedef, dolapSars, dolapUyari; Vector3 dolapYer; readonly List<Transform> ustu = new List<Transform>();

        public static MGOda Kur(Transform kok, int oda, int palet)
        {
            var g = new GameObject("Oda"); g.transform.SetParent(kok, false); var o = g.AddComponent<MGOda>(); o.Yap(oda, Paletler[palet % Paletler.Length]); return o;
        }
        void Yap(int oda, Palet p)
        {
            var t = transform; const float Z = MGDuzen.DuvarZ; Color C(string h) => MGRenk.H(h);
            MGModel.Koy(t, "zemin", Vector3.zero, 0, 1, MGModel.Yuzey("parke", new Vector4(.165f, .165f, .02f, 0), new Vector4(.55f, 0, 1, 0), p.zeminTon), false);
            MGModel.Koy(t, "duvar", new Vector3(0, 0, Z), 0, 1, MGModel.Yuzey("kagit", new Vector4(.52f, .52f, 0, 0), new Vector4(.10f, .3f, 0, 1), C(p.duvar)), false);
            MGModel.Koy(t, "supurgelik", new Vector3(0, 0, Z - .08f)); MGModel.KoyDon(t, "hali", new Vector3(0, 0, MGDuzen.HaliZ), Quaternion.identity, new Vector3(8.3f, 1, 9.9f), MGModel.Yuzey(p.hali, new Vector4(1, 1, .5f, .5f), new Vector4(.02f, 1, 1, 0), p.haliTon));
            dolapR = C(p.dolap); dolapM = MGModel.Yeni(dolapR); dolapYer = new Vector3(MGDuzen.DolapX, 0, MGDuzen.DolapZ); Dolap = MGModel.Koy(t, "dolap", dolapYer, 0, 1, dolapM, false);
            MGModel.Koy(t, "kapi_kasa", new Vector3(MGDuzen.KapiX, 0, Z - .12f)); MGModel.KoyDon(t, "hol", new Vector3(MGDuzen.KapiX, 0, Z - .035f), Quaternion.identity, Vector3.one, MGModel.Malzeme(Color.white), false); var kk = new GameObject("Kapi").transform; kk.SetParent(t, false); kk.localPosition = new Vector3(MGDuzen.KapiX - .98f, .02f, Z - .16f); Kapi = kk; MGModel.Koy(kk, "kapi", Vector3.zero, 0, 1, MGModel.Malzeme(C(p.kapi)));
            MGModel.Koy(t, "paspas", new Vector3(MGDuzen.KapiX + .03f, 0, Z - 1.0f));
            // dolabin ustu: bavul, kurabiye kutusu, kitaplar
            void U(string m, float x, float y, float z, float a, string ton, float s = 1) => ustu.Add(MGModel.Koy(t, m, new Vector3(x, 5.32f + y, Z + z), a, s, MGModel.Malzeme(C(ton))).transform);
            U("valiz", -3.55f, .68f, -.95f, -6, "FFFFFF", .98f); U("kurabiye", -1.75f, .30f, -1.0f, 0, "FFFFFF", .95f);
        }
        public void KapiAc(bool a) => kapiHedef = a ? 1 : 0;
        // dolabin uyarisi 0..1 (dolmaya yakin titrer ve kizarir)
        public void Uyari(float v) => dolapUyari = v;
        public void DolapVur(float g = .12f) => dolapSars = Mathf.Max(dolapSars, g);
        public Vector3 DolapKay { get; private set; }
        void Update()
        {
            float dt = MGTime.Dt, T = MGTime.T; if (kapiAci != kapiHedef) { kapiAci = Mathf.MoveTowards(kapiAci, kapiHedef, dt * 2.4f); float k = kapiHedef > .5f ? MGAnim.OutBack(kapiAci, 1.1f) : MGAnim.InOutCubic(kapiAci); Kapi.localRotation = Quaternion.Euler(0, 112 * k, 0); }
            dolapSars = Mathf.MoveTowards(dolapSars, 0, dt * .5f); float s = dolapSars + (MGSave.reduceMotion ? 0 : dolapUyari * .028f); var v = s > .001f ? new Vector3(Mathf.Sin(T * 47) * s, 0, 0) : Vector3.zero; if (v != DolapKay) { DolapKay = v; Dolap.transform.localPosition = dolapYer + v; Dolap.transform.localRotation = Quaternion.Euler(0, 0, -v.x * 7); foreach (var u in ustu) u.localRotation = Quaternion.Euler(0, u.localEulerAngles.y, -v.x * 22); }
            dolapM.SetColor(MGModel.iTon, Color.Lerp(dolapR, MGRenk.H("F0503C"), dolapUyari * (.28f + .22f * Mathf.Sin(T * 6))));
        }
        void OnDestroy() { if (dolapM != null) Destroy(dolapM); }
    }
}
