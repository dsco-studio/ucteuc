# Oda ortami (yansima, enlem-boylam 512x256, alfa = sqrt(parlaklik/4)) ve pencere isigi (cerez)
import numpy as np, cv2, math
from scipy.ndimage import gaussian_filter as gf
W,H=512,256; u=(np.arange(W)+.5)/W; v=(np.arange(H)+.5)/H; uu,vv=np.meshgrid(u,v); y=np.sin((.5-vv)*np.pi); az=(uu-.5)*2*np.pi
def kutu(a0,a1,y0,y1,renk,yum=.05): d=np.angle(np.exp(1j*(az-(a0+a1)/2))); w=(a1-a0)/2; return (np.clip((w-np.abs(d))/yum+.5,0,1)*np.clip((y-y0)/yum+.5,0,1)*np.clip((y1-y)/yum+.5,0,1))[...,None]*np.array(renk)
def leke(a,yy,r,renk): d=np.angle(np.exp(1j*(az-a)))*np.sqrt(np.maximum(1-yy*yy,.1)); return np.exp(-((d/r)**2+((y-yy)/r)**2))[...,None]*np.array(renk)
def gra(ust,orta,alt): k=np.clip(y,0,1)[...,None]**.7; k2=np.clip(-y,0,1)[...,None]**.7; return np.array(orta)*(1-k)*(1-k2)+np.array(ust)*k+np.array(alt)*k2
c=gra([1.05,1.0,.94],[.78,.66,.56],[.40,.32,.27])
c=c+kutu(-2.5,-1.15,.18,.90,[3.3,3.25,3.1],.07)
for x in (-1.83,): c=c*(1-.6*kutu(x-.035,x+.035,.15,.95,[1,1,1],.03))
c=c*(1-.6*kutu(-2.5,-1.15,.52,.56,[1,1,1],.03)); c=c+leke(1.0,.62,.17,[2.8,2.1,1.2])+leke(.2,.92,.30,[1.2,1.15,1.05])
m=np.maximum(c.max(-1,keepdims=True),1e-4); al=np.clip(m/4,1/255,1); q=np.clip(c/(al*4),0,1); s=np.where(q<=.0031308,q*12.92,1.055*q**(1/2.4)-.055); cv2.imwrite('dok/ortam.png',(np.concatenate([s[...,::-1],np.sqrt(al)],-1)*255+.5).astype(np.uint8))
# cerez: iki kanatli pencere + saksi yapraklari golgesi (doseli degil; genis)
N=512; o=np.zeros((N,N),np.float32)
for i in range(2):
    for j in range(3): cv2.rectangle(o,(70+i*190,40+j*146),(70+i*190+168,40+j*146+126),1.,-1)
r=np.random.RandomState(4)
for k in range(26):
    a=r.uniform(-1.2,1.2)-math.pi/2; x=360+r.uniform(-60,60); yy=470; b=r.uniform(60,190); p=np.array([[x+math.cos(a)*b*t+math.sin(t*3)*8,yy+math.sin(a)*b*t] for t in np.linspace(0,1,12)],np.float32); L=[(p[i]+np.array([-(p[min(i+1,11)]-p[max(i-1,0)])[1],(p[min(i+1,11)]-p[max(i-1,0)])[0]])*.55*math.sin(math.pi*i/11)*(1 if s>0 else -1)) for s in (1,-1) for i in (range(12) if s>0 else range(11,-1,-1))]; cv2.fillPoly(o,[np.array(L,np.int32)],0.)
o=gf(o,5.); cv2.imwrite('dok/cerez.png',(np.clip(np.dstack([np.full((N,N),.72),np.full((N,N),.90),np.ones((N,N)),o]),0,1)*255).astype(np.uint8))
