using UnityEngine;

namespace Vizir
{
    // Kutugun ustundeki cam bal kavanozu: seviye gercekten yukselir, dolunca parlar ve ziplar.
    public class VZKavanozG : MonoBehaviour
    {
        Material camOn, camArka, balM; Transform kutuk, kav; float sev = -1, hedef, egim, egimV, zip = 1, zipV, pirT, olcek = 1; public bool Dolu; static float sonSeviye = -1;
        static readonly int iBal = Shader.PropertyToID("uBal"), iCam = Shader.PropertyToID("uCam");
        public static VZKavanozG Kur(Transform ust)
        {
            var t = VZModel.Bos("Kavanoz", ust); var k = t.gameObject.AddComponent<VZKavanozG>(); k.kutuk = VZModel.Koy(t, "Kutuk", VZModel.Orgu("kutuk"), VZModel.NesneCift).transform; k.kav = VZModel.Bos("Kav", t);
            k.balM = VZModel.Malzeme("VZBal"); VZModel.Koy(k.kav, "Bal", VZModel.Orgu("kav_bal"), k.balM); VZModel.Koy(k.kav, "Kapak", VZModel.Orgu("kav_kapak"), VZModel.NesneCift); k.camArka = VZModel.Malzeme("VZCam", 3000); k.camArka.SetFloat("_Cull", 1); k.camArka.SetVector(iCam, Vector4.zero); VZModel.Koy(k.kav, "CamArka", VZModel.Orgu("kav_cam"), k.camArka, false);
            k.camOn = VZModel.Malzeme("VZCam", 3005); k.camOn.SetFloat("_Cull", 2); k.camOn.SetVector(iCam, new Vector4(1, 0, 0, 0)); VZModel.Koy(k.kav, "CamOn", VZModel.Orgu("kav_cam"), k.camOn, false); return k;
        }
        void OnDestroy() { Destroy(camOn); Destroy(camArka); Destroy(balM); }
        public void Yerles(Vector3 p, float kutukOlcek, float kavOlcek) { transform.localPosition = p; kutuk.localScale = Vector3.one * kutukOlcek; olcek = kavOlcek; kav.localPosition = new Vector3(0, .845f * kutukOlcek, 0); }
        public Vector3 Govde => kav.position + new Vector3(0, .75f * olcek, 0); public Vector3 Levha => transform.position + new Vector3(0, .845f * kutuk.localScale.y * .42f, -1.0f * kutuk.localScale.z); public float Olcek => olcek;
        // o: 0..1 doluluk. Ana sayfaya donunce bal eski yerinden yeni yerine yukselir
        public void Seviye(float o, bool canli = true) { hedef = Mathf.Lerp(.17f, 1.30f, o); if (sev < 0) sev = canli && sonSeviye >= 0 ? sonSeviye : hedef; sonSeviye = hedef; }
        public void Zipla(float g = 1) { zipV -= 4f * g; egimV += Random.Range(-1f, 1f) * g; }
        public void Bosalt() { VZEfekt.BalSicra(Govde + new Vector3(0, .5f * olcek, -.3f), .8f, 14); VZEfekt.Pirilti(Govde, VZRenk.H("FFE27A"), 18, .8f); Zipla(1.5f); }
        void Update()
        {
            float dt = Mathf.Min(VZTime.Dt, .04f); if (sev >= 0 && Mathf.Abs(sev - hedef) > .0005f) { float o = sev; sev = Mathf.MoveTowards(sev, hedef, dt * Mathf.Max(.16f, Mathf.Abs(hedef - sev) * 1.3f)); if (sev > o && !VZSave.reduceMotion) egimV += Mathf.Sin(VZTime.T * 11) * dt * 1.4f; }
            egimV += (-egim * 46 - egimV * 2.2f) * dt; egim += egimV * dt; zipV += ((1 - zip) * 240 - zipV * 13) * dt; zip = Mathf.Clamp(zip + zipV * dt, .7f, 1.3f); if (Dolu && !VZSave.reduceMotion) { pirT -= dt; if (pirT <= 0) { pirT = .28f; VZEfekt.Pirilti(Govde + new Vector3(Random.Range(-.4f, .4f), Random.Range(-.3f, .5f), -.5f), VZRenk.H("FFF0A0"), 1, .2f); if (Random.value < .18f) Zipla(.5f); } }
            float xs = 1 / Mathf.Sqrt(zip); kav.localScale = new Vector3(xs, zip, xs) * olcek; balM.SetVector(iBal, new Vector4(sev < 0 ? .2f : sev, egim * .10f, 0, 0));
        }
    }
}
