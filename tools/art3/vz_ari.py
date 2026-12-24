# Vizir ve koyluler: tek orgu, parcalar uc noktadaki numarayla ayrilir (VZAri.shader hareket ettirir). z yukari, yuz -y yonune bakar
# parca: 0 govde 1 kafa 2 sol kol 3 sag kol (elindeki) 4 acik goz 5 gulen goz 6 gulen agiz 7 uzgun agiz+kas 8 anten 9 bacak 10 atki ucu
from kit import *
HC=np.array([0,0,2.02]); HR=np.array([1.02,.92,.88]); SARI,KAHVE,NANE='FFC62E','4A2A16','76CFA6'
def pr(L,k): return [p[:6]+(np.full(len(p[0]),k*16/255.),) for p in (L if isinstance(L,list) else [L])]
def yuzey(x,z,e=0.0):
    q=1-((x-HC[0])/HR[0])**2-((z-HC[2])/HR[2])**2; y=HC[1]-HR[1]*np.sqrt(np.maximum(q,1e-4)); N=np.stack([(x-HC[0])/HR[0]**2,(y-HC[1])/HR[1]**2,(z-HC[2])/HR[2]**2],-1); N/=np.linalg.norm(N,axis=-1,keepdims=True); return np.stack([x,y,z],-1)+N*e,N
def leke(pts,ren,e=.012,par=.35,halka=2,kab=0.0,mal=5):
    pts=np.array(pts,float); c=pts.mean(0); n=len(pts); V=[];N=[];F=[]; v,nn=yuzey(c[None,0],c[None,1],e+kab); V.append(v);N.append(nn)
    for k in range(1,halka+1):
        t=(k/halka)**.8; p=c+(pts-c)*t; v,nn=yuzey(p[:,0],p[:,1],e+kab*np.sqrt(max(0,1-t*t)))
        if kab: nn=nn+np.column_stack([(p[:,0]-c[0]),np.zeros(n),(p[:,1]-c[1])])*kab*9*t; nn/=np.linalg.norm(nn,axis=1,keepdims=True)
        V.append(v);N.append(nn)
    for j in range(n): F.append((0,1+j,1+(j+1)%n))
    for k in range(halka-1):
        for j in range(n): a=1+k*n+j;b=1+k*n+(j+1)%n; F+=[(a,b,b+n),(a,b+n,a+n)]
    V=np.concatenate(V); N=np.concatenate(N); F=np.array(F); t=np.cross(V[F[:,1]]-V[F[:,0]],V[F[:,2]]-V[F[:,0]]); u=(t*N[F].mean(1)).sum(1)<0; F[u]=F[u][:,::-1]; return P(V,F,N,ren,mal,par)
def el(cx,cz,rx,rz,n=18): t=np.linspace(0,2*np.pi,n,endpoint=False); return np.column_stack([cx+rx*np.cos(t),cz+rz*np.sin(t)])
def cizgi(f,r,n,m=5,**k): return tup_([yuzey(np.array([f(q)[0]]),np.array([f(q)[1]]),.018)[0][0] for q in np.linspace(-1,1,n)],r,m,**k)
def yuz(q):
    A=[];G=[];S=[];U=[]; n=lambda x:max(6,int(x*q))
    for s in (1,-1):
        x=s*.42; A+=[leke(el(x,2.08,.262,.305,n(18)),'FFFFFF',.010,.75,2,.05),leke(el(x+.02,2.06,.188,.226,n(16)),'5B3219',.064,.8),leke(el(x+.02,2.05,.118,.152,n(14)),'1C0D06',.073,.85,1),leke(el(x-.055,2.155,.066,.076,n(10)),'FFFFFF',.086,.8,1),leke(el(x+.085,1.965,.030,.036,8),'FFFFFF',.086,.8,1)]
        S.append(cizgi(lambda t:(x+.14*t,2.475+.035*(1-t*t)),np.array([.012,.024,.026,.024,.012]),5,renk=KAHVE,mal=5,par=.3))
        G.append(cizgi(lambda t:(x+.21*t,2.04+.15*(1-t*t)),np.r_[.018,np.full(n(6),.034),.018],n(6)+2,6,renk='2A150A',mal=5,par=.5))
        U.append(cizgi(lambda t:(x+.15*t,2.47-s*.055*t+.01),np.array([.014,.028,.028,.014]),4,renk=KAHVE,mal=5,par=.3))
    kafa=[leke(el(s*.69,1.77,.140,.100,n(14)),'FF9A6B',.012,.15,1,mal=9) for s in (1,-1)]
    t=np.linspace(np.pi,2*np.pi,n(12)); M=np.vstack([np.column_stack([.18*np.cos(t),1.80+.20*np.sin(t)]),np.column_stack([np.linspace(.18,-.18,6)[1:-1],np.full(4,1.79)])]); S+=[leke(M,'7A1F1A',.014,.4,2),leke(el(0,1.67,.095,.062,n(12)),'FF7F78',.024,.4,1),cizgi(lambda t:(.20*t,1.80-.012*(1-t*t)),np.r_[.010,np.full(5,.017),.010],7,renk='4A1A10',mal=5,par=.4)]
    U.append(cizgi(lambda t:(.13*t,1.66+.055*(1-t*t)),np.array([.014,.024,.027,.024,.014]),5,renk='5A2414',mal=5,par=.4)); return kafa,A,G,S,U
def kol(K,k,q,parmak=False):
    m=max(6,int(8*q)); E=egri(K,max(4,int(6*q))); L=[tup_(E,np.linspace(.135,.125,len(E)),m,kap=False,renk=SARI,mal=9,par=.28),kure_(tuple(E[-1]),(.165,.14,.165),max(7,int(10*q)),max(5,int(7*q)),renk=SARI,mal=9,par=.28)]
    if parmak: L+=[kure_((E[-1][0]+dx,E[-1][1],E[-1][2]+dz),(.066,.066,.09),6,5,renk=SARI,mal=9,par=.28) for dx,dz in ((-.12,.10),(-.02,.16),(.09,.12))]
    return pr(L,k)
def ari(ad,q=1.0,sapka=(),el_=(),sag=None,atki=NANE,boy=1.0):
    n=lambda x:max(6,int(round(x*q))); L=[]; kafa,A,G,S,U=yuz(q)
    L+=pr([kure_(HC,HR,n(26),n(16),renk=SARI,mal=9,par=.30)]+kafa+list(sapka),1)+pr(A,4)+pr(G,5)+pr(S,6)+pr(U,7)
    from scipy.interpolate import PchipInterpolator
    zz=np.array([-.16,-.13,.02,.16,.32,.42,.55,.64,.80,.90,1.04,1.14,1.24]); rr=np.array([0,.05,.20,.36,.50,.555,.585,.585,.565,.525,.45,.36,.28]); f=PchipInterpolator(zz,rr); prof=[]
    for a,b,c in [(-.16,.02,KAHVE),(.02,.24,SARI),(.24,.46,KAHVE),(.46,.70,SARI),(.70,.92,KAHVE),(.92,1.24,SARI)]:
        for t in np.linspace(a,b,4 if q>.8 else 3): prof.append((float(f(t)),float(t)-1e-4*(t==b),c))
    prof=[p for i,p in enumerate(prof) if i==0 or abs(p[1]-prof[i-1][1])>1e-6]; L+=pr(donel_(prof,(0,.06,0),n(20),sert=40,mal=9,par=.28),0)
    g=lambda p: bir(np.linalg.norm(np.stack([np.linalg.norm(p[...,:2]/np.array([1.0,.92]),axis=-1)-.40,(p[...,2]-1.20)*1.0],-1),axis=-1)-.135-.018*np.sin(np.arctan2(p[...,1],p[...,0])*5+p[...,2]*9),elips(p,(.36,-.24,1.14),(.12,.12,.13)),.06)
    if atki:
        L+=pr(govde(g,(-.62,-.6,.98),(.62,.6,1.42),.045,renk=atki,mal=4,par=.12,hedef=int(620*q)),0); T=[]
        for (u,v,w0) in ((.86,-.02,.17),(.72,-.26,.15)):
            K=egri([(.40,-.24,1.13),(.62,-.10,1.10+v*.3),(u,.04,1.06+v),(u+.22,.10,1.00+v*1.2)],6); V=[];N=[];F=[]
            for i,k in enumerate(K): ww=w0*(.55+.55*i/5); yn=np.array([0,0.0,1.0]); V+=[k-yn*ww/1.6,k+yn*ww/1.6]; N+=[(0,-1,.15*np.sin(i*2)),(0,-1,.15*np.sin(i*2))]
            for i in range(5): a=2*i; F+=[(a,a+2,a+3),(a,a+3,a+1)]
            V=np.array(V); N=np.array(N,float); N/=np.linalg.norm(N,axis=1,keepdims=True); T+=[P(V,F,N,atki,4,.1),P(V+np.array([0,.02,0]),[x[::-1] for x in F],-N,atki,4,.1)]
        L+=pr(T,10)
    for s in (1,-1): K=egri([(s*.30,-.05,2.80),(s*.42,-.12,3.10),(s*.66,-.18,3.26),(s*.86,-.20,3.14)],n(8)); L+=pr([tup_(K,.040,5 if q<.9 else 6,kap=False,renk=KAHVE,mal=5,par=.4),kure_(tuple(K[-1]),.125,n(10),n(7),renk='FFC22A',mal=5,par=.65)],8)
    L+=kol([(-.46,-.05,.98),(-.80,-.14,1.16),(-.98,-.22,1.46)],2,q,q>.8)+kol(sag or [(.46,-.05,.98),(.70,-.26,.84),(.66,-.42,.66)],3,q)+pr(list(el_),3)
    for s in (1,-1): L+=pr([tup_(egri([(s*.22,-.05,.22),(s*.27,-.14,-.04),(s*.27,-.20,-.24)],4),np.linspace(.15,.12,4),n(7),kap=False,renk=SARI,mal=9,par=.28),kure_((s*.27,-.24,-.26),(.135,.17,.12),n(9),n(6),renk=SARI,mal=9,par=.28)],9)
    return yaz(ad,L,zemin=None,uzak=.7)
def kanatlar():   # dort kanat: parca 12 sag ust 13 sol ust 14 sag alt 15 sol alt; kok (+-.34, y .42, z 1.02/.86), olcek 1.55
    L=[]
    for k,(sx,rx,rz,kz) in enumerate(((1,.62,.46,1.02),(-1,.62,.46,1.02),(1,.42,.32,.86),(-1,.42,.32,.86))):
        n=16; t=np.linspace(0,2*np.pi,n,endpoint=False); K=np.column_stack([rx*(1+np.cos(t)),rz*np.sin(t)*(.70+.30*np.cos(t))])*1.55; c=np.array([rx*1.55,0]); V=[(c[0],-.03,0)];N=[(0,-1.,0)];F=[];U=[0]
        for h in (1,2):
            u=h/2; p=c+(K-c)*u; V+=[(a,-.03*(1-u*u),b) for a,b in p]; N+=[(sx*(a-c[0])*.35*u,-1.0,b*.35*u) for a,b in p]; U+=[u]*n
        for j in range(n): F.append((0,1+j,1+(j+1)%n)); a=1+j;b=1+(j+1)%n; F+=[(a,b,b+n),(a,b+n,a+n)]
        V=np.array(V)*np.array([sx,1,1])+np.array([sx*.34,.42,kz]); C=np.column_stack([np.tile(R('D8F0FF'),(len(V),1)),np.array(U)]); L+=pr(P(V,F,np.array(N)/np.linalg.norm(N,axis=1,keepdims=True),C=C,par=.9),12+k)
    return yaz('kanatlar',L,aoyok=True)
# aksesuarlar
def tasik(L,c,don=None,o=1.0): return [tasi(p,c,don,o) for p in L]
sapka=[donel_([(0,2.62),(1.08,2.60),(1.12,2.66),(.62,2.76),(.58,2.80,'E0395A'),(.56,2.95,'F2D48A'),(.46,3.16,'F2D48A'),(0,3.22)],(0,.06,0),20,don=rot('x',6),renk='F2D48A',mal=2,par=.12)]
kep=[donel_([(0,2.66),(.74,2.64),(.78,2.72,'2E62C8'),(.76,2.86,'3B78E0'),(.62,3.04,'3B78E0'),(0,3.10)],(0,.10,0),20,renk='1F4796',mal=4,par=.2),kure_((0,-.66,2.70),(.46,.34,.05),12,5,renk='1F4796',mal=5,par=.5),kure_((0,-.62,2.90),(.12,.05,.10),8,5,renk='FFD23C',mal=6,par=.7)]
canta=[kutu_((.62,-.34,.62),(.52,.26,.42),.08,renk='A9672E',mal=4,par=.25),kutu_((.62,-.40,.74),(.50,.20,.20),.06,renk='8A4F22',mal=4,par=.25),kutu_((.56,-.42,.98),(.30,.04,.24),.01,renk='FFFFFF',mal=5,par=.3,don=rot('z',12)),kutu_((.56,-.445,.98),(.08,.02,.06),.01,renk='E0395A',mal=5,par=.5,don=rot('z',12))]
asci=[donel_([(0,2.70),(.52,2.68),(.54,2.90),(.50,2.92)],(0,.08,0),16,renk='FFFFFF',mal=4,par=.15)]+[kure_((.36*np.cos(a),.08+.36*np.sin(a),3.12),(.30,.30,.26),8,6,renk='FFFFFF',mal=4,par=.15) for a in np.linspace(0,6.28,6,endpoint=False)]+[kure_((0,.08,3.24),(.38,.38,.24),10,6,renk='FFFFFF',mal=4,par=.15)]
def kavanozcuk(o=.62,c=(.62,-.62,.42)): return tasik([donel_([(0,0),(.40,0),(.50,.08),(.52,.50),(.42,.72),(.36,.78)],n=14,sert=50,renk='F9A514',mal=5,par=.92),donel_([(.42,.76),(.47,.78),(.47,.86),(.40,.96),(0,1.0)],n=14,renk='F4E6C4',mal=4,par=.1)],c,None,o)
sula=tasik([donel_([(0,0),(.34,0),(.38,.05),(.36,.55),(.38,.60),(0,.55)],n=14,renk='3FA9E0',mal=5,par=.55),tup_([(.30,0,.18),(.62,0,.44),(.86,0,.74)],np.array([.08,.06,.05]),6,renk='3FA9E0',mal=5,par=.55),tup_(egri([(-.30,0,.50),(-.62,0,.62),(-.66,0,.28),(-.36,0,.12)],7),.045,5,renk='2E8CC4',mal=5,par=.5)],(.70,-.55,.34),rot('z',-20),.75)
tac2=[donel_([(.40,2.74),(.44,2.92),(.41,2.93),(.37,2.76)],(0,.05,0),16,renk='FFD24A',mal=6,par=.85)]+[p for i in range(7) for a in [np.radians(360*i/7)] for p in (tup_([(.41*np.cos(a),.05+.41*np.sin(a),2.88),(.50*np.cos(a),.05+.50*np.sin(a),3.16)],np.array([.08,.02]),5,kap=False,renk='FFD24A',mal=6,par=.85),kure_((.505*np.cos(a),.05+.505*np.sin(a),3.19),.055,6,5,renk='E0395A',mal=5,par=.9))]
gozluk=[]; 
for s in (1,-1): c=yuzey(np.array([s*.42]),np.array([2.07]),.12)[0][0]; gozluk.append(tasi(simit_((0,0,0),.33,.030,16,5,renk='C98A2A',mal=6,par=.8),tuple(c),rot('z',s*24)@rot('x',90)))
gozluk.append(tup_([yuzey(np.array([x]),np.array([2.10]),.13)[0][0] for x in (-.12,0,.12)],.026,5,renk='C98A2A',mal=6,par=.8)); topuz=[kure_((0,.30,2.92),(.42,.40,.30),12,8,renk='E9E4DA',mal=9,par=.2),kure_((0,.42,3.18),(.24,.24,.22),10,7,renk='F4F0E8',mal=9,par=.2)]
emzik=[tasi(kure_((0,0,0),(.13,.05,.13),10,6,renk='FF8FB4',mal=5,par=.6),tuple(yuzey(np.array([0.]),np.array([1.72]),.05)[0][0])),tasi(simit_((0,0,0),.075,.022,10,5,renk='FFFFFF',mal=5,par=.6),tuple(yuzey(np.array([0.]),np.array([1.70]),.13)[0][0]),rot('x',90))]; fiyonk=[tasi(kure_((0,0,0),(.20,.08,.13),9,6,renk='FF7FB0',mal=4,par=.2),(s*.19+.40,-.30,2.84),rot('y',s*18)) for s in (1,-1)]+[kure_((.40,-.36,2.84),(.08,.07,.08),7,5,renk='E0558C',mal=4,par=.2)]
def uret():
    kanatlar(); ari('ari'); Q=.74
    ari('ari_postaci',Q,kep,canta,atki=None); ari('ari_bahcivan',Q,sapka,sula,atki='E0554A'); ari('ari_balci',Q,asci,kavanozcuk(),atki='FFFFFF'); ari('ari_kralice',Q,tac2,(),atki='B14FD0'); ari('ari_bebek',Q,fiyonk+emzik,(),atki=None); ari('ari_nine',Q,gozluk+topuz,(),atki='C9A2E8')
def sprite_ari():   # yalniz arayuz gorselleri icin (oyuna girmez)
    import kit; k=yaz.__defaults__; ari('ari_kralice_b',1.0,tac2,(),atki='B14FD0'); ari('ari_kav',1.0,(),kavanozcuk())
if __name__=='__main__':
    import sys; (sprite_ari if 'spr' in sys.argv else uret)()
