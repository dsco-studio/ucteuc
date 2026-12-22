# Pati Vapuru - kedi modeli (SDF -> uc nokta renkli tek orgu)
import numpy as np
from sdf import *
R=lambda x: np.array([int(x[i:i+2],16)/255 for i in (0,2,4)])
def ayna(p): q=p.copy(); q[...,0]=np.abs(q[...,0]); return q
BAS=np.array([0,-0.06,0.70])
def bas(p):
    q=ayna(p); d=super_(p,BAS,(0.405,0.335,0.315),2.35)
    d=bir(d,elips(q,(0.20,-0.17,0.60),(0.19,0.17,0.15)),0.09)       # yanaklar
    d=bir(d,elips(q,(0.055,-0.375,0.585),(0.075,0.06,0.055)),0.045)   # agiz ustu
    return d
def kulak(p):
    q=ayna(p); d=koni(q,(0.235,0.0,0.90),(0.315,0.01,1.135),0.135,0.03,0.62); return d
def kulak_ic(p):
    q=ayna(p); return koni(q,(0.237,-0.085,0.92),(0.303,-0.055,1.07),0.082,0.018,0.5)
def govde(p):
    q=ayna(p); d=elips(p,(0,0.05,0.27),(0.275,0.265,0.30))
    d=bir(d,elips(q,(0.205,-0.01,0.10),(0.125,0.185,0.10)),0.06)      # arka patiler
    d=bir(d,koni(q,(0.105,-0.185,0.27),(0.115,-0.225,0.06),0.085,0.078),0.05)   # on patiler
    d=bir(d,elips(q,(0.118,-0.255,0.052),(0.088,0.105,0.055)),0.03)
    return d
def _kuy():
    K=np.array([(0.02,0.24,0.12),(0.17,0.35,0.12),(0.31,0.36,0.22),(0.37,0.29,0.39),(0.34,0.23,0.55),(0.40,0.18,0.69)],float); t=np.linspace(0,1,len(K)); u=np.linspace(0,1,14)
    from scipy.interpolate import CubicSpline
    return CubicSpline(t,K)(u)
KUYRUK=_kuy()
def kuyruk(p):
    d=None
    for i in range(len(KUYRUK)-1):
        e=koni(p,KUYRUK[i],KUYRUK[i+1],0.066,0.066); d=e if d is None else np.minimum(d,e)
    return d
def tum(p):
    d=bir(bas(p),govde(p),0.055); d=bir(d,kulak(p),0.045); d=cik(d,kulak_ic(p),0.03); d=bir(d,kuyruk(p),0.04)
    return np.maximum(d,-p[...,2])   # taban duz
def renk(V):
    n=len(V); C=np.ones((n,4)); x,y,z=V.T; ax=np.abs(x)
    ana=np.ones(n)
    acik=R('FFF6E9'); w=np.zeros(n)
    w=np.maximum(w, (1-yum(np.sqrt((x/0.20)**2+((z-0.27)/0.25)**2),0.72,1.0))*(y<0.0))            # gogus
    w=np.maximum(w, (1-yum(np.sqrt((ax/0.215)**2+((z-0.555)/0.135)**2),0.80,1.0))*(y<-0.22)*(z>0.4))   # agiz cevresi
    w=np.maximum(w, (1-yum(z,0.075,0.11))*(y<-0.12)*(ax<0.24))                                    # on pati ucu
    w=np.maximum(w, yum(z,0.565,0.595)*(x>0.27)*(y>0.12))                                        # kuyruk ucu
    ko=np.zeros(n)                                                                              # koyu tekir cizgileri
    def cizgi(cx,cz,gx,gz): return (1-yum(np.sqrt(((x-cx)/gx)**2+((z-cz)/gz)**2),0.75,1.05))
    on=(y<0.10)&(z>0.78)
    for cx,cz,gx,gz in [(0,0.93,0.035,0.105),(0.095,0.945,0.03,0.08),(-0.095,0.945,0.03,0.08)]: ko=np.maximum(ko,cizgi(cx,cz,gx,gz)*on)
    for k in range(3):
        cz=0.70-0.085*k; ko=np.maximum(ko,(1-yum(np.abs(z-cz-0.10*(ax-0.40)),0.016,0.030))*(ax>0.325+0.012*k)*(y>-0.26)*(y<0.16)*(z>0.45))   # yanak cizgisi
    for cy in (0.13,0.22,0.31): ko=np.maximum(ko,(1-yum(np.abs(z-(0.16+0.42*(cy-0.10)*1.0)-0.0),0.020,0.034))*(y>0.10)*(ax>0.0)*(z<0.47)*(x<0.27)*(np.sqrt(x**2+(y-0.05)**2)>0.15))
    C[:,:3]=1; C[:,3]=1
    C[:,:3]=C[:,:3]*(1-0.26*ko[:,None]); C[:,3]=1-w; C[:,:3]=C[:,:3]*(1-w[:,None])+acik*w[:,None]
    ki=(kulak_ic(V)<0.016)&(z>0.86); kw=(1-yum(kulak_ic(V),0.004,0.018))*(z>0.86)
    C[:,:3]=C[:,:3]*(1-kw[:,None])+R('FFB3B8')*kw[:,None]; C[:,3]*=(1-kw*0.9)
    al=(1-yum(np.sqrt(((ax-0.262)/0.072)**2+((z-0.60)/0.042)**2),0.35,1.0))*(y<-0.15)*0.75       # allik
    C[:,:3]=C[:,:3]*(1-al[:,None])+R('FF8FA0')*al[:,None]; C[:,3]*=(1-al*0.8)
    return C
def duz(V): return np.ones((len(V),4))   # oyundaki kedi: desen piksel basina shader'da (PVOyuncak _Desen)
def kure(c,r,renk_,parlak,nu=14,nv=9,mask=0,don=None):
    u=np.linspace(0,2*np.pi,nu,endpoint=False); v=np.linspace(0,np.pi,nv); V=[]; F=[]
    for j in v:
        for i in u: V.append((np.sin(j)*np.cos(i),np.sin(j)*np.sin(i),np.cos(j)))
    V=np.array(V); N=V/np.array(r); N/=np.linalg.norm(N,axis=1,keepdims=True); P=V*np.array(r)
    if don is not None: P=P@don.T; N=N@don.T
    for j in range(nv-1):
        for i in range(nu):
            a=j*nu+i;b=j*nu+(i+1)%nu;c_=a+nu;d=b+nu; F+= [(a,c_,b),(b,c_,d)]
    C=np.tile(np.append(R(renk_),mask),(len(V),1)); return P+np.array(c),np.array(F),N,C,np.full(len(V),parlak)
def rot(ax,deg):
    a=np.radians(deg);c,s=np.cos(a),np.sin(a); return {'x':np.array([[1,0,0],[0,c,-s],[0,s,c]]),'z':np.array([[c,-s,0],[s,c,0],[0,0,1]]),'y':np.array([[c,0,s],[0,1,0],[-s,0,c]])}[ax]
def tup(pts,r,renk_,parlak=0.2,nu=7):
    P=np.array(pts,float); T=np.gradient(P,axis=0); T/=np.linalg.norm(T,axis=1,keepdims=True); V=[];N=[];F=[]
    for i,(p,t) in enumerate(zip(P,T)):
        a=np.cross(t,(0,1,0.001)); a/=np.linalg.norm(a); b=np.cross(t,a); w=1.0 if 0<i<len(P)-1 else 0.55
        for j in range(nu):
            an=2*np.pi*j/nu; n=np.cos(an)*a+np.sin(an)*b; V.append(p+n*r*w); N.append(n)
    for i in range(len(P)-1):
        for j in range(nu): a_=i*nu+j;b_=i*nu+(j+1)%nu; F+=[(a_,b_,a_+nu),(b_,b_+nu,a_+nu)]
    C=np.tile(np.append(R(renk_),0),(len(V),1)); return np.array(V),np.array(F),np.array(N),C,np.full(len(V),parlak)
def yuzey_y(x,z,y0=-0.6):   # onden bakinca kafa yuzeyinin y'si
    y=y0
    for _ in range(60): 
        d=tum(np.array([[x,y,z]]))[0]; y+=d*0.8
        if d<1e-4: break
    return y
DUS=0
def yuz():
    P=[]; a,b,c1,c2=(20,12,12,8) if not DUS else (12,8,7,5); ez=0.700; ex=0.172
    for s in (1,-1):
        c=np.array([s*ex,yuzey_y(s*ex,ez)+0.012,ez]); d=rot('z',s*24)@rot('x',-10)
        P.append(kure(c,(0.083,0.034,0.104),'2A1A35',1.0,a,b,0,d))
        P.append(kure(c+d@np.array([-0.024,-0.029,0.038]),(0.029,0.012,0.033),'FFFFFF',0.6,c1,c2,0,d))
        P.append(kure(c+d@np.array([0.026,-0.030,-0.042]),(0.014,0.008,0.016),'FFFFFF',0.6,6,5,0,d))
    P.append(kure((0,yuzey_y(0,0.615)+0.004,0.622),(0.034,0.020,0.022),'F0708A',0.7,12,8))
    for s in (1,-1):
        pts=[]
        for t in np.linspace(0,np.pi*0.92,9 if not DUS else 6):
            x=s*(0.040-0.040*np.cos(t)); z=0.592-0.030*np.sin(t); pts.append((x,yuzey_y(x,z)-0.001,z))
        P.append(tup(pts,0.0085 if not DUS else 0.010,'7A3A4C',0.2,7 if not DUS else 5))
    return P
