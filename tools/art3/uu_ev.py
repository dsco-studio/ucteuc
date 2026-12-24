# Ana sayfa: oyuncak carsi. Dukkanlar (acik/kapali), kemer, ip fenerleri, Hayri Usta (govde + el sallayan kol). z yukari, on yuz -y
import os, sys
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
import kit; from kit import *
CIK=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','UcteUc/Assets/UcteUc/Resources/Model'); r=np.random.RandomState(4); SEC=sys.argv[1:]
def Y(ad,L,zem=0,ue=.8,aoyok=False):
    if not SEC or ad in SEC: yaz(ad,L,CIK,zem,ue,aoyok=aoyok)
B=lambda c,b,r_=.03,don=None,**k: kutu_(c,b,r_,don,1,**k)
PIR,AH,AK,TASR,KIR='E8B44C','A8652F','8A4F2A','FFF1DA','D9734A'
def kemerli_duvar(W=2.44,H=2.30,KW=1.86,KH=1.98,y=.72,kal=.20,ic='FFF1D8',mask=0.0):
    # kemer agizli duvar: iki renkli kemer taslari, icte renkli nis
    L=[]; R0=KW/2; zc=KH-R0*1.02
    for s in (1,-1): L.append(B((s*(W/2-(W-KW)/4),y,zc/2),((W-KW)/2,kal,zc),.02,renk=TASR,mal=1,par=.12))
    n=11; A=np.linspace(0,np.pi,n+1)
    for i in range(n):
        a0,a1=A[i]+.012,A[i+1]-.012; Ri,Ro=R0,R0+.27; sv=lambda a,q:(q*np.cos(a),zc+q*np.sin(a)*1.02); P4=[sv(a0,Ri),sv(a0,Ro),sv(a1,Ro),sv(a1,Ri)]; V=[];N=[];F=[]; yo,ya=y-kal/2-.035,y+kal/2
        V+=[(p[0],yo,p[1]) for p in P4]; N+=[(0,-1,0)]*4; F+=[(0,1,2),(0,2,3)]
        for q0,q1 in ((1,2),(3,0)): o=len(V); m=np.array([P4[q0][0]+P4[q1][0],0,P4[q0][1]+P4[q1][1]-2*zc]); m=m/np.linalg.norm(m)*(1 if q0==1 else -1); V+=[(P4[q0][0],yo,P4[q0][1]),(P4[q1][0],yo,P4[q1][1]),(P4[q1][0],ya,P4[q1][1]),(P4[q0][0],ya,P4[q0][1])]; N+=[m]*4; F+=[(o,o+3,o+2),(o,o+2,o+1)]
        L.append(P(V,[f[::-1] for f in F],N,KIR if i%2==0 else 'FFF1D8',1,.14))
    # duvarin ustu: kemerin iki yanindaki dolgu + korkuluk
    m=9; V=[];F=[]; xs=np.linspace(-W/2,W/2,2*m+1)
    for x in xs: q=abs(x); zz=zc+np.sqrt(max(0,(R0+.27)**2-q*q))*1.02 if q<R0+.27 else zc; V+=[(x,y-kal/2,min(zz,H)),(x,y-kal/2,H)]
    for i in range(2*m): p=i*2; F+=[(p,p+2,p+3),(p,p+3,p+1)]
    L.append(P(V,F,np.tile((0,-1.,0),(len(V),1)),TASR,1,.12)); L.append(B((0,y,H+.05),(W+.10,kal+.12,.12),.03,renk='F6DDB0',mal=1,par=.14)); L.append(P([(-W/2,y+kal/2,0),(W/2,y+kal/2,0),(W/2,y+kal/2,H),(-W/2,y+kal/2,H)],[(0,2,1),(0,3,2)],[(0,1.,0)]*4,TASR,1,.1))
    return L,zc,R0
def tente_(W=2.5,n=7,y0=.62,z0=1.98,y1=-.42,z1=1.56):
    L=[]; g=W/n
    for i in range(n):
        x=(i-(n-1)/2)*g; ma=1.0 if i%2==0 else 0.0; ren='FFFFFF' if ma else 'FFF3DC'; m=5; V=[];N=[];F=[]
        for a in range(m+1):
            t=a/m; y=y1+(y0-y1)*t; z=z1+(z0-z1)*t+.07*np.sin(np.pi*t)
            for k in range(3): V.append((x+(k-1)*g/2,y,z+.03*(1-abs(k-1)))); N.append((.14*(k-1),-.42+.2*np.cos(np.pi*t),1))
        for a in range(m):
            for k in range(2): p=a*3+k; F+=[(p,p+1,p+4),(p,p+4,p+3)]
        N=np.array(N,float); N/=np.linalg.norm(N,axis=1,keepdims=True); L.append(P(V,F,N,ren,4,.12,mask=ma))
        an=np.linspace(np.pi,2*np.pi,7); Q=np.array([(x+np.cos(q)*g/2,y1-.012,z1-.16+np.sin(q)*g*.55) for q in an]); U=np.array([(x-g/2,y1,z1+.012),(x+g/2,y1,z1+.012)]); VV=np.vstack([U,Q]); FF=[(0,2+j,3+j) for j in range(6)]+[(0,8,1)]; NN=np.tile((0,-1,.25),(len(VV),1)).astype(float); NN/=np.linalg.norm(NN,axis=1,keepdims=True); L.append(P(VV,FF,NN,ren,4,.12,mask=ma))
    L.append(tup_([(-W/2-.04,y1,z1+.03),(W/2+.04,y1,z1+.03)],.038,6,renk=PIR,mal=6,par=.6)); return L
def tabela(z=2.72,y=.56): return [tasi(birles([donel_([(0,-.05),(.40,-.05),(.44,0),(.40,.05),(.36,.055,'FFF6E3',5),(0,.058,'FFF6E3',5)],n=24,renk=AK,mal=13,par=.45),simit_((0,0,.05),.385,.028,24,6,renk=PIR,mal=6,par=.68)]),(0,y,z),rot('x',52))]
def govde1(acik):
    L,zc,R0=kemerli_duvar(); L.append(B((0,.12,.045),(2.66,1.96,.09),.03,renk='C98F62',mal=1,par=.12))
    # nis: arka duvar + raflar
    L.append(P([(-R0,.80,0),(R0,.80,0),(R0,.80,zc+R0),(-R0,.80,zc+R0)],[(0,1,2),(0,2,3)],[(0,-1.,0)]*4,'6B4327' if acik else '4A2E1C',2,.2))
    if acik:
        for z in (.98,1.36): L.append(B((0,.70,z),(R0*1.9,.16,.05),.01,renk=AH,mal=2,par=.4))
        for i in range(11): x=-.78+.156*i; L.append(kure_((x,.67,1.08 if i%2 else 1.07),(.062,.055,.075+.02*(i%3)),7,5,renk=['E5533F','F6B73C','1F9A8E','FFF1D8','6E3FB0'][i%5],mal=5,par=.55))
        # tezgah
        L.append(B((0,-.52,.36),(2.24,.66,.60),.04,renk=AH,mal=2,par=.42)); L.append(B((0,-.52,.685),(2.36,.78,.07),.03,renk='C98A50',mal=2,par=.5)); L.append(B((0,-.862,.36),(2.10,.03,.40),.02,renk='FFFFFF',mal=5,par=.45,mask=1.0))
        for x in (-.70,0,.70): L.append(tasi(kure_((0,0,0),(.11,.02,.11),8,5,renk='FFF1D8',mal=5,par=.4),(x,-.88,.36),rot('y',45)))
        L+=tente_(); 
        for s in (1,-1): L.append(tup_([(s*1.19,-.40,.72),(s*1.19,-.40,1.60)],.035,6,renk=AK,mal=13,par=.4))
    else:   # kepenk: dikey tahtalar, demir kusak, asma kilit
        n=9; w=2*R0/n
        for i in range(n): x=-R0+w*(i+.5); zt=zc+np.sqrt(max(.02,R0*R0-x*x))*.98; L.append(B((x,.62,zt/2+.05),(w*.94,.07,zt-.06),.015,renk=['9A6A42','8E5F3A','A47448'][i%3],mal=13,par=.25))
        for z in (.55,1.30): L.append(B((0,.575,z),(2*R0*.98,.03,.09),.01,renk='4A4038',mal=6,par=.35))
        L+=[B((0,.53,.92),(.26,.10,.22),.04,renk=PIR,mal=6,par=.6),simit_((0,.53,1.05),.085,.024,14,6,don=rot('x',90),renk='9AA0A8',mal=6,par=.6,yay=(0,360)),B((0,.475,.91),(.05,.01,.09),.004,renk='3A2417',mal=5,par=.3)]
        L.append(B((0,-.34,.20),(1.7,.5,.24),.05,renk='B9A27C',mal=1,par=.1)); 
        L+=[tup_([(-1.2,.30,1.92),(1.2,.30,1.92)],.075,8,renk='FFF3DC',mal=4,par=.1,mask=1.0)]
    L+=tabela(); return L
Y('dukkan',govde1(True)); Y('dukkan_kapali',govde1(False))
def kemer():
    L=[]; R0=1.42; zc=1.75; kal=.62
    for s in (1,-1): L+=[B((s*(R0+.24),0,zc/2),(.50,kal,zc),.04,renk=TASR,mal=1,par=.14),B((s*(R0+.24),0,.12),(.62,kal+.12,.24),.04,renk='D9BE8E',mal=1,par=.12),B((s*(R0+.24),0,zc),(.60,kal+.10,.14),.04,renk='E9CC98',mal=1,par=.14)]
    n=13; A=np.linspace(0,np.pi,n+1)
    for i in range(n):
        a0,a1=A[i]+.01,A[i+1]-.01; Q=[(q*np.cos(a),zc+q*np.sin(a)*1.05) for a,q in ((a0,R0),(a0,R0+.48),(a1,R0+.48),(a1,R0))]; V=[];N=[];F=[]
        for yy,nn in ((-kal/2,-1),(kal/2,1)): o=len(V); V+=[(q[0],yy,q[1]) for q in Q]; N+=[(0,nn,0)]*4; F+=[(o,o+2,o+1),(o,o+3,o+2)] if nn>0 else [(o,o+1,o+2),(o,o+2,o+3)]
        for q0,q1,ss in ((1,2,1),(3,0,-1)): o=len(V); m=np.array([Q[q0][0]+Q[q1][0],0,Q[q0][1]+Q[q1][1]-2*zc]); m=m/np.linalg.norm(m)*ss; V+=[(Q[q0][0],-kal/2,Q[q0][1]),(Q[q1][0],-kal/2,Q[q1][1]),(Q[q1][0],kal/2,Q[q1][1]),(Q[q0][0],kal/2,Q[q0][1])]; N+=[m]*4; F+=[(o,o+1,o+2),(o,o+2,o+3)] if False else [(o,o+2,o+1),(o,o+3,o+2)]
        # yuz yonu normalden denetlenir
        V=np.array(V,float); N=np.array(N,float); G=[]
        for f in F: t=np.cross(V[f[1]]-V[f[0]],V[f[2]]-V[f[0]]); G.append(f if t@N[f[0]]>0 else (f[0],f[2],f[1]))
        L.append(P(V,G,N,KIR if i%2==0 else 'FFF1D8',1,.14))
    Y('kemer',L)
kemer()
def ipfener():   # sokagin ustunden gecen ip: bayraklar ve uc fener. x -1.5..1.5, z ~2.6
    L=[]; f=lambda x: 2.66-.34*(1-(x/1.5)**2); xs=np.linspace(-1.5,1.5,13); L.append(tup_([(x,0,f(x)) for x in xs],.014,5,kap=False,renk='F3E4C2',mal=4)); RN=['E5383B','F5C542','2FB58A','2E9BE6','FFF1D8','F58A1F']
    for i in range(12):
        x=(xs[i]+xs[i+1])/2; z=f(x)-.01; V=[(x-.10,0,z),(x+.10,0,z),(x,-.02,z-.22)]; c=RN[i%6]
        if i in (2,6,9): continue
        L.append(P(V,[(0,2,1)],[(0,-1.,.1)]*3,c,4,.1)); L.append(P(V,[(0,1,2)],[(0,1.,.1)]*3,c,4,.1))
    for x,c in ((-.85,'F5A623'),(.10,'E5383B'),(.95,'2FB58A')): z=f(x); L+=[tup_([(x,0,z),(x,0,z-.12)],.010,5,renk=PIR,mal=6),donel_([(0,-.17),(.06,-.16),(.12,-.05,c),(.125,.02,c),(.08,.12),(.03,.15),(0,.16)],(x,0,z-.27),10,renk=PIR,mal=6,par=.6)]+[kure_((x,0,z-.29),(.128,.128,.10),10,6,renk=c,mal=10,par=.5)]
    Y('ip_fener',L,None,.3,True)
ipfener()
def isaret(): Y('isaret',[tasi(birles([donel_([(0,0),(.05,.10),(.20,.34),(.24,.48),(.20,.64),(.10,.72),(0,.74)],n=20,renk='E5383B',mal=5,par=.7)]+[kure_((0,-.17,.49),(.11,.09,.11),12,8,renk='FFF6E3',mal=5,par=.6)]),(0,0,0))],None,.4)
isaret()
# Hayri Usta: torna bebek, beyaz biyik, bordo takke, yesil yelek. Boy ~2.1. Kol ayri (omuz ekseninde doner)
TEN='F2C296'
RUH=dict(sevin=dict(kas=.020,agiz='acik',bas=(-5,-4,-6),kol='havada'),gurur=dict(goz='kapali',kas=.016,agiz='gulus',bas=(5,-8,8)),uyku=dict(goz='uyku',kas=.004,agiz='gulus',bas=(15,5,4),kol='yanak'),saskin=dict(goz='iri',kas=.042,agiz='o',bas=(-2,0,-5)),
    dusun=dict(goz='yukari',kas='tek',agiz='gulus',bas=(-6,-2,-7),kol='cene'),goz=dict(goz='kirp',kas='kirp',agiz='gulus',bas=(-7,-1,-8)))   # pencerelerdeki portreler: tools/art3/uu_portre.py
def usta(ad='usta',sev=False,ruh=None):
    z=1.32;R0=.44;Q=RUH.get(ruh,{}); yon=lambda a_,e_: np.array([np.sin(a_)*np.cos(e_),-np.cos(a_)*np.cos(e_),np.sin(e_)])
    GOM='DADDDB'; L=[donel_([(0,0),(.46,0),(.50,.06),(.495,.14,'4A3322'),(.48,.22,GOM,4,.12),(.47,.50,GOM,4,.12),(.43,.74,GOM,4,.12),(.34,.90,GOM,4,.12),(.20,.965,TEN),(.16,1.04)],n=32,sert=30,renk='4A3322',mal=5,par=.42)]
    # hakim yaka ve on pat: gomlek duz beyaz bir leke gibi durmasin
    L+=[tasi(donel_([(.205,.0),(.255,-.01),(.262,.03),(.238,.075),(.200,.080)],n=30,renk='CFD6DB',mal=4,par=.12),(0,-.012,.925),rot('x',5)),kutu_((0,-.452,.60),(.085,.030,.52),.014,rot('x',-13),1,renk='CDD5DB',mal=4,par=.1)]
    # ince mavi cizgiler: gomlegin onu ten rengiyle karismasin
    ry=lambda z_: np.interp(z_,[.14,.22,.50,.74,.90],[.495,.48,.47,.43,.34])
    for x in (.078,.122,.166):
        for s in (1,-1): L.append(tup_([(s*x*k_,-np.sqrt(max(1e-4,(ry(q)+.0015)**2-(x*k_)**2)),q) for q,k_ in zip(np.linspace(.20,.885,9),np.linspace(1.04,.80,9))],.0062,5,renk='7FA2C6',mal=4,par=.08))
    # yelek: onde acik kabuk
    yz=lambda z_: np.interp(z_,[.15,.22,.50,.66,.76,.84,.90,.95],[.505,.500,.490,.468,.446,.408,.360,.290])+.030
    f=lambda p: np.maximum(np.maximum(np.abs(np.linalg.norm(p[...,:2],axis=-1)-yz(p[...,2]))-.026,np.abs(p[...,2]-.545)-.375),.13+.16*np.clip((p[...,2]-.62)/.3,0,1)-np.abs(p[...,0])-10*np.clip(p[...,1]+.0,0,1)); L.append(govde(f,(-.62,-.62,.12),(.62,.62,1.0),.024,renk='1F6B52',mal=4,par=.12,hedef=3000))
    for s in (1,-1):
        for zz in (.34,.50,.66): L.append(kure_((s*.175,-.505+.02*(zz-.3),zz),(.030,.022,.030),8,6,renk=PIR,mal=6,par=.7))
    for zz in (.40,.56,.72): L.append(kure_((0,-.502+.23*max(0,zz-.40),zz),(.024,.016,.024),8,6,renk='4F78A3',mal=5,par=.5))
    L+=[tup_(egri([(-.18,-.50,.52),(-.05,-.535,.42),(.10,-.525,.44),(.19,-.50,.50)],12),.012,6,renk=PIR,mal=6,par=.75)]
    # bas
    GV=L; L=[]
    L+=[kure_((0,0,z),(R0,R0*.98,R0*.97),30,20,renk=TEN,mal=9,par=.32),kure_((0,-R0*1.0,z-.04),(.085,.10,.078),14,10,renk='EFA57F',mal=9,par=.35)]
    for s in (1,-1):
        hal=Q.get('goz','acik'); hal={'kirp':'kapali' if s>0 else 'acik'}.get(hal,hal); k_=1.13 if hal=='iri' else 1; bx,bz=(.016,.024) if hal=='yukari' else (0,0)
        a=np.radians(s*21); e=np.radians(9); c=yon(a,e)*R0
        if hal in ('kapali','uyku'): T_=np.linspace(-1,1,11); L.append(tup_([tuple(np.array([0,0,z])+yon(a+np.radians(9.5*t),e+np.radians((4.2*(1-t*t)-1.6)*(1 if hal=='kapali' else -1)))*R0*1.008) for t in T_],.006+.010*(1-T_**2)**.5,7,renk='3A2216',mal=5,par=.3))
        else: L+=[kure_((c[0],c[1]+.012,z+c[2]),(.070*k_,.034,.084*k_),14,10,renk='FFFFFF',mal=5,par=.8),kure_((c[0]*.97+bx,c[1]-.020,z+c[2]-.006+bz),(.043,.020,.056),12,8,renk='4A2A17',mal=5,par=.8),kure_((c[0]*.97+bx,c[1]-.034,z+c[2]-.008+bz),(.024,.012,.032),9,6,renk='160D08',mal=5,par=.85),kure_((c[0]-.014+bx,c[1]-.043,z+c[2]+.022+bz*.6),(.012,.008,.013),6,5,renk='FFFFFF',mal=5,par=.8)]
        kq=Q.get('kas',0); kd_,ke_=(kq,0) if not isinstance(kq,str) else {'tek':((.040,.10) if s<0 else (-.014,-.22)),'kirp':((-.016,-.10) if s>0 else (.022,0))}[kq]
        a=np.radians(s*22); e=np.radians(22); c=yon(a,e)*R0*1.02; c[2]+=kd_; c[1]+=kd_*.45-(.022 if ruh else 0); L.append(tup_(egri([(c[0]-s*.080,c[1]-.008,z+c[2]+.018+ke_*.08),(c[0],c[1]-.014,z+c[2]+.036),(c[0]+s*.095,c[1]+.024,z+c[2]-.014-ke_*.095)],9),np.array([.020,.026,.030,.031,.031,.029,.026,.021,.014]),7,renk='F3F1EC',mal=9,par=.15))
        a=np.radians(s*43); e=np.radians(-12); c=np.array([np.sin(a)*np.cos(e),-np.cos(a)*np.cos(e),np.sin(e)])*R0*.985; L.append(tasi(kure_((0,0,0),(.080,.020,.058),12,6,renk='F0957A',mal=9,par=.1),(c[0],c[1],z+c[2]),rot('z',s*43)))
        L.append(kure_((s*R0*.99,.02,z-.01),(.055,.075,.10),12,8,renk='EDB286',mal=9,par=.3))
        L.append(tup_(egri([(s*.012,-R0*1.03,z-.135),(s*.13,-R0*1.02,z-.150),(s*.25,-R0*.90,z-.175),(s*.335,-R0*.70,z-.130),(s*.345,-R0*.66,z-.085)],14),np.array([.050,.060,.068,.073,.075,.075,.072,.067,.060,.051,.041,.031,.021,.012]),9,renk='F8F6F1',mal=9,par=.15))
    # agiz (biyigin altinda gulus)
    ag=Q.get('agiz','acik' if sev else 'dis')
    if ag=='gulus': L.append(tup_(egri([(-.090,-R0*.880,z-.226),(-.046,-R0*.905,z-.252),(0,-R0*.912,z-.260),(.046,-R0*.905,z-.252),(.090,-R0*.880,z-.226)],13),np.array([.006,.010,.013,.015,.016,.016,.016,.016,.016,.015,.013,.010,.006]),7,renk='9A3F36',mal=5,par=.3))
    elif ag=='o': L+=[tasi(kure_((0,0,0),(.060,.034,.074),16,10,renk='7E2622',mal=5,par=.4),(0,-R0*.880,z-.262),rot('x',-30))]
    elif ag=='dis': L.append(tasi(kure_((0,0,0),(.105,.03,.050),14,8,renk='8E2F2A',mal=5,par=.4),(0,-R0*.905,z-.232),rot('x',-24))); L.append(tasi(kure_((0,0,0),(.082,.02,.016),12,5,renk='FFFFFF',mal=5,par=.5),(0,-R0*.95,z-.207),rot('x',-24)))
    else: L+=[tasi(kure_((0,0,0),(.150,.040,.095),20,12,renk='7E2622',mal=5,par=.4),(0,-R0*.850,z-.262),rot('x',-30)),tasi(kure_((0,0,0),(.118,.03,.026),16,7,renk='FFFFFF',mal=5,par=.5),(0,-R0*.925,z-.208),rot('x',-26)),tasi(kure_((0,0,0),(.090,.03,.040),14,8,renk='E8605A',mal=9,par=.3),(0,-R0*.835,z-.322),rot('x',-36))]
    # saclar: yanlarda ve arkada beyaz
    g=lambda p: np.maximum(np.maximum(elips(p,(0,.03,z),(R0*1.075,R0*1.07,R0*1.03)),-(p[...,1]+.02+(p[...,2]-z)*.10)),np.maximum(z-.24-p[...,2],p[...,2]-z-.25)); L.append(govde(g,(-.56,-.56,z-.5),(.56,.56,z+.5),.028,renk='EFEDE8',mal=9,par=.15,hedef=1600))
    # orme takke
    zt=z+(.050 if ruh else 0)
    kd=[(R0*1.0*np.cos(q)**.92 if q<1.5 else 0,zt+.285+.285*np.sin(q)) for q in np.linspace(0,np.pi/2,11)]
    L+=[donel_([(R0*.935,zt+.205),(R0*.985,zt+.200),(R0*1.005,zt+.215),(R0*1.010,zt+.275),(R0*.99,zt+.292)]+[(x*.965,q) for x,q in kd[1:]],n=40,sert=42,renk='8E1F33',mal=4,par=.10)]
    for i in range(36): a=2*np.pi*i/36; L.append(tup_([(R0*1.005*np.cos(a),R0*1.005*np.sin(a),zt+.212),(R0*1.008*np.cos(a),R0*1.008*np.sin(a),zt+.280)],.012,5,renk='A62B41',mal=4,par=.1))
    for k in range(2,9,2): L.append(simit_((0,0,kd[k][1]),kd[k][0]*.965,.010,32,5,renk='A62B41',mal=4,par=.1))
    if ruh:   # portre: bas boyundan egilir, kollar ruh haline gore
        R_=rot('y',Q['bas'][0])@rot('x',Q['bas'][1])@rot('z',Q['bas'][2]); pv=np.array([0,0,.94]); H=birles(L); L=GV+[tasi(H,tuple(pv-R_@pv),R_)]; kl=Q.get('kol','yan'); KF='9DB9D4'
        kolu=lambda K_,r0=.116,r1=.092: [tup_(K_,np.linspace(r0,r1,len(K_)),11,renk=GOM,mal=4,par=.14),tup_([tuple(K_[-2]),tuple(K_[-1])],r1*1.13,11,renk=KF,mal=4,par=.14)]
        for s in (1,-1):
            L.append(kure_((s*.425,-.03,.79),(.128,.122,.126),14,10,renk=GOM,mal=4,par=.14))
            if kl=='havada':
                K=egri([(s*.43,-.03,.80),(s*.585,-.10,.76),(s*.68,-.16,.95),(s*.685,-.20,1.17)],14); L+=kolu(K); el=np.array([s*.690,-.21,1.30]); L.append(kure_(tuple(el),(.105,.092,.100),14,10,renk=TEN,mal=9,par=.3))
                for q in range(4): L.append(kure_((el[0]+s*(-.066+q*.043),el[1]-.066,el[2]+.030),(.029,.045,.052),8,6,renk=TEN,mal=9,par=.3))
                L.append(tasi(kure_((0,0,0),(.030,.034,.066),8,6,renk=TEN,mal=9,par=.3),(el[0]-s*.055,el[1]-.092,el[2]-.030),rot('y',s*62)))
            elif kl=='cene' and s>0:
                K=egri([(.43,-.03,.80),(.64,-.20,.56),(.47,-.47,.52),(.250,-.50,.765)],16); L+=kolu(K); el=np.array([.190,-.505,.880]); L.append(kure_(tuple(el),(.094,.082,.092),14,10,renk=TEN,mal=9,par=.3)); L.append(tasi(kure_((0,0,0),(.031,.032,.100),9,7,renk=TEN,mal=9,par=.3),(.262,-.470,.985),rot('y',16))); L.append(tasi(kure_((0,0,0),(.033,.034,.078),9,7,renk=TEN,mal=9,par=.3),(.095,-.480,.930),rot('y',-50)))
                for q in range(3): L.append(kure_((.128+q*.012,-.560+q*.008,.900-q*.044),(.052,.034,.026),8,6,renk=TEN,mal=9,par=.3))
            elif kl=='yanak':
                K=egri([(.43,-.03,.80),(.68,-.16,.56),(.58,-.40,.58),(.445,-.44,.80)],16) if s>0 else egri([(-.43,-.03,.80),(-.50,-.36,.52),(-.05,-.60,.46),(.33,-.54,.72)],18); L+=kolu(K); 
                L.append(tasi(kure_((0,0,0),(.050,.092,.135),14,10,renk=TEN,mal=9,par=.3),(.425 if s>0 else .385,-.395 if s>0 else -.470,.945 if s>0 else .905),rot('y',-16)))
                for q in range(3): L.append(tasi(kure_((0,0,0),(.028,.026,.080),8,6,renk=TEN,mal=9,par=.3),((.400 if s>0 else .356)+0*q,(-.352 if s>0 else -.418)-q*.042,1.055 if s>0 else 1.015),rot('y',-16)))
            else: K=egri([(s*.43,-.03,.80),(s*.585,-.07,.58),(s*.615,-.12,.34),(s*.58,-.20,.10)],14); L+=kolu(K)
        return Y(ad,L,0,.7)
    L=GV+L
    # sol kol (karnina dayali)
    if sev: return Y(ad,L,0,.7)
    K=egri([(-.43,-.03,.80),(-.60,-.14,.60),(-.52,-.40,.50),(-.32,-.50,.52)],12); L+=[kure_((-.425,-.03,.79),(.126,.120,.124),14,10,renk=GOM,mal=4,par=.14),tup_(K,np.linspace(.115,.092,12),11,renk=GOM,mal=4,par=.14),tup_([tuple(K[-3]),tuple(K[-2]),tuple(K[-1])],.104,11,renk='9DB9D4',mal=4,par=.14),kure_(tuple(K[-1]),(.095,.085,.095),12,8,renk=TEN,mal=9,par=.3)]
    for t in (-.03,.02,.07): L.append(tasi(kure_((0,0,0),(.030,.062,.028),8,6,renk=TEN,mal=9,par=.3),(-.235,-.52,.50+t),rot('z',70)))
    Y(ad,L,0,.7)
    # sag kol: omuzdan yukari, acik el. Donme noktasi (0,0,0) = omuz
    K=egri([(0,0,0),(.16,-.06,-.02),(.27,-.10,.18),(.30,-.12,.46)],12); A=[kure_((0,0,-.01),(.126,.120,.124),14,10,renk=GOM,mal=4,par=.14),tup_(K,np.linspace(.118,.092,12),11,renk=GOM,mal=4,par=.14),donel_([(.096,0),(.108,.02),(.108,.07),(.096,.09)],(.30,-.12,.40),14,renk='9DB9D4',mal=4,par=.14),kure_((.305,-.12,.59),(.100,.055,.105),14,10,renk=TEN,mal=9,par=.3)]
    for i,(x,z_,ac,b) in enumerate(((-.082,.69,18,.075),(-.030,.725,6,.088),(.028,.728,-5,.088),(.082,.700,-17,.076))): A.append(tasi(kure_((0,0,0),(.029,.030,b),8,7,renk=TEN,mal=9,par=.3),(.305+x,-.12,z_),rot('y',-ac)))
    A.append(tasi(kure_((0,0,0),(.031,.032,.075),8,7,renk=TEN,mal=9,par=.3),(.305-.115,-.13,.60),rot('y',-58))); Y('usta_kol',A,None,.5)
    if CIK_EK:   # acilis resmi icin ayna kol
        M=birles(A); V=M[0]*np.array([-1,1,1]); N=M[2]*np.array([-1,1,1]); Y('usta_kol_s',(V,M[1][:,[0,2,1]],N)+tuple(M[3:]),None,.5)
CIK_EK=os.environ.get('ACILIS')
if CIK_EK: CIK=CIK_EK; SEC=[]; usta(); usta('usta_sev',True)
else: usta()
