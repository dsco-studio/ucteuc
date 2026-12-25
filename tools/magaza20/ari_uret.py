# Vizir magaza gorselleri icin yuksek ayrintili 3B ari pozlari (yerel cizim, kredi yok)
import sys,inspect,textwrap; sys.path.insert(0,'/home/claude/vizir/tools/art3')
import kit,vz_ari as A,vz_sprite as v
R='/home/claude/m3/vzs/res'; d=list(kit.yaz.__defaults__); d[0]=R+'/Model'; kit.yaz.__defaults__=tuple(d)
if 'model' in sys.argv:
    A.ari('ari',2.6)
    import numpy as np
    def kanatlar(n=64,K0=5):
        L=[]
        for k,(sx,rx,rz,kz) in enumerate(((1,.62,.46,1.02),(-1,.62,.46,1.02),(1,.42,.32,.86),(-1,.42,.32,.86))):
            t=np.linspace(0,2*np.pi,n,endpoint=False); K=np.column_stack([rx*(1+np.cos(t)),rz*np.sin(t)*(.70+.30*np.cos(t))])*1.55; c=np.array([rx*1.55,0]); V=[(c[0],-.03,0)];N=[(0,-1.,0)];F=[];U=[0]
            for h in range(1,K0+1):
                u=h/K0; p=c+(K-c)*u; V+=[(a,-.03*(1-u*u),b) for a,b in p]; N+=[(sx*(a-c[0])*.35*u,-1.0,b*.35*u) for a,b in p]; U+=[u]*n
            for j in range(n):
                F.append((0,1+j,1+(j+1)%n))
                for h in range(K0-1): a=1+j+h*n; b=1+(j+1)%n+h*n; F+=[(a,b,b+n),(a,b+n,a+n)]
            V=np.array(V)*np.array([sx,1,1])+np.array([sx*.34,.42,kz]); C=np.column_stack([np.tile(A.R('D8F0FF'),(len(V),1)),np.array(U)]); L+=A.pr(kit.P(V,F,np.array(N)/np.linalg.norm(N,axis=1,keepdims=True),C=C,par=.9),12+k)
        return kit.yaz('kanatlar',L,aoyok=True)
    kanatlar()
    A.ari('ari_kralice_b',2.4,A.tac2,(),atki='B14FD0')
v.RES=R; O='/home/claude/m3/vzs/'
P={
 'uc_sol':v.ari(kol=[.75,1.25,.3,.7],bas=[.05,.16,.10,1],r=-30,rz=-16,rx=10,kan=[.62,.0,.2,0]),
 'uc_sag':v.ari(kol=[.75,1.25,.3,.7],bas=[.05,-.16,-.10,1],r=30,rz=16,rx=10,kan=[.62,.0,.2,0]),
 'el':v.ari(kol=[.10,0,0,.1],bas=[.02,.10,.10,1],rz=-6,kan=[.45,-.18,.15,0]),
 'sevin':v.ari(kol=[.02,1.35,.25,.1],yuz=[1,0,0,0],bas=[.06,0,-.08,1],rz=5,kan=[.55,-.10,.15,0]),
 'dusun':v.ari(kol=[1.0,1.15,0,.1],bas=[.16,-.22,-.20,1],kan=[.30,-.26,.15,0]),
}
if 'poz' in sys.argv:
    for k,n in P.items(): I=v.ciz(k,n,boy=1000,cik=O+k+'.png'); print(k,I.size,I.getbbox())
    I=v.ciz('kralice',v.ari('ari_kralice_b',kol=[.10,0,0,.1],bas=[.02,.08,.06,1],kan=[.42,-.18,.15,0]),yari=2.30,mer=(0,1.62,0),boy=1000,cik=O+'kralice.png')
