using UnityEngine;

namespace Vizir
{
    public partial class VZDunya
    {
        Transform evK, koyK;
        void EvGoster() { BolumHazirla(); bolumK.gameObject.SetActive(true); KameraBolum(); }
        void KoyGoster() { }
        void EvAdim(float dt) { KameraBolum(); }
        void KoyAdim(float dt) { }
    }
}
