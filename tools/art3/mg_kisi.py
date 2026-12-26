# Misafirler: haciyatmaz (yumurta) bicimli kisiler. z=0 taban, yuz -y yonunde. Boy ~2.3
from mgkit import *
import sys
CIK=K+'/model'
ZC,HH=1.12,1.12
def yr(z): u=np.clip((np.asarray(z,float)-ZC)/HH,-1,1); return np.sqrt(np.maximum(1-u*u,0))*(.865-.095*u-.045*u*u)
def yuz(x,z,e=0.): r=yr(z)+e; return (x,-math.sqrt(max(float(r)**2-x*x,0)),z)
def yumurta(bant,n=40,par=.38):
    """bant: [(z_ust, renk, mal)] alttan uste"""
    L=[]; z0=0.; 
    for zu,q,m in bant:
        k=max(3,int(round((zu-z0)*9))+1); t=np.linspace(0,1,k); zz=z0+(zu-z0)*t; 
        if z0==0: zz=(1-np.cos(np.linspace(0,np.arccos(1-min(zu,2*HH)/HH),k+4)))*HH
        if zu>=2*HH-1e-6: a=np.arccos(np.clip((z0-ZC)/HH,-1,1)); zz=ZC+HH*np.cos(np.linspace(a,0,k+5))
        L.append(donel([(float(yr(z)),float(z)) for z in zz],n,sert=60,renk=q,mal=m,par=par)); z0=zu
    return L
def kesis(a,b,k=.05): return -bir(-a,-b,k)   # yumusak kesisim
def kabuk(e,kes,ust=2.75,alt=.6,hedef=2600,adim=.040,ek=None,yum=.05,**k):
    """yumurtanin uzerine e kalinlikta kabuk (sac, basortu); kes(p)>0 olan yer cikar"""
    def f(p):
        u=np.clip((p[...,2]-ZC)/HH,-1,1); r=np.hypot(np.hypot(p[...,0],p[...,1])/np.maximum(.865-.095*u-.045*u*u,.3),(p[...,2]-ZC)/HH); s=(r-1)*.80-e; s=kesis(s,kes(p),yum); return s if ek is None else bir(s,ek(p),.07)
    return govde(f,(-1.15,-1.2,alt),(1.15,1.2,ust),adim,hedef=hedef,**k)
def yuz_kenar(rx,rz,zc,e,r,a=(0,360),n=40,**k): t=np.radians(np.linspace(a[0],a[1],n,endpoint=a[1]-a[0]<360)); return boru([yuz(math.cos(q)*rx,zc+math.sin(q)*rz,e) for q in t],r,8,kap=a[1]-a[0]>=360,**k)
def goz(x=.235,z=1.50,s=1.,q='2A2130',kirpik=False):
    L=[]
    for i in (1,-1):
        c=yuz(i*x,z,-.012); L.append(kure(.082*s,.045*s,.112*s,12,8,renk=q,par=.92).don('z',i*18).yer(*c)); d=yuz(i*x-.022,z+.040*s,.030*s); L.append(kure(.025*s,.012,.030*s,7,5,renk='FFFFFF',mal=ISIK).yer(*d)); d=yuz(i*x+.028,z-.045*s,.030*s); L.append(kure(.012*s,.008,.014*s,6,4,renk='FFFFFF',mal=ISIK).yer(*d))
        if kirpik:
            for a in (0,1): p=[yuz(i*(x+.062+.014*a),z+.055-.05*a,.012),yuz(i*(x+.125+.020*a),z+.105-.055*a,.030)]; L.append(boru(p,[.020,.008],5,renk=q,par=.4))
    return L
def kas(q,x=.24,z=1.70,egim=0.,en=.15,kal=.034,kavis=.035):
    L=[]
    for i in (1,-1):
        P=[]
        for t in np.linspace(-1,1,7): xx=i*(x+t*en*.75); zz=z+egim*t*en+kavis*(1-t*t); P.append(yuz(xx,zz,.012))
        L.append(boru(P,kal*np.array([.55,.9,1,1,.95,.8,.45]),6,renk=q,mal=TUY,par=.1))
    return L
def yanak(q='F08A7A',x=.42,z=1.30,s=1.): return [kure(.095*s,.030,.070*s,10,6,renk=q,par=.05,mal=TUY).don('z',i*32).yer(*yuz(i*x,z,-.016)) for i in (1,-1)]
def burun(q,z=1.36,r=.085,b=1.): return [kure(r,r*b,r*.92,12,8,renk=q,par=.3).yer(*yuz(0,z,.030))]
def agiz(tur='gul',q='8E2F35',z=1.17,w=.13):
    if tur=='gul': P=[yuz(x,z-.055*(1-(x/w)**2),.004) for x in np.linspace(-w,w,9)]; return [boru(P,.020,6,renk=q,par=.3)]
    if tur=='somurt': P=[yuz(x,z-.045+.050*(1-(x/w)**2),.004) for x in np.linspace(-w,w,9)]; return [boru(P,.022,6,renk=q,par=.3)]
    if tur=='ruj':   # dudak
        L=[kure(.072,.030,.032,10,6,renk=q,par=.65).don('y',i*14).yer(*yuz(i*.045,z+.012,.002)) for i in (1,-1)]; return L+[kure(.075,.032,.036,10,6,renk=q,par=.65).yer(*yuz(0,z-.026,.002))]
    if tur=='acik': a=yuz(0,z,.002); return [kure(.115,.035,.085,14,8,renk='6B1F2A',par=.3).yer(*a),kure(.065,.03,.035,10,6,renk='F0706A',par=.4).yer(a[0],a[1]-.012,a[2]-.040),kutu(.13,.03,.030,.012,1,renk='FFFFFF',par=.5).yer(a[0],a[1]-.018,a[2]+.052)]
def gozluk(q='2B3A67',x=.235,z=1.50,r=.165,kedi=False,yas=1.0):
    L=[]
    for i in (1,-1):
        P=[]
        for a in np.linspace(0,2*np.pi,20,endpoint=False): xx=math.cos(a)*r*1.08; zz=math.sin(a)*r*yas; zz+=(.075*max(0,math.cos(a-.75))**3 if kedi else 0); xx+=(.05*max(0,math.cos(a-.75))**3 if kedi else 0); P.append(yuz(i*(x+xx),z+zz,.075))
        L.append(boru(P,.024,6,kap=True,renk=q,par=.7)); L.append(boru(egri([yuz(i*(x+r*1.08),z+.02,.07),yuz(i*.60,z+.05,.05),(i*.70,-.02,z+.06)],8),.020,5,renk=q,par=.7))
    L.append(boru([yuz(-(x-r*1.08),z+.02,.078),yuz(0,z+.045,.085),yuz(x-r*1.08,z+.02,.078)],.022,6,renk=q,par=.7)); return L
def kol(q,el,x=1,ac=35,uz=.42,z=.92,one=.25,mal=KUMAS):
    r=float(yr(z)); a=np.array([x*(r-.06),-.05,z]); b=a+np.array([x*math.sin(math.radians(ac))*uz,-one,-math.cos(math.radians(ac))*uz]); m=(a+b)/2+np.array([x*.05,.02,0]); return [boru(egri([a,m,b],8),np.linspace(.150,.115,8),9,renk=q,mal=mal,par=.15),kure(.115,nu=12,nv=8,renk=el,par=.3).yer(*b)],b
TEN=['F7CBA4','F0B98C','FAD7B8','D99A6C']
# ---------------- kisiler ----------------
def kaynana():
    t='F6C9A6'; el='7A3E86'; L=yumurta([(.10,koyu(el,.8),KUMAS),(.98,el,KUMAS),(2*HH,t,DUZ)])
    sac='B9B3C9'
    def kes(p): return np.maximum(np.minimum(-p[...,1]-.16,1.93-.42*np.abs(p[...,0])**2-p[...,2]),1.02-p[...,2])
    L.append(kabuk(.095,kes,ek=lambda p:np.minimum(elips(p,(0,.10,2.42),(.40,.38,.31)),elips(p,(0,-.42,2.05),(.46,.24,.17))),renk=sac,mal=TUY,par=.16,hedef=3200))
    for i in range(3): L.append(simit(.20+.07*i,.016,22,5,renk=koyu(sac,.80),mal=TUY,par=.1).yer(0,.10,2.70-.055*i-.03*i*i))
    for s in (1,-1): L.append(kure(.052,nu=10,nv=7,renk='FFF6E6',par=.9).yer(s*.735,-.10,1.20)); 
    L+=goz(z=1.50,kirpik=True)+gozluk('C2334A',kedi=True)+kas('8D86A3',z=1.775,egim=.62,kavis=.02)+burun(kar(t,'E58E7A',.35),r=.080,b=1.15)+agiz('ruj','C2334A',z=1.13)+yanak('F0917F',z=1.27)
    for a in np.linspace(-1.05,1.05,13): r=float(yr(1.0))+.02; L.append(kure(.052,nu=9,nv=6,renk='FFF6E6',par=.9).yer(math.sin(a)*r,-math.cos(a)*r,.985-.07*math.cos(a)))
    k,b=kol(el,t,1,40,.40); L+=k; k,b2=kol(el,t,-1,30,.36); L+=k
    c=b2+np.array([-.02,-.10,-.34]); L.append(kutu(.52,.24,.40,.09,3,renk='F2C14E',par=.6).yer(*c)); L.append(boru(egri([c+np.array([-.17,0,.18]),c+np.array([-.13,0,.40]),c+np.array([.13,0,.40]),c+np.array([.17,0,.18])],12),.028,6,renk='D49A2C',par=.6)); L.append(kutu(.12,.05,.10,.03,2,renk='FFF0C0',mal=METAL,par=.8).yer(c[0],c[1]-.13,c[2]+.02)); return L
def teyze():
    t='F7CBA4'; el='2F9E8F'; L=yumurta([(.10,koyu(el,.8),KUMAS),(1.02,el,KUMAS),(2*HH,t,DUZ)]); ort='F2709C'
    kes=lambda p:-np.minimum(np.hypot(p[...,0]/.56,(p[...,2]-1.44)/.50)-1,1)*.45*np.where(p[...,1]<-.02,1,0)-np.where(p[...,1]>=-.02,.4,0)
    def kes(p): yuzde=(1-np.hypot(p[...,0]/.555,(p[...,2]-1.43)/.505))*.42; return np.maximum(np.minimum(yuzde,-p[...,1]-.02),.90-p[...,2])
    L.append(kabuk(.075,kes,ek=lambda p:np.minimum(koni(p,(0,-.70,.98),(-.20,-.80,.62),.13,.09),koni(p,(0,-.70,.98),(.20,-.80,.62),.13,.09)),alt=.4,renk=ort,mal=KUMAS,par=.22,hedef=3000))
    L.append(yuz_kenar(.560,.512,1.43,.055,.040,renk=kar(ort,'FFFFFF',.35),mal=KUMAS,par=.2)); L.append(kure(.12,.09,.10,12,8,renk=ort,mal=KUMAS,par=.2).yer(0,-.80,.93)); r=np.random.RandomState(3); Q=[]
    for i in range(900):   # basortu cicekleri (esit dagilmis)
        a=r.uniform(-np.pi,np.pi); z=r.uniform(1.0,2.12); q=float(yr(z))+.078; p=np.array([math.sin(a)*q,-math.cos(a)*q,z])
        if p[1]<0 and math.hypot(p[0]/.70,(z-1.43)/.66)<1 or any(np.linalg.norm(p-b)<.27 for b in Q): continue
        Q.append(p); n=np.array([math.sin(a),-math.cos(a),.12+.5*max(z-1.5,0)]); n/=np.linalg.norm(n); L.append(_puan(p,n,.050,'FFF3DC'))
    L+=goz(z=1.47)+kas('6B4630',z=1.68,egim=-.18)+burun(kar(t,'E58E7A',.35))+agiz('acik',z=1.13)+yanak(z=1.25)
    k,b=kol(el,t,1,14,.30,one=.52); L+=k; k,b2=kol(el,t,-1,14,.30,one=.52); L+=k; m=(b+b2)/2+np.array([0,-.10,.02]); L.append(donel([(.0,0),(.42,0),(.50,.05),(.52,.16),(.48,.16),(.45,.07),(.0,.06)],28,renk='FFFFFF',mal=SERAMIK,par=.8).yer(*m))
    for i in range(7): a=i*2*np.pi/6; q=0 if i==6 else .27; L.append(kutu(.17,.17,.10,.03,2,renk='D9943C',par=.6).don('z',45+math.degrees(a)).yer(m[0]+math.cos(a)*q,m[1]+math.sin(a)*q,m[2]+.12)); L.append(kure(.034,nu=6,nv=4,renk='7FBF5A',par=.2).yer(m[0]+math.cos(a)*q,m[1]+math.sin(a)*q,m[2]+.185))
    return L
def _puan(p,n,r,q):
    u=np.cross(n,(0,0,1)); u/=np.linalg.norm(u); w=np.cross(n,u); L=[]
    for i in range(5): a=i*2*np.pi/5; c=p+(u*math.cos(a)+w*math.sin(a))*r*.80; L.append(kure(r*.62,nu=6,nv=4,renk=q,mal=KUMAS,par=.1).olc(1,1,1).yer(*c))
    return birles(L+[kure(r*.52,nu=6,nv=4,renk='F6B432',mal=KUMAS,par=.1).yer(*(p+n*.018))])
def amca():
    t='F0B98C'; el='F28C38'; L=yumurta([(.10,koyu('4A5D8C',.8),KUMAS),(.52,'4A5D8C',KUMAS),(1.0,el,KUMAS),(2*HH,t,DUZ)]); sac='4A3A3E'
    def kes(p): return np.maximum(np.minimum(-p[...,1]-.20,2.05-p[...,2]),1.28-p[...,2])
    L.append(kabuk(.075,kes,renk=sac,mal=TUY,par=.1,hedef=1800)); kas_='7E8C5A'   # kasket
    L.append(donel([(.735,1.90),(.80,1.93),(.82,2.02),(.74,2.20),(.50,2.32),(.0,2.36)],34,renk=kas_,mal=KUMAS,par=.12)); L.append(kure(.62,.40,.055,22,8,renk=koyu(kas_,.86),mal=KUMAS,par=.12).don('x',8).yer(0,-.72,1.93)); L.append(kure(.06,.06,.035,8,5,renk=koyu(kas_,.8),mal=KUMAS).yer(0,0,2.37))
    L+=goz(z=1.50)+kas(sac,z=1.70,egim=-.12,kal=.046)+burun(kar(t,'E58E7A',.40),z=1.35,r=.105,b=1.1)+yanak(z=1.27,x=.46)
    for s in (1,-1): P=egri([yuz(s*.02,1.225,.045),yuz(s*.14,1.20,.055),yuz(s*.27,1.195,.040),yuz(s*.37,1.27,.030)],10); L.append(boru(P,np.array([.070,.078,.080,.078,.072,.062,.050,.038,.026,.012]),8,renk=sac,mal=TUY,par=.1))
    L+=[kure(.055,.03,.028,8,5,renk='A8483F',par=.4).yer(*yuz(0,1.105,0))]
    for z in (.66,.80,.94): L.append(kure(.036,.02,.036,8,5,renk='FFF3DC',par=.5).yer(*yuz(0,z,.0)))
    for s in (1,-1): L.append(kure(.10,.06,.13,10,7,renk=t,par=.3).yer(s*.735,.02,1.42)); c=boru([yuz(s*.10,1.0,.02),yuz(s*.30,.90,.03)],[.07,.03],6,yas=.4,renk='FFF3DC',mal=KUMAS); L.append(c)
    k,b=kol(el,t,1,14,.30,one=.50); L+=k; k,b2=kol(el,t,-1,14,.30,one=.50); L+=k; m=(b+b2)/2+np.array([0,-.08,-.06]); L.append(birles([kure(.50,.40,.40,32,13,dilim=['2E8B47','86C75E']*7,par=.6)]).don('y',90).don('z',14).yer(*m)); return L
def cocuk():
    t='FAD7B8'; el='E8503A'; L=yumurta([(.10,'2B3A67',KUMAS),(.45,'3C5CA8',KUMAS),(.60,el,KUMAS),(.72,'FFF3DC',KUMAS),(.84,el,KUMAS),(.98,'FFF3DC',KUMAS),(2*HH,t,DUZ)]); sac='8A4B2A'
    def kes(p): return np.maximum(np.minimum(-p[...,1]-.20,1.88+.09*np.sin(p[...,0]*13)-p[...,2]),1.34-p[...,2])
    L.append(kabuk(.085,kes,ek=lambda p:np.minimum(koni(p,(.05,-.05,2.25),(.20,-.22,2.52),.12,.04),koni(p,(-.12,-.02,2.24),(-.18,-.10,2.46),.10,.03)),renk=sac,mal=TUY,par=.12)); L+=goz(z=1.46,s=1.15)+kas(sac,z=1.69,egim=-.2,kal=.026)+burun(kar(t,'E58E7A',.4),z=1.33,r=.058)+agiz('acik',z=1.13)+yanak(z=1.24)
    for s in (1,-1): L.append(kure(.09,.05,.115,10,7,renk=t,par=.3).yer(s*.745,.02,1.40))
    for x,z in ((-.36,1.30),(-.30,1.27),(.33,1.28),(.39,1.31),(.36,1.25)): L.append(kure(.014,nu=5,nv=4,renk='C98A5E').yer(*yuz(x,z,.012)))
    return birles(L).olc(.80)
def anne(eller='terlik',yuzu='kararli'):
    t='F9CDA6'; el='F6C64B'; L=yumurta([(.10,koyu('3C7DD9',.85),KUMAS),(.99,'3C7DD9',KUMAS),(2*HH,t,DUZ)]); sac='5A3227'; ban='E8412F'
    def kes(p): return np.maximum(np.minimum(-p[...,1]-.12,1.90-.35*np.abs(p[...,0]-.18)**1.7-p[...,2]),1.04-p[...,2])
    L.append(kabuk(.110,kes,ek=lambda p:np.minimum(np.minimum(elips(p,(-.68,-.02,1.16),(.24,.34,.26)),elips(p,(.68,-.02,1.16),(.24,.34,.26))),elips(p,(-.14,-.46,2.02),(.52,.24,.19))),renk=sac,mal=TUY,par=.22,hedef=3600))
    # puantiyeli bandana: basin ustunden gecen genis serit, tepede fiyonk
    def serit(U,V):
        a=U; z0=1.97+.34*np.cos(a)*0; r=.0; b=.20*(V-.5); th=a; y=b*2.0+.13; q=1.0; X=np.sin(th)*.80; Z=1.42+np.cos(th)*.985; e=.0; return np.stack([X*np.sqrt(np.maximum(1-(y*.55)**2,.1)),y+.0*X,Z*(1-.055*np.abs(V-.5)**2*4)+.0],-1)
    L.append(yuzey(serit,46,6,(-1.72,1.72),(0,1),renk=ban,mal=KUMAS,par=.18)); L.append(yuzey(lambda U,V:serit(U,V)*np.array([.97,1,1])-np.array([0,0,.02]),46,3,(-1.72,1.72),(0,1),ters=True,renk=koyu(ban,.7),mal=KUMAS,par=.1))
    r=np.random.RandomState(2); 
    for i in range(27):
        a=-1.62+i*3.24/26; v=.24 if i%2 else .76; c=serit(np.array(a),np.array(v)); n=np.array([math.sin(a),0,math.cos(a)]); u=np.array([0,1,0.]); w=np.cross(n,u); P=[c+n*.012+(u*math.cos(q)+w*math.sin(q))*.040 for q in np.arange(9)*2*np.pi/9]; L.append(O(np.vstack([P,c+n*.016]),[(j,(j+1)%9,9) for j in range(9)] if np.cross(P[1]-P[0],P[2]-P[1])@n>0 else [((j+1)%9,j,9) for j in range(9)],np.tile(n,(10,1)),'FFF3DC',KUMAS,.1))
    for q in (1,-1): L.append(kure(.21,.10,.13,14,9,renk=ban,mal=KUMAS,par=.18).don('y',-q*28).yer(q*.20,.02,2.52)); L.append(kure(.030,.02,.030,7,5,renk='FFF3DC',mal=KUMAS).yer(q*.22,-.085,2.55)); L.append(kure(.024,.02,.024,7,5,renk='FFF3DC',mal=KUMAS).yer(q*.32,-.065,2.60))
    L.append(kure(.085,.10,.085,10,7,renk=koyu(ban,.9),mal=KUMAS,par=.18).yer(0,.0,2.47))
    # onluk
    def onl(U,V): x=(U-.5)*2; z=.20+V*.80; q=np.array(yr(z))+.030; a=x*(.80-.22*V); return np.stack([np.sin(a)*q,-np.cos(a)*q,z],-1)
    L.append(yuzey(onl,16,9,(0,1),(0,1),renk='FFF3DC',mal=KUMAS,par=.15)); L.append(yuzey(lambda U,V:onl(U*.52+.24,V*.34+.18)*np.array([1.018,1.018,1]),10,5,(0,1),(0,1),renk='F6B432',mal=KUMAS,par=.15)); L.append(boru([onl(np.array(u),np.array(.53))*np.array([1.03,1.03,1]) for u in np.linspace(.22,.78,9)],.018,6,renk='FFF3DC',mal=KUMAS))
    L.append(yuz_kenar(.46,.22,1.10,.035,.030,a=(200,340),n=14,renk='FFF3DC',mal=KUMAS))
    if yuzu=='kararli': L+=goz(z=1.47,s=1.05,kirpik=True)+kas(sac,z=1.70,egim=.24,kal=.036)+burun(kar(t,'E58E7A',.35),z=1.34,r=.072)+agiz('gul','A8323A',z=1.17,w=.12)+yanak(z=1.25)
    elif yuzu=='saskin':
        for q in (1,-1): c=yuz(q*.235,1.48,-.010); L.append(kure(.125,.045,.145,14,9,renk='FFFFFF',par=.8).don('z',q*18).yer(*c)); d=yuz(q*.225,1.48,.028); L.append(kure(.058,.03,.066,10,7,renk='2A2130',par=.9).yer(*d)); L.append(kure(.018,.01,.02,6,4,renk='FFFFFF',mal=ISIK).yer(d[0]-.02,d[1]-.03,d[2]+.025))
        L+=kas(sac,z=1.77,egim=-.30,kal=.036)+burun(kar(t,'E58E7A',.35),z=1.33,r=.072)+yanak(z=1.24); a=yuz(0,1.12,.002); L+=[kure(.105,.035,.130,14,8,renk='6B1F2A',par=.3).yer(*a),kure(.065,.03,.05,10,6,renk='F0706A',par=.4).yer(a[0],a[1]-.012,a[2]-.070)]
    else: L+=goz(z=1.47,s=1.05,kirpik=True)+kas(sac,z=1.72,egim=-.15,kal=.036)+burun(kar(t,'E58E7A',.35),z=1.34,r=.072)+agiz('acik',z=1.15)+yanak(z=1.25)
    if eller=='terlik':   # sag el havada, terlik sallar
        a=np.array([.66,-.05,1.02]); b=np.array([1.12,-.30,1.52]); L+=[boru(egri([a,(1.00,-.12,1.12),b],9),np.linspace(.15,.115,9),9,renk='3C7DD9',mal=KUMAS,par=.15),kure(.125,nu=12,nv=8,renk=t,par=.3).yer(*b)]; import mg_esya; x=birles(mg_esya.anne_terligi()).olc(.62).don('x',-70).don('z',-20).don('y',24).yer(1.24,-.42,1.98); L.append(x); k,b2=kol('3C7DD9',t,-1,52,.30,one=.10,z=.86); L+=k
    else: k,b=kol('3C7DD9',t,1,45,.34); L+=k; k,b2=kol('3C7DD9',t,-1,45,.34); L+=k
    return L
KISI={'k_kaynana':kaynana,'k_teyze':teyze,'k_amca':amca,'k_cocuk':cocuk,'k_anne':anne,'k_anne_saskin':lambda:anne('bos','saskin'),'k_anne_mutlu':lambda:anne('bos','mutlu')}
if __name__=='__main__':
    for ad in (sys.argv[1:] or KISI): yaz(ad,KISI[ad](),CIK,0,.6)
