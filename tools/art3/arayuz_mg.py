# Arayuz parcalari (cairo) -> Resources/Art. Uslup: buzdolabi notu (kagit), renkli kagit bant, yumusak plastik dugme. Golge resme dahildir.
import cairocffi as cairo, math, numpy as np, cv2, os, sys
K=os.path.dirname(os.path.abspath(__file__)); CIK=K+'/../../MisafirGeliyor/Assets/Misafir/Resources/Art/'; os.makedirs(CIK,exist_ok=True)
def h(s,a=1.): return tuple(int(s[i:i+2],16)/255 for i in (0,2,4))+(a,)
def yeni(w,hh,ol=2): s=cairo.ImageSurface(cairo.FORMAT_ARGB32,int(w*ol),int(hh*ol)); c=cairo.Context(s); c.scale(ol,ol); return s,c
def dizi(s): a=np.ndarray((s.get_height(),s.get_width(),4),np.uint8,bytes(s.get_data())).astype(np.float32)/255; return a
def kaydet(a,ad,w,hh):
    """a: onceden carpilmis BGRA float; kucult, ayir, kenar rengi tasir"""
    a=cv2.resize(a,(w,hh),interpolation=cv2.INTER_AREA); al=a[...,3:]; b=np.where(al>1e-4,a[...,:3]/np.maximum(al,1e-4),0); m=(al[...,0]<=1e-3).astype(np.uint8)
    if m.any() and not m.all(): k=cv2.blur(a[...,:3],(9,9)),cv2.blur(al,(9,9)); q=k[0]/np.maximum(k[1][...,None],1e-4); b=np.where(m[...,None]>0,np.where(k[1][...,None]>1e-4,q,b[al[...,0]>.5].mean(0)),b)
    cv2.imwrite(CIK+ad+'.png',(np.clip(np.dstack([b,al]),0,1)*255+.5).astype(np.uint8))
def golgeli(w,hh,yol,ciz,ad,gd=7,gb=7,ga=.30,ol=2,renk='4A2418'):
    s,c=yeni(w,hh,ol); yol(c); c.set_source_rgba(1,1,1,1); c.fill(); g=dizi(s)[...,3]; g=cv2.GaussianBlur(np.roll(g,int(gd*ol),0),(0,0),gb*ol)*ga; r=h(renk); G=np.dstack([g*r[2],g*r[1],g*r[0],g]); s,c=yeni(w,hh,ol); ciz(c); A=dizi(s); kaydet(A+G*(1-A[...,3:]),ad,w,hh)
def yk(c,x,y,w,hh,r):
    r=min(r,w/2,hh/2); c.new_sub_path(); c.arc(x+w-r,y+r,r,-math.pi/2,0); c.arc(x+w-r,y+hh-r,r,0,math.pi/2); c.arc(x+r,y+hh-r,r,math.pi/2,math.pi); c.arc(x+r,y+r,r,math.pi,1.5*math.pi); c.close_path()
def dolgu(c,y0,y1,*rk):
    g=cairo.LinearGradient(0,y0,0,y1)
    for t,k in rk: g.add_color_stop_rgba(t,*k)
    c.set_source(g)
def koyu(s,k): r,g,b,_=h(s); return (r*k,g*k,b*k,1)
def acik(s,k): r,g,b,_=h(s); return (r+(1-r)*k,g+(1-g)*k,b+(1-b)*k,1)
RK=dict(kirmizi='E8503A',yesil='35A67C',mavi='3C7DD9',sari='F6B432',mor='8E5BB5',krem='FFF6E4',gri='CFC6BC')
# --- dugme (9 dilim 160x160; pay 14, alt dudak 11)
def dugme(ad,ren,w=160,hh=160,r=44):
    P=14; acikmi=ren in ('FFF6E4','CFC6BC','F6B432'); yol=lambda c:yk(c,P,P,w-2*P,hh-2*P-4,r)
    def ciz(c):
        yk(c,P,P+11,w-2*P,hh-2*P-15,r); c.set_source_rgba(*(h('D9B476') if ren=='FFF6E4' else koyu(ren,.70))); c.fill(); g=hh-2*P-15; yk(c,P,P,w-2*P,g,r); dolgu(c,P,P+g,(0,acik(ren,.16)),(.5,h(ren)),(1,koyu(ren,.96))); c.fill()
        c.save(); yk(c,P,P,w-2*P,g,r); c.clip(); yk(c,P+3,P+3,w-2*P-6,g-6,r-3); c.set_line_width(5); dolgu(c,P,P+g*.55,(0,(1,1,1,.55 if not acikmi else .85)),(1,(1,1,1,0))); c.stroke(); c.restore()
    golgeli(w,hh,yol,ciz,ad,6,6,.30)
for k,v in RK.items(): dugme('ui_btn_'+k,v)
def yuvarlak(ad,ren,b=150):
    P=13; R=b/2-P-4; cx=b/2; cy=b/2-5; acikmi=ren in ('FFF6E4','CFC6BC','F6B432')
    def ciz(c):
        c.arc(cx,cy+9,R,0,7); c.set_source_rgba(*(h('D9B476') if ren=='FFF6E4' else koyu(ren,.70))); c.fill(); c.arc(cx,cy,R,0,7); dolgu(c,cy-R,cy+R,(0,acik(ren,.16)),(.5,h(ren)),(1,koyu(ren,.96))); c.fill(); c.arc(cx,cy,R-3,math.pi*1.05,math.pi*1.95); c.set_line_width(4.5); c.set_line_cap(cairo.LINE_CAP_ROUND); c.set_source_rgba(1,1,1,.45 if not acikmi else .8); c.stroke()
    golgeli(b,b,lambda c:(c.arc(cx,cy+4,R+2,0,7)),ciz,ad,6,6,.30)
for k,v in RK.items(): yuvarlak('yb_'+k,v)
# --- kare tabak: guclendirici (pay 20)
def kare(ad,ust,alt,dudak,w=232,hh=236,r=58):
    P=20
    def ciz(c):
        yk(c,P,P+12,w-2*P,hh-2*P-12,r); c.set_source_rgba(*h(dudak)); c.fill(); g=hh-2*P-14; yk(c,P,P,w-2*P,g,r); dolgu(c,P,P+g,(0,h(ust)),(1,h(alt))); c.fill(); yk(c,P+3,P+3,w-2*P-6,g-6,r-3); c.set_line_width(4); dolgu(c,P,P+g*.6,(0,(1,1,1,.95)),(1,(1,1,1,0))); c.stroke()
    golgeli(w,hh,lambda c:yk(c,P,P,w-2*P,hh-2*P,r),ciz,ad,8,9,.30)
kare('ui_kare','FFFDF6','FBE9C6','DDB97C'); kare('ui_kare_gri','EFE8DE','DDD3C6','B9AC9C'); kare('ui_kare_sari','FFE9A6','F9C64F','C98D22')
# --- sepet etiketi: ipli karton etiket (pay 16)
def etiket(ad='ui_etiket',w=250,hh=128,q=('FFFDF6','FAE8C6','DDB97C')):
    P=16
    def ciz(c):
        yk(c,P,P+8,w-2*P,hh-2*P-8,28); c.set_source_rgba(*h(q[2])); c.fill(); g=hh-2*P-8; yk(c,P,P,w-2*P,g,28); dolgu(c,P,P+g,(0,h(q[0])),(1,h(q[1]))); c.fill(); yk(c,P+7,P+7,w-2*P-14,g-14,21); c.set_line_width(3); c.set_source_rgba(*h('E3C48E')); c.set_dash([9,7]); c.stroke()
    golgeli(w,hh,lambda c:yk(c,P,P,w-2*P,hh-2*P,28),ciz,ad,6,7,.30)
etiket(); etiket('ui_etiket_yesil',q=('E9FBEF','BDEBCB','5DAE7C'))
# --- rozet
def rozet(ad,ren,b=92):
    R=b/2-12; cx=cy=b/2
    def ciz(c): c.arc(cx,cy,R,0,7); c.set_source_rgba(1,1,1,1); c.fill(); c.arc(cx,cy,R-5,0,7); dolgu(c,cy-R,cy+R,(0,acik(ren,.18)),(1,koyu(ren,.94))); c.fill()
    golgeli(b,b,lambda c:c.arc(cx,cy,R,0,7),ciz,ad,4,4,.32)
rozet('ui_rozet','E8503A'); rozet('ui_rozet_yesil','35A67C'); rozet('ui_rozet_gri','A79C90')
# --- not kagidi (bolum tabelasi) ve buyuk kagit (pencere)
def cizgiler(c,x0,x1,y0,y1,ad=30,q='8FC1DE'):
    y=y0
    while y<y1: c.move_to(x0,y); c.line_to(x1,y); y+=ad
    c.set_source_rgba(*h(q,.50)); c.set_line_width(2); c.stroke()
def not_(ad='ui_not',w=560,hh=214,sari=False):
    P=24; k=34; aci=-.028; x0,y0,x1,y1=P,P+6,w-P,hh-P-4
    def yol(c): c.translate(w/2,hh/2); c.rotate(aci); c.translate(-w/2,-hh/2); c.move_to(x0,y0); c.line_to(x1,y0); c.line_to(x1,y1-k); c.line_to(x1-k,y1); c.line_to(x0,y1); c.close_path()
    def ciz(c):
        c.save(); yol(c); dolgu(c,y0,y1,(0,h('FFFEF8' if not sari else 'FFF3BF')),(1,h('FFF2D6' if not sari else 'FFE58C'))); c.fill_preserve(); c.clip(); cizgiler(c,x0,x1,y0+34,y1,30); c.move_to(x0+34,y0); c.line_to(x0+34,y1); c.set_source_rgba(*h('F0887A',.55)); c.set_line_width(2); c.stroke(); c.restore(); c.save(); c.translate(w/2,hh/2); c.rotate(aci); c.translate(-w/2,-hh/2); c.move_to(x1,y1-k); c.line_to(x1-k,y1-k); c.line_to(x1-k,y1); c.close_path(); dolgu(c,y1-k,y1,(0,h('F6E3BC')),(1,h('DDC08A'))); c.fill(); c.restore()
    golgeli(w,hh,yol,ciz,ad,9,10,.34)
not_()
def panel(ad='ui_panel',w=220,hh=220):
    P=26
    def ciz(c):
        yk(c,P,P+7,w-2*P,hh-2*P-7,34); c.set_source_rgba(*h('DDB97C')); c.fill(); g=hh-2*P-7; yk(c,P,P,w-2*P,g,34); c.set_source_rgba(*h('FFF9EC')); c.fill(); yk(c,P+12,P+12,w-2*P-24,g-24,24); c.set_line_width(3); c.set_source_rgba(*h('EBCF9C')); c.stroke()
    golgeli(w,hh,lambda c:yk(c,P,P,w-2*P,hh-2*P,34),ciz,ad,12,12,.40)
panel()
def kart(ad,ren,kenar,w=140,r=30,ic=None):
    P=8
    def ciz(c): yk(c,P,P+5,w-2*P,w-2*P-5,r); c.set_source_rgba(*h(kenar)); c.fill(); g=w-2*P-6; yk(c,P,P,w-2*P,g,r); dolgu(c,P,P+g,(0,h(ren)),(1,h(ic or ren))); c.fill()
    golgeli(w,w,lambda c:yk(c,P,P,w-2*P,w-2*P,r),ciz,ad,3,3,.16)
kart('ui_kart','FFFFFF','EBCF9C',ic='FFFDF6'); kart('ui_kart_sari','FFF0B8','E0AE3C',ic='FFE48E'); kart('ui_kart_yesil','E2F7E6','7CC096',ic='CBEFD5')
def cukur(ad='ui_cukur',w=120):
    s,c=yeni(w,w); yk(c,3,3,w-6,w-6,30); c.set_source_rgba(*h('E3C794')); c.fill(); yk(c,5,8,w-10,w-12,28); c.set_source_rgba(*h('FBEBCB')); c.fill(); kaydet(dizi(s),ad,w,w)
cukur()
# --- kagit bant (baslik zemini, 9 dilim yatay; uclari disli)
def bant(ad,ren,w=260,hh=134):
    P=14; x0,x1,y0,y1=P,w-P,P,hh-P; n=7
    def yol(c):
        c.move_to(x0+10,y0); c.line_to(x1-10,y0)
        for i in range(n): c.line_to(x1,y0+(i+.5)*(y1-y0)/n); c.line_to(x1-10,y0+(i+1)*(y1-y0)/n)
        c.line_to(x0+10,y1)
        for i in range(n): c.line_to(x0,y1-(i+.5)*(y1-y0)/n); c.line_to(x0+10,y1-(i+1)*(y1-y0)/n)
        c.close_path()
    def ciz(c):
        yol(c); dolgu(c,y0,y1,(0,acik(ren,.12)),(1,h(ren))); c.fill_preserve(); c.clip()
        for y in (y0+11,y1-11): c.move_to(0,y); c.line_to(w,y)
        c.set_line_width(4); c.set_source_rgba(1,1,1,.34); c.stroke()
        for sx in (0,1):   # uclarda puantiye
            for i in range(3):
                for j in range(4): X=(x0+24+i*18) if sx==0 else (x1-24-i*18); c.new_sub_path(); c.arc(X+(9 if j%2 else 0)*(1 if sx==0 else -1),y0+26+j*18.5,4,0,7)
        c.set_source_rgba(1,1,1,.30); c.fill()
    golgeli(w,hh,yol,ciz,ad,5,5,.28)
for k in ('kirmizi','yesil','mavi','mor'): bant('ui_bant_'+k,RK[k])
def hap(ad,ren,w=150,hh=96):
    P=12
    def ciz(c): yk(c,P,P,w-2*P,hh-2*P,60); dolgu(c,P,hh-P,(0,acik(ren,.10)),(1,h(ren))); c.fill()
    golgeli(w,hh,lambda c:yk(c,P,P,w-2*P,hh-2*P,60),ciz,ad,4,5,.28)
hap('ui_hap','2B2A4C'); hap('ui_hap_krem','FFF6E4')
# --- konusma balonu (9 dilim) + kuyruk
def balon():
    w=170; P=16; golgeli(w,w,lambda c:yk(c,P,P,w-2*P,w-2*P,44),lambda c:(yk(c,P,P,w-2*P,w-2*P,44),c.set_source_rgba(*h('FFFFFF')),c.fill()),'ui_balon',6,8,.30)
    s,c=yeni(80,64); c.move_to(8,0); c.curve_to(20,30,26,46,18,62); c.curve_to(44,52,62,30,72,0); c.close_path(); c.set_source_rgba(1,1,1,1); c.fill(); kaydet(dizi(s),'ui_balon_kuyruk',80,64)
balon()
# --- kapi deligi: krem cerceve, ilerleme halkasi, cam parlamasi
def delik(b=332):
    m=b/2; R=122; s_=lambda c:c.arc(m,m,R+21,0,7)
    def ciz(c):
        c.arc(m,m,R+21,0,7); dolgu(c,m-R,m+R,(0,h('FFFCF2')),(1,h('E9D09E'))); c.fill(); c.arc(m,m,R+9.5,0,7); c.set_line_width(15); c.set_source_rgba(*h('DDBE86')); c.stroke()
    golgeli(b,b,s_,ciz,'ui_delik',9,10,.36); s,c=yeni(b,b); c.arc(m,m,R+9.5,0,7); c.set_line_width(15); c.set_source_rgba(1,1,1,1); c.stroke(); kaydet(dizi(s),'ui_halka',b,b)
    s,c=yeni(b,b); c.arc(m,m,R,0,7); c.set_line_width(5); c.set_source_rgba(*h('7A5A34',.9)); c.stroke(); kaydet(dizi(s),'ui_delik_kenar',b,b)
delik()
# --- basit simgeler (beyaz, boyanir)
def simge(ad,f,b=128):
    s,c=yeni(b,b); c.scale(b/100,b/100); c.set_source_rgba(1,1,1,1); c.set_line_cap(cairo.LINE_CAP_ROUND); c.set_line_join(cairo.LINE_JOIN_ROUND); f(c); kaydet(dizi(s),ad,b,b)
def s_dur(c): yk(c,24,18,19,64,8); yk(c,57,18,19,64,8); c.fill()
def s_x(c): c.set_line_width(17); c.move_to(27,27); c.line_to(73,73); c.move_to(73,27); c.line_to(27,73); c.stroke()
def s_ok(c): c.set_line_width(16); c.move_to(20,52); c.line_to(42,73); c.line_to(80,29); c.stroke()
def s_oyna(c): c.move_to(33,22); c.line_to(76,50); c.line_to(33,78); c.close_path(); c.set_line_width(12); c.stroke_preserve(); c.fill()
def s_ayar(c):
    for i in range(8): c.save(); c.translate(50,50); c.rotate(i*math.pi/4); yk(c,-9,-44,18,24,6); c.fill(); c.restore()
    c.arc(50,50,31,0,7); c.fill(); c.set_operator(cairo.OPERATOR_CLEAR); c.arc(50,50,13,0,7); c.fill(); c.set_operator(cairo.OPERATOR_OVER)
def s_kilit(c): yk(c,22,44,56,42,11); c.fill(); c.set_line_width(11); c.move_to(34,46); c.line_to(34,33); c.arc(50,33,16,math.pi,0); c.line_to(66,46); c.stroke()
def s_ses(c): c.move_to(16,40); c.line_to(32,40); c.line_to(52,22); c.line_to(52,78); c.line_to(32,60); c.line_to(16,60); c.close_path(); c.set_line_width(7); c.stroke_preserve(); c.fill(); c.set_line_width(8); c.arc(54,50,16,-.9,.9); c.stroke(); c.arc(54,50,31,-.9,.9); c.stroke()
def s_nota(c): c.arc(32,72,13,0,7); c.fill(); c.arc(70,64,13,0,7); c.fill(); c.set_line_width(8); c.move_to(41,72); c.line_to(41,26); c.line_to(79,18); c.line_to(79,64); c.stroke(); c.set_line_width(12); c.move_to(42,30); c.line_to(78,22); c.stroke()
def s_titresim(c): yk(c,33,14,34,72,9); c.set_line_width(8); c.stroke(); c.move_to(18,34); c.line_to(18,66); c.move_to(82,34); c.line_to(82,66); c.stroke()
def s_zil(c): c.move_to(20,70); c.curve_to(32,60,26,24,50,22); c.curve_to(74,24,68,60,80,70); c.close_path(); c.set_line_width(7); c.stroke_preserve(); c.fill(); c.arc(50,80,9,0,7); c.fill(); c.arc(50,17,6,0,7); c.fill()
def s_dunya(c): c.set_line_width(7); c.arc(50,50,36,0,7); c.stroke(); c.save(); c.translate(50,50); c.scale(.45,1); c.arc(0,0,36,0,7); c.restore(); c.stroke(); c.move_to(14,50); c.line_to(86,50); c.stroke()
def s_yenile(c): c.set_line_width(12); c.arc(50,52,27,-.2,4.4); c.stroke(); c.move_to(62,12); c.line_to(66,34); c.line_to(44,36); c.close_path(); c.set_line_width(6); c.stroke_preserve(); c.fill()
def s_ev(c): c.move_to(50,16); c.line_to(86,48); c.line_to(76,48); c.line_to(76,84); c.line_to(24,84); c.line_to(24,48); c.line_to(14,48); c.close_path(); c.set_line_width(7); c.stroke_preserve(); c.fill(); c.set_operator(cairo.OPERATOR_CLEAR); yk(c,42,58,16,28,4); c.fill(); c.set_operator(cairo.OPERATOR_OVER)
def s_video(c): yk(c,14,24,72,52,13); c.set_line_width(8); c.stroke(); c.move_to(43,38); c.line_to(63,50); c.line_to(43,62); c.close_path(); c.set_line_width(5); c.stroke_preserve(); c.fill()
def s_kapi(c): yk(c,28,12,44,76,5); c.set_line_width(8); c.stroke(); c.arc(60,52,5,0,7); c.fill()
def s_kart(c): yk(c,14,24,72,54,10); c.set_line_width(8); c.stroke(); c.move_to(16,42); c.line_to(84,42); c.set_line_width(10); c.stroke()
def s_arti(c): c.set_line_width(18); c.move_to(50,24); c.line_to(50,76); c.move_to(24,50); c.line_to(76,50); c.stroke()
def s_goz(c): c.move_to(10,50); c.curve_to(28,22,72,22,90,50); c.curve_to(72,78,28,78,10,50); c.close_path(); c.set_line_width(7); c.stroke(); c.arc(50,50,13,0,7); c.fill()
def s_hareket(c): c.set_line_width(8); c.move_to(14,34); c.line_to(58,34); c.arc(58,24,10,math.pi/2,-math.pi*1.1); c.stroke(); c.move_to(14,52); c.line_to(76,52); c.stroke(); c.move_to(26,70); c.line_to(60,70); c.stroke()
for f in (s_dur,s_x,s_ok,s_oyna,s_ayar,s_kilit,s_ses,s_nota,s_titresim,s_zil,s_dunya,s_yenile,s_ev,s_video,s_kapi,s_kart,s_arti,s_goz,s_hareket): simge(f.__name__,f)
cv2.imwrite(CIK+'px.png',np.full((8,8,4),255,np.uint8))
# --- miknatis (kirmizi top), tehlike cercevesi, golge, ok/el
def miknatis(b=72):
    m=b/2
    def ciz(c): c.arc(m,m,24,0,7); g=cairo.RadialGradient(m-8,m-10,3,m,m,26); g.add_color_stop_rgba(0,*h('FF9A82')); g.add_color_stop_rgba(.4,*h('F0553C')); g.add_color_stop_rgba(1,*h('B9301C')); c.set_source(g); c.fill(); c.arc(m-8,m-10,5,0,7); c.set_source_rgba(1,1,1,.8); c.fill()
    golgeli(b,b,lambda c:c.arc(m,m,24,0,7),ciz,'ui_miknatis',5,4,.40)
miknatis()
def tehlike(b=256):
    Y,X=np.mgrid[0:b,0:b]/(b-1)*2-1.; d=np.maximum(np.abs(X),np.abs(Y)); r=np.hypot(np.maximum(np.abs(X)-.55,0),np.maximum(np.abs(Y)-.55,0))/.45; a=np.clip((r-.42)/.62,0,1)**1.7; o=np.dstack([np.full((b,b),.20)*a,np.full((b,b),.25)*a,np.full((b,b),.92)*a,a]).astype(np.float32); kaydet(o,'ui_tehlike',b,b)
tehlike()
def golge(b=256): s,c=yeni(b,b,1); yk(c,56,56,b-112,b-112,40); c.set_source_rgba(1,1,1,1); c.fill(); a=cv2.GaussianBlur(dizi(s)[...,3],(0,0),18)*.9; r=h('2A1410'); kaydet(np.dstack([a*r[2],a*r[1],a*r[0],a]),'ui_golge',b,b)
golge()
def el(b=200):   # ogretici eli
    def yol(c): c.new_path(); c.move_to(74,24); c.curve_to(74,8,98,8,98,24); c.line_to(98,84); c.curve_to(100,70,122,72,122,88); c.curve_to(126,78,144,82,144,98); c.curve_to(150,90,164,96,163,112); c.line_to(160,146); c.curve_to(156,176,138,186,112,186); c.curve_to(86,186,78,172,66,152); c.line_to(44,118); c.curve_to(34,102,52,90,64,102); c.line_to(74,114); c.close_path()
    def ciz(c): yol(c); dolgu(c,10,186,(0,h('FFFFFF')),(1,h('FFEBD0'))); c.fill_preserve(); c.set_line_width(8); c.set_line_join(cairo.LINE_JOIN_ROUND); c.set_source_rgba(*h('2B2A4C')); c.stroke()
    golgeli(b,b,yol,ciz,'ui_el',6,6,.30)
el()
# --- parcacik atlasi 4x4 (512) -> Resources/Doku
def parca(G=128):
    N=G*4; o=np.zeros((N,N,4),np.float32); Y,X=np.mgrid[0:G,0:G]/(G-1)*2-1.; R=np.hypot(X,Y); r=np.random.RandomState(4)
    def koy(i,rgb,a): y,x=(i//4)*G,(i%4)*G; o[y:y+G,x:x+G,:3]=np.broadcast_to(np.asarray(rgb,np.float32)[::-1],(G,G,3)); o[y:y+G,x:x+G,3]=np.clip(a,0,1)
    def ciz(i,f): s,c=yeni(G,G,1); c.translate(G/2,G/2); c.scale(G/100,G/100); c.set_source_rgba(1,1,1,1); c.set_line_cap(cairo.LINE_CAP_ROUND); c.set_line_join(cairo.LINE_JOIN_ROUND); f(c); q=dizi(s); y,x=(i//4)*G,(i%4)*G; a=q[...,3:]; o[y:y+G,x:x+G,:3]=np.where(a>1e-3,q[...,:3]/np.maximum(a,1e-3),1); o[y:y+G,x:x+G,3]=a[...,0]
    B=(1,1,1); koy(0,B,np.exp(-(R/.45)**2)*np.clip((1-R)/.2,0,1)); koy(1,B,np.exp(-((R-.74)/.10)**2)); Q=cv2.GaussianBlur(r.normal(size=(G,G)).astype(np.float32),(0,0),9); Q=(Q-Q.min())/(Q.max()-Q.min()); koy(8,B,np.clip(1-R,0,1)**.9*(.55+.75*Q)); koy(10,B,np.clip((.86-R)/.06,0,1)); koy(9,B,np.clip(.06/np.maximum(np.abs(X)*np.abs(Y)*9+R*.35,.02)-.12,0,1)*np.clip((1-R)/.3,0,1))
    def yil(c,n=5,a=42,b=19): 
        for i in range(2*n): q=-math.pi/2+i*math.pi/n; rr=a if i%2==0 else b; c.line_to(math.cos(q)*rr,math.sin(q)*rr)
        c.close_path(); c.set_line_width(7); c.stroke_preserve(); c.fill()
    ciz(2,yil); ciz(3,lambda c:(c.move_to(0,36),c.curve_to(-62,-8,-34,-50,0,-20),c.curve_to(34,-50,62,-8,0,36),c.fill())); ciz(4,lambda c:(yk(c,-30,-18,60,36,6),c.fill())); ciz(5,lambda c:(c.save(),c.rotate(.5),c.scale(.42,1),c.arc(0,0,42,0,7),c.restore(),c.fill()))
    ciz(6,lambda c:(c.set_line_width(13),c.move_to(-24,-28),c.line_to(24,-28),c.line_to(-24,28),c.line_to(24,28),c.stroke())); ciz(7,lambda c:(c.move_to(0,-42),c.curve_to(10,-14,30,0,30,16),c.curve_to(30,50,-30,50,-30,16),c.curve_to(-30,0,-10,-14,0,-42),c.fill()))
    def alt(c): c.arc(0,0,40,0,7); c.set_source_rgba(*h('F2B632')); c.fill(); c.arc(0,0,31,0,7); c.set_line_width(5); c.set_source_rgba(*h('FFE9A0')); c.stroke(); c.set_source_rgba(*h('C9861A')); c.scale(.5,.5); yil(c)
    ciz(11,alt); ciz(12,lambda c:(yk(c,-32,-32,64,64,10),c.fill())); ciz(13,lambda c:(c.move_to(0,40),c.line_to(-34,2),c.line_to(-13,2),c.line_to(-13,-40),c.line_to(13,-40),c.line_to(13,2),c.line_to(34,2),c.close_path(),c.set_line_width(6),c.stroke_preserve(),c.fill()))
    ciz(14,lambda c:(c.save(),c.translate(-14,26),c.rotate(-.35),c.scale(1,.74),c.arc(0,0,18,0,7),c.restore(),c.fill(),c.set_line_width(8),c.move_to(1,24),c.line_to(1,-34),c.curve_to(8,-18,26,-20,22,2),c.stroke())); ciz(15,lambda c:(c.move_to(-11,-42),c.line_to(11,-42),c.line_to(7,12),c.line_to(-7,12),c.close_path(),c.set_line_width(7),c.stroke_preserve(),c.fill(),c.arc(0,34,10,0,7),c.fill()))
    cv2.imwrite(K+'/../../MisafirGeliyor/Assets/Misafir/Resources/Doku/parca.png',(np.clip(o,0,1)*255+.5).astype(np.uint8))
parca(); print(len(os.listdir(CIK)),'gorsel')
