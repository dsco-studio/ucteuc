# Vizir 3B: petek gozu (duvar + kapak tek orgu; kapak uclari w=1), arici cercevesi, bal damlasi, mum kirigi
from kit import *
from vz_ev import duz
def altigen(ap,r,m=3):   # sivri ucu yukari (y)
    Q=[]; R0=(ap-r)/np.cos(np.pi/6)
    for i in range(6):
        a=np.radians(90+60*i); c=np.array([np.cos(a),np.sin(a)])*R0
        for t in np.linspace(-np.pi/6,np.pi/6,m+1): Q.append(c+r*np.array([np.cos(a+t),np.sin(a+t)]))
    return np.array(Q)
def halkalar(kat,renk,mal,par,w,mask=0.0,kapak=False,m=3,ap=.488,ro=.115):   # ortak kenarli halka orgu (az uc nokta)
    H=np.array([np.column_stack([altigen(ap*o,ro*o,m),np.full(6*(m+1),z)]) for o,z in kat]); n=H.shape[1]; du=np.gradient(H,axis=0); dv=np.roll(H,-1,1)-np.roll(H,1,1); N=np.cross(dv,du); N/=np.maximum(np.linalg.norm(N,axis=-1,keepdims=True),1e-9); F=[]
    for i in range(len(kat)-1):
        for j in range(n): a=i*n+j;b=i*n+(j+1)%n; F+=[(a,b,b+n),(a,b+n,a+n)]
    V=H.reshape(-1,3); N=N.reshape(-1,3); C=np.repeat(np.array([np.append(R(c),mask) for c in renk]),n,0)
    if kapak: V=np.vstack([V,[0,0,kat[-1][1]+.002]]); N=np.vstack([N,[0,0,1.]]); C=np.vstack([C,C[-1]]); k=len(V)-1; F+=[(k-n+j,k-n+(j+1)%n,k) for j in range(n)]
    return P(V,F,N,C=C,mal=mal,par=par,w=w)
def goz():
    d=halkalar([(1.0,-.03),(1.0,.20),(.975,.285),(.915,.318),(.862,.292),(.838,.205)],['B8650C','DD9222','F6B23C','FFCB62','F3AE38','B96A12'],14,.55,0.0)
    k=halkalar([(.862,.225),(.80,.258),(.62,.276),(.30,.286)],['FFFFFF']*4,14,.5,1.0,1.0,True)
    return yaz('goz',[d,k],zemin=None,uzak=.25)
def cerceve():   # W=8, D=8 icin; kosedeki uclar oyunda tahta boyuna gore kaydirilir (VZTahtaG)
    W,D,k=8.0,8.0,.30; L=[P([(x*(W/2-.05),y*(D/2-.05),.02) for x,y in ((-1,-1),(1,-1),(1,1),(-1,1))],[(0,1,2),(0,2,3)],[(0,0,1)]*4,'CF8424',26,.45)]
    for s in (1,-1): L.append(kutu_((s*(W/2-k/2),0,.15),(k,D,.40),.08,renk='DDA05C',mal=13,par=.38))
    L.append(kutu_((0,D/2-k*.62,.20),(W+1.2,k*1.5,.52),.09,renk='E6AE6A',mal=2,par=.40)); L.append(kutu_((0,-D/2+k/2,.18),(W+.06,k*1.15,.46),.09,renk='E6AE6A',mal=2,par=.40))
    for sx in (1,-1):
        for sy in (1,-1):
            for d in (0,.24): L.append(donel_([(.062,.0),(.058,.028),(0,.042)],(sx*(W/2-k/2),sy*(D/2-k*.62)-sy*d*(1 if sy>0 else .0)+ (0 if sy>0 or d==0 else .22),.45 if sy>0 and d==0 else .34 if sy>0 else .40 if d==0 else .345),8,renk='C4C9D0',mal=6,par=.6))
    return yaz('cerceve',L,zemin=-.05,uzak=.5)
def ufak():
    yaz('damla3',[tasi(donel_([(0,0),(.16,.05),(.20,.16),(.13,.32),(.05,.46),(0,.54)],n=10,sert=85,renk='FFB21A',mal=5,par=.95),(0,0,-.2))],aoyok=True)
    yaz('top',[kure_((0,0,0),1.0,14,9,renk='FFFFFF',mal=5,par=.8,mask=1.0)],aoyok=True)
def uret(): goz(); cerceve(); ufak()
if __name__=='__main__': uret()
