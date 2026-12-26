# Ikinci takim: yildiz, anahtar, isin, logo (paspas), bakkal simgeleri, kisi portreleri -> Resources/Art
from arayuz_mg import *; import yaziyol as Y, ikon
def yildiz_yol(c,m,R,r,yu=.0,n=5):
    c.new_path()
    for i in range(2*n): q=-math.pi/2+i*math.pi/n; a=R if i%2==0 else r; (c.line_to if i else c.move_to)(m+math.cos(q)*a,m+4+math.sin(q)*a)
    c.close_path()
def yildiz(ad,dolu,b=220):
    m=b/2
    def y2(c): yildiz_yol(c,m,76,39); c.set_line_join(cairo.LINE_JOIN_ROUND); c.set_line_width(26)
    def ciz(c):
        if dolu: y2(c); c.translate(0,7); c.set_source_rgba(*h('C27A12')); c.stroke_preserve(); c.fill(); c.translate(0,-7); y2(c); g=cairo.LinearGradient(0,20,0,b-20); g.add_color_stop_rgba(0,*h('FFE27A')); g.add_color_stop_rgba(1,*h('F6A821')); c.set_source(g); c.stroke_preserve(); c.fill(); c.arc(m-22,m-26,11,0,7); c.set_source_rgba(1,1,1,.75); c.fill()
        else: y2(c); c.set_source_rgba(*h('E3CFA8')); c.stroke_preserve(); c.fill(); yildiz_yol(c,m,70,36); c.set_line_width(14); c.set_line_join(cairo.LINE_JOIN_ROUND); c.set_source_rgba(*h('F1E1C0')); c.stroke_preserve(); c.fill()
    s,c=yeni(b,b); y2(c); c.set_source_rgba(1,1,1,1); c.stroke_preserve(); c.fill(); g=dizi(s)[...,3]; g=cv2.GaussianBlur(np.roll(g,12,0),(0,0),12)*(.30 if dolu else 0); r=h('4A2418'); G=np.dstack([g*r[2],g*r[1],g*r[0],g]); s,c=yeni(b,b); ciz(c); A=dizi(s); kaydet(A+G*(1-A[...,3:]),ad,b,b)
yildiz('ui_yildiz',True); yildiz('ui_yildiz_bos',False)
def isin(b=512,n=12):
    Y_,X=np.mgrid[0:b,0:b]/(b-1)*2-1.; R=np.hypot(X,Y_); a=np.arctan2(Y_,X); q=np.clip(np.cos(a*n)*5+.5,0,1)*np.clip(1-R,0,1)**1.1*np.clip((R-.10)/.2,0,1); o=np.dstack([q*.72,q*.93,q,q]).astype(np.float32); kaydet(o,'ui_isin',b,b)
isin()
simge('s_kapali',lambda c:(c.set_line_width(17),c.move_to(22,22),c.line_to(78,78),c.stroke()))
def anahtar(ad,ren):
    w,hh=136,76; P=4; s,c=yeni(w,hh); yk(c,P,P,w-2*P,hh-2*P,40); c.set_source_rgba(*koyu(ren,.82)); c.fill(); yk(c,P+3,P+7,w-2*P-6,hh-2*P-9,38); c.set_source_rgba(*h(ren)); c.fill(); kaydet(dizi(s),ad,w,hh)
anahtar('ui_anahtar_acik','35A67C'); anahtar('ui_anahtar_kapali','CFC6BC')
def topuz(b=76): m=b/2; golgeli(b,b,lambda c:c.arc(m,m-2,27,0,7),lambda c:(c.arc(m,m-2,27,0,7),dolgu(c,8,b-10,(0,h('FFFFFF')),(1,h('F3E7D2'))),c.fill()),'ui_topuz',4,4,.34)
topuz()
def bar(ad,q,k,w=120,hh=54): s,c=yeni(w,hh); yk(c,2,2,w-4,hh-4,40); c.set_source_rgba(*h(k)); c.fill(); yk(c,5,5,w-10,hh-10,40); dolgu(c,5,hh-5,(0,h(q[0])),(1,h(q[1]))); c.fill(); kaydet(dizi(s),ad,w,hh)
bar('ui_bar',('F1DDB4','FBEBCB'),'DDBE86'); bar('ui_dolgu',('5CCB97','35A67C'),'35A67C',100,42); bar('ui_dolgu_sari',('FFD766','F6A821'),'F6A821',100,42)
# ---------------- logo: paspas ustunde baslik ----------------
LOGO=dict(tr=('MİSAFİR','GELİYOR!'),en=('GUESTS ARE','COMING!'),de=('BESUCH','KOMMT!'),es=('¡VIENEN','VISITAS!'),fr=('LES INVITÉS','ARRIVENT !'),pt=('A VISITA','CHEGOU!'),it=('ARRIVANO','OSPITI!'))
def logo_(c,l,W=1420,H=740):
    a,b=LOGO[l]; x0,x1,y0,y1=112,W-112,58,H-74; r=np.random.RandomState(4)
    # sacaklar
    for sx in (0,1):
        for i in range(27):
            y=y0+26+i*(y1-y0-52)/26; q=r.uniform(-7,7); X=x0+10 if sx==0 else x1-10; u=(-1 if sx==0 else 1)*(74+r.uniform(-8,8)); c.move_to(X,y); c.curve_to(X+u*.5,y+q,X+u*.8,y+q*1.4,X+u,y+q*1.2+4); c.set_line_width(13); c.set_line_cap(cairo.LINE_CAP_ROUND); c.set_source_rgba(*h('E9C48A' if i%2 else 'F6DCA8')); c.stroke()
    yk(c,x0,y0+16,x1-x0,y1-y0,46); c.set_source_rgba(*h('8C2416')); c.fill(); yk(c,x0,y0,x1-x0,y1-y0,46); dolgu(c,y0,y1,(0,h('F2654B')),(1,h('D9432C'))); c.fill()
    # dokuma izi
    c.save(); yk(c,x0,y0,x1-x0,y1-y0,46); c.clip(); y=y0
    while y<y1: c.move_to(x0,y); c.line_to(x1,y); y+=9
    c.set_line_width(2.4); c.set_source_rgba(.35,.05,.02,.13); c.stroke(); c.restore(); yk(c,x0+24,y0+24,x1-x0-48,y1-y0-48,30); c.set_line_width(9); c.set_source_rgba(*h('FFE2A6')); c.stroke(); yk(c,x0+42,y0+42,x1-x0-84,y1-y0-84,20); c.set_line_width(3.5); c.set_source_rgba(*h('FFE2A6',.7)); c.stroke()
    en=x1-x0-150; zp=lambda k:(lambda i,n:((-1)**i*k,(-1)**i*.018))
    for s,cy,mx,ren,alt in ((a,(y0+y1)/2-20,232,('FFFFFF','FFEFCB'),'7A1D10'),(b,(y0+y1)/2+210,262,('FFE27A','F9B02E'),'7A1D10')):
        bo=min(mx,mx*en/Y.genislik('Grandstander',s,mx,4))
        for dy,lw,q in ((16,30,alt),(0,30,alt)): c.save(); c.translate(0,dy); c.new_path(); Y.yol(c,'Grandstander',s,bo,W/2,cy,ara=4,zip=zp(5)); c.set_line_width(lw); c.set_line_join(cairo.LINE_JOIN_ROUND); c.set_source_rgba(*h(q)); c.stroke(); c.restore()
        c.new_path(); Y.yol(c,'Grandstander',s,bo,W/2,cy,ara=4,zip=zp(5)); dolgu(c,cy-bo*.72,cy,(0,h(ren[0])),(1,h(ren[1]))); c.fill()
def logolar():
    for l in LOGO:
        W,H=1420,740; s,c=yeni(W,H,1); logo_(c,l); A=dizi(s); g=cv2.GaussianBlur(np.roll(A[...,3],14,0),(0,0),13)*.38; r=h('3A1810'); G=np.dstack([g*r[2],g*r[1],g*r[0],g]); kaydet(A+G*(1-A[...,3:]),'logo_'+l,W//2,H//2)
        if l in('tr','en'): kaydet(cv2.copyMakeBorder(A+G*(1-A[...,3:]),0,0,0,0,cv2.BORDER_CONSTANT),'../../../../../tools/art3/kare/logo_'+l,W,H)
logolar()
# ---------------- portreler ve bakkal ----------------
def portreler():
    import glob; P=[os.path.basename(f)[:-6] for f in sorted(glob.glob(K+'/model/k_*.bytes'))]; I=[([dict(m=k,p=[0,0,0])],k) for k in P]
    for (_,k),q in zip(I,ikon.cizim(I,820,egim=8,yari=1.62,hedef=(0,1.32,0))): q=(np.clip(q,0,1)*255+.5).astype(np.uint8); cv2.imwrite(CIK+'mis_'+k[2:]+'.png',ikon.sigdir(q.astype(np.float32)/255,460,.02))
    alt=lambda n,sac:[dict(m='altin',p=[x,y,z],rx=rx,r=r,s=o) for x,y,z,rx,r,o in sac[:n]]; S1=[(-.42,0,.1,20,-20,.8),(.42,-.05,-.1,26,14,.85)]; S2=[(-.8,0,.3,14,-24,.8),(.75,.05,.35,16,20,.8),(0,.35,.5,10,4,.85),(-.4,-.32,-.35,34,-10,.8),(.5,-.35,-.4,32,16,.8)]
    S3=[(x,y,z,rx,r,.72) for x,y,z,rx,r in ((-1.0,-.2,.4,14,-26),(1.0,-.2,.4,14,24),(-.5,.35,.6,8,-10),(.5,.35,.6,8,12),(0,.95,.8,4,0),(-.62,-.5,-.3,34,-16),(.62,-.5,-.3,34,18),(0,-.62,-.7,40,2),(0,.05,.1,20,-4))]
    J=[(alt(2,S1),'ic_altin1'),(alt(5,S2),'ic_altin2'),(alt(9,S3),'ic_altin3'),([dict(m='anne_terligi',p=[-.95,.2,.3],ton='E8412F',rx=-30,r=-20,s=.95),dict(m='supurge',p=[.75,.1,.5],ton='3C7DD9',r=-150,s=.8),dict(m='altin',p=[.1,-.55,-.7],rx=34,r=-10,s=.8),dict(m='altin',p=[.95,-.62,-.8],rx=34,r=16,s=.7)],'ic_paket')]
    for (_,ad),q in zip(J,ikon.cizim(J,600,yari=2.3)): cv2.imwrite(CIK+ad+'.png',ikon.sigdir(q,240,.02))
    s,c=yeni(240,240); yk(c,34,52,172,124,22); c.set_source_rgba(*h('2B2A4C')); c.fill(); yk(c,48,66,144,96,12); c.set_source_rgba(*h('8FD3E8')); c.fill(); c.move_to(102,88); c.line_to(146,114); c.line_to(102,140); c.close_path(); c.set_source_rgba(1,1,1,1); c.set_line_width(8); c.set_line_join(cairo.LINE_JOIN_ROUND); c.stroke_preserve(); c.fill(); yk(c,84,184,72,14,7); c.set_source_rgba(*h('2B2A4C')); c.fill()
    c.arc(120,116,98,0,7); c.set_line_width(20); c.set_source_rgba(*h('E8503A')); c.stroke(); c.move_to(51,47); c.line_to(189,185); c.stroke(); kaydet(dizi(s),'ic_reklamsiz',240,240)
portreler(); import shutil; shutil.copy('/home/claude/pati/PatiVapuru/Assets/Pati/Resources/Art/dsco_logo.png',CIK+'dsco_logo.png'); print(len(os.listdir(CIK)),'gorsel')
