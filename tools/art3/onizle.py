# model sayfasi: python3 onizle.py <cikis.png> <sutun> <aralik> <olcek> model1 model2 ...   (bakis deneme motoru)
import sys,json,os,math,subprocess
cik,su,ar,ol=sys.argv[1],int(sys.argv[2]),float(sys.argv[3]),float(sys.argv[4]); M=sys.argv[5:]; K=os.path.dirname(os.path.abspath(__file__)); RES=os.path.abspath(K+'/../../Vizir/Assets/Vizir/Resources')
EG=float(os.environ.get('EG','60')); SE,CE=math.sin(math.radians(EG)),math.cos(math.radians(EG)); sat=(len(M)+su-1)//su; W=su*ar; H=sat*ar*float(os.environ.get('ORAN','1')); px=int(os.environ.get('PX','1400')); w=px; h=int(px*H/W); rx=float(os.environ.get('RX','0')); r=float(os.environ.get('RY','0')); L=[]
L.append(dict(m='duzlem_y',p=[0,-.01,0],s=[60,1,60],golgesiz=1,ton='7FB24A'))
for i,m in enumerate(M):
    x=(i%su-(su-1)/2)*ar; y=((sat-1)/2-i//su)*H/sat-ar*float(os.environ.get('KAY','0')); yk=float(os.environ.get('YK','0')); L.append(dict(m=m,p=[x,yk,(y-yk*CE)/SE],r=r,rx=rx,s=ol,yuz='iki',ton='FFFFFF',kay=float(os.environ.get('SHEAR','0'))))
o=dict(w=w,h=h,egim=EG,uzak=90,yari=H/2,hedef=[0,0,0],gun=[-.48,.78,-.16],gunR=[1.24,1.10,.84],gok=[.42,.47,.52],yer=[.30,.32,.18],zaman=2.0,yol='/K'+RES+'/Model',nesneler=L,dokular=[['tGur','/K'+RES+'/Doku/gurultu.png',1,1],['tOrtam','/K'+RES+'/Doku/ortam.png',1,2]],gOrta=[0,0,0],gBoy=max(W,H)*.75,cik=cik)
for q in L: q.setdefault('u',{}); q['u'].update(uHava=[0,float(os.environ.get('GECE','0')),0,0],uFen0=[0,0,0,0],uFen1=[0,0,0,0],uFen2=[0,0,0,0],uFen3=[0,0,0,0])
j='/tmp/_onizle.json'; json.dump([o],open(j,'w')); print(subprocess.run(['node',K+'/sah.js',j],capture_output=True,text=True).stdout[-800:])
