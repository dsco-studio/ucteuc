"""Kovan Koyu zemini: AI cayir gorselini dikeyde kusursuz tekrar eden dosyaya cevirir. python3 tools/art/koy_zemin.py <kaynak.png>  ->  Resources/Art/bg_koy.jpg"""
import sys,os,cv2,numpy as np
A=os.path.dirname(os.path.abspath(__file__))+'/../../Vizir/Assets/Vizir/Resources/Art/'
a=cv2.imread(sys.argv[1]).astype(np.float32); H,W=a.shape[:2]; B=150; P=H-B
# dikis: enerjisi en az olan yol (min hata kesimi) boyunca, dar yumusatmayla
f=np.abs(a[P:]-a[:B]).sum(2); e=f.T.copy()                       # her sutunda bir satir secilir
for x in range(1,W): p=np.pad(e[x-1],1,constant_values=1e9); e[x]+=np.minimum(np.minimum(p[:-2],p[1:-1]),p[2:])
yol=np.zeros(W,int); yol[-1]=int(e[-1].argmin())
for x in range(W-2,-1,-1): y=yol[x+1]; lo,hi=max(0,y-1),min(B,y+2); yol[x]=lo+int(e[x,lo:hi].argmin())
yy=np.arange(B)[:,None]; m=np.clip((yy-yol[None])/14+.5,0,1).astype(np.float32)[...,None]; r=a[:P].copy(); r[:B]=a[P:]*(1-m)+a[:B]*m
# oyun paletine yaklastir: biraz acik ve sicak, orta serit sakin (evler one ciksin)
h=cv2.cvtColor((np.clip(r,0,255)/255).astype(np.float32),cv2.COLOR_BGR2HLS); h[...,1]=np.clip(h[...,1]*1.10+.055,0,1); h[...,2]*=.94; r=cv2.cvtColor(h,cv2.COLOR_HLS2BGR)*255
xx=np.abs(np.linspace(-1,1,W)); k=np.clip(1-(xx-.30)/.45,0,1)[None,:,None]*.42; t=np.vstack([r,r,r]); s=cv2.GaussianBlur(t,(0,0),7)[P:2*P]; r=r*(1-k)+s*k
cv2.imwrite(A+'bg_koy.jpg',np.clip(r,0,255).astype(np.uint8),[1,90]); print(r.shape,os.path.getsize(A+'bg_koy.jpg')//1024,'KB')
