# Oda parcalari: dolap, kapi, sepetler, diafon, supurgelik...
from mgkit import *
import sys
CIK=K+'/model'; KREM,LAC,HAR,KIR,YES,ALT='FFF3DC','2B3A67','F6B432','E8503A','2F9E8F','E9B44C'
# --- dolap: 3 x 2 gozlu, 70'ler mint gardirop. On yuz z=0'da (kameraya -y). Goz ici: 1.62 x 1.40 x 2.02
DW,DD,DH=5.46,1.55,5.02
def dolap():
    L=[]; b='FFFFFF'; k=dict(renk=b,ton=1.,mal=DUZ,par=.42); ic=dict(renk='F3DDB8',mal=AHSAP,par=.25); t=.15
    for s in (1,-1): L.append(kutu(t,DD,DH,.05,2,**k).yer(s*(DW/2-t/2),DD/2,DH/2+.22)); L.append(kutu(.03,DD-.12,DH-.1,.01,1,**ic).yer(s*(DW/2-t-.012),DD/2+.04,DH/2+.22))
    L.append(kutu(DW,.12,DH,.04,1,renk='E9CFA4',mal=AHSAP,par=.2).yer(0,DD-.05,DH/2+.22)); L.append(kutu(DW+.22,DD+.16,.20,.07,3,**k).yer(0,DD/2-.03,DH+.30)); L.append(kutu(DW+.06,DD+.04,.10,.04,2,renk=KREM,par=.4).yer(0,DD/2-.01,DH+.17)); L.append(kutu(DW,DD,.16,.04,2,**k).yer(0,DD/2,.26)); 
    L.append(kutu(DW-.2,DD-.1,.16,.03,1,**ic).yer(0,DD/2+.03,2.72)); L.append(kutu(DW-.2,.07,.19,.03,2,**k).yer(0,.02,2.72)); L.append(kutu(DW-.2,DD-.1,.03,.01,1,**ic).yer(0,DD/2+.03,.345))
    for x in (-.88,.88): L.append(kutu(.12,DD-.08,DH-.1,.03,1,**ic).yer(x,DD/2+.02,DH/2+.22)); L.append(kutu(.14,.07,DH-.1,.03,2,**k).yer(x,.02,DH/2+.22))
    for sx in (1,-1):
        for y in (.18,DD-.18): L.append(donel([(.0,0),(.07,0),(.13,.22)],14,renk='B9703A',mal=AHSAP,par=.5).yer(sx*(DW/2-.28),y,0))
    return L
def dolap_kapak():   # tek kanat (menteşe x=0, saga uzanir), yuz -y
    w,h,t=DW/2-.02,DH-.20,.12; k=dict(renk='FFFFFF',ton=1.,mal=DUZ,par=.45); L=[kutu(w,t,h,.045,2,**k).yer(w/2,0,h/2)]
    for z0,z1 in ((.28,h*.44),(h*.44+.22,h-.28)):
        zc,zh=(z0+z1)/2,z1-z0; L.append(kutu(w-.62,.03,zh-.02,.012,1,renk='E9E9E9',ton=1.,par=.35).yer(w/2,-t/2-.004,zc))
        for s in (1,-1): L.append(boru([(w/2+s*(w-.62)/2,-t/2-.015,z0),(w/2+s*(w-.62)/2,-t/2-.015,z1)],.040,6,**k)); L.append(boru([(w/2-(w-.62)/2,-t/2-.015,zc+s*zh/2),(w/2+(w-.62)/2,-t/2-.015,zc+s*zh/2)],.040,6,**k))
    L.append(kure(.115,.09,.115,14,9,renk='F6CF6E',mal=METAL,par=.75).yer(w-.17,-t/2-.10,h*.50)); L.append(donel([(.0,0),(.12,0),(.10,.04),(.04,.07)],14,renk='D9A640',mal=METAL,par=.7).don('x',90).yer(w-.17,-t/2,h*.50)); return L
# --- giris kapisi (acilir kanat ayri): cerceve + kanat
KW,KH=2.02,4.95
def kapi_kasa():
    k=dict(renk='FFF6E6',par=.4); L=[kutu(.24,.34,KH+.12,.05,2,**k).yer(s*(KW/2+.12),0,(KH+.12)/2) for s in (1,-1)]; L.append(kutu(KW+.62,.38,.28,.06,2,**k).yer(0,-.02,KH+.20)); L.append(kutu(KW+.1,.30,.05,.02,1,renk='C9B08A',mal=METAL,par=.4).yer(0,0,.02)); return L
def kapi():   # menteşe x=0 solda; yuz -y
    w,h,t=KW-.06,KH-.02,.16; k=dict(renk='FFFFFF',ton=1.,mal=AHSAP,par=.42); L=[kutu(w,t,h,.05,2,**k).yer(w/2,0,h/2)]
    for z0,z1 in ((.32,1.55),(1.85,4.62)):
        zc,zh=(z0+z1)/2,z1-z0; L.append(kutu(w-.62,.03,zh,.012,1,renk='E4E4E4',ton=1.,mal=AHSAP,par=.35).yer(w/2,-t/2-.004,zc))
        for s in (1,-1): L.append(boru([(w/2+s*(w-.62)/2,-t/2-.012,z0-.03),(w/2+s*(w-.62)/2,-t/2-.012,z1+.03)],.045,6,**k)); L.append(boru([(w/2-(w-.62)/2,-t/2-.012,zc+s*zh/2),(w/2+(w-.62)/2,-t/2-.012,zc+s*zh/2)],.045,6,**k))
    m=dict(renk='F6CF6E',mal=METAL,par=.75); L.append(kutu(.17,.05,.52,.04,2,**m).yer(w-.17,-t/2-.02,2.36)); L.append(boru([(w-.17,-t/2-.02,2.46),(w-.17,-t/2-.17,2.46),(w-.46,-t/2-.17,2.46)],.042,8,**m)); L.append(donel([(.0,.05),(.05,.05),(.085,.03),(.09,0)][::-1],16,**m).don('x',90).yer(w/2,-t/2-.02,3.62)); L.append(kure(.045,.03,.045,10,6,renk='2A3350',par=.9).yer(w/2,-t/2-.075,3.62))
    # nazarlik degil: kuru cicek celengi
    cx,cz=w/2,2.88; L.append(simit(.42,.075,26,8,renk='9C6B3F',mal=HASIR,par=.15).don('x',90).yer(cx,-t/2-.08,cz)); r=np.random.RandomState(5)
    for i in range(15): a=i*2*np.pi/15; L.append(kure(.13,.05,.065,7,5,renk=['5FB56A','3F9C62','86C96F'][i%3],mal=YAPRAK,par=.25).don('y',math.degrees(-a)+r.uniform(-30,30)).yer(cx+math.cos(a)*(.42+r.uniform(-.05,.07)),-t/2-.14,cz+math.sin(a)*(.42+r.uniform(-.05,.07))))
    for i,q in ((3.6,KIR),(4.4,'FFB44A'),(5.2,KIR),(2.9,'FF8FA8')): 
        for b in range(5): c=b*2*np.pi/5; L.append(kure(.062,.03,.062,7,4,renk=q,mal=KUMAS,par=.2).yer(cx+math.cos(i)*.42+math.cos(c)*.062,-t/2-.20,cz+math.sin(i)*.42+math.sin(c)*.062))
        L.append(kure(.04,.03,.04,7,4,renk='FFF3DC',par=.2).yer(cx+math.cos(i)*.42,-t/2-.235,cz+math.sin(i)*.42))
    return L
def paspas():
    P=np.array([(-.95,-.42),(.95,-.42),(.95,.42),(-.95,.42)]); L=[kutu(1.95,.92,.07,.03,2,renk='B9793F',mal=HASIR,par=.05).yer(0,0,.035),kutu(1.70,.70,.02,.01,1,renk='D9A05C',mal=HASIR,par=.05).yer(0,0,.072)]
    for i in range(3): L.append(kure(.10,.10,.012,14,5,renk=[KIR,'FFF3DC',YES][i],mal=TUY,par=.05).yer((i-1)*.45,0,.083))
    return L
def supurgelik(): return [kutu(12,.16,.46,.05,2,renk='FFF8EA',par=.45).yer(0,0,.23),kutu(12,.20,.10,.04,2,renk='FFF8EA',par=.45).yer(0,0,.05)]
def hol():   # kapinin ardindaki aydinlik apartman boslugu (duz levha, kapi acilinca gorunur)
    w,h=KW+.08,KH+.04; F=[(0,1,2),(0,2,3)]; n=8; L=[]; ust,al='FFE9B8','C98F5C'
    for i in range(n): z0,z1=h*i/n,h*(i+1)/n; c0,c1=kar(al,ust,(i/n)**.7),kar(al,ust,((i+1)/n)**.7); L.append(O([(-w/2,0,z0),(w/2,0,z0),(w/2,0,z1),(-w/2,0,z1)],F,np.tile((0,-1.,0),(4,1)),mal=ISIK,par=0,C=np.array([np.append(c0*.62,0),np.append(c0*.62,0),np.append(c1*.62,0),np.append(c1*.62,0)])))
    for i in range(5): L.append(kutu(w*(1-.10*i),.02,.16,.01,1,renk=kar('A9744A','E7BE86',i/5),mal=ISIK).yer(0,-.006,.10+i*.17))   # merdiven
    return L
# --- diafon: duvarda goruntulu zil
def diafon():
    L=[kutu(1.10,.20,1.62,.14,4,renk='FFF8EC',par=.55),kutu(.86,.05,.86,.09,3,renk='2A3350',par=.6).yer(0,-.10,.26)]
    for i,q in enumerate(('F0503C','F6B432','3FAE6A')): L.append(kure(.085,.05,.085,12,7,renk=q,par=.7).yer((i-1)*.27,-.10,-.38))
    for i in range(3): L.append(kutu(.46,.02,.035,.012,1,renk='D9CDB4',par=.3).yer(0,-.10,-.56-i*.07))
    return L
# --- sepetler: agiz acik, ic gorunur. En ~2.9, derin 2.1, yuk 1.55
def _kap(a,b,h,t,us,katlar,n=44,ic='E9D3AE',taban=.12,**k):   # ovalimsi acik kap; katlar [(olcek,z)]
    P=lambda o:oval(a*o,b*o,n,us); L=[]; 
    def halka(o0,z0,o1,z1,icb=False,**kk):
        A=np.column_stack([P(o0)-(np.sign(1)*0),np.full(n,z0)]); B=np.column_stack([P(o1),np.full(n,z1)]); V=np.vstack([A,B]); F=[]
        for j in range(n): q=(j+1)%n; F+=[(j,q,q+n),(j,q+n,j+n)]
        F=np.array(F); F=F[:,::-1] if icb else F; return O(V,F,puruz_normal(V,F),**kk)
    return P,halka
def sepet_hasir():   # camasir sepeti: orgu
    a,b,h=1.40,1.02,1.50; n=56; us=3.2; L=[]
    def f(U,V):
        o=.80+.20*V; g=.030*np.sin(U*n/2+np.pi*np.floor(V*9.999)); x=np.cos(U); y=np.sin(U); X=np.sign(x)*np.abs(x)**(2/us); Y=np.sign(y)*np.abs(y)**(2/us); return np.stack([X*(a*o+g),Y*(b*o+g),V*h],-1)
    k=10
    for i in range(k):
        g=lambda U,V,i=i:np.stack([(np.sign(np.cos(U))*np.abs(np.cos(U))**(2/us))*(a*(.80+.20*V/h)+.020*np.sin(U*18+np.pi*i)*np.sin(np.pi*np.clip(V*k/h-i,0,1))**.5+.050*np.sin(np.pi*np.clip(V*k/h-i,0,1))**.6),(np.sign(np.sin(U))*np.abs(np.sin(U))**(2/us))*(b*(.80+.20*V/h)+.020*np.sin(U*18+np.pi*i)*np.sin(np.pi*np.clip(V*k/h-i,0,1))**.5+.050*np.sin(np.pi*np.clip(V*k/h-i,0,1))**.6),V],-1)
        L.append(yuzey(g,n*2,5,(0,2*np.pi),(i*h/k,(i+1)*h/k),ku=True,renk='E2B77A' if i%2 else 'D6A565',mal=HASIR,par=.22))
    ic=yuzey(lambda U,V:np.stack([(np.sign(np.cos(U))*np.abs(np.cos(U))**(2/us))*(a*(.80+.20*V)-.09),(np.sign(np.sin(U))*np.abs(np.sin(U))**(2/us))*(b*(.80+.20*V)-.09),.10+V*(h-.10)],-1),n,3,(0,2*np.pi),(0,1),ku=True,ters=True,renk='FFF3DC',mal=KUMAS,par=.08); L.append(ic)
    t=oval(a*.80-.09,b*.80-.09,n,us); L.append(O(np.vstack([np.column_stack([t,np.full(n,.10)]),[0,0,.10]]),[(j,(j+1)%n,n) for j in range(n)],np.tile((0,0,1.),(n+1,1)),'E9D9B8',KUMAS,.05))
    # kumas astarin disari donen kenari (ton) ve fistosu
    m=np.linspace(0,2*np.pi,n*2,endpoint=False); X=np.sign(np.cos(m))*np.abs(np.cos(m))**(2/us); Y=np.sign(np.sin(m))*np.abs(np.sin(m))**(2/us)
    L.append(yuzey(lambda U,V:np.stack([(np.sign(np.cos(U))*np.abs(np.cos(U))**(2/us))*(a-.09+.17*np.sin(V*np.pi/2)),(np.sign(np.sin(U))*np.abs(np.sin(U))**(2/us))*(b-.09+.17*np.sin(V*np.pi/2)),h+.05-(.34+.07*np.abs(np.sin(U*11)))*V**1.7],-1),n*2,7,(0,2*np.pi),(0,1),ku=True,ters=True,renk='FFFFFF',ton=1.,mal=KUMAS,par=.12))
    for s in (1,-1): L.append(boru(egri([(s*(a-.10),-.42,h-.12),(s*(a+.12),-.38,h+.22),(s*(a+.20),0,h+.36),(s*(a+.12),.38,h+.22),(s*(a-.10),.42,h-.12)],18),.075,8,renk='B97F42',mal=HASIR,par=.3))
    return L
def kasa(tahta='FFFFFF',ton=1.,yildiz=True):   # oyuncak kasasi: boyali tahtalar
    a,b,h=1.42,1.02,1.42; L=[]; k=dict(renk=tahta,ton=ton,mal=AHSAP,par=.40)
    for i in range(3):
        z=.26+i*.46
        for s in (1,-1): L.append(kutu(2*a,.13,.41,.045,2,**k).yer(0,s*(b-.065),z)); L.append(kutu(.13,2*b-.20,.41,.045,2,**k).yer(s*(a-.065),0,z))
    for sx in (1,-1):
        for sy in (1,-1): L.append(kutu(.22,.22,h+.10,.05,2,renk=KREM,mal=AHSAP,par=.4).yer(sx*(a-.10),sy*(b-.10),(h+.1)/2))
    L.append(kutu(2*a-.2,2*b-.2,.10,.02,1,renk='C9985C',mal=AHSAP,par=.2).yer(0,0,.07))
    for s in (1,-1): L.append(kutu(2*a-.24,.04,h-.12,.01,1,renk='D9AE74',mal=AHSAP,par=.2).yer(0,s*(b-.15),h/2)); L.append(kutu(.04,2*b-.24,h-.12,.01,1,renk='D9AE74',mal=AHSAP,par=.2).yer(s*(a-.15),0,h/2))
    return L
def koli():   # karton koli, kapaklari acik
    a,b,h=1.36,.98,1.36; q='D9A566'; k=dict(renk=q,mal=KAGIT,par=.12); L=[]
    for s in (1,-1): L.append(kutu(2*a,.06,h,.02,1,**k).yer(0,s*(b-.03),h/2)); L.append(kutu(.06,2*b,h,.02,1,**k).yer(s*(a-.03),0,h/2))
    L.append(kutu(2*a,2*b,.05,.02,1,renk='B98548',mal=KAGIT,par=.1).yer(0,0,.03))
    f=kutu(2*a-.04,.62,.05,.02,1,renk='E3B274',mal=KAGIT,par=.12).yer(0,-.31,0).don('x',38).yer(0,-b+.02,h); L.append(f); f=kutu(2*a-.04,.62,.05,.02,1,renk='E3B274',mal=KAGIT,par=.12).yer(0,.31,0).don('x',-28).yer(0,b-.02,h); L.append(f)
    for s in (1,-1): L.append(kutu(.58,2*b-.08,.05,.02,1,renk='E3B274',mal=KAGIT,par=.12).yer(s*.29,0,0).don('y',s*34).yer(s*(a-.02),0,h))
    L.append(kutu(.42,.012,h-.02,.004,1,renk='FFFFFF',ton=1.,mal=DUZ,par=.5).yer(-.62,-b-.003,h/2)); return L
def legen():   # plastik camasir legeni: oluklu yan, kalin agiz, iki kulp
    a,b,h=1.38,1.00,1.34; us=2.7; n=88; se=lambda q:np.sign(q)*np.abs(q)**(2/us)
    g=lambda U,V:np.stack([se(np.cos(U))*(a*(.78+.22*V)+.028*np.cos(U*22)*np.sin(np.pi*np.clip(V*1.06,0,1))),se(np.sin(U))*(b*(.78+.22*V)+.028*np.cos(U*22)*np.sin(np.pi*np.clip(V*1.06,0,1))),V*h],-1); L=[yuzey(g,n*2,7,(0,2*np.pi),(0,1),ku=True,renk='FFFFFF',ton=1.,mal=LASTIK,par=.55)]
    L.append(yuzey(lambda U,V:np.stack([se(np.cos(U))*(a*(.78+.22*V)-.07),se(np.sin(U))*(b*(.78+.22*V)-.07),.08+V*(h-.08)],-1),n,3,(0,2*np.pi),(0,1),ku=True,ters=True,renk='FFFFFF',ton=.80,mal=LASTIK,par=.4)); t=oval(a*.78-.07,b*.78-.07,n,us); L.append(O(np.vstack([np.column_stack([t,np.full(n,.09)]),[0,0,.09]]),[(j,(j+1)%n,n) for j in range(n)],np.tile((0,0,1.),(n+1,1)),'FFFFFF',LASTIK,.3,.70))
    m=np.linspace(0,2*np.pi,n,endpoint=False); C=np.column_stack([se(np.cos(m))*(a-.01),se(np.sin(m))*(b-.01),np.full(n,h)]); L.append(boru(C,.085,8,kap=True,up=(0,0,1),renk='FFFFFF',ton=1.,mal=LASTIK,par=.6)); C2=C*np.array([.985,.985,1])-np.array([0,0,.24]); L.append(boru(C2,.030,5,kap=True,up=(0,0,1),renk='FFF6E6',mal=LASTIK,par=.5))
    for s in (1,-1): L.append(boru(egri([(s*(a-.06),-.36,h-.04),(s*(a+.20),-.32,h+.02),(s*(a+.27),0,h+.03),(s*(a+.20),.32,h+.02),(s*(a-.06),.36,h-.04)],18),.070,8,renk='FFF6E6',mal=LASTIK,par=.5))
    return L
ODA={'legen':legen,'dolap':dolap,'dolap_kapak':dolap_kapak,'kapi_kasa':kapi_kasa,'kapi':kapi,'paspas':paspas,'hol':hol,'supurgelik':supurgelik,'diafon':diafon,'sepet_hasir':sepet_hasir,'kasa':kasa,'koli':koli}
if __name__=='__main__':
    for ad in (sys.argv[1:] or ODA): yaz(ad,ODA[ad](),CIK,0,.9)
    yaz('hali',kutu(1,1,.05,.02,1).yer(0,0,.025),CIK,aoyok=True); yaz('zemin',O([(-20,-20,0),(20,-20,0),(20,20,0),(-20,20,0)],[(0,1,2),(0,2,3)],np.tile((0,0,1.),(4,1))),CIK,aoyok=True); yaz('duvar',O([(-20,0,0),(20,0,0),(20,0,14),(-20,0,14)],[(0,1,2),(0,2,3)],np.tile((0,-1.,0),(4,1))),CIK,aoyok=True)
