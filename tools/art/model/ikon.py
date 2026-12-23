# Arayuz ikonlari ve portreler (saydam zemin). Kullanim: python3 ikon.py <grup,..>  -> /home/claude/pati_art/cik/<ad>.png
from goster import *; import sahil as S, dunya as D, parca as P, kaptan as KP, sys, os; from sahil import K, cub, top_, tasi
from vapur import vapur, koltuk, GZ
CIK='/home/claude/pati_art/cik'; os.makedirs(CIK,exist_ok=True); RENK=['EF4444','FF8A1F','FFC928','37B34A','2F80FF','8B52E8','FF7DB4','454A63','F7EFE2']
_kd=None
def kd():
    global _kd
    if _kd is None: _kd=kedi_orgu(0.018)
    return _kd
def kur(boy,egim=26,donus=0,ornek=48):
    s=temiz(); s.cycles.samples=ornek; s.render.film_transparent=True; isik(s,(0,0,0),20,egim,12,donus,None,gun=2.5,ortam=1.0,boy=(boy,boy)); s.camera.data.type='ORTHO'; return s
def ekle(p,ton='FFFFFF',yer=(0,0,0),do=0,ol=1,don=None,ham=False):
    o=nesne('o',p if ham else birles(p),ton); o.location=yer; o.rotation_euler=don if don else (0,0,math.radians(do)); o.scale=(ol,)*3; return o
def cek(ad,s,pay=1.06):   # kamerayi nesnelere oturt
    bpy.context.view_layer.update(); c=s.camera; M=c.matrix_world.inverted(); lo=[1e9]*2; hi=[-1e9]*2
    for o in s.objects:
        if o.type!='MESH': continue
        n=len(o.data.vertices); v=np.empty(n*3); o.data.vertices.foreach_get('co',v); v=v.reshape(-1,3); T=np.array(M@o.matrix_world); q=v@T[:3,:3].T+T[:3,3]
        for i in (0,1): lo[i]=min(lo[i],q[:,i].min()); hi[i]=max(hi[i],q[:,i].max())
    cx,cy=(lo[0]+hi[0])/2,(lo[1]+hi[1])/2; R_=c.matrix_world.to_3x3(); c.location=c.location+R_@Vector((cx,cy,0)); c.data.ortho_scale=max(hi[0]-lo[0],hi[1]-lo[1])*pay; ciz(s,f'{CIK}/{ad}.png'); print(ad,flush=True)
def balik(ren='FF9F2E',kar='FFF0CF',goz=True):   # x ekseni boyunca, bas +x
    def f(q):
        g=elips(q,(0,0,0),(0.52,0.19,0.29)); a=q.copy(); a[...,2]=np.abs(a[...,2]); ku=koni(a,(-0.44,0,0.03),(-0.74,0,0.24),0.085,0.075,0.55); d=bir(g,ku,0.07); us=elips(q,(-0.02,0,0.27),(0.21,0.05,0.11)); al=elips(q,(-0.06,0,-0.25),(0.13,0.05,0.09)); return bir(bir(d,us,0.05),al,0.05)
    def boya(V,N):
        C=np.tile(R(ren),(len(V),1)); w=(1-yum(V[:,2:3],-0.14,-0.02))*(V[:,0:1]>-0.42); C=C*(1-w)+R(kar)*w; k=(np.minimum(np.abs(V[:,0:1]-0.0),np.abs(V[:,0:1]+0.20))<0.035)*(V[:,2:3]>-0.02); C=C*(1-0.16*k); y=((V[:,0:1]<-0.50)|(V[:,2:3]>0.27)|((V[:,2:3]<-0.26)&(V[:,0:1]<0.1))); C=np.where(y,C*0.30+R('F2701C')*0.70,C); return C
    p=D.sdfp(f,(-0.9,-0.3,-0.42),(0.6,0.3,0.45),0.018,boya,0.55)
    for s in (-1,1):
        p+=[kure((0.30,s*0.150,0.055),(0.082,0.038,0.088),'FFFFFF',0.8,16,10),kure((0.318,s*0.178,0.055),(0.050,0.022,0.056),'2A1A35',1,14,9),kure((0.338,s*0.198,0.078),(0.016,0.008,0.018),'FFFFFF',0.6,8,6)]
        p.append(tup([(0.14-0.045*np.sin(t),s*(0.183-0.01*abs(np.cos(t))),0.02+0.13*np.cos(t)) for t in np.linspace(0,np.pi,9)],0.011,'E07A1C',0.3))
    p.append(tup([(0.505,-0.05,-0.035),(0.485,-0.09,-0.055),(0.44,-0.118,-0.055)],0.011,'9C4A1C',0.3)); return p
def kova(ren='1FB5C4'):
    p=[P.donel([(0.36,0,ren,0),(0.38,0.03,ren,0),(0.50,0.66,ren,0),(0.55,0.68,'FFFFFF',0),(0.55,0.74,'FFFFFF',0),(0.47,0.74,'FFFFFF',0),(0.45,0.60,'8FDCE6',0),(0.001,0.58,'6FC9E8',0)],(0,0,0),36,parlak=0.5),P.donel([(0.432,0.27),(0.452,0.37)],(0,0,0),36,'FFFFFF',0,0.5)]
    p.append(tup([(0.53*np.cos(t),-0.10-0.50*np.sin(t)*0.55,0.68-0.44*np.sin(t)) for t in np.linspace(0,np.pi,17)],0.026,'E9EEF5',0.7,10)); return p
def dnd(p,M,d=(0,0,0),ol=1): return [((V*ol)@M.T+np.array(d),F,N@M.T,C,G) for V,F,N,C,G in p]
def duduk():   # pirinc korna + kirmizi lastik
    p=[P.donel([(0.05,-0.30,'FFC933',0),(0.055,0.10,'FFC933',0),(0.09,0.34,'FFC933',0),(0.19,0.52,'FFC933',0),(0.36,0.62,'FFC933',0),(0.40,0.64,'FFE27A',0),(0.36,0.625,'D98E12',0),(0.17,0.50,'C97F10',0),(0.001,0.40,'8A5208',0)],(0,0,0),40,parlak=0.85),P.donel([(0.085,-0.34),(0.085,-0.26),(0.06,-0.24)],(0,0,0),24,'14315C',0,0.6),kure((0,0,-0.55),(0.235,0.235,0.25),'E8483F',0.55,32,20)]
    p.append(P.simit((0,0,-0.05),0.075,0.026,28,10,'E8A21A',0,0.8)); return dnd(p,rot('y',52)@rot('x',18))
def rozet(w=0.34,ren='37B34A'): return [P.donel([(0.001,-0.05),(w,-0.05),(w+0.02,0),(w,0.05),(0.001,0.05)],(0,0,0),36,'FFFFFF',0,0.3,rot('x',90)),P.donel([(0.001,-0.06),(w-0.05,-0.06),(w-0.05,0.06),(0.001,0.06)],(0,-0.005,0),36,ren,0,0.3,rot('x',90)),K((0,-0.07,0),(w*1.1,0.05,w*0.34),'FFFFFF',0.02,0.3,2),K((0,-0.072,w*0.36),(w*0.34,0.05,w*0.40),'FFFFFF',0.02,0.3,2),K((0,-0.072,-w*0.36),(w*0.34,0.05,w*0.40),'FFFFFF',0.02,0.3,2)]
def ikonlar(g):
    if 'balik' in g:
        s=kur(384,14,-24); ekle(balik(),don=(0,math.radians(-14),0)); cek('ic_balik',s)
        s=kur(384,28,0); r=np.random.RandomState(4)
        for i,(x,y,z,a) in enumerate(((-.16,.4,.34,14),(.20,.2,.02,-10),(-.10,-.2,-.34,6))): ekle(balik(['FFB23E','FF9F2E','FF8A2A'][i]),yer=(x,y,z),don=(0,math.radians(a),math.radians(-16)))
        cek('ic_balik1',s); s=kur(384,24,-14); ekle(kova()); 
        for i,(x,y,z,a,b) in enumerate(((-.2,.05,.80,70,10),(.18,.08,.86,100,-14),(.0,-.18,.84,84,4),(-.05,.2,.95,96,0))): ekle(balik(['FF9F2E','FFB23E','FF8A2A','FFA62B'][i]),yer=(x*.7,y,z+.10),don=(0,math.radians(-a),math.radians(b)),ol=.74)
        cek('ic_balik2',s)
        s=kur(384,30,-20); p=[]
        for z in (.10,.30,.50): p+=[K((0,-.56,z),(1.5,.06,.16),'D9A264',.02),K((0,.56,z),(1.5,.06,.16),'C98F5A',.02),K((-.74,0,z),(.06,1.1,.16),'D9A264',.02),K((.74,0,z),(.06,1.1,.16),'D9A264',.02)]
        for x in (-.70,.70): p+=[K((x,-.60,.30),(.12,.05,.60),'B98350',.015)]
        p.append(K((0,0,.36),(1.42,1.06,.06),'BFE6F2',.02)); ekle(p); r=np.random.RandomState(2)
        for i in range(13): ekle(balik(['FF9F2E','FFB23E','FF8A2A'][i%3]),yer=(-.48+(i%5)*.24+r.uniform(-.05,.05),-.30+(i//5)*.28,.50+(i%5==2)*.12+(i//5==1)*.12+r.uniform(0,.05)),don=(math.radians(r.uniform(-60,-30)),math.radians(r.uniform(-20,20)),math.radians(r.uniform(-30,30)+180*(i%2))),ol=.72)
        cek('ic_balik3',s)
    if 'yard' in g:
        s=kur(384,16,0); ekle(duduk()); 
        for a,l in ((-14,.20),(8,.26),(30,.20)):
            t=math.radians(38-a); ekle([cub((.86*math.cos(t),-.2,.86*math.sin(t)),((.86+l)*math.cos(t),-.2,(.86+l)*math.sin(t)),.03,'FFFFFF',10,.3)])
        cek('ic_duduk',s)
        s=kur(384,34,-30); ekle(D.iskele(1.75,1.10)); ekle(D.baba(),yer=(.80,.20,.24),ol=1.35); ekle(rozet(.40),yer=(1.45,-.62,.62),don=(math.radians(-32),0,math.radians(-28))); cek('ic_iskele',s)
        s=kur(384,16,-10); p=[P.donel([(.035,0),(.035,1.5),(.001,1.5)],(-.62,0,-.55),14,'14315C',0,.5),top_((-.62,0,.98),.07,'FFC933',14,9,.8),P.simit((-.50,0,.62),.30,.035,28,10,'14315C',0,.5,rot('y',90))]
        n=5; L=[(-.50+i*.30,.30-.032*i) for i in range(n+1)]
        for i in range(n):
            (x0,r0),(x1,r1)=L[i],L[i+1]; q=P.donel([(r0,0),(r1,x1-x0)],(0,0,0),32,['E8483F','FFFFFF'][i%2],0,.15); a=8+i*5; M=rot('y',90); z=-.012*i*i*2.2; z2=-.012*(i+1)**2*2.2; V,F,N,C,G=q; V=V@M.T; N=N@M.T; t=(V[:,0])/(x1-x0); V=V+np.array([x0,0,.62]); V[:,2]+=z*(1-t)+z2*t; p.append((V,F,N,C,G))
        x1,r1=L[-1]; p.append(P.donel([(0.001,0),(r1,0)],(x1,0,.62-.012*n*n*2.2),32,'C93A32',0,.1,rot('y',90)))
        ekle(p); 
        for z,x,l in ((-.02,-.25,.75),(-.22,.0,.85),(-.42,-.2,.6)): ekle([tup([(x+l*t,-.1,z+.035*math.sin(t*7)) for t in np.linspace(0,1,14)]+[(x+l+.10*math.sin(t),-.1,z+.10-.10*math.cos(t)) for t in np.linspace(.4,4.2,10)],.045,'E3F6FF',.4,10)])
        cek('ic_lodos',s)
        s=kur(384,22,-16); ekle(kova('E8483F')); 
        for i,(x,y,z,a,b) in enumerate(((-.20,.05,.80,72,10),(.20,.08,.82,104,-14),(.0,-.16,.90,86,4))): ekle(balik(['FF9F2E','FFB23E','FF8A2A'][i]),yer=(x*.75,y,z+.12),don=(0,math.radians(-a),math.radians(b)),ol=.78)
        cek('ic_kova',s)
    if 'iskele' in g:
        s=kur(384,34,-30); ekle(D.iskele(1.75,1.10)); ekle(D.baba(),yer=(.80,.20,.24),ol=1.35); ekle(rozet(.40),yer=(1.45,-.62,.62),don=(math.radians(-32),0,math.radians(-28))); cek('ic_iskele',s)
    if 'dukkan' in g:
        s=kur(384,24,-22); p=[K((0,0,.32),(1.5,.7,.64),'2FA9C4',.04,.3,2),K((0,-.36,.32),(1.36,.03,.44),'FFFFFF',.02),K((0,0,.67),(1.6,.8,.07),'FFFFFF',.03,.2,2)]+[cub((sx*.70,sy*.32,.70),(sx*.70,sy*.32,1.45),.035,'FFFFFF') for sx in (-1,1) for sy in (-1,1)]+S.cizgili_tente((0,-.02,1.52),1.72,.98,'E8483F','FFFFFF',7,.26,.05)+[K((0,-.02,.76),(1.3,.55,.10),'BFE6F2',.03)]; ekle(p)
        for i in range(4): ekle(balik(['FF9F2E','FFB23E'][i%2]),yer=(-.45+i*.30,-.05,.88),don=(math.radians(-55),0,math.radians(70)),ol=.46)
        ekle(balik('FFFFFF','FFFFFF'),yer=(0,-.385,.32),don=(0,0,0),ol=.42); cek('ic_dukkan',s)
        s=kur(384,10,-12); p=[K((0,0,0),(1.5,.16,1.05),'14315C',.10,.5,3),K((0,-.07,.0),(1.32,.06,.86),'5FC6F0',.06,.6,3)]; V=np.array([(-.17,-.13,-.24),(.28,-.13,0),(-.17,-.13,.24),(-.17,-.09,-.24),(.28,-.09,0),(-.17,-.09,.24)],float); F=np.array([(0,1,2),(0,3,4),(0,4,1),(1,4,5),(1,5,2),(2,5,3),(2,3,0)]); p.append((V,F,np.tile((0,-1.0,0),(6,1)),np.tile(np.append(R('FFFFFF'),0),(6,1)),np.full(6,.2))); ekle(p)
        ekle([P.simit((0,-.28,0),.72,.085,48,14,'E8483F',0,.6,rot('x',90))]+[cub((-.50,-.28,.50),(.50,-.28,-.50),.085,'E8483F',14,.6)]); cek('ic_reklamsiz',s)
        s=kur(512,24,-18); p=[K((0,0,.36),(1.6,1.0,.72),'C98237',.05,.25,2)]+[K((x,-.01,.36),(.14,1.04,.76),'FFC933',.03,.7,2) for x in (-.62,.62)]+[K((0,-.51,.60),(.26,.08,.26),'FFC933',.04,.7,2),K((0,.66,.98),(1.6,.24,.86),'B9702C',.05,.25,2,rot('x',-18))]+[K((x,.65,.98),(.14,.28,.90),'FFC933',.03,.7,2,rot('x',-18)) for x in (-.62,.62)]+[K((0,0,.71),(1.46,.88,.06),'7A4A1E',.02)]; ekle(p)
        for i,(x,y,z,a,b) in enumerate(((-.42,.05,.92,30,20),(.44,.1,.92,-150,160),(-.1,.28,1.0,70,0),(-.55,-.20,.86,10,-30),(.60,-.18,.86,170,20))): ekle(balik(),yer=(x,y,z),don=(math.radians(-30),math.radians(-20),math.radians(b)),ol=.62)
        ekle(D.sapka(),yer=(.05,-.05,.86),ol=1.75,don=(math.radians(-10),math.radians(8),0)); ekle(duduk(),yer=(.62,-.62,.30),ol=.55); cek('ic_paket',s)
    if 'kedi' in g:
        s=kur(256,8,0,32); M=kd(); o=ekle(M,'F2A65A',ham=True); bpy.context.view_layer.update(); me=o.data; import bmesh; b=bmesh.new(); b.from_mesh(me); bmesh.ops.bisect_plane(b,geom=b.verts[:]+b.edges[:]+b.faces[:],plane_co=(0,0,.44),plane_no=(0,.0,1),clear_inner=True); b.to_mesh(me); cek('ic_kedi',s)
        s=kur(384,12,0); 
        def f(q): d=bir(koni(q,(0,0,-.8),(0,0,.05),.23,.27),elips(q,(0,0,.16),(.36,.24,.33)),.10); 
        def f(q):
            d=bir(koni(q,(0,0,-.75),(0,0,.05),.22,.26),elips(q,(0,0,.17),(.35,.23,.31)),.10); a=q.copy(); a[...,0]=np.abs(a[...,0]); d=bir(d,elips(a,(.115,-.01,.45),(.115,.13,.15)),.05); d=bir(d,elips(a,(.285,-.01,.33),(.105,.12,.14)),.05); return d
        def boya(V,N):
            w=yum(V[:,2:3],-.12,.02); C=R('F2A65A')*(1-w)+R('FFF6E9')*w; k=(np.minimum(np.abs(V[:,2:3]+.30),np.abs(V[:,2:3]+.48))<.045); C=np.where(k,C*.74,C); return C
        p=D.sdfp(f,(-.5,-.4,-1.02),(.5,.4,.75),.018,boya,.1)+[kure((0,-.225,.13),(.155,.045,.125),'FF8FA0',.2,20,12)]+[kure((x,y,z),(.062,.04,.075),'FF8FA0',.2,14,9) for x,y,z in ((-.115,-.145,.47),(.115,-.145,.47),(-.285,-.125,.345),(.285,-.125,.345))]; ekle(p,don=(0,math.radians(-24),0)); cek('ic_el',s)
    if 'kaptan' in g:
        for t,e,d in (('mutlu',12,0),('uzgun',12,0),('isaret',12,-10)): s=kur(640,e,d); ekle(KP.poz(t),'F2A65A',ham=True); cek('kap_'+t,s,1.04)
    if 'oge' in g:
        def kedi(ton,yer,do=0,ol=1): return ekle(kd(),ton,yer,do,ol,ham=True)
        s=kur(512,30,0); kedi('AEB9CF',(0,0,0),-10); ekle(D.semsiye(),yer=(.18,-.02,.32),don=(math.radians(-10),math.radians(-8),.2),ol=1.15); cek('og_semsiye',s)
        s=kur(512,40,-24); ekle(D.ortu(3)); cek('og_ortu',s)
        s=kur(512,34,-34); ekle(D.iskele()); ekle(D.turnike(),yer=(.12,0,.30)); 
        for i in range(3): kedi(RENK[[0,2,4][i]],(.75+i*.55,(.12 if i%2 else -.12),.31),-34,.8)
        cek('og_turnike',s)
        s=kur(512,44,0); 
        for x,c in ((-1.05,0),(1.05,4)): ekle(vapur(2),RENK[c],(x,0,0))
        a,b=np.array([-.40,.1,.55]),np.array([.40,.1,.55]); ekle([top_(tuple(a+(b-a)*t+np.array([0,0,-.22*4*t*(1-t)])),.085,['FFFFFF','FF8A3D'][i%2],16,10,.4) for i,t in enumerate(np.linspace(0,1,8))]); cek('og_halat',s)
        s=kur(512,34,0); ekle(D.uyku_kedi(),'8B52E8'); cek('og_uyku',s)
        s=kur(512,42,-20); M=birles(vapur(3)); V,F,N,C,G=M; C=C.copy(); t=np.where(V[:,:1]<0,R(RENK[2]),R(RENK[4])); C[:,:3]=C[:,:3]*(1-C[:,3:4])+C[:,:3]*t*C[:,3:4]; C[:,3]=0; ekle((V,F,N,C,G),ham=True); 
        for i,(kx,ky) in enumerate(koltuk(3)[:6]): kedi(RENK[2 if kx<0 else 4],(kx,ky,GZ+.02),-20,.57)
        cek('og_cift',s)
        s=kur(512,34,0); ekle(D.iskele()); 
        for i in range(6): kedi(RENK[[0,3,2,4,6,1][i]],(.44+i*.40,(.23 if i%2 else -.18),.305),-20,.76)
        ekle(S.bulut(0),yer=(1.50,-.05,.45)); ekle(S.bulut(1),yer=(2.25,.05,.45)); cek('og_sis',s)
    if 'yapi' in g:
        for m in (map(int,sys.argv[2].split(',')) if len(sys.argv)>2 else range(6)):
            for i in range(5):
                s=kur(256,34,-14,24); ekle(S.YAPI[m][i]()); 
                if (m,i)==(2,4): ekle(S.salincak_ip(),yer=(0,0,1.45))
                cek(f'yapi_{m}_{i}',s,1.02)
if __name__=='__main__': ikonlar(sys.argv[1].split(','))
