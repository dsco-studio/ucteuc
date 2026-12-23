# Magaza gorseli figurleri (Blender, saydam zemin): python3 ciz.py -> /tmp/mfig/*.png
import sys,os; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__))+'/../art/model')
from goster import *; import dunya as D, numpy as np; from vapur import vapur,koltuk
O='/tmp/mfig'; os.makedirs(O,exist_ok=True); RENK=dict(k='EF4444',t='FF8A1F',s='FFC928',y='37B34A',m='2F80FF',o='8B52E8',p='FF7DB4',g='454A63',b='F7EFE2')
_g=orgu(tum,(-0.5,-0.55,-0.03),(0.5,0.5,1.22),0.013); KEDI=birles([(_g[0],_g[1],egim(tum,_g[0]),renk(_g[0]),np.zeros(len(_g[0])))]+yuz())
def koy(ad,M,yer,don=0,ol=1,ton='FFFFFF'): o=nesne(ad,M,ton); o.location=yer; o.rotation_euler=(0,0,math.radians(don)); o.scale=(ol,)*3; return o
def kur(gw,gh,hedef,uzak,egim,fov,donus=0): s=temiz(); s.cycles.samples=40; s.render.film_transparent=True; isik(s,hedef,uzak,egim,fov,donus,None,gun=2.9,ortam=1.0,boy=(gw,gh)); s.render.image_settings.color_mode='RGBA'; return s
def bit(s,ad): ciz(s,f'{O}/{ad}.png'); print(ad,flush=True)
sec=sys.argv[1].split(",") if len(sys.argv)>1 else ["vapur","uclu","uyku","ikili","vapur2","uclu2"]
if 'vapur' in sec or 'vapur2' in sec:
    for ad,c,ks,dn in (('vapur','k','kmsypt',222),('vapur2','m','stmpbo',138)):
        if ad not in sec: continue
        s=kur(1200,1000,(0,0,.56),13,28,14.2); koy('v',birles(vapur(3)),(0,0,0),dn,1.0,RENK[c]); a=math.radians(dn)
        for i,(x,y) in enumerate(koltuk(3)): koy('k%d'%i,KEDI,(x*math.cos(a)-y*math.sin(a),x*math.sin(a)+y*math.cos(a),.68),(-14,10,6,-9,12,-4)[i],.64,RENK[ks[i]])
        bit(s,ad)
if 'uclu' in sec:
    s=kur(1000,760,(0,0,.52),9.5,14,18); 
    for i,(x,y,d,r) in enumerate([(-.82,.10,26,'p'),(0,-.12,-6,'y'),(.82,.10,-26,'s')]): koy('k%d'%i,KEDI,(x,y,0),d,1,RENK[r])
    bit(s,'uclu')
if 'ikili' in sec:
    s=kur(800,760,(0,0,.52),9.5,14,14.5)
    for i,(x,y,d,r) in enumerate([(-.42,.05,22,'o'),(.42,-.05,-20,'t')]): koy('k%d'%i,KEDI,(x,y,0),d,1,RENK[r])
    bit(s,'ikili')
if 'uyku' in sec:
    s=kur(860,640,(0,0,.24),8.5,30,11); koy('u',birles(D.uyku_kedi()),(0,0,0),0,1,RENK['m']); bit(s,'uyku')
if 'uclu2' in sec:
    s=kur(1000,760,(0,0,.52),9.5,14,18)
    for i,(x,y,d,r) in enumerate([(-.80,-.06,14,'m'),(.02,.12,8,'t'),(.82,-.04,-30,'b')]): koy('k%d'%i,KEDI,(x,y,0),d,1,RENK[r])
    bit(s,'uclu2')
