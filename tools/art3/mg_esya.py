# Esyalar. Her fonksiyon tek esyayi (kendi durus yonunde, z yukari) dondurur. Birim ~ ekranin onda biri; esyalar 1.1-1.9 arasi.
from mgkit import *
import sys
CIK=K+'/model'
KREM,LAC,HAR,KIR,YES,BEY,SIY,ALT='FFF3DC','2B3A67','F6B432','E8503A','2F9E8F','FFFFFF','2E2A38','E9B44C'
S2=lambda *a:rot(*a)

def yastik_(rect='yas1'):
    a=1.72; g=yastik(a,a,.78,24,.10,.44,uv=at(rect),mal=KUMAS,par=.10,ton=1.,renk='FFFFFF'); k=yastik_kenar(a,a,.10,72)
    return [g,boru(k,.042,6,kap=True,up=(0,0,1),renk='FFF3DC',mal=KUMAS,par=.10)]+[kure(.10,.10,.10,8,6,renk='FFF3DC',mal=TUY,par=.05).yer(sx*a*.505,sy*a*.505,0) for sx in (1,-1) for sy in (1,-1)]

def taban_(L,W,n=40):   # ayak tabani anahati (y: burun)
    t=np.linspace(0,2*np.pi,n,endpoint=False); y=np.sin(t)*L/2; w=W/2*(1+.16*np.sin(t)-.10*np.cos(2*t)); x=np.cos(t)*w+.05*W*np.sin(t)**2*np.sign(np.sin(t)); return np.column_stack([x,y])
def terlik():
    L,W=1.74,.80; tb=taban_(L,W); al=levha(tb,.17,.06,3,renk='F2E2C4',mal=LASTIK,par=.25); ic=levha(tb*.88,.08,.035,2,renk='FFF3DC',mal=TUY,par=.05).yer(0,0,.13)
    def ust(U,V):   # U: yandan yana 0..pi, V: 0 arka agiz .. 1 burun ucu
        y=-.06*L+V*.545*L; w=W*.5*(1+.13*y/(L/2))*np.clip(1-(np.abs(y)/(L*.505))**2.6,0,1)**.5*1.05; h=.47*np.clip(1-V**2.6,0,1)**.55*(1-.10*V); return np.stack([np.cos(U)*w+.02*np.sin(np.pi*V),y,.09+np.sin(U)**.75*h],-1)
    u=yuzey(ust,22,14,(0,np.pi),(0,1),ters=True,renk='FFFFFF',mal=TUY,par=.08,ton=1.); ick=yuzey(lambda U,V:ust(U,V*.6)*np.array([.93,1,.93])+np.array([0,.004,.004]),18,6,(0,np.pi),(0,1),renk='FFF3DC',mal=TUY,par=.05); a=np.linspace(0,np.pi,22); k=boru(ust(a,a*0),.060,7,renk='FFF3DC',mal=TUY,par=.05); p=[kure(.17,.17,.15,12,8,renk='FFF3DC',mal=TUY,par=.05).yer(0,.12,.58)]; r=np.random.RandomState(2)
    for i in range(12): d=r.normal(size=3); d[2]=abs(d[2])*.9; d/=np.linalg.norm(d); p.append(kure(.080,nu=7,nv=5,renk='FFF3DC',mal=TUY,par=.05).yer(d[0]*.15,.12+d[1]*.15,.58+d[2]*.12))
    return [al,ic,u,ick,k]+p

def anne_terligi():   # guclendirici: topuklu, capraz bantli kirmizi ev terligi
    L,W=1.80,.80; tb=taban_(L,W); al=levha(tb,.16,.06,3,renk='C9322A',mal=LASTIK,par=.45); ic=levha(tb*.90,.06,.025,2,renk='FFD9A8',mal=KUMAS,par=.15).yer(0,0,.135); tp=levha(taban_(.62,.60),.24,.05,2,renk='A8241F',mal=LASTIK,par=.4).yer(0,-.52,-.20)
    def bant(yon):
        def f(U,V): y=.30+(V-.5)*.36+yon*np.cos(U)*.20; w=W*.5*1.06; return np.stack([np.cos(U)*w,y,.10+np.sin(U)**.72*.40+.0*V],-1)
        return [yuzey(f,20,6,(0,np.pi),(0,1),ters=True,renk='FFFFFF',ton=1.,mal=LASTIK,par=.55),yuzey(lambda U,V:f(U,V)*np.array([.95,1,.95]),20,3,(0,np.pi),(0,1),renk='B02A22',mal=LASTIK,par=.3),boru(f(np.linspace(0,np.pi,20),np.zeros(20)),.030,6,renk='FFF3DC',par=.4),boru(f(np.linspace(0,np.pi,20),np.ones(20)),.030,6,renk='FFF3DC',par=.4)]
    L2=[al,ic,tp]+bant(1)+[x.yer(0,0,.03) for x in bant(-1)]
    for i in range(5): a=i*2*np.pi/5; L2.append(kure(.085,.085,.04,9,6,renk='FFF3DC',mal=KUMAS,par=.2).yer(math.cos(a)*.085,.30+math.sin(a)*.085,.555))
    L2.append(kure(.055,.055,.045,8,5,renk='F6B432',par=.5).yer(0,.30,.585)); return L2
def supurge():   # guclendirici: yatik elektrikli supurge
    L=[kure(.62,.86,.46,26,13,us=.80,renk='FFFFFF',ton=1.,par=.72).yer(0,0,.52),boru([(-.63,-.10,.44),(-.63,.55,.44)],.05,6,renk='2E2A38')]; L.append(simit(.60,.055,30,7,renk='F2EFE6',par=.6).olc(1,1.38,1).yer(0,0,.46))
    for s in (1,-1): L.append(donel([(.0,-.07),(.27,-.07),(.30,-.03),(.30,.03),(.27,.07),(.0,.07)],20,renk='34323E',mal=LASTIK,par=.3).don('y',90).yer(s*.60,.42,.30)); L.append(donel([(.0,.085),(.14,.085),(.15,.0)][::-1],16,renk='F6B432',par=.6).don('y',90 if s>0 else -90).yer(s*.60,.42,.30))
    L.append(boru(egri([(0,.45,.90),(0,.25,1.16),(0,-.10,1.16),(0,-.30,.94)],14),.065,8,renk='34323E',mal=LASTIK,par=.35)); L.append(kure(.16,.16,.06,14,6,renk='F6B432',par=.6).yer(0,.62,.80)); H=egri([(0,-.80,.55),(.10,-1.15,.72),(.55,-1.35,.98),(1.05,-1.15,.92),(1.28,-.70,.60)],60); r=.105+.016*np.sin(np.arange(60)*2.1); L.append(boru(H,r,9,renk='4A4D63',mal=LASTIK,par=.35))
    L.append(boru([(1.28,-.72,.62),(1.36,-.10,.30),(1.42,.52,.16)],[.085,.075,.075],8,renk='F2EFE6',mal=METAL,par=.7)); L.append(kutu(.78,.30,.18,.07,3,renk='FFFFFF',ton=1.,par=.6).yer(1.44,.64,.11)); return L
def hali_uc():   # guclendirici: kosesi kalkmis hali, altindan tasan esyalar
    n=26
    def f(U,V):
        x=(U-.5)*1.9; y=(V-.5)*1.6; d=np.clip((x*.72-y*.70)-.42,0,None); k=d/.55; a=np.minimum(k*1.5,2.6); R=.42; q=.42; nx,ny=.72,-.70; s=(x*nx+y*ny); s2=np.where(s>q,q+R*np.sin(np.minimum((s-q)/R,3.0)),s); z=np.where(s>q,R*(1-np.cos(np.minimum((s-q)/R,3.0))),0); tx=x-(s-s2)*nx; ty=y-(s-s2)*ny; return np.stack([tx,ty,z+.05],-1)
    R=at('hali_kose'); ust=yuzey(f,n,n,(0,1),(0,1),renk='FFFFFF',mal=KUMAS+DOKU,par=.08); g=np.linspace(0,1,n); A,B=np.meshgrid(g,g,indexing='ij'); ust.U=np.column_stack([R[0]+A.ravel()*(R[2]-R[0]),R[3]-B.ravel()*(R[3]-R[1])]); alt=yuzey(lambda U,V:f(U,V)-np.array([0,0,.03]),n,n,(0,1),(0,1),ters=True,renk='E3C48E',mal=KUMAS,par=.05); L=[ust,alt]
    for i in range(15): t=(i+.5)/15; 
    L+=[birles(corap()).olc(.62).ton(0.).boya(lambda V,N:np.where(np.ones((len(V),1))>0,1,1)*np.array(rgb('3C7DD9'))).don('z',-60).yer(.72,-.62,.14),kure(.20,renk='F6B432',nu=14,nv=9,par=.6).yer(.42,-.74,.20)]; return L
def altin():   # para: kurdeleli ceyrek altin (yuzu -y)
    r=.72; L=[]; g=[donel([(.0,-.10),(r-.05,-.10),(r,-.06),(r,.06),(r-.05,.10),(r-.13,.10),(r-.16,.065),(.0,.065)],44,renk='F6BE3B',mal=METAL,par=.72)]
    for i in range(36): a=i*2*np.pi/36; g.append(kutu(.035,.05,.13,.012,1,renk='E2A32A',mal=METAL,par=.6).yer(r,0,0).don('z',math.degrees(a)))
    P=[((.36 if i%2==0 else .165)*math.sin(i*math.pi/5),(.36 if i%2==0 else .165)*math.cos(i*math.pi/5)) for i in range(10)]; g.append(levha(P,.06,.025,2,renk='FFE08A',mal=METAL,par=.75).yer(0,-.02,.06)); g.append(simit(.50,.018,34,6,renk='FFE08A',mal=METAL,par=.7).yer(0,0,.070)); g=birles(g).don('x',90); L.append(g)
    kr='E8412F'
    for s in (1,-1): L.append(kure(.27,.085,.155,14,9,renk=kr,mal=KUMAS,par=.35).don('y',-s*20).yer(s*.25,-.04,.86)); L.append(levha([(-.10,0),(.10,0),(.13,-.46),(0,-.36),(-.13,-.46)],.05,.02,1,renk=koyu(kr,.88),mal=KUMAS,par=.3).don('x',90).don('y',-s*22).yer(s*.10,-.02,.80))
    L.append(kure(.105,.10,.105,12,8,renk=koyu(kr,.92),mal=KUMAS,par=.35).yer(0,-.07,.84)); return L
def valiz():
    L=[kutu(1.90,.62,1.30,.13,3,renk='B9703A',mal=KAGIT,par=.35)]
    for x in (-.55,.55): L.append(kutu(.20,.65,1.33,.05,2,renk='7A4524',mal=KAGIT,par=.4).yer(x,0,0)); L.append(kutu(.12,.05,.16,.03,1,renk='F6CF6E',mal=METAL,par=.7).yer(x,-.33,.34))
    L.append(boru(egri([(-.24,0,.64),(-.20,0,.84),(.20,0,.84),(.24,0,.64)],14),.05,7,renk='7A4524',par=.4))
    for sx in (1,-1):
        for sz in (1,-1): L.append(kure(.15,.30,.15,8,6,us=.8,renk='F0CF9A',mal=KAGIT,par=.3).yer(sx*.86,0,sz*.56))
    return L
def kumanda():
    g=kutu(.54,1.62,.25,.10,3,renk='34384F',mal=DUZ,par=.55); ust=.125; L=[g,kutu(.44,1.50,.03,.015,1,renk='454B66',par=.45).yer(0,0,ust)]; b=lambda x,y,r,q,h=.05,ry=None: L.append(kure(r,ry or r,h,10,6,renk=q,par=.62).yer(x,y,ust+.012))
    b(-.12,.62,.066,'F0503C'); b(.12,.62,.050,'9AA3C4'); L.append(donel([(.0,.045),(.10,.045),(.17,.03),(.175,.0)][::-1],20,renk='E9EDF7',par=.6).yer(0,.33,ust)); L.append(kure(.066,.066,.045,10,6,renk='F6B432',par=.6).yer(0,.33,ust+.04))
    for j in range(4):
        for i in range(3): L.append(kutu(.095,.075,.05,.02,1,renk=['E9EDF7','E9EDF7','E9EDF7','8FD3C6'][j] if not (j==3 and i==1) else 'F6B432',par=.5).yer((i-1)*.135,.03-j*.125,ust+.015))
    for i,q in enumerate(('F0503C','3FAE6A','F6B432','4C8DE0')): L.append(kutu(.075,.05,.045,.018,1,renk=q,par=.6).yer(-.153+i*.102,-.54,ust+.012))
    return L

def kitap(i=1):
    w,h,t=1.16,1.56,.36; R=at(f'kitap{i}'); s=.045; ust=etiket(kutu(w,h,s,.02,1,renk='FFFFFF',ton=1.,mal=KAGIT,par=.42).yer(0,0,0),4,R,mal=KAGIT); ust.yer(0,0,t/2-s/2); al=etiket(kutu(w,h,s,.02,1,renk='FFFFFF',ton=1.,mal=KAGIT,par=.42),5,R,mal=KAGIT).yer(0,0,-t/2+s/2)
    sirt=boru([(-w/2+.05,-h/2+.005,0),(-w/2+.05,h/2-.005,0)],t/2,12,yas=.42,up=(1,0,0),renk='F0F0F0',ton=1.,mal=KAGIT,par=.40); syf=kutu(w-.13,h-.10,t-2*s-.005,.015,1,renk='FFF6E2',mal=KAGIT,par=.10).yer(.025,0,0); L=[ust,al,sirt,syf]
    for k in range(4): z=(k-1.5)*(t-2*s)/4.6; L.append(kutu(w-.115,h-.085,.010,.004,1,renk='E3D3B0',mal=KAGIT,par=.05).yer(.025,0,z))
    for y in (.52,-.52): L.append(boru([(-w/2+.05,y-.03,0),(-w/2+.05,y+.03,0)],t/2+.008,12,yas=.44,up=(1,0,0),renk=ALT,mal=METAL,par=.55))
    L.append(kutu(.10,.34,.012,.004,1,renk=KIR,mal=KUMAS,par=.2).yer(.28,-h/2-.08,-.02)); return L

def kup_kure(r,rect,n=9,mal=YUN,ton=1.,par=.12,don=True):   # kure = 6 yama; her yamada ayni doku, yonu degisir
    L=[]; a=np.tan(np.linspace(-np.pi/4,np.pi/4,n)); A,B=np.meshgrid(a,a,indexing='ij'); R=at(rect)
    for ax in range(3):
        for s in (1,-1):
            g=np.zeros((n,n,3)); g[...,(ax+1)%3]=A; g[...,(ax+2)%3]=B; g[...,ax]=s; d=g/np.linalg.norm(g,axis=-1,keepdims=True); u=np.linspace(0,1,n); U0,V0=np.meshgrid(u,u,indexing='ij'); 
            if (ax+(s>0))%2 and don: U0,V0=V0,U0
            L.append(O((d*r).reshape(-1,3),_iz(n,s<0),d.reshape(-1,3),'FFFFFF',mal+DOKU,par,ton,U=np.stack([R[0]+U0*(R[2]-R[0]),R[1]+V0*(R[3]-R[1])],-1).reshape(-1,2)))
    return L
from mgkit import _izgara
_iz=lambda n,t:_izgara(n,n,ters=t)
def yumak():
    L=kup_kure(.66,'yun'); L=[x.don('x',35).don('y',45) for x in L]
    # uzerinden gecen birkac serbest ip ve kuyruk
    for ax,d,r in (('x',28,.675),('y',62,.672),('x',-50,.678)): L.append(simit(r,.040,34,6,renk='FFFFFF',mal=YUN,ton=1.,par=.1).don(ax,d).don('z',d*2))
    L.append(boru(egri([(.45,-.35,-.42),(.75,-.55,-.60),(1.02,-.30,-.62),(.92,.02,-.60),(1.18,.22,-.62)],22),.045,6,renk='FFFFFF',mal=YUN,ton=1.,par=.1))
    for s,q in ((1,'F6B432'),(-1,'F6B432')): L.append(boru([(-.95*s,-.55,.62),(.55*s,.42,.05)],[.034,.040],7,renk='E9C48A',mal=AHSAP,par=.5)); L.append(kure(.085,nu=10,nv=7,renk=KIR,par=.6).yer(-.97*s,-.565,.63))
    return L

def corap():
    y=egri([(-.30,.92,0),(-.30,.55,0),(-.30,.12,0),(-.22,-.24,0),(.06,-.46,0),(.42,-.50,0),(.72,-.50,0)],46); r=np.interp(np.linspace(0,1,46),[0,.02,.05,.12,.15,.35,.55,.68,.86,.92,.96,.985,1],[.285,.305,.31,.31,.28,.275,.315,.315,.300,.262,.205,.140,.06]); q=[]; W=('FFFFFF',1.); K1=(KREM,0.)
    for a,b,c in ((0,.14,K1),(.14,.21,W),(.21,.26,K1),(.26,.33,W),(.33,.38,K1),(.38,.52,W),(.52,.68,K1),(.68,.84,W),(.84,1,K1)): q.append((a,b,c[0],c[1]))
    g=boru(y,r,18,yas=.64,up=(0,0,1),bant=q,mal=YUN,par=.08,kapak=False); ag=donel([(.292,.0),(.262,.012),(.245,-.03),(.235,-.12),(.0,-.13)][::-1],18,renk='B9A88E',mal=YUN,par=.05).olc(1,.64,1).don('x',-90).yer(-.30,.918,0)
    cz=[]
    for a in np.linspace(0,2*np.pi,20,endpoint=False): cz.append(boru([(-.30+math.cos(a)*.308,.90,math.sin(a)*.197),(-.30+math.cos(a)*.313,.80,math.sin(a)*.200),(-.30+math.cos(a)*.308,.71,math.sin(a)*.197)],.022,4,kapak=False,renk=KREM,mal=YUN,par=.08))
    return [g,ag]+cz

def araba():
    # yan kesit (y: boy, z: yukseklik), x: en
    alt=[(-.86,.14),(-.88,.30),(-.82,.42),(-.52,.47),(-.44,.49),(.38,.49),(.52,.47),(.80,.42),(.88,.32),(.86,.14)]; ust=[(-.50,.46),(-.36,.78),(-.26,.84),(.16,.84),(.26,.79),(.42,.46)]
    def yan(P,w,r,**k): x=levha(P,w,r,3,**k); return x.don(np.array([[0,0,1],[1,0,0],[0,1,0]],float)).yer(-w/2,0,0)
    L=[yan(alt,.84,.10,renk='FFFFFF',ton=1.,par=.72),yan(ust,.70,.09,renk='FFFFFF',ton=1.,par=.72)]
    cam='BFE6F2'; L+=[yan([(-.36,.51),(-.27,.76),(-.07,.76),(-.07,.51)],.715,.01,renk=cam,mal=SERAMIK,par=.9),yan([(-.01,.51),(-.01,.76),(.17,.76),(.28,.51)],.715,.01,renk=cam,mal=SERAMIK,par=.9)]
    for y0,z0,y1,z1 in ((-.485,.505,-.365,.765),(.415,.505,.265,.77)):
        n=np.array([0,z1-z0,-(y1-y0)]); n=n*(1 if n[1]*y0>0 else -1); n/=np.linalg.norm(n); P=np.array([(-.27,y0,z0),(.27,y0,z0),(.24,y1,z1),(-.24,y1,z1)])+n*.012; F=[(0,1,2),(0,2,3)]; c=np.cross(P[1]-P[0],P[2]-P[0]); F=F if c@n>0 else [t[::-1] for t in F]; L.append(O(P,F,np.tile(n,(4,1)),cam,SERAMIK,.9))
    for sx in (1,-1):
        for y in (-.50,.50): t=donel([(.0,-.11),(.17,-.11),(.215,-.075),(.215,.075),(.17,.11),(.0,.11)],20,renk='34323E',mal=LASTIK,par=.25); j=donel([(.0,.0),(.125,.0),(.115,.022),(.03,.034),(0,.036)][::-1],16,renk='F2EFE6',mal=METAL,par=.6); j2=j.kopya().yer(0,0,.10) if sx>0 else j.kopya().don('x',180).yer(0,0,-.10); L.append(birles([t,j2]).don('y',90).yer(sx*.40,y,.215))
        L.append(kure(.075,.04,.075,12,8,renk='FFF1B8',mal=ISIK,par=.7).yer(sx*.27,-.875,.33)); L.append(simit(.082,.016,16,6,renk='F2EFE6',mal=METAL,par=.7).don('x',90).yer(sx*.27,-.868,.33)); L.append(kure(.05,.03,.045,10,6,renk='E8412F',par=.7).yer(sx*.28,.875,.33))
    for y in (-.90,.90): L.append(boru([(-.40,y*.97,.19),(-.30,y,.18),(.30,y,.18),(.40,y*.97,.19)],.042,8,renk='F2EFE6',mal=METAL,par=.7))
    for i in range(4): L.append(kutu(.022,.02,.10,.008,1,renk='F2EFE6',mal=METAL,par=.6).yer(-.105+i*.07,-.885,.32))
    return L

def ayicik():
    H=(0,0,.62); f=lambda p: bir(bir(bir(bir(bir(bir(bir(elips(p,(0,0,.02),(.40,.35,.42)),elips(p,H,(.41,.36,.36)),.06),elips(p,(-.31,.02,.93),(.145,.09,.145)),.04),elips(p,(.31,.02,.93),(.145,.09,.145)),.04),koni(p,(-.33,-.08,.20),(-.58,-.26,-.06),.13,.135),.05),koni(p,(.33,-.08,.20),(.58,-.26,-.06),.13,.135),.05),koni(p,(-.24,-.16,-.24),(-.36,-.62,-.26),.17,.17),.05),koni(p,(.24,-.16,-.24),(.36,-.62,-.26),.17,.17),.05)
    f2=lambda p: bir(f(p),elips(p,(0,-.31,.54),(.19,.14,.145)),.03)
    def boya(V,N):
        A=np.array(rgb('FFFFFF')); C=np.tile(np.append(A,1.),(len(V),1)); kr=np.append(rgb('FBE3BE'),0.); m=np.linalg.norm((V-np.array((0,-.36,.53)))/np.array((.205,.16,.15)),axis=1)<1.05; C[m]=kr
        for s in (1,-1): m=(np.linalg.norm((V-np.array((s*.31,-.06,.93)))/np.array((.088,.10,.088)),axis=1)<1)|(np.linalg.norm((V-np.array((s*.37,-.80,-.25)))/np.array((.118,.09,.118)),axis=1)<1); C[m]=kr
        m=np.linalg.norm((V-np.array((0,-.36,.02)))/np.array((.25,.16,.27)),axis=1)<1; C[m]=kr; return C
    g=govde(f2,(-.85,-.95,-.55),(.85,.5,1.2),.034,hedef=4200,mal=TUY,par=.06).boya(boya); L=[g]
    for s in (1,-1): L.append(kure(.050,.036,.056,10,7,renk='2A2027',par=.9).yer(s*.150,-.336,.715)); L.append(kure(.014,nu=6,nv=4,renk='FFFFFF',mal=ISIK).yer(s*.150+.018,-.372,.738)); L.append(kure(.055,.02,.034,8,5,renk='F59A86',par=.1).yer(s*.255,-.285,.60))
    L.append(kure(.068,.045,.050,10,7,renk='3A2A2E',par=.8).yer(0,-.445,.595)); L.append(boru(egri([(-.07,-.432,.505),(-.035,-.448,.480),(0,-.448,.505),(.035,-.448,.480),(.07,-.432,.505)],14),.012,5,renk='3A2A2E',par=.4))
    for s in (1,-1): L.append(kure(.13,.055,.085,10,7,renk=KIR,mal=KUMAS,par=.2).don('y',s*18).yer(s*.135,-.345,.285))
    L.append(kure(.058,.05,.058,8,6,renk='C93A28',mal=KUMAS,par=.2).yer(0,-.375,.285)); return L

def top():
    r=.68; L=[kure(r,nu=32,nv=17,dilim=[(BEY,0.),('FFFFFF',1.)]*4,par=.72)]
    for s in (1,-1): L.append(donel([(.0,.035),(.13,.022),(.155,-.012)][::-1],18,renk='FFFFFF' if s>0 else 'FFFFFF',ton=1.,par=.7).yer(0,0,r-.005).don('x',0 if s>0 else 180))
    return L

def calar_saat():
    L=[]; g=donel([(.0,-.23),(.44,-.23),(.535,-.17),(.56,-.05),(.56,.12),(.52,.20),(.47,.215)],34,renk='FFFFFF',ton=1.,par=.68); yz=O(*_disk(.475,30),renk='FFFFFF',mal=KAGIT+DOKU,par=.5,U=_diskuv(.475,30,at('saat'))).yer(0,0,.198); cr=simit(.495,.045,34,8,renk='F4E3B8',mal=METAL,par=.75).yer(0,0,.205); L+= [birles([g,yz,cr]).don('x',90)]
    for s in (1,-1): c=yarim(.24,.24,.19,18,7,renk='F6CF6E',mal=METAL,par=.78); c=birles([c,kure(.045,nu=8,nv=6,renk='F6CF6E',mal=METAL,par=.7).yer(0,0,.205),boru([(0,0,-.16),(0,0,.02)],.035,7,renk='D9A640',mal=METAL,par=.6)]); L.append(c.yer(0,0,.60).don('y',s*36)); L.append(boru([(s*.30,0,-.42),(s*.42,0,-.66)],[.055,.042],8,renk='F6CF6E',mal=METAL,par=.7)); L.append(kure(.068,nu=9,nv=7,renk='F6CF6E',mal=METAL,par=.7).yer(s*.43,0,-.67))
    L.append(boru([(0,0,.50),(0,0,.74)],.028,7,renk='D9A640',mal=METAL,par=.6)); L.append(kure(.072,.072,.05,10,7,renk='D9A640',mal=METAL,par=.7).yer(0,0,.755)); L.append(boru(egri([(-.24,0,.80),(-.16,0,.97),(0,0,1.03),(.16,0,.97),(.24,0,.80)],16),.034,7,renk='F6CF6E',mal=METAL,par=.7)); return L
def _disk(r,n): a=2*np.pi*np.arange(n)/n; V=np.vstack([np.column_stack([np.cos(a)*r,np.sin(a)*r,a*0]),[0,0,0]]); return V,[(j,(j+1)%n,n) for j in range(n)],np.tile((0,0,1.),(n+1,1))
def _diskuv(r,n,R): a=2*np.pi*np.arange(n)/n; q=np.vstack([np.column_stack([np.cos(a),np.sin(a)]),[0,0]])*.985; return np.column_stack([R[0]+(q[:,0]*.5+.5)*(R[2]-R[0]),R[3]-(q[:,1]*.5+.5)*(R[3]-R[1])])

def cerceve():
    w,h=1.22,1.48; b=.17; L=[]; q='C9853F'
    for s in (1,-1): L.append(kutu(b,h,.13,.045,2,renk='FFFFFF',ton=1.,mal=AHSAP,par=.5).yer(s*(w-b)/2,0,0)); L.append(kutu(w,b,.135,.045,2,renk='FFFFFF',ton=1.,mal=AHSAP,par=.5).yer(0,s*(h-b)/2,0))
    ic=kutu(w-2*b+.06,h-2*b+.06,.04,.01,1,renk='FFF6E2',par=.3); L.append(ic); x=etiket(kutu(w-2*b-.10,h-2*b-.10,.02,.005,1,par=.55),4,at('foto')).yer(0,0,.022); L.append(x); g=.017
    for s in (1,-1): L.append(boru([(s*(w/2-b),-h/2+b,.05),(s*(w/2-b),h/2-b,.05)],g*1.4,6,renk='F6CF6E',mal=METAL,par=.7)); L.append(boru([(-w/2+b,s*(h/2-b),.05),(w/2-b,s*(h/2-b),.05)],g*1.4,6,renk='F6CF6E',mal=METAL,par=.7))
    for sx in (1,-1):
        for sy in (1,-1): L.append(kure(.07,.07,.05,10,6,renk='F6CF6E',mal=METAL,par=.7).yer(sx*(w-b)/2,sy*(h-b)/2,.055))
    L.append(kutu(.30,.95,.04,.015,1,renk='8A5A34',mal=AHSAP,par=.3).yer(0,-.10,-.075)); return L

def saksi():
    L=[donel([(.0,0),(.34,0),(.36,.03),(.47,.50),(.47,.52)],26,renk='FFFFFF',ton=1.,mal=SERAMIK,par=.55),donel([(.47,.47),(.54,.48),(.555,.52),(.555,.64),(.53,.67),(.46,.67),(.44,.58),(.0,.57)],26,renk='FFFFFF',ton=1.,mal=SERAMIK,par=.55),donel([(.445,.585),(.30,.61),(.0,.625)],22,renk='6B4630',mal=YAPRAK,par=.05)]
    for i in range(7): a=i*2*np.pi/7; L.append(kure(.052,.052,.052,8,6,renk=KREM,par=.5).olc(1,.45,1).don('x',-15).yer(0,-.435,.28).don('z',i*360/7))
    f=lambda A,B:np.stack([(.40*np.sin(B)**.85*(1+.075*np.cos(10*A)))*np.cos(A),(.40*np.sin(B)**.85*(1+.075*np.cos(10*A)))*np.sin(A),.47*np.cos(B)],-1)
    L.append(yuzey(f,60,10,(0,2*np.pi),(1e-3,np.pi*.86),ku=True,ters=True,renk='4DB06A',mal=YAPRAK,par=.30).yer(0,0,.98)); 
    for i in range(10):
        for j in range(5): a=i*2*np.pi/10; B=.45+j*.42; q=.40*math.sin(B)**.85*1.085; L.append(kure(.017,.017,.017,5,4,renk='FFF6DC',par=.3).yer(q*math.cos(a),q*math.sin(a),.98+.47*math.cos(B)))
    for i in range(7): a=i*2*np.pi/7; L.append(kure(.115,.070,.035,9,6,renk='FF7FA3',mal=KUMAS,par=.3).don('y',-28).yer(.10,0,0).don('z',math.degrees(a)).yer(.05,-.03,1.475))
    L.append(kure(.062,.062,.045,9,6,renk='FFD34E',par=.4).yer(.05,-.03,1.50)); return L

def fincan():
    L=[donel([(.0,0),(.40,0),(.46,.02),(.60,.09),(.735,.13),(.75,.155),(.72,.165,'FFFFFF',None,None,1.),(.56,.125),(.52,.115),(.36,.075),(.0,.07)],34,renk='FFFFFF',mal=SERAMIK,par=.85)]
    p=[(.20,.08),(.25,.10,'FFFFFF',None,None,1.),(.38,.20,'FFFFFF',None,None,1.),(.45,.34,'FFFFFF',None,None,1.),(.480,.52,'FFFFFF'),(.485,.60,'F6CF6E',METAL,.7),(.490,.63,'FFFFFF'),(.455,.63,'FFFFFF'),(.44,.55,'FFFFFF'),(.42,.53)]
    L.append(donel(p,32,mal=SERAMIK,par=.85)); L.append(donel([(.42,.545),(.0,.548)],28,renk='5A331E',par=.6)); L.append(donel([(.41,.549),(.33,.552)],28,renk='B07A48',par=.4)); L.append(boru(egri([(.42,0,.54),(.60,0,.55),(.68,0,.40),(.58,0,.25),(.38,0,.22)],16),.045,8,renk='FFFFFF',mal=SERAMIK,par=.85))
    for i in range(8): L.append(birles([kure(.030,.014,.030,7,4,renk=KREM,mal=SERAMIK,par=.8).yer(math.cos(b)*.042,-.445,.33+math.sin(b)*.042) for b in np.arange(5)*2*np.pi/5]+[kure(.022,.016,.022,6,4,renk=HAR,mal=SERAMIK,par=.8).yer(0,-.452,.33)]).don('x',-14).don('z',i*45+12))
    return L

def kurabiye():
    r=.82; L=[donel([(.0,.0),(r-.03,.0),(r,.03),(r,.46)],38,uvb={2:at('kur_yan')},renk='FFFFFF',mal=DUZ,par=.62),donel([(r+.015,.40),(r+.03,.42),(r+.03,.55),(r,.585)],38,renk='F2C35A',mal=METAL,par=.7)]; n=38; L.append(O(*_disk(r,n),renk='FFFFFF',mal=DOKU,par=.62,U=_diskuv(r,n,at('kur_kapak'))).yer(0,0,.585)); return L

def semsiye():
    n=8; def_=[]; L=[]
    f=lambda U,V: np.stack([(.05+.21*np.sin(np.pi*np.clip(V,0,1)**.8)**.9*(1+.20*np.abs(np.cos(n*U/2))))*np.cos(U+V*1.1),(.05+.21*np.sin(np.pi*np.clip(V,0,1)**.8)**.9*(1+.20*np.abs(np.cos(n*U/2))))*np.sin(U+V*1.1),-.75+V*1.42],-1)
    for i in range(n): L.append(yuzey(f,6,14,(2*np.pi*i/n,2*np.pi*(i+1)/n),(0,1),renk='FFFFFF' if i%2 else KREM,ton=1. if i%2 else 0.,mal=KUMAS,par=.30))
    L.append(simit(.215,.038,20,6,renk=KREM,mal=KUMAS,par=.2).yer(0,0,-.18)); L.append(boru([(0,0,-.98),(0,0,-.70)],[.022,.05],7,renk='F2EFE6',mal=METAL,par=.7)); L.append(boru([(0,0,.60),(0,0,.88)],.045,8,renk='F2EFE6',mal=METAL,par=.7))
    L.append(boru(egri([(0,0,.84),(0,0,1.10),(.10,0,1.24),(.26,0,1.24),(.34,0,1.10),(.32,0,1.00)],18),.075,9,renk='B9703A',mal=AHSAP,par=.55)); return birles(L).don('x',90)

ESYA={'yastik1':lambda:yastik_('yas1'),'yastik2':lambda:yastik_('yas2'),'yastik3':lambda:yastik_('yas3'),'terlik':terlik,'kumanda':kumanda,'kitap1':lambda:kitap(1),'kitap2':lambda:kitap(2),'kitap3':lambda:kitap(3),'kitap4':lambda:kitap(4),'yumak':yumak,'corap':corap,'araba':araba,'ayicik':ayicik,'top':top,'saat':calar_saat,'cerceve':cerceve,'saksi':saksi,'fincan':fincan,'kurabiye':kurabiye,'semsiye':semsiye,'anne_terligi':anne_terligi,'supurge':supurge,'hali_uc':hali_uc,'valiz':valiz,'altin':altin}
if __name__=='__main__':
    for ad in (sys.argv[1:] or ESYA): yaz(ad,ESYA[ad](),CIK,None,.55,orta=True)
