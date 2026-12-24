# ortam (yansima) haritalari: enlem-boylam 512x256, sRGB, alfa = sqrt(parlaklik/4)
import numpy as np, cv2, sys
W,H=512,256; u=(np.arange(W)+.5)/W; v=(np.arange(H)+.5)/H; uu,vv=np.meshgrid(u,v); y=np.sin((.5-vv)*np.pi); az=(uu-.5)*2*np.pi
def yaz(ad,c):
    m=np.maximum(c.max(-1,keepdims=True),1e-4); al=np.clip(m/4,1/255,1); rgb=np.clip(c/(al*4),0,1); s=np.where(rgb<=.0031308,rgb*12.92,1.055*rgb**(1/2.4)-.055); cv2.imwrite(f'dok/{ad}.png',(np.concatenate([s[...,::-1],np.sqrt(al)],-1)*255+.5).astype(np.uint8)); cv2.imwrite(f'cik/_{ad}.jpg',(np.clip(c/2,0,1)[...,::-1]**(1/2.2)*255).astype(np.uint8))
def kutu(a0,a1,y0,y1,renk,yum=.05): d=np.angle(np.exp(1j*(az-(a0+a1)/2))); w=(a1-a0)/2; return (np.clip((w-np.abs(d))/yum+.5,0,1)*np.clip((y-y0)/yum+.5,0,1)*np.clip((y1-y)/yum+.5,0,1))[...,None]*np.array(renk)
def leke(a,yy,r,renk): d=np.angle(np.exp(1j*(az-a)))*np.sqrt(np.maximum(1-yy*yy,.1)); return np.exp(-((d/r)**2+((y-yy)/r)**2))[...,None]*np.array(renk)
def gra(ust,orta,alt): k=np.clip(y,0,1)[...,None]**.7; k2=np.clip(-y,0,1)[...,None]**.7; return np.array(orta)*(1-k)*(1-k2)+np.array(ust)*k+np.array(alt)*k2
# carsi: tepeden suzulen gun isigi (uzun tavan pencereleri), sicak duvarlar
c=gra([.95,.92,.86],[.62,.46,.30],[.26,.19,.14])
for a in (-2.6,-1.2,.2,1.6): c=c+kutu(a,a+.55,.55,.90,[2.6,2.5,2.3],.10)
c=c+leke(-.6,.72,.16,[3.4,3.2,2.8]); yaz('ort_uu',c)
# cayir: mavi gok, bulut, gunes, yesil yer
c=gra([.42,.68,1.05],[.95,1.02,1.05],[.20,.34,.10]); r=np.random.RandomState(3)
for i in range(26): a=r.uniform(-3.1,3.1); yy=r.uniform(.12,.55); c=c+leke(a,yy,r.uniform(.06,.16),[.42,.40,.36])
c=c+leke(-.7,.62,.10,[4,3.7,3.0])+leke(-.7,.62,.35,[.5,.45,.3]); yaz('ort_vz',c)
# lokum tezgahi: buyuk yumusak pencere solda, ilik lamba sagda, mermer yansimasi
c=gra([.70,.66,.66],[.60,.44,.36],[.52,.46,.44]); c=c+kutu(-2.4,-1.35,.05,.92,[3.4,3.4,3.5],.06); 
for x in (-2.05,-1.7): c*=1-.55*kutu(x-.02,x+.02,.05,.92,[1,1,1],.02)
c=c+kutu(1.2,1.9,.25,.8,[2.0,1.5,.9],.12)+leke(-.4,.80,.18,[2.6,2.5,2.3]); yaz('ort_lk',c)
