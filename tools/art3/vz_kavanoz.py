# Vizir 3B: ana sayfadaki bal kavanozu (cam, bal, kapak), kutuk, bulut, tepe, arazi
from kit import *
from vz_cicek import yap,yapraklar,HEP,kubbe,okta
from vz_ev import tasik,duz
from vz_goz import altigen
rs=np.random.RandomState(31)
CAMP=[(0,.0),(.40,.0),(.58,.03),(.68,.13),(.72,.30),(.72,1.02),(.69,1.20),(.60,1.33),(.52,1.40),(.50,1.47),(.55,1.50),(.55,1.55),(.50,1.56)]
def cam(): return yaz('kav_cam',donel_([(r,z) for r,z in CAMP],n=36,sert=80,renk='FFFFFF',mal=5,par=.95),aoyok=True)
def bal():   # seviye golgelendiricide kesilir (VZBal); yukaridan kapali, cok halkali
    P_=[(0,.05),(.36,.05),(.53,.075),(.625,.16),(.665,.30)]+[(.668,z) for z in np.linspace(.38,1.06,12)]+[(.64,1.19),(.56,1.30),(.48,1.38),(.30,1.385),(0,1.386)]; return yaz('kav_bal',donel_(P_,n=32,sert=70,renk='FFB21A',mal=0,par=.9),aoyok=True)
def kapak():
    n=36; an=np.linspace(0,2*np.pi,n,endpoint=False); L=[]
    def H_(r,z,d): q=r*(1+.055*d*np.sin(an*9)); return np.column_stack([q*np.cos(an),q*np.sin(an),z-.05*d*np.cos(an*9)])
    for K,ren in (([(.0,1.66,0),(.30,1.655,0),(.50,1.63,0),(.575,1.56,.0),(.585,1.47,.0),(.68,1.375,.9),(.745,1.32,1.25)],'E2463C'),([(.745,1.32,1.25),(.81,1.265,1.6)],'FFF6E6')):
        G=np.array([H_(*k) for k in K]); du=np.gradient(G,axis=0); dv=np.roll(G,-1,1)-np.roll(G,1,1); N=np.cross(dv,du); N/=np.maximum(np.linalg.norm(N,axis=-1,keepdims=True),1e-9); F=[]
        if K[0][0]==0: N[0]=(0,0,1)
        if N[-1,:,2].mean()<0: N=-N
        for i in range(len(K)-1):
            for j in range(n): a=i*n+j;b=i*n+(j+1)%n; F+=[(a,a+n,b+n),(a,b+n,b)]
        L.append(P(G.reshape(-1,3),F,N.reshape(-1,3),ren,mal=4,par=.12))
    for i in range(11): a=i*2.39996; r=.50*np.sqrt((i+.5)/11); L.append(tasi(donel_([(.045,0),(0,.004)],n=8,renk='FFF6E6',mal=4),(r*np.cos(a),r*np.sin(a),1.652-.03*(r/.5)**4)))
    L.append(simit_((0,0,1.475),.592,.036,26,6,renk='D9B06A',mal=4))
    for s in (1,-1): L.append(tasi(simit_((0,0,0),.10,.028,12,5,renk='D9B06A',mal=4),(s*.11+.05,-.62,1.46),rot('x',90)@rot('z',0)))
    L+=[tup_(egri([(.05,-.62,1.46),(.05+s*.07,-.68,1.34),(.05+s*.12,-.69,1.20)],5),.024,5,renk='D9B06A',mal=4) for s in (1,-1)]
    # etiket: krem altigen, ortada bal petegi
    A=altigen(.30,.06,2); et=[]; V=[];Nn=[]
    for x,z in A: a=x/.735; V.append((.735*np.sin(a),-.735*np.cos(a),.66+z)); Nn.append((np.sin(a),-np.cos(a),0))
    V.append((0,-.737,.66)); Nn.append((0,-1,0)); m=len(A); Fk=[(i,(i+1)%m,m) for i in range(m)]; L.append(P(V,Fk,Nn,'FFF4D8',5,.25))
    for q in [(0,0)]+[(np.cos(np.radians(a))*.135,np.sin(np.radians(a))*.135) for a in range(0,360,60)]:
        A=altigen(.058,.012,1); V=[];Nn=[]
        for x,z in A: a=(x+q[0])/.735; V.append((.742*np.sin(a),-.742*np.cos(a),.66+z+q[1])); Nn.append((np.sin(a),-np.cos(a),0))
        a=q[0]/.735; V.append((.752*np.sin(a),-.752*np.cos(a),.66+q[1])); Nn.append((np.sin(a),-np.cos(a),0)); m=len(A); L.append(P(V,[(i,(i+1)%m,m) for i in range(m)],Nn,'F7A31C',5,.8))
    return yaz('kav_kapak',L,zemin=None,uzak=.3)
def kasik(): return yaz('kav_kasik',[tup_([(0,0,.0),(0,0,1.25)],.040,8,renk='C98F4C',mal=3,par=.3)]+[donel_([(.03,z-.045),(.13,z-.03),(.13,z+.03),(.03,z+.045)],n=14,sert=50,renk='D9A25C',mal=2,par=.3) for z in np.linspace(.05,.42,5)]+[kure_((0,0,1.28),(.06,.06,.06),8,6,renk='C98F4C',mal=3,par=.3)],zemin=None,uzak=.2)
def kutuk():
    L=[]; n=30; an=np.linspace(0,2*np.pi,n,endpoint=False); f=1+.035*np.sin(an*7)+.03*np.sin(an*4+1); K=[(1.34,-.05),(1.16,.10),(1.06,.30),(1.04,.74),(1.08,.80),(1.04,.84)]; H=[np.column_stack([r*(1+(f-1)*(1.6 if z<.2 else 1))*np.cos(an),r*(1+(f-1)*(1.6 if z<.2 else 1))*np.sin(an),np.full(n,z)]) for r,z in K]; G=np.array(H); du=np.gradient(G,axis=0); dv=np.roll(G,-1,1)-np.roll(G,1,1); N=np.cross(dv,du); N/=np.linalg.norm(N,axis=-1,keepdims=True); F=[]
    for i in range(len(K)-1):
        for j in range(n): a=i*n+j;b=i*n+(j+1)%n; F+=[(a,b,b+n),(a,b+n,a+n)]
    c=np.repeat(np.array([np.append(R(x),0) for x in ('5E3E22','6E4A2A','7A5230','7E5634','6A4526','8A5E38')]),n,0); L.append(P(G.reshape(-1,3),F,N.reshape(-1,3),C=c,mal=3,par=.08))
    T=[]; Rn=[('E9C48C',0),('DDB173',.18),('EBCB96',.36),('D9A968',.55),('EBCB96',.74),('D2A062',.92),('8A5E38',1.0)]; V=[(0,0,.845)];C=[np.append(R('C98F4C'),0)]
    for ren,o in Rn[1:]:
        for j in range(n): V.append((1.04*f[j]*o*np.cos(an[j]),1.04*f[j]*o*np.sin(an[j]),.845)); C.append(np.append(R(ren),0))
    F=[(0,1+j,1+(j+1)%n) for j in range(n)]
    for i in range(len(Rn)-2):
        for j in range(n): a=1+i*n+j;b=1+i*n+(j+1)%n; F+=[(a,a+n,b+n),(a,b+n,b)]
    L.append(P(V,F,[(0,0,1)]*len(V),C=np.array(C),mal=1,par=.12))
    for a,o in ((-2.45,.20),(-.62,.24),(-2.15,.12)): L.append(tasi(kure_((0,0,0),(o,o*.42,.07),9,6,renk='6FB23A',mal=8,par=.1),(1.07*np.cos(a),1.07*np.sin(a),.80),rot('z',np.degrees(a)+90)@rot('x',28)))
    L+=tasik(HEP['papatya'](1),(-.95,-.62,.90),rot('x',28),.19)+[donel_([(.07,0),(.08,.10),(.06,.24)],(1.02,-.74,.0),8,renk='FFF4E0',mal=9),donel_([(0,.20),(.22,.20),(.24,.25),(.18,.36),(0,.42)],(1.02,-.74,.0),12,renk='E5382E',mal=5,par=.5)]
    return yaz('kutuk',L,zemin=0,uzak=.6)
def bulut(): 
    r=np.random.RandomState(5); L=[kure_((x,0,z),(o,o*.7,o*.72),12,7,renk='FFFFFF',mal=9,par=.05) for x,z,o in ((0,.25,1.0),(-1.0,.05,.72),(1.05,.08,.78),(-1.85,-.05,.45),(1.85,-.05,.48),(.45,.70,.62),(-.42,.62,.55))]; return yaz('bulut',L,zemin=None,uzak=.8)
def tepe(): return yaz('tepe',[kure_((0,0,0),(1,1,1),28,12,renk='FFFFFF',mal=1,par=.02,mask=1.0)],aoyok=True)
def degirmen():   # uzaktaki degirmen (kolu ayri doner)
    yaz('degirmen',[donel_([(.62,0),(.46,1.5),(.44,1.52)],n=14,renk='FFF3DF',mal=1,par=.1),donel_([(.56,1.46),(.50,1.56),(0,2.12)],n=14,renk='E0553A',mal=2,par=.2),kure_((0,0,2.14),(.06,.06,.07),7,5,renk='F0C46C',mal=6,par=.6),tasi(donel_([(.09,0),(.09,.30),(0,.36)],n=8,renk='8A5A2E',mal=2),(0,-.38,1.42),rot('x',90))]+__import__('vz_ev').kapi(.16,.26,-.60,.0)+__import__('vz_ev').pencere(0,-.52,.98,.10),zemin=0,uzak=.6)
    L=[kure_((0,0,0),(.09,.09,.09),8,6,renk='C98F4C',mal=5,par=.3)]
    for i in range(4): d=rot('y',90*i+20); L+=[tasi(duz((0,0,.62),(.05,.04,1.2),renk='9A6334',mal=3),(0,0,0),d),tasi(duz((.14,.0,.72),(.24,.02,.88),renk='FFF6E6',mal=4),(0,0,0),d)]
    return yaz('degirmen_kol',L,aoyok=True)
def uret(): cam(); bal(); kapak(); kasik(); kutuk(); bulut(); tepe(); degirmen()
if __name__=='__main__': uret()
