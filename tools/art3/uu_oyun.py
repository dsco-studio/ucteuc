# Ucte Uc 2.0 oyun modelleri (hafif). Kullanim: python3 uu_oyun.py  -> UcteUc/Assets/UcteUc/Resources/Model/*.bytes
# Birim = oyun birimi (ekran 20 birim yuksek). Kitte z yukari, y uzak (Unity: x, z, y). Derinlik 1/sin(60) gerilmistir (karo ekranda kare kalir).
import os, sys
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
from kit import *
CIK=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','UcteUc/Assets/UcteUc/Resources/Model'); SE=np.sin(np.radians(60)); rs=np.random.RandomState(5)
def yk(w,d,r,k=3):   # yuvarlak koseli dikdortgen anahat (saat yonunun tersi)
    P_=[]
    for sx,sy,a0 in ((1,1,0),(-1,1,90),(-1,-1,180),(1,-1,270)):
        for t in np.linspace(0,90,k+1): a=np.radians(a0+t); P_.append((sx*(w/2-r)+r*np.cos(a),sy*(d/2-r)+r*np.sin(a)))
    return np.array(P_)
def blok(w,d,r,kat,k=3,tavan=True,taban=False):   # kat: [(icbukey, z, renk, mal, par, egim)] ; egim: normalin z payi (0 yan, 1 ust)
    H=[]; 
    for ic,z,ren,mal,par,eg in kat: q=yk(w-2*ic,d-2*ic,max(r-ic,.01),k); H.append((q,z,ren,mal,par,eg))
    n=len(H[0][0]); L=[]
    dn=yk(1,1,.5,k); dn=dn/np.linalg.norm(dn,axis=1,keepdims=True)
    for a,b in zip(H[:-1],H[1:]):
        if a[2] is None: continue
        V=[];N=[]
        for h in (a,b): V.append(np.column_stack([h[0],np.full(n,h[1])])); e=h[5]; N.append(np.column_stack([dn*np.sqrt(max(0,1-e*e)),np.full(n,e)]))
        F=[]
        for j in range(n): i2=(j+1)%n; F+=[(j,i2,i2+n),(j,i2+n,j+n)]
        L.append(P(np.concatenate(V),F,np.concatenate(N),b[2],b[3],b[4]))
    if tavan: T=H[-1]; q=np.column_stack([T[0],np.full(n,T[1])]); L.append(P(q,[(0,j,j+1) for j in range(1,n-1)],np.tile((0,0,1.),(n,1)),T[2],T[3],T[4]))
    return birles(L)
BAM,FIL='C98A45','F8E9CB'
def karo():
    k=[(.018,0,BAM,2,.3,-.2),(.0,.022,BAM,2,.3,0),(.0,.112,BAM,2,.3,0),(.012,.119,BAM,2,.2,.2),(.012,.121,FIL,14,.4,-.3),(.0,.130,FIL,14,.5,0),(.0,.188,FIL,14,.5,.05),(.012,.219,FIL,14,.55,.62),(.040,.235,FIL,14,.55,1)]
    return yaz('karo',blok(.95,.95/SE,.105,k,3),CIK,0,.5)
karo()
def izgara(n=10):
    g=np.arange(n+1)/n-.5; V=np.array([(x,y,0) for x in g for y in g]); F=[]
    for i in range(n):
        for j in range(n): p=i*(n+1)+j; F+=[(p,p+n+1,p+n+2),(p,p+n+2,p+1)]
    yaz('izgara',P(V,F,np.tile((0,0,1.),(len(V),1))),CIK,None,.3,aoyok=True)
izgara()
yaz('duz',P([(-.5,-.5,0),(.5,-.5,0),(.5,.5,0),(-.5,.5,0)],[(0,1,2),(0,2,3)],[(0,0,1.)]*4),CIK,None,.3,aoyok=True)
# --- raf: goz (1 birim), uc parcalar oyunda dizilir. Govde: birim goz genisligi 1, derinlik 1.30/SE
def raf():
    D=1.30/SE; ah,ac='8A4F2A','A8652F'
    # orta parca: x -.5...5 ; taban + on/arka cita + goz kecesi + bolme (sagda)
    L=[tasi(blok(1.0,D,.001,[(0,0,ah,2,.4,0),(0,.20,ah,2,.4,0)],0),(0,0,0))]
    for s in (1,-1): L.append(tasi(P(*kutu3((1.0,.16,.34),.05,1),renk=ac,mal=2,par=.5),(0,s*(D/2-.08),.25)))
    L.append(tasi(blok(.90,D-.36,.06,[(0,.19,'3A1E12',4,.05,1),(0,.205,'3A1E12',4,.05,1)],2),(0,0,0)))
    yaz('raf_orta',L,CIK,0,.5); yaz('raf_bolme',[P(*kutu3((.055,D-.30,.13),.022,1),renk=ac,mal=13,par=.45)],CIK,None,.3,aoyok=True)
    # uc parca (sag): x 0..0.24
    L=[tasi(P(*kutu3((.24,D,.40),.07,2),renk=ac,mal=13,par=.5),(.12,0,.20))]
    for s in (1,-1):
        c=(.10,s*(D/2-.11),.24); L.append(tasi(P(*kutu3((.32,.30,.42),.07,2),renk='E8B44C',mal=6,par=.66),c)); L.append(kure_((c[0],c[1],.47),.060,10,6,renk='FFD98A',mal=6,par=.85))
    yaz('raf_uc',L,CIK,0,.5)
raf()
# --- yan tezgah: kucuk tahta tepsi (3 goz)
def yantez():
    L=[blok(3.02,1.0/SE,.12,[(.02,0,'9A5C30',2,.4,0),(0,.03,'9A5C30',2,.4,0),(0,.12,'B97A42',2,.5,.1),(.03,.16,'C98A50',2,.5,.7),(.07,.17,'C98A50',2,.5,1)],3)]
    for i in (-1,0,1): L.append(tasi(blok(.88,.86/SE,.08,[(0,.170,'7A4422',2,.3,1),(0,.173,'7A4422',2,.3,1)],2),(i*.97,0,0)))
    yaz('yantez',L,CIK,0,.4)
yantez()
# --- sergi: ortasi duz, kenarda hafif dalga. birim: 1 x 1 (oyunda olceklenir), dalga ayri kanalda (W)
def ortu(nx=16,ny=26):
    x=np.linspace(-.5,.5,nx+1); y=np.linspace(-.5,.5,ny+1); X,Y=np.meshgrid(x,y,indexing='ij'); e=np.minimum(np.minimum(X+.5,.5-X)*9,np.minimum(Y+.5,.5-Y)*13); w=np.clip(1-e/.8,0,1); Z=w*(.5+.5*np.sin(X*28+Y*31)*np.cos(Y*24))
    F=[]
    for i in range(nx):
        for j in range(ny): p=i*(ny+1)+j; F+=[(p,p+ny+1,p+ny+2),(p,p+ny+2,p+1)]
    V=np.stack([X,Y,Z*.07],-1).reshape(-1,3); dx=np.gradient(Z*.07,x*9,axis=0); dy=np.gradient(Z*.07,y*13,axis=1); N=np.stack([-dx,-dy,np.ones_like(Z)],-1).reshape(-1,3); N/=np.linalg.norm(N,axis=1,keepdims=True); yaz('ortu',P(V,F,N,mal=4,par=.1),CIK,None,.3,aoyok=True)
ortu()
def sacak(n=74):   # x -.5...5 boyunca puskul sirasi, uzunluk +y
    L=[]
    for i in range(n):
        x0=(i-(n-1)/2)/n; w=.0082/2; h=.02; l=.30+rs.uniform(-.03,.03); d=rs.uniform(-.0012,.0012); c=np.append(R('E9B955' if i%2 else 'F6D58A'),0.)
        V=[(x0-w,0,.0),(x0+w,0,.0),(x0,0,h*2.2),(x0-w+d,l,0),(x0+w+d,l,0),(x0+d,l,h*1.6)]; F=[(1,4,5),(1,5,2),(0,2,5),(0,5,3),(3,5,4)]; N=[(-.6,0,.8),(.6,0,.8),(0,0,1),(-.6,.3,.7),(.6,.3,.7),(0,.4,.9)]; N=np.array(N)/np.linalg.norm(N,axis=1,keepdims=True); L.append(P(V,F,N,mal=4,par=.2,C=np.tile(c,(6,1))))
    yaz('sacak',L,CIK,None,.3,aoyok=True)
sacak()
# --- kaldirim: egik kenarli tas ustleri. Sokak ve alt bolge; ortunun altinda kalan orta kisim seyrek tek yuzey
def tas(x,y,w,d,z,ren,bv=.055):
    ic=np.array([(-w/2+bv,-d/2+bv),(w/2-bv,-d/2+bv),(w/2-bv,d/2-bv),(-w/2+bv,d/2-bv)]); di=np.array([(-w/2,-d/2),(w/2,-d/2),(w/2,d/2),(-w/2,d/2)]); V=[(x+a,y+b,z) for a,b in ic]; N=[(a*.10/max(w,.1),b*.10/max(d,.1),1) for a,b in ic]; F=[(0,1,2),(0,2,3)]
    for i in range(4):
        j=(i+1)%4; m=(di[i]+di[j])/2; m=m/np.linalg.norm(m); o=len(V); V+=[(x+ic[i][0],y+ic[i][1],z),(x+ic[j][0],y+ic[j][1],z),(x+di[j][0],y+di[j][1],z-.075),(x+di[i][0],y+di[i][1],z-.075)]; N+=[(m[0]*.35,m[1]*.35,.94)]*2+[(m[0]*.85,m[1]*.85,.5)]*2; F+=[(o,o+3,o+2),(o,o+2,o+1)]
    N=np.array(N,float); N/=np.linalg.norm(N,axis=1,keepdims=True); return P(V,F,N,ren,1,.16)
def kaldirim(ad,y0,y1,xw=9.6,tohum=2):
    L=[]; r=np.random.RandomState(tohum); y=y0
    while y<y1:
        d=r.choice([.92,1.05,1.18]); x=-xw+r.uniform(-.6,0)
        while x<xw:
            w=r.uniform(1.0,1.75); t=r.uniform(-.06,.06); ren=np.clip(np.array(R('EBD3A6'))*(1+t)+np.array([r.uniform(-.02,.03),r.uniform(-.02,.01),r.uniform(-.05,.02)]),0,1); L.append(tas(x+w/2,y+d/2,w-.06,d-.06,r.uniform(-.018,.018),ren)); x+=w
        y+=d
    L.append(P([(-xw-1,y0-.5,-.07),(xw+1,y0-.5,-.07),(xw+1,y1+1,-.07),(-xw-1,y1+1,-.07)],[(0,1,2),(0,2,3)],[(0,0,1.)]*4,'8F7148',1,.05)); return yaz(ad,L,CIK,-.07,.30)
kaldirim('kaldirim',-13.4,13.4,tohum=2)
# --- tente: cizgili ortu (renk: ton maskesi), dalgali etek. Birim genislik 3.5; arkasi derine uzar
def tente(W=3.5,n=7,D=3.4):
    L=[]; g=W/n; dir_=[]
    for i in range(n):
        x=(i-(n-1)/2)*g; ma=1.0 if i%2==0 else 0.0; ren='FFFFFF' if ma else 'FFF3DC'; m=7; V=[];N=[];F=[]
        for a in range(m+1):
            t=a/m; y=-1.3+t*D; z=1.75+1.05*t+.16*np.sin(np.pi*min(1,t*1.2)); 
            for k in range(3): V.append((x+(k-1)*g/2,y,z+.045*(1-abs(k-1)))); N.append((.12*(k-1),-.40+.18*np.cos(np.pi*t),1))
        for a in range(m):
            for k in range(2): p=a*3+k; F+=[(p,p+1,p+4),(p,p+4,p+3)]
        N=np.array(N,float); N/=np.linalg.norm(N,axis=1,keepdims=True); L.append(P(V,F,N,ren,4,.12,mask=ma))
        an=np.linspace(np.pi,2*np.pi,8); Q=np.array([(x+np.cos(q)*g/2,-1.32,1.52+np.sin(q)*g*.55) for q in an]); U=np.array([(x-g/2,-1.3,1.77),(x+g/2,-1.3,1.77)]); VV=np.vstack([U,Q]); FF=[(0,2+j,3+j) for j in range(7)]+[(0,9,1)]; NN=np.tile((0,-1,.25),(len(VV),1)).astype(float); NN/=np.linalg.norm(NN,axis=1,keepdims=True); L.append(P(VV,FF,NN,ren,4,.12,mask=ma)); L.append(P(VV,[f[::-1] for f in FF],-NN,ren,4,.12,mask=ma))
    L.append(tup_([(-W/2-.05,-1.3,1.80),(W/2+.05,-1.3,1.80)],.055,6,renk='E8B44C',mal=6,par=.6))
    for s in (1,-1): L.append(tup_([(s*(W/2-.08),-1.25,0),(s*(W/2-.08),-1.25,1.8)],.075,6,renk='7A4524',mal=13,par=.4))
    L.append(tasi(P(*kutu3((W-.3,1.7,.84),.06,1),renk='A8652F',mal=2,par=.4),(0,.35,.42))); L.append(tasi(P(*kutu3((W-.3,.06,.34),.02,1),renk='FFFFFF',mal=5,par=.5,mask=1.0),(0,-.52,.60)))
    return yaz('tente',L,CIK,0,1.2)
tente()
# --- engeller ve araclar (birim: karo = 1 x 1/SE, ust yuzey z=.235)
def vitrin():   # pirinc cerceveli cam kutu; camlar ayri orgu (cam)
    w,d,h=.96,.96/SE,.40; L=[]; ren='E8B44C'
    def cub(a,b,k=.030): return tup_([a,b],k,6,kap=False,renk=ren,mal=6,par=.66)
    x,y=w/2-.03,d/2-.03
    for z in (.245,h): L+=[cub((-x,-y,z),(x,-y,z)),cub((-x,y,z),(x,y,z)),cub((-x,-y,z),(-x,y,z)),cub((x,-y,z),(x,y,z))]
    for sx in (1,-1):
        for sy in (1,-1): L.append(cub((sx*x,sy*y,.24),(sx*x,sy*y,h))); L.append(kure_((sx*x,sy*y,h+.005),.052,8,6,renk='FFD98A',mal=6,par=.8))
    yaz('vitrin',L,CIK,None,.3,aoyok=True)
    V=[(-x,-y,h),(x,-y,h),(x,y,h),(-x,y,h)]; F=[(0,1,2),(0,2,3)]; N=[(0,0,1.)]*4
    for a,b,n in (((-x,-y),(x,-y),(0,-1,0)),((x,y),(-x,y),(0,1,0)),((-x,y),(-x,-y),(-1,0,0)),((x,-y),(x,y),(1,0,0))): o=len(V); V+=[(a[0],a[1],.24),(b[0],b[1],.24),(b[0],b[1],h),(a[0],a[1],h)]; F+=[(o,o+1,o+2),(o,o+2,o+3)]; N+=[n]*4
    yaz('cam',P(V,F,N,'FFFFFF',5,.9),CIK,None,.3,aoyok=True)
vitrin()
def ip():   # yan yana iki karoyu saran halat (x -.5..1.5, merkez sol karo); fiyonk oyunda kabartma resimdir
    L=[]; d=.95/SE/2+.035
    for x0,k in ((.02,.050),(.13,.044)):   # sol karonun ustunden saga giden iki tur
        pts=[(-.51,x0-.05,.05),(-.525,x0-.05,.18),(-.46,x0-.05,.268),(.0,x0-.03,.275),(.5,x0,.282),(1.0,x0+.03,.275),(1.46,x0+.05,.268),(1.525,x0+.05,.18),(1.51,x0+.05,.05)]
        q=egri(pts,26); L.append(tup_(q,k,7,renk='C99A5B',mal=4,par=.15)); 
        for i in range(1,25): t=q[i+1]-q[i-1] if i<25 else q[i]-q[i-1]; t=t/np.linalg.norm(t); L.append(tasi(P(*[a for a in kure_((0,0,0),(k*1.12,k*.45,k*1.12),6,4)[:3]],renk='B37F42' if i%2 else 'DDB277',mal=4,par=.1),tuple(q[i]),np.column_stack([np.cross(t,(0,1,0))/max(1e-6,np.linalg.norm(np.cross(t,(0,1,0)))),t,np.cross(np.cross(t,(0,1,0))/max(1e-6,np.linalg.norm(np.cross(t,(0,1,0)))),t)])))
    yaz('ip',L,CIK,None,.3,aoyok=True)
ip()
def miknatis():   # nal miknatis, uclari +y yonunde (Unity'de ileri); boy ~1.6
    K=[(-.42,.62,0),(-.42,.10,0)]+[(-.42*np.cos(a),.05-.42*np.sin(a),0) for a in np.linspace(.12,np.pi-.12,12)]+[(.42,.10,0),(.42,.62,0)]
    L=[tup_(egri(K,30),.185,12,renk='E5332E',mal=5,par=.75)]
    for s in (1,-1): L.append(donel_([(0,0),(.17,0),(.195,.03),(.195,.27),(.17,.30),(0,.30)],(s*.42,.60,0),16,don=rot('x',-90),renk='DCE3EA',mal=6,par=.8)); L.append(donel_([(.188,0),(.205,.01),(.205,.05),(.188,.06)],(s*.42,.57,0),16,don=rot('x',-90),renk='B9242A',mal=5,par=.6))
    yaz('miknatis',L,CIK,None,.5,aoyok=False)
miknatis()
