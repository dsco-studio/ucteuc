# Vizir 3B: agaclar, calilar, cit, bahce esyalari, cim
from kit import *
from vz_cicek import yap,halka_,kubbe,okta,mini,yapraklar,yon,HEP
from vz_ev import duz,tasik
rs=np.random.RandomState(21)
def tac_yaprak(c,r,n,L,w,ren,uc,dip,z0=-.45,duzle=.62,m=2,k=2,tip='damla',ic=True,sal=.0):   # yaprak yaprak kure: normaller kureye yaklastirilir (yumusak isik)
    T=[]; r=np.array(r if np.ndim(r) else (r,r,r),float)
    if ic: T.append(kure_(c,r*.80,9,7,renk=dip,mal=8,par=.05))
    for i in range(n):
        z=1-(1-z0)*(i+.5)/n; q=np.sqrt(max(0,1-z*z)); a=i*2.39996+rs.uniform(-.2,.2); s=np.array([q*np.cos(a),q*np.sin(a),z]); y=rs.uniform(10,38); X=yap(L*rs.uniform(.8,1.15),w*rs.uniform(.85,1.1),m=m,k=k,tip=tip,egim=y,ren=(ren if i%3 else uc),uc=uc,sark=.18,cuk=.10,par=.28)
        th=np.degrees(np.arccos(np.clip(z,-1,1))); d=rot('z',np.degrees(a)-90)@rot('x',-th)@rot('z',rs.uniform(-170,170)); X=tasi(X,tuple(np.array(c)+s*r*.80),d); N=X[2]*np.sign((X[2]@s))[:,None]; N=N*(1-duzle)+s*duzle; N/=np.linalg.norm(N,axis=1,keepdims=True); T.append(X[:2]+(N,)+X[3:6]+(np.full(len(N),sal),))
    return T
def govdecik(h,r,ren='8A5C36',dal=True):
    L=[tup_(egri([(0,0,-.05),(.02,.03,h*.5),(0,0,h)],4),np.array([r*1.35,r,r*.86,r*.8]),7,kap=False,renk=ren,mal=3,par=.1)]
    if dal: L+=[tup_([(0,0,h*.62),(s*.30,.05,h*.98)],np.array([r*.5,r*.3]),5,kap=False,renk=ren,mal=3,par=.1) for s in (1,-1)]
    return L
def agac(ad,ren,uc,dip,ek=None,h=.95,yp='damla',L=.34,w=.15,n=(70,46,46)):
    T=govdecik(h,.13); K=[((0,0,h+.62),(.74,.70,.62),n[0]),((-.52,-.10,h+.28),(.50,.48,.42),n[1]),((.52,-.06,h+.24),(.52,.48,.42),n[2])]
    for c,r,m in K: T+=tac_yaprak(c,r,m,L,w,ren,uc,dip,tip=yp)
    if ek: T+=ek(K)
    return yaz(ad,T,zemin=0,uzak=.7)
def meyve(ren,o,n):   # portakal
    def f(K):
        T=[]
        for c,r,_ in K:
            for i in range(n): a=-np.pi/2+rs.uniform(-1.5,1.5); z=rs.uniform(-.25,.65); q=np.sqrt(1-z*z); T.append(kure_((c[0]+r[0]*1.0*q*np.cos(a),c[1]+r[1]*1.0*q*np.sin(a),c[2]+r[2]*z),o,8,6,renk=ren,mal=5,par=.4))
        return T
    return f
def cicekli(ad,o,n):
    def f(K):
        T=[]
        for c,r,_ in K:
            for i in range(n): z=1-1.2*(i+.5)/n; q=np.sqrt(max(0,1-z*z)); a=i*2.39996; T+=tasik(HEP[ad](1),(c[0]+r[0]*1.02*q*np.cos(a),c[1]+r[1]*1.02*q*np.sin(a),c[2]+r[2]*1.02*z),yon(np.degrees(a)-90,np.degrees(np.arccos(z))),o)
        return T
    return f
def salkim():   # akasya: sarkan beyaz salkimlar
    from vz_cicek import tomur
    def f(K):
        T=[]
        for c,r,_ in K:
            for i in range(6):
                a=-np.pi/2+rs.uniform(-1.7,1.7); z=rs.uniform(-.35,.45); q=np.sqrt(1-z*z); p=np.array([c[0]+r[0]*1.02*q*np.cos(a),c[1]+r[1]*1.02*q*np.sin(a),c[2]+r[2]*z])
                for j in range(3): T.append(tomur(tuple(p+(.03*np.cos(j*2.2),.03*np.sin(j*2.2),-.10*j)),.075-.012*j,.17,'FFFDF2','F0E8BE',rot('x',172),4))
        return T
    return f
def palmiye():
    T=[tup_(egri([(0,0,-.05),(.10,0,.5),(.06,0,1.1),(-.06,0,1.6)],7),np.linspace(.17,.10,7),8,kap=False,renk='B98A56',mal=1,par=.1)]
    for i in range(5): T.append(simit_((.09*np.sin(i*.9+.3),0,.25+i*.28),.135-.012*i,.022,8,4,renk='9A6E40',mal=1))
    for i in range(11):
        a=360*i/11+rs.uniform(-8,8); e=rs.uniform(8,34)
        T.append(tasi(yap(1.15*rs.uniform(.85,1.1),.23,m=6,k=5,tip='sivri',egim=e,ren='3FA63E',dip='2C7F34',uc='8FD65A',orta='BDEB8A',sark=.62,cuk=-.16,dal=.05,z0=1.60,par=.35),(-.06,0,0),rot('z',a)))
    T+=[kure_((-.06+.12*np.cos(a),.12*np.sin(a)-.04,1.54),.085,7,5,renk='8A5228',mal=1,par=.2) for a in (3.6,4.7,5.8)]; return yaz('agac_palmiye',T,zemin=0,uzak=.7)
def selvi(): T=govdecik(.3,.10,dal=False)+tac_yaprak((0,0,.98),(.40,.40,.86),84,.30,.11,'3E8A3C','6DB34E','2A6230',z0=-.9); return yaz('agac_selvi',T,zemin=0,uzak=.6)
def cali(ad,ren,uc,dip): return yaz(ad,tac_yaprak((0,0,.26),(.56,.52,.42),40,.27,.115,ren,uc,dip,z0=-.15)+tac_yaprak((.42,-.06,.18),(.36,.34,.30),22,.25,.11,ren,uc,dip,z0=-.1)+tac_yaprak((-.42,.02,.17),(.34,.32,.28),20,.25,.11,ren,uc,dip,z0=-.1),zemin=0,uzak=.5)
def cim_(ad,n,boy,r,ren='5FAE34',ren2='A6DD5A',w=.040):
    V=[];N=[];F=[];C=[];W=[]
    for i in range(n):
        a=rs.uniform(0,6.28); q=r*np.sqrt(rs.uniform()); x,y=q*np.cos(a),q*np.sin(a); h=boy*rs.uniform(.6,1.15); b=rs.uniform(0,6.28); e=rs.uniform(.15,.55)*h; o=len(V); c1=R(ren)*rs.uniform(.86,1.08); c2=R(ren2)*rs.uniform(.92,1.06); ww=w*rs.uniform(.8,1.25)
        for t,wk in ((0,1),(.55,.75),(1,0)):
            p=np.array([x+np.cos(b)*e*t*t,y+np.sin(b)*e*t*t,h*(t-.10*t*t)]); 
            for s in ((-1,1) if wk else (0,)): V.append(p+np.array([s*ww*wk,0,0])); N.append(np.array([s*.35,-.45,.85])); C.append(np.append(np.clip(c1*(1-t)+c2*t,0,1),0)); W.append(t*.8)
        F+=[(o,o+1,o+3),(o,o+3,o+2),(o+2,o+3,o+4)]
    N=np.array(N); N/=np.linalg.norm(N,axis=1,keepdims=True); X=P(V,F,N,mal=8,par=.12,C=np.array(C)); return yaz(ad,X[:6]+(np.array(W),),aoyok=True)
def cit():
    L=[]
    for x in np.linspace(-1.29,1.29,7):
        K=np.array([(-.115,0),(.115,0),(.115,.70),(0,.90),(-.115,.70)]); V=[];N=[];F=[]
        for y,s in ((-.04,-1),(.04,1)):
            o=len(V); V+=[(q,y,z) for q,z in K]; N+=[(0,s,0)]*5; f=[(0,1,2),(0,2,3),(0,3,4)]; F+=[(o+a,o+b,o+c) if s<0 else (o+a,o+c,o+b) for a,b,c in f]
        for i in range(5):
            a,b=K[i],K[(i+1)%5]; d=b-a; nn=np.array([d[1],0,-d[0]]); nn/=np.linalg.norm(nn); o=len(V); V+=[(a[0],-.04,a[1]),(b[0],-.04,b[1]),(b[0],.04,b[1]),(a[0],.04,a[1])]; N+=[nn]*4; F+=[(o,o+1,o+2),(o,o+2,o+3)]
        L.append(tasi(P(V,F,N,'FFFFFF',3,.3),(x,0,.02),rot('y',rs.uniform(-2.5,2.5))))
    L+=[duz((0,.075,z),(3.02,.06,.11),renk='F3EEE2',mal=2,par=.3) for z in (.24,.56)]; return yaz('cit',L,zemin=0,uzak=.35)
def esyalar():
    yaz('basamak',[donel_([(.52,0),(.56,.06),(.48,.13),(0,.155)],n=13,sert=75,renk='DCD5C7',mal=1,par=.1)],zemin=0,uzak=.3)
    yaz('tas',[tasi(kure_((0,0,.12),(.34,.27,.20),8,6,renk='BDB5A8',mal=1,par=.08),(0,0,0)),tasi(kure_((.30,-.10,.07),(.16,.14,.11),7,5,renk='CFC7BA',mal=1,par=.08),(0,0,0))],zemin=0,uzak=.3)
    yaz('mantar',[donel_([(.13,0),(.15,.12),(.12,.42)],n=9,renk='FFF4E0',mal=9,par=.2),donel_([(.0,.36),(.42,.36),(.46,.42),(.40,.60),(.22,.74),(0,.78)],n=14,renk='E5382E',mal=5,par=.5)]+[kure_((.30*np.cos(a),.30*np.sin(a),.655),(.065,.065,.03),6,4,renk='FFFFFF',mal=5,par=.4) for a in (.3,1.7,3.0,4.4,5.4)]+[kure_((0,0,.775),(.08,.08,.03),6,4,renk='FFFFFF',mal=5,par=.4)],zemin=0,uzak=.4)
    yaz('bal_kavanoz',[donel_([(0,0),(.40,0),(.50,.08),(.52,.50),(.42,.72),(.36,.78),(.36,.84)],n=16,sert=50,renk='F9A514',mal=5,par=.92),donel_([(.42,.80),(.47,.82),(.47,.90),(.40,1.0),(0,1.04)],n=16,renk='F4E6C4',mal=4,par=.1),simit_((0,0,.80),.41,.035,14,5,renk='A9672E',mal=2,par=.3),kutu_((0,-.51,.36),(.42,.04,.30),.02,renk='FFF6DE',mal=5,par=.3)]+[tup_([(.46*np.cos(a),.46*np.sin(a),.86),(.54*np.cos(a),.54*np.sin(a),.72)],.03,4,renk='F4E6C4',mal=4) for a in np.linspace(0,6.28,11,endpoint=False)],zemin=0,uzak=.5)
    yaz('sulama',[donel_([(0,0),(.34,0),(.38,.05),(.36,.55),(.38,.60),(.33,.60),(.31,.52),(0,.50)],n=16,renk='3FA9E0',mal=5,par=.55),tup_([(.30,0,.18),(.62,0,.44),(.86,0,.74)],np.array([.08,.06,.05]),6,renk='3FA9E0',mal=5,par=.55),tasi(donel_([(0,0),(.05,0),(.15,.10),(.15,.13),(0,.14)],n=10,renk='7CCBF2',mal=5,par=.5),(.86,0,.74),rot('y',48)),tup_(egri([(-.30,0,.50),(-.62,0,.62),(-.66,0,.28),(-.36,0,.12)],8),.045,5,renk='2E8CC4',mal=5,par=.5),tup_(egri([(.18,0,.58),(0,0,.98),(-.24,0,.58)],8),.045,5,renk='2E8CC4',mal=5,par=.5)],zemin=0,uzak=.5)
    yaz('ugur',[kure_((0,0,.12),(.20,.24,.16),10,7,renk='E8332A',mal=5,par=.75),kure_((0,-.22,.11),(.12,.10,.10),8,6,renk='1E1512',mal=5,par=.6),duz((0,.02,.275),(.012,.36,.02),renk='1E1512',mal=5)]+[kure_((s*x,y,z),(.045,.045,.02),6,4,renk='1E1512',mal=5,par=.5) for s in (1,-1) for x,y,z in ((.09,-.06,.255),(.11,.10,.235))]+[kure_((s*.05,-.30,.15),(.03,.02,.03),6,4,renk='FFFFFF',mal=5,par=.6) for s in (1,-1)],zemin=0,uzak=.2)
    # fener: ahsap direk, asili cam fener (gece yanar)
    yaz('fener',[duz((0,0,.72),(.09,.09,1.44),renk='9A6334',mal=3),duz((.17,0,1.38),(.42,.07,.07),renk='9A6334',mal=2),tup_([(.33,0,1.36),(.33,0,1.24)],.015,4,kap=False,renk='4A3A2A',mal=6),donel_([(0,1.25),(.15,1.18),(.13,1.16)],(.33,0,0),8,renk='6A4A30',mal=6,par=.6),donel_([(.10,.92),(.135,1.0),(.11,1.16)],(.33,0,0),8,renk='FFE28A',mal=11,par=.85),donel_([(0,.88),(.12,.88),(.12,.93),(.09,.94)],(.33,0,0),8,renk='6A4A30',mal=6,par=.6)]+tasik(yapraklar(4,.24,.07,egim=48,m=2,k=2),(0,0,0)),zemin=0,uzak=.4)
    # bal ficisi + musluk + damla
    yaz('fici',[donel_([(.40,0),(.50,.22),(.53,.46),(.50,.70),(.40,.92),(.36,.92),(.36,.86),(0,.86)],n=16,renk='B9763C',mal=3,par=.3),kubbe(.35,.06,.85,14,2,'FFAE1C',None,5,.92)]+[simit_((0,0,z),r,.028,16,4,renk='8E9299',mal=6,par=.6) for z,r in ((.16,.49),(.76,.49))]+[tup_([(0,-.50,.26),(0,-.64,.26)],.045,6,renk='C9A24A',mal=6,par=.7),okta((0,-.63,.12),.05,'FFB21A',5,.92,1.7)],zemin=0,uzak=.5)
    # el arabasi (icine bolgenin cicegi konur)
    yaz('araba',[kutu_((0,.05,.44),(.70,.90,.34),.05,renk='D8874A',mal=2,par=.3,ust=(1.16,1.10)),duz((0,.05,.59),(.70,.90,.05),renk='6A4326',mal=1),tasi(simit_((0,0,0),.19,.05,14,5,renk='5A3A20',mal=5,par=.3),(0,-.62,.20),rot('y',90)),duz((0,-.62,.20),(.05,.30,.05),renk='C9A24A',mal=6,par=.5)]+[tup_([(s*.30,-.62,.22),(s*.32,.2,.40),(s*.36,.98,.58)],.032,5,renk='A9713A',mal=3) for s in (1,-1)]+[duz((s*.28,.42,.16),(.06,.06,.32),renk='A9713A',mal=3) for s in (1,-1)],zemin=0,uzak=.5)
    # gol: tas cevre, su, nilufer
    T=[]; n=13
    for i in range(n): a=2*np.pi*i/n; o=rs.uniform(.17,.24); T.append(kure_((1.02*np.cos(a),.74*np.sin(a),.05),(o,o*.85,.13),7,5,renk=('CFC7BA','BDB5A8','DDD5C8')[i%3],mal=1,par=.1))
    t=np.linspace(0,2*np.pi,22,endpoint=False); T.append(P([(1.0*np.cos(a),.72*np.sin(a),.05) for a in t]+[(0,0,.05)],[(i,(i+1)%22,22) for i in range(22)],[(0,0,1)]*23,'4FB8E0',5,.95))
    for x,y,o in ((-.35,.10,.22),(.20,-.18,.26),(.52,.18,.17)): q=np.linspace(.35,5.93,12); T.append(P([(x+o*np.cos(a),y+o*.92*np.sin(a),.075) for a in q]+[(x,y,.07)],[(i,i+1,12) for i in range(11)],[(0,0,1)]*13,'4C9E3A',8,.3))
    T+=tasik(HEP['zambak'](1) if 'zambak' in HEP else HEP['kiraz'](1),(.20,-.18,.10),None,.20); yaz('gol',T,zemin=None,uzak=.3)
    yaz('kelebek',[p[:6]+(np.clip(np.abs(p[0][:,0])/.5,0,1),) for p in [yap(.52,.30,m=2,k=3,tip='genis',egim=0,don=-62,ren='FFFFFF',dip='FFD23C',uc='FFFFFF',yuv=.2),yap(.52,.30,m=2,k=3,tip='genis',egim=0,don=62,ren='FFFFFF',dip='FFD23C',uc='FFFFFF',yuv=.2),yap(.38,.24,m=2,k=3,tip='genis',egim=0,don=-128,ren='FFFFFF',dip='FFD23C',yuv=.2),yap(.38,.24,m=2,k=3,tip='genis',egim=0,don=128,ren='FFFFFF',dip='FFD23C',yuv=.2),kure_((0,0,.02),(.035,.20,.035),5,5,renk='3A2418',mal=5)]],aoyok=True)
def yer_yaprak(): return yaz('yer_yaprak',[tasi(yap(.5,.20,m=2,k=2,tip='damla',egim=6,ren='FFFFFF',uc='FFFFFF',sark=.1),(0,-.25,.02))],aoyok=True)
def maskeli(ad):   # yer yapragi ton ile boyansin
    pass
def uret():
    agac('agac_yesil','4C9E34','8ACB48','2F6E26'); agac('agac_ihlamur','7DB83A','C2E060','4E8A2A',cicekli('ihlamur',.24,5)); agac('agac_kestane','D98A2E','F2BC48','8E4E1E',h=1.0,w=.16); agac('agac_akasya','6FBF4A','B4E47A','3E8A30',salkim()); agac('agac_kiraz','FFB6CF','FFE0EA','D97A9E',yp='genis',L=.28,w=.15,n=(84,54,54)); agac('agac_portakal','3F9434','7CC244','2A6A26',meyve('FF9320',.115,6)); palmiye(); selvi()
    cali('cali_yesil','55A636','93D350','35782A'); cali('cali_koyu','3E8F3C','74BE50','2A6A2E'); cali('cali_acik','86BC3E','C6E46A','5A8E2E')
    cim_('ot',9,.30,.20); cim_('ot2',6,.20,.16,'6CBB3C','B6E668'); cit(); esyalar(); yer_yaprak()
if __name__=='__main__': uret()
