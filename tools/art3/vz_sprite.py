# 3B Vizir'dan arayuz gorselleri (saydam zeminli): Resources/Art/ari_*.png . Siyah ve beyaz zeminde iki cizimden alfa cikarilir.
import json,math,os,subprocess,sys
import numpy as np
from PIL import Image
K=os.path.dirname(os.path.abspath(__file__)); RES=os.path.abspath(K+'/../../Vizir/Assets/Vizir/Resources'); TMP='/tmp/_vzspr'; os.makedirs(TMP,exist_ok=True)
L2=lambda s: np.where(s<=.04045,s/12.92,((s+.055)/1.055)**2.4); S2=lambda l: np.where(l<=.0031308,l*12.92,1.055*np.maximum(l,1e-9)**(1/2.4)-.055)
BOS=dict(uHava=[0,0,0,0],uFen0=[0]*4,uFen1=[0]*4,uFen2=[0]*4,uFen3=[0]*4)
def ari(m='ari',p=(0,0,0),s=1,r=0,rx=4,rz=0,**u):
    U=dict(uBas=[0,0,0,1],uKol=[.6,0,0,.1],uYuz=[0,0,0,0],uGov=[1,1,0,0],uKan=[.38,-.22,.15,0]); U.update({'u'+k[0].upper()+k[1:]:v for k,v in u.items()}); U['uKan'][3]=1; U.update(BOS); a=dict(p=list(p),r=r,rx=rx,rz=rz,s=s,yuz='iki',u=U)
    return [dict(m=m,g='ari',kose=1,**a),dict(m='kanatlar',g='kanat',kose=1,say=1,golgeli=1,**a)]
def nes(m,p,s=1,r=0,rx=0,rz=0,**k): return dict(m=m,p=list(p),s=s,r=r,rx=rx,rz=rz,yuz='iki',u=dict(BOS),**k)
def ciz(ad,N,yari=2.22,mer=(0,1.45,0),egim=6,boy=512,zaman=2.0,gen=1.0,cik=None):
    R=[]
    for ek,a in (('b',[0,0,0]),('w',[1,1,1])): R.append(dict(w=int(boy*2*gen),h=boy*2,egim=egim,uzak=26,yari=yari,derin=60,hedef=list(mer),gun=[-.50,.70,-.62],gunR=[1.24,1.10,.88],gok=[.48,.52,.56],yer=[.40,.38,.30],zaman=zaman,arka=a,yol='/K'+RES+'/Model',nesneler=N,dokular=[['tGur','/K'+RES+'/Doku/gurultu.png',1,1],['tOrtam','/K'+RES+'/Doku/ortam.png',1,2]],gOrta=list(mer),gBoy=4.5,cik=f'{TMP}/{ad}_{ek}.png'))
    json.dump(R,open(f'{TMP}/{ad}.json','w')); o=subprocess.run(['node',K+'/sah.js',f'{TMP}/{ad}.json'],capture_output=True,text=True).stdout; assert 'HATA' not in o,o
    b,w=[L2(np.asarray(Image.open(f'{TMP}/{ad}_{e}.png').convert('RGB')).astype(np.float64)/255) for e in 'bw']; al=np.clip(1-(w-b).mean(-1),0,1); c=np.where(al[...,None]>1e-3,b/np.maximum(al[...,None],1e-3),0); 
    # kucult (on carpilmis), sonra ayir
    H,W=al.shape; pm=np.dstack([np.clip(c,0,1)*al[...,None],al]).reshape(H//2,2,W//2,2,4).mean((1,3)); a2=pm[...,3:]; c2=S2(np.clip(np.where(a2>1e-3,pm[...,:3]/np.maximum(a2,1e-3),0),0,1)); im=(np.dstack([c2,a2[...,0]])*255+.5).clip(0,255).astype(np.uint8)
    from scipy.ndimage import distance_transform_edt as edt
    m=im[...,3]==0
    if m.any(): i=edt(m,return_distances=False,return_indices=True); im[...,:3]=im[i[0],i[1],:3]
    I=Image.fromarray(im); I.save(cik or f'{RES}/Art/{ad}.png'); return I
def uret():
    from vz_ari import ari as uy,kavanozcuk,tac2
    if not os.path.exists(TMP+'/k.ok'):
        import kit; kit_yaz=kit.yaz
    A=[]
    A.append(ciz('ari_selam',ari(kol=[.10,0,0,.1],bas=[.02,.10,.10,1],rz=-4,kan=[.45,-.18,.15,0])))
    A.append(ciz('ari_sevinc',ari(kol=[.02,1.35,.25,.1],yuz=[1,0,0,0],bas=[.06,0,-.08,1],rz=3,kan=[.55,-.10,.15,0])))
    A.append(ciz('ari_dusun',ari(kol=[1.0,1.15,0,.1],bas=[.16,-.22,-.20,1],kan=[.30,-.26,.15,0])))
    A.append(ciz('ari_uzgun',ari(kol=[1.15,-.05,0,.05],yuz=[0,0,1,0],bas=[-.16,.06,.10,.3],kan=[-.10,-.50,.10,0])))
    A.append(ciz('ari_uc',ari(kol=[.75,1.25,.3,.7],bas=[.05,.16,.10,1],r=-30,rz=-16,rx=10,kan=[.62,.0,.2,0])))
    A.append(ciz('ari_kralice',ari('ari_kralice_b',kol=[.10,0,0,.1],bas=[.02,.08,.06,1],kan=[.42,-.18,.15,0]),yari=2.30,mer=(0,1.62,0)))
    A.append(ciz('ari_kavanoz',ari('ari_kav',kol=[.10,0,0,.1],yuz=[1,0,0,0],bas=[.02,-.06,-.06,1],kan=[.42,-.18,.15,0])))
    c=Image.new('RGB',(512*4,1024),(255,247,226)); [c.paste(i,(k%4*512,k//4*512),i) for k,i in enumerate(A)]; c.resize((1400,700)).save('/home/claude/vz3d/cik/_spr.jpg',quality=90)
if __name__=='__main__': uret()
