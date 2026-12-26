# Esyalar, dorduncu takim: banyo ve balkon tamamlayicilari
from mg_esya3 import *
def kurutma():   # sac kurutma makinesi (agzi -x)
    L=[donel([(.0,-.52),(.20,-.52),(.36,-.44),(.42,-.24),(.42,.02),(.34,.26),(.26,.56),(.285,.62),(.285,.86),(.25,.87),(.24,.62),(.0,.60)],32,renk='FFFFFF',ton=1.,par=.75).don('y',-90),donel([(.29,.60),(.30,.61),(.30,.67),(.29,.68)],30,renk='FFF3DC',par=.6).don('y',-90),donel([(.422,-.10),(.434,-.09),(.434,-.02),(.422,-.01)],32,renk='FFF3DC',par=.6).don('y',-90)]
    for i in range(4): L.append(simit(.07+i*.075,.016,24,5,renk='34323E',mal=METAL).don('y',90).yer(.505-.012*i*i,0,0))
    L.append(kutu(.28,.25,.86,.11,3,ust=(1.10,1.05),renk='FFFFFF',ton=.85,par=.6).don('y',10).yer(.10,0,-.66)); L.append(kutu(.10,.05,.20,.02,1,renk=HAR,par=.6).don('y',10).yer(-.045,-.0,-.46)); L.append(boru(egri([(.17,0,-1.05),(.24,.02,-1.22),(.10,.06,-1.34),(.26,.10,-1.42)],14),.040,7,renk='34323E',mal=LASTIK))
    for s in (1,-1): L.append(donel([(.0,0),(.11,0),(.10,.025),(.0,.03)],18,renk='FFF3DC',par=.6).don('x',90 if s<0 else -90).yer(.08,s*.415,0))
    return birles(L).yer(0,0,1.0)
def tarak():   # sac fircasi
    L=[kure(.38,.56,.13,26,9,us=.9,renk='FFFFFF',ton=1.,par=.7).yer(0,.42,.0),boru([(0,-.02,0),(0,-.35,0),(0,-.80,0),(0,-.98,0)],[.13,.095,.125,.085],10,yas=.72,up=(0,0,1),renk='FFFFFF',ton=1.,par=.7),kure(.30,.46,.075,22,7,us=.9,renk='FFD9C4',mal=LASTIK,par=.3).yer(0,.42,.095)]
    for i in range(-2,3):
        for j in range(-4,5):
            x,y=i*.105,j*.098
            if (x/.27)**2+(y/.43)**2<1: L.append(boru([(x,.42+y,.13),(x*1.06,.42+y*1.04,.31)],.013,4,kapak=False,renk='34323E',par=.4)); L.append(kure(.030,nu=6,nv=4,renk='FFF3DC',par=.6).yer(x*1.06,.42+y*1.04,.315))
    L.append(simit(.055,.020,12,5,renk='FFF3DC',par=.6).yer(0,-1.02,0)); return L
def sunger():
    g=kutu(1.16,.78,.34,.09,3,renk='FFD84A',mal=TUY,par=.05).yer(0,0,.27); y=kutu(1.17,.79,.14,.05,2,renk='FFFFFF',ton=1.,mal=TUY,par=.05).yer(0,0,.07); L=[g,y]; r=np.random.RandomState(8)
    for i in range(26):
        k=r.randint(3); a,b=r.uniform(-.48,.48),r.uniform(-.29,.29); q=r.uniform(.022,.055); L.append(kure(q,q,.012,8,4,renk='D9A92A',mal=TUY).yer(a,b,.440) if k<2 else kure(q*.8,.010,q*.8,7,4,renk='D9A92A',mal=TUY).yer(a,-.391,.28+r.uniform(-.10,.10)))
    for x,y_,z,q in ((.40,.20,.50,.15),(.54,.02,.46,.10),(.20,.26,.47,.09),(-.44,-.18,.47,.11),(-.56,-.30,.40,.075)): L.append(kure(q,nu=12,nv=8,renk='DDF3FF',mal=SERAMIK,par=1.).yer(x,y_,z)); L.append(kure(q*.28,nu=5,nv=4,renk='FFFFFF',mal=ISIK).yer(x-q*.3,y_-q*.5,z+q*.72))
    return L
def aycicegi():
    L=[donel([(.0,0),(.30,0),(.32,.03),(.40,.40),(.44,.42),(.44,.52),(.40,.53),(.37,.46),(.0,.45)],26,renk='FFFFFF',ton=1.,mal=SERAMIK,par=.55),donel([(.37,.462),(.0,.48)],20,renk='6B4630',par=.05),boru(egri([(0,.02,.45),(.03,.03,.80),(0,.0,1.12)],10),.045,7,renk='46A65A',mal=YAPRAK)]
    for s in (1,-1): L.append(kure(.24,.11,.026,12,6,renk='4DB06A',mal=YAPRAK,par=.3).don('y',-s*28).yer(s*.24,.0,.78))
    b=[donel([(.0,-.05),(.22,-.05),(.27,.0),(.24,.06),(.0,.09)],24,renk='7A4A26',mal=TUY,par=.05),simit(.215,.050,24,6,renk='5E3518',mal=TUY,par=.05).yer(0,0,.045)]
    for k,(n,r,q,z) in enumerate(((13,.40,'FFC62E',.0),(13,.36,'FFB01E',-.035))):
        for i in range(n): b.append(kure(.185,.082,.022,9,5,renk=q,mal=YAPRAK,par=.3).don('y',-14).yer(r,0,z).don('z',i*360/n+k*14))
    r=np.random.RandomState(3)
    for s in (1,-1): b.append(kure(.030,.030,.034,7,5,renk='2A1A18',par=.9).yer(s*.080,.030,.095))
    b.append(boru(egri([(-.075,-.045,.098),(0,-.090,.102),(.075,-.045,.098)],8),.012,4,renk='2A1A18')); L.append(birles(b).don('x',62).yer(0,-.10,1.24)); return L
def kurek():
    n=9
    def f(U,V): w=.27*np.clip(1-(V**3.2),0,1)**.55*(.82+.18*np.minimum(V*4,1)); x=(U*2-1)*w; return np.stack([x,.10+V*.92,.05+.55*x*x/.27+.05*V*V],-1)
    L=[yuzey(f,n,14,(0,1),(0,1),renk='DCE1EA',mal=METAL,par=.75),yuzey(lambda U,V:f(U,V)-np.array([0,0,.03]),n,14,(0,1),(0,1),ters=True,renk='B9C0CE',mal=METAL,par=.6)]; V=np.linspace(0,1,16); C=np.concatenate([f(V*0,V),f(V*0+1,V)[::-1][1:]]); L.append(boru(C-np.array([0,0,.012]),.024,5,renk='C9D0DC',mal=METAL,par=.7))
    L.append(boru(egri([(0,.16,.05),(0,-.06,.10),(0,-.26,.05)],9),.052,8,renk='DCE1EA',mal=METAL,par=.75)); L.append(donel([(.0,-.02),(.10,.0),(.125,.10),(.105,.28),(.135,.46),(.125,.60),(.07,.68),(.0,.69)],18,renk='FFFFFF',ton=1.,mal=AHSAP,par=.55).don('x',90).yer(0,-.26,.05)); L.append(simit(.115,.020,18,5,renk='FFF3DC',par=.4).don('x',90).yer(0,-.33,.05)); return birles(L).yer(0,0,.12)
def yelpaze():
    L=[]; n=11; a0,a1=math.radians(20),math.radians(160); A=np.linspace(a0,a1,2*n+1); r0,r1=.42,1.12; V=[];F=[];m=len(A)
    for s in (1,-1):
        V=np.concatenate([np.column_stack([np.cos(A)*r,np.sin(A)*r,.03*((np.arange(m)%2)*2-1)*(r/r1)+s*.008]) for r in (r0,(r0+r1)/2,r1)]); F=[]
        for i in range(2):
            for j in range(m-1): F+=[(i*m+j,i*m+j+1,(i+1)*m+j+1),(i*m+j,(i+1)*m+j+1,(i+1)*m+j)]
        F=np.array(F)[:, ::(-1 if s>0 else 1)]; V2=V[F].reshape(-1,3); F2=np.arange(len(V2)).reshape(-1,3); N=np.cross(V2[1::3]-V2[0::3],V2[2::3]-V2[0::3]); N/=np.linalg.norm(N,axis=1,keepdims=True); L.append(O(V2,F2,np.repeat(N,3,0),'FFFFFF',KAGIT,.25,1.))
    for q,w in ((r1-.02,.030),(r1-.17,.020),(r0+.02,.020)): L.append(boru(np.column_stack([np.cos(A)*q,np.sin(A)*q,.03*((np.arange(m)%2)*2-1)*(q/r1)]),w,5,renk='FFF3DC',par=.3))
    for i in range(0,m,2): a=A[i]; L.append(boru([(math.cos(a)*.03,math.sin(a)*.03,-.02),(math.cos(a)*r0*1.12,math.sin(a)*r0*1.12,-.02)],[.020,.036],5,yas=.45,up=(0,0,1),renk='B9824A',mal=AHSAP,par=.4))
    for a in (a0-.03,a1+.03): L.append(boru([(math.cos(a)*-.04,math.sin(a)*-.04,.0),(math.cos(a)*r1,math.sin(a)*r1,.0)],[.05,.06],7,yas=.6,up=(0,0,1),renk='8A4F2A',mal=AHSAP,par=.5))
    L.append(kure(.065,.065,.06,10,7,renk='F6CF6E',mal=METAL,par=.8)); 
    for i in range(4):
        a=math.radians(48+i*28); b=[kure(.052,.052,.014,8,4,renk='FFF3DC').yer(math.cos(k)*.055,math.sin(k)*.055,0) for k in np.linspace(0,2*np.pi,5,endpoint=False)]+[kure(.034,.034,.02,7,4,renk=HAR).yer(0,0,.008)]; L.append(birles(b).yer(math.cos(a)*.76,math.sin(a)*.76,.045))
    return birles(L).yer(0,-.55,.12)
ESYA4=dict(kurutma=kurutma,tarak=tarak,sunger=sunger,aycicegi=aycicegi,kurek=kurek,yelpaze=yelpaze)
if __name__=='__main__':
    for ad in (sys.argv[1:] or ESYA4): yaz(ad,ESYA4[ad](),CIK,None,.55,orta=True)
