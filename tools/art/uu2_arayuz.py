# 2.0 pencere takimi: pencere = dev karo (fildisi yuz, altta bambu kenar), taci = dukkan tentesi. Cikti Resources/Art/ui_panel.png, ui_balon.png, karo.png, ui_tente.png
import numpy as np, cv2, os
from scipy.ndimage import gaussian_filter as gf
A=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','UcteUc/Assets/UcteUc/Resources/Art/'); r=np.random.RandomState(3); hx=lambda h:np.array([int(h[i:i+2],16) for i in (0,2,4)],np.float32)/255
def yuv(W,H,x0,y0,x1,y1,q):   # yuvarlak dikdortgen isaretli uzaklik (ic -)
    Y,X=np.mgrid[0:H,0:W].astype(np.float32); X+=.5; Y+=.5; cx,cy=(x0+x1)/2,(y0+y1)/2; dx=np.abs(X-cx)-(x1-x0)/2+q; dy=np.abs(Y-cy)-(y1-y0)/2+q; return np.hypot(np.maximum(dx,0),np.maximum(dy,0))+np.minimum(np.maximum(dx,dy),0)-q
def ort(im,c,a): a=np.clip(a,0,1)[...,None]; o=im[...,3:]; na=a+o*(1-a); im[...,:3]=np.where(na>1e-4,(c*a+im[...,:3]*o*(1-a))/np.maximum(na,1e-4),im[...,:3]); im[...,3:]=na
def yaz(ad,im,k): im=cv2.resize(np.dstack([im[...,:3]*im[...,3:],im[...,3:]]),None,fx=1/k,fy=1/k,interpolation=cv2.INTER_AREA); a=im[...,3:]; c=np.where(a>1e-3,im[...,:3]/np.maximum(a,1e-3),1); cv2.imwrite(A+ad+'.png',(np.clip(np.dstack([c[...,::-1],a]),0,1)*255+.5).astype(np.uint8),[cv2.IMWRITE_PNG_COMPRESSION,9])
def ahsap(W,H,c,sx=1/160.,sy=1/2.2): n=gf(r.normal(size=(H//2+1,W//2+1)),(1.6,60)); n=cv2.resize(n.astype(np.float32),(W,H)); n/=n.std(); m=gf(r.normal(size=(H,W)),(1.,26)); m/=m.std(); return hx(c)*(1+.055*n+.035*m)[...,None]
def panel(k=3,ad='ui_panel',sade=False,W0=448,H0=541,dudak=22,kose=50):
    W,H=W0*k,H0*k; im=np.zeros((H,W,4),np.float32); lip=dudak*k; q=kose*k
    d=yuv(W,H,2*k,2*k,W-2*k,H-2*k,q); ort(im,ahsap(W,H,'C98A45')*(1-.25*np.clip((np.mgrid[0:H,0:W][0]-(H-lip*1.3))/(lip*1.3),0,1))[...,None],.5-d); ort(im,hx('8A5426'),np.clip(1-np.abs(d+1.2*k)/(1.4*k),0,1)*.55)
    e=yuv(W,H,2*k,2*k,W-2*k,H-2*k-lip,q); ort(im,hx('7A4A20'),np.clip(1-np.abs(e-1.0*k)/(2.2*k),0,1)*.75)
    n=gf(r.normal(size=(H,W)),14*k); n/=n.std(); f=hx('FFF7E6')*(1+.006*n)[...,None]; ort(im,f,.5-(e+1.5*k)); 
    ort(im,hx('FFFFFF'),np.clip(1-np.abs(e+4.5*k)/(3.0*k),0,1)*.85*np.clip(1-(np.mgrid[0:H,0:W][0]/H)*1.6,0,1)); ort(im,hx('D9BE8E'),np.clip(1-np.abs(e+4.0*k)/(3.2*k),0,1)*.55*np.clip((np.mgrid[0:H,0:W][0]/H-.45)*1.9,0,1))
    if sade: return yaz(ad,im,k)
    ort(im,hx('E3CDA0'),np.clip(1.2-np.abs(e+17*k)/(1.1*k),0,1)*.85); ort(im,hx('FFFFFF'),np.clip(1.2-np.abs(e+19*k)/(1.0*k),0,1)*.7)   # oyuk cizgi
    Y,X=np.mgrid[0:H,0:W]; 
    for sx in (0,1):
        for sy in (0,1):
            cx=(35*k if sx==0 else W-35*k); cy=(35*k if sy==0 else H-lip-35*k); R=np.hypot(X-cx,Y-cy)/k; ort(im,hx('9A6A1E'),6.2-R); ort(im,hx('F2C45A'),5.2-R); ort(im,hx('FFF0B8'),np.clip(2.2-np.hypot(X-cx+1.6*k,Y-cy+1.8*k)/k,0,1)*.9); ort(im,hx('9A6A1E'),np.clip(1-np.abs((X-cx)*.7+(Y-cy)*.7)/k/.8,0,1)*np.clip(3.6-R,0,1)*.7)
    yaz(ad,im,k)
def tente(k=3,W0=1000,H0=176,n=11):
    W,H=W0*k,H0*k; im=np.zeros((H,W,4),np.float32); Y,X=np.mgrid[0:H,0:W].astype(np.float32); X=(X+.5)/k; Y=(Y+.5)/k; ust,ara,alt=14.,118.,150.; t=np.clip((Y-ust)/(ara-ust),0,1); dar=34*(1-t)**1.2; u=(X-dar)/(W0-2*dar); g=W0/n; i=np.floor(np.clip(u,0,.9999)*n); f=np.clip(u,0,.9999)*n-i
    ren=np.where((i%2==0)[...,None],hx('D8402F'),hx('FFF3DC')); kub=1-.16*(2*np.abs(f-.5))**2.2; ay=.80+.30*np.sin(np.pi*np.clip(t*.82+.10,0,1)); nz=gf(r.normal(size=(H,W)),(1.2*k,1.2*k)); nz/=nz.std(); govde=ren*(kub*ay*(1+.018*nz))[...,None]
    kose=np.minimum(X-dar,W0-dar-X); a=np.clip(kose+.5,0,1)*np.clip(Y-ust+.5,0,1)*np.clip(ara-Y+.5,0,1); ort(im,govde,a)
    # etek: yarim daire dilimler
    xx=X/W0*n; j=np.floor(xx); ff=(xx-j-.5)*2; yy=(Y-ara-10)/(g/2*.62); d=np.where(Y<ara+10,1.,1-np.hypot(ff,yy)); ea=np.clip(d*g*.31+.5,0,1)*np.clip(Y-ara+.5,0,1)*(np.abs(X-W0/2)<W0/2); er=np.where((j%2==0)[...,None],hx('C8382A'),hx('F7E8CC')); go=.80+.24*np.clip((Y-ara)/26,0,1)
    gol=np.zeros((H,W),np.float32); gol[:]=ea; gol=gf(np.roll(gol,int(7*k),0),4*k); ort(im,hx('3A1E0A'),gol*.38*(Y>ara)); ort(im,er*go[...,None],ea)
    ort(im,hx('8A5A14'),np.clip(5.6-np.abs(Y-ara),0,1)*np.clip(np.minimum(X-1,W0-1-X)+.5,0,1)); ort(im,hx('F2C14E')*(1.12-.10*np.abs(Y-ara+1.5))[...,None],np.clip(4.4-np.abs(Y-ara),0,1)*np.clip(np.minimum(X-2,W0-2-X)+.5,0,1))
    # nazar madalyonu
    cx,cy=W0/2,ust+50; R=np.hypot(X-cx,Y-cy); ort(im,hx('3A1E0A'),np.clip(1-np.abs(np.hypot(X-cx,Y-cy-4)-40)/9,0,1)*.0+np.clip(44-np.hypot(X-cx,Y-cy-5),0,1)*.28)
    for q,c in ((40,'8A5A14'),(38.4,'F2C14E'),(33,'1C49B4'),(23.5,'F6FAFF'),(16,'5CC4EE'),(8.5,'14203F')): ort(im,hx(c),q-R+.5)
    ort(im,hx('FFFFFF'),np.clip(1-np.hypot((X-cx+13)/11,(Y-cy+17)/6),0,1)*.8); yaz('ui_tente',im,k)
panel(); panel(ad='ui_balon',sade=True); panel(ad='karo',sade=True,W0=256,H0=280,dudak=26,kose=34); tente()
