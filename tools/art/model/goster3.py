from goster import *; from vapur import vapur,koltuk,GZ,olcu; import dunya as D
s=temiz(); s.cycles.samples=16; isik(s,(0,1.2,0.4),24,40,22,0,'57C9DF',boy=(1200,900))
def koy(ad,p,x,y,ton='FFFFFF',do=0,ol=1): o=nesne(ad,birles(p),ton); print(ad,len(o.data.polygons)); o.location=(x,y,0); o.rotation_euler=(0,0,math.radians(do)); o.scale=(ol,)*3; return o
koy('iskele',D.iskele(),-5.2,-2.4); koy('turnike',D.turnike(),-4.9,-2.4).location.z=0.3
koy('kule',D.kiz_kulesi(),-1.4,-2.2); koy('yali1',D.yali(),0.6,-1.8,do=8); koy('yali2',D.yali('8FC6E8',1.2,1.1,3,'C9583F'),2.8,-1.6); koy('yali3',D.yali('FFD98A',1.7,1.1,1,'D9694F',False),5,-2.2,do=-10)
koy('cinar',D.agac('cinar'),-5,1.2); koy('erg',D.agac('erguvan',2),-3.6,1.2); koy('selvi',D.agac('selvi'),-2.5,1.2); koy('cali',D.cali(cicek='FFFFFF'),-1.5,0.6); koy('kaya',D.kaya(),-0.5,0.6)
koy('sam',D.samandira(),0.4,0.7); koy('baba',D.baba(),1.1,0.7); koy('pon',D.ponton(2),1.9,1.0); koy('mar',D.marti(),2.8,0.8,do=160,ol=1.4)
for sg in (-1,1): k=koy('kan%d'%sg,D.kanat(sg),2.8,0.8,do=160,ol=1.4); k.location.z=0.36
koy('sems',D.semsiye(),3.8,0.8); koy('ortu',D.ortu(3),5.2,1.6); koy('uyku',D.uyku_kedi(),-3.2,-3.2,'8E5BEA'); koy('tek',yuz()and[ (lambda V,F:(V,F,egim(tum,V),renk(V),np.zeros(len(V))))(*orgu(tum,(-0.5,-0.55,-0.03),(0.5,0.5,1.22),0.02))]+yuz(),-2.2,-3.4,'F2A65A'); h_=koy('sapka',D.sapka(),-2.2,-3.38); h_.location.z=0.965; h_.rotation_euler=(math.radians(8),0,0)
ciz(s,'/tmp/dunya1.png')
