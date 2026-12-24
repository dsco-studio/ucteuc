# Kovan Koyu evleri: ev_0..14 (VZLevels.Cicek sirasi), ev_vizir, ev_posta, arsa. z yukari, on yuz -y, govde yaricapi ~.8
from kit import *
from vz_cicek import yap,halka_,kubbe,mini,okta,tomur,yapraklar,yon,HEP,YES,YES2
rs=np.random.RandomState(12)
AHS,AHS2,CER,TAHTA='E2B77A','C98F4C','F0C98C','D8A768'
def duz(c,b,don=None,**k):   # sivri kenarli kucuk kutu (12 ucgen)
    h=np.array(b,float)/2; V=[];N=[];F=[]
    for ax in range(3):
        for s in (1,-1):
            u,v=(ax+1)%3,(ax+2)%3; o=len(V); nn=np.zeros(3); nn[ax]=s
            for du,dv in ((-1,-1),(1,-1),(1,1),(-1,1)): q=np.zeros(3); q[ax]=s*h[ax]; q[u]=du*h[u]; q[v]=dv*h[v]; V.append(q); N.append(nn)
            F+=[(o,o+1,o+2),(o,o+2,o+3)] if s>0 else [(o,o+2,o+1),(o,o+3,o+2)]
    return tasi(P(V,F,N,**k),c,don)
def kapi(w=.25,h=.38,y=-.84,z=0.0,cer=CER,x=0.0,don=None):
    t=np.linspace(0,np.pi,9); K=[(-w,0)]+[(-w*np.cos(a),h+w*np.sin(a)) for a in t]+[(w,0)]; V=np.array([(q,0,r) for q,r in K]+[(0,0,h*.5)]); n=len(K); F=[(i,i+1,n) for i in range(n-1)]; N=np.tile((0,-1.,0),(len(V),1)); a=np.cross(V[F[0][1]]-V[F[0][0]],V[F[0][2]]-V[F[0][0]]); F=F if a[1]<0 else [f[::-1] for f in F]
    L=[P(V,F,N,'4A2A14',5,.2),tup_([(q,-.03,r) for q,r in K],.058,6,renk=cer,mal=2,par=.35),kutu_((0,-.12,.03),(w*2.5,.26,.08),.03,renk=TAHTA,mal=2,par=.3)]
    # yari acik kapi kanadi + tokmak
    L.append(duz((w*.93,-.17,h*.55),(.035,.30,h*1.15),renk='9A5C2A',mal=3,par=.35)); L.append(kure_((w*.93-.03,-.27,h*.5),.03,6,4,renk='FFD24A',mal=6,par=.8)); return tasik(L,(x,y,z),don)
def tasik(L,c,don=None,o=1.0): return [tasi(p,c,don,o) for p in L]
def pencere(x,y,z,r=.15,cer=CER,don=None):
    q=rot('x',90); L=[tasi(simit_((0,0,0),r,.042,14,5,renk=cer,mal=2,par=.35),(0,0,0),q),tasi(donel_([(r,0),(0,.012)],n=12,renk='FFE28A',mal=11,par=.85),(0,.01,0),q),duz((0,-.02,0),(r*2,.03,.03),renk=cer,mal=2,par=.3),duz((0,-.02,0),(.03,.03,r*2),renk=cer,mal=2,par=.3)]; return tasik(L,(x,y,z),don)
def pencere_(r,z,a,o=.15,cer=CER,e=.02):   # yuvarlak govdeye oturan pencere: a = onden aci (derece)
    b=np.radians(a-90); return pencere((r+e)*np.cos(b),(r+e)*np.sin(b),z,o,cer,rot('z',a))
def govde_(boy=.95,ren=AHS,r=(.80,.84,.82,.78),mal=3,halka=True,n=20):
    L=[donel_([(r[0],0),(r[1],.05),(r[2],boy*.5),(r[3],boy)],n=n,renk=ren,mal=mal,par=.28)]
    if halka: L.append(donel_([(r[1]-.005,.10),(r[1]+.03,.13),(r[1]-.005,.16)],n=n,renk='B97B3E',mal=2,par=.3))
    return L
def cicekk(ad,c,o,yat=20,a=0): return tasik(HEP[ad](1),c,rot('z',a)@rot('x',yat),o)
def kume(ad,x,y,o=.24,n=3,yap_=True):   # evin dibinde cicek kumesi (yaprakli)
    L=[]; 
    if yap_: L+=tasik(yapraklar(5,.30,.085,don=rs.uniform(0,70),egim=38,m=2,k=2),(x,y,0))
    for i in range(n): a=rs.uniform(0,6.28)+i*2.1; r=.17*(i>0); L+=[tup_([(x,y,0),(x+r*np.cos(a),y+r*np.sin(a),.20+.05*i)],.014,3,kap=False,renk='4E9A34',mal=8)]+cicekk(ad,(x+r*np.cos(a),y+r*np.sin(a),.22+.05*i),o*rs.uniform(.85,1.1),rs.uniform(14,40),rs.uniform(-25,25))
    return L
def cati(n,L,w,egim,z,ren,dip=None,uc=None,don=0,r0=.02,m=4,k=3,tip='genis',sark=.18,cuk=.05,yuv=.18,**kk): return halka_(n,L,w,don=don,egim=egim,oyna=1.5,m=m,k=k,tip=tip,ren=ren,dip=dip,uc=uc,r0=r0,z0=z,sark=sark,cuk=cuk,yuv=yuv,**kk)
def baca(x,y,z,ren='C98F6A'): return [donel_([(.10,0),(.10,.34),(.14,.36),(.14,.43),(.07,.43),(.07,.36)],(x,y,z),8,renk=ren,mal=1,par=.1)]
def sepet(ren1,ren2,mal,par,k=8,n=22,R=.98,adim=.21):   # hasir kovan: bogumlu torna
    prof=[]; 
    for i in range(k):
        t=i/(k-1); r=max(.10,R*np.sqrt(max(.012,1-(t*.965)**2.4))); z=.02+i*adim; c=ren1 if i%2 else ren2; prof+=[(r-.05,z,c),(r+.045,z+adim*.28,c),(r+.045,z+adim*.68,c),(r-.05,z+adim*.985,c)]
    prof.append((0,.02+k*adim+.03,ren1)); return [donel_(prof,n=n,sert=95,mal=mal,par=par)]
def ev0():
    L=sepet('E8B95E','DBA54A',2,.22)+[kure_((0,0,1.76),(.13,.13,.14),8,6,renk='F2CB78',mal=5,par=.4)]+kapi(.26,.36,-.98,.02)+pencere_(.94,.86,34)
    for i in range(12):
        a=np.radians(-200+20*i); d=rot('z',np.degrees(a)+90)@rot('x',62); p=(.93*np.cos(a),.93*np.sin(a),1.07); L+=tasik(HEP['papatya'](1),p,d,.25) if i%2==0 else tasik(yapraklar(3,.30,.09,egim=8,m=2,k=2),p,d)
    return L+kume('papatya',-1.02,-.50)+kume('papatya',1.05,-.42,n=2)+baca(-.45,.35,1.10,'D7B07A')
def ev1():
    L=govde_(1.0)+kapi(y=-.82)+pencere_(.80,.64,33)+[donel_([(1.02,.84),(.66,1.30),(.30,1.86),(.10,2.16),(0,2.18)],n=16,renk='6A46B8',mal=8,par=.1)]
    for k in range(7):
        z0=.86+k*.20; r0=1.07-k*.150; m=int(17-k*2)
        for i in range(m): a=2*np.pi*(i+.5*(k%2))/m; L.append(tasi(okta((0,0,0),.105,('8E63D8','7A4CCB','A982EA')[(i+k)%3],8,.15,2.0),(r0*np.cos(a),r0*np.sin(a),z0),rot('z',np.degrees(a))@rot('y',62)))
    L+=[simit_((0,0,2.02),.17,.055,10,5,renk='D9A85A',mal=4,par=.2)]+[tasi(okta((0,0,.22),.10,'9A72E0',8,.15,2.2),(.05*np.cos(a),.05*np.sin(a),2.06),rot('z',np.degrees(a))@rot('y',24)) for a in np.linspace(0,6.28,5,endpoint=False)]; return L+kume('lavanta',-.98,-.45,.42,3)+kume('lavanta',1.0,-.38,.40,3)
def yurek(L_,w,**k): return yap(L_,w,tip='damla',**k)
def ev2():
    L=[donel_([(.92,0),(.84,.10),(.76,.40),(.74,.85),(.80,1.15),(0,1.20)],n=16,renk='8A5A34',mal=3,par=.12)]+[tasi(kure_((0,0,0),(.24,.12,.10),7,5,renk='7A4E2C',mal=3,par=.1),(.90*np.cos(a),.90*np.sin(a),.04),rot('z',np.degrees(a))) for a in (.4,2.4,3.6,5.5)]+kapi(.25,.36,-.80,.02,cer='E5BE82')+pencere_(.74,.72,32)
    for n,l,e,z,d in ((8,1.12,-20,1.36,10),(7,.92,6,1.42,35),(4,.62,38,1.46,0)): L+=[yurek(l,l*.42,egim=e+rs.uniform(-6,6),don=360*i/n+d,m=4,k=3,ren='58A833',uc='8FD04C',orta='CBEB95',sark=.26,cuk=.10,z0=z,r0=.05,par=.35) for i in range(n)]
    for i in range(7): a=np.radians(-186+31*i); L+=tasik(HEP['ihlamur'](1)[-6:],(.99*np.cos(a),.99*np.sin(a),1.00),rot('z',np.degrees(a)+90)@rot('x',70),.27)
    return L+kume('ihlamur',-1.05,-.35,.30,2)+kume('ihlamur',1.02,-.40,.28,2)
def ev3():
    L=[donel_([(1.02,0),(1.02,.22),(.96,.52),(.80,.84),(.50,1.06),(0,1.16)],n=18,renk='BDB2A2',mal=1,par=.08)]
    for i in range(46):
        z=.10+.86*rs.uniform()**1.2; a=rs.uniform(-3.0,-.14) if i<34 else rs.uniform(0,6.28); r=np.interp(z,[0,.22,.52,.84,1.06],[1.02,1.02,.96,.80,.50]); 
        if abs(r*np.cos(a))<.34 and z<.72 and np.sin(a)<0: continue
        L.append(tasi(kure_((0,0,0),(.16*rs.uniform(.8,1.2),.12*rs.uniform(.8,1.1),.055),6,4,renk=('D9CFC0','C4B8A6','E4DCCF','B3A795')[i%4],mal=1,par=.1),(r*np.cos(a),r*np.sin(a),z),rot('z',np.degrees(a)+90)@rot('x',90-32*z)))
    L+=kapi(.25,.36,-1.00,.02,cer='CDBFA8')+pencere_(.94,.62,36)
    for i in range(46): a=i*2.39996; r=.80*np.sqrt((i+.5)/46); z=1.20-.42*r*r; L+=tasik(yapraklar(3,.26,.075,don=i*40,egim=40,m=2,k=2,ren='4F8A3A',uc='7DB24E'),(r*np.cos(a),r*np.sin(a),z))
    for i in range(15): a=i*2.39996+.5; r=.80*np.sqrt((i+.5)/15); L+=mini((r*np.cos(a),r*np.sin(a),1.40-.42*r*r),.13,5,'F2A0D8','D560AE','FFE27A',yon(np.degrees(a)-90,30*r),m=1)
    return L+kume('kekik',-1.12,-.42,.26,2)+kume('kekik',1.14,-.36,.26,2)
def ev4():
    L=govde_()+kapi()+pencere_(.80,.62,33)+cati(13,1.34,.24,-24,1.36,'FFC21E','F08A0A',tip='sivri',yuv=0)+cati(13,1.14,.22,-10,1.42,'FFD03A','F79A12',don=14,tip='sivri',yuv=0)+[kubbe(.52,.30,1.38,16,4,'6A3A18','3F200E',1,.12),simit_((0,0,1.42),.50,.06,16,5,renk='8E5224',mal=1,par=.1),tomur((0,0,1.62),.09,.34,'F7B21E','D98A0C')]
    return L+kume('aycicegi',-1.02,-.45,.34,2)+kume('aycicegi',1.05,-.40,.30,2)
def ev5():
    L=[kure_((0,.10,.72),(1.04,.92,.98),20,13,renk='6E3A20',mal=5,par=.62)]
    for i in range(38):
        z=1-1.05*(i+.5)/38; r=np.sqrt(max(0,1-z*z)); a=i*2.39996; 
        if np.sin(a)*r<-.55 and z<.72: continue
        n=np.array([r*np.cos(a),r*np.sin(a),z]); q=np.array([1.02,.90,.96])*n+(0,.10,.72); d=rot('z',np.degrees(a))@rot('y',np.degrees(np.arccos(z))); L.append(tasi(donel_([(.085,0),(.045,.10),(0,.27)],n=5,sert=70,renk='C08A4A',mal=5,par=.3),tuple(q),d))
    L+=[tasi(donel_([(.74,.0),(.70,.06),(0,.10)],n=20,renk=AHS,mal=3,par=.25),(0,-.72,.60),rot('x',90)),tasi(simit_((0,0,0),.76,.075,20,6,renk='F4E4C0',mal=5,par=.35),(0,-.74,.60),rot('x',90))]+kapi(.23,.34,-.86,.0)+pencere(.36,-.86,.86,.13)
    for x,y,o in ((-.86,-.82,.20),(.88,-.78,.22),(.64,-1.02,.15)): L+=[kure_((x,y,o*.85),(o,o*.92,o*.88),10,7,renk='8A3F1C',mal=5,par=.85),kure_((x,y+o*.35,o*1.2),(o*.62,o*.6,o*.45),8,5,renk='E3C08E',mal=5,par=.3)]
    return L+kume('kestane',-1.22,-.38,.30,1)+kume('kestane',1.24,-.30,.28,1)
def ev6():
    L=[kutu_((0,0,.36),(1.50,1.30,.62),.05,renk='E6BD80',mal=2,par=.28),kutu_((0,0,.98),(1.42,1.22,.56),.05,renk='EBC68C',mal=2,par=.28),kutu_((0,0,.67),(1.62,1.42,.09),.03,renk='C98F4C',mal=2,par=.3),kutu_((0,0,1.31),(1.70,1.50,.12),.04,renk='C98F4C',mal=2,par=.3)]+[duz((s*.55,-.45,.04),(.16,.16,.12),renk='A9713A',mal=3) for s in (1,-1)]+kapi(.23,.34,-.67,.06)+pencere(.38,-.64,.98,.14)
    for i in range(15): x=-.85+1.7*i/14; L+=tasik(yapraklar(4,.38,.12,don=i*50,egim=24,m=2,k=2,ren='4C9A3A',uc='86C850'),(x,-.62+.10*np.sin(i*2.1),1.40))
    for x,n in ((-.92,6),(-.62,4),(-.20,3),(.30,3),(.70,4),(.96,6)):
        for j in range(n): L.append(tomur((x+.06*np.sin(j*2.4),-.80-.04*np.cos(j*2.4),1.32-.12*j),.085-.007*j,.20,'FFFDF2','F0E8BE',rot('x',168),5))
    return L+kume('akasya',-1.12,-.45,.34,2)+kume('akasya',1.14,-.42,.32,2)+baca(.45,.30,1.36)
def ev7():
    L=govde_()+kapi()+pencere_(.80,.62,33)+cati(6,1.34,.70,-14,1.36,'F23A2A','A5160F',uc='FF5A40',m=5,k=5,dal=.03,yuv=.20,sark=.22)+cati(5,1.04,.58,2,1.42,'F6452F','A5160F',uc='FF6A4C',don=30,m=5,k=5,dal=.03,yuv=.22,sark=.24)
    L+=[donel_([(.30,1.42),(.34,1.60),(.30,1.70),(.0,1.74)],n=14,renk='3A2A1C',mal=1,par=.15)]+[kure_((.25*np.cos(a),.25*np.sin(a),1.72),.06,6,4,renk='B4482A' if i%2 else '241810',mal=5,par=.3) for i,a in enumerate(np.linspace(0,6.28,10,endpoint=False))]; return L+kume('gelincik',-1.04,-.48,.32,2)+kume('gelincik',1.06,-.42,.34,3)
def yonca_yap(o,z,c=(0,0),n=3,don=0,egim=-14,ren='4CA83A'):
    L=[]
    for i in range(n): L.append(tasi(yap(.86*o,.50*o,m=4,k=5,tip='genis',egim=egim,ren=ren,uc='7FD052',orta='C9EFA4',sark=.20,cuk=.06,kertik=.20,yuv=.20,par=.35),(c[0],c[1],z),rot('z',don+360*i/n)))
    return L
def ev8():
    L=govde_()+kapi()+pencere_(.80,.62,33)+yonca_yap(1.48,1.36,n=5,don=18,egim=-18)+yonca_yap(1.20,1.46,n=4,don=45,egim=-6,ren='58B642')+[tup_(egri([(0,0,1.42),(.05,0,1.80),(-.02,0,2.05)],6),.035,5,renk='6FB24A',mal=8)]+tasik(yonca_yap(.42,0,n=3,egim=18,ren='66C24C'),(-.02,0,2.05),rot('x',34)); return L+kume('yonca',-1.02,-.48,.30,2)+kume('yonca',1.05,-.42,.30,3)
def ev9():
    L=govde_(1.0)+kapi()+pencere_(.80,.62,33)
    for k,(n,l,e,z,c) in enumerate(((13,.62,-32,1.16,'2A58D8'),(11,.60,-40,1.46,'4C84FA'),(9,.56,-48,1.76,'2A58D8'),(6,.46,-58,2.02,'5C93FF'))): L+=cati(n,l,.20-.012*k,e,z,c,'1D45B0','7FAAFF',don=k*14,r0=.60-.165*k,m=3,k=3,sark=.02,cuk=.10,yuv=.30)
    L+=[donel_([(.86,.88),(.62,1.08),(.36,1.46),(.12,1.86),(0,1.92)],n=14,renk='1D45B0',mal=8,par=.1),simit_((0,0,2.06),.11,.045,9,5,renk='F0C46C',mal=6,par=.6),tomur((0,0,2.06),.15,.46,'3E74F0','2450C0',None,7)]; return L+kume('peygamber',-1.02,-.45,.32,3)+kume('peygamber',1.04,-.40,.32,3)
def ev10():
    L=govde_()+kapi()+pencere_(.80,.62,33); K=((15,.52,-30,1.06,.80,'F9760A','C94A04'),(13,.50,-34,1.28,.62,'FFC21E','F08A0A'),(11,.48,-34,1.48,.44,'FF8412','D25306'),(9,.44,-30,1.64,.26,'FFCB34','F0900C'),(7,.36,-20,1.74,.08,'FF8A14','D25306'))
    for k,(n,l,e,z,r,c,d) in enumerate(K): L+=cati(n,l,.17,e,z,c,d,r0=r,don=k*12,m=3,k=3,sark=.06,cuk=.08,yuv=.26)
    L+=[donel_([(1.0,.84),(.60,1.30),(.22,1.66),(0,1.70)],n=14,renk='D25306',mal=8,par=.1),kure_((0,0,1.86),(.14,.14,.15),9,7,renk='FFC21E',mal=5,par=.6)]; return L+kume('kadife',-1.04,-.48,.30,3)+kume('kadife',1.06,-.42,.30,2)
def pagoda(z,R,h,ren='8E5634'):
    n=24; an=np.linspace(0,2*np.pi,n,endpoint=False); rad=lambda r,k: r*(1+.10*k*np.cos(4*an)**2); V=[];N=[];C=[]; K=((.30,h,0),(.52,h*.55,.2),(.80,h*.20,.6),(1.0,h*.16,1.0))
    for r,zz,k in K: q=rad(R*r,k); V.append(np.column_stack([q*np.cos(an),q*np.sin(an),z+zz+.16*k*np.cos(4*an)**4*h]))
    G=np.array(V); du=np.gradient(G,axis=0); dv=np.roll(G,-1,1)-np.roll(G,1,1); NN=np.cross(dv,du)*-1; NN/=np.linalg.norm(NN,axis=-1,keepdims=True); NN=NN if NN[1,:,2].mean()>0 else -NN; F=[]
    for i in range(3):
        for j in range(n): a=i*n+j;b=i*n+(j+1)%n; F+=[(a,a+n,b+n),(a,b+n,b)]
    X=P(G.reshape(-1,3),F,NN.reshape(-1,3),ren,2,.3); kn=[tuple(G[-1][j]) for j in range(n)]; return [X,donel_([(.34*R,z+h*.98),(0,z+h*1.35)],n=12,renk=ren,mal=2,par=.3),tup_(np.array(kn+[kn[0]])+(0,0,-.02),.045,5,kap=False,renk='6A3C22',mal=2,par=.3)]
def ev11():
    L=[donel_([(.74,0),(.78,.05),(.74,.95)],n=18,renk=AHS,mal=3,par=.28),donel_([(.50,1.0),(.48,1.62)],n=14,renk=AHS,mal=3,par=.28)]+kapi(y=-.78)+pencere(0,-.49,1.36,.13)+pagoda(.88,1.10,.44)+pagoda(1.58,.78,.50)+[donel_([(.08,2.02),(.12,2.10),(.05,2.18),(.10,2.26),(0,2.44)],n=9,renk='F0C46C',mal=6,par=.6)]
    for i,(a,r,z) in enumerate(((-2.0,.90,1.02),(-1.25,.92,1.00),(-2.8,.88,1.04),(-.45,.90,1.02),(.4,.84,1.06),(2.4,.84,1.06),(-1.65,.55,1.74),(-.6,.55,1.76),(-2.6,.55,1.76),(1.0,.55,1.76))): L+=cicekk('kiraz',(r*np.cos(a),r*np.sin(a),z+.06),.20,18,np.degrees(a)+90)
    return L+kume('kiraz',-1.02,-.48,.26,3)+kume('kiraz',1.04,-.44,.26,3)
def ev12():
    L=[kure_((0,0,.90),(1.0,1.0,.94),22,15,renk='FF9320',mal=1,par=.32)]+kapi(.25,.36,-.95,.02,cer='F6CE8E')+pencere_(.985,.92,33)+[tup_([(0,0,1.8),(.04,0,2.05)],.05,5,renk='6A4A22',mal=1)]
    for q,e,l in ((10,14,1.05),(140,8,.80),(255,4,.70)): L.append(yap(l,l*.32,m=5,k=3,tip='damla',egim=e,don=q,ren='3F9A2C',uc='7CC942',orta='B6DE7C',sark=.30,cuk=.12,z0=1.84,par=.4))
    return L+cicekk('portakal',(-.30,-.30,1.86),.34,30)+cicekk('portakal',(.28,-.44,1.76),.28,42)+kume('portakal',-1.04,-.52,.28,2)+kume('portakal',1.08,-.46,.28,2)+[kure_((.86,-.86,.15),.15,9,7,renk='FF9320',mal=1,par=.3)]
def ev13():
    L=[donel_([(.76,0),(.70,.10),(.62,.60),(.60,1.50),(.66,1.56),(.66,1.64),(0,1.66)],n=16,renk='E4DBCB',mal=1,par=.1)]
    for i in range(26):
        k=i//6; a=np.radians(-168+ (i%6)*31+ (k%2)*15); z=.22+k*.30; 
        if abs(np.cos(a)*.64)<.32 and z<.72: continue
        L.append(tasi(kutu_((0,0,0),(.27,.05,.17),.024,renk=('F0E8DA','D8CDBB','E9E0D0')[i%3],mal=1,par=.1),(.645*np.cos(a),.645*np.sin(a),z),rot('z',np.degrees(a)+90)))
    L+=kapi(.22,.34,-.70,.02,cer='E5BE82')+pencere_(.62,1.16,0,.14)+[donel_([(.86,1.62),(.52,2.02),(.14,2.42),(0,2.46)],n=12,renk='3E7F34',mal=8,par=.1)]
    for i in range(40): a=i*2.39996; t=(i+.5)/40; r=.90*(1-t)+.10; z=1.62+.80*t; L+=tasik(yapraklar(2,.30,.11,don=i*77,egim=-14,m=2,k=2,ren='3F8F38',uc='74BC4C'),(r*np.cos(a),r*np.sin(a),z+.05),rot('z',np.degrees(a)-90))
    for i in range(12): a=i*2.39996+.7; t=(i+.5)/12; r=.86*(1-t)+.16; L+=cicekk('menekse',(r*np.cos(a),r*np.sin(a),1.76+.76*t),.20,46,np.degrees(a)+90)
    f=np.array([(0,0),(.46,.06),(.40,.17),(.50,.30),(0,.28)]); L+=[tup_([(0,0,2.40),(0,0,3.02)],.028,5,renk='C98F4C',mal=2,par=.3),kure_((0,0,3.04),.055,7,5,renk='FFD24A',mal=6,par=.8),P([(x,.0,2.70+z) for x,z in f],[(0,1,2),(0,2,3),(0,3,4)],[(0,-1,0)]*5,'7A3FD0',4,.15,w=.0)]
    return L+kume('menekse',-.92,-.45,.28,3)+kume('menekse',.95,-.40,.28,3)
def ev14():
    L=sepet('FFD23C','F7B91F',5,.80,k=8,R=1.02)+kapi(.28,.38,-1.02,.02,cer='FFE28A')+pencere_(.99,.86,-36,.15,'FFE28A')
    for x,z in ((.0,1.12),(.17,1.02),(.17,.82) ,(-.17,1.02)): pass
    L+=[donel_([(.26,1.74),(.32,1.92),(.28,1.93),(.22,1.76)],n=16,renk='FFD24A',mal=6,par=.85)]+[p for i in range(6) for a in [np.radians(60*i)] for p in (tup_([(.29*np.cos(a),.29*np.sin(a),1.90),(.36*np.cos(a),.36*np.sin(a),2.16)],np.array([.06,.015]),5,kap=False,renk='FFD24A',mal=6,par=.85),kure_((.365*np.cos(a),.365*np.sin(a),2.18),.05,7,5,renk='E0395A',mal=5,par=.9))]
    L+=tasik(HEP['hibiskus'](0),(.62,-.62,1.36),rot('z',34)@rot('x',52),.40)+tasik(yapraklar(4,.52,.17,don=20,egim=2,m=3,k=3),(.62,-.60,1.32),rot('z',34)@rot('x',52))
    for i in range(3): a=np.radians(120*i+90); L.append(tasi(simit_((0,0,0),.12,.028,6,4,renk='FFE9A0',mal=6,par=.8),(-.02+.13*np.cos(a),-.90-.02*np.sin(a),1.16+.13*np.sin(a)),rot('x',72)@rot('z',30)))
    return L+kume('hibiskus',-1.12,-.50,.30,2)+kume('hibiskus',1.14,-.48,.30,2)
def bal_akan(R0,z,ren='FFB21A',n=30):   # cati ustunde akan bal: dalgali etekli kubbe
    an=np.linspace(0,2*np.pi,n,endpoint=False); et=.30+.16*np.sin(an*5)+.12*np.sin(an*3+1); V=[];K=((.12,.42),(.45,.34),(.80,.12),(1.0,-.06))
    for r,h in K: V.append(np.column_stack([R0*r*np.cos(an),R0*r*np.sin(an),np.full(n,z+h)]))
    V.append(np.column_stack([R0*1.02*np.cos(an),R0*1.02*np.sin(an),z-.06-et])); G=np.array(V); du=np.gradient(G,axis=0); dv=np.roll(G,-1,1)-np.roll(G,1,1); NN=np.cross(du,dv); NN/=np.maximum(np.linalg.norm(NN,axis=-1,keepdims=True),1e-9); NN=NN if NN[1,:,2].mean()>0 else -NN; F=[]
    for i in range(len(V)-1):
        for j in range(n): a=i*n+j;b=i*n+(j+1)%n; F+=[(a,a+n,b+n),(a,b+n,b)]
    return P(G.reshape(-1,3),F,NN.reshape(-1,3),ren,5,.92)
def ev_vizir():   # Vizir'in kutuk evi: yatay kutukler, bal akan cati, altigen pencere
    L=[]; 
    for i in range(6): L.append(donel_([(.80,.02+i*.18),(.87,.08+i*.18),(.87,.14+i*.18),(.80,.195+i*.18)],n=18,sert=95,renk='D9A05C' if i%2 else 'CC904C',mal=2,par=.22))
    L+=[donel_([(1.10,1.02),(1.12,1.08),(.90,1.36),(.50,1.62),(0,1.72)],n=20,renk='B9743A',mal=2,par=.25),bal_akan(.98,1.36),kure_((0,0,1.86),(.16,.16,.16),9,7,renk='FFB21A',mal=5,par=.92)]+kapi(.27,.38,-.90,.02,cer='FFD98A')+pencere_(.87,.66,34)+baca(-.50,.25,1.40)
    L+=[duz((-.60,-1.02,.40),(.05,.05,.80),renk='A9713A',mal=3),kutu_((-.60,-1.05,.80),(.46,.06,.26),.03,renk='F0C98C',mal=2,par=.3),tasi(simit_((0,0,0),.075,.022,6,4,renk='F08A0A',mal=5,par=.6),(-.60,-1.09,.80),rot('x',90)@rot('z',30))]; return L+kume('papatya',1.06,-.46,.28,3)+kume('gelincik',-1.12,-.30,.26,2)
def ev_posta():   # mantar postane
    L=[donel_([(.66,0),(.76,.06),(.70,.50),(.62,1.0)],n=18,renk='FFF1DA',mal=9,par=.2),donel_([(.62,.98),(1.16,.92),(1.24,1.02),(1.14,1.34),(.78,1.70),(.32,1.90),(0,1.94)],n=22,renk='E8402F',mal=5,par=.5)]+kapi(.24,.36,-.74,.02)+pencere_(.70,.64,34,.13)
    for a,z,o in ((-1.2,1.38,.17),(-2.3,1.42,.19),(-.3,1.36,.16),(.9,1.40,.18),(2.1,1.38,.17),(3.2,1.36,.16),(-1.7,1.70,.13),(0.3,1.72,.13)): r=np.interp(z,[1.02,1.34,1.70,1.90],[1.24,1.14,.78,.32]); L.append(tasi(kure_((0,0,0),(o,o*.9,.05),9,4,renk='FFFFFF',mal=5,par=.4),(r*np.cos(a),r*np.sin(a),z),rot('z',np.degrees(a)+90)@rot('x',58)))
    L+=[duz((-.94,-.70,.32),(.07,.07,.64),renk='A9713A',mal=3),kutu_((-.94,-.72,.74),(.30,.44,.26),.10,renk='3B78E0',mal=5,par=.5),duz((-.94,-.95,.70),(.18,.02,.05),renk='1F4796',mal=5),duz((-.76,-.72,.94),(.03,.12,.12),renk='E8332A',mal=5),duz((-.76,-.67,.86),(.03,.03,.20),renk='E8332A',mal=5)]
    L+=[kutu_((0,-.80,1.02),(.52,.05,.24),.02,renk='FFF6DE',mal=5,par=.3),duz((0,-.835,1.02),(.24,.01,.15),renk='E9B84A',mal=5)]; return L+kume('kadife',1.02,-.42,.26,2)
def ev_balci():   # bal tezgahi: cizgili tente, kavanozlar
    L=[kutu_((0,-.10,.30),(1.70,.86,.60),.05,renk='D9A05C',mal=3,par=.25),kutu_((0,-.14,.64),(1.86,1.02,.08),.03,renk='F0C98C',mal=2,par=.3),kutu_((0,.42,.70),(1.74,.08,1.40),.03,renk='C98F4C',mal=3,par=.2)]
    L+=[duz((s*.84,-.52,.95),(.08,.08,.75),renk='B9763C',mal=3) for s in (1,-1)]
    n=8; w=2.06/n
    for i in range(n):   # tente: egik seritler + dalgali etek
        x=-1.03+w*(i+.5); c='FFFFFF' if i%2 else 'F5A81E'; a=np.array([(x-w/2,.50,1.66),(x+w/2,.50,1.66),(x+w/2,-.72,1.30),(x-w/2,-.72,1.30)]); N=np.array([0,-.283,.959]); L.append(P(a,[(3,2,1),(3,1,0)],[N]*4,c,4,.12)); t=np.linspace(0,np.pi,6); E=[(x-w/2*np.cos(q),-.725,1.30-.13*np.sin(q)) for q in t]+[(x,-.725,1.30)]; L.append(P(E,[(i_,i_+1,6) for i_ in range(5)],[(0,-1,.1)]*7,c,4,.12))
    for x,o in ((-.60,.30),(-.18,.34),(.24,.30),(.62,.26)): L+=[donel_([(.40*o,0),(.52*o,.10*o),(.52*o,.62*o),(.38*o,.80*o)],(x,-.32,.68),12,sert=60,renk='F9A514',mal=5,par=.92),donel_([(.44*o,.78*o),(.46*o,.92*o),(0,.98*o)],(x,-.32,.68),12,renk='FFF4DC',mal=4,par=.1)]
    L+=[kutu_((0,-.56,.32),(.62,.05,.34),.02,renk='FFF1D0',mal=5,par=.3)]+[tasi(simit_((0,0,0),.085,.022,6,4,renk='F08A0A',mal=5,par=.6),(-.10+.16*i,-.60,.32+(.05 if i%2 else -.04)),rot('x',90)@rot('z',30)) for i in range(2)]
    return L+kume('aycicegi',-1.12,-.40,.30,2)+kume('papatya',1.14,-.44,.26,3)
def arsa():   # bos arsa: toprak, kazik, ip, tabela
    n=26; an=np.linspace(0,2*np.pi,n,endpoint=False); L=[donel_([(1.02,-.02),(.96,.05),(.60,.08),(0,.09)],n=n,sert=80,renk='9A6A40',mal=1,par=.05)]
    K=[(-.72,-.52),(.72,-.52),(.80,.46),(-.80,.46)]; 
    for x,y in K: L+=[donel_([(.075,0),(.075,.46),(0,.52)],(x,y,0),7,renk='B98048',mal=3,par=.2),simit_((x,y,.36),.085,.028,7,4,renk='F2DDB0',mal=4)]
    for i in range(4): a,b=np.array(K[i]+(.36,)),np.array(K[(i+1)%4]+(.36,)); 
    for i in (1,2,3): a,b=np.array(K[i]+(.36,)),np.array(K[(i+1)%4]+(.36,)); L.append(tup_(egri([a,(a+b)/2-(0,0,.12),b],6),.022,4,kap=False,renk='F2DDB0',mal=4))
    L+=[duz((0,.10,.42),(.10,.08,.84),renk='B98048',mal=3),kutu_((0,.05,.86),(.98,.08,.52),.04,renk='E2B77A',mal=2,par=.3),kutu_((0,.045,1.10),(1.02,.10,.07),.03,renk='C98F4C',mal=2,par=.3)]
    # tabelada ev isareti
    L+=[P([(-.17,0,-.13),(.17,0,-.13),(.17,0,.04),(-.17,0,.04)],[(0,1,2),(0,2,3)],[(0,-1,0)]*4,'8A5226',5,.2),P([(-.24,0,.03),(.24,0,.03),(0,0,.19)],[(0,1,2)],[(0,-1,0)]*3,'8A5226',5,.2),P([(-.05,-.004,-.13),(.05,-.004,-.13),(.05,-.004,-.02),(-.05,-.004,-.02)],[(0,1,2),(0,2,3)],[(0,-1,0)]*4,'F0C98C',5,.2)][0:0]
    for p in [P([(-.17,0,-.13),(.17,0,-.13),(.17,0,.04),(-.17,0,.04)],[(0,1,2),(0,2,3)],[(0,-1,0)]*4,'7A4520',5,.2),P([(-.25,0,.03),(.25,0,.03),(0,0,.20)],[(0,1,2)],[(0,-1,0)]*3,'7A4520',5,.2),P([(-.05,-.004,-.13),(.05,-.004,-.13),(.05,-.004,-.02),(-.05,-.004,-.02)],[(0,1,2),(0,2,3)],[(0,-1,0)]*4,'F0C98C',5,.2)]: L.append(tasi(p,(0,.006,.85)))
    for i in range(7): a=rs.uniform(0,6.28); L+=tasik(yapraklar(4,.20,.045,don=i*30,egim=55,m=1,k=2),(.92*np.cos(a),.92*np.sin(a),.02))
    L+=[kure_((x,y,.08),(o,o*.8,o*.5),7,4,renk='B9AFA2',mal=1) for x,y,o in ((.42,-.20,.10),(-.36,-.28,.08),(.5,.15,.07))]; return L
EV=[ev0,ev1,ev2,ev3,ev4,ev5,ev6,ev7,ev8,ev9,ev10,ev11,ev12,ev13,ev14]
def uret(k=None):
    for i,f in enumerate(EV):
        if k is None or i in k: yaz(f'ev_{i}',f(),zemin=0,uzak=.8)
    if k is None or 'v' in k: yaz('ev_vizir',ev_vizir(),zemin=0,uzak=.8)
    if k is None or 'p' in k: yaz('ev_posta',ev_posta(),zemin=0,uzak=.8)
    if k is None or 'b' in k: yaz('ev_balci',ev_balci(),zemin=0,uzak=.7)
    if k is None or 'a' in k: yaz('arsa',arsa(),zemin=0,uzak=.5)
if __name__=='__main__':
    import sys; k=[int(x) if x.isdigit() else x for x in sys.argv[1:]]; uret(k or None)
