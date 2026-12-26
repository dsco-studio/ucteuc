# Oyun ekrani denemesi: oda + fizik yigini. Cikti: kare/oda.png, /tmp/oda.json, kare/oda_yer.json (HUD icin)
import sys,json,math,subprocess,os,numpy as np
from yigin import *
W,H=int(os.environ.get('EN','1080')),0; H=round(W*2340/1080); EG=52.; SE,CE=math.sin(math.radians(EG)),math.cos(math.radians(EG)); UZ=90.; YARI=10.*H/W/2
tohum=int(sys.argv[1]) if len(sys.argv)>1 else 1; ZD=6.18   # duvar z
R=dict(kir='E8503A',mav='3C7DD9',yes='2F9E8F',har='F6B432',mor='8E5BB5',pem='F2709C',lac='2B3A67',tur='F28C38')
# ad: (durus listesi (rx,ry,olasilik), tonlar)
D={'yastik1':([(0,0,1)],[R['kir'],R['yes'],R['mav']]),'yastik2':([(0,0,1)],[R['har'],R['yes'],R['pem']]),'yastik3':([(0,0,1)],[R['har'],R['pem'],R['mav']]),'terlik':([(0,0,.8),(0,180,.2)],[R['pem'],R['mav']]),'kumanda':([(0,0,1)],['FFFFFF']),'kitap1':([(0,0,.85),(0,180,.15)],[R['kir']]),'kitap2':([(0,0,1)],[R['lac'],R['mor']]),'kitap3':([(0,0,1)],[R['yes'],R['mav']]),'yumak':([(0,0,1)],[R['mor'],R['yes'],R['pem'],R['har']]),'corap':([(0,0,.6),(0,180,.4)],[R['kir'],R['mav'],R['yes']]),'araba':([(0,0,.8),(0,90,.1),(0,-90,.1)],[R['har'],R['kir'],R['mav']]),'ayicik':([(75,0,.8),(0,0,.2)],['D99A5B','F0C48A']),'top':([(25,20,1)],[R['kir'],R['mav']]),'saat':([(80,0,.8),(0,0,.2)],[R['yes'],R['kir']]),'cerceve':([(0,0,1)],['B9703A']),'saksi':([(0,0,.9),(80,0,.1)],[R['tur']]),'fincan':([(0,0,1)],[R['mav'],R['kir']]),'semsiye':([(0,0,1)],[R['kir'],R['mor']])}
r=np.random.RandomState(tohum); L=[]
SEC=(sys.argv[2].split(',') if len(sys.argv)>2 else ['yastik1','yastik2','terlik','kumanda','kitap1','kitap2','yumak','corap','araba','ayicik','top','saat','fincan','semsiye']); say=int(sys.argv[3]) if len(sys.argv)>3 else 6
for a in SEC: L+=[a]*say
r.shuffle(L); s,v=yig(L,alan=(-4.55,4.55,-5.0,4.0),tohum=tohum,durus={k:q[0] for k,q in D.items()},ort=.8); N=[]
# dinamik karartma icin gomuluk: ustunde kac esya var (duseyde ortusme)
P=np.array([t for t,_ in s])
for a,(t,Rm) in zip(L,s):
    ton=D[a][1][r.randint(len(D[a][1]))]; ust=sum(1 for q in P if q[1]>t[1]+.25 and math.hypot(q[0]-t[0],q[2]-t[2])<.75); N.append(dict(m=a,mt=mat16(t,Rm),ton=ton,ek=[min(.34,.17*ust),0,0,0]))
oda=[dict(m='zemin',p=[0,0,0],g='yuzey',u=dict(uYz=[.165,.165,.02,0],uYo=[.55,.0,1,0]),doku=dict(tYuz=['dok/parke.png',0,1]),ton='FFFFFF',yuksuz=1,golgesiz=1),
 dict(m='duvar',p=[0,0,ZD],g='yuzey',u=dict(uYz=[.52,.52,0,0],uYo=[.10,.3,0,1]),doku=dict(tYuz=['dok/kagit.png',1,1]),ton='F7C9A0',yuksuz=1,golgesiz=1),
 dict(m='supurgelik',p=[0,0,ZD-.08],yuksuz=1),dict(m='hali',p=[0,0,-.55],s=[8.3,1,9.9],g='yuzey',u=dict(uYz=[1,1,.5,.5],uYo=[.02,1,1,0]),doku=dict(tYuz=['dok/hali.png',1,0]),yuksuz=1),
 dict(m='dolap',p=[-1.95,0,ZD-1.66],ton='6FC3B2',yuksuz=1,golgesiz=1),dict(m='kapi_kasa',p=[2.72,0,ZD-.12],yuksuz=1),dict(m='kapi',p=[2.72-.98,0.02,ZD-.16],ton='D9694A',yuksuz=1),dict(m='paspas',p=[2.75,0,ZD-1.0],yuksuz=1),dict(m='valiz',p=[-3.35,5.32+.68,ZD-.95],r=-6,s=.98,ton='FFFFFF',yuksuz=1),dict(m='kurabiye',p=[-1.35,5.32+.30,ZD-1.0],yuksuz=1),dict(m='kitap4',p=[.05,5.32+.20,ZD-.95],r=20,ton='8E5BB5',yuksuz=1),dict(m='kitap1',p=[.10,5.32+.56,ZD-.95],r=-8,ton='2F9E8F',yuksuz=1)]
# dolaptaki esyalar
DZ=ZD-1.66
for i,(a,t,rr) in enumerate((('kumanda','FFFFFF',20),('yumak',R['har'],0),('saat',R['kir'],0))):
    x=-1.95+(i%3-1)*1.76; y=.36 if i>=3 else 2.80; Q=noktalar(a); o=.86; tb=-Q[:,2].min()*o; rx=0
    if a=='kumanda': N.append(dict(m=a,p=[x,y+.62,DZ+.80],s=o*.92,rx=-62,r=18,ton=t)); continue
    N.append(dict(m=a,p=[x,y+tb,DZ+.72],s=o,r=rr,ton=t))
SZ=-8.25; SX=(-3.28,0,3.28)
for x,(m,t) in zip(SX,(('sepet_hasir',R['kir']),('kasa',R['mav']),('koli',R['har']))): oda.append(dict(m=m,p=[x,0,SZ],ton=t,s=.98))
for x,a,ts in ((SX[0],'corap',(R['kir'],R['mav'],R['yes'])),(SX[1],'araba',(R['har'],R['kir'])),(SX[2],'kitap2',(R['mor'],R['lac'],R['lac']))):
    for i,t in enumerate(ts): N.append(dict(m=a,p=[x+(i-1)*.55+(.2 if len(ts)==2 else 0),.75+i*.22,SZ+(-.15 if i%2 else .2)],s=.86,r=[25,-30,60][i],rx=[8,-10,12][i],ton=t))
hedef_z=-.95; hedef=[0,0,hedef_z]
o=dict(cik='kare/oda.png',w=W,h=H,yol='model',dokular=[['tGur','dok/gurultu.png',0,1],['tOrtam','dok/ortam.png',1,2],['tCerez','dok/cerez.png',0,0],['tAtlas','dok/atlas.png',0,0]],egim=EG,uzak=UZ,yari=YARI,hedef=hedef,gun=[-.55,.86,-.42],gunR=[1.16,1.03,.85],gok=[.42,.43,.50],yer=[.32,.25,.21],cerez=[.060,.56,.44,.55],gBoy=15,gOrta=[0,0,0],yukBoy=[-8,-11,16,22],nesneler=oda+N)
json.dump(o,open('/tmp/oda.json','w'))
def ekr(x,y,z): dz=z-hedef_z; Y=CE*y+SE*dz; d=UZ-SE*y+CE*dz; k=UZ/d; return (x*k/(10*W/W/2)*W/2+W/2, H/2-Y*k/YARI*H/2)
json.dump(dict(W=W,H=H,sepet=[ekr(x,.55,SZ-1.05) for x in SX],dolap=[ekr(-1.95+(i-1)*1.76,.4 if j else 2.85,DZ) for j in (0,1) for i in range(3)],kapi=ekr(2.72,3.6,ZD-.2)),open('kare/oda_yer.json','w'))
subprocess.run(['node',K+'/sah.js','/tmp/oda.json'],check=True,stderr=subprocess.DEVNULL); print('son hiz',round(v,3),len(L))
