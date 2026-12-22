# App Store "Header" (21:9, 3840x1646) ve "Search Results" (3:2) gorseli: Bogaz panoramasi, kaptanli vapur.  python3 baslik.py <baslik|arama> <en> <ornek> <cikti.png>
import sys,os; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__))+'/../art/model')
from goster import *; import dunya as D, sahil as S, parca as P, kaptan as KP, random, numpy as np; from vapur import vapur,koltuk
tur,EN,OR,CK=sys.argv[1],int(sys.argv[2]),int(sys.argv[3]),sys.argv[4]; oran={'baslik':1646/3840,'arama':2/3}[tur]; RENK=['EF4444','FF8A1F','FFC928','37B34A','2F80FF','8B52E8','FF7DB4','454A63','F7EFE2']
_g=orgu(tum,(-0.5,-0.55,-0.03),(0.5,0.5,1.22),0.016); KEDI=birles([(_g[0],_g[1],egim(tum,_g[0]),renk(_g[0]),np.zeros(len(_g[0])))]+yuz())
def koy(M,yer,don=0,ol=1,ton='FFFFFF'):
    M=M if isinstance(M,tuple) and len(M)==5 and getattr(M[0],'ndim',0)==2 else birles(M); o=nesne('o',M,ton); o.location=yer; o.rotation_euler=(0,0,math.radians(don)); o.scale=(ol,)*3; return o
s=temiz(); s.cycles.samples=OR; EG=17; isik(s,(0,0,0),60,EG,12,0,None,gun=2.9,ortam=1.0,boy=(EN,round(EN*oran))); c=s.camera; c.data.type='ORTHO'; GEN={'baslik':21.5,'arama':13.6}[tur]; c.data.ortho_scale=GEN; c.data.clip_end=300
HZ={'baslik':2.55,'arama':2.75}[tur]; e=math.radians(EG); f=Vector((0,math.cos(e),-math.sin(e))); c.location=Vector((0.35 if tur=='baslik' else .15,0,HZ))-f*60
w=s.world.node_tree.nodes['Background']; w.inputs[0].default_value=h('CFEBFF')
bpy.ops.mesh.primitive_plane_add(size=300); bpy.context.object.data.materials.append(mat('su','18AFD0',.16,.55))
# karsi kiyi: cimen seridi + yalilar + agaclar + uzak tepe
r=random.Random(11); KY=10.5
koy([P.kutu((0,KY+6,.05),(60,12,.7),.1,'F0E2C6',0,.05),P.kutu((0,KY+6.5,.12),(60,12,.75),.1,'A6D467',0,.05)],(0,0,0))
koy([kure((x,KY+20+r.uniform(-2,2),-1),(r.uniform(6,9),4,r.uniform(5.2,7.4)),q,0,28,18) for x,q in ((-19,'9AD07A'),(-8,'86C56E'),(3,'9AD07A'),(13,'86C56E'),(23,'9AD07A'))],(0,0,0))
YR=['F6A6A0','FFD98A','8FC6E8','B9E0B4','D9B8F0','FFE9C9','F4B183']; x=-17.5; i=0
while x<18:
    koy(D.yali(YR[i%7],1.6,1.2,[2,3,1,2,3][i%5]),(x,KY+1.7+(i%2)*.5,.42),0,1.62); koy(D.yali(YR[(i+3)%7],1.5,1.2,[3,2,2][i%3]),(x+1.2,KY+6.2,1.3),0,1.7)
    if i%2 and i!=3: koy(D.agac(['cinar','erguvan','selvi'][i%3],i),(x+1.55,KY+1.0,.42),0,1.7)
    x+=3.1; i+=1
for i in range(16): koy(D.agac(['cinar','selvi','erguvan'][i%3],i),(r.uniform(-17,17),KY+4+r.uniform(0,1),.9),0,1.9)
koy(D.kiz_kulesi(),(-6.6 if tur=='baslik' else -4.1,5.4,0),12,1.9); 
for (x,y,z,o) in ((-8.6,24,5.6,1.7),(7.6,25,5.9,2.0),(1.2,26,6.4,1.3)): koy(S.bulut(int(x)%2),(x,y,z),0,o)
for (x,y,z,o,d) in ((-3.2,3,5.0,1.5,60),(5.9,4,5.6,1.7,110),(4.6,4,4.4,1.2,70)): koy(D.marti(),(x,y,z),d,o); koy(D.kanat(1),(x,y,z),d,o); koy(D.kanat(-1),(x,y,z),d,o)
# on plan: kaptanli vapur + iskelede el sallayan kediler
dn=236; ol=2.25; a=math.radians(dn); VX,VY=(.35,-.9) if tur=='baslik' else (.2,-.6); koy(vapur(4),(VX,VY,-.05),dn,ol,'E8483F')
for i,(kx,ky) in enumerate(koltuk(4)): koy(KEDI,(VX+(kx*math.cos(a)-ky*math.sin(a))*ol,VY+(kx*math.sin(a)+ky*math.cos(a))*ol,.68*ol-.05),(16,-12,10,-8,14,-10,8,-14)[i]+8,1.40,RENK[(4,2,6,3,5,1,8,0)[i]])
L=4*.5+1.62; kx,ky=0,L/2-.32; K=KP.poz('selam'); koy(K,(VX-ky*math.sin(a)*ol,VY+ky*math.cos(a)*ol,.42*ol-.05),14,2.0,'F2A65A')
if tur=='baslik':
    for sx,yy in ((-1,-.6),(1,.6)):
        koy(D.iskele(4.2,1.3),(sx*6.7,yy,0),0 if sx>0 else 180,1.5)
        for i in range(4): koy(KEDI,(sx*(7.35+i*1.18),yy+(.38 if i%2 else -.32),.46),-sx*24,1.18,RENK[(6,3,4,2,1,5,8,0)[i+(sx>0)*4]])
koy(D.samandira(),(-4.6,-4.6,0),0,1.5); koy(D.samandira('FFC933'),(5.0,-5.0,0),0,1.3)
kb=[P.simit((VX+math.cos(t)*3.55*ol*.62,VY+math.sin(t)*1.9*ol*.62-.2,.0),.20+.10*math.sin(t*5),.05,26,8,'FFFFFF',0,.1) for t in np.linspace(math.pi*.75,math.pi*1.9,12)]; koy(kb,(0,0,0))
ciz(s,CK)
