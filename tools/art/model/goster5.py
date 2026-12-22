from goster import *; import sahil as S, dunya as D, sys, random; from vapur import vapur
YER=[(-3.75,1.75),(0,2.75),(3.75,1.75),(-3.7,-2.0),(3.7,-2.0)]; RENK=['EF4444','FF8A1F','FFC928','37B34A','2F80FF','8B52E8','FF7DB4','454A63','F7EFE2']
def ev(m,yol,boy=(1080,2340),dolu=5,orn=14):
    s=temiz(); s.cycles.samples=orn; ppu=min(boy[0]/11.3,boy[1]/19.5)
    isik(s,(0,0,0),34,40,12,0,None,boy=boy); cam=s.camera; cam.data.type='ORTHO'; cam.data.ortho_scale=boy[1]/ppu if boy[1]>boy[0] else boy[0]/ppu
    e=math.radians(40); f=Vector((0,math.cos(e),-math.sin(e))); up=Vector((0,math.sin(e),math.cos(e))); onpx=560*boy[0]/1080; ff=(onpx-boy[1]/2)/ppu; cam.location=Vector((0,-4.4,.36))-up*ff-f*34; cam.rotation_euler=(math.radians(50),0,0)
    bpy.ops.mesh.primitive_plane_add(size=120); bpy.context.object.data.materials.append(mat('su','2FC4DA',0.25,0.5))
    def koy(ad,p,yer,do=0,ol=1,ton='FFFFFF'): o=nesne(ad,birles(p),ton); o.location=yer; o.rotation_euler=(0,0,math.radians(do)); o.scale=(ol,)*3; return o
    koy('meydan',S.meydan(m),(0,0,0)); koy('yamac',S.yamac(m),(0,5.0,0)); koy('iskele',D.iskele(),(2.3,-6.95,.02),90)
    for i in range(5):
        if i<dolu: koy('y',S.YAPI[m][i](),(YER[i][0],YER[i][1],.36),0,1.3); 
        else: koy('a',S.arsa(),(YER[i][0],YER[i][1],.36))
        if m==2 and i==2 and i<dolu: koy('ip',S.salincak_ip(),(YER[i][0],YER[i][1],.36+1.45*1.3),0,1.3)
    koy('v',vapur(3),(.55,-7.6,0),0,1.25,RENK[m]); r=random.Random(3)
    g=(lambda V,F:(V,F,egim(tum,V),renk(V),np.zeros(len(V))))(*orgu(tum,(-0.5,-0.55,-0.03),(0.5,0.5,1.22),0.03)); kd=[g]+yuz()
    koy('kap',kd,(-.9,-3.35,.36),-14,1.28,'F2A65A'); koy('sapka',D.sapka(),(-.9,-3.35+.03,.36+.93*1.28),0,1.6)
    for i in range(12): koy('k',kd,(r.uniform(-1.9,1.9),r.uniform(-2.4,1),.36),r.uniform(-60,60),.84,RENK[i%9])
    ciz(s,yol)
if __name__=='__main__':
    for m in map(int,sys.argv[1].split(',')): ev(m,f'/tmp/ev{m}.png',boy=(540*1,1170) if len(sys.argv)>2 else (1080,2340),dolu=5 if m!=1 else 3)
