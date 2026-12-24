using UnityEngine;

namespace UcteUc
{
    // Ana sayfanin dunyasi (2.0): kemerli carsi sokagi.
    public class UUEv : MonoBehaviour
    {
        public static readonly Vector3 GunYonu = new Vector3(-.46f, .74f, -.50f);
        public static UUEv Kur(Transform ust) { var g = new GameObject("Ev"); g.transform.SetParent(ust, false); var s = g.AddComponent<UUEv>(); s.Hazirla(); return s; }
        void Hazirla() { UUModel.Koy(transform, "kaldirim", new Vector3(0, -.02f, 10), 0, 1, null, false); UUModel.Koy(transform, "k_hanim", new Vector3(-1.2f, 0, 0)); }
        public void Kamera(Camera k, out Vector3 yer, out Quaternion don) { k.fieldOfView = 34; k.nearClipPlane = 3; k.farClipPlane = 60; k.backgroundColor = UUModel.H("FFE9C2"); don = Quaternion.Euler(14, 0, 0); yer = new Vector3(0, 4.4f, -11.5f); }
        public void Yenile() { }
    }
}
