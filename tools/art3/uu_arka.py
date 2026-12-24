# Ana sayfanin sakin arka plani: bulunulan dukkanin iki tezgahi, flu ve aydinlik (dukkan basina bir resim). Goz ustaya ve OYNA'ya gitsin diye
# zemin duz, uzaktaki tezgahlar gokyuzune karisir. Cikti: Resources/Ev/arka_<nn>.bytes (JPG, en/boy 0,76; telefon ortasini gosterir).
# Gelistirme klasorunde (sah.js, gl, dok, model/ac) calisir: python3 uu_arka.py [0,1,...]
import json,sys,subprocess,math,os
import numpy as np, cv2
from acilis_uu import n,T,hx,MD
U='/home/claude/ucteuc/UcteUc/Assets/UcteUc/Resources/Ev/'; ORAN=.76; H=1600; W=round(H*ORAN)
acik=lambda r,k,h=(1.0,.94,.84): [r[i]*(1-k)+h[i]*k for i in range(3)]
def sahne(d,cik,w=W,h=H,yari=3.7,Eg=20,Yan=2.45,hy=1.35,Si=5.6,o=1.16,zem='F6E2BC'):
    L=[n('duz',0,-.02,12,0,[80,1,80],u=dict(uTon=hx(zem)+[1],uCerez=[.075,.31,.42,0]))]; t=T[d]
    for k,yan in enumerate((Yan,Yan+3.4,Yan+6.8)):
        for sr in range(7):
            for sg in (-1,1):
                r=hx(t[0] if (sr+k)%2==0 else t[2]); p=(sg*yan,0,1.0+sr*Si+k*1.6); L.append(n('dukkan',*p,sg*12,o,u=dict(uTon=acik(r,.12)+[1],uCerez=[.075,.31,.42,.12])))
                for j in range(3):
                    a=sg*12; c,s=math.cos(math.radians(a)),math.sin(math.radians(a)); Q=(-.80+j*.80,.80,-.60); L.append(n(t[7+[1,0,3][j]],p[0]+c*Q[0]+s*Q[2],Q[1],p[2]-s*Q[0]+c*Q[2],a+j*23-20,.58,u=dict(uCerez=[.075,.31,.42,0])))
    return dict(w=w,h=h,egim=Eg,uzak=40,yari=yari,hedef=[0,hy,0],gun=[-.30,.90,-.32],gunR=[1.24,1.07,.82],gok=[.56,.57,.62],yer=[.50,.42,.34],zaman=2.0,yol=MD,nesneler=L,dokular=[['tGur','dok/gurultu.png',1,1],['tOrtam','dok/ort_uu.png',1,2],['tCerez','dok/uu_cerez.png',1,1]],gOrta=[0,0,6],gBoy=20,cik=cik)
def bitir(g,cik,boy=1000,ust=(178,226,240),orta=(255,242,214),G=(.97,.92,.72,.34,.08,.10),Y=(0,.10,.28,.46,.66,1),bul=(6,12,20)):
    a=cv2.imread(g)[...,:3].astype(np.float32)/255; h,w=a.shape[:2]; f0=h/2340; kat=[cv2.GaussianBlur(a,(0,0),q*f0) for q in bul]; y=np.arange(h)/h; d=np.interp(y,[0,.35,.70,1],[2,1.3,0,0]); r=np.zeros_like(a)
    for i in range(h): j=int(min(1,np.floor(d[i]))); f=d[i]-j; r[i]=kat[j][i]*(1-f)+kat[j+1][i]*f
    s=np.array(orta[::-1],np.float32)/255; u=np.array(ust[::-1],np.float32)/255; m=np.interp(y,[0,.36],[1,0])[:,None,None]; renk=u*m+s*(1-m); g_=np.interp(y,Y,G)[:,None,None]
    x=(np.arange(w)-w/2)/(h*.4615); gx=np.exp(-(x/.24)**2)[None,:,None]; g2=np.clip(g_+gx*.14*np.interp(y,[.15,.5,1],[0,1,.3])[:,None,None],0,1); L_=r.mean(-1,keepdims=True); r=np.clip(L_+(r-L_)*1.14,0,1); r=r*(1-g2)+renk*g2
    # ustanin arkasinda yumusak isik
    yy,xx=np.mgrid[0:h,0:w]; q=np.hypot((xx-w/2)/(.184*h),(yy-.565*h)/(.24*h)); k=(.50*np.exp(-q**2*1.6))[...,None]; r=r*(1-k)+np.array([232,250,255],np.float32)/255*k
    r=cv2.resize(r,(round(boy*w/h),boy),interpolation=cv2.INTER_AREA)*255; r+=np.random.default_rng(5).uniform(-1.1,1.1,r.shape); ok,b=cv2.imencode('.jpg',np.clip(r+.5,0,255).astype(np.uint8),[cv2.IMWRITE_JPEG_QUALITY,90]); open(cik,'wb').write(b.tobytes()); return len(b)
if __name__=='__main__':
    D=[int(x) for x in sys.argv[1].split(',')] if len(sys.argv)>1 else range(16); os.makedirs(U,exist_ok=True); json.dump([sahne(d,f'cik/arka_{d}.png') for d in D],open('arka.json','w')); subprocess.run('nice node sah.js arka.json 2>&1 | grep -v proxy | cut -c1-200',shell=True)
    print([bitir(f'cik/arka_{d}.png',U+f'arka_{d:02d}.bytes') for d in D])
