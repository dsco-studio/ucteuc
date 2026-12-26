# Esyalar, ucuncu takim: banyo, yatak odasi, balkon, salon
from mg_esya2 import *
def kolonya():
    L=[kutu(.78,.46,.86,.12,3,renk='FFFFFF',ton=1.,mal=SERAMIK,par=.92).yer(0,0,.43),kutu(.50,.34,.16,.07,2,renk='FFFFFF',ton=1.,mal=SERAMIK,par=.9).yer(0,0,.90),donel([(.12,.92),(.12,1.02),(.17,1.03),(.18,1.06),(.18,1.24),(.155,1.27),(.0,1.28)],20,renk='E9B44C',mal=METAL,par=.75)]
    L.append(etiket(kutu(.62,.02,.56,.006,1,renk='FFFFFF',mal=KAGIT,par=.4),3,at('kolonya'),mal=KAGIT).yer(0,-.228,.42)); return L
def sabun():
    L=[kure(.68,.45,.26,26,13,us=.72,renk='FFFFFF',ton=1.,mal=SERAMIK,par=.60),kure(.44,.25,.05,22,6,us=.8,renk='FFFFFF',mal=SERAMIK,par=.55).yer(0,0,.228),kure(.37,.19,.05,22,6,us=.8,renk='FFFFFF',ton=1.,mal=SERAMIK,par=.6).yer(0,0,.243)]
    for x,y,z,r in ((.52,.24,.22,.17),(.70,.04,.12,.12),(.36,.42,.16,.125),(-.60,-.30,.12,.13),(-.42,-.44,.05,.10),(.80,.26,.04,.09)): L.append(kure(r,nu=12,nv=8,renk='DDF3FF',mal=SERAMIK,par=1.).yer(x,y,z)); L.append(kure(r*.28,nu=5,nv=4,renk='FFFFFF',mal=ISIK).yer(x-r*.30,y-r*.50,z+r*.72))
    return L
def disfirca():
    P=egri([(0,-.92,0),(0,-.40,.05),(0,.10,.02),(0,.50,.09),(0,.88,.10)],26); r=np.interp(np.linspace(0,1,26),[0,.06,.30,.50,.64,.74,1],[.09,.125,.145,.115,.075,.115,.115]); L=[boru(P,r,10,yas=.60,up=(0,0,1),renk='FFFFFF',ton=1.,par=.65),kure(.115,.115,.062,12,7,renk='FFFFFF',ton=1.,par=.65).yer(0,.88,.10),kure(.09,.09,.055,12,7,renk='FFFFFF',ton=1.,par=.65).yer(0,-.92,0)]
    L.append(boru(P[4:12]+np.array([0,0,.075]),.055,6,yas=.5,up=(0,0,1),renk='FFFFFF',mal=LASTIK,par=.3))
    for i in range(3):
        for j in range(6): L.append(donel([(.036,0),(.040,.20),(.030,.225),(.0,.235)],7,renk='FFFFFF' if (j%5) else '7CCBE8',mal=TUY,par=.2).yer((i-1)*.074,.56+j*.072,.15))
    L.append(boru(egri([(0,.52,.40),(.03,.62,.44),(-.03,.72,.44),(.02,.82,.46),(0,.92,.42)],14),[.02,.05,.055,.06,.055,.06,.055,.06,.055,.06,.055,.05,.035,.01],8,renk='8FE0E8',par=.8)); return L
def macun():
    def f(A,B):   # B 0 kapak tarafi .. 1 duz uc
        w=.25+.13*B; h=.25*(1-B)**.55+.018; return np.stack([np.cos(A)*w,-.56+B*1.32,np.sin(A)*h],-1)
    L=[yuzey(f,26,14,(0,2*np.pi),(0,1),ku=True,ters=True,renk='FFFFFF',mal=LASTIK,par=.62),kutu(.80,.12,.055,.02,1,renk='FFFFFF',ton=1.,par=.5).yer(0,.80,0)]
    g=lambda b0,b1,q,t: yuzey(lambda A,B:f(A,b0+(b1-b0)*B)*np.array([1.012,1,1.03]),26,5,(0,2*np.pi),(0,1),ku=True,ters=True,renk=q,ton=t,mal=LASTIK,par=.62); L+=[g(.10,.36,'FFFFFF',1.),g(.42,.48,HAR,0.),g(.80,.94,'FFFFFF',1.)]
    L.append(donel([(.25,0),(.22,.05),(.14,.08),(.13,.10)],24,renk='FFFFFF',mal=LASTIK,par=.5).don('x',90).yer(0,-.56,0)); L.append(donel([(.16,0),(.17,.03),(.155,.24),(.13,.26),(.0,.26)],20,renk='FFFFFF',ton=1.,par=.6).don('x',90).yer(0,-.63,0))
    L.append(levha([(.0,.0),(.055,.16),(.0,.32),(-.055,.16)],.02,.006,1,renk='FFFFFF',mal=ISIK).yer(.02,-.16,.215)); L.append(levha([(-.14,.16),(.0,.105),(.14,.16),(.0,.215)],.02,.006,1,renk='FFFFFF',mal=ISIK).yer(.02,-.16,.217)); return birles(L).yer(0,0,.25)
def havlu():
    n=64; L=[donel([(.0,-.70),(.33,-.70),(.40,-.63),(.40,.63),(.33,.70),(.0,.70)],30,renk='FFFFFF',ton=1.,mal=TUY,par=.05)]
    for z in (-.42,-.32,.32,.42): L.append(donel([(.402,z-.030),(.410,z-.026),(.410,z+.026),(.402,z+.030)],30,renk='FFF3DC',mal=TUY,par=.05))
    a=np.linspace(0,2*np.pi*2.6,54); r=.05+.31*a/a[-1]
    for s in (1,-1): L.append(boru(np.column_stack([np.cos(a)*r,np.sin(a)*r,np.full(54,s*.695)]),.040,6,renk='FFFFFF',ton=.55,mal=TUY,par=.05))
    L.append(boru([(.40,-.02,-.68),(.40,-.02,.68)],.050,7,renk='FFFFFF',ton=1.,mal=TUY,par=.05)); 
    for i in range(13): L.append(boru([(.43,-.05,-.60+i*.1),(.47,-.22,-.60+i*.1)],.024,5,renk='FFF3DC',mal=TUY,par=.05))
    return birles(L).don('x',90).yer(0,0,.42)
def tas():
    L=[donel([(.0,.03),(.20,.0),(.34,.0),(.56,.12),(.72,.34),(.78,.50),(.80,.54),(.77,.555),(.74,.51),(.68,.36),(.52,.16),(.32,.06),(.17,.06),(.13,.13),(.0,.16)],42,renk='FFFFFF',ton=1.,mal=METAL,par=.75),simit(.785,.026,42,6,renk='FFFFFF',ton=1.,mal=METAL,par=.8).yer(0,0,.545)]
    for i in range(14): a=i*2*np.pi/14; L.append(kure(.066,.030,.046,8,5,renk='FFFFFF',ton=.7,mal=METAL,par=.8).don('y',-52).yer(.655,0,.245).don('z',i*360/14))
    for i in range(12): L.append(kure(.085,.034,.014,8,5,renk='FFFFFF',ton=.7,mal=METAL,par=.8).yer(.24,0,.066).don('z',i*30))
    return L
def kagitrulo():
    L=[donel([(.20,-.40),(.56,-.40),(.585,-.375),(.585,.375),(.56,.40),(.20,.40)],36,renk='FFFFFF',mal=KAGIT,par=.12),donel([(.20,.40),(.20,-.40)],22,renk='C9955E',mal=KAGIT,par=.1),donel([(.20,.402),(.235,.404),(.235,.400)],22,renk='C9955E',mal=KAGIT,par=.1)]
    for r in (.33,.44): L.append(simit(r,.008,30,4,renk='E3DDD0',mal=KAGIT).yer(0,0,.402)); L.append(simit(r,.008,30,4,renk='E3DDD0',mal=KAGIT).yer(0,0,-.402))
    t=np.linspace(0,1,12); P=np.array([(.592,-.02,0),(.596,-.22,0),(.60,-.42,0),(.64,-.62,0),(.78,-.74,0),(.98,-.74,0)]); C=egri(P,14); 
    for s in (1,-1): V=np.concatenate([C+np.array([0,0,.375]),C-np.array([0,0,.375])]); m=len(C); F=[]; [F.extend([(i,i+1,i+1+m),(i,i+1+m,i+m)]) for i in range(m-1)]; F=np.array(F)[:, ::s]; L.append(O(V,F,puruz_normal(V,F),'FFFFFF' if s>0 else 'F4F1EA',KAGIT,.12))
    for i in range(10):
        for j in range(3): a=math.radians(60+i*30); L.append(kure(.034,.034,.012,6,4,renk='FFFFFF',ton=1.,mal=KAGIT,par=.1).don('y',90).yer(.588,0,(j-1)*.22+(i%2)*.0).don('z',60+i*27))
    return birles(L).don('x',90).yer(0,0,.6)
def sampuan():
    L=[donel([(.0,0),(.38,0),(.42,.04),(.43,.12),(.43,.84),(.36,.98),(.18,1.03)],32,renk='FFFFFF',ton=1.,mal=LASTIK,par=.75).olc(1,.68,1),donel([(.17,1.02),(.17,1.10),(.13,1.12),(.05,1.13)],18,renk='FFFFFF',par=.6),boru([(0,0,1.10),(0,0,1.28)],.042,8,renk='FFFFFF',par=.6),kutu(.22,.18,.12,.05,2,renk='FFFFFF',par=.6).yer(0,0,1.31),boru(egri([(0,0,1.32),(-.20,0,1.34),(-.32,0,1.31),(-.35,0,1.24)],9),.042,8,renk='FFFFFF',par=.6)]
    R=at('sampuan'); n=12; a=np.linspace(math.radians(-138),math.radians(-42),n); V=[];N=[];U=[]
    for z,v in ((.16,R[3]),(.82,R[1])):
        for i,q in enumerate(a): V.append((math.cos(q)*.436,math.sin(q)*.436*.68,z)); m=np.array((math.cos(q),math.sin(q)/.68,0)); N.append(m/np.linalg.norm(m)); U.append((R[0]+i/(n-1)*(R[2]-R[0]),v))
    F=[]; [F.extend([(i,i+1,i+1+n),(i,i+1+n,i+n)]) for i in range(n-1)]; L.append(O(V,F,N,'FFFFFF',KAGIT+DOKU,.45,U=U)); return L
def gozluk():
    L=[]
    for s in (1,-1):
        P=np.array([(-.33,.20),(-.20,.27),(.16,.27),(.34,.20),(.35,.02),(.22,-.24),(-.02,-.30),(-.24,-.22),(-.34,.0)])*np.array([-s,1]); C=egri(np.column_stack([P,P[:,0]*0]),36,kap=True); C=C+np.array([s*.42,0,0]); L.append(boru(C,.066,8,kap=True,up=(0,0,1),renk='FFFFFF',ton=1.,par=.75)); L.append(levha(C[:,:2],.05,.02,1,renk='3A4A78',mal=SERAMIK,par=.98).yer(0,0,-.025)); L.append(levha(np.array([(-.16,.12),(-.06,.12),(-.14,-.14),(-.24,-.14)])*np.array([1,1])+np.array([s*.42,0]),.012,.004,1,renk='8FA6DD',mal=SERAMIK,par=.98).yer(0,0,.022))
        L.append(boru(egri([(s*.76,.17,0),(s*.80,.17,-.10),(s*.78,.16,-.60),(s*.74,.10,-.96),(s*.72,-.04,-1.12)],18),np.linspace(.060,.046,18),7,renk='FFFFFF',ton=1.,par=.7)); L.append(kure(.034,nu=8,nv=5,renk='F6CF6E',mal=METAL,par=.8).yer(s*.73,.17,.05))
    L.append(boru(egri([(-.13,.10,0),(0,.16,.02),(.13,.10,0)],8),.058,8,renk='FFFFFF',ton=1.,par=.75)); return birles(L).don('x',90).yer(0,0,.36)
def sapka():
    f=lambda A,B:np.stack([(.44+.56*B)*np.cos(A),(.44+.50*B)*np.sin(A),.06+.045*B**2+.05*B**2*np.cos(2*A+.6)],-1); L=[yuzey(f,44,7,(0,2*np.pi),(0,1),ku=True,ters=True,renk='F2CE86',mal=HASIR,par=.12),yuzey(lambda A,B:f(A,B)-np.array([0,0,.035]),44,7,(0,2*np.pi),(0,1),ku=True,renk='E0B567',mal=HASIR,par=.1)]; a=np.linspace(0,2*np.pi,44,endpoint=False); C=f(a,a*0+1)-np.array([0,0,.018]); L.append(boru(C,.030,6,kap=True,up=(0,0,1),renk='E0B567',mal=HASIR,par=.12))
    L.append(donel([(.46,.05),(.45,.20),(.43,.42),(.38,.54),(.27,.60),(.0,.58)],34,renk='F2CE86',mal=HASIR,par=.12)); L.append(donel([(.466,.075),(.470,.09),(.456,.23),(.450,.24)],34,renk='FFFFFF',ton=1.,mal=KUMAS,par=.3))
    for s in (1,-1): L.append(kure(.17,.05,.095,12,7,renk='FFFFFF',ton=1.,mal=KUMAS,par=.3).don('y',s*22).yer(s*.14,-.475,.19))
    L.append(kure(.06,.06,.06,9,6,renk='FFFFFF',ton=1.,mal=KUMAS,par=.3).yer(0,-.49,.165)); [L.append(simit(.4585-.028*i,.010,34,4,renk='DDB062',mal=HASIR).yer(0,0,.30+i*.10)) for i in range(2)]; return L
def canta():
    L=[kutu(1.22,.50,.86,.14,3,ust=(.84,.80),renk='FFFFFF',ton=1.,mal=KAGIT,par=.55).yer(0,0,.43)]; P=[(-.545,.0),(.545,.0),(.50,-.34),(.24,-.47),(-.24,-.47),(-.50,-.34)]; L.append(levha(P,.075,.035,2,renk='FFFFFF',ton=.86,mal=KAGIT,par=.6).don('x',97).yer(0,-.235,.83)); L.append(kutu(1.03,.42,.10,.05,2,renk='FFFFFF',ton=.86,mal=KAGIT,par=.6).yer(0,0,.85))
    L.append(kure(.095,.045,.095,14,8,renk='F6CF6E',mal=METAL,par=.85).yer(0,-.325,.43)); 
    for s in (1,-1): L.append(simit(.075,.022,14,6,renk='F6CF6E',mal=METAL,par=.8).don('x',90).yer(s*.34,0,.93)); L.append(kure(.030,nu=8,nv=5,renk='F6CF6E',mal=METAL,par=.8).yer(s*.50,-.275,.10))
    L.append(boru(egri([(-.34,0,.98),(-.30,0,1.28),(0,0,1.46),(.30,0,1.28),(.34,0,.98)],22),.052,8,renk='7A4524',mal=KAGIT,par=.5)); 
    for i in range(11): L.append(kutu(.050,.012,.016,.005,1,renk='FFF3DC').don('x',7).yer(-.47+i*.094,-.262+abs(i-5)*.0,.055))
    return L
def kulaklik():
    a=np.linspace(math.radians(-8),math.radians(188),30); P=np.column_stack([np.cos(a)*.62,a*0,np.sin(a)*.66]); L=[boru(P,.070,9,yas=1.5,up=(0,1,0),renk='FFFFFF',ton=1.,par=.65),boru(P[8:22]*np.array([.90,1,.90]),.055,8,yas=2.0,up=(0,1,0),renk='FFF3DC',mal=KUMAS,par=.15)]
    for s in (1,-1):
        L.append(donel([(.0,.0),(.24,.0),(.30,.05),(.31,.13),(.26,.20),(.0,.22)],26,renk='FFFFFF',ton=1.,par=.65).don('y',s*90).yer(s*.60,0,-.12)); L.append(simit(.20,.105,24,8,renk='34323E',mal=LASTIK,par=.3).don('y',90).yer(s*.56,0,-.12)); L.append(donel([(.0,.03),(.15,.02),(.16,.0)][::-1],20,renk='F6CF6E',mal=METAL,par=.7).don('y',s*90).yer(s*.815,0,-.12))
    return birles(L).don('x',78).yer(0,0,.3)
def telefon():
    L=[kutu(1.14,.98,.52,.14,3,ust=(.66,.58),renk='FFFFFF',ton=1.,par=.78).yer(0,0,.26),kutu(1.20,1.04,.09,.04,2,renk='FFFFFF',ton=.8,par=.7).yer(0,0,.05)]
    d=[donel([(.0,0),(.30,0),(.315,.02),(.315,.05),(.29,.065),(.0,.065)],30,renk='FFF3DC',par=.7),donel([(.0,.08),(.10,.08),(.115,.06)][::-1],18,renk='F6CF6E',mal=METAL,par=.75)]; 
    for i in range(10): b=math.radians(110-i*31); d.append(donel([(.0,.073),(.043,.073),(.048,.064)][::-1],10,renk='34323E',par=.3).yer(math.cos(b)*.212,math.sin(b)*.212,0))
    L.append(birles(d).don('x',34).yer(0,-.345,.30)); 
    for s in (1,-1): L.append(kutu(.10,.30,.16,.04,2,renk='FFFFFF',ton=1.,par=.7).yer(s*.26,.10,.58)); L.append(donel([(.0,0),(.17,0),(.21,.05),(.19,.17),(.10,.24)],20,renk='FFFFFF',ton=1.,par=.78).yer(s*.60,.10,.62)); L.append(donel([(.0,-.012),(.15,-.010),(.165,.0)],18,renk='34323E',par=.3).don('x',0).yer(s*.60,.10,.62))
    L.append(boru(egri([(-.64,.10,.80),(-.36,.10,.90),(0,.10,.92),(.36,.10,.90),(.64,.10,.80)],22),.105,9,renk='FFFFFF',ton=1.,par=.78)); a=np.linspace(0,2*np.pi*7,86); t=np.linspace(0,1,86); C=np.column_stack([-.62-.22*np.sin(t*np.pi)+np.cos(a)*.045,.16+t*.32+np.sin(a)*.045*.4,.66-.60*t+np.sin(a)*.045]); L.append(boru(C,.020,5,renk='34323E',mal=LASTIK)); return L
def kamera():
    L=[kutu(1.30,.46,.72,.10,3,renk='FFFFFF',ton=1.,mal=KAGIT,par=.35).yer(0,0,.36),kutu(1.31,.47,.18,.07,2,renk='E4E7EE',mal=METAL,par=.7).yer(0,0,.68),kutu(1.31,.47,.10,.05,2,renk='E4E7EE',mal=METAL,par=.7).yer(0,0,.05),kutu(.42,.36,.18,.07,2,renk='E4E7EE',mal=METAL,par=.7).yer(0,0,.82)]
    L.append(birles([donel([(.33,0),(.33,.10),(.30,.12),(.30,.22),(.265,.25),(.245,.25),(.22,.17),(.0,.15)],32,renk='34323E',par=.55),simit(.305,.022,32,6,renk='C9CDD9',mal=METAL,par=.8).yer(0,0,.12),kure(.215,.215,.09,20,7,renk='3C4FA0',mal=SERAMIK,par=1.).yer(0,0,.155),kure(.05,.03,.02,8,5,renk='CFE2FF',mal=ISIK).yer(-.08,.09,.235)]).don('x',90).yer(.0,-.21,.36))
    L.append(etiket(kutu(.26,.05,.13,.02,1,renk='BFE6F2',mal=SERAMIK,par=.95),3,(0,0,0,0)) if False else kutu(.24,.05,.11,.02,1,renk='BFE6F2',mal=SERAMIK,par=.95).yer(.0,-.17,.83)); L.append(kutu(.18,.05,.11,.02,1,renk='FFF1B8',mal=ISIK).yer(.46,-.22,.67)); L.append(donel([(.0,0),(.09,0),(.09,.07),(.075,.085),(.0,.09)],16,renk=KIR,par=.7).yer(-.44,0,.77)); L.append(donel([(.0,0),(.11,0),(.11,.06),(.0,.065)],18,renk='8A8FA3',mal=METAL,par=.7).yer(.44,0,.77)); L.append(kure(.034,.02,.034,8,5,renk=KIR,mal=ISIK).yer(-.46,-.235,.68))
    for s in (1,-1): L.append(simit(.055,.018,12,5,renk='C9CDD9',mal=METAL,par=.7).don('y',90).yer(s*.67,0,.62))
    return L
def sulama():
    L=[donel([(.0,0),(.40,0),(.44,.03),(.46,.10),(.40,.74),(.38,.78),(.34,.78),(.35,.70),(.0,.66)],32,renk='FFFFFF',ton=1.,mal=METAL,par=.65)]; [L.append(simit(q,.020,32,5,renk='FFFFFF',ton=.75,mal=METAL,par=.65).yer(0,0,z)) for q,z in ((.455,.18),(.41,.64))]
    L.append(donel([(.345,.66),(.0,.665)][::-1] if False else [(.345,.655),(.0,.66)],24,renk='7CCBE8',mal=SERAMIK,par=.95)); L.append(boru([(.38,0,.18),(.66,0,.50),(.98,0,.92)],[.105,.080,.060],10,renk='FFFFFF',ton=1.,mal=METAL,par=.65)); L.append(birles([donel([(.05,0),(.18,.13),(.19,.16),(.16,.18),(.0,.20)],20,renk='E9B44C',mal=METAL,par=.7)]+[kure(.018,.018,.010,5,4,renk='7A5A24').yer(math.cos(a)*r,math.sin(a)*r,.193-.03*r/.12) for r,k in ((.05,5),(.11,9)) for a in np.linspace(0,6.28,k,endpoint=False)]).don('y',38).yer(.95,0,.88))
    L.append(boru(egri([(-.40,0,.18),(-.72,0,.30),(-.76,0,.66),(-.48,0,1.02),(-.05,0,1.10),(.30,0,.78)],26),.048,8,renk='FFFFFF',ton=.8,mal=METAL,par=.6)); 
    for i in range(5): a=i*2*np.pi/5; L.append(kure(.085,.025,.055,8,5,renk='FFF3DC',par=.4).don('y',math.degrees(a)).yer(math.cos(a)*.095,-.445,.41-math.sin(a)*.095))
    L.append(kure(.055,.035,.055,8,5,renk=HAR,par=.5).yer(0,-.455,.41)); return L
def fener():
    L=[donel([(.0,0),(.44,0),(.46,.03),(.44,.10),(.36,.13),(.0,.13)],28,renk='FFFFFF',ton=1.,mal=METAL,par=.6),donel([(.30,.13),(.36,.30),(.37,.48),(.32,.72),(.27,.80)],28,renk='FFF0C0',mal=ISIK,par=.9),donel([(.28,.78),(.40,.80),(.42,.84),(.30,.96),(.16,1.04),(.14,1.12),(.18,1.14),(.12,1.20),(.0,1.21)],26,renk='FFFFFF',ton=1.,mal=METAL,par=.6)]
    for i in range(4): a=math.radians(45+i*90); c,s=math.cos(a),math.sin(a); L.append(boru(egri([(c*.40,s*.40,.10),(c*.43,s*.43,.45),(c*.39,s*.39,.82)],9),.026,6,renk='FFFFFF',ton=.8,mal=METAL,par=.6))
    L.append(simit(.395,.020,28,5,renk='FFFFFF',ton=.8,mal=METAL,par=.6).yer(0,0,.45)); L.append(boru(egri([(-.36,0,.86),(-.44,0,1.20),(-.20,0,1.54),(.20,0,1.54),(.44,0,1.20),(.36,0,.86)],26),.032,7,renk='C9CDD9',mal=METAL,par=.7)); L.append(boru([(-.13,0,1.565),(.13,0,1.565)],.058,8,renk='8A4F2A',mal=AHSAP)); L.append(kure(.09,.09,.17,10,8,renk='FFB72E',mal=ISIK).yer(0,-.0,.40)); return L
def kusevi():
    b=.84; h=.72; L=[levha([(-b/2,0),(b/2,0),(b/2,h),(0,h+.40),(-b/2,h)],.70,.03,1,renk='F0D2A0',mal=AHSAP,par=.25).don('x',90).yer(0,.35,.08)]
    for s in (1,-1): x=kutu(.76,.92,.09,.035,2,renk='FFFFFF',ton=1.,mal=AHSAP,par=.4).yer(s*.33,0,0).don('y',s*43.5); L.append(x.yer(0,0,h+.08+.455))
    L.append(donel([(.0,.0),(.155,.0),(.165,-.012)][::-1],22,renk='4A2E22',par=.1).don('x',90).yer(0,-.362,.50)); L.append(simit(.175,.030,22,6,renk='FFFFFF',ton=1.,mal=AHSAP,par=.4).don('x',90).yer(0,-.365,.50)); L.append(boru([(0,-.33,.24),(0,-.56,.24)],.035,8,renk='B9824A',mal=AHSAP)); L.append(kutu(1.0,.86,.08,.03,2,renk='B9824A',mal=AHSAP,par=.3).yer(0,0,.05))
    L.append(boru(egri([(0,0,1.22),(0,0,1.34),(.08,0,1.42),(0,0,1.50),(-.07,0,1.42)],14),.024,6,renk='C9CDD9',mal=METAL,par=.7)); k=[kure(.13,.15,.12,12,8,renk='4C9BE0',mal=TUY,par=.2),kure(.095,.095,.09,12,8,renk='4C9BE0',mal=TUY,par=.2).yer(0,-.10,.12),donel([(.030,0),(.0,.075)],8,renk=HAR,par=.5).don('x',90).yer(0,-.18,.11)]+[kure(.017,.012,.020,6,5,renk='2A2130',par=.9).yer(s*.045,-.172,.150) for s in (1,-1)]; L.append(birles(k).yer(0,-.50,.36)); return L
def mandal():
    L=[]
    for s in (1,-1):
        P=[(-.80,.045),(-.74,.0),(.10,.0),(.20,.05),(.30,.0),(.78,.0),(.82,.05),(.80,.16),(.30,.20),(-.10,.22),(-.60,.30),(-.80,.24)]; x=levha(P,.34,.045,2,renk='FFFFFF',ton=1.,mal=LASTIK,par=.45).don('x',90).yer(0,.17,0); x=x if s>0 else x.olc(1,1,-1); L.append(x.don('y',-s*7).yer(0,0,s*.045))
        for i in range(4): L.append(boru([(.38+i*.09,-.16,s*(.175-i*.012)),(.38+i*.09,.16,s*(.175-i*.012))],.016,5,renk='FFFFFF',ton=.7,mal=LASTIK,par=.4) if False else kutu(.03,.30,.03,.01,1,renk='FFFFFF',ton=.72,mal=LASTIK,par=.4).yer(-.68+i*.085,0,s*(.36-i*.018)))
    a=np.linspace(0,2*np.pi*4,64); L.append(boru(np.column_stack([.02+np.cos(a)*.135,np.linspace(-.19,.19,64),np.sin(a)*.135]),.030,6,renk='D5D9E3',mal=METAL,par=.8)); L.append(boru([(.02,.20,.13),(.26,.21,.21),(.30,.0,.215)],.028,6,renk='D5D9E3',mal=METAL,par=.8)); L.append(boru([(.02,-.20,-.13),(.26,-.21,-.21),(.30,.0,-.215)],.028,6,renk='D5D9E3',mal=METAL,par=.8)); return birles(L).yer(0,0,.36)
def tavla():
    w,h=1.86,1.42; L=[etiket(kutu(w-.10,h-.10,.12,.02,1,renk='FFFFFF',mal=AHSAP,par=.45),4,at('tavla'),mal=AHSAP).yer(0,0,.10)]
    for s in (1,-1): L.append(kutu(.10,h,.24,.035,2,renk='8A4F2A',mal=AHSAP,par=.5).yer(s*(w/2-.05),0,.12)); L.append(kutu(w,.10,.24,.035,2,renk='8A4F2A',mal=AHSAP,par=.5).yer(0,s*(h/2-.05),.12)); L.append(kutu(.06,.16,.05,.02,1,renk='F6CF6E',mal=METAL,par=.7).yer(0,s*(h/2-.18),.245))
    L.append(kutu(.10,h,.235,.03,2,renk='7A4322',mal=AHSAP,par=.5).yer(0,0,.12)); pul=lambda x,y,q,z=.16: L.append(donel([(.0,0),(.10,0),(.115,.02),(.115,.055),(.095,.075),(.055,.062),(.0,.062)],18,renk=q,par=.7).yer(x,y,z))
    for x,y,q in ((-.76,.50,'FFF3DC'),(-.76,.27,'FFF3DC'),(-.76,.38,'FFF3DC') if False else (-.62,.50,'3A2A2E'),(-.20,-.50,'3A2A2E'),(-.20,-.27,'3A2A2E'),(.24,.50,'3A2A2E'),(.24,.27,'3A2A2E'),(.76,-.50,'FFF3DC'),(.76,-.27,'FFF3DC'),(.50,.50,'FFF3DC')): pul(x,y,q)
    for x,y,d in ((.36,-.04,20),(.62,.05,-32)): z=birles([kutu(.17,.17,.17,.035,2,renk='FFFFFF',par=.8)]+[kure(.020,.020,.008,6,4,renk='2A2130').yer(a*.045,b*.045,.086) for a,b in ((1,1),(-1,-1),(1,-1),(-1,1),(0,0))]+[kure(.020,.008,.020,6,4,renk='2A2130').yer(a*.045,-.086,a*.045) for a in (1,-1)]).don('z',d).yer(x,y,.25); L.append(z)
    return L
def radyo():
    L=[kutu(1.52,.56,.94,.17,3,renk='FFFFFF',ton=1.,par=.65).yer(0,0,.47),kutu(1.32,.04,.74,.10,2,renk='FFF3DC',par=.4).yer(0,-.275,.47)]; L.append(birles([donel([(.0,0),(.27,0),(.29,.02),(.29,.045),(.265,.055),(.24,.030),(.0,.030)],28,renk='D9A640',mal=METAL,par=.7)]+[kutu(.46 if abs(i)<2 else .36 if abs(i)<3 else .22,.028,.03,.012,1,renk='7A4524',par=.2).yer(0,i*.072,.040) for i in range(-3,4)]).don('x',90).yer(-.34,-.285,.47))
    L.append(kutu(.50,.03,.20,.02,1,renk='FFE9A8',mal=ISIK,par=.8).yer(.32,-.292,.66)); L.append(kutu(.018,.02,.17,.004,1,renk=KIR,mal=ISIK).yer(.40,-.312,.66)); [L.append(kutu(.010,.012,.055 if i%2 else .085,.003,1,renk='7A4524').yer(.12+i*.05,-.309,.695)) for i in range(9)]
    for x in (.16,.48): L.append(birles([donel([(.0,0),(.11,0),(.115,.02),(.10,.09),(.0,.10)],20,renk='FFFFFF',ton=1.,par=.7),kutu(.018,.075,.02,.006,1,renk='FFF3DC').yer(0,.045,.100)]).don('x',90).yer(x,-.285,.34))
    L.append(boru(egri([(-.54,0,.90),(-.50,0,1.14),(0,0,1.20),(.50,0,1.14),(.54,0,.90)],20),.050,8,yas=1.5,up=(0,1,0),renk='8A4F2A',mal=KAGIT,par=.5)); L.append(boru([(.60,.16,.90),(.92,.16,1.52)],.018,6,renk='D5D9E3',mal=METAL,par=.8)); L.append(kure(.042,nu=8,nv=6,renk='D5D9E3',mal=METAL,par=.8).yer(.925,.16,1.53)); [L.append(donel([(.0,-.05),(.08,-.05),(.09,.0)],12,renk='34323E').yer(x,0,.02)) for x in (-.5,.5)]; return L
def vazo():
    L=[donel([(.0,0),(.24,0),(.27,.03),(.42,.24)],34,renk='FFFFFF',ton=1.,mal=SERAMIK,par=.9),donel([(.42,.24),(.445,.36),(.42,.48)],34,uvb={0:at('nakis'),1:at('nakis')},renk='FFFFFF',mal=SERAMIK,par=.9),donel([(.42,.48),(.30,.62),(.20,.72),(.20,.80),(.28,.90),(.265,.91),(.17,.80),(.0,.78)],34,renk='FFFFFF',ton=1.,mal=SERAMIK,par=.9)]
    R=at('nakis'); m=(R[1]+R[3])/2; L[1]=donel([(.42,.24),(.445,.36),(.42,.48)],34,uvb={0:(R[0],m,R[2],R[3]),1:(R[0],R[1],R[2],m)},renk='FFFFFF',mal=SERAMIK,par=.9)
    def lale(q,x,y,z,a,b):
        ic=kure(.150,.150,.215,16,10,renk=koyu(q,.82),mal=YAPRAK,par=.35).yer(0,0,.19); L2=[ic]
        for i in range(3):
            g=lambda A,B:np.stack([.178*np.sin(np.clip(B,0,1)*np.pi*.80+.10)**.62*np.sin(A*(1.02-.55*B**2.2)),-.178*np.sin(np.clip(B,0,1)*np.pi*.80+.10)**.62*np.cos(A*(1.02-.55*B**2.2))*(1+.10*B),-.02+.46*B-.05*np.abs(A)*B**3],-1); L2.append(yuzey(g,9,11,(-1.12,1.12),(0,1),renk=q,mal=YAPRAK,par=.45).don('z',i*120)); L2.append(yuzey(lambda A,B:g(A,B)*np.array([.97,.97,1.]),9,11,(-1.12,1.12),(0,1),ters=True,renk=koyu(q,.80),mal=YAPRAK,par=.3).don('z',i*120))
        return birles(L2).don('x',a).don('y',b).yer(x,y,z)
    for q,x,y,z,a,b in (('E8362C',0,-.05,1.38,6,0),('FFC93A',-.30,.02,1.22,0,-24),('F2709C',.30,.04,1.20,0,26)): L.append(boru(egri([(0,0,.74),(x*.45,y*.4,1.0),(x,y,z+.02)],10),.030,6,renk='46A65A',mal=YAPRAK)); L.append(lale(q,x,y,z,a,b))
    for s,z in ((1,1.02),(-1,1.0)): P=egri([(0,0,.76),(s*.24,-.10,1.02),(s*.50,-.16,1.04),(s*.62,-.18,.90)],12); L.append(boru(P,[.03,.05,.07,.085,.09,.09,.085,.075,.06,.045,.03,.012],6,yas=.28,up=(0,0,1),renk='4DB06A',mal=YAPRAK,par=.3))
    return L
def kol():
    P=[(-.34,.40),(.34,.40),(.66,.42),(.86,.26),(1.0,-.16),(1.02,-.46),(.88,-.58),(.70,-.46),(.50,-.18),(.24,-.12),(-.24,-.12),(-.50,-.18),(-.70,-.46),(-.88,-.58),(-1.02,-.46),(-1.0,-.16),(-.86,.26),(-.66,.42)]; C=egri(np.column_stack([np.array(P),np.zeros(len(P))]),64,kap=True)[:,:2]; L=[levha(C,.34,.15,4,renk='FFFFFF',ton=1.,par=.62)]; t=.34
    for x,y in ((-.30,-.0),(.30,.0)): L.append(donel([(.0,0),(.155,0),(.16,.02),(.15,.03)],20,renk='34323E',par=.3).yer(x,y,t)); L.append(donel([(.05,0),(.05,.08),(.115,.10),(.12,.13),(.10,.145),(.0,.12)],18,renk='4A4D63',mal=LASTIK,par=.3).yer(x,y,t))
    L.append(kutu(.30,.10,.07,.03,2,renk='FFF3DC',par=.5).yer(-.63,.13,t)); L.append(kutu(.10,.30,.07,.03,2,renk='FFF3DC',par=.5).yer(-.63,.13,t+.001))
    for x,y,q in ((.63,.26,HAR),(.63,.0,'35A67C'),(.50,.13,'3C9BE0'),(.76,.13,'E8362C')): L.append(donel([(.0,.07),(.045,.066),(.062,.045),(.065,.0)][::-1],14,renk=q,par=.8).yer(x,y,t-.005))
    for s in (1,-1): L.append(kutu(.10,.05,.04,.018,1,renk='FFF3DC',par=.5).yer(s*.10,.20,t+.0)); L.append(kutu(.34,.12,.13,.05,2,renk='34323E',par=.5).yer(s*.62,.40,.20))
    L.append(kure(.060,.060,.020,12,5,renk='FFFFFF',mal=ISIK).yer(0,.06,t)); return L
def nazar():
    L=[donel([(.0,-.12),(.58,-.12),(.70,-.05),(.70,.05),(.60,.11),(.0,.13)],46,renk='1F3FA8',mal=SERAMIK,par=1.),donel([(.46,.115),(.43,.150),(.0,.160)],38,renk='FFFFFF',mal=SERAMIK,par=1.),donel([(.32,.150),(.30,.182),(.0,.190)],32,renk='5DB4F0',mal=SERAMIK,par=1.),donel([(.155,.184),(.14,.214),(.0,.222)],22,renk='15183A',mal=SERAMIK,par=1.),kure(.040,.030,.012,8,5,renk='FFFFFF',mal=ISIK).yer(-.07,.09,.224)]; g=birles(L).don('x',90); L=[g,simit(.70,.050,46,7,renk='E9B44C',mal=METAL,par=.8).don('x',90)]
    L.append(simit(.115,.034,18,7,renk='E9B44C',mal=METAL,par=.8).don('x',90).yer(0,0,.83)); L.append(boru(egri([(0,0,.93),(-.13,-.02,1.10),(0,0,1.28),(.13,.02,1.10),(0,0,.93)],20),.030,6,renk=KIR,mal=KUMAS,par=.2)); L.append(kure(.068,nu=10,nv=7,renk='FFFFFF',mal=SERAMIK,par=.9).yer(0,0,.97)); return L
def saz():
    f=lambda A,B:np.stack([.46*np.sin(B)**.85*(1-.34*np.clip(-np.cos(B),0,1)**1.2)*np.cos(A),-.62*np.cos(B)*(1+.10*np.cos(B)),np.where(np.sin(A)>0,.05,.40)*np.sin(B)**.9*np.sin(A)],-1); L=[]; n=18
    # govde: ust kapak duz, alt kase dilimli
    B=np.linspace(0,np.pi,n); w=.47*np.sin(B)**.80*(1-.42*np.clip(-np.cos(B),0,1)**1.1); y=-.66*np.cos(B); an=np.concatenate([np.column_stack([w,y]),np.column_stack([-w[::-1],y[::-1]])[1:-1]]); L.append(levha(an,.05,.02,1,renk='F0C98A',mal=AHSAP,par=.55).yer(0,0,.0))
    for i in range(6): a0,a1=np.pi+i*np.pi/6,np.pi+(i+1)*np.pi/6; L.append(yuzey(lambda A,Q:np.stack([np.interp(Q,B,w)*np.cos(A)*.985,-.66*np.cos(Q),.42*np.interp(Q,B,w)/.47*np.sin(A)+.01],-1),5,n,(a0,a1),(0,np.pi),ters=True,renk='FFFFFF',ton=1. if i%2 else .72,mal=AHSAP,par=.6))
    L.append(donel([(.0,.002),(.085,.002),(.09,-.004)][::-1],18,renk='4A2A1A').yer(0,.02,.052)); L.append(simit(.11,.014,20,5,renk='7A4322',mal=AHSAP).yer(0,.02,.052)); L.append(kutu(.30,.05,.06,.02,1,renk='7A4322',mal=AHSAP).yer(0,-.34,.075)); 
    L.append(boru([(0,.52,.03),(0,1.40,.03)],[.095,.075],9,yas=.8,up=(0,0,1),renk='8A4F2A',mal=AHSAP,par=.5)); L.append(boru([(0,1.38,.03),(0,1.68,-.04)],[.075,.095],9,yas=.7,up=(0,0,1),renk='7A4322',mal=AHSAP,par=.5)); [L.append(boru([(-.088,q,.055),(0,q,.115),(.088,q,.055)],.012,4,renk='FFF3DC')) for q in (.64,.76,.88,1.0,1.12,1.24)]
    for i in (-1,0,1): L.append(boru([(i*.055,-.36,.115),(i*.040,1.42,.120)],.009,4,renk='F2EFE6',mal=METAL,par=.8)); 
    for i in range(3): L.append(boru([(.02,1.45+i*.085,-.0),(.20,1.47+i*.085,.0)],.022,5,renk='7A4322',mal=AHSAP)); L.append(kure(.048,.03,.048,8,6,renk='FFFFFF',ton=1.,par=.6).yer(.22,1.47+i*.085,0)); 
    return birles(L).yer(0,0,.40)
ESYA3=dict(kolonya=kolonya,sabun=sabun,disfirca=disfirca,macun=macun,havlu=havlu,tas=tas,kagitrulo=kagitrulo,sampuan=sampuan,gozluk=gozluk,sapka=sapka,canta=canta,kulaklik=kulaklik,telefon=telefon,kamera=kamera,sulama=sulama,fener=fener,kusevi=kusevi,mandal=mandal,tavla=tavla,radyo=radyo,vazo=vazo,kol=kol,nazar=nazar,saz=saz)
if __name__=='__main__':
    for ad in (sys.argv[1:] or ESYA3): yaz(ad,ESYA3[ad](),CIK,None,.55,orta=True)
