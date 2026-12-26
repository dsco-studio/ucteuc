# kapi deligi (balik gozu) resmi: python3 delik.py <kisi> <cikis.png> [boy] [duvar rengi]
import json,subprocess,cv2,numpy as np,sys,os
K=os.path.dirname(os.path.abspath(__file__)); kisi,cik=sys.argv[1:3]; n=int(sys.argv[3]) if len(sys.argv)>3 else 460; dv=sys.argv[4] if len(sys.argv)>4 else '9CC9E0'
D=[['tGur','dok/gurultu.png',0,1],['tOrtam','dok/ortam.png',1,2],['tCerez','dok/cerez.png',0,0],['tAtlas','dok/atlas.png',0,0]]
N=[dict(m=kisi,p=[0,0,0]),dict(m='duvar',p=[0,0,3.4],g='yuzey',u=dict(uYz=[.5,.5,0,0],uYo=[.1,.3,0,1]),doku=dict(tYuz=['dok/kagit.png',1,1]),ton=dv,yuksuz=1,golgesiz=1),dict(m='duz',p=[0,0,0],s=[4,1,4],ton='C9A27A',golgesiz=1,yuksuz=1)]
o=dict(cik='/tmp/kd.png',w=900,h=900,yol='model',dokular=D,egim=6,uzak=3.1,yari=1.75,hedef=[0,1.42,0],gun=[-.45,.75,-.95],gunR=[1.2,1.07,.90],gok=[.50,.52,.60],yer=[.36,.29,.25],gBoy=4,yukBoy=[-9,-9,18,18],nesneler=N)
json.dump(o,open('/tmp/kd.json','w')); subprocess.run(['node',K+'/sah.js','/tmp/kd.json'],cwd=K,check=True,stderr=subprocess.DEVNULL,stdout=subprocess.DEVNULL)
a=cv2.imread('/tmp/kd.png'); Y,X=np.mgrid[0:n,0:n].astype(np.float32); u=(X-n/2+.5)/(n/2); v=(Y-n/2+.5)/(n/2); r=np.sqrt(u*u+v*v); q=np.clip(r,0,1); k=(np.tan(q*1.02)/np.tan(1.02))/np.maximum(r,1e-4); mx=((u*k*.5+.5)*899).astype(np.float32); my=((v*k*.5+.5)*899).astype(np.float32)
b=cv2.remap(a,mx,my,cv2.INTER_LINEAR,borderMode=cv2.BORDER_REPLICATE).astype(np.float32); vg=np.clip(1-np.clip((r-.72)/.28,0,1)**1.6*.75,0,1); b=b*vg[...,None]; g=np.exp(-(((u+.42)/.26)**2+((v+.55)/.13)**2)); b=b+g[...,None]*70; cv2.imwrite(cik,np.clip(b,0,255).astype(np.uint8))
