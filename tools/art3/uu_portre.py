# Pencerelerdeki Hayri Usta portreleri: 3B torna modelden 6 ruh hali (Resources/Art/pamuk_*.png, 512x512, saydam zemin).
# Bakis gelistirme klasorunde calisir (sah.js, gl, dok, model/ac): cd <klasor>; python3 <depo>/tools/art3/uu_portre.py [ruh ...]
import os,sys,json,subprocess
import numpy as np, cv2
AC=os.path.abspath('model/ac'); BU=os.path.dirname(os.path.abspath(__file__)); U=os.path.join(BU,'..','..','UcteUc/Assets/UcteUc/')
AD=dict(sevin='cheer',gurur='proud',uyku='sleep',saskin='surprise',dusun='think',goz='wink'); SEC=[q for q in sys.argv[1:] if q in AD] or list(AD)
os.environ['ACILIS']=AC; av=sys.argv; sys.argv=['uu_ev.py','hicbiri']; sys.path.insert(0,BU); import uu_ev; sys.argv=av
for q in SEC: uu_ev.usta('portre_'+q,ruh=q)
def sahne(q,arka,cik,N=1024):
    s=1.9; return dict(w=N,h=N,egim=7,uzak=15,yari=.835*s,hedef=[0,1.145*s,0],gun=[-.46,.80,-.42],gunR=[1.24,1.07,.82],gok=[.42,.44,.52],yer=[.32,.24,.18],zaman=2.0,yol='/K'+AC,nesneler=[dict(m='portre_'+q,p=[0,0,0],r=0,s=s,u=dict(uKap=[0,0,0,0],uCerez=[.075,.31,.42,.0]))],
        dokular=[['tGur','dok/gurultu.png',1,1],['tOrtam','dok/ort_uu.png',1,2],['tCerez','dok/uu_cerez.png',1,1]],gOrta=[0,2,0],gBoy=3.4,cik=cik,arka=arka)
L=[sahne(q,c,f'cik/pr_{q}_{r}.png') for q in SEC for r,c in (('s',[0,0,0]),('b',[1,1,1]))]; json.dump(L,open('pr.json','w')); subprocess.run('nice node sah.js pr.json 2>&1 | grep -v "proxy\\|google\\|^Allowed\\|^If a host\\|^Use the"',shell=True)
for q in SEC:
    B,W=[cv2.imread(f'cik/pr_{q}_{r}.png')[...,:3].astype(np.float32)/255 for r in 'sb']; al=np.clip(1-(W-B).mean(-1),0,1); al=np.where(al>.985,1,np.where(al<.02,0,al)); on=np.clip(B/np.maximum(al,1e-3)[...,None],0,1)
    pm=np.dstack([on*al[...,None],al]); pm=cv2.resize(pm,(512,512),interpolation=cv2.INTER_AREA); a=pm[...,3:]; rgb=np.where(a>1e-3,pm[...,:3]/np.maximum(a,1e-3),0)
    # saydam yerlere komsu renk tasir (kenarda koyu cizgi olmasin)
    d=cv2.dilate((rgb*255).astype(np.uint8),np.ones((5,5))); rgb=np.where(a>.01,rgb*255,d); im=np.dstack([rgb,a[...,0]*255]).clip(0,255).round().astype(np.uint8); y=os.path.join(U,'Resources/Art',f'pamuk_{AD[q]}.png'); cv2.imwrite(y,im,[cv2.IMWRITE_PNG_COMPRESSION,9]); print(q,os.path.getsize(y)//1024,'KB')
