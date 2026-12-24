# Ahsap/krem arayuz parcalari (9 dilim). python3 vz_arayuz.py  -> Resources/Art/ui_levha, ui_durum, ui_panel, ui_kart, ui_serit, ui_ip
import numpy as np, cv2, os
from PIL import Image
K=os.path.dirname(os.path.abspath(__file__)); ART=K+'/../../Vizir/Assets/Vizir/Resources/Art/'; S=4
hx=lambda s: np.array([int(s[i:i+2],16) for i in (0,2,4)],float)/255
ss=lambda a,b,x: (lambda t: t*t*(3-2*t))(np.clip((x-a)/(b-a),0,1))
def izg(w,h): return np.meshgrid((np.arange(w*S)+.5)/S,(np.arange(h*S)+.5)/S)
def kut(X,Y,x0,y0,x1,y1,r): cx,cy=(x0+x1)/2,(y0+y1)/2; qx=np.abs(X-cx)-(x1-x0)/2+r; qy=np.abs(Y-cy)-(y1-y0)/2+r; return np.hypot(np.maximum(qx,0),np.maximum(qy,0))+np.minimum(np.maximum(qx,qy),0)-r
def damar(X,Y,yon=0,tohum=3,olc=1.0):   # yatay ahsap damari, 9 dilimde x'te uzar
    r=np.random.RandomState(tohum); a,b=(X,Y) if yon==0 else (Y,X); m=np.zeros_like(X)
    for k in range(7): f=(.055+.05*k)/olc; m+=np.sin(b*f*6.28+1.6*np.sin(a*.020*(1+k*.3)+r.uniform(0,6.28))+r.uniform(0,6.28))*(.55/(1+k*.45))
    n=cv2.GaussianBlur(r.rand(*X.shape).astype(np.float32),(0,0),sigmaX=(26 if yon==0 else 1.2)*S*.5,sigmaY=(1.2 if yon==0 else 26)*S*.5); n=(n-n.mean())/n.std(); return m*.055+n*.030
class T:
    def __init__(s,w,h): s.w,s.h=w,h; s.X,s.Y=izg(w,h); s.c=np.zeros((h*S,w*S,3)); s.a=np.zeros((h*S,w*S))
    def bas(s,d,renk,al=1.0):   # d<0 ic
        m=np.clip(.5-d*S,0,1)*al; renk=np.asarray(renk); na=m+s.a*(1-m); s.c=np.where(na[...,None]>1e-6,(renk*m[...,None]+s.c*(s.a*(1-m))[...,None])/np.maximum(na,1e-6)[...,None],s.c); s.a=na
    def yaz(s,ad):
        im=np.dstack([np.clip(s.c,0,1)*np.maximum(s.a,1e-4)[...,None],s.a]); im=cv2.resize(im,(s.w,s.h),interpolation=cv2.INTER_AREA); a=im[...,3:]; c=np.where(a>1e-3,im[...,:3]/np.maximum(a,1e-3),0); o=(np.dstack([np.clip(c,0,1),np.clip(a[...,0],0,1)])*255+.5).astype(np.uint8)
        from scipy.ndimage import distance_transform_edt as edt
        m=o[...,3]==0
        if m.any(): i=edt(m,return_distances=False,return_indices=True); o[...,:3]=o[i[0],i[1],:3]
        Image.fromarray(o).save(ART+ad+'.png')
def tahta(t,x0,y0,x1,y1,r,ton='E3AB68',koyu='8A5424',kalin=7,yon=0,tohum=3,cizgi='5A3216'):
    X,Y=t.X,t.Y; t.bas(kut(X,Y,x0,y0,x1,y1,r),hx(cizgi)); t.bas(kut(X,Y,x0+3.5,y0+3.5,x1-3.5,y1-3.5,r-3),hx(koyu)); d=kut(X,Y,x0+3.5,y0+3.5,x1-3.5,y1-3.5-kalin,r-3); g=damar(X,Y,yon,tohum); v=(Y-y0)/(y1-y0); c=hx(ton)*(1.10-.20*v+g)[...,None]; c=c+(.20*ss(6.5,.5,-d)*ss(.35,.0,v))[...,None]-(.10*ss(5,0,-d)*ss(.5,1,v))[...,None]; t.bas(d,c)
def civi(t,x,y,r=5.5): X,Y=t.X,t.Y; d=np.hypot(X-x,Y-y)-r; t.bas(np.hypot(X-x-.8,Y-y-1.6)-r-.6,hx('6A3E1C'),.55); c=hx('B9C0C8')*(1.12-.30*((X-x)*.35+(Y-y)*.6)/r)[...,None]; t.bas(d,c); t.bas(np.hypot(X-x+1.6,Y-y+1.8)-1.5,np.ones(3),.8)
def uret():
    t=T(260,120); tahta(t,2,2,258,118,26,'E6AF6C'); [civi(t,x,y) for x in (24,236) for y in (24,90)]; t.yaz('ui_levha')
    t=T(180,100); tahta(t,2,2,178,98,30,'D99C56',kalin=5); d=kut(t.X,t.Y,12,11,168,83,21); t.bas(d-1.2,hx('9A622C')); v=t.Y/100; t.bas(d,(hx('FFFAE9')*(1.0-.055*v+damar(t.X,t.Y,0,5)*.22)[...,None])); t.bas(np.abs(kut(t.X,t.Y,12,8.5,168,83,21)+1.5)-1.4,hx('D9BD8C'),.5); t.yaz('ui_durum')
    t=T(280,280); X,Y=t.X,t.Y; tahta(t,3,3,277,277,56,'E0A661',kalin=9,tohum=8); d=kut(X,Y,25,24,255,247,38); t.bas(d-2.2,hx('8A5424')); v=(Y-24)/223; c=hx('FFF8E3')*(1.0-.035*v+damar(X,Y,0,11)*.10)[...,None]; t.bas(d,c); t.bas(d,hx('B98A4C'),np.clip(ss(7,0,-d),0,1)*.42*(1-.75*v)); t.yaz('ui_panel')
    t=T(160,160); X,Y=t.X,t.Y; t.bas(kut(X,Y,2,2,158,158,36),hx('C98F4C')); t.bas(kut(X,Y,6,6,154,152,32),hx('F1D3A0')); d=kut(X,Y,9,9,151,149,29); t.bas(d,hx('FFFBEF')*(1.0-.05*(Y/160))[...,None]); t.yaz('ui_kart')
    t=T(420,150); X,Y=t.X,t.Y; tahta(t,14,12,406,134,30,'E6AF6C',kalin=11,tohum=5); [civi(t,x,y,6.5) for x in (40,380) for y in (38,100)]; t.yaz('ui_serit')
    t=T(24,64); X,Y=t.X,t.Y; b=np.sin((Y+X*1.6)*.62); t.bas(np.abs(X-12)-6,hx('7A4E22')); t.bas(np.abs(X-12)-4.4,hx('D8AA66')*(1+.18*b)[...,None]); t.yaz('ui_ip')
    A=Image.new('RGB',(900,460),(110,170,70)); 
    for n,x,y in (('ui_levha',10,10),('ui_durum',290,10),('ui_panel',10,150),('ui_kart',310,150),('ui_serit',480,10),('ui_ip',500,200)): i=Image.open(ART+n+'.png'); A.paste(i,(x,y),i)
    A.save('/home/claude/vz3d/cik/_ar.jpg',quality=92)
if __name__=='__main__': uret()
