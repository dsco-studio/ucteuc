from goster import *; from vapur import vapur,koltuk,GZ,olcu; import dunya as D, sys, random
RENK=['EF4444','FF8A1F','FFC928','37B34A','2F80FF','8B52E8','FF7DB4','3B3F55','F7EFE2']
SER=1.22; ISKELE_X=2.12; ADIM=1.72; ILK=1.85
def kur(satir, boy=(1080,2340), alt=0.0, yol='/tmp/sahne1.png', hazir=None, ornek=20):
    p=satir.split(';'); isk=p[2].split(','); ser=[x.split() for x in p[3].split('/')]; n=len(isk)//2; UST=ILK+(n-1)*ADIM+1.75
    s=temiz(); s.cycles.samples=ornek
    Zu=UST+0.9; Za=-9.4; orta=(Zu+Za)/2; isik(s,(0,orta,0),60,58,11.4,0,None,boy=boy)
    cam=s.camera; cam.data.type='ORTHO'; cam.data.ortho_scale=10.6*boy[1]/boy[0]
    bpy.ops.mesh.primitive_plane_add(size=80); w=bpy.context.object; w.data.materials.append(mat('su','2FC4DA',0.25,0.5))
    ork={}
    def koy(ad,fn,x,y,z=0,ton='FFFFFF',do=0,ol=1):
        k=(ad,ton)
        if k not in ork: o=nesne(ad,birles(fn()),ton); ork[k]=o.data
        else: o=bpy.data.objects.new(ad,ork[k]); s.collection.objects.link(o)
        o.location=(x,y,z); o.rotation_euler=(0,0,math.radians(do)); o.scale=(ol,)*3; return o
    kd=lambda: [ (lambda V,F:(V,F,egim(tum,V),renk(V),np.zeros(len(V))))(*orgu(tum,(-0.5,-0.55,-0.03),(0.5,0.5,1.22),0.03)) ]+yuz()
    r=random.Random(4)
    for yan in (1,-1):   # 1 sag kiyi
        g=nesne('kiyi',D.P.kutu((yan*7.3,2,0.0),(5.4,40,0.5),0.08,'E9D9B8',0,0.05) if 0 else birles([D.P.kutu((yan*7.35,UST/2,0.02),(5.4,UST+5,0.5),0.08,'E8D8B9',0,0.05),D.P.kutu((yan*7.6,UST/2,0.05),(5.2,UST+5.2,0.5),0.08,'A6D467',0,0.05)]),'FFFFFF')
        for i in range(n):
            y=ILK+i*ADIM; k=i if yan>0 else 2*n-1-i; q=isk[k].replace('~',''); koy('iskele',D.iskele,yan*ISKELE_X,y,0,do=0 if yan>0 else 180)
            if q.startswith('#'): q=q.split(':')[1]; koy('turnike',D.turnike,yan*(ISKELE_X+0.1),y,0.30)
            j=0;m=0
            while j<len(q):
                c=q[j]; uy=c=='z'
                if uy: j+=1; c=q[j]
                x=yan*(ISKELE_X+0.42+m*0.40); yy=y+(0.24 if m%2 else -0.18); t='9FB0CC' if c.isupper() else RENK[ord(c.lower())-97]
                if uy: koy('uy',D.uyku_kedi,x,yy,0.31,t,0,0.72)
                else:
                    koy('kedi',kd,x,yy,0.31,t,yan*(-28)+r.uniform(-8,8),0.74)
                    if c.isupper(): koy('sems',D.semsiye,x+yan*0.18,yy-0.1,0.42,ol=0.9)
                m+=1;j+=1
    koy('kule',D.kiz_kulesi,0,ILK+(n-1)*ADIM*0.62,0,ol=0.8); koy('sam',D.samandira,0,ILK-0.2,ol=0.9); 
    YU=-2.15
    for k in range(6): koy('pon',lambda:D.ponton(3.0),-4.35+k*1.74,YU+1.45-0.0); 
    for k in range(6): koy('baba',D.baba,-4.35+k*1.74,YU+1.42)
    L=len(ser); per=2.02 if L==5 else 2.25
    for i,sr in enumerate(ser):
        y=-4.35; 
        for j,v in enumerate(sr[:3]):
            v=v.split('!')[0]; kap=int(''.join(c for c in v if c.isdigit())); u,a=olcu(kap//2); x=(i-(L-1)/2)*per
            if v[0].isupper(): koy('ortu%d'%kap,lambda:D.ortu(kap//2),x,y-u/2,0)
            else: koy('v%d'%kap,lambda:vapur(kap//2),x,y-u/2,0,RENK[ord(v[0])-97])
            y-=u+0.22
    def gemi(kap,ren,x,y,do,dolu):
        o=koy('v%d'%kap,lambda:vapur(kap//2),x,y,0,RENK[ren],do)
        for (kx,ky) in koltuk(kap//2)[:dolu]: k=koy('kedi',kd,0,0,0,RENK[ren],0,0.56); k.parent=o; k.location=(kx,ky,GZ+0.02); k.rotation_euler=(0,0,-math.radians(do))
    gemi(6,0,SER,ILK+1.1,0,4); gemi(4,4,-SER,ILK+ADIM*(n-1)-0.6,180,3); gemi(8,2,-SER,ILK-0.3,180,8); gemi(6,3,-4.35+0.87,YU,0,2); gemi(4,5,-4.35+0.87+1.74,YU,0,1)
    ciz(s,yol)
if __name__=='__main__':
    B=open('/tmp/b.txt').read().split('\n'); kur(B[int(sys.argv[1])-1],yol=sys.argv[2])
