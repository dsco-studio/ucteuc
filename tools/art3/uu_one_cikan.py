# Google Play one cikan gorsel zemini (2048x1000): acilis sahnesi, Hayri Usta sagda; solda logo yeri. cd /home/claude/uu3d; python3 one_cikan.py
import sys,json,subprocess; sys.path.insert(0,'/home/claude/ucteuc/tools/art3'); sys.argv=['x']; import uu_acilis as A
import numpy as np, cv2
W,H,Y,X=2048,1000,2.62,-2.35
L=[]
for ad,c in (('',None),('_s',[0,0,0]),('_b',[1,1,1])):
    q=A.sahne(W,H,f'cik/oc{ad}.png',yari=Y); q['hedef']=[X,1.62,0]; q['nesneler']=[z for z in q['nesneler'] if z['m']!='ip_fener']
    if c is not None: q['nesneler']=[z for z in q['nesneler'] if z['m'].startswith('usta') or z['m'] in ('karo',A.ES0) and not z.get('tabela')]; q['arka']=c
    L.append(q)
json.dump(L,open('oc.json','w')); subprocess.run('nice node sah.js oc.json 2>&1 | grep -v "proxy\\|google\\|llowed\\|Read tool"',shell=True)
T,B,Wh=[cv2.imread(f'cik/oc{a}.png')[...,:3].astype(np.float32)/255 for a in ('','_s','_b')]; al=np.clip(1-(Wh-B).mean(-1),0,1); al=np.where(al>.985,1,np.where(al<.02,0,al)); on=B/np.maximum(al,1e-3)[...,None]
w0=(cv2.dilate(al,np.ones((7,7)))<.02).astype(np.float32); bl=lambda q: cv2.GaussianBlur(T*w0[...,None],(0,0),q)/np.maximum(cv2.GaussianBlur(w0,(0,0),q),1e-4)[...,None]
az=T*w0[...,None]+bl(24)*(1-w0[...,None]); kat=[az]+[cv2.GaussianBlur(az,(0,0),q) for q in (1.4,3.0,6.0,10.0)]; y=np.arange(H)/H; d=np.interp(y,[0,.30,.70,.90,1],[4,3.2,1.8,.5,0]); a=np.zeros_like(az)
for r in range(H): k=int(min(3,np.floor(d[r]))); f=d[r]-k; a[r]=kat[k][r]*(1-f)+kat[k+1][r]*f
isi=np.array([220,243,255],np.float32)/255; g=np.interp(y,[0,.10,.36],[.36,.28,0])[:,None,None]; a=a*(1-g)+(1-(1-a)*(1-isi*.55))*g; o=a*(1-al[...,None])+on*al[...,None]; cv2.imwrite('cik/one_cikan_zemin.jpg',(np.clip(o,0,1)*255+.5).astype(np.uint8),[1,95]); print('tamam')
