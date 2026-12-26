# Esyalar, ikinci takim: mutfak ve cocuk odasi
from mg_esya import *
def yan_(P,w,r,seg=3,**k): x=levha(P,w,r,seg,**k); return x.don(np.array([[0,0,1],[1,0,0],[0,1,0]],float)).yer(-w/2,0,0)
def halkap(L,x=0,y=0,z=0): return [q.yer(x,y,z) for q in L]
# ---------------- mutfak ----------------
def kupa():
    L=[donel([(.0,0),(.38,0),(.43,.03),(.45,.10),(.46,.86),(.455,.90),(.42,.90),(.40,.86),(.39,.70)],32,renk='FFFFFF',ton=1.,mal=SERAMIK,par=.80),donel([(.395,.72),(.0,.73)],26,renk='7A4A2B',par=.6),simit(.437,.026,32,6,renk='FFF3DC',mal=SERAMIK,par=.8).yer(0,0,.90)]
    L.append(boru(egri([(.42,0,.74),(.66,0,.76),(.76,0,.52),(.66,0,.26),(.42,0,.24)],18),.070,9,renk='FFFFFF',ton=1.,mal=SERAMIK,par=.8)); K_=[]
    for s in (1,-1): K_.append(kure(.105,.035,.105,12,8,renk='FFF3DC',mal=SERAMIK,par=.7).yer(s*.075,-.445,.53))
    P=[(-.165,.06),(0,-.17),(.165,.06)]; K_.append(levha([(-.170,.035),(0,-.175),(.170,.035),(.0,.09)],.05,.015,1,renk='FFF3DC',mal=SERAMIK,par=.7).don('x',90).yer(0,-.430,.475)); return L+K_
def cezve():
    L=[donel([(.0,0),(.42,0),(.50,.05),(.52,.16),(.42,.42),(.36,.54),(.40,.64),(.46,.72),(.44,.735),(.37,.65),(.33,.54),(.38,.42),(.0,.40)],34,renk='E08A4A',mal=METAL,par=.72),donel([(.345,.52),(.0,.525)],24,renk='6B3E22',par=.4),simit(.445,.022,34,6,renk='F2B57A',mal=METAL,par=.8).yer(0,0,.725)]
    for z in (.20,.30): L.append(simit(.515 if z<.25 else .475,.014,34,5,renk='B9642E',mal=METAL,par=.6).yer(0,0,z))
    L.append(boru([(.38,0,.60),(.62,0,.70)],.045,8,renk='D9A640',mal=METAL,par=.7)); L.append(boru([(.58,0,.685),(1.30,0,.92)],[.060,.085],9,renk='8A4F2A',mal=AHSAP,par=.5)); L.append(kure(.095,nu=10,nv=7,renk='D9A640',mal=METAL,par=.7).yer(1.32,0,.925)); return L
def demlik():
    L=[kure(.62,.62,.50,28,14,renk='FFFFFF',ton=1.,mal=SERAMIK,par=.85).yer(0,0,.52),donel([(.0,0),(.36,0),(.40,.06)],24,renk='FFFFFF',ton=1.,mal=SERAMIK,par=.8),donel([(.36,.93),(.37,.97),(.28,1.05),(.0,1.10)],26,renk='FFFFFF',ton=1.,mal=SERAMIK,par=.85),simit(.365,.026,28,6,renk='F2EFE6',mal=METAL,par=.8).yer(0,0,.95),kure(.09,nu=12,nv=8,renk='2E2A38',par=.8).yer(0,0,1.17)]
    L.append(boru(egri([(.50,0,.40),(.80,0,.52),(.94,0,.80),(1.12,0,.92)],16),np.linspace(.135,.060,16),10,renk='FFFFFF',ton=1.,mal=SERAMIK,par=.85)); L.append(boru(egri([(-.52,0,.78),(-.88,0,.86),(-.98,0,.56),(-.82,0,.28),(-.55,0,.32)],18),.060,8,renk='2E2A38',par=.6))
    for i in range(9):
        for b in (1.18,1.72): a=i*2*np.pi/9+(b>1.5)*.35; L.append(kure(.058,.058,.018,8,5,renk='FFF3DC',mal=SERAMIK,par=.8).don('y',math.degrees(b)).don('z',math.degrees(a)).yer(.625*math.sin(b)*math.cos(a),.625*math.sin(b)*math.sin(a),.52+.505*math.cos(b)))
    return L
def limon():
    f=lambda A,B:np.stack([.50*np.sin(B)*np.cos(A),.50*np.sin(B)*np.sin(A),(.60*np.cos(B)+.13*np.sign(np.cos(B))*np.abs(np.cos(B))**14)],-1)
    g=yuzey(f,24,18,(0,2*np.pi),(0,np.pi),ku=True,ters=True,renk='FFD633',mal=LASTIK,par=.55); return birles([g,boru([(0,0,.70),(.02,0,.80)],.035,6,renk='7A5A2E',mal=AHSAP),kure(.24,.10,.028,12,6,renk='4DB06A',mal=YAPRAK,par=.4).don('y',-24).yer(.24,0,.84)]).don('x',62)
def domates():
    f=lambda A,B:np.stack([.62*np.sin(B)**.92*(1+.045*np.cos(5*A)*np.sin(B))*np.cos(A),.62*np.sin(B)**.92*(1+.045*np.cos(5*A)*np.sin(B))*np.sin(A),.47*np.cos(B)-.10*np.exp(-(B/.30)**2)],-1); L=[yuzey(f,40,16,(0,2*np.pi),(1e-3,np.pi),ku=True,ters=True,renk='F0402C',par=.85).yer(0,0,.47)]
    for i in range(6): L.append(kure(.20,.055,.022,10,5,renk='3F9C52',mal=YAPRAK,par=.3).don('y',14).yer(.17,0,0).don('z',i*60+12).yer(0,0,.885))
    L.append(boru(egri([(0,0,.84),(.01,0,.96),(.06,0,1.05)],6),.036,7,renk='3F8A48',mal=YAPRAK)); return L
def muz():
    L=[]
    for i,a in enumerate((-30,0,30)):
        P=egri([(0,0,0),(.10,.26,-.05),(.10,.72,.02),(-.06,1.12,.22),(-.12,1.26,.32)],22); r=np.interp(np.linspace(0,1,22),[0,.08,.25,.6,.88,.96,1],[.060,.075,.175,.185,.120,.062,.055]); L.append(boru(P,r,8,renk='FFD23E',mal=LASTIK,par=.45,bant=[(0,.06,'8A6A2E'),(.06,.90,'FFD23E'),(.90,1,'6B5226')]).don('z',a).yer(0,0,.18))
    L.append(kure(.13,.12,.10,10,7,renk='8A6A2E',mal=AHSAP).yer(0,0,.18)); return L
def simit_():
    n=56; a=np.linspace(0,2*np.pi,n,endpoint=False); L=[]
    for f in (0,np.pi): P=np.column_stack([np.cos(a)*(.56+.085*np.cos(a*7+f)),np.sin(a)*(.56+.085*np.cos(a*7+f)),.17+.075*np.sin(a*7+f)]); L.append(boru(P,.135,8,kap=True,up=(0,0,1),renk='C9742E',mal=LASTIK,par=.42))
    r=np.random.RandomState(4)
    for i in range(78): b=r.uniform(0,2*np.pi); q=r.uniform(-.17,.17); L.append(kure(.034,.020,.012,5,4,renk='FFE9BF',par=.3).don('z',r.uniform(0,360)).yer(math.cos(b)*(.56+q),math.sin(b)*(.56+q),.17+math.sqrt(max(.045-q*q,0))+.075))
    return L
def sut():
    b=.40; h=1.02; L=[etiket(kutu(2*b,2*b,h,.03,1,renk='FFFFFF',mal=KAGIT,par=.35),3,at('sut'),mal=KAGIT).yer(0,0,h/2)]; k=etiket(kutu(2*b,2*b,h,.03,1,renk='FFFFFF',mal=KAGIT,par=.35),2,at('sut'),mal=KAGIT); L[0]=birles([L[0]]); t=.34
    V=[(-b,-b,h),(b,-b,h),(b,b,h),(-b,b,h),(-b,0,h+t),(b,0,h+t)]; F=[(0,1,5),(0,5,4),(2,3,4),(2,4,5),(1,2,5),(3,0,4)]; L.append(O(np.array([V[i] for f in F for i in f]),[(3*i,3*i+1,3*i+2) for i in range(6)],np.concatenate([np.tile(np.cross(np.subtract(V[f[1]],V[f[0]]),np.subtract(V[f[2]],V[f[0]]))/np.linalg.norm(np.cross(np.subtract(V[f[1]],V[f[0]]),np.subtract(V[f[2]],V[f[0]]))),(3,1)) for f in F]),'3C7DD9',KAGIT,.35)); L.append(kutu(2*b,.06,.20,.02,1,renk='FFFFFF',mal=KAGIT,par=.35).yer(0,0,h+t+.07)); L.append(donel([(.12,0),(.12,.10),(.0,.105)],16,renk=KIR,par=.6).don('x',36).yer(.12,-.24,h+.13)); return L
def kavanoz():
    L=[donel([(.0,0),(.42,0),(.48,.04),(.49,.12),(.49,.74),(.44,.84),(.40,.88)],32,renk='FFFFFF',ton=1.,mal=SERAMIK,par=.92),donel([(.495,.24),(.497,.24),(.497,.62),(.495,.62)],32,uvb={1:at('recel')},renk='FFFFFF',mal=KAGIT,par=.3)]; L.append(donel([(.44,.88),(.46,.90),(.46,1.00),(.42,1.04),(.0,1.06)],30,renk='FFF3DC',mal=KUMAS,par=.15)); n=48
    L.append(yuzey(lambda U,V:np.stack([np.cos(U)*(.46+.16*V+.035*V*np.cos(U*9)),np.sin(U)*(.46+.16*V+.035*V*np.cos(U*9)),1.0-.22*V**1.5],-1),n,4,(0,2*np.pi),(0,1),ku=True,ters=True,renk='FFFFFF',ton=1.,mal=KUMAS,par=.12)); L.append(simit(.475,.030,30,6,renk='E9C48A',mal=HASIR).yer(0,0,.93)); return L
def tava():
    L=[donel([(.0,0),(.58,0),(.68,.05),(.78,.24),(.80,.27),(.76,.27),(.66,.08),(.56,.045),(.0,.045)],38,renk='3A3A48',par=.55),simit(.785,.022,38,6,renk='8A8FA3',mal=METAL,par=.7).yer(0,0,.262)]; L.append(boru([(.74,0,.20),(.98,0,.28)],.055,8,renk='C9CDD9',mal=METAL,par=.7)); L.append(boru([(.94,0,.27),(1.62,0,.40)],[.075,.095],9,yas=.75,up=(0,0,1),renk='FFFFFF',ton=1.,par=.55)); L.append(kure(.34,.30,.035,24,6,renk='FFFFFF',par=.6).yer(-.04,.03,.055)); L.append(kure(.145,.145,.10,16,8,renk='FFB72E',par=.85).yer(.02,.06,.085)); return L
def merdane():
    L=[donel([(.0,-.62),(.17,-.62),(.20,-.58),(.20,.58),(.17,.62),(.0,.62)],20,renk='E9B878',mal=AHSAP,par=.4)]
    for s in (1,-1): L.append(donel([(.0,0),(.06,0),(.06,.10),(.095,.16),(.10,.30),(.06,.38),(.0,.40)],14,renk='FFFFFF',ton=1.,par=.5).yer(0,0,.62) if s>0 else donel([(.0,0),(.06,0),(.06,.10),(.095,.16),(.10,.30),(.06,.38),(.0,.40)],14,renk='FFFFFF',ton=1.,par=.5).don('x',180).yer(0,0,-.62))
    return birles(L).don('x',90).yer(0,0,.20)
def karpuz():
    R=.86; n=20; L=[]; w=.36
    def dilim(r0,r1,q,w1,m=LASTIK,par=.35):
        a=np.linspace(np.pi,2*np.pi,n); P=np.concatenate([np.column_stack([np.cos(a)*r1,np.sin(a)*r1]),np.column_stack([np.cos(a[::-1])*r0,np.sin(a[::-1])*r0])]) if r0>0 else np.column_stack([np.cos(a)*r1,np.sin(a)*r1]); return levha(P,w1,.025 if r0>0 else .05,2,renk=q,mal=m,par=par).yer(0,0,-w1/2)
    L=[dilim(0,.74,'F2453C',w),dilim(.72,.79,'FFF6DC',w),dilim(.78,.86,'35965A',w+.01)]
    for i in range(9): a=np.pi+(.35+i*.31); r=(.34,.52,.60)[i%3]; [L.append(kure(.032,.050,.016,7,4,renk='3A2A2E',par=.7).don('z',math.degrees(a)+90).yer(math.cos(a)*r,math.sin(a)*r,s*w/2)) for s in (1,-1)]
    return birles(L).don('x',90).yer(0,0,.80)
def havuc():
    f=lambda A,B:np.stack([(.27*np.minimum(1,(1-B)*3.2+.12)**.8*np.where(B<.12,np.sqrt(np.clip(B/.12,0,1)),1)*(1-.45*B)+.008*np.sin(B*60)*(B>.1))*np.cos(A),(.27*np.minimum(1,(1-B)*3.2+.12)**.8*np.where(B<.12,np.sqrt(np.clip(B/.12,0,1)),1)*(1-.45*B)+.008*np.sin(B*60)*(B>.1))*np.sin(A),-B*1.35],-1); L=[yuzey(f,18,26,(0,2*np.pi),(0,1),ku=True,ters=True,renk='FF8A2B',mal=LASTIK,par=.40)]
    for i in range(7): a=i*2*np.pi/7; P=egri([(0,0,-.03),(math.cos(a)*.08,math.sin(a)*.08,.22),(math.cos(a)*.24,math.sin(a)*.24,.46)],8); L.append(boru(P,[.030,.034,.040,.050,.060,.066,.060,.030],6,renk='46A65A' if i%2 else '5FBE6B',mal=YAPRAK,par=.3))
    return birles(L).don('x',-90).yer(0,.35,.27)
def tabak():
    L=[donel([(.0,0),(.44,0),(.48,.03),(.62,.07),(.82,.15),(.84,.175),(.80,.18),(.60,.105),(.46,.07),(.0,.065)],40,renk='FFFFFF',mal=SERAMIK,par=.88),donel([(.605,.112),(.77,.172)],40,renk='FFFFFF',ton=1.,mal=SERAMIK,par=.85).yer(0,0,.004)]
    for i in range(12): a=i*np.pi/6; L.append(kure(.052,.030,.016,8,5,renk='FFF3DC',mal=SERAMIK,par=.8).don('z',math.degrees(a)).yer(math.cos(a)*.70,math.sin(a)*.70,.150))
    for i in range(6): a=i*np.pi/3; L.append(kure(.115,.060,.012,10,5,renk='FFFFFF',ton=1.,mal=SERAMIK,par=.8).don('z',math.degrees(a)).yer(math.cos(a)*.17,math.sin(a)*.17,.068))
    L.append(kure(.065,.065,.018,10,5,renk=HAR,mal=SERAMIK,par=.8).yer(0,0,.070)); return L
def kek():
    L=[donel([(.0,0),(.33,0),(.35,.02),(.46,.46),(.0,.46)],30,renk='FFFFFF',ton=1.,mal=KAGIT,par=.2)]
    for i in range(18): a=i*2*np.pi/18; L.append(boru([(math.cos(a)*.345,math.sin(a)*.345,.02),(math.cos(a)*.465,math.sin(a)*.465,.46)],.026,5,renk='FFF3DC',mal=KAGIT,par=.2))
    for R0,z,r in ((.36,.52,.155),(.24,.70,.14),(.11,.86,.12)): L.append(simit(R0,r,26,9,renk='FFD9E4',par=.45).yer(0,0,z)); 
    L.append(kure(.13,.13,.13,12,8,renk='FFD9E4',par=.45).yer(0,0,.98)); L.append(kure(.125,nu=14,nv=9,renk='E8362C',par=.9).yer(0,0,1.10)); L.append(boru(egri([(0,0,1.18),(.03,0,1.30),(.12,0,1.38)],6),.018,5,renk='5A8A3E')); r=np.random.RandomState(6)
    for i in range(16): a=r.uniform(0,6.28); b=r.uniform(.45,1.25); z=.52+(1-b)*.30+.10; R0=.10+b*.26; L.append(kure(.040,.014,.014,5,4,renk=[HAR,'3C7DD9','35A67C',KIR][i%4],par=.5).don('z',r.uniform(0,360)).yer(math.cos(a)*(R0+.06),math.sin(a)*(R0+.06),z+.08))
    return L
# ---------------- cocuk odasi ----------------
def blok():
    L=[kutu(1.12,1.12,.62,.06,2,renk='FFFFFF',ton=1.,par=.80).yer(0,0,.31)]
    for x in (-.27,.27):
        for y in (-.27,.27): L.append(donel([(.175,0),(.175,.13),(.155,.155),(.0,.16)],20,renk='FFFFFF',ton=1.,par=.80).yer(x,y,.61))
    return L
def robot():
    L=[kutu(.78,.52,.72,.10,3,renk='FFFFFF',ton=1.,par=.65).yer(0,0,.62),kutu(.66,.48,.50,.12,3,renk='E9EDF2',mal=METAL,par=.55).yer(0,0,1.28),kutu(.50,.06,.24,.06,2,renk='2B3A55',par=.8).yer(0,-.235,1.30)]
    for s in (1,-1): L.append(kure(.066,.03,.066,10,7,renk='7CF0E0',mal=ISIK).yer(s*.12,-.272,1.31)); L.append(boru([(s*.40,0,.84),(s*.58,-.06,.62),(s*.58,-.20,.42)],.085,8,renk='C3CAD6',mal=METAL,par=.55)); L.append(kure(.12,nu=10,nv=7,renk='FFFFFF',ton=1.,par=.6).yer(s*.58,-.22,.38)); L.append(boru([(s*.20,0,.30),(s*.20,0,.10)],.10,8,renk='C3CAD6',mal=METAL,par=.55)); L.append(kutu(.28,.42,.16,.06,2,renk='FFFFFF',ton=1.,par=.6).yer(s*.21,-.05,.08)); L.append(donel([(.0,0),(.085,0),(.085,.06),(.0,.065)],14,renk=HAR,par=.6).don('y',s*90).yer(s*.33,0,1.28))
    L.append(boru([(0,0,1.50),(0,0,1.68)],.028,6,renk='8A8FA3',mal=METAL)); L.append(kure(.075,nu=10,nv=7,renk=KIR,par=.8).yer(0,0,1.71)); [L.append(kure(.055,.03,.055,10,6,renk=q,par=.7).yer((i-1)*.18,-.265,.80)) for i,q in enumerate((KIR,HAR,'35A67C'))]; L.append(kutu(.44,.03,.16,.03,1,renk='FFF3DC',par=.4).yer(0,-.262,.55)); return L
def ucak():
    P=egri([(0,-.92,.40),(0,-.70,.40),(0,-.20,.42),(0,.40,.44),(0,.92,.54)],30); r=np.interp(np.linspace(0,1,30),[0,.05,.16,.45,.75,1],[.10,.20,.27,.27,.19,.07]); L=[boru(P,r,16,renk='FFF6E6',par=.75,bant=[(0,.10,'FFFFFF',1.),(.10,.72,'FFF6E6',0.),(.72,1,'FFFFFF',1.)])]
    kan=[(-1.0,-.02),(-.98,-.20),(-.80,-.26),(.80,-.26),(.98,-.20),(1.0,-.02),(.80,.10),(-.80,.10)]; L.append(levha(kan,.085,.04,2,renk='FFFFFF',ton=1.,par=.7).yer(0,-.02,.33)); L.append(levha([(-.42,.0),(-.40,-.14),(.40,-.14),(.42,.0),(.30,.10),(-.30,.10)],.06,.028,2,renk='FFFFFF',ton=1.,par=.7).yer(0,.78,.52)); L.append(yan_([(.62,.52),(.94,.56),(.98,.92),(.84,.94)],.06,.028,2,renk='FFFFFF',ton=1.,par=.7))
    L.append(kure(.165,.26,.14,14,9,renk='9FD8EE',mal=SERAMIK,par=.95).yer(0,-.36,.62)); L.append(kure(.085,.09,.085,12,8,renk=HAR,par=.7).yer(0,-.97,.40))
    for i in (0,1): L.append(kure(.055,.018,.36,8,8,renk='7A4A2B',mal=AHSAP,par=.5).don('y',i*90+20).yer(0,-.96,.40))
    for s in (1,-1): L.append(simit(.10,.055,14,7,renk='34323E',mal=LASTIK).don('y',90).yer(s*.24,-.30,.10)); L.append(boru([(s*.12,-.28,.24),(s*.24,-.30,.10)],.026,6,renk='8A8FA3',mal=METAL))
    return L
def dino():
    f=lambda p: bir(bir(bir(bir(elips(p,(0,.10,.52),(.33,.46,.36)),koni(p,(0,-.18,.70),(0,-.40,1.18),.20,.15),.10),elips(p,(0,-.56,1.24),(.19,.29,.18)),.08),koni(p,(0,.44,.46),(0,1.02,.24),.20,.045),.12),np.minimum(np.minimum(koni(p,(-.19,-.12,.30),(-.21,-.16,.06),.13,.12),koni(p,(.19,-.12,.30),(.21,-.16,.06),.13,.12)),np.minimum(koni(p,(-.19,.32,.30),(-.21,.32,.06),.14,.125),koni(p,(.19,.32,.30),(.21,.32,.06),.14,.125))),.06)
    def boya(V,N): C=np.tile(np.array([1,1,1,1.]),(len(V),1)); m=(N[:,2]<-.15)&(np.abs(V[:,0])<.24)&(V[:,2]>.10)|((np.abs(V[:,0])<.17)&(N[:,1]<-.55)&(V[:,2]<.98)&(V[:,2]>.30)&(V[:,1]<-.05)); C[m]=np.append(rgb('FFF0C8'),0); return C
    L=[govde(f,(-.45,-.95,-.10),(.45,1.15,1.50),.036,hedef=3000,mal=LASTIK,par=.38).boya(boya)]
    for i,(y,z,s) in enumerate(((-.36,1.36,.8),(-.22,1.12,.95),(-.05,.95,1.1),(.18,.90,1.1),(.42,.78,1.0),(.64,.58,.8),(.82,.44,.6))): L.append(donel([(.10*s,0),(.0,.20*s)],8,renk=HAR,mal=LASTIK,par=.4).olc(.45,1,1).don('x',(24,38,14,-8,-28,-36,-30)[i]).yer(0,y,z-.03))
    for s in (1,-1): L.append(kure(.042,.05,.055,9,7,renk='2A2130',par=.9).yer(s*.150,-.60,1.33)); L.append(kure(.014,nu=5,nv=4,renk='FFFFFF',mal=ISIK).yer(s*.178,-.635,1.355)); L.append(kure(.020,.012,.016,6,4,renk='2A2130').yer(s*.06,-.845,1.27))
    L.append(boru(egri([(-.13,-.74,1.155),(0,-.80,1.120),(.13,-.74,1.155)],9),.013,5,renk='2A2130')); return L
def topac():
    L=[donel([(.0,0),(.05,.05),(.10,.16),(.56,.60,'FFF3DC'),(.62,.70,'FFFFFF',None,None,1.),(.60,.80,HAR),(.44,.92,'FFFFFF',None,None,1.),(.18,1.0,'FFF3DC'),(.0,1.02)],36,renk='FFFFFF',ton=1.,par=.78)]; L.append(donel([(.06,1.0),(.055,1.22),(.10,1.26),(.10,1.34),(.0,1.37)],14,renk='7A4A2B',mal=AHSAP,par=.5)); L.append(kure(.055,nu=8,nv=6,renk='D9A640',mal=METAL,par=.8).yer(0,0,.03)); return L
def ordek():
    f=lambda p: bir(bir(elips(p,(0,.06,.40),(.46,.56,.38)),elips(p,(0,-.26,.98),(.33,.33,.32)),.10),koni(p,(0,.50,.52),(0,.74,.80),.15,.05),.10); L=[govde(f,(-.6,-.75,-.05),(.6,.95,1.40),.040,hedef=2200,renk='FFD02E',mal=LASTIK,par=.72)]
    for s in (1,-1): L.append(kure(.10,.30,.19,12,8,renk='FFBE1E',mal=LASTIK,par=.65).don('x',-18).yer(s*.43,.12,.48)); L.append(kure(.052,.045,.070,10,7,renk='2A2130',par=.92).yer(s*.150,-.545,1.06)); L.append(kure(.018,nu=5,nv=4,renk='FFFFFF',mal=ISIK).yer(s*.150-.012,-.590,1.085))
    L.append(kure(.17,.17,.050,14,7,renk='FF7A2B',mal=LASTIK,par=.6).yer(0,-.60,.945)); L.append(kure(.14,.13,.040,14,7,renk='E8621E',mal=LASTIK,par=.6).yer(0,-.58,.895)); L.append(boru(egri([(0,-.20,1.27),(.03,-.16,1.38),(.10,-.12,1.40)],6),.040,6,renk='FFD02E',mal=LASTIK)); return L
def pastel():
    L=[donel([(.0,-.80),(.045,-.78),(.075,-.70),(.17,-.52),(.20,-.50)],20,renk='FFFFFF',ton=1.,mal=LASTIK,par=.35),donel([(.20,-.50),(.20,-.40)],20,renk='FFFFFF',ton=1.,mal=LASTIK,par=.35),donel([(.208,-.40),(.208,.62)],20,renk='FFFFFF',ton=1.,mal=KAGIT,par=.30),donel([(.20,.62),(.20,.74),(.17,.76),(.0,.76)],20,renk='FFFFFF',ton=1.,mal=LASTIK,par=.35)]
    for z in (-.36,-.30,.52,.58): L.append(donel([(.212,z-.012),(.212,z+.012)],20,renk='2B2A4C',mal=KAGIT,par=.3))
    L.append(donel([(.212,-.18),(.212,.40)],20,renk='FFF3DC',mal=KAGIT,par=.3,yay=(200,340))); return birles(L).don('x',90).yer(0,0,.20)
def tren():
    L=[kutu(.74,1.50,.16,.05,2,renk='2B3A67',par=.5).yer(0,0,.28),donel([(.0,-.42),(.26,-.42),(.30,-.38),(.30,.34),(.0,.34)],26,renk='FFFFFF',ton=1.,par=.75).don('x',90).yer(0,-.24,.66),kutu(.70,.56,.84,.07,2,renk='FFFFFF',ton=1.,par=.7).yer(0,.42,.78),kutu(.84,.72,.10,.045,2,renk='2B3A67',par=.6).yer(0,.42,1.24)]
    L.append(donel([(.10,0),(.10,.22),(.17,.32),(.17,.40),(.12,.40),(.11,.30)],18,renk=HAR,mal=METAL,par=.7).yer(0,-.46,.92)); L.append(kure(.11,.11,.10,12,8,renk=HAR,mal=METAL,par=.75).yer(0,-.12,.97)); L.append(kure(.095,.05,.095,12,8,renk='FFF1B8',mal=ISIK).yer(0,-.655,.72)); L.append(simit(.105,.022,18,6,renk=HAR,mal=METAL,par=.7).don('x',90).yer(0,-.65,.72))
    for s in (1,-1): L.append(kutu(.02,.30,.30,.02,1,renk='BFE6F2',mal=SERAMIK,par=.9).yer(s*.352,.42,.94)); [L.append(birles([donel([(.0,-.05),(.17,-.05),(.19,-.03),(.19,.03),(.17,.05),(.0,.05)],18,renk=KIR,par=.6),donel([(.07,.05),(.06,.075),(.0,.08)],12,renk=HAR,mal=METAL)]).don('y',s*90).yer(s*.40,y,.20)) for y in (-.46,0,.46)]
    L.append(kutu(.44,.03,.30,.02,1,renk='BFE6F2',mal=SERAMIK,par=.9).yer(0,.132,.96)); L.append(levha([(-.34,0),(.34,0),(.22,.22),(-.22,.22)],.10,.03,1,renk=KIR,par=.5).don('x',62).yer(0,-.76,.10)); return L
def roket():
    L=[donel([(.0,.20),(.22,.20),(.30,.34),(.34,.62),(.33,.98),(.24,1.32,'FFFFFF',None,None,1.),(.12,1.54,'FFFFFF',None,None,1.),(.0,1.66)],28,renk='FFF6E6',par=.75),simit(.335,.024,28,6,renk=HAR,mal=METAL,par=.7).yer(0,0,.42)]; L.append(donel([(.0,.06),(.17,.06),(.21,.20),(.0,.21)],20,renk='5A6078',mal=METAL,par=.6))
    L.append(birles([simit(.13,.032,20,7,renk='FFFFFF',ton=1.,par=.7),kure(.12,.12,.03,16,6,renk='7CCBE8',mal=SERAMIK,par=.95)]).don('x',90).yer(0,-.325,.92))
    for i in range(4): L.append(yan_([(.26,.52),(.62,.16),(.64,-.02),(.52,0),(.24,.20)],.075,.032,2,renk='FFFFFF',ton=1.,par=.7).don('z',i*90+45))
    L.append(donel([(.0,-.30),(.05,-.20),(.13,-.02),(.10,.06),(.0,.07)],14,renk='FFB72E',mal=ISIK)); return birles(L).yer(0,0,.30)
ESYA2={'kupa':kupa,'cezve':cezve,'demlik':demlik,'limon':limon,'domates':domates,'muz':muz,'simit':simit_,'sut':sut,'kavanoz':kavanoz,'tava':tava,'merdane':merdane,'karpuz':karpuz,'havuc':havuc,'tabak':tabak,'kek':kek,'blok':blok,'robot':robot,'ucak':ucak,'dino':dino,'topac':topac,'ordek':ordek,'pastel':pastel,'tren':tren,'roket':roket}
if __name__=='__main__':
    for ad in (sys.argv[1:] or ESYA2): yaz(ad,ESYA2[ad](),CIK,None,.55,orta=True)
