# Vizir 3B: cicekler. Her cicek iki ayrintida: c_<ad> (petek gozunun ustunde) ve k_<ad> (cimende, tarhta). z yukari, y uzak; taban z=0, yaricap ~1.
from kit import *
rs=np.random.RandomState(7)
def profil(u,tip):
    if tip=='oval': return np.sin(np.pi*(.12+.80*u**.8))**.75
    if tip=='genis': return np.sin(np.pi*(.07+.75*u**.9))**.55
    if tip=='sivri': return np.maximum(.10*(1-u),(4.2*u*(1-u)**.72*(.30+.70*u**.2))/1.55)
    if tip=='damla': return np.sin(np.pi*(.05+.90*u**1.25))**.9
def yap(L,w,m=4,k=3,tip='oval',egim=15,don=0,sark=.10,cuk=.05,r0=0.0,z0=0.0,ren='FFFFFF',dip=None,uc=None,gecis=(.05,.5),par=.22,mal=8,kertik=0.0,dal=0.0,wsal=0.0,orta=None,yuv=0.0):
    """tac/yaprak: +y yonunde uzar; egim derece yukari, don z cevresi. dip->ren->uc renk gecisi"""
    e=np.radians(egim); V=[];C=[];W=[]; us=np.linspace(0,1,m+1); vs=np.linspace(-1,1,k)
    for u in us:
        ww=max(w*float(profil(np.array(u),tip)),w*.03); r=L*u
        for v in vs:
            rr=r-(kertik*L*(1-abs(v))**1.5*max(0,u-.6)/.4 if kertik else 0)-yuv*L*v*v*max(0,u-.35)/.65
            z=r*np.sin(e)+cuk*L*v*v*(1-.35*u)-sark*L*u*u+dal*L*np.sin(v*5.2+u*4)*u
            V.append((v*ww,r0+rr*np.cos(e),z0+z)); c=R(ren)
            if dip is not None: t=float(yum(np.array(u),*gecis)); c=R(dip)*(1-t)+c*t
            if uc is not None: t=float(yum(np.array(u),.55,1.0)); c=c*(1-t)+R(uc)*t
            if orta is not None and k>2: c=c*(1-.55*(1-abs(v))*(1-u*.5))+R(orta)*.55*(1-abs(v))*(1-u*.5)
            C.append(np.append(c,0)); W.append(wsal*(.35+.65*u))
    V=np.array(V,float); G=V.reshape(m+1,k,3); du=np.gradient(G,axis=0); dv=np.gradient(G,axis=1); N=np.cross(dv,du); N/=np.maximum(np.linalg.norm(N,axis=-1,keepdims=True),1e-9); F=[]
    for p in range(m):
        for q in range(k-1): a=p*k+q; F+=[(a,a+1,a+k+1),(a,a+k+1,a+k)]
    X=P(V,F,N.reshape(-1,3),ren,mal,par,C=np.array(C)); X=X[:6]+(np.array(W),); return tasi(X,(0,0,0),rot('z',don)) if don else X
def halka_(n,L,w,don=0,oyna=3,**k):
    kk=dict(k); eg=kk.pop('egim',15); return [yap(L*rs.uniform(.95,1.04),w,don=360*i/n+don+rs.uniform(-oyna,oyna),egim=eg+rs.uniform(-oyna,oyna),**kk) for i in range(n)]
def kubbe(r,h,z,n=12,m=4,ren='FFC928',ren2=None,mal=1,par=.15):
    p=[(r*np.cos(t),z+h*np.sin(t)) for t in np.linspace(0,np.pi/2,m+1)]; X=donel_([(max(a,0),b) for a,b in p],n=n,sert=80,renk=ren,mal=mal,par=par)
    if ren2:
        C=X[3].copy(); u=(X[0][:,2]-z)/h; j=rs.uniform(0,1,len(C)); C[:,:3]=R(ren)*(1-j[:,None]*.6)+R(ren2)*j[:,None]*.6; X=X[:3]+(C,)+X[4:]
    return X
def mini(c,o,n=5,ren='FFFFFF',dip=None,orta='FFC928',don=None,tip='genis',m=1,k=2,w=.42,egim=18,kab=True,uc=None):
    L=halka_(n,o,o*w,m=m,k=k,tip=tip,egim=egim,ren=ren,dip=dip,uc=uc,cuk=.0,sark=.06,oyna=4)
    if kab: L.append(tasi(donel_([(.24*o,.04*o),(.17*o,.16*o),(0,.20*o)],n=5,sert=80,renk=orta,mal=5,par=.35)))
    d=don if don is not None else np.eye(3); return [tasi(p,c,d) for p in L]
def tel(a,b,r,ren,uc=None,ur=.05,n=4):
    L=[tup_([a,b],np.array([r,r*.7]),n,kap=False,renk=ren,mal=5,par=.3)]
    if uc: L.append(okta(b,ur,uc))
    return L
def okta(c,r,ren,mal=5,par=.35,z=1.0):
    V=np.array([(1,0,0),(0,1,0),(-1,0,0),(0,-1,0),(0,0,z),(0,0,-z)],float); F=[(0,1,4),(1,2,4),(2,3,4),(3,0,4),(1,0,5),(2,1,5),(3,2,5),(0,3,5)]; return tasi(P(V*r,F,V/np.linalg.norm(V,axis=1,keepdims=True),ren,mal,par),c)
def tomur(c,r,boy,ren,ren2,d=None,n=6): X=donel_([(0,0),(r*.7,.18*boy,ren2),(r,.42*boy),(r*.55,.80*boy),(0,boy)],n=n,sert=85,renk=ren,mal=8,par=.2); return tasi(X,c,d if d is not None else None)
YES,YES2='3E8F2C','78C043'
def yapraklar(n,L,w,don=0,egim=4,tip='damla',m=3,k=3,ren=YES,uc=YES2,**kk): return halka_(n,L,w,don=don,oyna=5,m=m,k=k,tip=tip,egim=egim,ren=ren,uc=uc,orta='B6DE7C',cuk=.10,sark=.12,par=.32,**kk)
def egik(x=0,y=0): return rot('y',x)@rot('x',-y)     # x: saga, y: one yatir
def yon(a,yat): return rot('z',a)@rot('x',-yat)       # +y yonune yatirilmis dik nesne

def papatya(d):
    if d: return halka_(9,1,.235,m=2,k=2,ren='FFFFFF',dip='EDE6C6',egim=10)+[kubbe(.30,.20,.02,7,2,'FFC21E')]
    return halka_(14,1,.165,m=4,k=3,ren='FFFFFF',dip='E4DDBC',egim=9,sark=.12)+halka_(11,.86,.15,m=3,k=3,ren='FFFFFF',dip='E4DDBC',egim=24,don=12,sark=.16)+[kubbe(.34,.24,.05,14,4,'FFC21E','F59A0E')]
def aycicegi(d):
    if d: return halka_(12,1,.20,m=2,k=2,tip='sivri',ren='FFC21A',egim=8)+[kubbe(.46,.16,.02,8,2,'5B3015')]
    return halka_(17,1,.150,m=4,k=3,tip='sivri',ren='FFC61E',dip='F08C0A',egim=6)+halka_(15,.88,.15,m=3,k=3,tip='sivri',ren='FFB912',dip='E87F06',egim=20,don=11)+[kubbe(.50,.15,.06,18,4,'6A3817','3C1D0C'),simit_((0,0,.10),.44,.055,18,5,renk='8E4E1C',mal=1,par=.15)]
def gelincik(d):
    if d: return halka_(5,1,.60,m=2,k=3,yuv=.22,tip='genis',ren='EE3322',dip='A01A14',egim=22,cuk=.10)+[kubbe(.20,.22,.02,6,2,'2A2A1E')]
    L=halka_(4,1.04,.66,yuv=.30,m=4,k=5,tip='genis',ren='F0372A',dip='8A1210',egim=16,cuk=.14,dal=.030,gecis=(.0,.42))+halka_(4,.90,.58,yuv=.30,m=4,k=5,tip='genis',ren='F5452F',dip='8A1210',egim=36,don=45,cuk=.14,dal=.030,gecis=(.0,.42))+[kubbe(.17,.26,.05,9,3,'7C9A3A','A9C050')]
    for i in range(16): a=i*2.39996; r=.27+.07*(i%3); L+=tel((.10*np.cos(a),.10*np.sin(a),.16),(r*np.cos(a),r*np.sin(a),.32),.012,'241218','1C0E16',.040,3)
    return L
def lavanta(d):
    L=[]; s=3 if d else 7; b=6 if d else 13
    for i in range(s):
        a=0 if i==0 else 360*(i-1)/(s-1)+20; y=0 if i==0 else 42; M=yon(a,y); L+=[tasi(tup_([(0,0,0),(0,0,.45)],.028,3,kap=False,renk='6FA23A',mal=8),(0,0,0),M)]
        for j in range(b):
            t=j/(b-1); q=j*2.39996; rr=.17*(1-.55*t); p=np.array([rr*np.cos(q),rr*np.sin(q),.34+.82*t*(1 if i==0 else .92)]); L.append(tasi(okta((0,0,0),.125*(1-.35*t),('8A5BD8','7040C4','A57BEC')[j%3],8,.15,1.35),tuple(M@p),M))
    return L+(yapraklar(5,.62,.13,don=30,tip='sivri',m=2 if d else 3,k=2 if d else 3))
def ihlamur(d):
    L=yapraklar(3 if d else 5,1.0,.42,don=36,egim=2,m=2 if d else 4,k=2 if d else 3); P_=[(0,0,.28,0,0,.44)] if d else [(0,.02,.34,0,0,.42)]+[(.46*np.cos(a),.46*np.sin(a),.24,np.degrees(a)-90,32,.36) for a in np.linspace(.3,6.58,5,endpoint=False)]
    for x,y,z,a,yt,o in P_:
        L+=mini((x,y,z),o*(1.5 if d else 1),5,'FFF3C4','F2DE92','FFD23C',yon(a,yt),'sivri' if not d else 'oval',m=2,k=2 if d else 3,w=.34)
        if not d:
            for q in range(6): b=q*1.0472+.4; e=yon(a,yt)@np.array([.52*o*np.cos(b),.52*o*np.sin(b),.52*o]); L+=tel((x,y,z+.03),tuple(np.array([x,y,z])+e),.011,'FBE58E','F7B51C',.042,3)
    return L
def kekik(d):
    L=yapraklar(4 if d else 8,.92,.20,egim=6,m=2 if d else 3,k=2 if d else 3,ren='4F8A3A',uc='8FBF56'); n=4 if d else 9
    for i in range(n): r=0 if i==0 else .52; a=0 if i==0 else 2*np.pi*(i-1)/(n-1); L+=mini((r*np.cos(a),r*np.sin(a),.34-.16*(r>0)),.36 if d else .33,5,'F29AD2','D560AE','FFE27A',yon(np.degrees(a)-90,0 if i==0 else 30),m=1 if d else 2,k=2 if d else 3)
    return L
def kestane(d):
    L=yapraklar(4 if d else 6,1.0,.30,egim=0,m=2 if d else 4,k=2 if d else 3,ren='2F7A2C',uc='5FA83C'); K=[(5,.50,.18,38),(3,.24,.52,20),(1,0,.82,0)] if not d else [(3,.34,.20,30),(1,0,.52,0)]
    for n,r,z,yt in K:
        for i in range(n): a=2*np.pi*i/n+z*3; L+=mini((r*np.cos(a),r*np.sin(a),z),.36 if d else .33,5,'FFFFFF','F2607E','F7A21C',yon(np.degrees(a)-90,yt),m=1 if d else 2,k=2 if d else 3)
    return L
def akasya(d):
    L=yapraklar(4 if d else 6,.98,.22,egim=4,tip='oval',m=2 if d else 3,k=2 if d else 3,ren='3F8F36',uc='7CC04A'); n=7 if d else 13
    for i in range(n):
        t=i/(n-1); q=i*2.39996; r=.36*(1-.75*t)+.04; y=.52-1.18*t; L.append(tomur((r*np.cos(q),y,.18+.16*(1-t)+.08*np.sin(q)),.15*(1-.30*t),.40*(1-.30*t),'FFFDF2','F2EBC0',rot('z',np.degrees(q)*.12)@rot('x',118),4 if d else 7))
    return L
def yonca(d):
    L=[]; ek=3; 
    for i in range(3 if d else 4): L+=halka_(1,.98,.34,don=90*i+45 if not d else 120*i,m=2 if d else 4,k=2 if d else 3,tip='genis',egim=2,ren='3E9A34',uc='6CC048',orta='C4E8A0',par=.3)
    if d: L.append(kubbe(.52,.62,.02,8,3,'EE5C98','F79CC4',8)); return L
    L.append(kubbe(.44,.50,.06,10,3,'D83C80',None,8))
    for kat,(n,z,r,e,l) in enumerate([(14,.12,.34,18,.36),(12,.26,.32,40,.36),(9,.40,.25,58,.36),(6,.52,.13,72,.32),(1,.54,0,90,.30)]): L+=[tasi(yap(l,.105,m=2,k=3,tip='oval',egim=e,r0=r,z0=z,ren='F2629C',dip='FFC2DA',uc='E0428A',cuk=.25,sark=.05),(0,0,0),rot('z',360*(i+.5*(kat%2))/n)) for i in range(n)]
    return L
def peygamber(d):
    if d: return halka_(9,1,.27,m=2,k=3,tip='genis',ren='3F6BF0',dip='6A3FC0',egim=16,kertik=-.18)+[kubbe(.24,.26,.02,6,2,'4A2AA0')]
    def dis(L,don,egim,ren): # dis tac: ucu disli
        X=yap(L,.23,m=3,k=5,tip='genis',egim=egim,ren=ren,dip='4B32B8',cuk=.20,sark=.05); V=X[0].copy(); k=5; b=V[-k:]; b[[0,2,4]]+=(np.array([-.02,.13,.03]),np.array([0,.15,.03]),np.array([.02,.13,.03])); V[-k:]=b; return tasi((V,)+X[1:],(0,0,0),rot('z',don))
    L=[dis(1.0,40*i+rs.uniform(-4,4),13+rs.uniform(-3,4),'3E70F5') for i in range(9)]+[dis(.80,40*i+20,32,'5585FF') for i in range(9)]
    for i in range(13): a=i*2.39996; r=.09+.05*(i%4); L+=tel((.5*r*np.cos(a),.5*r*np.sin(a),.06),(1.6*r*np.cos(a),1.6*r*np.sin(a),.42),.022,'5A2FB4','C79BFF' if i%2 else '3A1C86',.046,3)
    return L
def kadife(d):
    if d: return halka_(8,1,.36,m=2,k=3,yuv=.2,tip='genis',ren='FF8A14',uc='FFB83A',egim=8)+halka_(6,.66,.30,m=2,k=3,yuv=.2,tip='genis',ren='F56E08',egim=34,don=20)+[kubbe(.26,.30,.10,6,2,'FFA21E')]
    L=[]; 
    for n,l,w,e,z,c in ((11,1.0,.30,5,.02,'F06400'),(10,.84,.27,18,.08,'F87208'),(8,.66,.25,34,.14,'FF820E'),(6,.46,.21,52,.20,'FF9214'),(4,.30,.15,68,.26,'FFA31E')): L+=halka_(n,l,w,m=3,k=5,yuv=.24,tip='genis',egim=e,don=z*170,ren=c,dip='B83E00',uc='FFA92A',cuk=.10,dal=.035,z0=z)
    return L
def kiraz(d):
    if d: return halka_(5,1,.46,m=2,k=3,yuv=.20,tip='genis',ren='FFC4D8',dip='E8638E',egim=14,kertik=.16)+[kubbe(.16,.14,.02,5,2,'F5B82E')]
    L=halka_(5,1.0,.54,yuv=.22,m=5,k=5,tip='genis',ren='FFC6DA',dip='D9446F',uc='FFE1EB',egim=13,cuk=.12,kertik=.16,gecis=(.0,.45),oyna=2)+[kubbe(.12,.10,.02,7,2,'D9446F')]
    for i in range(9): a=2*np.pi*i/9+.2; r=.36+.08*(i%2); L+=tel((.05*np.cos(a),.05*np.sin(a),.06),(r*np.cos(a),r*np.sin(a),.30),.013,'E0607F','F8B928',.050,3)
    return L
def portakal(d):
    if d: return yapraklar(4,1.08,.26,don=45,m=2,k=2)+halka_(5,.92,.34,m=2,k=2,tip='oval',ren='FFFFFF',dip='EFEBD2',egim=16)+[kubbe(.20,.24,.02,5,2,'FFC22A')]
    L=yapraklar(5,1.12,.30,don=36,egim=0,m=4)+halka_(5,1.0,.34,m=5,k=3,tip='sivri',ren='FFFFFF',dip='E9E6CC',egim=14,cuk=.18,sark=.20,oyna=2)+[kubbe(.13,.30,.04,7,3,'F4E27A',None,5,.4)]
    for i in range(8): a=2*np.pi*i/8; L+=tel((.08*np.cos(a),.08*np.sin(a),.06),(.27*np.cos(a),.27*np.sin(a),.34),.018,'FFF2B0','F7A915',.055,3)
    return L
def menekse(d):
    m,k=(2,3) if d else (5,5); S=lambda a,l,w,ren,dip,e: yap(l,w,yuv=.26,m=m,k=k,tip='genis',egim=e,don=a,ren=ren,dip=dip,cuk=.08,sark=.12,dal=0 if d else .02,gecis=(.12,.66)); L=[S(38,1.02,.62,'5A2BA8','32146E',20),S(-38,1.02,.62,'5A2BA8','32146E',22),S(106,.96,.58,'B69CF2','3A1780',12),S(-106,.96,.58,'B69CF2','3A1780',13),S(180,1.0,.72,'C4AEF8','32126E',6)]
    return L+[kubbe(.13,.14,.10,6,2,'FFC21E')]+([] if d else [yap(.34,.13,m=2,k=3,egim=30,don=180,ren='FFD23C',dip='F08A10',z0=.06)])
def hibiskus(d):
    m,k=(2,3) if d else (5,5); L=halka_(5,1.06,.62,yuv=.26,m=m,k=k,tip='genis',ren='FF6F61',dip='A81438',uc='FF9A86',egim=15,cuk=.10,dal=0 if d else .035,gecis=(.0,.45),oyna=2)
    if d: return L+[tomur((0,0,.05),.09,.62,'FFC93C','F7A91C',egik(20,20),4)]
    a=np.array([0,0,.06]); b=np.array([.34,.34,.72]); L.append(tup_([a,(a+b)/2+(0,0,.05),b],np.array([.055,.045,.035]),6,renk='FF8A78',mal=8,par=.25))
    for i in range(16): t=.42+.58*i/15; q=i*2.39996; c=a+(b-a)*t+(0,0,.05*(1-abs(2*t-1))); L.append(okta(tuple(c+np.array([np.cos(q),np.sin(q)*.6,np.sin(q)*.6])*.085),.045,'FFD23A' if i%3 else 'F7A21C'))
    return L
def unutmabeni(d):
    L=yapraklar(3 if d else 6,.95,.24,egim=3,m=2 if d else 3,k=2 if d else 3); K=[(0,0,.26,.50)] if d else [(0,.10,.34,.42),(-.48,.30,.20,.34),(.46,.34,.20,.34),(-.40,-.36,.20,.36),(.40,-.34,.20,.36)]
    for x,y,z,o in K: L+=mini((x,y,z),o*(1.5 if d else 1),5,'5FB4F5','CFEBFF','FFC928',yon(np.degrees(np.arctan2(y,x))-90,24 if (x or y) else 0),m=1 if d else 3,k=2 if d else 3,w=.46)
    return L
def zambak(d=0):
    L=yapraklar(4,1.10,.24,don=45,egim=0,m=4)+halka_(6,1.04,.32,m=5,k=3,tip='sivri',ren='FFFFFF',dip='F9C6D2',egim=20,cuk=.16,sark=.30,oyna=2,orta='F48AA6',gecis=(.0,.5))
    for i in range(6): a=2*np.pi*i/6+.5; L+=tel((.04*np.cos(a),.04*np.sin(a),.05),(.30*np.cos(a),.30*np.sin(a),.46),.020,'E9D36A','C8701A',.070,3)
    return L+tel((0,0,.05),(.02,-.04,.56),.030,'D8E08A','8FB03A',.075,4)
def gonca(ren='FF8FA8',koyu='E0567C'):
    L=[tasi(donel_([(0,0),(.30,.05),(.52,.26),(.56,.52),(.44,.86),(.22,1.14),(0,1.30)],n=12,sert=85,renk=ren,mal=8,par=.3),(0,0,.04))]
    for i in range(3): L.append(tasi(yap(1.25,.34,m=5,k=3,tip='damla',egim=82,ren=ren,uc=koyu,cuk=.30,sark=.08,r0=.34),(0,0,.10),rot('z',120*i+30)))
    for i in range(5): X=yap(1.05,.36,m=5,k=3,tip='damla',ren='5DA63A',dip='3F8A2C',uc='8FCB55',orta='A6D86E',egim=66,cuk=.34,sark=-.30,r0=.40,z0=.02); L.append(tasi(X,(0,0,0),rot('z',72*i)))
    return L+yapraklar(4,.78,.20,don=20,egim=2,m=3)
def polen():
    X=[]; f=lambda p: elips(p,(0,0,.62),(.62,.62,.60)); L=[kure_((0,0,.62),(.60,.60,.58),14,9,renk='FFC21A',mal=5,par=.72)]
    for i in range(34): z=1-2*(i+.5)/34; r=np.sqrt(1-z*z); a=i*2.39996; L.append(kure_((.58*r*np.cos(a),.58*r*np.sin(a),.62+.56*z),.105+.03*(i%3),6,4,renk=('FFD23C','F9A80E','FFE170')[i%3],mal=5,par=.75))
    return L
def kovancik():
    L=[]; k=6
    for i in range(k): t=i/(k-1); L.append(simit_((0,0,.12+i*.21),max(.10,.80*np.sqrt(max(.02,1-(t*.92)**2.2))),.145,14,6,renk='E9B85A' if i%2 else 'D69C40',mal=2,par=.25))
    L.append(kubbe(.84,1.24,.02,14,4,'D69C40',None,5,.2)); L.append(kure_((0,0,1.36),(.13,.13,.13),7,5,renk='F0C46C',mal=5,par=.3)); t=np.linspace(0,np.pi,7); K=[(-.22,0)]+[(-.22*np.cos(a),.20+.22*np.sin(a)) for a in t]+[(.22,0)]; V=np.array([(x,-.97,z+.03) for x,z in K]+[(0,-.97,.2)]); n=len(K); L.append(P(V,[(i,i+1,n) for i in range(n-1)],[(0,-1,0)]*len(V),'33190A',5,.2)); L.append(tup_([(x,-.985,z+.03) for x,z in K],.05,5,renk='F0C67A',mal=2,par=.3)); return L
HEP=dict(papatya=papatya,lavanta=lavanta,ihlamur=ihlamur,kekik=kekik,aycicegi=aycicegi,kestane=kestane,akasya=akasya,gelincik=gelincik,yonca=yonca,peygamber=peygamber,kadife=kadife,kiraz=kiraz,portakal=portakal,menekse=menekse,hibiskus=hibiskus,unutmabeni=unutmabeni)
def uret():
    for ad,f in HEP.items(): yaz('c_'+ad,f(0),zemin=None,uzak=.45); yaz('k_'+ad,f(1),zemin=None,uzak=.45)
    yaz('c_zambak',zambak(),zemin=None,uzak=.45); yaz('c_gonca',gonca(),zemin=None,uzak=.45); yaz('c_gece0',gonca('9A5CF0','6A2CC8'),zemin=None,uzak=.45); yaz('c_joker',polen(),zemin=None,uzak=.35); yaz('c_kovan',kovancik(),zemin=0,uzak=.45)
if __name__=='__main__': uret()
