# 3.0 arayuz parcalari (emaye tabela, kara tahta, cekmece, pirinc etiket, zincir, sira fisi ...): yukseklik haritasindan, oyundaki
# 3B esyalarla AYNI isik, AYNI ortam yansimasi ve AYNI ahsap formuluyle (gl/nesne.glsl) cizilir. Cikti: ui/*.png
# olcu: 1080 genislikteki tuval pikseli ("birim"); Q = doku yogunlugu (Unity'de pixelsPerUnitMultiplier = Q)
import numpy as np, cv2, sys, os
Q=1.5; SS=2; K=Q*SS                                    # K: cizim pikseli / birim
GUN=np.array([1.52,1.27,.98]); GOK=np.array([.42,.39,.40]); YER=np.array([.27,.19,.14]); LY=np.array([-.46,.62,-.70]); LY=LY/np.linalg.norm(LY)
hx=lambda s: np.array([int(s[i:i+2],16)/255 for i in (0,2,4)])
lin=lambda c: c*(c*(c*0.305306011+0.682171111)+0.012522878)
def srgb(c): return np.where(c<=.0031308,c*12.92,1.055*np.power(np.maximum(c,1e-9),1/2.4)-.055)
_o=cv2.imread('dok/ortam.png',-1).astype(np.float32)/255; _o=np.dstack([lin(_o[...,2::-1]),(_o[...,3]**2*4)[...,None]]); ORT=[_o[...,:3]*_o[...,3:]]
for i in range(6): ORT.append(cv2.resize(cv2.GaussianBlur(ORT[-1],(0,0),1.0,borderType=cv2.BORDER_REPLICATE),None,fx=.5,fy=.5,interpolation=cv2.INTER_AREA))
def ortam(r,puruz):
    lod=min(5.99,puruz*6); i=int(lod); f=lod-i; u=np.arctan2(r[...,0],r[...,2])*.15915494+.5; v=np.arcsin(np.clip(r[...,1],-1,1))*.31830989+.5
    def al(m): h,w=m.shape[:2]; return cv2.remap(m.astype(np.float32),((u%1)*w-.5).astype(np.float32),((1-v)*h-.5).astype(np.float32),cv2.INTER_LINEAR,borderMode=cv2.BORDER_WRAP)
    return al(ORT[i])*(1-f)+al(ORT[i+1])*f
_g=cv2.imread('dok/gurultu.png',-1).astype(np.float32)/255; _g=_g[...,[2,1,0,3]] if _g.shape[2]==4 else np.dstack([_g[...,::-1],_g[...,0]])
def gur(u,v): h,w=_g.shape[:2]; return cv2.remap(_g,((u%1)*w).astype(np.float32),((v%1)*h).astype(np.float32),cv2.INTER_LINEAR,borderMode=cv2.BORDER_WRAP)
def izgara(w,h): W,H=int(round(w*K)),int(round(h*K)); x=(np.arange(W)+.5)/K; y=(np.arange(H)+.5)/K; return np.meshgrid(x,y)
def ykd(X,Y,x0,y0,x1,y1,r):      # yuvarlak koseli dikdortgen: ici eksi
    cx,cy=(x0+x1)/2,(y0+y1)/2; qx=np.abs(X-cx)-((x1-x0)/2-r); qy=np.abs(Y-cy)-((y1-y0)/2-r); return np.hypot(np.maximum(qx,0),np.maximum(qy,0))+np.minimum(np.maximum(qx,qy),0)-r
def centik(X,Y,x0,y0,x1,y1,r):   # koseleri ice oyuk dikdortgen (eski emaye tabelalarin ic cizgisi)
    d=np.maximum(np.maximum(x0-X,X-x1),np.maximum(y0-Y,Y-y1))
    for cx in (x0,x1):
        for cy in (y0,y1): d=np.maximum(d,r-np.hypot(X-cx,Y-cy))
    return d
aa=lambda d,g=.5: np.clip(.5-d*K*g,0,1)                 # kenar yumusatma (birim uzaklik -> kapsama)
yum=lambda a,b,x: (lambda t: t*t*(3-2*t))(np.clip((x-a)/(b-a),0,1))
def ahsap(X,Y,ton=None,yon='x',o=.010,kay=(0,0)):       # nesne.glsl m==2/3 (1 birim = o dunya birimi)
    a,b=(X,Y) if yon=='x' else (Y,X); a=a*o+kay[0]; b=b*o+kay[1]; g=gur(a*.045,b*.62); h=gur(a*.13,b*2.6+.3); dm=gur(a*.02,b*.21+.6)[...,2]; dl=.34+.62*g[...,0]+.34*h[...,1]+.42*dm; alb=np.repeat(dl[...,None],3,2); t=yum(.7,1.2,dl)[...,None]; alb=alb*(np.array([.92,.86,.80])*(1-t)+np.array([1.08,1.02,.92])*t)
    return alb*(1 if ton is None else lin(hx(ton))), ((g[...,0]-.5)*.4+(h[...,0]-.5)*.6)
def cizdir(h,alb,par=.5,met=0.0,ao=None,kab=None,gol=1.0,sar=.30,ek=None):
    """h: yukseklik (birim), alb: dogrusal renk, par: parlaklik, met: metal, kab: ince kabarti egimi"""
    gy,gx=np.gradient(cv2.GaussianBlur(h.astype(np.float32),(0,0),.6)); gx=gx*K; gy=-gy*K
    if kab is not None: gx=gx+kab*.20; gy=gy+kab*.20
    N=np.dstack([-gx,-gy,-np.ones_like(gx)]); N/=np.linalg.norm(N,axis=2,keepdims=True); par=np.asarray(par,np.float32)*np.ones_like(h); met=(np.asarray(met,np.float32)*np.ones_like(h))[...,None]; ao=np.ones_like(h) if ao is None else ao
    nl=N@LY; d=(np.clip((nl+sar)/(1+sar),0,1)*gol)[...,None]; ort=(YER*(1-(N[...,1:2]*.5+.5))+GOK*(N[...,1:2]*.5+.5))*(.30+.70*ao[...,None]); c=alb*(GUN*d+ort)*(1-met*.80)
    Hv=LY+np.array([0,0,-1.]); Hv/=np.linalg.norm(Hv); nh=np.clip(N@Hv,0,1); p2=(par*par); c=c+GUN*(np.power(nh,10+410*p2)*(.02+1.28*p2)*np.maximum(nl,0)*gol)[...,None]*((1-met)+alb*1.5*met)
    nv=np.clip(-N[...,2],0,1); f=1-nv; fr=(.04+.96*f**5)[...,None]; R=2*nv[...,None]*N-np.array([0,0,-1.])*1.0; R=2*(N@np.array([0,0,-1.]))[...,None]*N-np.array([0,0,-1.])
    o=np.zeros_like(c); 
    for q in np.unique(np.round(par,2)):
        m=np.abs(par-q)<.011
        if m.any(): ys,xs=np.where(m); y0,y1,x0,x1=ys.min(),ys.max()+1,xs.min(),xs.max()+1; t=ortam(R[y0:y1,x0:x1],.75*(1-q)); mm=m[y0:y1,x0:x1][...,None]; o[y0:y1,x0:x1]=np.where(mm,t,o[y0:y1,x0:x1])
    c=c+o*((1-met)*fr*par[...,None]*1.15+met*alb*(.85+.6*fr))*(.40+.60*ao[...,None])
    if ek is not None: c=c+ek
    return c
def son(c,a,ad,golge=None):
    """ton egrisi, sRGB, kucultme, kaydet. golge: ayri (siyah) alfa katmani altta"""
    c=np.maximum(c,0); m=c.max(-1,keepdims=True); k=np.where(m>.70,(.70+(1-np.exp(-(m-.70)/.36))*.30)/np.maximum(m,1e-6),1); c=c*k*(1-yum(1.0,2.6,m)*.45)+np.minimum(m,1)*yum(1.0,2.6,m)*.45
    if golge is not None:
        gr,ga=golge; A=a+ga*(1-a); c=np.where(A[...,None]>1e-4,(c*a[...,None]+lin(gr)*(ga*(1-a))[...,None])/np.maximum(A[...,None],1e-4),c); a=A
    h,w=a.shape; W,H=int(round(w/SS)),int(round(h/SS)); p=cv2.resize((c*a[...,None]).astype(np.float32),(W,H),interpolation=cv2.INTER_AREA); al=cv2.resize(a.astype(np.float32),(W,H),interpolation=cv2.INTER_AREA); c=np.where(al[...,None]>1e-4,p/np.maximum(al[...,None],1e-4),0)
    s=srgb(np.clip(c,0,1)); 
    # saydam piksellerin rengi komsudan alinir (kenarda koyu cizgi olmasin)
    im=np.dstack([s[...,::-1],al]); d=im.copy(); mk=(al>.02).astype(np.float32)
    for r in (2,4,8): b=cv2.blur(im[...,:3]*mk[...,None],(2*r+1,2*r+1)); n=cv2.blur(mk,(2*r+1,2*r+1))[...,None]; d[...,:3]=np.where((al[...,None]<=.02)&(n>1e-3)&(d[...,:3].sum(-1,keepdims=True)<=1e-6),b/np.maximum(n,1e-3),d[...,:3])
    d[...,3]=al; cv2.imwrite(f'ui/{ad}.png',(np.clip(d,0,1)*255+.5).astype(np.uint8)); return d
def dusen(a,dx,dy,b,g): M=np.float32([[1,0,dx*K],[0,1,dy*K]]); return cv2.GaussianBlur(cv2.warpAffine(a.astype(np.float32),M,(a.shape[1],a.shape[0])),(0,0),b*K)*g
def vida(X,Y,cx,cy,r,aci):      # yivli pirinc vida: (yukseklik, maske)
    d=np.hypot(X-cx,Y-cy); h=np.sqrt(np.maximum(1-(d/r)**2,0))*r*.55; a=np.radians(aci); yv=np.abs((X-cx)*np.sin(a)-(Y-cy)*np.cos(a)); h=h-np.where(yv<r*.17,r*.42,0)*(d<r*.92); return h,aa(d-r)

