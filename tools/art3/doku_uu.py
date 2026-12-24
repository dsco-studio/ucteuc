# Ucte Uc 2.0 dokulari -> Resources/Doku (gurultu, ortam, cerez, lale, dam, parca). Kullanim: python3 doku_uu.py
import numpy as np, cv2, math, os, cairocffi as cairo
from scipy.ndimage import gaussian_filter as gf
K=os.path.dirname(os.path.abspath(__file__)); C=os.path.join(K,'..','..','UcteUc/Assets/UcteUc/Resources/Doku/'); r=np.random.RandomState(6)
hx=lambda h,a=1.:(int(h[0:2],16)/255,int(h[2:4],16)/255,int(h[4:6],16)/255,a)
# gurultu: doseli, 4 kanal (yumusak, orta, ince, tel)
def gurultu(N=512):
    def g(s,sx=None): x=gf(r.normal(size=(N,N)),(s,sx or s),mode='wrap'); x=(x-x.mean())/x.std(); return np.clip(.5+x*.20,0,1)
    a=.55*g(14)+.30*g(5)+.15*g(2); b=.5*g(6)+.35*g(2.2)+.15*g(1); c=.6*g(24)+.4*g(9); d=.6*g(1.2,18)+.4*g(.8,40); im=np.dstack([c,b,a,d]); im=(im-im.min((0,1)))/(im.max((0,1))-im.min((0,1))); cv2.imwrite(C+'gurultu.png',(im*255).astype(np.uint8))
gurultu()
# ortam: carsinin tepe pencereleri, sicak duvarlar (enlem-boylam 256x128, alfa = sqrt(parlaklik/4))
def ortam(W=256,H=128):
    u=(np.arange(W)+.5)/W; v=(np.arange(H)+.5)/H; uu,vv=np.meshgrid(u,v); y=np.sin((.5-vv)*np.pi); az=(uu-.5)*2*np.pi
    kutu=lambda a0,a1,y0,y1,q,yu=.10:(np.clip(((a1-a0)/2-np.abs(np.angle(np.exp(1j*(az-(a0+a1)/2)))))/yu+.5,0,1)*np.clip((y-y0)/yu+.5,0,1)*np.clip((y1-y)/yu+.5,0,1))[...,None]*np.array(q)
    k=np.clip(y,0,1)[...,None]**.7; k2=np.clip(-y,0,1)[...,None]**.7; c=np.array([.62,.46,.30])*(1-k)*(1-k2)+np.array([.95,.92,.86])*k+np.array([.26,.19,.14])*k2
    for a in (-2.6,-1.2,.2,1.6): c=c+kutu(a,a+.55,.55,.90,[2.6,2.5,2.3])
    d=np.angle(np.exp(1j*(az+.6)))*np.sqrt(np.maximum(1-.72*.72,.1)); c=c+np.exp(-((d/.16)**2+((y-.72)/.16)**2))[...,None]*np.array([3.4,3.2,2.8])
    m=np.maximum(c.max(-1,keepdims=True),1e-4); al=np.clip(m/4,1/255,1); q=np.clip(c/(al*4),0,1); s=np.where(q<=.0031308,q*12.92,1.055*q**(1/2.4)-.055); cv2.imwrite(C+'ortam.png',(np.concatenate([s[...,::-1],np.sqrt(al)],-1)*255+.5).astype(np.uint8))
ortam()
# mozaik fenerin yere dusurdugu renkli isik (doseli 512)
def cerez(N=512):
    Y,X=np.mgrid[0:N,0:N].astype(np.float32); o=np.zeros((N,N,4),np.float32); col=[hx(q)[:3] for q in ('2E9BE6','F5C542','E5383B','2FB58A','FFD9A0','C2185B')]
    for cx,cy,Rr,ro in ((130,150,120,.3),(390,360,135,1.1)):
        dx=(X-cx+N/2)%N-N/2; dy=(Y-cy+N/2)%N-N/2; rr=np.hypot(dx,dy)/Rr; a=(np.arctan2(dy,dx)+ro)%(2*np.pi)
        for k,(r0,r1,n) in enumerate(((.10,.34,6),(.40,.66,10),(.72,1.0,14))):
            t=a/(2*np.pi)*n; i=np.floor(t).astype(int); f=np.abs(t-i-.5)*2; m=np.clip((.80-f)/.16,0,1)*np.clip((rr-r0)/.05,0,1)*np.clip((r1-rr)/.05,0,1)*(1-.45*rr); q=np.array(col,np.float32)[(i*2+k)%len(col)]; o[...,:3]=np.maximum(o[...,:3],q*m[...,None]); o[...,3]=np.maximum(o[...,3],m)
    o=np.dstack([gf(o[...,i],3.2,mode='wrap') for i in range(4)]); q=o[...,:3]/np.maximum(o[...,3:],1e-3); cv2.imwrite(C+'cerez.png',(np.clip(np.dstack([q[...,::-1],o[...,3]]),0,1)*255).astype(np.uint8))
cerez()
def yuzey(w,h): s=cairo.ImageSurface(cairo.FORMAT_ARGB32,w,h); return s,cairo.Context(s)
def al(s,w,h): return np.frombuffer(s.get_data(),np.uint8).reshape(h,w,4).copy()
def lale(c,x,y,o,a=0,ren=(1,1,1,1)):
    c.save(); c.translate(x,y); c.rotate(a); c.scale(o,o); c.set_source_rgba(*ren); c.move_to(0,14); c.curve_to(-12,10,-11,-6,-12,-16); c.curve_to(-8,-12,-5,-10,-3,-7); c.line_to(0,-20); c.line_to(3,-7); c.curve_to(5,-10,8,-12,12,-16); c.curve_to(11,-6,12,10,0,14); c.fill(); c.restore()
# ortu kenar motifi: sol yari lale (ucu iceri bakar), sag yari kose gulu
s,c=yuzey(256,128); lale(c,64,68,2.55); c.save(); c.translate(64,68); c.set_source_rgba(1,1,1,1)
for sx in (1,-1): c.save(); c.scale(sx,1); c.move_to(4,40); c.curve_to(30,44,44,30,46,8); c.curve_to(34,20,18,28,4,34); c.close_path(); c.fill(); c.restore()
c.restore(); c.save(); c.translate(192,64); c.set_source_rgba(1,1,1,1)
for i in range(8): c.save(); c.rotate(i*math.pi/4); c.move_to(0,-10); c.curve_to(-15,-20,-13,-40,0,-46); c.curve_to(13,-40,15,-20,0,-10); c.fill(); c.restore()
c.arc(0,0,9,0,7); c.fill(); c.restore(); cv2.imwrite(C+'lale.png',al(s,256,128)[...,3])
# damask: doseli kafes desen (kumasin kendi renginde)
def dam(N=512):
    s,c=yuzey(N,N); c.set_source_rgb(0,0,0); c.paint(); c.set_line_width(5); W=(1,1,1,1)
    def mad(x,y):
        c.save(); c.translate(x,y)
        for k,lw in ((1.0,6),(.86,2.5)):
            c.new_path(); c.move_to(0,-196*k); c.curve_to(36*k,-128*k,128*k,-96*k,128*k,0); c.curve_to(128*k,96*k,36*k,128*k,0,196*k); c.curve_to(-36*k,128*k,-128*k,96*k,-128*k,0); c.curve_to(-128*k,-96*k,-36*k,-128*k,0,-196*k); c.close_path(); c.set_line_width(lw); c.set_source_rgba(*W); c.stroke()
        lale(c,0,18,3.4)
        for q in (-1,1): lale(c,q*62,52,1.9,q*.62); lale(c,q*50,-62,1.5,q*.9)
        c.restore()
    for x in (0,N/2,N):
        for y in (0,N/2,N):
            if ((x+y)/(N/2))%2==0: mad(x,y)
    a=al(s,N,N)[...,2].astype(np.float32)/255; a=gf(a,1.2,mode='wrap'); cv2.imwrite(C+'dam.png',(a*255).astype(np.uint8)); 
dam()
# parcacik atlasi 4x4 (512)
def parca(G=128):
    N=G*4; o=np.zeros((N,N,4),np.float32); Y,X=np.mgrid[0:G,0:G]/(G-1)*2-1.; R=np.hypot(X,Y)
    def koy(i,rgb,a): y,x=(i//4)*G,(i%4)*G; o[y:y+G,x:x+G,:3]=np.broadcast_to(np.asarray(rgb,np.float32),(G,G,3)); o[y:y+G,x:x+G,3]=np.clip(a,0,1)
    def ciz(i,f):
        s,c=yuzey(G,G); c.translate(G/2,G/2); f(c); q=al(s,G,G).astype(np.float32)/255; y,x=(i//4)*G,(i%4)*G; a=q[...,3:]; o[y:y+G,x:x+G,:3]=np.where(a>1e-3,q[...,2::-1]/np.maximum(a,1e-3),1); o[y:y+G,x:x+G,3]=a[...,0]
    B=(1,1,1); koy(0,B,np.clip((.86-R)/.10,0,1)); koy(1,B,np.exp(-((R-.74)/.10)**2)); q=gf(r.normal(size=(G,G)),7); q=(q-q.min())/(q.max()-q.min()); koy(2,B,np.clip(1-R,0,1)**1.1*(.45+.8*q))
    koy(3,B,np.clip(np.exp(-np.abs(X*Y)*90)*np.clip(1-R,0,1)**.8*1.3,0,1)); koy(4,B,(np.maximum(np.abs(X)/.62,np.abs(Y)/.40)<1).astype(float))
    def yil(c):
        c.new_path()
        for i in range(10): a=i*math.pi/5-math.pi/2; q=52 if i%2==0 else 24; c.line_to(q*math.cos(a),q*math.sin(a))
        c.close_path(); c.set_line_join(cairo.LINE_JOIN_ROUND); c.set_line_width(12); c.set_source_rgba(*hx('F2A51E')); c.stroke_preserve(); c.set_source_rgba(*hx('FFD75A')); c.fill()
    ciz(5,yil)
    def akce(c): c.arc(0,0,54,0,7); c.set_source_rgba(*hx('C98A1E')); c.fill(); c.arc(0,-3,50,0,7); c.set_source_rgba(*hx('FFCF4A')); c.fill(); c.arc(0,-3,38,0,7); c.set_line_width(5); c.set_source_rgba(*hx('E0A02A')); c.stroke(); lale(c,0,0,1.5,0,hx('E0A02A'))
    ciz(6,akce)
    def tuy(c):
        c.rotate(.5); c.move_to(0,54); c.curve_to(-26,30,-24,-24,0,-54); c.curve_to(24,-24,26,30,0,54); c.set_source_rgba(*hx('EEF3F8')); c.fill(); c.set_line_width(3); c.set_source_rgba(*hx('A9B8C8')); c.move_to(0,58); c.line_to(0,-40); c.stroke()
        for i in range(-3,5): c.move_to(0,i*10+6); c.line_to(-15,i*10-4); c.move_to(0,i*10+6); c.line_to(15,i*10-4); 
        c.set_line_width(1.6); c.stroke()
    ciz(7,tuy)
    def kalp(c): c.move_to(0,46); c.curve_to(-70,-2,-46,-58,0,-24); c.curve_to(46,-58,70,-2,0,46); c.set_source_rgba(1,1,1,1); c.fill()
    ciz(8,kalp)
    def talas(c): c.set_line_width(20); c.set_line_cap(cairo.LINE_CAP_ROUND); c.set_source_rgba(1,1,1,1); c.arc(0,10,34,3.3,6.1); c.stroke()
    ciz(9,talas)
    def yap(c): c.move_to(0,50); c.curve_to(-40,14,-22,-40,14,-52); c.curve_to(30,-10,26,26,0,50); c.set_source_rgba(1,1,1,1); c.fill()
    ciz(10,yap); koy(11,B,np.clip(1-np.abs(X)/.10,0,1)*np.clip(1-np.abs(Y),0,1)); koy(12,B,np.clip(1-R,0,1)**2.2)
    def nota(c): c.set_source_rgba(1,1,1,1); c.save(); c.translate(-14,34); c.rotate(-.4); c.scale(1.35,1); c.arc(0,0,15,0,7); c.fill(); c.restore(); c.rectangle(2,-46,8,80); c.fill(); c.move_to(10,-46); c.curve_to(34,-34,42,-18,34,6); c.curve_to(30,-12,22,-18,10,-22); c.fill()
    ciz(13,nota); koy(14,B,np.clip(1-np.abs(X)-np.abs(Y),0,1)**.6); 
    def simit(c): c.set_line_width(26); c.arc(0,0,34,0,7); c.set_source_rgba(*hx('B9702A')); c.stroke(); c.set_line_width(16); c.arc(0,-2,34,0,7); c.set_source_rgba(*hx('D89242')); c.stroke()
    ciz(15,simit); cv2.imwrite(C+'parca.png',(np.clip(o[...,[2,1,0,3]],0,1)*255).astype(np.uint8))
parca()
for f in sorted(os.listdir(C)): 
    if f.endswith('.png'): print(f,cv2.imread(C+f,-1).shape,os.path.getsize(C+f)//1024,'KB')
