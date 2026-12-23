# Uygulama ikonu ve acilis gorseli
from ikon import *; import random
def sahne(boy,egim,donus,ornek,olcek,hedef,saydam=False):
    s=temiz(); s.cycles.samples=ornek; isik(s,(0,0,0),30,egim,12,donus,None,gun=2.7,ortam=.95,boy=boy); s.camera.data.type='ORTHO'; s.camera.data.ortho_scale=olcek; c=s.camera; c.location=Vector(hedef)+(c.location-Vector((0,0,0))); return s
def su(renk='1FB7D2'):
    bpy.ops.mesh.primitive_plane_add(size=140); bpy.context.object.data.materials.append(mat('su',renk,.18,.5))
def kopuk(x,y,r,a=.9): return P.simit((x,y,.01),r,.045,40,8,'FFFFFF',0,.1)
def ikon():
    s=sahne((1024,1024),11,0,96,2.62,(0,0,1.02)); s.render.film_transparent=True
    ekle(vapur(2),'E8483F',(0,.62,-.42),180,1.62); ekle(KP.poz('selam'),'F2A65A',(-.03,-.75,.10),4,1.62,ham=True)
    for (x,y,z,c,o,d) in ((-1.02,1.1,.42,4,1.05,16),(1.10,1.2,.54,2,1.05,-18)): ekle(kd(),RENK[c],(x,y,z),d,o,ham=True)
    ciz(s,CIK+'/_ikon_on.png')
    from PIL import Image; n=1024; yy,xx=np.mgrid[0:n,0:n]; r=np.hypot((xx-512)/724,(yy-430)/724)[...,None]; z=np.array([140,236,244])*(1-np.clip(r,0,1))+np.array([10,140,196])*np.clip(r,0,1); t=np.arctan2(yy-430,xx-512); z=z+(np.clip(np.cos(t*14)*8,-1,1)*9*np.clip(r[...,0]*2,0,1))[...,None]
    zem=Image.fromarray(z.clip(0,255).astype(np.uint8)).convert('RGBA'); on=Image.open(CIK+'/_ikon_on.png').convert('RGBA'); g=np.array(on)[...,3]; import cv2; gg=cv2.GaussianBlur(g,(0,0),22); go=np.zeros((n,n,4),np.uint8); go[...,:3]=(4,50,95); gg=np.roll(gg,16,0); gg[:16]=0; go[...,3]=(gg*.45).astype(np.uint8); zem.alpha_composite(Image.fromarray(go)); zem.save(CIK+'/_ikon_zemin.png'); zem.alpha_composite(on); zem.convert('RGB').save(CIK+'/_ikon.png')
def ikon2(n=1024,ornek=96):   # 1.1 ikonu: kaptan daha buyuk, sapka geride (alin acik), renkler canli
    s=sahne((n,n),9,0,ornek,2.42,(0,0,1.19)); s.render.film_transparent=True
    l=bpy.data.lights.new('on','AREA'); l.energy=48; l.size=5; l.color=(1,.97,.93); o=bpy.data.objects.new('on',l); o.location=(0,-6,2.4); o.rotation_euler=(math.radians(76),0,0); s.collection.objects.link(o); o.visible_glossy=False
    for q in bpy.data.lights:
        if q.type=='SUN': q.energy=1.45
    ekle(vapur(2),'F0382F',(0,.70,-.52),180,1.72); ekle(KP.poz('selam',(1.12,1.005,-17)),'FF9A35',(-.04,-.75,-.02),4,1.86,ham=True)
    for (x,y,z,c,o,d) in ((-1.08,1.15,.66,4,.98,14),(1.13,1.25,.78,2,.98,-16)): ekle(kd(),RENK[c],(x,y,z),d,o,ham=True)
    ciz(s,CIK+'/_ikon2_on.png')
    from PIL import Image,ImageEnhance; import cv2; yy,xx=np.mgrid[0:n,0:n]/n*1024; r=np.hypot((xx-512)/724,(yy-470)/724)[...,None]; z=np.array([255,240,150])*(1-np.clip(r*1.5,0,1))+np.array([0,170,214])*np.clip(r*1.5,0,1); t=np.arctan2(yy-470,xx-512); z=z+(np.clip(np.cos(t*12)*8,-1,1)*12*np.clip(r[...,0]*2,0,1))[...,None]
    zem=Image.fromarray(z.clip(0,255).astype(np.uint8)).convert('RGBA'); on=Image.open(CIK+'/_ikon2_on.png').convert('RGBA'); g=np.array(on)[...,3]; gg=cv2.GaussianBlur(g,(0,0),22*n/1024); go=np.zeros((n,n,4),np.uint8); go[...,:3]=(4,50,95); k=int(14*n/1024); gg=np.roll(gg,k,0); gg[:k]=gg[k]; go[...,3]=(gg*.42).astype(np.uint8); zem.alpha_composite(Image.fromarray(go)); zem.alpha_composite(on)
    q=ImageEnhance.Color(zem.convert('RGB')).enhance(1.16); ImageEnhance.Contrast(q).enhance(1.05).save(CIK+'/_ikon2.png')
def acilis():
    s=sahne((1080,1920),34,0,80,13.2,(0,1.0,.6)); su()
    ekle(vapur(4),'E8483F',(0,-1.2,0),180,2.1); 
    for i,(kx,ky) in enumerate(koltuk(4)[:8]): ekle(kd(),RENK[[2,4,3,6,5,1,7,8][i]],(-kx*2.1,-1.2-ky*2.1,(GZ+.02)*2.1),[12,-14,8,-6,14,-10,6,-12][i],1.22,ham=True)
    ekle(KP.poz('mutlu'),'F2A65A',(0,-4.35,1.18),0,2.05,ham=True)
    for sx in (-1,1):
        ekle(D.iskele(3.2,1.2),yer=(sx*2.7,2.6,0),do=0 if sx>0 else 180,ol=1.3); 
        for i in range(4): ekle(kd(),RENK[(i*2+(sx>0)*3)%9],(sx*(3.25+i*.62),2.6+(.3 if i%2 else -.25),.40),-sx*20,1.1,ham=True)
        for i in range(3): ekle(D.yali(['F6A6A0','FFD98A','8FC6E8','B9E0B4','D9B8F0','FFE9C9'][i+(sx>0)*3],1.6,1.2,[2,3,1][i]),yer=(sx*(3.1+i*.05),6.2+i*2.2,.3),ol=1.35)
    ekle([P.kutu((sx*5.2,8.5,.1),(6.4,9.8,.5),.08,'A6D467',0,.05) for sx in (-1,1)]+[P.kutu((sx*5.2,8.4,.05),(6.7,10.1,.5),.08,'F0E2C6',0,.05) for sx in (-1,1)]); ekle(D.kiz_kulesi(),yer=(0,7.0,0),ol=1.7); V,F,N,C,G=D.bayrak()[0]; ekle([(V,F[[i for i in range(len(F)) if i%4<2]],N,C,G)],yer=(0,7.08,3.4),ol=1.7)
    r=random.Random(3)
    for i in range(7): ekle(D.agac(['cinar','erguvan','selvi'][i%3],i),yer=(r.choice((-1,1))*r.uniform(4.2,5.2),5+i*1.6,.32),ol=1.5)
    ekle([kopuk(sx*(1.75+k*.35),-4.9+k*1.2,.18+.1*k) for sx in (-1,1) for k in range(3)]); ekle(D.samandira(),yer=(-3.9,-4.2,0),ol=1.4); ekle(D.samandira('FFC933'),yer=(4.0,-6.3,0),ol=1.2); ciz(s,CIK+'/_acilis.png')
    from PIL import Image; import cv2; a=Image.open(CIK+'/_acilis.png').convert('RGBA'); l=Image.open('/home/claude/pati/tools/art/dsco_amblem.png').convert('RGBA').resize((230,230),Image.LANCZOS); g=np.zeros((1920,1080),np.uint8); g[1640:1870,425:655]=np.array(l)[...,3]; g=cv2.GaussianBlur(np.roll(g,8,0),(0,0),10); go=np.zeros((1920,1080,4),np.uint8); go[...,:3]=(4,50,95); go[...,3]=(g*.5).astype(np.uint8); a.alpha_composite(Image.fromarray(go)); a.alpha_composite(l,(425,1640)); a.convert('RGB').save(CIK+'/_acilis_tam.png')
if __name__=='__main__': {'ikon':ikon,'ikon2':ikon2,'acilis':acilis}[sys.argv[1]](*map(int,sys.argv[2:]))
