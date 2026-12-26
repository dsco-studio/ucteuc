# Saydam ikon: python3 ikon.py <boy> <cikis klasoru> <ad[:ton[:rx[:ry[:rz]]]]=dosya> ...  (iki zeminle cizip alfayi cozer, kirpip ortalar)
import json,sys,subprocess,os,numpy as np,cv2
K=os.path.dirname(os.path.abspath(__file__))
DOKU_=[['tGur','dok/gurultu.png',0,1],['tOrtam','dok/ortam.png',1,2],['tCerez','dok/cerez.png',0,0],['tAtlas','dok/atlas.png',0,0]]
lin=lambda x:np.where(x<=.04045,x/12.92,((x+.055)/1.055)**2.4); srg=lambda x:np.where(x<=.0031308,x*12.92,1.055*np.maximum(x,1e-9)**(1/2.4)-.055)
def coz(b,w):
    b=lin(cv2.imread(b)[...,:3].astype(np.float32)/255); w=lin(cv2.imread(w)[...,:3].astype(np.float32)/255); a=np.clip(1-(w-b).mean(-1),0,1); c=np.clip(b/np.maximum(a,1e-3)[...,None],0,1); return np.dstack([srg(c),a])
def cizim(isler,boy=512,egim=38,yari=1.5,uzak=60,gunR=(1.22,1.09,.92),gok=(.50,.51,.58),yer=(.38,.31,.27),gun=(-.55,.80,-.60),hedef=(0,0,0),en=None):
    J=[]; 
    for i,(nes,_) in enumerate(isler):
        for z in (0,1): J.append(dict(cik=f'/tmp/_ik{i}_{z}.png',w=en or boy,h=boy,yol='model',dokular=DOKU_,egim=egim,uzak=uzak,yari=yari,hedef=list(hedef),gun=list(gun),gunR=list(gunR),gok=list(gok),yer=list(yer),gBoy=4,yukBoy=[-50,-50,1,1],arka=[z]*3,nesneler=[dict(n,yuksuz=1) for n in nes]))
    json.dump(J,open('/tmp/_ik.json','w')); subprocess.run(['node',K+'/sah.js','/tmp/_ik.json'],check=True,stdout=subprocess.DEVNULL,stderr=subprocess.DEVNULL); return [coz(f'/tmp/_ik{i}_0.png',f'/tmp/_ik{i}_1.png') for i in range(len(isler))]
def sigdir(q,n,pay=.05):
    a=q[...,3]>.02; ys,xs=np.where(a); y0,y1,x0,x1=ys.min(),ys.max()+1,xs.min(),xs.max()+1; p=q[y0:y1,x0:x1].astype(np.float32); p[...,:3]*=p[...,3:]; k=n*(1-2*pay)/max(p.shape[:2]); w,h=max(1,round(p.shape[1]*k)),max(1,round(p.shape[0]*k)); p=cv2.resize(p,(w,h),interpolation=cv2.INTER_AREA if k<1 else cv2.INTER_CUBIC); o=np.zeros((n,n,4),np.float32); y=(n-h)//2; x=(n-w)//2; o[y:y+h,x:x+w]=p; o[...,:3]/=np.maximum(o[...,3:],1e-3); return (np.clip(o,0,1)*255+.5).astype(np.uint8)
if __name__=='__main__':
    n=int(sys.argv[1]); cik=sys.argv[2]; os.makedirs(cik,exist_ok=True); I=[]
    for a in sys.argv[3:]:
        q,ad=a.split('='); q=q.split(':')+['']*5; I.append(([dict(m=q[0],p=[0,0,0],ton=q[1] or 'FFFFFF',rx=float(q[2] or 0),r=float(q[3] or 0),rz=float(q[4] or 0))],ad))
    for (_,ad),r in zip(I,cizim(I,n*2)): cv2.imwrite(f'{cik}/{ad}.png',sigdir(r,n))
