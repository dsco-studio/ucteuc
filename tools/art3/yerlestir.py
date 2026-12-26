# Uretilen her seyi Unity projesine koyar: python3 yerlestir.py [model] [doku] [simge] [delik]
import os,sys,shutil,subprocess,cv2,glob
K=os.path.dirname(os.path.abspath(__file__)); A=K+'/../../MisafirGeliyor/Assets/Misafir/Resources/'; is_=sys.argv[1:] or ['model','doku','simge','delik']; from esya_tablo import T
OYUN=[t[0] for t in T]+['anne_terligi','supurge','valiz','kurabiye','altin','dolap','kapi_kasa','kapi','hol','paspas','supurgelik','sepet_hasir','kasa','koli','hali','zemin','duvar']+[os.path.basename(p)[:-6] for p in glob.glob(K+'/model/k_*.bytes')]
if 'model' in is_:
    for f in glob.glob(A+'Model/*.bytes'): os.path.basename(f)[:-6] in OYUN or os.remove(f)
    for a in OYUN: shutil.copy(f'{K}/model/{a}.bytes',A+'Model/')
    print(len(OYUN),'model',sum(os.path.getsize(f) for f in glob.glob(A+'Model/*.bytes'))//1024,'KB')
if 'doku' in is_:
    for d in ('gurultu','ortam','cerez','atlas','parke','hali','kagit'): shutil.copy(f'{K}/dok/{d}.png',A+'Doku/')
if 'simge' in is_:
    import ikon
    I=[([dict(m=ad,p=[0,0,0],ton=ton[0],rx=vit[0],r=vit[1],rz=vit[2])],'es_'+ad,168) for ad,ton,_,_,_,_,vit in T]
    I+=[([dict(m='anne_terligi',p=[0,0,0],ton='E8412F',rx=-25,r=25)],'ic_terlik',190),([dict(m='hali_uc',p=[0,0,0],rx=-14)],'ic_hali',190),([dict(m='supurge',p=[0,0,0],ton='E8503A',r=-150)],'ic_supurge',190),([dict(m='k_anne',p=[0,0,0],rx=-26)],'ic_anne',190),([dict(m='altin',p=[0,0,0],rx=30,r=-12)],'ic_altin',150)]
    for (n,ad,b),r in zip(I,ikon.cizim([(n,ad) for n,ad,_ in I],560,yari=1.72)): cv2.imwrite(f'{A}Art/{ad}.png',ikon.sigdir(r,b,.03))
    print(len(I),'simge')
if 'delik' in is_:
    for i,k in enumerate(sorted(glob.glob(K+'/model/k_*.bytes'))):
        ad=os.path.basename(k)[:-6]
        if ad.startswith('k_anne'): continue
        subprocess.run(['python3',K+'/delik.py',ad,f'/tmp/{ad}.png','300',['9CC9E0','F2C38C','B9DDB0','E3B7D8'][i%4]],check=True,cwd=K); a=cv2.imread(f'/tmp/{ad}.png'); import numpy as np; n=300; Y,X=np.mgrid[0:n,0:n]; al=np.clip(n/2-.5-np.hypot(X-n/2+.5,Y-n/2+.5),0,1); cv2.imwrite(f'{A}Art/delik_{ad[2:]}.png',np.dstack([a,(al*255).astype(np.uint8)]))
    print('delik tamam')
