# Oda yuzeyleri: parke, hali (kilim), duvar kagidi. Kullanim: python3 doku_oda.py
import numpy as np, cv2, math, cairocffi as cairo, os
from scipy.ndimage import gaussian_filter as gf
from doku_mg import S,hx,dik,dai,elmas,basamak,cok,ciz,yol,cicek,KR,LA,HA,KI,YE,BE,TU,MO,SI
K=os.path.dirname(os.path.abspath(__file__)); r=np.random.RandomState(8)
def yaz(ad,a): cv2.imwrite(f'{K}/dok/{ad}.png',a)
def parke(N=1024,n=8,w=None,ton=((214,158,98),(196,138,80),(226,172,112),(205,148,88))):   # balik sirti, doseli
    g=N//n; L=4*g; im=np.zeros((N,N,3),np.float32); k=0
    dan=gf(r.normal(size=(N,N)),(1.1,46),mode='wrap'); dan/=dan.std(); dam=gf(r.normal(size=(N,N)),(3.5,90),mode='wrap'); dam/=dam.std()
    kul=np.zeros((N,N),np.uint8)
    def tahta(x,y,yatay):
        nonlocal k
        W_,H_=(L,g) if yatay else (g,L); q=np.array(ton[r.randint(len(ton))],np.float32)*(1+r.uniform(-.05,.05)); ox,oy=r.randint(N),r.randint(N); D=np.roll(np.roll(dan+dam*.8,ox,1),oy,0)[:H_ if yatay else W_,:W_ if yatay else H_]; D=D if yatay else D.T; t=q[None,None]*(1+.050*D[...,None]); e=np.minimum(np.minimum(np.arange(H_)[:,None],np.arange(H_)[::-1][:,None]),np.minimum(np.arange(W_)[None],np.arange(W_)[::-1][None])).astype(np.float32); t=t*(1-.52*np.exp(-(e/1.5)**2))[...,None]*(1+.10*np.exp(-((e-4)/2.)**2))[...,None]
        yy=(y+np.arange(H_))%N; xx=(x+np.arange(W_))%N; im[np.ix_(yy,xx)]=t; k+=1
    for s in range(-n,2*n):
        for t in range(-n,2*n):
            x=(s*1+t*4)*g; y=(s*1-t*4)*g   # balik sirti orgu
            if 0<=x<N+1 and True: pass
    # klasik 4:1 balik sirti: satir basina kayan yatay + dikey tahtalar
    for i in range(n):
        for j in range(-1,n//4+1):
            tahta(i*g+j*8*g,i*g,True); tahta(i*g+4*g+j*8*g,i*g,False) if False else None
    for i in range(n):
        for j in range(-1,n//4+1): tahta(i*g+7*g+j*8*g,(i-3)*g-4*g+g*0+4*g,False) if False else None
    return im
def parke2(N=1024,n=16):   # kisa kenarli kilitli (iki yonlu) parke: 45 derece balik sirti gorunumu
    b=N//n; im=np.zeros((N,N,3),np.float32); ton=((222,170,112),(208,152,94),(232,184,128),(214,160,102),(200,144,88)); Y,X=np.mgrid[0:N,0:N]
    dan=gf(r.normal(size=(N,N)),(1.2,40),mode='wrap'); dan/=dan.std(); sut=X//(2*b*2); yon=((X//(4*b))%2)*2-1; xx=X%(4*b); yy=(Y+yon*xx*1.0)%N; sat=(yy//(b*1.6)).astype(int); 
    return im
def zemin_parke(N=1024,kol=4,h=64):   # sevron: dikey kolonlar, tahtalar capraz
    im=np.zeros((N,N,3),np.float32); ton=np.array(((150,186,226),(118,158,206),(166,200,234),(134,174,216),(126,164,208)),np.float32)[:,::1]; Y,X=np.mgrid[0:N,0:N].astype(np.float32); W=N/kol; k=(X//W).astype(int); u=(X%W); s=np.where(k%2==0,1.,-1.); v=(Y+s*u*.72)%N; i=(v//h).astype(int); f=v%h
    q=r.randint(0,len(ton),(kol,N//h)); p=r.uniform(-.045,.045,(kol,N//h)); im=ton[q[k,i]]*(1+p[k,i])[...,None]; dan=gf(r.normal(size=(N,N)),(1.3,60),mode='wrap'); dan/=dan.std(); yv=((v+r.randint(0,N,(kol,N//h))[k,i])%N).astype(int); xv=((u*1.23+k*301)%N).astype(int); D=dan[yv,xv]; im=im*(1+.050*D)[...,None]
    e=np.minimum(np.minimum(f,h-f),np.minimum(u,W-u)); im=im*(1-.42*np.exp(-(e/1.7)**2))[...,None]*(1+.07*np.exp(-((e-5)/2.4)**2))[...,None]; A=np.dstack([np.clip(im,0,255),np.full((N,N),255.)]); return A.astype(np.uint8)
yaz('parke',zemin_parke())
def hali(w=1024,h=1408):
    s=S(w,h,hx('C8452F'),0.); f=s.f; k1,k2,k3,k4,k5=hx('F7E6C4'),hx('24365E'),hx('E9A93A'),hx('B93A28'),hx('2E8C86')
    f(dik(0,0,w,h),k1); f(dik(22,22,w-44,h-44),k2); 
    for i in range(31):
        x=22+i*(w-44)/30
        for y,d in ((22,1),(h-22,-1)): f(cok([(x-16,y),(x+16,y),(x,y+d*44)]),k3)
    for i in range(42):
        y=22+i*(h-44)/41
        for x,d in ((22,1),(w-22,-1)): f(cok([(x,y-16),(x,y+16),(x+d*44,y)]),k3)
    f(dik(84,84,w-168,h-168),k1); f(dik(98,98,w-196,h-196),k4)
    def goz(x,y,g,a,b,c): f(basamak(x,y,4,g),a); f(basamak(x,y,3,g),b); f(basamak(x,y,2,g),c); f(basamak(x,y,1,g*.8),a)
    n1=9; n2=13
    for i in range(n1):
        x=150+i*(w-300)/(n1-1)
        for y in (150,h-150): goz(x,y,9,k1,k2,k3 if i%2 else k5)
    for i in range(1,n2-1):
        y=150+i*(h-300)/(n2-1)
        for x in (150,w-150): goz(x,y,9,k1,k2,k3 if i%2 else k5)
    f(dik(204,204,w-408,h-408),k1); f(dik(216,216,w-432,h-432),k5); f(dik(232,232,w-464,h-464),k2)
    m=w/2
    for y in (h*.29,h*.5,h*.71):
        f(basamak(m,y,6,25),k1); f(basamak(m,y,5,25),k4); f(basamak(m,y,4,25),k3); f(basamak(m,y,3,24),k1); f(basamak(m,y,2,24),k5); f(basamak(m,y,1,20),k1)
        for sx in (1,-1): f(cok([(m+sx*176,y),(m+sx*232,y-54),(m+sx*232,y+54)]),k3); f(cok([(m+sx*196,y),(m+sx*232,y-34),(m+sx*232,y+34)]),k4)
    for y in (h*.395,h*.605):
        for sx in (1,-1): goz(m+sx*150,y,13,k1,k4,k3)
    for y in (h*.185,h*.815): goz(m,y,12,k1,k5,k3); goz(m-150,y,10,k3,k4,k1); goz(m+150,y,10,k3,k4,k1)
    a=s.al().astype(np.float32); do=.93+.07*np.sin(np.arange(h)[:,None]*math.pi/2.2)*np.ones((1,w)); no=1+gf(r.normal(size=(h,w)),1.0)*.10; a[...,:3]=np.clip(a[...,:3]*(do*no)[...,None],0,255); a[...,3]=0; return a.astype(np.uint8)
yaz('hali',hali())
def kagit(N=512):   # 70'ler duvar kagidi: ic ice yapraklar (alfa=ton)
    s=S(N,N,(1,1,1),1.); c1,c2,c3=(.93,.93,.93),(.86,.86,.86),(1.,1.,1.)
    for ox,oy in ((0,0),(N/2,N/2),(N,0),(0,N),(N,N),(N/2,-N/2),(N/2,N*1.5),(-N/2,N/2),(N*1.5,N/2)):
        y=lambda k:yol((ox,oy+250*k),(ox-150*k,oy+140*k,ox-128*k,oy-90*k,ox,oy-236*k),(ox+128*k,oy-90*k,ox+150*k,oy+140*k,ox,oy+250*k))
        for k,q in ((.98,c2),(.80,c3),(.60,c2),(.40,c1),(.22,c3)): s.f(y(k),q,1.)
    return s.al()
yaz('kagit',kagit())
for ad in ('parke','hali','kagit'): b=cv2.imread(f'{K}/dok/{ad}.png',-1); print(ad,b.shape)
o=[cv2.resize(cv2.imread(f'{K}/dok/{ad}.png'),(420,576 if ad=='hali' else 420)) for ad in ('parke','hali','kagit')]; H=max(x.shape[0] for x in o); cv2.imwrite(K+'/kare/oda_doku.jpg',np.hstack([cv2.copyMakeBorder(x,0,H-x.shape[0],0,8,cv2.BORDER_CONSTANT) for x in o]))
