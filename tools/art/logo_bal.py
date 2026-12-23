"""Balli harf logosu (kodla cizilir, kredi harcamaz): python3 tools/art/logo_bal.py <kaynak_klasor> <cikti.png> [onizleme.jpg]
Kaynak klasordeki logo_tr.png'nin yesil yaprak seridi kullanilir (yazisi silinir, yenisi yazilir). Yazi tipi: Sniglet ExtraBold (OFL)."""
import sys,os,math
import numpy as np, cv2, cairocffi as cairo
from fontTools.ttLib import TTFont
from fontTools.pens.recordingPen import DecomposingRecordingPen
H=os.path.dirname(os.path.abspath(__file__)); K=2                      # K: calisma olcegi (1 birim = 1536'lik ozgun logonun 1 pikseli)
F=TTFont(H+'/font/Sniglet-ExtraBold.ttf'); GS=F.getGlyphSet(); CM=F.getBestCmap(); UPM=F['head'].unitsPerEm
def en(ch): return GS[CM[ord(ch)]].width/UPM
def yol(c,ch):
    p=DecomposingRecordingPen(GS); GS[CM[ord(ch)]].draw(p); son=(0,0)
    for op,a in p.value:
        if op=='moveTo': c.move_to(a[0][0],-a[0][1]); son=a[0]
        elif op=='lineTo': c.line_to(a[0][0],-a[0][1]); son=a[0]
        elif op=='curveTo': c.curve_to(a[0][0],-a[0][1],a[1][0],-a[1][1],a[2][0],-a[2][1]); son=a[2]
        elif op=='qCurveTo':
            N=[]                                                       # TrueType: ara uc noktalar iki kontrol noktasinin ortasi
            for i in range(len(a)-1): q=a[i]; N.append((q,a[-1] if i==len(a)-2 else ((q[0]+a[i+1][0])/2,(q[1]+a[i+1][1])/2)))
            for q,e in N: c.curve_to(son[0]+2/3*(q[0]-son[0]),-(son[1]+2/3*(q[1]-son[1])),e[0]+2/3*(q[0]-e[0]),-(e[1]+2/3*(q[1]-e[1])),e[0],-e[1]); son=e
        else: c.close_path()
def maske(W,Hh,ciz):
    s=cairo.ImageSurface(cairo.FORMAT_A8,W,Hh); c=cairo.Context(s); c.scale(K,K); c.set_source_rgba(1,1,1,1); ciz(c); s.flush()
    return np.frombuffer(bytes(s.get_data()),np.uint8).reshape(Hh,s.get_stride())[:,:W].astype(np.float32)/255
def uzaklik(m):                                                       # isaretli uzaklik (icerisi +), birim: ozgun piksel
    b=(m>0.5).astype(np.uint8); d=cv2.distanceTransform(b,cv2.DIST_L2,cv2.DIST_MASK_PRECISE)-cv2.distanceTransform(1-b,cv2.DIST_L2,cv2.DIST_MASK_PRECISE); return cv2.GaussianBlur(d,(0,0),1.2)/K
def al(d): return np.clip(d*K+0.5,0,1)
def yumusat(m,s): return al(uzaklik((cv2.GaussianBlur(m,(0,0),s*K)>0.5).astype(np.float32)))
def rampa(t,st):
    t=np.clip(t,0,1); xs=[a for a,_ in st]; return np.dstack([np.interp(t,xs,[c[i] for _,c in st]) for i in range(3)]).astype(np.float32)
def ust(A,rgb,a):                                                     # A: on carpimsiz RGBA float (0..255, alfa 0..1)
    a=a[...,None] if a.ndim==2 else a; ao=a+A[...,3:]*(1-a); A[...,:3]=np.where(ao>1e-4,(np.asarray(rgb,np.float32)*a+A[...,:3]*A[...,3:]*(1-a))/np.maximum(ao,1e-4),A[...,:3]); A[...,3:]=ao
def satir(harfler,x0,y0,punto,kavis,xc,ara,buyuk=1.0,oyna=()):
    """harflerin yerlesimi: [(ch,x,y,olcek,aci)] ; kavis: y += kavis*((x-xc)/500)^2, aci tegetten"""
    L=[]; x=x0
    for i,ch in enumerate(harfler):
        o=punto*(buyuk if i==0 else 1.0); dy,da=(oyna[i] if i<len(oyna) else (0,0)); w=en(ch)*o; cx=x+w/2; u=(cx-xc)/500
        L.append((ch,cx,y0+kavis*u*u+dy,o,math.degrees(math.atan(2*kavis*u/500))+da)); x+=w+ara
    return L,x-ara
def harf_ciz(L):
    def f(c):
        for ch,cx,y,o,aci in L:
            c.save(); c.translate(cx,y); c.rotate(math.radians(aci)); c.scale(o/UPM,o/UPM); c.translate(-GS[CM[ord(ch)]].width/2,0); yol(c,ch); c.fill(); c.restore()
    return f
def damla(c,x,y,b,r):                                                 # x: orta, y: harf icinde baslangic, b: boy, r: uc yaricapi
    c.move_to(x-r*2.3,y); c.curve_to(x-r*1.5,y+r*1.7,x-r*0.66,y+r*2.0,x-r*0.62,y+b*0.62); c.line_to(x-r*0.62,y+b-r); c.line_to(x+r*0.62,y+b-r); c.line_to(x+r*0.62,y+b*0.62); c.curve_to(x+r*0.66,y+r*2.0,x+r*1.5,y+r*1.7,x+r*2.3,y); c.close_path(); c.fill()
    c.arc(x,y+b-r,r,0,2*math.pi); c.fill()
def bal(A,m,dudak=15):
    """bal dolgusu: on yuz + alttaki koyu dudak + parlamalar. m: 0..1 maske (damlalar dahil)"""
    Hh,W=m.shape; T=int(dudak*K); on=np.roll(m,0); k=np.zeros((2*T+1,1),np.uint8); k[T:]=1           # tum govde = on yuzun asagi uzamasi
    govde=uzaklik(m); yuz=uzaklik(cv2.erode(m,np.vstack([np.ones((T+1,1),np.uint8),np.zeros((T,1),np.uint8)])[::-1]))  # yuz: alt kenari T kadar yukarida
    yuz=cv2.GaussianBlur(yuz,(0,0),2.0*K)
    ys=np.where(m.max(1)>0.5)[0]
    # yukseklik alani -> isik
    d=np.clip(yuz,0,None); R=34.0; h=np.sqrt(np.clip(1-(1-np.clip(d/R,0,1))**2,0,1)); h=cv2.GaussianBlur(h.astype(np.float32),(0,0),2.6*K)
    gx=cv2.Sobel(h,cv2.CV_32F,1,0,ksize=5)/128*K; gy=cv2.Sobel(h,cv2.CV_32F,0,1,ksize=5)/128*K; gu=22.0
    nx,ny=-gx*gu,-gy*gu; nz=np.ones_like(nx); L=np.sqrt(nx*nx+ny*ny+1); nx/=L; ny/=L; nz=1/L
    lx,ly,lz=-0.42,-0.66,0.62; dif=nx*lx+ny*ly+nz*lz
    # dikey renk: her harfin kendi boyuna gore
    n,lab,st,_=cv2.connectedComponentsWithStats((m>0.5).astype(np.uint8),connectivity=8); yy=np.zeros_like(m); G=np.arange(Hh,dtype=np.float32)[:,None]
    for i in range(1,n):
        x,y,w,hh=st[i,:4]; s=np.s_[y:y+hh,x:x+w]; q=lab[s]==i; v=np.broadcast_to((G[y:y+hh]-y)/max(1,hh),q.shape); yy[s]=np.where(q,v,yy[s])
    yy=cv2.GaussianBlur(cv2.dilate(yy,np.ones((5,5))),(0,0),K)
    renk=rampa(yy,[(0,(255,220,44)),(0.35,(255,208,22)),(0.7,(255,188,8)),(1,(253,166,4))])
    g=np.clip((dif-0.62)/0.42,-1,1)[...,None]                          # +: isik alan, -: golge
    renk=np.where(g>0,renk+(np.array([255,238,120],np.float32)-renk)*np.clip(g,0,1)*0.55,renk+(np.array([236,124,2],np.float32)-renk)*np.clip(-g,0,1)*0.86)
    ic=np.clip((9-d)/9,0,1)[...,None]; renk=renk+(np.array([247,150,6],np.float32)-renk)*ic*np.clip(0.75-g,0,1)*0.75       # kenara dogru koyulasan ince hat
    # dudak
    dud=rampa(np.clip((govde)/16,0,1),[(0,(222,98,0)),(0.35,(240,128,2)),(1,(252,160,10))])
    ust(A,dud,al(govde)); ust(A,renk,al(yuz))
    # dudagin altindaki ince isik cizgisi
    alt=np.clip(1-np.abs(govde-6.0)/2.2,0,1)*(yuz<-2)*np.clip((ny+0.2),0,1); 
    # parlak beyaz lekeler: kenardan 9-21 birim iceride, kenar normali sol-ust
    e=cv2.GaussianBlur(yuz.astype(np.float32),(0,0),3*K); ex=-cv2.Sobel(e,cv2.CV_32F,1,0,ksize=5); ey=-cv2.Sobel(e,cv2.CV_32F,0,1,ksize=5); el=np.sqrt(ex*ex+ey*ey)+1e-5; ex/=el; ey/=el
    def leke(ax,ay,esik,a,b,s,az,opak):
        ci=ex*ax+ey*ay; q=((ci>esik)&(yuz>a)&(yuz<b)).astype(np.float32); q=(cv2.GaussianBlur(q,(0,0),s*K)>0.5).astype(np.uint8)
        n,l,st,_=cv2.connectedComponentsWithStats(q); keep=np.zeros(n,bool); 
        for i in range(1,n): keep[i]=st[i,4]>az*K*K
        q=keep[l].astype(np.float32); ust(A,(255,253,240),al(uzaklik(q))*opak) if q.any() else None
    leke(-0.74,-0.67,0.90,9,24,3.2,90,0.95)
    leke(0.62,-0.78,0.86,7,11.5,1.3,60,0.75)
    leke(-0.99,0.10,0.95,8,14,1.8,60,0.35)
    return govde

def doldur(m):                                                        # dis kontur icindeki bosluklari kapat
    b=(m>0.5).astype(np.uint8); f=np.zeros((b.shape[0]+2,b.shape[1]+2),np.uint8); g=b.copy(); cv2.floodFill(g,f,(0,0),1); return np.maximum(m,(g==0).astype(np.float32))
def delik(m,buyut):                                                   # harflerin ic goz bosluklarini biraz buyut
    b=(m>0.5).astype(np.uint8); g=b.copy(); f=np.zeros((b.shape[0]+2,b.shape[1]+2),np.uint8); cv2.floodFill(g,f,(0,0),1); ic=(g==0).astype(np.float32)
    n,l,st,_=cv2.connectedComponentsWithStats(ic.astype(np.uint8)); ic=np.isin(l,[i for i in range(1,n) if st[i,4]<9000*K*K]).astype(np.float32) if n>1 else ic*0
    return m*(1-al(uzaklik(ic)+buyut)) if ic.any() else m
def yay(x,xc,y,k): u=(x-xc)/500; return y+k*u*u
def serit_ciz(A,xc,y,gen,yuk,k,yazi,punto,kaynak):
    """yaprak serit: ust kenari y, yari genisligi gen, boyu yuk, kavisi k"""
    Hh,W=A.shape[:2]; xl,xr=xc-gen,xc+gen; N=60
    def bant(c):
        X=[xl+(xr-xl)*i/N for i in range(N+1)]; c.move_to(xl+14,yay(xl+14,xc,y,k))
        for x in X[1:]: c.line_to(x,yay(x,xc,y,k))
        c.curve_to(xr+16,yay(xr,xc,y,k)+yuk*0.35,xr+30,yay(xr,xc,y,k)+yuk*0.75,xr+52,yay(xr,xc,y,k)+yuk+34)
        for x in X[::-1][1:]: c.line_to(x,yay(x,xc,y,k)+yuk)
        c.line_to(xl,yay(xl,xc,y,k)+yuk); c.curve_to(xl-24,yay(xl,xc,y,k)+yuk+16,xl-26,yay(xl,xc,y,k)+yuk+20,xl-30,yay(xl,xc,y,k)+yuk+22); c.curve_to(xl-30,yay(xl,xc,y,k)+yuk*0.75,xl-22,yay(xl,xc,y,k)+yuk*0.3,xl+14,yay(xl+14,xc,y,k)); c.close_path(); c.fill()
    def yaprak(c,x,yy,b,e,aci):
        c.save(); c.translate(x,yy); c.rotate(math.radians(aci)); c.move_to(0,0); c.curve_to(b*0.25,-e,b*0.7,-e*0.9,b,0); c.curve_to(b*0.7,e*0.8,b*0.25,e*0.9,0,0); c.close_path(); c.fill(); c.restore()
    YAP=[(xl+34,yay(xl,xc,y,k)+yuk*0.42,205,64,170),(xr+50,yay(xr,xc,y,k)+yuk*0.55,165,58,-44),(xr+54,yay(xr,xc,y,k)+yuk*0.62,175,56,26)]
    def yap_mask(q): return yumusat(maske(W,Hh,lambda c:yaprak(c,*q)),1.5)
    mb=yumusat(maske(W,Hh,bant),4); my=[yap_mask(q) for q in YAP]
    KY=(8,50,7); gy=np.arange(Hh,dtype=np.float32)[:,None]/K; gx=np.arange(W,dtype=np.float32)[None]/K
    for q,m in zip(YAP,my):
        x,yy,b,e,a=q; r=math.radians(a); u=((gx-x)*math.cos(r)+(gy-yy)*math.sin(r))/b; v=(-(gx-x)*math.sin(r)+(gy-yy)*math.cos(r))/e
        if abs(a)>90: v=-v
        d=uzaklik(m); ust(A,KY,al(d+7)); renk=rampa(np.clip(0.5+0.62*v,0,1),[(0,(126,198,44)),(0.48,(76,160,28)),(0.52,(48,128,18)),(1,(26,96,12))]); ust(A,renk,al(d))
        ust(A,(20,86,12),np.clip(1-np.abs(v*e)/2.0,0,1)*(u>0.05)*(u<0.9)*al(d-4)*0.8)
        for s0 in (0.3,0.5,0.68):
            for yn in (-1,1): ust(A,(24,92,14),np.clip(1-np.abs((u-s0)*b-yn*v*e*0.75)/1.5,0,1)*((yn*v)>0.02)*((yn*v)<0.55)*al(d-6)*0.35)
    d=uzaklik(mb); ust(A,KY,al(d+8)); t=(gy-(y+k*((gx-xc)/500)**2))/yuk                                      # 0 ust, 1 alt
    renk=rampa(np.clip(t,0,1.1)/1.1,[(0,(104,182,30)),(0.35,(74,158,24)),(0.75,(48,132,18)),(1,(34,108,12))]); uc=np.clip((np.abs(gx-xc)-gen*0.72)/(gen*0.28),0,1)[...,None]; renk=renk*(1-0.16*uc)
    ust(A,renk,al(d)); ust(A,(18,84,12),al(d)*np.clip((t*yuk-(yuk-9))/2,0,1)*(np.abs(gx-xc)<gen+60))
    ust(A,(158,216,66),np.clip(1-np.abs(t*yuk-6.5)/2.2,0,1)*al(d-3)*0.85)
    for i,s0 in enumerate(np.linspace(-0.86,0.86,7)): ust(A,(132,200,52),np.clip(1-np.abs((gx-xc)-s0*gen-(t-0.5)*70*(1 if s0<0 else -1))/2.0,0,1)*al(d-9)*(t>0.08)*(t<0.9)*0.28)
    # yazi
    L,s1=satir(yazi,0,0,punto,k,xc,5); kay=xc-s1/2+(-6); L,_=satir(yazi,kay,y+yuk*0.5+punto*0.262,punto,k,xc,5); my=yumusat(maske(W,Hh,harf_ciz(L)),1.6); dy=uzaklik(my)
    g=np.roll(dy,int(4*K),0); ust(A,(14,74,10),al(np.maximum(dy+5,g+5))*0.95); ust(A,rampa(np.clip((t-0.2)/0.6,0,1),[(0,(255,249,226)),(1,(250,232,184))]),al(dy))
    # papatya: ozgun logodan kesilir
    from PIL import Image
    P=np.array(Image.open(kaynak+'/logo_tr.png').convert('RGBA')).astype(np.float32); cx,cy,R=1280,680,82; P=P[cy-R:cy+R,cx-R:cx+R]; Y,X=np.mgrid[0:2*R,0:2*R]; r=np.hypot(X-R,Y-R)
    ak=((P[...,:3].min(-1)>150)|((P[...,0]>200)&(P[...,1]>110))|(r<30)).astype(np.uint8); n,l,st,_=cv2.connectedComponentsWithStats(ak); ak=(l==l[R,R]).astype(np.float32); ak=cv2.morphologyEx(ak,cv2.MORPH_CLOSE,np.ones((7,7)))
    o=1.12*K; bo=int(2*R*o); px=cv2.resize(P[...,:3],(bo,bo),interpolation=cv2.INTER_CUBIC); am=cv2.resize(ak,(bo,bo),interpolation=cv2.INTER_CUBIC); am=cv2.GaussianBlur(am,(0,0),1.2); am=np.clip((am-0.5)*3+0.35,0,1)
    M=np.zeros((Hh,W),np.float32); PX=np.zeros((Hh,W,3),np.float32); X0=int((xr+34)*K-bo/2); Y0=int((yay(xr,xc,y,k)+yuk*0.52)*K-bo/2); M[Y0:Y0+bo,X0:X0+bo]=am; PX[Y0:Y0+bo,X0:X0+bo]=px
    ust(A,(16,70,12),al(uzaklik(M)+6)); ust(A,PX,M)
def cikar(A,yol_,gen=900):
    from PIL import Image
    a=A[...,3]; ys,xs=np.where(a>0.06); A=A[ys.min():ys.max()+1,xs.min():xs.max()+1]; rgb=A[...,:3].clip(0,255); al_=A[...,3:]
    h=round(gen*A.shape[0]/A.shape[1]); q=cv2.resize(np.dstack([rgb*al_,al_*255]),(gen,h),interpolation=cv2.INTER_AREA); ya=q[...,3:]/255; c=np.where(ya>0.002,q[...,:3]/np.maximum(ya,0.002),0)
    # saydam kenar rengi: en yakin dolu piksel
    from scipy import ndimage as ndi
    bos=ya[...,0]<=0.002; idx=ndi.distance_transform_edt(bos,return_distances=False,return_indices=True); c=c[idx[0],idx[1]]; im=Image.fromarray(np.dstack([c.clip(0,255),q[...,3].clip(0,255)]).round().astype(np.uint8)); im.save(yol_); return im
def logo(satirlar,damlalar,serit,W=1560,Hh=1180,kaynak='',buyut=5):
    W*=K; Hh*=K; A=np.zeros((Hh,W,4),np.float32); xc=W/K/2; L=[]
    for t in satirlar:
        _,s1=satir(t['yazi'],0,t['y'],t['punto'],t['kavis'],xc,t['ara'],t.get('buyuk',1),t.get('oyna',())); l,_=satir(t['yazi'],xc-s1/2+t.get('kay',0),t['y'],t['punto'],t['kavis'],xc,t['ara'],t.get('buyuk',1),t.get('oyna',())); L+=l
    m=yumusat(delik(maske(W,Hh,harf_ciz(L)),buyut),5); D=[]
    for i,gx_,b,r in damlalar:
        t=(maske(W,Hh,harf_ciz([L[i]]))>0.5); xs=np.where(t.any(0))[0]; x=int(xs[0]+(xs[-1]-xs[0])*gx_); ys=np.where(t[:,x])[0]; D.append((x/K,ys[-1]/K-r*1.5,b+r*1.5,r))
    dm=maske(W,Hh,lambda c:[damla(c,*q) for q in D]) if D else m*0
    m=yumusat(np.maximum(m,dm),3.0); d=uzaklik(m); kahve=al(uzaklik(doldur(al(d+25)))); dk=uzaklik(kahve)
    B=np.zeros_like(A)
    if serit: serit_ciz(B,xc+serit.pop('kay',0),kaynak=kaynak,**serit)
    db=uzaklik((B[...,3]>0.5).astype(np.float32)) if serit is not None else dk-1e3
    dis=yumusat(np.maximum(al(dk+11),al(db+11)),3); ust(A,(196,170,120),al(uzaklik(dis)+1.6)*0.9); ust(A,(252,238,203),doldur(dis))
    A2=B; ust(A,A2[...,:3],A2[...,3]); ust(A,(65,21,4),kahve); bal(A,m)
    if D: ust(A,(255,252,232),maske(W,Hh,lambda c:[(c.save(),c.translate(x-r*0.32,y+b-r*1.35),c.rotate(0.35),c.scale(r*0.24,r*0.44),c.arc(0,0,1,0,2*math.pi),c.fill(),c.restore()) for x,y,b,r in D])*0.92)
    return A

if __name__=='__main__':
    S,CK=sys.argv[1],sys.argv[2]
    A=logo([dict(yazi='Winged',y=330,punto=300,kavis=30,ara=1,buyuk=1.10,oyna=[(8,-5),(-4,-2),(2,1),(-2,1),(2,3),(6,5)]),
            dict(yazi='Words',y=628,punto=345,kavis=26,ara=2,buyuk=1.08,oyna=[(4,-4),(0,-2),(0,0),(-4,2),(4,4)])],
           [(5,0.36,22,10),(6,0.30,64,16),(8,0.30,26,11),(10,0.24,50,14)],
           dict(kay=-14,y=640,gen=540,yuk=152,k=46,yazi='Bee Puzzle',punto=128),kaynak=S)
    im=cikar(A,CK); print(im.size)
    if len(sys.argv)>3:
        from PIL import Image
        bg=Image.new('RGBA',(im.width+60,im.height+60),(120,170,210,255)); bg.alpha_composite(im,(30,30)); bg.convert('RGB').save(sys.argv[3])
