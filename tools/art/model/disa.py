# Modelleri oyuna aktarir: Resources/Model/<ad>.bytes   (PVM1: konum float3, normal sbyte3 + parlaklik, renk rgba (a = ton maskesi), ao, goz, 2 bos)
import sys, numpy as np, struct, os, time
from goster import birles
from kedi import *; import kedi as K, dunya as D, parca as P
from vapur import vapur
from sdf import *
import bpy; from mathutils.bvhtree import BVHTree; from mathutils import Vector
CIK=sys.argv[1] if len(sys.argv)>1 else '/home/claude/pati/PatiVapuru/Assets/Pati/Resources/Model'; os.makedirs(CIK,exist_ok=True)
rng=np.random.RandomState(1); YON=rng.normal(size=(40,3)); YON/=np.linalg.norm(YON,axis=1,keepdims=True)
def ao(V,F,N,zemin=True,uzak=0.8):
    T=BVHTree.FromPolygons(V.tolist(),F.tolist()); A=np.zeros(len(V))
    for i,(v,n) in enumerate(zip(V,N)):
        o=Vector(v+n*0.012); h=0;t=0
        for d in YON:
            dd=d if d@n>0 else -d; w=dd@n; t+=w; hit=T.ray_cast(o,Vector(dd),uzak)
            if hit[0] is not None: h+=w*(1-hit[3]/uzak*0.6)
            elif zemin and dd[2]<0 and -o[2]/dd[2]<uzak: h+=w*0.55*(1-(-o[2]/dd[2])/uzak)
        A[i]=1-h/max(t,1e-6)
    return np.clip(A,0,1)
def azalt(V,F,hedef):
    if len(F)<=hedef: return V,F
    me=bpy.data.meshes.new('t'); me.from_pydata(V.tolist(),[],F.tolist()); o=bpy.data.objects.new('t',me); bpy.context.scene.collection.objects.link(o); m=o.modifiers.new('d','DECIMATE'); m.ratio=hedef/len(F)
    d=bpy.context.evaluated_depsgraph_get(); e=o.evaluated_get(d).to_mesh(); e.calc_loop_triangles(); V=np.array([v.co[:] for v in e.vertices]); F=np.array([t.vertices[:] for t in e.loop_triangles]); bpy.data.objects.remove(o); return V,F
def yaz(ad,M,zemin=True,goz=None,uzak=0.8,aoyok=False):
    V,F,N,C,G=M; a=np.ones(len(V)) if aoyok else ao(V,F,N,zemin,uzak); n=len(V)
    d=np.zeros(n,dtype=[('p','<f4',3),('n','i1',3),('g','u1'),('c','u1',4),('ao','u1'),('goz','u1'),('b','u1',2)])
    d['p']=V[:,[0,2,1]]; d['n']=np.round(N[:,[0,2,1]]*127).clip(-127,127); d['g']=np.round(np.clip(G,0,1)*255); d['c']=np.round(np.clip(C,0,1)*255); d['ao']=np.round(a*255); d['goz']=0 if goz is None else goz; d['b'][:,0]=d['g']; d['g']=0
    # unity: on yuz saat yonunde -> ucgen sirasi ters cevrilir
    with open(f'{CIK}/{ad}.bytes','wb') as f: f.write(b'PVM1'+struct.pack('<II',n,F.size)); f.write(d.tobytes()); f.write(np.ascontiguousarray(np.asarray(F)[:,::-1]).astype('<u2' if n<65535 else '<u4').tobytes())
    print(f'{ad:14s} uc {n:6d} ucgen {len(F):6d} {os.path.getsize(CIK+"/"+ad+".bytes")//1024} KB'); return M
def govdeli(f,alt,ust,adim,boya,hedef):
    V,F=orgu(f,alt,ust,adim); V,F=azalt(V,F,hedef); N=egim(f,V,0.008); C=boya(V,N); return (V,F,N,C,np.zeros(len(V)))
def kedi_yaz(ad,adim,hedef,dus):
    g=govdeli(tum,(-0.5,-0.55,-0.03),(0.5,0.5,1.22),adim,lambda V,N:renk(V),hedef); K.DUS=dus; y=yuz(); M=birles([g]+y); goz=np.zeros(len(M[0]),int); o=len(g[0])
    for i,p in enumerate(y):
        if i<6: goz[o:o+len(p[0])]=255
        o+=len(p[0])
    # isirilan normaller
    yaz(ad,M,True,goz)
if __name__=='__main__':
    t=time.time()
    kedi_yaz('kedi',0.03,1500,1); kedi_yaz('kedi_hd',0.018,9000,0)
    u=D.uyku_kedi(); f=None
    for r in (2,3,4): yaz(f'vapur{r*2}',birles(vapur(r)),False); 
    for r in (2,3,4):
        L=r*0.5+1.62; m=birles(D.ortu(r)); V,F=azalt(m[0],m[1],1500); from vapur import W
        g=lambda q: np.maximum(bir(super_(q,(0,-0.10,0.30),(W/2+0.02,L/2-0.22,0.62),4)+0.012*np.sin(q[...,1]*17)*np.clip(1-q[...,2]*1.2,0,1),super_(q,(0,L/2-0.95,0.62),(0.50,0.36,0.42),3),0.12),-(q[...,2]-0.10)); N=egim(g,V)
        s=(np.abs(((V[:,1]+5)%0.42)-0.21)<0.105)[:,None]; C=np.concatenate([np.where(s,R('8FA3C4'),R('A9BBD8')),np.zeros((len(V),1))],1); yaz(f'ortu{r*2}',(V,F,N,C,np.full(len(V),0.12)),False)
    V,F,N,C,G=u[0]
    V2,F2=azalt(V,F,1500); from scipy.spatial import cKDTree; kd=cKDTree(V); _,ix=kd.query(V2); yaz('kedi_uyku',birles([(V2,F2,N[ix],C[ix],G[ix])]+u[1:]))
    yaz('iskele',birles(D.iskele())); yaz('turnike',birles(D.turnike())); yaz('kiz_kulesi',birles(D.kiz_kulesi())); yaz('bayrak',birles(D.bayrak()),aoyok=True)
    yaz('yali1',birles(D.yali())); yaz('yali2',birles(D.yali('8FC6E8',1.2,1.1,3,'C9583F'))); yaz('yali3',birles(D.yali('FFD98A',1.7,1.1,1,'D9694F',False))); yaz('yali4',birles(D.yali('B9E0B4',1.4,1.2,2,'D9694F'))); yaz('yali5',birles(D.yali('D9B8F0',1.25,1.15,3,'C9583F')))
    yaz('cinar',birles(D.agac('cinar'))); yaz('cinar2',birles(D.agac('cinar',7))); yaz('erguvan',birles(D.agac('erguvan',2))); yaz('selvi',birles(D.agac('selvi'))); yaz('cali1',birles(D.cali(cicek='FFFFFF'))); yaz('cali2',birles(D.cali(cicek='FF9EC4',t=3))); yaz('cali3',birles(D.cali(t=5))); yaz('kaya1',birles(D.kaya())); yaz('kaya2',birles(D.kaya(4)))
    yaz('samandira',birles(D.samandira()),False); yaz('topcuk',birles(D.topcuk()),False,aoyok=True); yaz('topcuk2',birles(D.topcuk('FFFFFF')),False,aoyok=True); yaz('baba',birles(D.baba())); yaz('ponton',birles(D.ponton(3.0)),False); yaz('marti',birles(D.marti())); yaz('kanat_sag',birles(D.kanat(1)),aoyok=True); yaz('kanat_sol',birles(D.kanat(-1)),aoyok=True); yaz('semsiye',birles(D.semsiye()),False); yaz('sapka',birles(D.sapka()),False)
    yaz('kure',birles([kure((0,0,0),(1,1,1),'FFFFFF',0.6,14,9)]),False,aoyok=True); yaz('halka',birles([P.simit((0,0,0),1,0.16,20,8,'FFFFFF',0,0.4)]),False,aoyok=True)
    yaz('rihtim',birles([P.kutu((0,0,-0.22),(5.4,1.0,0.5),0.08,'E8D8B9',0,0.05),P.kutu((0.30,0,-0.19),(5.2,1.0,0.5),0.08,'A6D467',0,0.05)]),False,aoyok=True)
    print('sure',time.time()-t)
