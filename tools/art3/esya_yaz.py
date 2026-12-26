# esya_tablo.py -> Core/MGEsya.cs (URETILMIS). Kullanim: python3 esya_yaz.py
import os; from esya_tablo import T
K=os.path.dirname(os.path.abspath(__file__)); r=[]
for i,(ad,ton,dur,_,oda,kap,vit) in enumerate(T): r.append('            new MGEsya("%s", %d, new Vector3(%g, %g, %g), new Vector3(%g, 0, %g), %s),'%(ad,kap,vit[0],vit[1],vit[2],-dur[0][0],-dur[0][1],', '.join('"%s"'%t for t in ton))+f'   // {i}')
open(K+'/../../MisafirGeliyor/Assets/Misafir/Scripts/Core/MGEsya.cs','w').write('''using UnityEngine;

namespace MisafirGeliyor
{
    // URETILMIS DOSYA: tools/art3/esya_yaz.py (kaynak esya_tablo.py). Sira = kimlik.
    public sealed class MGEsya
    {
        public readonly string ad; public readonly int kap; public readonly Vector3 vit, dur; public readonly Color[] ton;     // vit: vitrin durusu, dur: yerde dogal durus (derece); ton: dogrusal renk
        MGEsya(string a, int k, Vector3 v, Vector3 d, params string[] t) { ad = a; kap = k; vit = v; dur = d; ton = new Color[t.Length]; for (int i = 0; i < t.Length; i++) ton[i] = MGRenk.H(t[i]).linear; }
        public Color Ton(int r) => ton[r %% ton.Length]; public string Simge => "es_" + ad;
        static MGEsya[] hepsi; public static MGEsya Al(int i) => (hepsi ?? (hepsi = Liste()))[i]; public static int Sayi => (hepsi ?? (hepsi = Liste())).Length;
        static MGEsya[] Liste() => new[]
        {
%s
        };
    }
}
'''%'\n'.join(r)); print(len(T),'esya')
