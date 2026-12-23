# Emaye tabela uslubunda arayuz parcalari (cairo). Cikti dogrudan Resources/Art
import cairocffi as cairo, math, sys, numpy as np, cv2
from PIL import Image
CIK='/home/claude/pati/PatiVapuru/Assets/Pati/Resources/Art/'
def h(s,a=1): return tuple(int(s[i:i+2],16)/255 for i in (0,2,4))+(a,)
def yeni(w,hh,ol=2): s=cairo.ImageSurface(cairo.FORMAT_ARGB32,w*ol,hh*ol); c=cairo.Context(s); c.scale(ol,ol); return s,c
def kaydet(s,ad,w=None,hh=None):
    a=np.ndarray((s.get_height(),s.get_width(),4),np.uint8,bytes(s.get_data())).astype(np.float32); al=a[...,3:4]; rgb=np.where(al>0,a[...,:3]*255/np.maximum(al,1),0); im=Image.fromarray(np.concatenate([rgb[...,::-1],al],-1).clip(0,255).astype(np.uint8),'RGBA')
    if w: im=im.resize((w,hh),Image.LANCZOS)
    # saydam kenar rengi: komsu renk tasir (dogrusal suzmede koyu hale olmasin)
    b=np.array(im); m=(b[...,3]==0).astype(np.uint8)
    if m.any() and not m.all(): f=cv2.inpaint(b[...,:3].copy(),cv2.dilate(m,np.ones((3,3),np.uint8))*0+m,3,cv2.INPAINT_TELEA) if b.shape[0]*b.shape[1]<90000 else None; 
    else: f=None
    if f is not None: b[...,:3]=np.where(m[...,None]>0,f,b[...,:3])
    Image.fromarray(b,'RGBA').save(CIK+ad+'.png'); print(ad,im.size)
def yk(c,x,y,w,hh,r):
    r=min(r,w/2,hh/2); c.new_sub_path(); c.arc(x+w-r,y+r,r,-math.pi/2,0); c.arc(x+w-r,y+hh-r,r,0,math.pi/2); c.arc(x+r,y+hh-r,r,math.pi/2,math.pi); c.arc(x+r,y+r,r,math.pi,1.5*math.pi); c.close_path()
def dolgu(c,y0,y1,*rk):
    g=cairo.LinearGradient(0,y0,0,y1); 
    for t,k in rk: g.add_color_stop_rgba(t,*k)
    c.set_source(g)
def koyu(s,k): r,g,b,_=h(s); return (r*k,g*k,b*k,1)
def acik(s,k): r,g,b,_=h(s); return (r+(1-r)*k,g+(1-g)*k,b+(1-b)*k,1)
RK=dict(kirmizi='E8483F',lacivert='1D4A86',turkuaz='16A7B8',sari='FFC52E',krem='FFF4DC',gri='B9C6D8',yesil='43B94B')
def dugme(ad,ren,w,hh,r,al=12,kenar='FFFFFF'):   # emaye levha: alt kalinlik, beyaz kenar, ince ic cizgi, ust parilti
    s,c=yeni(w,hh); yk(c,3,3+al,w-6,hh-6-al,r); c.set_source_rgba(*koyu(ren,.55)); c.fill(); g=hh-6-al
    yk(c,3,3,w-6,g,r); c.set_source_rgba(*h(kenar)) if ren not in ('FFF4DC',) else c.set_source_rgba(*h('14315C')); c.fill()
    yk(c,9,9,w-18,g-12,r-6); dolgu(c,9,g,(0,acik(ren,.22)),(.5,h(ren)),(1,koyu(ren,.90))); c.fill()
    yk(c,15,15,w-30,g-24,r-11); c.set_line_width(2.5); c.set_source_rgba(*(h('14315C',.16) if ren in('FFF4DC','FFC52E','B9C6D8') else h('FFFFFF',.28))); c.stroke()
    c.save(); yk(c,9,9,w-18,g-12,r-6); c.clip(); c.rectangle(0,9,w,(g-12)*.44); dolgu(c,9,9+(g-12)*.44,(0,(1,1,1,.34)),(1,(1,1,1,.05))); c.fill(); c.restore(); kaydet(s,ad,w,hh)
for k,v in RK.items(): dugme('ui_btn_'+k,v,152,152,40)
def yuvarlak(ad,ren,b=160,al=9):
    s,c=yeni(b,b); R=b/2-4-al/2; cx=b/2; cy=b/2-al/2; c.arc(cx,cy+al,R,0,7); c.set_source_rgba(*koyu(ren,.55)); c.fill(); c.arc(cx,cy,R,0,7); c.set_source_rgba(*(h('14315C') if ren=='FFF4DC' else h('FFFFFF'))); c.fill()
    c.arc(cx,cy,R-7,0,7); dolgu(c,cy-R,cy+R,(0,acik(ren,.22)),(.5,h(ren)),(1,koyu(ren,.9))); c.fill(); c.arc(cx,cy,R-13,0,7); c.set_line_width(2.5); c.set_source_rgba(*(h('14315C',.16) if ren in('FFF4DC','FFC52E','B9C6D8') else h('FFFFFF',.28))); c.stroke()
    c.save(); c.arc(cx,cy,R-7,0,7); c.clip(); c.scale(1,.62); c.arc(cx,(cy-R*.42)/.62,R*.86,0,7); dolgu(c,(cy-R)/.62,cy/.62,(0,(1,1,1,.36)),(1,(1,1,1,.02))); c.fill(); c.restore(); kaydet(s,ad,b,b)
for k,v in RK.items(): yuvarlak('yb_'+k,v)
def percin(c,x,y,r=6): c.arc(x,y+1.5,r,0,7); c.set_source_rgba(*h('0C2146',.35)); c.fill(); c.arc(x,y,r,0,7); dolgu(c,y-r,y+r,(0,h('FFE9A8')),(1,h('D99A1C'))); c.fill(); c.arc(x-r*.3,y-r*.35,r*.3,0,7); c.set_source_rgba(1,1,1,.8); c.fill()
def panel():
    w=240; s,c=yeni(w,w); yk(c,4,14,w-8,w-18,46); c.set_source_rgba(*h('0A1D3D')); c.fill(); yk(c,4,4,w-8,w-20,46); dolgu(c,4,w-16,(0,h('2A5B9B')),(1,h('173B72'))); c.fill()
    yk(c,9,9,w-18,w-30,41); c.set_line_width(2.5); c.set_source_rgba(1,1,1,.35); c.stroke(); yk(c,19,19,w-38,w-50,32); c.set_source_rgba(*h('FFFFFF')); c.fill(); yk(c,24,24,w-48,w-60,27); dolgu(c,24,w-40,(0,h('FFFAEC')),(1,h('FFEFCF'))); c.fill()
    yk(c,33,33,w-66,w-78,19); c.set_line_width(2.5); c.set_source_rgba(*h('E9CF9C',.8)); c.stroke(); kaydet(s,'ui_panel',w,w)
panel()
def kart(ad,ren,kenar,w=140,r=30,ic=None):
    s,c=yeni(w,w); yk(c,3,8,w-6,w-11,r); c.set_source_rgba(*h('14315C',.16)); c.fill(); yk(c,3,3,w-6,w-12,r); c.set_source_rgba(*h(kenar)); c.fill(); yk(c,7,7,w-14,w-20,r-4); dolgu(c,7,w-13,(0,h(ren)),(1,h(ic or ren))); c.fill(); kaydet(s,ad,w,w)
kart('ui_kart','FFFFFF','F0D9A8',ic='FFFDF6'); kart('ui_kart_mavi','2F69B0','14315C',ic='1B4886')
def cukur():
    w=120; s,c=yeni(w,w); yk(c,3,3,w-6,w-6,34); c.set_source_rgba(*h('E6CB95')); c.fill(); yk(c,6,9,w-12,w-14,31); c.set_source_rgba(*h('FFF6E0')); c.fill(); kaydet(s,'ui_cukur',w,w)
cukur()
def hap():
    w,hh=140,96; s,c=yeni(w,hh); yk(c,3,8,w-6,hh-11,40); c.set_source_rgba(*h('0A1D3D')); c.fill(); yk(c,3,3,w-6,hh-11,40); c.set_source_rgba(*h('14315C')); c.fill(); yk(c,9,9,w-18,hh-23,34); dolgu(c,9,hh-14,(0,h('FFFFFF')),(1,h('FFF1D2'))); c.fill(); kaydet(s,'ui_hap',w,hh)
hap()
def can():
    b=128; s,c=yeni(b,b); c.arc(b/2,b/2+4,b/2-5,0,7); c.set_source_rgba(*h('0A1D3D')); c.fill(); c.arc(b/2,b/2-1,b/2-5,0,7); c.set_source_rgba(*h('14315C')); c.fill(); c.arc(b/2,b/2-1,b/2-14,0,7); dolgu(c,10,b-10,(0,h('FFFFFF')),(1,h('FFF1D2'))); c.fill(); kaydet(s,'ui_can',b,b)
can()
def tabela(ad,ren,w=240,hh=150):
    s,c=yeni(w,hh); yk(c,3,13,w-6,hh-16,34); c.set_source_rgba(*koyu(ren,.5)); c.fill(); yk(c,3,3,w-6,hh-16,34); c.set_source_rgba(1,1,1,1); c.fill(); yk(c,10,10,w-20,hh-30,27); dolgu(c,10,hh-20,(0,acik(ren,.16)),(.55,h(ren)),(1,koyu(ren,.88))); c.fill(); yk(c,17,17,w-34,hh-44,21); c.set_line_width(3); c.set_source_rgba(*(h('14315C',.5) if ren=='FFC52E' else (1,1,1,.75))); c.stroke()
    c.save(); yk(c,10,10,w-20,hh-30,27); c.clip(); c.rectangle(0,10,w,(hh-30)*.42); dolgu(c,10,10+(hh-30)*.42,(0,(1,1,1,.26)),(1,(1,1,1,.03))); c.fill(); c.restore()
    for x in (31,w-31): percin(c,x,hh/2-5,6.5)
    kaydet(s,ad,w,hh)
tabela('ui_tabela','1D4A86'); tabela('ui_tabela_kirmizi','E8483F'); tabela('ui_tabela_sari','FFC52E')
def zincir():
    w,hh=40,98; s,c=yeni(w,hh,3)
    for i in range(4):
        y=14+i*23.5; dar=i%2
        for lw,k in ((9,'0C2146'),(5.5,'E9B13A'),(1.6,'FFF0BE')):
            c.set_line_width(lw); c.set_source_rgba(*h(k)); yk(c,w/2-(3.2 if dar else 8.5),y-14.5,6.4 if dar else 17,29,8.5); c.stroke()
    kaydet(s,'ui_zincir',w,hh)
zincir()
def bar():
    w,hh=90,60; s,c=yeni(w,hh); yk(c,2,2,w-4,hh-4,28); c.set_source_rgba(*h('14315C')); c.fill(); yk(c,6,7,w-12,hh-12,24); c.set_source_rgba(*h('CFDDEE')); c.fill(); kaydet(s,'ui_bar',w,hh)
    for ad,r in (('ui_dolgu','FFC52E'),('ui_dolgu_yesil','55C95A')):
        w2,h2=70,46; s,c=yeni(w2,h2); yk(c,1,1,w2-2,h2-2,22); dolgu(c,1,h2,(0,acik(r,.35)),(.45,h(r)),(1,koyu(r,.86))); c.fill(); yk(c,9,6,w2-18,9,4.5); c.set_source_rgba(1,1,1,.55); c.fill(); kaydet(s,ad,w2,h2)
bar()
def kare(ad,ren):
    w=190;hh=178; s,c=yeni(w,hh); al=11; yk(c,3,3+al,w-6,hh-6-al,40); c.set_source_rgba(*koyu(ren,.5)); c.fill(); g=hh-6-al; yk(c,3,3,w-6,g,40); c.set_source_rgba(1,1,1,1); c.fill(); yk(c,10,10,w-20,g-14,33); dolgu(c,10,g,(0,acik(ren,.25)),(.6,h(ren)),(1,koyu(ren,.86))); c.fill()
    c.save(); yk(c,10,10,w-20,g-14,33); c.clip(); gr=cairo.RadialGradient(w/2,g*.45,4,w/2,g*.45,w*.5); gr.add_color_stop_rgba(0,1,1,1,.36); gr.add_color_stop_rgba(1,1,1,1,0); c.set_source(gr); c.paint(); c.restore(); kaydet(s,ad,w,hh)
kare('ui_kare_lacivert','2F6BB5'); kare('ui_kare_sari','FFC52E'); kare('ui_kare_gri','9FB0C8')
def anahtar():
    for ad,r in (('acik','43B94B'),('kapali','AEBCD0')):
        w,hh=130,70; s,c=yeni(w,hh); yk(c,2,2,w-4,hh-4,33); c.set_source_rgba(*koyu(r,.7)); c.fill(); yk(c,5,6,w-10,hh-11,29); c.set_source_rgba(*h(r)); c.fill(); kaydet(s,'ui_anahtar_'+ad,w,hh)
    b=80; s,c=yeni(b,b); c.arc(b/2,b/2+3,b/2-6,0,7); c.set_source_rgba(*h('14315C',.4)); c.fill(); c.arc(b/2,b/2-1,b/2-6,0,7); dolgu(c,5,b-6,(0,h('FFFFFF')),(1,h('FFF0D0'))); c.fill(); kaydet(s,'ui_topuz',b,b)
    for ad,r,k in (('ui_nokta','0C2146','5E82B8'),('ui_nokta_dolu','FFFFFF','FFC52E')): b=48; s,c=yeni(b,b); c.arc(24,24,20,0,7); c.set_source_rgba(*h(r)); c.fill(); c.arc(24,24,14,0,7); c.set_source_rgba(*h(k)); c.fill(); kaydet(s,ad,b,b)
anahtar()
def fiyat(ad,zem,ken):
    w,hh=176,204; s,c=yeni(w,hh)
    def sekil(d): yk(c,4+d,4+d,w-8-2*d,170-2*d,34-d); 
    c.move_to(w/2-20,168); c.line_to(w/2,198); c.line_to(w/2+20,168); c.close_path(); c.set_source_rgba(*h(ken)); c.fill(); sekil(0); c.set_source_rgba(*h(ken)); c.fill(); sekil(7); c.set_source_rgba(*h('FFFFFF')); c.fill()
    c.save(); sekil(7); c.clip(); c.rectangle(0,120,w,60); c.set_source_rgba(*h(zem)); c.fill(); c.restore(); kaydet(s,ad,w,hh)
fiyat('ui_fiyat','FFE9BE','14315C'); fiyat('ui_fiyat_yesil','43B94B','1E7A2B')
def golge():
    w=240; a=np.zeros((w,w),np.float32); cv2.rectangle(a,(66,66),(174,174),1,-1); a=cv2.GaussianBlur(a,(0,0),20); a=a/a.max(); im=np.zeros((w,w,4),np.uint8); im[...,:3]=(7,20,45); im[...,3]=(a*200).astype(np.uint8); Image.fromarray(im,'RGBA').save(CIK+'ui_golge.png')
    w=512; yy,xx=np.mgrid[0:w,0:w]; x=(xx-w/2+.5)/(w/2); y=(yy-w/2+.5)/(w/2); r=np.hypot(x,y); t=np.arctan2(y,x); d=np.clip((np.cos(t*12)+.12)*r*18,0,1)*np.clip(1-r,0,1)**.8*np.clip(r*5-.35,0,1); im=np.zeros((w,w,4),np.uint8); im[...,:3]=(255,236,160); im[...,3]=(d*190).astype(np.uint8); Image.fromarray(im,'RGBA').save(CIK+'ui_isin.png')
    w=160; yy,xx=np.mgrid[0:w,0:w]; x=np.minimum(xx,w-1-xx)/60; y=np.minimum(yy,w-1-yy)/60; k=np.clip(1-np.minimum(x,y),0,1)**1.6; k2=1-(1-np.clip(1-x,0,1)**1.8)*(1-np.clip(1-y,0,1)**1.8); im=np.zeros((w,w,4),np.uint8); im[...,:3]=(240,50,50); im[...,3]=(k2*205).astype(np.uint8); Image.fromarray(im,'RGBA').save(CIK+'ui_tehlike.png'); Image.new('RGBA',(8,8),(255,)*4).save(CIK+'px.png')
golge()
# ---- beyaz glifler (128) ----
def glif(ad,f,b=128): s,c=yeni(b,b,4); c.scale(b/100,b/100); c.set_source_rgba(1,1,1,1); c.set_line_cap(cairo.LINE_CAP_ROUND); c.set_line_join(cairo.LINE_JOIN_ROUND); c.set_line_width(12); f(c); kaydet(s,ad,b,b)
def cz(c,*p,kap=False,dol=False,lw=None):
    if lw: c.set_line_width(lw)
    c.move_to(*p[0]); [c.line_to(*q) for q in p[1:]]
    if kap: c.close_path()
    if dol: c.fill_preserve(); c.stroke()
    else: c.stroke()
glif('s_dur',lambda c:(yk(c,24,18,18,64,7),c.fill(),yk(c,58,18,18,64,7),c.fill())); glif('s_x',lambda c:(cz(c,(24,24),(76,76),lw=17),cz(c,(76,24),(24,76)))); glif('s_arti',lambda c:(cz(c,(50,18),(50,82),lw=20),cz(c,(18,50),(82,50)))); glif('s_tik',lambda c:cz(c,(18,53),(40,75),(82,28),lw=17)); glif('s_oynat',lambda c:cz(c,(34,22),(80,50),(34,78),kap=True,dol=True,lw=12)); glif('s_ok',lambda c:cz(c,(36,20),(68,50),(36,80),lw=17)); glif('s_geri',lambda c:cz(c,(64,20),(32,50),(64,80),lw=17))
def ev_(c): cz(c,(14,50),(50,18),(86,50),lw=12); yk(c,25,46,50,38,6); c.fill(); c.set_operator(cairo.OPERATOR_CLEAR); yk(c,42,58,16,28,5); c.fill(); c.set_operator(cairo.OPERATOR_OVER)
glif('s_ev',ev_)
def yen(c): c.set_line_width(13); c.arc(50,52,28,-.35,4.55); c.stroke(); c.save(); c.translate(50+28*math.cos(4.55),52+28*math.sin(4.55)); c.rotate(4.55+math.pi/2); cz(c,(-3,-13),(17,0),(-3,13),kap=True,dol=True,lw=5); c.restore()
glif('s_yenile',yen)
def ayar(c):
    for i in range(8): c.save(); c.translate(50,50); c.rotate(i*math.pi/4); yk(c,-9,-42,18,20,5); c.fill(); c.restore()
    c.arc(50,50,30,0,7); c.fill(); c.set_operator(cairo.OPERATOR_CLEAR); c.arc(50,50,13,0,7); c.fill(); c.set_operator(cairo.OPERATOR_OVER)
glif('s_ayar',ayar)
def ses(c): cz(c,(16,40),(30,40),(48,24),(48,76),(30,60),(16,60),kap=True,dol=True,lw=6); c.set_line_width(9); c.arc(52,50,16,-.9,.9); c.stroke(); c.arc(52,50,32,-.9,.9); c.stroke()
glif('s_ses',ses)
def muz(c): c.save(); c.translate(32,74); c.scale(1,.8); c.arc(0,0,14,0,7); c.restore(); c.fill(); c.save(); c.translate(70,66); c.scale(1,.8); c.arc(0,0,14,0,7); c.restore(); c.fill(); cz(c,(42,72),(42,28),(80,20),(80,64),lw=8); cz(c,(42,34),(80,26),lw=14)
glif('s_muzik',muz)
def tit(c): yk(c,33,14,34,72,9); c.set_line_width(9); c.stroke(); [cz(c,(x,36),(x,64),lw=8) for x in (17,83)]; c.arc(50,73,4,0,7); c.fill()
glif('s_titresim',tit)
def vid(c): yk(c,8,24,84,52,15); c.fill(); c.set_operator(cairo.OPERATOR_CLEAR); cz(c,(42,38),(62,50),(42,62),kap=True,dol=True,lw=6); c.set_operator(cairo.OPERATOR_OVER)
glif('s_video',vid)
def kilit(c): c.set_line_width(11); c.arc(50,40,18,math.pi,0); c.line_to(68,52); c.move_to(32,40); c.line_to(32,52); c.stroke(); yk(c,20,46,60,42,11); c.fill(); c.set_operator(cairo.OPERATOR_CLEAR); c.arc(50,63,6.5,0,7); c.fill(); yk(c,46.5,64,7,14,3); c.fill(); c.set_operator(cairo.OPERATOR_OVER)
glif('s_kilit',kilit)
def ay_(c):
    c.arc(46,52,34,0,7); c.fill(); c.set_operator(cairo.OPERATOR_CLEAR); c.arc(62,42,29,0,7); c.fill(); c.set_operator(cairo.OPERATOR_OVER)
    for x,y,r in ((72,30,9),(84,58,6)): c.save(); c.translate(x,y); c.move_to(0,-r); [c.line_to(*q) for q in ((r*.28,-r*.28),(r,0),(r*.28,r*.28),(0,r),(-r*.28,r*.28),(-r,0),(-r*.28,-r*.28))]; c.close_path(); c.fill(); c.restore()
glif('s_ay',ay_)
def defter_(c):
    yk(c,18,12,64,76,9); c.fill(); c.set_operator(cairo.OPERATOR_CLEAR); yk(c,28,12,5,76,0.1); c.fill(); c.arc(57,42,13,0,7); c.set_line_width(5); c.stroke(); cz(c,(57,29),(57,55),lw=4); cz(c,(44,42),(70,42)); yk(c,44,68,26,6,3); c.fill(); c.set_operator(cairo.OPERATOR_OVER)
glif('s_defter',defter_)
def kap(c): c.set_source_rgba(*h('E8483F')); cz(c,(18,18),(82,82),lw=12)
glif('s_kapali',kap)
