# Oynanabilir reklam gorselleri (Blender): vapur tabakalari (renk x 9 yon x 0-4 kedi), kediler, tahta zemini.  python3 ciz.py <vapur|kedi|zemin>
import sys,os; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__))+'/../art/model')
from goster import *; import dunya as D, parca as P, numpy as np; from vapur import vapur,koltuk; from mathutils import Vector; from PIL import Image
O='/tmp/rk'; os.makedirs(O,exist_ok=True); T=58; PX=74; RENK={'a':'EF4444','c':'FFC928','e':'2F80FF'}
def kur(gw,gh,birim,merkez=(0,0,0)):   # gw,gh piksel; birim: px/birim
    s=temiz(); s.cycles.samples=16; s.render.film_transparent=True; isik(s,(0,0,0),30,T,12,0,None,gun=2.9,ortam=1.0,boy=(gw,gh)); c=s.camera; c.data.type='ORTHO'; c.data.ortho_scale=max(gw,gh)/birim; s.render.image_settings.color_mode='RGBA'
    e=math.radians(T); f=Vector((0,math.cos(e),-math.sin(e))); c.location=Vector(merkez)-f*30; c.rotation_euler=(math.radians(90-T),0,0); return s
_g=orgu(tum,(-0.5,-0.55,-0.03),(0.5,0.5,1.22),0.022); KEDI=birles([(_g[0],_g[1],egim(tum,_g[0]),renk(_g[0]),np.zeros(len(_g[0])))]+yuz())
def koy(ad,M,yer,don=0,ol=1,ton='FFFFFF'): o=nesne(ad,M,ton); o.location=yer; o.rotation_euler=(0,0,math.radians(don)); o.scale=(ol,)*3; return o
is_=sys.argv[1]
if is_=='vapur':
    n=320; B=100; VM=birles(vapur(2)); K=koltuk(2)[::-1]
    for r in sys.argv[2]:
        s=kur(n,n,B,(0,0,.35)); v=koy('v',VM,(0,0,0),0,1,RENK[r]); kd=[koy('k%d'%i,KEDI,(0,0,0),(-9,8,5,-7)[i],.57,RENK[r]) for i in range(4)]; S=Image.new('RGBA',(n*9,n*5))
        for d in range(9):
            a=-math.radians(d*22.5); v.rotation_euler=(0,0,a)
            for i,(x,y) in enumerate(K): kd[i].location=(x*math.cos(a)-y*math.sin(a),x*math.sin(a)+y*math.cos(a),.68)
            for q in range(5):
                for i in range(4): kd[i].hide_render=i>=q
                ciz(s,O+'/_t%s.png'%r); S.paste(Image.open(O+'/_t%s.png'%r).convert('RGBA'),(d*n,q*n))
        S.save(f'{O}/v_{r}.png'); print(r)
if is_=='kedi':
    for r in RENK:
        s=kur(200,220,190,(0,0,.52)); koy('k',KEDI,(0,0,0),24,.92,RENK[r]); ciz(s,f'{O}/k_{r}.png')
if is_=='zemin':   # 540x960 tasarim, 2x
    s=kur(1080,1920,PX*2); se=math.sin(math.radians(T)); Y=lambda py:(480-py)/PX/se; X=lambda px:(px-270)/PX
    P1=birles(D.iskele()); R1=birles([P.kutu((0,0,-0.22),(3.2,30,0.5),0.08,'E8D8B9',0,0.05),P.kutu((0.30,0,-0.19),(3.0,30,0.5),0.08,'A6D467',0,0.05)])
    for py in (262,408):
        for sg in (1,-1): koy('i',P1,(X(270+sg*140),Y(py),0),0 if sg>0 else 180)
    k0=(222+262)/2; koy('kule',birles(D.kiz_kulesi()),(0,Y(352),0),0,.95); koy('s1',birles(D.samandira()),(0,Y(236),0)); koy('s2',birles(D.samandira()),(0,Y(462),0))
    PN=birles(D.ponton(2.9)); BB=birles(D.baba())
    for i in range(5): koy('p',PN,(X(270+(i-2)*118),Y(602),0)); koy('b',BB,(X(270+(i-2)*118),Y(602)+1.5,0))
    for i,(px,py,q) in enumerate([(8,495,1),(536,505,4),(20,140,4),(520,130,1)]): koy('kaya',birles(D.kaya(q) if q!=1 else D.kaya()),(X(px),Y(py),0),i*70,1.1)
    ciz(s,O+'/zemin.png')
