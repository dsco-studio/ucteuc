# Bolum yiginlari (fizik): python3 uret.py <cikis.json> <ilk> <son> [surec]  -> ham yerlesimler (tools/levels Program.cs sepet sirasini ve zorlugu ayarlar)
import sys,json,math,os,numpy as np
from numba import njit
from yigin import *; from esya_tablo import *
EG=math.radians(52); SE,CE=math.sin(EG),math.cos(EG); BAK=np.array([0,-SE,CE]); G=.075   # izgara
_org={}
def orgu_(ad):
    if ad not in _org:
        b=open(f'{K}/model/{ad}.bytes','rb').read(); n,t=struct.unpack('<II',b[4:12]); P=np.frombuffer(b[12:12+n*28],dtype=np.dtype([('p','<f4',3),('k','u1',16)]))['p'].astype(np.float64); F=np.frombuffer(b[12+n*28:],dtype='<u2' if n<65535 else '<u4').astype(np.int64).reshape(-1,3); _org[ad]=(P,F)
    return _org[ad]
@njit(cache=True)
def raster(U,V,D,F,lo,hi,u0,v0,g,nu,nv):   # ucgenleri izgaraya basar: hucre basina en kucuk / en buyuk D
    for k in range(F.shape[0]):
        a,b,c=F[k]; ax=(U[a]-u0)/g; ay=(V[a]-v0)/g; bx=(U[b]-u0)/g; by=(V[b]-v0)/g; cx=(U[c]-u0)/g; cy=(V[c]-v0)/g; x0=int(math.floor(min(ax,bx,cx))); x1=int(math.ceil(max(ax,bx,cx))); y0=int(math.floor(min(ay,by,cy))); y1=int(math.ceil(max(ay,by,cy))); d=(bx-ax)*(cy-ay)-(cx-ax)*(by-ay)
        for x in range(max(x0,0),min(x1+1,nu)):
            for y in range(max(y0,0),min(y1+1,nv)):
                if abs(d)<1e-9: continue
                px,py=float(x),float(y); w1=((bx-px)*(cy-py)-(cx-px)*(by-py))/d; w2=((cx-px)*(ay-py)-(ax-px)*(cy-py))/d; w3=1-w1-w2
                if w1<-1e-6 or w2<-1e-6 or w3<-1e-6: continue
                z=w1*D[a]+w2*D[b]+w3*D[c]
                if z<lo[x,y]: lo[x,y]=z
                if z>hi[x,y]: hi[x,y]=z
def iliski(adlar,s):
    """donus: ust[i] (dogrudan engeller), gz[i] [(a,oran)] ekranda orten, gor[i] ilk gorunen oran"""
    n=len(adlar); nu,nv=int(20/G),int(30/G); TA=[];TB=[];KA=[];KB=[]
    for a,(t,R) in zip(adlar,s):
        P,F=orgu_(a); W=P@R.T+t; u0,w0,z0=-10.,-15.,-15.
        for U,V,D,L,KK in ((W[:,0],W[:,2],W[:,1],TA,KA),(W[:,0],W[:,1]*CE+W[:,2]*SE,W@np.array([0,-SE,CE]),TB,KB)):   # ustten; kameradan (D: derinlik)
            i0,j0=int((U.min()+10)/G)-1,int((V.min()+15)/G)-1; i1,j1=int((U.max()+10)/G)+3,int((V.max()+15)/G)+3; lo=np.full((i1-i0,j1-j0),1e9); hi=np.full((i1-i0,j1-j0),-1e9); raster(U,V,D,F,lo,hi,-10+i0*G,-15+j0*G,G,i1-i0,j1-j0); L.append((lo,hi)); KK.append((i0,j0,i1,j1,int((hi>-1e8).sum())))
    ed={}; gz=[[] for _ in range(n)]
    def kes(A,B): return max(A[0],B[0]),max(A[1],B[1]),min(A[2],B[2]),min(A[3],B[3])
    for a in range(n):
        for b in range(n):
            if a==b: continue
            i0,j0,i1,j1=kes(KA[a],KA[b]); fd=0.
            if i1>i0 and j1>j0:
                la=TA[a][0][i0-KA[a][0]:i1-KA[a][0],j0-KA[a][1]:j1-KA[a][1]]; hb=TA[b][1][i0-KA[b][0]:i1-KA[b][0],j0-KA[b][1]:j1-KA[b][1]]; m=(la<1e8)&(hb>-1e8); fd=float((m&(la>hb-.16)).sum())/max(KA[b][4],1)
            i0,j0,i1,j1=kes(KB[a],KB[b]); fo=0.
            if i1>i0 and j1>j0:
                la=TB[a][0][i0-KB[a][0]:i1-KB[a][0],j0-KB[a][1]:j1-KB[a][1]]; lb=TB[b][0][i0-KB[b][0]:i1-KB[b][0],j0-KB[b][1]:j1-KB[b][1]]; m=(la<1e8)&(lb<1e8); fo=float((m&(la<lb-.02)).sum())/max(KB[b][4],1)
            if fo>.04: gz[b].append((a,round(fo,3)))
            w=max(fd/.13,fo/.42)
            if w>=1: ed[(a,b)]=w      # a, b'yi kilitler
    # karsilikli kilit ve donguler: zayif olani at
    for (a,b) in list(ed):
        if (b,a) in ed and (a,b) in ed: del ed[(a,b) if ed[(a,b)]<ed[(b,a)] else (b,a)]
    while True:
        d=dongu(n,ed)
        if d is None: break
        del ed[min(d,key=lambda e:ed[e])]
    # dogrudan olmayan (gecisli) kenarlari sadelestirme: kural icin fark etmez, dosya kuculur
    ust=[[] for _ in range(n)]
    for a,b in ed: ust[b].append(a)
    er=[None]*n
    def eris(i):
        if er[i] is None: er[i]=set(ust[i]); [er[i].update(eris(u)) for u in ust[i]]
        return er[i]
    for i in range(n): eris(i)
    ust=[[u for u in ust[i] if not any(u in er[q] for q in ust[i] if q!=u)] for i in range(n)]; gor=[]
    B=np.full((nu,nv),1e9); Kim=np.full((nu,nv),-1)
    for i in range(n): i0,j0,i1,j1,_=KB[i]; l=TB[i][0]; q=B[i0:i1,j0:j1]; m=l[:q.shape[0],:q.shape[1]]<q; q[m]=l[:q.shape[0],:q.shape[1]][m]; Kim[i0:i1,j0:j1][m]=i
    for i in range(n): gor.append(round(float((Kim==i).sum())/max(KB[i][4],1),3))
    return ust,gz,gor
def dongu(n,ed):
    kom=[[] for _ in range(n)]
    for a,b in ed: kom[a].append(b)
    renk=[0]*n; ebe={}
    for s0 in range(n):
        if renk[s0]: continue
        y=[(s0,iter(kom[s0]))]; renk[s0]=1
        while y:
            u,it=y[-1]; v=next(it,None)
            if v is None: renk[u]=2; y.pop(); continue
            if renk[v]==0: ebe[v]=u; renk[v]=1; y.append((v,iter(kom[v])))
            elif renk[v]==1:
                L=[(u,v)]; q=u
                while q!=v: L.append((ebe[q],q)); q=ebe[q]
                return L
    return None
def okunur(ad,R):
    y=yonler(T[KIMLIK[ad]][3])
    if y is None: return 1.
    Ru=S@R@S; return max(float((Ru@np.array(v,float))@np.array([0,-CE,SE])) for v in y)   # z yukari eksende kamera yonu: (0,-cos,sin)
YUZ={t[0]:yonler(t[3]) for t in T}
def yerlestir(L,tohum,alan,engel=(),dene=4):
    en=None
    for k in range(dene):
        s,v=yig(L,alan=alan,tohum=tohum*31+k,durus={t[0]:t[2] for t in T},ort=.6,engel=engel,yuz=YUZ); P=np.array([t for t,_ in s]); kotu=sum(1 for a,(t,R) in zip(L,s) if okunur(a,R)<.12); dis=sum(1 for t,_ in s if not (alan[0]-.4<t[0]<alan[1]+.4 and alan[2]-.5<t[2]<alan[3]+.5) or t[1]<-.2 or t[1]>4.6); puan=kotu+dis*20+max(0,v-.5)*2
        if en is None or puan<en[0]: en=(puan,s,kotu,dis)
        if puan<=len(L)*.03: break
    return en
def quat(R):
    q=np.zeros(4); mujoco.mju_mat2Quat(q,np.asarray(R,float).ravel()); return q

# ---------------- bolum plani ----------------
# daireler (kat kat): her dairenin bolum sayisi. Program ve oyun da ayni listeyi kullanir (Core/MGDaire.cs)
DB=[5,7,8,10,10,12,12,14,14,16,16,16,18,18,18,20,20,20,20,20,20,20,20,20,26]
def daire(n):   # -> (daire sirasi, daire icindeki sira 0.., dairedeki bolum sayisi)
    n-=1
    for d,k in enumerate(DB):
        if n<k: return d,n,k
        n-=k
    return len(DB)-1,DB[-1]-1,DB[-1]
def oda_(n):
    d,i,k=daire(n)
    if i==k-1: return 0            # son misafir salonda agirlanir
    if d==0: return [0,0,3,1][i]
    return [0,3,1,4,2,0,5,3,1,2,4,0,5][(i+d*3)%13]
def plan(n):
    """esya sayisi, tur sayisi, acik sepet, dolap gozu, zorluk, hedef bot orani"""
    d,i,k=daire(n); z=2 if (n%10==0 and n>=20) else 1 if (n%5==0 and n>=10) or (i==k-1 and n>=12) else 0
    N=[9,12,18,24,30][n-1] if n<=5 else int(np.interp(n,[6,10,20,40,80,150,400],[34,44,56,68,78,84,90])); r=np.random.RandomState(n*77+5)
    if n>5: N=int(N*[1.,1.10,1.22][z]*r.uniform(.92,1.08))
    tur=[3,4,5,5,6][n-1] if n<=5 else int(round(np.interp(n,[6,20,60,150,400],[6,8,10,12,13])+z*.7+r.uniform(-.6,.6)))
    h=np.interp(n,[1,5,10,20,40,80,150,300],[1,.99,.93,.80,.66,.56,.48,.42]); h=h*[1.,.62,.42][z]; 
    if n>1 and (n-1)%10==0: h=min(1,h*1.35)     # zor bolumden sonra nefes
    return dict(N=min(N,118),tur=tur,acik=2 if n<=2 else 3,goz=[6,5,5][z],zorluk=z,hedef=round(float(h),3))
def alan_(N,n):
    a=N*2.35/np.interp(n,[1,5,10,30,100],[1.05,1.35,1.7,2.1,2.35]); en=min(9.1,max(5.2,math.sqrt(a*1.0))); boy=min(9.0,max(4.2,a/en)); return (-en/2,en/2,-.5-boy/2,-.5+boy/2)
def bolum(n):
    p=plan(n); r=np.random.RandomState(n*991+3); oda=oda_(n); hav=[i for i,t in enumerate(T) if oda in t[4]]; dig=[i for i in range(len(T)) if i not in hav]; r.shuffle(hav); r.shuffle(dig); tur=(hav+dig)[:min(p['tur'],len(T))]
    # adetler: her tur en az 3; kalani dagit (sepetler 3..6)
    ad={t:3 for t in tur}; k=p['N']-3*len(tur)
    while k>0:
        t=tur[r.randint(len(tur))]; e=3 if (k>=3 and ad[t]%3==0 and r.uniform()<.5) else 1; ad[t]+=min(e,k); k-=e
    L=[AD[t] for t,c in ad.items() for _ in range(c)]; r.shuffle(L); _,s,kotu,dis=yerlestir(L,n,alan_(len(L),n)); ust,gz,gor=iliski(L,s); Y=[]
    for i,(a,(t,R)) in enumerate(zip(L,s)): Y.append(dict(t=KIMLIK[a],r=int(r.randint(len(T[KIMLIK[a]][1]))),o=0,b=-1,p=[round(float(v),4) for v in list(t)+[quat(R)[1],quat(R)[2],quat(R)[3],quat(R)[0]]],u=[int(u) for u in ust[i]],g=gor[i],z=gz[i]))
    return dict(no=n,oda=oda,palet=daire(n)[0],goz=p['goz'],acik=p['acik'],zorluk=p['zorluk'],misafir=int(r.randint(4)),hedef=p['hedef'],kotu=kotu,dis=dis,y=Y)
if __name__=='__main__':
    from multiprocessing import Pool; import time
    c,a,b=sys.argv[1],int(sys.argv[2]),int(sys.argv[3]); t=time.time()
    with Pool(int(sys.argv[4]) if len(sys.argv)>4 else 2) as h: B=h.map(bolum,range(a,b+1),chunksize=1)
    json.dump(B,open(c,'w')); print(len(B),'bolum',round(time.time()-t,1),'sn; okunmaz',sum(x['kotu'] for x in B),'/',sum(len(x['y']) for x in B),'dis',sum(x['dis'] for x in B))
