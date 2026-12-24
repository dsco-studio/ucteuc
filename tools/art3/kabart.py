# Esya ve guclendirici resimlerinden (Resources/Art/es_*, ob_*, ic_undo..) kabartma dokusu: RG = egim (x,y), B = yukseklik, A = yayik saydamlik (temas golgesi).
# Cikti Resources/Kabart/<ad>.png 128x128. Kullanim: python3 kabart.py [ad ...]
import cv2, numpy as np, os, sys, glob
from scipy.ndimage import distance_transform_edt as edt, gaussian_filter as gf
K=os.path.dirname(os.path.abspath(__file__)); A=os.path.join(K,'..','..','UcteUc/Assets/UcteUc/Resources/'); C=A+'Kabart/'; N=128
def kab(yol):
    im=cv2.imread(yol,-1); 
    if im.shape[0]!=256: im=cv2.resize(im,(256,256),interpolation=cv2.INTER_AREA)
    a=im[...,3]/255.; g=im[...,:3].astype(np.float32).mean(-1)/255.; g=np.where(a>.02,g,g[a>.5].mean() if (a>.5).any() else .5)
    m=a>.5; R=30.; d=np.minimum(edt(m),R)/R; h=np.sqrt(np.maximum(0,1-(1-d)**2)); h=gf(h,2.2)*m; hp=gf(g,1.6)-gf(g,14); h=gf(h*(1+.55*hp),1.0)
    # egim: yukseklik .115 birim (esya karesi 1 birim) sayilir; 256 piksel = 1 birim
    gy,gx=np.gradient(gf(h*.115,1.6)); nx=-gx*256*1.5; ny=gy*256*1.5; s=np.sqrt(nx*nx+ny*ny+1); nx/=s; ny/=s
    A2=gf(np.pad(a,24),9.)[24:-24,24:-24]
    o=np.dstack([np.clip(h/1.3,0,1),ny*.5+.5,nx*.5+.5,np.clip(A2*1.05,0,1)]) # BGRA
    o=np.dstack([cv2.resize(o[...,i].astype(np.float32),(N,N),interpolation=cv2.INTER_AREA) for i in range(4)]); return (np.clip(o,0,1)*255+.5).astype(np.uint8)
ad=sys.argv[1:] or [os.path.basename(f)[:-4] for f in sorted(glob.glob(A+'Art/es_*.png')+glob.glob(A+'Art/ob_*.png'))]+['ic_undo','ic_shuffle','ic_magnet','ic_side']
os.makedirs(C,exist_ok=True)
for q in ad: cv2.imwrite(C+q+'.png',kab(A+'Art/'+q+'.png'),[cv2.IMWRITE_PNG_COMPRESSION,9])
print(len(ad),'kabartma',sum(os.path.getsize(f) for f in glob.glob(C+'*.png'))//1024,'KB')
