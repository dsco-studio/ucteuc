# Cevre modelleri. Hepsi parca listesi dondurur.
import numpy as np
from sdf import *
from kedi import R, rot, kure, tup, tum, renk as kedi_renk, bas, kulak, kulak_ic, BAS, ayna, yuzey_y
import kedi as K, parca as P
rs=np.random.RandomState
def sdfp(f,alt,ust,adim,boya,parlak=0.1):
    V,F=orgu(f,alt,ust,adim); N=egim(f,V); C=np.ones((len(V),4)); c=boya(V,N); C[:,:c.shape[1]]=c; 
    if c.shape[1]==3: C[:,3]=0
    return [(V,F,N,C,np.full(len(V),parlak))]
def iskele(uz=2.6,en=1.16):   # x: 0 (su ucu) -> uz (kiyi). z ust=0.30
    p=[]; n=int(uz/0.215); r=rs(3); w=uz/n
    for i in range(n):
        t=['E7B77C','DDA96B','EDC48E','D9A264'][r.randint(4)]; p.append(P.kutu((w*(i+0.5),r.uniform(-0.012,0.012),0.27+r.uniform(-0.006,0.006)),(w-0.018,en,0.07),0.018,t,0,0.08,1))
    for y in (-en/2+0.10,en/2-0.10): p.append(P.kutu((uz/2,y,0.19),(uz-0.04,0.09,0.09),0.02,'B98350',0,0.05,1))
    for x in np.arange(0.14,uz,1.12):
        for y in (-en/2+0.07,en/2-0.07): p.append(P.donel([(0.062,-0.25),(0.062,0.10)],(x,y,0),10,'9C6B40',0,0.05))
    for y in (-en/2+0.05,en/2-0.05):    # uctaki babalar
        p.append(P.donel([(0.075,0.0),(0.075,0.47),(0.055,0.50),(0.001,0.50)],(0.09,y,0),12,'FFFFFF',0,0.2)); p.append(P.donel([(0.079,0.33),(0.079,0.42)],(0.09,y,0),12,'E5484D',0,0.2))
    return p
def turnike():   # iskelenin ucundaki kapi (z tabani 0.30)
    p=[]
    for y in (-0.50,0.50): p.append(P.donel([(0.07,0),(0.07,0.62),(0.045,0.66),(0.001,0.66)],(0,y,0),12,'F4F6FA',0,0.4)); p.append(P.donel([(0.075,0.44),(0.075,0.52)],(0,y,0),12,'E5484D',0,0.4))
    n=6
    for i in range(n): p.append(P.kutu((0,-0.43+0.86*(i+0.5)/n,0.36),(0.075,0.86/n+0.001,0.15),0.02,'E5484D' if i%2==0 else 'FFFFFF',0,0.4,1))
    return p
def kiz_kulesi():
    p=[]; k=sdfp(lambda q: bir(elips(q,(0,0,-0.05),(0.62,0.72,0.24)),elips(q,(0.12,-0.2,-0.02),(0.42,0.42,0.22)),0.1),(-0.8,-0.9,-0.3),(0.8,0.9,0.4),0.05,lambda V,N: np.where((N[:,2:3]>0.75),R('B9CF7A'),R('CDBFA6')),0.05); p+=k
    p.append(P.kutu((0,0.0,0.27),(0.74,0.86,0.22),0.03,'F2E3C6',0,0.1)); p.append(P.kutu((0,0,0.39),(0.80,0.92,0.05),0.02,'FFFFFF',0,0.1,1))
    for y in (-0.25,0,0.25):
        for s in (-1,1): p.append(P.kutu((s*0.372,y,0.27),(0.02,0.10,0.12),0.009,'5B7FA3',0,0.6,1))
    for x in (-0.18,0.18): p.append(P.kutu((x,-0.432,0.27),(0.10,0.02,0.12),0.009,'5B7FA3',0,0.6,1))
    p.append(P.kutu((0,0.05,0.72),(0.40,0.40,0.68),0.03,'FFF3DC',0,0.1)); p.append(P.kutu((0,0.05,1.05),(0.50,0.50,0.05),0.02,'FFFFFF',0,0.1,1))
    for a in range(8):
        an=a*np.pi/4; p.append(P.kutu((0.215*np.cos(an),0.05+0.215*np.sin(an),1.12),(0.025,0.025,0.10),0.01,'FFFFFF',0,0.1,1))
    p.append(P.kutu((0,0.05,1.18),(0.48,0.48,0.03),0.012,'FFFFFF',0,0.1,1))
    p.append(P.donel([(0.15,1.06),(0.14,1.34),(0.18,1.35),(0.185,1.38)],(0,0.05,0),16,'FFF3DC',0,0.1))
    for z in (0.62,0.84): p.append(P.kutu((0,-0.155,z),(0.09,0.02,0.12),0.009,'5B7FA3',0,0.6,1))
    p.append(P.donel([(0.20,1.37,'5E7A93',0),(0.17,1.46,'5E7A93',0),(0.08,1.58,'5E7A93',0),(0.028,1.72,'5E7A93',0),(0.012,1.90,'FFD23F',0),(0.001,1.95,'FFD23F',0)],(0,0.05,0),18,parlak=0.3))
    p.append(P.donel([(0.008,1.9),(0.006,2.18),(0.001,2.18)],(0,0.05,0),6,'FFFFFF',0,0.2))
    return p
def bayrak(renk='E5484D'):
    n=10; V=[];N=[];F=[]
    for i in range(n+1):
        x=0.34*i/n; y=0.03*np.sin(i*0.9)*i/n
        for z in (0,0.2): V.append((x,y,z)); N.append((0,-1,0))
    for i in range(n): a=2*i; F+=[(a,a+2,a+3),(a,a+3,a+1),(a+3,a+2,a),(a+1,a+3,a)]
    return [(np.array(V),np.array(F),np.array(N,float),np.tile(np.append(R(renk),0),(len(V),1)),np.full(len(V),0.1))]
def yali(renk='F6A6A0',en=1.5,der=1.2,kat=2,cati='D9694F',cumba=True):
    p=[]; H=0.62*kat+0.12; p.append(P.kutu((0,0,H/2),(en,der,H),0.035,renk,0,0.08))
    p.append(P.kutu((0,0,0.05),(en+0.06,der+0.06,0.12),0.02,'EDE4D3',0,0.05,1))
    for k in range(1,kat): p.append(P.kutu((0,0,0.06+0.62*k),(en+0.05,der+0.05,0.05),0.02,'FFFFFF',0,0.1,1))
    p.append(P.kutu((0,0,H),(en+0.22,der+0.22,0.07),0.03,'FFFFFF',0,0.1,1))
    # kirma cati
    a=np.array([(-1,-1),(1,-1),(1,1),(-1,1)],float); ex,ey=(en+0.20)/2,(der+0.20)/2; rg=max(0.05,ex-ey); z0=H+0.03; z1=H+0.42; V=[];N=[];F=[]
    T=[np.array([-rg,0,z1]),np.array([rg,0,z1])]; Q=[np.array([x*ex,y*ey,z0]) for x,y in a]
    for poly in ([Q[0],Q[1],T[1],T[0]],[Q[1],Q[2],T[1]],[Q[2],Q[3],T[0],T[1]],[Q[3],Q[0],T[0]]):
        nn=np.cross(poly[1]-poly[0],poly[2]-poly[0]); nn/=np.linalg.norm(nn); o=len(V); V+=poly; N+=[nn]*len(poly); F+=[(o,o+i,o+i+1) for i in range(1,len(poly)-1)]
    p.append((np.array(V),np.array(F),np.array(N),np.tile(np.append(R(cati),0),(len(V),1)),np.full(len(V),0.05)))
    p.append(P.kutu((ex*0.45,ey*0.35,z1-0.05),(0.16,0.16,0.34),0.02,'EADBC5',0,0.05,1))
    def pen(x,y,z,yon):   # yon: 'y-' on, 'x+/-' yan
        b=(0.24,0.03,0.33) if yon=='y' else (0.03,0.24,0.33); g=(0.17,0.045,0.26) if yon=='y' else (0.045,0.17,0.26)
        p.append(P.kutu((x,y,z),b,0.012,'FFFFFF',0,0.2,1)); p.append(P.kutu((x,y,z),g,0.012,'6FA8D6',0,0.9,1))
    n=max(2,int(en/0.42)); m=max(2,int(der/0.42))
    for k in range(kat):
        z=0.40+0.62*k
        for i in range(n):
            x=-en/2+en*(i+0.5)/n
            if k==0 and i==n//2: p.append(P.kutu((x,-der/2,0.30),(0.26,0.05,0.48),0.015,'7A5236',0,0.2,1)); continue
            pen(x,-der/2,z,'y'); pen(x,der/2,z,'y')
        for i in range(m):
            for s in (-1,1): pen(s*en/2,-der/2+der*(i+0.5)/m,z,'x')
    if cumba and kat>1: p.append(P.kutu((0,-der/2-0.12,0.98),(en*0.42,0.30,0.56),0.03,renk,0,0.08)); p.append(P.kutu((0,-der/2-0.12,1.28),(en*0.42+0.08,0.38,0.05),0.02,'FFFFFF',0,0.1,1)); [pen(x,-der/2-0.27,1.0,'y') for x in (-en*0.1,en*0.1)]
    return p
def agac(tip='cinar',t=0):
    r=rs(t+5); p=[P.donel([(0.10,-0.02),(0.075,0.25),(0.07,0.62)],(0,0,0),10,'9A6B45',0,0.05)]
    if tip=='selvi':
        f=lambda q: elips(q,(0,0,0.95),(0.27,0.27,0.80))+0.02*np.sin(q[...,2]*22+np.arctan2(q[...,1],q[...,0])*3); ren=('4E9A54','2F7A48')
        return p+sdfp(f,(-0.4,-0.4,0.05),(0.4,0.4,1.85),0.05,lambda V,N: R(ren[0])*(yum(V[:,2:3],0.2,1.4))+R(ren[1])*(1-yum(V[:,2:3],0.2,1.4)),0.05)
    ren={'cinar':('8CC84B','4F9E45'),'erguvan':('F58AC0','D65A9E')}[tip]
    m=[((0,0,0.98),0.40)]+[((0.30*np.cos(a),0.30*np.sin(a),0.84+r.uniform(-0.05,0.12)),0.27+r.uniform(-0.03,0.04)) for a in np.arange(0,6.2,1.256)+r.uniform(0,1)]+[((r.uniform(-0.1,0.1),r.uniform(-0.1,0.1),1.24),0.27)]
    def f(q):
        d=None
        for c,s in m: e=np.linalg.norm(q-np.array(c),axis=-1)-s; d=e if d is None else bir(d,e,0.05)
        return d
    return p+sdfp(f,(-0.75,-0.75,0.4),(0.75,0.75,1.65),0.055,lambda V,N: R(ren[0])*yum(V[:,2:3]+0.25*N[:,2:3],0.65,1.45)+R(ren[1])*(1-yum(V[:,2:3]+0.25*N[:,2:3],0.65,1.45)),0.05)
def cali(renk=('8CC84B','4F9E45'),cicek=None,t=0):
    r=rs(t); m=[((r.uniform(-0.2,0.2),r.uniform(-0.12,0.12),0.12+r.uniform(0,0.08)),r.uniform(0.13,0.2)) for _ in range(5)]
    def f(q):
        d=None
        for c,s in m: e=np.linalg.norm(q-np.array(c),axis=-1)-s; d=e if d is None else bir(d,e,0.05)
        return np.maximum(d,-q[...,2])
    p=sdfp(f,(-0.45,-0.4,-0.05),(0.45,0.4,0.5),0.05,lambda V,N: R(renk[0])*yum(V[:,2:3],0.05,0.35)+R(renk[1])*(1-yum(V[:,2:3],0.05,0.35)),0.05)
    if cicek:
        for _ in range(9):
            v=np.array([r.uniform(-0.28,0.28),r.uniform(-0.22,0.15),0.5])
            for _i in range(40): v[2]-=max(0.0,f(v[None])[0])*0.8
            if v[2]>0.05: p.append(kure(v,(0.035,0.035,0.03),cicek,0.2,8,6))
    return p
def kaya(t=0):
    r=rs(t); c=[(r.uniform(-0.2,0.2),r.uniform(-0.15,0.15),0.02) for _ in range(3)]; s=[(r.uniform(0.15,0.26),r.uniform(0.13,0.2),r.uniform(0.12,0.2)) for _ in range(3)]
    f=lambda q: np.min([super_(q,a,b,3) for a,b in zip(c,s)],0); return sdfp(f,(-0.55,-0.45,-0.2),(0.55,0.45,0.3),0.05,lambda V,N: R('D3CABB')*(0.5+0.5*N[:,2:3])+R('A39B90')*(0.5-0.5*N[:,2:3]),0.05)
def samandira(renk='E5484D'):
    return [P.donel([(0.02,-0.12,'FFFFFF',0),(0.20,-0.04,renk,0),(0.215,0.05,renk,0),(0.17,0.13,renk,0),(0.10,0.17,'FFFFFF',0),(0.065,0.40,'FFFFFF',0),(0.05,0.44,'FFFFFF',0),(0.001,0.44,'FFFFFF',0)],(0,0,0),18,parlak=0.45),kure((0,0,0.50),(0.06,)*3,'FFE066',0.9,12,8)]
def topcuk(renk='FF8A3D'): return [kure((0,0,0.02),(0.088,0.088,0.08),renk,0.45,12,8)]
def baba(): return [P.donel([(0.11,-0.3,'B98350',0),(0.11,0.38,'FFFFFF',0),(0.115,0.40,'FFFFFF',0),(0.09,0.45,'FFFFFF',0),(0.001,0.46,'FFFFFF',0)],(0,0,0),14,parlak=0.15),P.simit((0,0,0.27),0.112,0.028,16,6,'E9D3A6',0,0.05),P.simit((0,0,0.22),0.112,0.028,16,6,'DCC18E',0,0.05)]
def ponton(uz=3.0): # baglama yerleri arasindaki dar iskele, y boyunca
    n=int(uz/0.24); w=uz/n; r=rs(1); return [P.kutu((0,-uz/2+w*(i+0.5),0.10),(0.24,w-0.02,0.07),0.018,['E7B77C','DDA96B','EDC48E'][r.randint(3)],0,0.08,1) for i in range(n)]+[P.kutu((0,0,0.03),(0.15,uz-0.06,0.09),0.02,'B98350',0,0.05,1)]
def marti():   # oturan/ucan martinin govdesi; kanatlar ayri
    f=lambda q: bir(bir(elips(q,(0,0,0.20),(0.115,0.20,0.105)),elips(q,(0,0.17,0.33),(0.088,0.09,0.085)),0.07),koni(q,(0,-0.15,0.21),(0,-0.30,0.23),0.055,0.03),0.05)
    p=sdfp(f,(-0.2,-0.4,0),(0.2,0.35,0.5),0.028,lambda V,N: np.where((V[:,1:2]<-0.2),R('5A6172'),R('FFFFFF')),0.15)
    p.append(P.donel([(0.028,0),(0.02,0.07),(0.001,0.12)],(0,0.245,0.325),10,'FFA726',0,0.3,rot('x',-90)))
    for s in (-1,1): p.append(kure((s*0.062,0.222,0.355),(0.017,0.013,0.02),'23202E',1,8,6))
    return p
def kanat(s=1):
    f=lambda q: bir(elips(q,(s*0.20,0.0,0.0),(0.22,0.095,0.022)),elips(q,(s*0.42,-0.05,0.0),(0.16,0.06,0.016)),0.05)
    return sdfp(f,(-0.65,-0.2,-0.06),(0.65,0.2,0.06),0.022,lambda V,N: np.where(np.abs(V[:,0:1])>0.47,R('3F4656'),R('DDE6F0')),0.1)
def semsiye():   # sap taban z=0
    p=[P.donel([(0.014,0.0),(0.014,0.9)],(0,0,0),8,'8A5A3B',0,0.2)]; n=32; V=[];N=[];F=[];C=[]; kat=7
    for i in range(kat+1):
        t=i/kat; 
        for j in range(n):
            a=2*np.pi*j/n; d=0.5+0.5*np.cos(8*a); r=0.60*np.sin(t*1.35)/np.sin(1.35)*(1-0.045*d*t); z=0.95-0.34*(1-np.cos(t*1.35))/(1-np.cos(1.35))+0.03*d*t
            V.append((r*np.cos(a),r*np.sin(a),z)); C.append(np.append(R('7C8AA8') if (j//4)%2==0 else R('9FB0CC'),0))
    V=np.array(V); 
    for i in range(kat):
        for j in range(n): a=i*n+j;b=i*n+(j+1)%n; F+=[(a,a+n,b),(b,a+n,b+n)]
    F=np.array(F); N=np.zeros_like(V); fn=np.cross(V[F[:,1]]-V[F[:,0]],V[F[:,2]]-V[F[:,0]]); 
    for k in range(3): np.add.at(N,F[:,k],fn)
    N[:n]=(0,0,1); N/=np.maximum(np.linalg.norm(N,axis=1,keepdims=True),1e-9); p.append((V,F,N,np.array(C),np.full(len(V),0.3))); p.append(kure((0,0,0.965),(0.028,)*3,'FFFFFF',0.4,8,6)); return p
def ortu(satir):   # branda ortulu vapur
    from vapur import olcu,W; L,a=olcu(satir)
    f=lambda q: np.maximum(bir(super_(q,(0,-0.10,0.30),(W/2+0.02,L/2-0.22,0.62),4)+0.012*np.sin(q[...,1]*17)*np.clip(1-q[...,2]*1.2,0,1),super_(q,(0,L/2-0.95,0.62),(0.50,0.36,0.42),3),0.12),-(q[...,2]-0.10))
    return sdfp(f,(-0.9,-L/2-0.2,0),(0.9,L/2+0.2,1.2),0.055,lambda V,N: np.where((np.abs(((V[:,1:2]+5)%0.42)-0.21)<0.10),R('8FA3C4'),R('A9BBD8')),0.12)
def uyku_kedi():   # kivrilmis uyuyan kedi
    def f(q):
        g=bir(elips(q,(0.04,0.06,0.20),(0.40,0.36,0.23)),elips(q,(0.20,-0.02,0.20),(0.24,0.26,0.20)),0.08); b=q-np.array([-0.17,-0.20,0.21]); h_=super_(b,(0,0,0),(0.29,0.24,0.215),2.4); a=b.copy(); a[...,0]=np.abs(a[...,0]); h_=bir(h_,koni(a,(0.165,0.02,0.13),(0.225,0.03,0.29),0.095,0.022,0.62),0.035); d=bir(g,h_,0.04)
        T=[(0.40*np.cos(t)+0.05,0.36*np.sin(t)-0.01,0.10) for t in np.linspace(0.9,-1.75,12)]
        for i in range(11): d=np.minimum(d,koni(q,T[i],T[i+1],0.075,0.075))
        return np.maximum(d,-q[...,2])
    def boya(V,N):
        b=V-np.array([-0.17,-0.20,0.21]); C=np.ones((len(V),4)); w=(1-yum(np.sqrt((b[:,0]/0.15)**2+((b[:,2]+0.06)/0.09)**2),0.8,1))*(b[:,1]<-0.12); ko=np.zeros(len(V))
        for cx in (-0.07,0,0.07): ko=np.maximum(ko,(1-yum(np.sqrt(((b[:,0]-cx)/0.024)**2+((b[:,1]+0.02)/0.12)**2),0.75,1.05))*(b[:,2]>0.08))
        for cx in (0.05,0.17,0.29): ko=np.maximum(ko,(1-yum(np.abs(V[:,0]-cx-0.02),0.018,0.034))*(V[:,2]>0.25)*(b[:,0]>0.28))
        tw=yum(-V[:,1],0.25,0.29)*(V[:,2]<0.19)*(V[:,0]<0.16)*(V[:,0]>-0.09)*0; C[:,:3]*=(1-0.26*ko[:,None]); C[:,:3]=C[:,:3]*(1-w[:,None])+R('FFF6E9')*w[:,None]; C[:,3]=1-w; return C
    V,F=orgu(f,(-0.6,-0.6,-0.03),(0.62,0.6,0.62),0.026); N=egim(f,V); p=[(V,F,N,boya(V,N),np.zeros(len(V)))]
    def yy(x,z):
        y=-0.7
        for _ in range(60): y+=f(np.array([[x,y,z]]))[0]*0.8
        return y
    for s in (1,-1):
        pts=[]
        for t in np.linspace(0,np.pi,9): x=-0.17+s*0.115+0.048*np.cos(t); z=0.215-0.026*np.sin(t); pts.append((x,yy(x,z)-0.001,z))
        p.append(tup(pts,0.011,'3A2540',0.3))
    p.append(kure((-0.17,yy(-0.17,0.165)+0.003,0.168),(0.024,0.014,0.016),'F0708A',0.7,10,7)); return p
def sapka(ince=1):   # kaptan sapkasi, taban z=0
    p=[P.donel([(0.205,0.0,'1F3A68',0),(0.215,0.085,'1F3A68',0),(0.285,0.15,'FFFFFF',0),(0.295,0.185,'FFFFFF',0),(0.25,0.225,'FFFFFF',0),(0.10,0.245,'FFFFFF',0),(0.001,0.245,'FFFFFF',0)],(0,0,0),26*ince,parlak=0.2)]
    p.append(P.simit((0,0,0.075),0.217,0.014,24*ince,6*ince,'FFC933',0,0.6)); f=lambda q: np.maximum(np.abs(elips(q,(0,-0.12,0.0),(0.24,0.24,0.085)))-0.014,np.maximum(q[...,1]+0.14,-(q[...,2]-0.0)))
    p+=sdfp(lambda q: np.maximum(super_(q,(0,-0.17,0.012),(0.225,0.165,0.022),2.6),q[...,1]+0.10),(-0.3,-0.4,-0.03),(0.3,0,0.06),0.013,lambda V,N: np.tile(R('16294A'),(len(V),1)),0.8)
    an=[]; p.append(P.simit((0,-0.232,0.135),0.028,0.010,12,6,'FFC933',0,0.8,rot('x',70))); p.append(kure((0,-0.236,0.115),(0.030,0.012,0.030),'FFC933',0.8,10,7)); return p
