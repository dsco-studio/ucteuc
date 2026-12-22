import numpy as np
from kedi import R, rot
def _c(n,renk,mask): return np.tile(np.append(R(renk),mask),(n,1))
def kutu(c,b,r=0.05,renk='FFFFFF',mask=0,parlak=0.15,seg=2,don=None,ust=None):
    """yuvarlatilmis kutu; b: tam boyut. ust=(sx,sy): ust yuz daralmasi"""
    h=np.array(b,float)/2; r=min(r,h.min()*0.999); V=[];F=[];N=[];o=0
    def eks(i): 
        a=np.linspace(0,1,seg+1); k=1-np.cos(a*np.pi/2) if False else a
        d=r*np.tan(a*np.pi/4)   # kose izgarasi
        sol=-h[i]+r-d[::-1]; sag=h[i]-r+d; return np.concatenate([sol,sag])
    for ax in range(3):
        u,v=(ax+1)%3,(ax+2)%3; eu,ev=eks(u),eks(v)
        for s in (1,-1):
            g=np.zeros((len(eu),len(ev),3)); g[...,u]=eu[:,None]; g[...,v]=ev[None,:]; g[...,ax]=s*h[ax]; p=g.reshape(-1,3)
            ic=np.clip(p,-(h-r),h-r); n=p-ic; n/=np.linalg.norm(n,axis=1,keepdims=True); q=ic+n*r; V.append(q);N.append(n)
            nu,nv=len(eu),len(ev)
            for i in range(nu-1):
                for j in range(nv-1):
                    a=o+i*nv+j;b_=a+nv;c_=a+1;d_=b_+1; F+= [(a,b_,d_),(a,d_,c_)] if s>0 else [(a,d_,b_),(a,c_,d_)]
            o+=len(p)
    V=np.concatenate(V);N=np.concatenate(N)
    if ust is not None:
        t=(V[:,2]+h[2])/(2*h[2]); V[:,0]*=1+(ust[0]-1)*t; V[:,1]*=1+(ust[1]-1)*t
    if don is not None: V=V@don.T;N=N@don.T
    return V+np.array(c),np.array(F),N,_c(len(V),renk,mask),np.full(len(V),parlak)
def donel(prof,c=(0,0,0),n=20,renk='FFFFFF',mask=0,parlak=0.15,don=None,sert=35):
    """prof: [(r,z,renk?,mask?)] alttan uste; sert acilarda normal bolunur"""
    P=[(p[0],p[1]) for p in prof]; Rn=[(p[2] if len(p)>2 else renk,p[3] if len(p)>3 else mask) for p in prof]
    V=[];N=[];C=[];F=[];o=0; an=np.linspace(0,2*np.pi,n,endpoint=False); cs=np.stack([np.cos(an),np.sin(an)],1)
    seg=[]
    for i in range(len(P)-1):
        d=np.subtract(P[i+1],P[i]); l=np.hypot(*d); seg.append((d[1]/l,-d[0]/l) if l>1e-9 else (1,0))
    for i in range(len(P)-1):
        def nr(k):   # kose k'da yumusatma
            a=np.array(seg[i]); 
            if 0<=k<len(seg):
                b=np.array(seg[k]); 
                if np.degrees(np.arccos(np.clip(a@b,-1,1)))<sert: a=a+b; a/=np.linalg.norm(a)
            return a
        for q,k in ((i,i-1),(i+1,i+1)):
            nn=nr(k); r,z=P[q]; V.append(np.column_stack([cs*r,np.full(n,z)])); N.append(np.column_stack([cs*nn[0],np.full(n,nn[1])])); C.append(_c(n,*Rn[i]))
        for j in range(n):
            a=o+j;b=o+(j+1)%n; F+=[(a,b,b+n),(a,b+n,a+n)]
        o+=2*n
    V=np.concatenate(V);N=np.concatenate(N)
    if don is not None: V=V@don.T;N=N@don.T
    return V+np.array(c),np.array(F),N,np.concatenate(C),np.full(len(V),parlak)
def simit(c,R0,r,n=18,m=8,renk='222222',mask=0,parlak=0.2,don=None,renkf=None):
    V=[];N=[];F=[];C=[]
    for i in range(n):
        a=2*np.pi*i/n
        for j in range(m):
            b=2*np.pi*j/m; N.append((np.cos(a)*np.cos(b),np.sin(a)*np.cos(b),np.sin(b))); V.append(((R0+r*np.cos(b))*np.cos(a),(R0+r*np.cos(b))*np.sin(a),r*np.sin(b)))
            rr=renkf(a) if renkf else renk; C.append(np.append(R(rr),mask))
            p=i*m+j;q=((i+1)%n)*m+j;p2=i*m+(j+1)%m;q2=((i+1)%n)*m+(j+1)%m; F+=[(p,q,q2),(p,q2,p2)]
    V=np.array(V);N=np.array(N)
    if don is not None: V=V@don.T;N=N@don.T
    return V+np.array(c),np.array(F),N,np.array(C),np.full(len(V),parlak)
def cati(anahat,katlar,renkler,kapak=None,kapakrenk=('FFFFFF',0),parlak=0.15,sert=30):
    """anahat(ol)->(n,2) kapali cevre; katlar=[(olcek,z)], renkler her bant icin (renk,mask)"""
    V=[];N=[];C=[];F=[];o=0; H=[np.column_stack([anahat(o_),np.full(len(anahat(o_)),z)]) for o_,z in katlar]; n=len(H[0])
    def bn(i):   # bandin normali
        A,B=H[i],H[i+1]; t=np.roll(A,-1,0)-np.roll(A,1,0); u=B-A; m=np.cross(t,u); return m/np.maximum(np.linalg.norm(m,axis=1,keepdims=True),1e-9)
    BN=[bn(i) for i in range(len(H)-1)]
    for i in range(len(H)-1):
        for q,k in ((i,i-1),(i+1,i+1)):
            nn=BN[i]
            if 0<=k<len(BN):
                b=BN[k]; yak=(nn*b).sum(1)>np.cos(np.radians(sert)); m=nn+b; m/=np.maximum(np.linalg.norm(m,axis=1,keepdims=True),1e-9); nn=np.where(yak[:,None],m,nn)
            V.append(H[q]);N.append(nn);C.append(_c(n,*renkler[i]))
        for j in range(n):
            a=o+j;b=o+(j+1)%n; F+=[(a,b,b+n),(a,b+n,a+n)]
        o+=2*n
    if kapak is not None:
        T=H[-1]; V.append(T);N.append(np.tile((0,0,1.0),(n,1)));C.append(_c(n,*kapakrenk)); V.append(T.mean(0,keepdims=True));N.append(np.array([[0,0,1.0]]));C.append(_c(1,*kapakrenk)); 
        for j in range(n): F.append((o+j,o+(j+1)%n,o+n))
    V=np.concatenate(V); return V,np.array(F),np.concatenate(N),np.concatenate(C),np.full(len(V),parlak)
