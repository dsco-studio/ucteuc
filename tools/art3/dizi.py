# esya dizisi onizlemesi: python3 dizi.py <cikis.png> <ad[:ton[:rx[:ry]]]> ...
import json,sys,math,subprocess,os,struct
import numpy as np
K=os.path.dirname(os.path.abspath(__file__)); cik=sys.argv[1]; A=sys.argv[2:]; n=int(os.environ.get('SUT','5')); sat=math.ceil(len(A)/n); W=int(os.environ.get('EN','1400')); H=int(W*sat/n); g=2.35; N=[]
def taban(ad):
    b=open(f'{K}/model/{ad}.bytes','rb').read(); m,t=struct.unpack('<II',b[4:12]); return np.frombuffer(b[12:12+m*28],dtype=np.dtype([('p','<f4',3),('k','u1',16)]))['p']
for i,a in enumerate(A):
    q=a.split(':'); ad=q[0]; ton=q[1] if len(q)>1 and q[1] else 'FFFFFF'; rx=float(q[2]) if len(q)>2 and q[2] else 0; r=float(q[3]) if len(q)>3 and q[3] else 0
    P=taban(ad); c,s=math.cos(math.radians(rx)),math.sin(math.radians(rx)); y=P[:,1]*c-P[:,2]*s; x=(i%n-(n-1)/2)*g; z=((sat-1)/2-i//n)*g/.80; N.append(dict(m=ad,p=[x,float(-y.min()),z],rx=rx,r=r,ton=ton))
N.append(dict(m='duz',p=[0,0,0],s=[3,1,3],ton='EBD9BF',golgesiz=1,yuksuz=1))
o=dict(cik=cik,w=W,h=H,yol='model',dokular=[['tGur','dok/gurultu.png',0,1],['tOrtam','dok/ortam.png',1,2],['tCerez','dok/cerez.png',0,0],['tAtlas','dok/atlas.png',0,0]],egim=52,uzak=80,yari=g*n/2*H/W,hedef=[0,0,0],gun=[-.55,.80,-.22],gunR=[1.16,1.03,.85],gok=[.40,.42,.50],yer=[.30,.24,.21],gBoy=g*n*.8,yukBoy=[-9,-9,18,18],nesneler=N)
json.dump(o,open('/tmp/dizi.json','w')); subprocess.run(['node',K+'/sah.js','/tmp/dizi.json'],check=True)
