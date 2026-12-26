# kisi portresi: python3 portre.py cik.png ad... (onden, hafif yukaridan)
import json,sys,subprocess,os
K=os.path.dirname(os.path.abspath(__file__)); A=sys.argv[2:]; g=2.5; W=420*len(A); H=560; eg=float(os.environ.get('EG','10'))
N=[dict(m=a.split(':')[0],p=[(i-(len(A)-1)/2)*g,0,0],r=float(a.split(':')[1]) if ':' in a else 0) for i,a in enumerate(A)]+[dict(m='duz',p=[0,0,0],s=[4,1,4],ton='F3C9A0',golgesiz=1,yuksuz=1)]
o=dict(cik=sys.argv[1],w=W,h=H,yol='model',dokular=[['tGur','dok/gurultu.png',0,1],['tOrtam','dok/ortam.png',0,2],['tCerez','dok/cerez.png',0,0],['tAtlas','dok/atlas.png',0,0]],egim=eg,uzak=40,yari=1.62,hedef=[0,1.28,0],gun=[-.55,.75,-.75],gunR=[1.16,1.03,.85],gok=[.46,.47,.54],yer=[.34,.27,.23],gBoy=g*len(A)*.8,yukBoy=[-9,-9,18,18],arka=[.86,.62,.45],nesneler=N)
json.dump(o,open('/tmp/portre.json','w')); subprocess.run(['node',K+'/sah.js','/tmp/portre.json'],check=True,stderr=subprocess.DEVNULL)
