"""Vizir gorselleri: sayfalari keser + arayuz parcalarini cizer. python3 tools/art/yap.py <kaynak_klasor>"""
import sys,os,math
import numpy as np, cv2, cairocffi as cairo
from PIL import Image
from scipy import ndimage as ndi
S=sys.argv[1]; H=os.path.dirname(os.path.abspath(__file__)); V=H+'/../../Vizir/Assets/Vizir'; O=V+'/Resources/Art'
for d in (O,V+'/Icon',V+'/Marka'): os.makedirs(d,exist_ok=True)
def kes(f,c,r,names,size,pad=4,onek=''):
    a=np.array(Image.open(f'{S}/{f}.png').convert('RGBA')); h,w=a.shape[:2]; lab,n=ndi.label(a[...,3]>20); sl=ndi.find_objects(lab)
    cells={}
    for k,s in enumerate(sl,1):
        if (lab[s]==k).sum()<30: continue
        cy=(s[0].start+s[0].stop)/2; cx=(s[1].start+s[1].stop)/2; cells.setdefault((min(r-1,int(cy//(h/r))),min(c-1,int(cx//(w/c)))),[]).append(k)
    for i,nm in enumerate(names):
        ids=cells[(i//c,i%c)]; m=np.isin(lab,ids); m2=ndi.binary_dilation(m,iterations=2); ys,xs=np.where(m); p=a.copy(); p[...,3]=np.where(m2,p[...,3],0); p=p[max(0,ys.min()-1):ys.max()+2,max(0,xs.min()-1):xs.max()+2]
        im=Image.fromarray(p); s=(size-2*pad)/max(im.size); im=im.resize((round(im.width*s),round(im.height*s)),Image.LANCZOS); t=Image.new('RGBA',(size,size)); t.paste(im,((size-im.width)//2,(size-im.height)//2)); t.save(f'{O}/{onek}{nm}.png')
kes('ari',3,2,['uc','sevinc','dusun','uzgun','selam','kavanoz'],512,onek='ari_')
kes('cicek',4,4,['papatya','lavanta','ihlamur','kekik','aycicegi','kestane','akasya','gelincik','yonca','peygamber','kadife','kiraz','portakal','menekse','hibiskus','unutmabeni'],256,onek='c_')
kes('ikon1',4,3,['bal','geri','ipucu','joker','kanat','kavanoz','kovan','gonca','yildiz','yildiz0','dukkan','defter'],256,onek='ic_')
kes('ikon2',4,3,['ayar','kilit','video','hediye','muzik','ses','titresim','dil','bal1','bal2','bal3','tac'],256,onek='ic_')
kes('koy',5,3,[str(i) for i in range(15)],300,onek='ev_')
kes('ek',3,3,['ic_mektup','ic_mektup2','ic_zambak','ic_ciy','ari_kralice','ic_nisan','ic_koy','ic_arsa','ic_petek3'],300)
# gece cicegi (aksamsefasi): kapali = goncanin mor tonu
def renkle(src,dst,kay,doy=1.0):
    a=np.array(Image.open(f'{O}/{src}.png').convert('RGBA')); h=cv2.cvtColor(a[...,:3],cv2.COLOR_RGB2HSV).astype(np.int32); pem=((h[...,0]>150)|(h[...,0]<12))&(h[...,1]>40)&(h[...,2]>120); h[...,0]=np.where(pem,(h[...,0]+kay)%180,h[...,0]); h[...,1]=np.where(pem,np.minimum(255,h[...,1]*doy),h[...,1]); a[...,:3]=cv2.cvtColor(h.astype(np.uint8),cv2.COLOR_HSV2RGB); Image.fromarray(a).save(f'{O}/{dst}.png')
renkle('ic_gonca','ic_gece0',-38,1.5)
for l in 'tr','en':
    im=Image.open(f'{S}/logo_{l}.png').convert('RGBA'); im=im.crop(im.getchannel('A').point(lambda v:255 if v>16 else 0).getbbox()); im.thumbnail((900,900),Image.LANCZOS); im.save(f'{O}/logo_{l}.png')
for i in range(1,7):
    im=Image.open(f'{S}/bg{i}.png').convert('RGB'); im.resize((1080,1920),Image.LANCZOS).save(f'{O}/bg_{i}.jpg',quality=90)
Image.open(f'{S}/bg_ev.png').convert('RGB').resize((1080,1920),Image.LANCZOS).save(f'{O}/bg_ev.jpg',quality=90)
Image.open(f'{S}/ikon.png').convert('RGB').resize((1024,1024),Image.LANCZOS).save(V+'/Icon/app_icon_1024.png')
# ---- cizilen parcalar ----
BR=(0.29,0.16,0.07)
def yuzey(w,h):
    s=cairo.ImageSurface(cairo.FORMAT_ARGB32,w,h); return s,cairo.Context(s)
def kaydet(s,nm):
    w,h=s.get_width(),s.get_height(); a=np.frombuffer(bytes(s.get_data()),np.uint8).reshape(h,w,4).copy(); al=a[...,3:4].astype(float); c=np.where(al>0,a[...,:3]*255.0/np.maximum(al,1),0).clip(0,255).astype(np.uint8)
    # saydam kenarlarin rengi: komsu renkle doldur (kenar kararmasin)
    out=np.dstack([c[...,::-1],a[...,3]]); m=a[...,3]==0
    if m.any() and (~m).any():
        idx=ndi.distance_transform_edt(m,return_distances=False,return_indices=True); out[...,:3]=out[idx[0],idx[1],:3]
    Image.fromarray(out).save(f'{O}/{nm}.png')
def altigen(c,cx,cy,R,rr):
    P=[(cx+R*math.sin(math.radians(60*i)),cy-R*math.cos(math.radians(60*i))) for i in range(6)]
    c.new_path()
    for i in range(6):
        p0,p1,p2=P[i-1],P[i],P[(i+1)%6]
        def y(a,b,d): L=math.dist(a,b); return (a[0]+(b[0]-a[0])*d/L,a[1]+(b[1]-a[1])*d/L)
        a=y(p1,p0,rr); b=y(p1,p2,rr)
        c.line_to(*a) if i else c.move_to(*a)
        c.curve_to(a[0]+(p1[0]-a[0])*.6,a[1]+(p1[1]-a[1])*.6,b[0]+(p1[0]-b[0])*.6,b[1]+(p1[1]-b[1])*.6,*b)
    c.close_path()
def grad(y0,y1,*st):
    g=cairo.LinearGradient(0,y0,0,y1)
    for o,(r,gg,b) in st: g.add_color_stop_rgb(o,r,gg,b)
    return g
hx=lambda s:tuple(int(s[i:i+2],16)/255 for i in (0,2,4))
def hexkaro(nm,ust,alt,dudak,ic=None,cizgi=BR,parla=.55):
    s,c=yuzey(224,256); cx,cy,R=112,122,112
    altigen(c,cx,cy+8,R,26); c.set_source_rgb(*cizgi); c.fill(); altigen(c,cx,cy-1,R,26); c.fill()
    altigen(c,cx,cy+7,R-7,23); c.set_source_rgb(*dudak); c.fill()
    altigen(c,cx,cy-1,R-7,23); c.set_source(grad(cy-R,cy+R,(0,ust),(1,alt))); c.fill()
    altigen(c,cx,cy-1,R-15,19); c.set_source_rgba(1,1,1,parla*.55); c.set_line_width(5); c.stroke()
    if ic: ic(c,cx,cy)
    kaydet(s,nm)
hexkaro('hex_bos',hx('FFF8E2'),hx('F9E3AE'),hx('D9A44A'))
hexkaro('hex_secili',hx('C9F58A'),hx('86D13C'),hx('4E9A1E'))
hexkaro('hex_ari',hx('B9ECFF'),hx('6CC8F2'),hx('2E8FC4'))
hexkaro('hex_hata',hx('FFC2B0'),hx('F58B72'),hx('C24F38'))
def balic(c,cx,cy):
    c.set_source_rgba(1,1,1,.55); c.save(); c.translate(cx-34,cy-48); c.rotate(-.5); c.scale(26,11); c.arc(0,0,1,0,2*math.pi); c.fill(); c.restore()
    c.set_source_rgba(1,1,1,.45); c.arc(cx+8,cy-62,6,0,7); c.fill()
hexkaro('hex_bal',hx('FFC93C'),hx('EE9A12'),hx('B4660A'),balic,parla=.3)
def mumic(c,cx,cy):
    c.set_line_width(5); c.set_source_rgba(.62,.38,.12,.45)
    for dx,dy in ((0,0),(-46,0),(46,0),(-23,-40),(23,-40),(-23,40),(23,40)): altigen(c,cx+dx,cy+dy-1,24,5); c.stroke()
hexkaro('hex_mum',hx('E9BE73'),hx('CF9743'),hx('9A6521'),mumic,parla=.25)
hexkaro('hex_joker',hx('FFF3A8'),hx('FFC82E'),hx('C98A10'))
hexkaro('hex_yuva',hx('F1DDB0'),hx('E5C98E'),hx('E5C98E'),parla=0)
def dugmehex(nm,ust,alt,dudak): hexkaro(nm,ust,alt,dudak,parla=.8)
dugmehex('hb_krem',hx('FFFBEF'),hx('FBE7BC'),hx('D6A65A')); dugmehex('hb_yesil',hx('B4EB6E'),hx('6CBF2E'),hx('3F8515')); dugmehex('hb_amber',hx('FFD75A'),hx('F7A81C'),hx('B96C08')); dugmehex('hb_gri',hx('EDE6DA'),hx('CFC5B4'),hx('A2967F'))
def yuvar(c,x,y,w,h,r):
    c.new_path(); c.arc(x+w-r,y+r,r,-math.pi/2,0); c.arc(x+w-r,y+h-r,r,0,math.pi/2); c.arc(x+r,y+h-r,r,math.pi/2,math.pi); c.arc(x+r,y+r,r,math.pi,1.5*math.pi); c.close_path()
def dugme(nm,ust,alt,dudak,W=160,Hh=140,r=52,cizgi=BR):
    s,c=yuzey(W,Hh); yuvar(c,1,1,W-2,Hh-2,r); c.set_source_rgb(*cizgi); c.fill(); yuvar(c,7,7,W-14,Hh-14,r-6); c.set_source_rgb(*dudak); c.fill()
    yuvar(c,7,7,W-14,Hh-26,r-6); c.set_source(grad(7,Hh-19,(0,ust),(1,alt))); c.fill()
    yuvar(c,13,13,W-26,(Hh-26)*.42,min(r-12,(Hh-26)*.21)); c.set_source_rgba(1,1,1,.28); c.fill(); kaydet(s,nm)
dugme('ui_btn_amber',hx('FFDC62'),hx('F8A91E'),hx('BC6E0A')); dugme('ui_btn_yesil',hx('B2EA6A'),hx('66BB2A'),hx('3D8214')); dugme('ui_btn_krem',hx('FFFCF1'),hx('FAE6BA'),hx('D3A253')); dugme('ui_btn_mavi',hx('A8E4FF'),hx('4DB4E8'),hx('24789F')); dugme('ui_btn_gri',hx('EFE9DE'),hx('D2C8B8'),hx('A79B85'))
def panel(nm,ust,alt,cizgi,ic,W=220,r=64):
    s,c=yuzey(W,W); yuvar(c,1,1,W-2,W-2,r); c.set_source_rgb(*cizgi); c.fill(); yuvar(c,9,9,W-18,W-18,r-8); c.set_source_rgb(*ic); c.fill(); yuvar(c,20,20,W-40,W-40,r-19); c.set_source(grad(20,W-20,(0,ust),(1,alt))); c.fill(); kaydet(s,nm)
panel('ui_panel',hx('FFF9E8'),hx('FFF1CF'),BR,hx('F6B93B')); panel('ui_kart',hx('FFFDF6'),hx('FFFAEC'),hx('D9A44A'),hx('FFFFFF'),160,44)
panel('ui_cukur',hx('F3DFB2'),hx('F6E6C2'),hx('DDBB78'),hx('EAD09A'),120,36)
s,c=yuzey(120,84); yuvar(c,1,1,118,82,41); c.set_source_rgb(*BR); c.fill(); yuvar(c,6,6,108,72,36); c.set_source(grad(6,78,(0,hx('FFFDF4')),(1,hx('FCEBC5')))); c.fill(); kaydet(s,'ui_hap')
s,c=yuzey(120,84); yuvar(c,0,0,120,84,42); c.set_source_rgb(1,1,1); c.fill(); kaydet(s,'ui_duz')
s,c=yuzey(96,56); yuvar(c,0,0,96,56,28); c.set_source_rgb(*BR); c.fill(); yuvar(c,5,5,86,46,23); c.set_source_rgb(*hx('E8CF9C')); c.fill(); kaydet(s,'ui_bar')
s,c=yuzey(80,44); yuvar(c,0,0,80,44,22); c.set_source(grad(0,44,(0,hx('FFD84F')),(1,hx('F39A12')))); c.fill(); yuvar(c,8,6,64,12,6); c.set_source_rgba(1,1,1,.45); c.fill(); kaydet(s,'ui_dolgu')
# baslik seridi: yesil yaprak serit (yatay 3 dilim)
s,c=yuzey(420,150)
for sx in (1,-1):
    c.save(); c.translate(210,0); c.scale(sx,1); c.new_path(); c.move_to(140,34); c.line_to(206,34); c.line_to(184,84); c.line_to(206,134); c.line_to(140,134); c.close_path(); c.set_source_rgb(*hx('3E7F16')); c.fill_preserve(); c.set_source_rgb(*BR); c.set_line_width(7); c.set_line_join(cairo.LINE_JOIN_ROUND); c.stroke(); c.restore()
yuvar(c,40,6,340,108,30); c.set_source(grad(6,114,(0,hx('8FD64A')),(1,hx('55A821')))); c.fill_preserve(); c.set_source_rgb(*BR); c.set_line_width(8); c.stroke(); yuvar(c,54,17,312,28,14); c.set_source_rgba(1,1,1,.25); c.fill(); kaydet(s,'ui_serit')
# basit simgeler (beyaz; boyanir)
def simge(nm,f):
    s,c=yuzey(128,128); c.set_source_rgb(1,1,1); c.set_line_width(18); c.set_line_cap(cairo.LINE_CAP_ROUND); c.set_line_join(cairo.LINE_JOIN_ROUND); f(c); kaydet(s,nm)
def _x(c): c.move_to(34,34); c.line_to(94,94); c.move_to(94,34); c.line_to(34,94); c.stroke()
def _tik(c): c.move_to(26,68); c.line_to(54,94); c.line_to(102,36); c.stroke()
def _oyna(c): c.move_to(46,30); c.line_to(98,64); c.line_to(46,98); c.close_path(); c.fill_preserve(); c.stroke()
def _yeni(c): c.arc(64,66,36,-.5,4.4); c.stroke(); c.new_path(); c.set_line_width(8); c.move_to(76,22); c.line_to(112,44); c.line_to(80,62); c.close_path(); c.fill_preserve(); c.stroke()
def _ok(c): c.move_to(76,26); c.line_to(40,64); c.line_to(76,102); c.stroke()
def _arti(c): c.move_to(64,28); c.line_to(64,100); c.move_to(28,64); c.line_to(100,64); c.stroke()
def _duraklat(c): c.move_to(46,34); c.line_to(46,94); c.move_to(82,34); c.line_to(82,94); c.stroke()
def _ev(c): c.move_to(20,66); c.line_to(64,26); c.line_to(108,66); c.stroke(); c.move_to(36,68); c.line_to(36,102); c.line_to(92,102); c.line_to(92,68); c.close_path(); c.fill_preserve(); c.stroke()
def _soru(c): c.arc(64,50,24,math.pi,.6*math.pi); c.line_to(64,82); c.stroke(); c.arc(64,106,10,0,7); c.fill()
for n,f in dict(x=_x,tik=_tik,oyna=_oyna,yeni=_yeni,ok=_ok,arti=_arti,duraklat=_duraklat,ev=_ev,soru=_soru).items(): simge('s_'+n,f)
# yumusak isik, golge, isin, tac yapragi
def radyal(nm,n,us):
    y,x=np.mgrid[0:n,0:n]; d=np.hypot(x-n/2+.5,y-n/2+.5)/(n/2); a=(np.clip(1-d,0,1)**us*255).astype(np.uint8); Image.fromarray(np.dstack([np.full((n,n,3),255,np.uint8),a])).save(f'{O}/{nm}.png')
radyal('fx_isik',256,1.6); radyal('fx_nokta',64,.7)
s,c=yuzey(512,512)
for i in range(12):
    a=math.radians(30*i); c.move_to(256,256); c.arc(256,256,256,a-.12,a+.12); c.close_path()
g=cairo.RadialGradient(256,256,20,256,256,256); g.add_color_stop_rgba(0,1,1,1,.9); g.add_color_stop_rgba(1,1,1,1,0); c.set_source(g); c.fill(); kaydet(s,'fx_isin')
s,c=yuzey(64,64); c.move_to(32,4); c.curve_to(62,18,54,50,32,60); c.curve_to(10,50,2,18,32,4); c.set_source_rgb(1,1,1); c.fill(); kaydet(s,'fx_yaprak')
s,c=yuzey(64,64); c.set_source_rgb(1,1,1); c.paint(); kaydet(s,'px')
k=np.zeros((160,160),np.uint8); cv2.rectangle(k,(48,48),(112,112),255,-1); k=cv2.GaussianBlur(k,(0,0),14); Image.fromarray(np.dstack([np.zeros((160,160,3),np.uint8),k])).save(f'{O}/ui_golge.png')
# acilis: ev zemini + logo yok; D&S amblemi
import shutil
shutil.copy(H+'/dsco_amblem.png',V+'/Marka/dsco_amblem.png')
bg=Image.open(f'{O}/bg_ev.jpg').convert('RGBA')
am=Image.open(V+'/Marka/dsco_amblem.png').convert('RGBA'); print('amblem',am.size)
for l in ('tr',):
    b=bg.copy(); lo=Image.open(f'{O}/logo_{l}.png'); lo=lo.resize((800,int(800*lo.height/lo.width)),Image.LANCZOS); b.alpha_composite(lo,(140,260)); a=Image.open(f'{O}/ari_uc.png').resize((520,520),Image.LANCZOS); b.alpha_composite(a,(290,830)); m=am.copy(); m.thumbnail((150,150),Image.LANCZOS); b.alpha_composite(m,((1080-m.width)//2,1700)); b.convert('RGB').save(f'{O}/acilis_tam.png')
print(len(os.listdir(O)),'gorsel')
