# Esya atlasi (2048): kumas desenleri, kitap kapaklari, saat, foto, etiketler. Alfa = ton maskesi (1: esyanin rengiyle boyanir)
import cairocffi as cairo, numpy as np, json, math, cv2, sys, os
K=os.path.dirname(os.path.abspath(__file__)); hx=lambda h:(int(h[0:2],16)/255,int(h[2:4],16)/255,int(h[4:6],16)/255)
KR,LA,HA,KI,YE,BE,TU,MO,SI=[hx(q) for q in ('FFF3DC','26355D','F6B432','E8503A','2F9E8F','FFFFFF','F28C38','8E5BB5','2A2633')]
PAR={}
class S:
    """iki katman: renk ve ton maskesi (alfa). Zemin beyaz + maske 1"""
    def __init__(s,w,h,zemin=(1,1,1),ton=1.): s.w,s.h=w,h; s.a=cairo.ImageSurface(cairo.FORMAT_ARGB32,w,h); s.b=cairo.ImageSurface(cairo.FORMAT_ARGB32,w,h); s.c=cairo.Context(s.a); s.m=cairo.Context(s.b); s.c.set_source_rgb(*zemin); s.c.paint(); s.m.set_source_rgb(ton,ton,ton); s.m.paint()
    def f(s,yol,renk,ton=0.,cizgi=None,al=1.):
        for c,q in ((s.c,renk),(s.m,(ton,)*3)):
            c.new_path(); yol(c); c.set_source_rgba(*q,al)
            if cizgi: c.set_line_width(cizgi); c.set_line_cap(cairo.LINE_CAP_ROUND); c.set_line_join(cairo.LINE_JOIN_ROUND); c.stroke()
            else: c.fill()
    def al(s):
        g=lambda q:np.frombuffer(q.get_data(),np.uint8).reshape(s.h,s.w,4).copy(); A=g(s.a); A[...,3]=g(s.b)[...,2]; return A
def dik(x,y,w,h,r=0):
    def f(c):
        if r<=0: c.rectangle(x,y,w,h); return
        c.new_sub_path(); c.arc(x+w-r,y+r,r,-math.pi/2,0); c.arc(x+w-r,y+h-r,r,0,math.pi/2); c.arc(x+r,y+h-r,r,math.pi/2,math.pi); c.arc(x+r,y+r,r,math.pi,1.5*math.pi); c.close_path()
    return f
def dai(x,y,r): return lambda c:(c.new_sub_path(),c.arc(x,y,r,0,7))
def cok(P):
    def f(c): c.move_to(*P[0]); [c.line_to(*p) for p in P[1:]]; c.close_path()
    return f
def ciz(P):
    def f(c): c.move_to(*P[0]); [c.line_to(*p) for p in P[1:]]
    return f
def yol(s0,*eg):
    def f(c): c.move_to(*s0); [c.curve_to(*e) if len(e)==6 else c.line_to(*e) for e in eg]
    return f
def ekle(ad,s): PAR[ad]=s.al() if isinstance(s,S) else s
def bas(x,y,r,k): return cok([(x,y-r*1.),(x+r*k,y-r*k),(x+r,y),(x+r*k,y+r*k),(x,y+r),(x-r*k,y+r*k),(x-r,y),(x-r*k,y-r*k)])
def elmas(x,y,a,b): return cok([(x,y-b),(x+a,y),(x,y+b),(x-a,y)])
def basamak(x,y,n,g):   # basamakli kilim elmasi
    P=[]
    for i in range(n): P+=[(x+i*g,y-(n-i)*g),(x+(i+1)*g,y-(n-i)*g)]
    for i in range(n): P+=[(x+(n-i)*g,y+i*g),(x+(n-i)*g,y+(i+1)*g)]
    for i in range(n): P+=[(x-i*g,y+(n-i)*g),(x-(i+1)*g,y+(n-i)*g)]
    for i in range(n): P+=[(x-(n-i)*g,y-i*g),(x-(n-i)*g,y-(i+1)*g)]
    return cok(P)
# --- yastiklar
def y_kilim(N=320):
    s=S(N,N); m=N/2
    for q,(k,r) in enumerate(((6,KR),(5,LA),(4,HA),(3,KR))): s.f(basamak(m,m,k,19-q*1.2),r)
    s.f(basamak(m,m,2,17),KI); s.f(basamak(m,m,1,15),KR)
    for i in range(4):
        def kos(c,i=i): c.translate(m,m); c.rotate(i*math.pi/2); c.translate(-m,-m); basamak(44,44,2,15)(c)
        for c,q in ((s.c,KR),(s.m,(0,0,0))): c.save(); c.new_path(); kos(c); c.set_source_rgb(*q); c.fill(); c.restore()
        for c,q in ((s.c,LA),(s.m,(0,0,0))): c.save(); c.new_path(); c.translate(m,m); c.rotate(i*math.pi/2); c.translate(-m,-m); basamak(44,44,1,13)(c); c.set_source_rgb(*q); c.fill(); c.restore()
    for a in (0,1):
        for t in range(9):
            x=40+t*30
            for yy in (13,N-13): p=(x,yy) if a==0 else (yy,x); s.f(elmas(p[0],p[1],8,8),HA if t%2 else KR)
    return s
def y_cizgi(N=320):
    s=S(N,N)
    for x,w,q in ((30,16,KR),(54,6,LA),(92,40,KR),(146,28,LA),(188,40,KR),(260,6,LA),(274,16,KR)): s.f(dik(x,0,w,N),q)
    for i in range(9): s.f(elmas(160,18+i*36,10,14),HA)
    for x in (112,208):
        for i in range(8): s.f(elmas(x,36+i*36,8,8),KI)
    return s
def cicek(s,x,y,r,q,ort,n=6,a0=0.,ton=0.):
    for i in range(n): a=a0+i*2*math.pi/n; s.f(dai(x+math.cos(a)*r*.58,y+math.sin(a)*r*.58,r*.40),q,ton)
    s.f(dai(x,y,r*.55),q,ton); s.f(dai(x,y,r*.30),ort)
def y_cicek(N=320):
    s=S(N,N); r=np.random.RandomState(3)
    for x,y,k in ((80,84,58),(230,66,42),(250,196,60),(104,236,46),(170,150,30),(30,170,26),(180,290,34),(300,290,30),(20,300,30),(300,124,22),(150,20,24)): cicek(s,x,y,k,KR,HA if k>40 else KI,a0=k)
    return s
ekle('yas1',y_kilim()); ekle('yas2',y_cizgi()); ekle('yas3',y_cicek())
# --- kitaplar (on yuz 240x320): ton zeminli, krem/altin resimli
def cerceve(s,q=KR): s.f(dik(16,16,208,288,14),q,cizgi=6); s.f(dik(26,26,188,268,8),q,cizgi=2.5)
def k_yemek():
    s=S(240,320); cerceve(s); s.f(dik(62,150,116,74,16),KR); s.f(dik(50,142,140,16,8),HA); s.f(dai(120,132,9),HA); s.f(ciz([(40,176),(62,176)]),KR,cizgi=12); s.f(ciz([(178,176),(200,176)]),KR,cizgi=12)
    for x in (92,120,148): s.f(yol((x,120),(x-14,104,x+14,96,x,80)),KR,cizgi=7)
    s.f(dik(60,250,120,10,5),HA); s.f(dik(80,270,80,8,4),KR); return s
def k_roman():
    s=S(240,320); cerceve(s,HA); s.f(dai(120,140,62),KR); s.f(dai(142,126,52),(1,1,1),1.)
    for x,y,k in ((160,110,9),(176,150,7),(150,176,6),(74,82,6),(186,86,5)): s.f(cok([(x+math.cos(a)*(k if i%2==0 else k*.42),y+math.sin(a)*(k if i%2==0 else k*.42)) for i,a in ((i,-math.pi/2+i*math.pi/5) for i in range(10))]),HA)
    s.f(dik(60,240,120,12,6),KR); s.f(dik(84,264,72,8,4),HA); return s
def k_masal():
    s=S(240,320); cerceve(s); s.f(cok([(120,66),(150,120),(150,190),(90,190),(90,120)]),KR); s.f(cok([(120,60),(152,122),(88,122)]),KI); s.f(cok([(90,150),(66,206),(90,196)]),KI); s.f(cok([(150,150),(174,206),(150,196)]),KI); s.f(dai(120,146,15),LA); s.f(dai(120,146,9),hx('8FD3E8')); s.f(cok([(104,194),(136,194),(120,236)]),HA); s.f(dik(60,256,120,12,6),KR); return s
def k_doga():
    s=S(240,320); cerceve(s,HA); s.f(yol((120,220),(56,190,60,110,120,76),(180,110,184,190,120,220)),KR); s.f(ciz([(120,232),(120,100)]),hx('2F9E8F'),cizgi=7)
    for i in range(4): y=200-i*28; s.f(ciz([(120,y),(120-26+i*3,y-20)]),hx('2F9E8F'),cizgi=5); s.f(ciz([(120,y),(120+26-i*3,y-20)]),hx('2F9E8F'),cizgi=5)
    s.f(dik(60,250,120,12,6),KR); s.f(dik(84,272,72,8,4),HA); return s
for i,f in enumerate((k_yemek,k_roman,k_masal,k_doga)): ekle(f'kitap{i+1}',f())
# --- saat yuzu
def saat(N=256,g=10,d=9):
    s=S(N,N,hx('FFFBF0'),0.); m=N/2; s.f(dai(m,m,m-3),hx('E9DFC8'),cizgi=6)
    for i in range(12): a=i*math.pi/6; r0,r1=(.70,.86) if i%3==0 else (.78,.86); s.f(ciz([(m+math.sin(a)*m*r0,m-math.cos(a)*m*r0),(m+math.sin(a)*m*r1,m-math.cos(a)*m*r1)]),SI,cizgi=13 if i%3==0 else 7)
    for a,b,w,q in ((-math.pi/3,.44,15,SI),(math.pi/3+.0,.62,11,SI),(math.pi*.86,.30,5,KI)): s.f(ciz([(m,m),(m+math.sin(a)*m*b,m-math.cos(a)*m*b)]),q,cizgi=w)
    s.f(dai(m,m,13),KI); return s
ekle('saat',saat())
# --- foto: eski aile fotografi
def foto(w=220,h=280):
    s=S(w,h,hx('E9CFA4'),0.); g=s.c; p=cairo.LinearGradient(0,0,0,h); p.add_color_stop_rgb(0,*hx('F6E3BD')); p.add_color_stop_rgb(1,*hx('D9B682')); g.set_source(p); g.paint()
    T1,T2=hx('F3C9A0'),hx('E8B78C')
    s.f(yol((22,h),(20,190,60,176,78,176),(104,176,128,196,128,h)),hx('5B4636')); s.f(cok([(66,178),(78,214),(92,178)]),BE); s.f(cok([(76,190),(82,190),(80,226),(78,226)]),KI); s.f(dai(78,136,36),T1); s.f(yol((42,130),(40,86,116,86,114,130),(104,108,56,106,42,130)),hx('4A382C')); s.f(yol((56,152),(66,142,76,146,78,150),(80,146,92,142,102,152),(92,160,64,160,56,152)),hx('4A382C'))
    s.f(yol((104,h),(104,204,128,190,150,190),(178,190,200,206,200,h)),hx('8C5A6B')); s.f(dai(150,152,33),T2); s.f(yol((112,164),(100,96,204,96,190,166),(190,206,176,196,178,158),(166,128,134,128,122,158),(124,196,114,200,112,164)),hx('A8707E'))
    for x,y in ((66,134),(92,134),(139,152),(163,152)): s.f(dai(x,y,4.2),SI)
    s.f(yol((140,166),(146,173,156,173,162,166)),hx('A3503F'),cizgi=4); s.f(dai(110,238,24),T1); s.f(yol((86,236),(84,206,136,206,134,236),(124,222,98,220,86,236)),hx('6B4B32')); s.f(yol((80,h),(80,262,140,262,140,h)),hx('F2F0E6'))
    for x in (102,119): s.f(dai(x,238,3.4),SI)
    s.f(yol((103,248),(107,253,113,253,117,248)),hx('A3503F'),cizgi=3); return s
ekle('foto',foto())
# --- yun: capraz sarilmis ip bandlari (ton)
def yun(N=192):
    Y,X=np.mgrid[0:N,0:N]/N; t=(X*7.0)%1; bur=.5+.5*np.sin((Y*16+t*1.6)*2*np.pi); g=np.sin(t*np.pi)**.55; v=.50+.44*g+.10*(bur-.5)*g; A=np.zeros((N,N,4),np.uint8); A[...,:3]=(np.clip(v,0,1)*255)[...,None]; A[...,3]=255; return A
ekle('yun',yun())
# --- kurabiye tenekesi: kapak ve yan
def kur_kapak(N=300):
    s=S(N,N,hx('1F4E9C'),0.); m=N/2; s.f(dai(m,m,m-4),hx('F2C35A'),cizgi=9); s.f(dai(m,m,m-22),hx('F7DDA0'),cizgi=3)
    for i in range(16): a=i*math.pi/8; s.f(dai(m+math.cos(a)*(m-13),m+math.sin(a)*(m-13),3.6),hx('FFF0C4'))
    s.f(dai(m,m,m-34),hx('2C63BE'))
    def krb(x,y,r,tip):
        s.f(dai(x+3,y+5,r),hx('16397A'),al=.55); s.f(dai(x,y,r),hx('D99A4E')); s.f(dai(x,y,r*.88),hx('F0BE74'))
        if tip==0: s.f(dai(x,y,r*.34),hx('2C63BE')); s.f(dai(x,y,r*.62),hx('D99A4E'),cizgi=3)
        elif tip==1:
            for i in range(8): a=i*math.pi/4; s.f(ciz([(x+math.cos(a)*r*.3,y+math.sin(a)*r*.3),(x+math.cos(a+.35)*r*.74,y+math.sin(a+.35)*r*.74)]),hx('C98440'),cizgi=4)
            s.f(dai(x,y,r*.2),KI)
        else:
            for dx,dy in ((-.35,-.25),(.3,-.35),(.05,.1),(-.3,.4),(.42,.32)): s.f(dai(x+dx*r,y+dy*r,r*.15),hx('6B3F22'))
    krb(m-44,m-36,44,1); krb(m+50,m-26,40,2); krb(m+2,m+52,46,0); return s
def kur_yan(w=512,h=80):
    s=S(w,h,hx('1F4E9C'),0.); s.f(dik(0,0,w,9),hx('F2C35A')); s.f(dik(0,h-9,w,9),hx('F2C35A'))
    for i in range(12): x=(i+.5)*w/12; s.f(dai(x,h/2,18),hx('F0BE74')); s.f(dai(x,h/2,12),hx('D99A4E'),cizgi=3) if i%2 else s.f(dai(x,h/2,6),KI)
    return s
ekle('kur_kapak',kur_kapak()); ekle('kur_yan',kur_yan())
def hali_kose(w=256,h=216):
    s=S(w,h,hx('24365E'),0.); s.f(dik(0,h-26,w,26),hx('F7E6C4')); s.f(dik(w-26,0,26,h),hx('F7E6C4')); s.f(dik(0,h-70,w-70,14),hx('E9A93A')); s.f(dik(w-70,0,14,h-56),hx('E9A93A')); s.f(dik(0,0,w-84,h-84),hx('B93A28'))
    for i in range(8): s.f(cok([(i*30-6,h-26),(i*30+22,h-26),(i*30+8,h-52)]),hx('E8503A')); s.f(cok([(w-26,i*30-6),(w-26,i*30+22),(w-52,i*30+8)]),hx('E8503A'))
    for x,y in ((44,44),(120,44),(44,100),(120,100)): s.f(basamak(x,y,3,9),hx('F7E6C4')); s.f(basamak(x,y,2,9),hx('2E8C86')); s.f(basamak(x,y,1,8),hx('F6B432'))
    return s
ekle('hali_kose',hali_kose())
def sut(w=200,h=250):
    s=S(w,h,hx('FFFFFF'),0.); s.f(yol((0,150),(50,120,90,180,140,150),(170,132,190,140,200,146),(200,250),(0,250)),hx('3C7DD9')); s.f(yol((0,166),(50,136,90,196,140,166),(170,148,190,156,200,162),(200,250),(0,250)),hx('2A62BC'))
    # inek yuzu
    s.f(dai(100,84,42),hx('FFFFFF')); s.f(dai(100,84,42),SI,cizgi=5); s.f(dai(76,66,16),SI); s.f(yol((58,52),(40,36,34,56,52,66)),SI); s.f(yol((142,52),(160,36,166,56,148,66)),hx('F2B0A0')); s.f(dik(72,90,56,32,16),hx('F6A99A')); s.f(dai(88,106,4.5),SI); s.f(dai(112,106,4.5),SI); s.f(dai(84,76,5.5),SI); s.f(dai(118,76,5.5),SI); s.f(dai(83,74,2),BE)
    s.f(dik(46,196,108,14,7),hx('FFFFFF')); s.f(dik(66,220,68,9,4),hx('BFD8F6')); return s
ekle('sut',sut())
def recel(w=420,h=70):
    s=S(w,h,hx('FFF6E2'),0.); s.f(dik(0,0,w,7),hx('E8503A')); s.f(dik(0,h-7,w,7),hx('E8503A'))
    for i in range(7):
        x=30+i*60; s.f(yol((x,54),(x-24,40,x-16,18,x,22),(x+16,18,x+24,40,x,54)),hx('E8362C')); s.f(yol((x-10,22),(x-4,12,x+4,12,x+10,22),(x+2,28,x-2,28,x-10,22)),hx('4DB06A'))
        for dx,dy in ((-5,32),(5,32),(0,42)): s.f(dai(x+dx,dy,1.6),hx('FFE9A0'))
    return s
ekle('recel',recel())
def kolonya(w=170,h=150):   # limonlu etiket (yazisiz)
    s=S(w,h,hx('FFFBEA'),0.); s.f(dik(5,5,w-10,h-10,14),hx('E9B44C'),cizgi=5); s.f(dik(13,13,w-26,h-26,9),hx('2F9E8F'),cizgi=2.5)
    s.f(yol((38,84),(44,44,110,34,130,78),(120,112,60,120,38,84)),hx('FFD633')); s.f(yol((128,74),(140,76,144,84,138,88),(134,90,130,88,126,86)),hx('FFD633')); s.f(yol((50,74),(58,56,82,50,98,52),(82,56,64,64,56,78)),hx('FFEC96'))
    for a,b in ((1,-26),(-1,-10)): s.f(yol((66,50),(56+a*8,20+b*.2,30,22,24,30),(34,46,52,52,66,50)) if a>0 else yol((70,50),(74,26,96,14,112,16),(104,36,90,48,70,50)),hx('4DB06A'))
    return s
ekle('kolonya',kolonya())
def tavla(w=420,h=320):
    s=S(w,h,hx('8A4F2A'),0.); 
    for k in (0,1):
        x=14+k*200; s.f(dik(x,14,192,h-28,4),hx('F3DDB0'))
        for i in range(6):
            a=x+i*32; q=hx('B23A2E') if i%2 else hx('2B3A67'); r=hx('2B3A67') if i%2 else hx('B23A2E'); s.f(cok([(a+1,14),(a+31,14),(a+16,136)]),q); s.f(cok([(a+1,h-14),(a+31,h-14),(a+16,h-136)]),r)
    s.f(dik(206,8,8,h-16),hx('6B3A1E')); return s
ekle('tavla',tavla())
def sampuan(w=170,h=190):
    s=S(w,h,hx('FFFFFF'),0.); s.f(dik(7,7,w-14,h-14,20),hx('F6B432'),cizgi=5)
    s.f(yol((85,34),(118,80,130,98,130,116),(130,144,108,158,85,158),(62,158,40,144,40,116),(40,98,52,80,85,34)),hx('7CCBE8')); s.f(yol((62,112),(62,132,74,142,88,144),(70,148,54,134,54,116),(54,108,60,106,62,112)),hx('FFFFFF'))
    s.f(dai(104,104,9),hx('FFFFFF')); s.f(dai(118,128,5),hx('FFFFFF')); return s
ekle('sampuan',sampuan())
def nakis(w=512,h=96):   # vazo kusagi: lale motifli
    s=S(w,h,hx('FFF6E2'),0.); s.f(dik(0,0,w,8),hx('2B3A67')); s.f(dik(0,h-8,w,8),hx('2B3A67'))
    for i in range(8):
        x=32+i*64; q=hx('E8503A') if i%2 else hx('2B6FC9'); s.f(yol((x,78),(x-26,70,x-20,34,x-16,20),(x-10,28,x-6,32,x,18),(x+6,32,x+10,28,x+16,20),(x+20,34,x+26,70,x,78)),q); s.f(yol((x+32,72),(x+22,60,x+26,44,x+32,34),(x+38,44,x+42,60,x+32,72)),hx('4DB06A'))
    return s
ekle('nakis',nakis())
def paketle(N=2048,p=6):
    im=np.zeros((N,N,4),np.uint8); im[...,3]=255; R={}; x=y=p; sat=0
    for ad,a in sorted(PAR.items(),key=lambda t:-t[1].shape[0]):
        h,w=a.shape[:2]
        if x+w+p>N: x=p; y+=sat+2*p; sat=0
        assert y+h+p<=N,ad; im[y-p:y+h+p,x-p:x+w+p]=cv2.copyMakeBorder(a,p,p,p,p,cv2.BORDER_REPLICATE); e=.75; R[ad]=[(x+e)/N,(y+e)/N,(x+w-e)/N,(y+h-e)/N]; x+=w+2*p; sat=max(sat,h)
    cv2.imwrite(K+'/dok/atlas.png',im); json.dump(R,open(K+'/dok/atlas.json','w')); print('atlas',len(R),'parca, dolu yukseklik',y+sat)
if __name__=='__main__': paketle(); b=cv2.imread(K+'/dok/atlas.png',-1); z=np.full(b.shape[:2]+(3,),(120,160,230),np.uint8); al=b[...,3:]/255.; cv2.imwrite(K+'/kare/atlas.jpg',(b[...,:3]*(1-al)+b[...,:3]*(z/255.)*al)[:700,:].astype(np.uint8))
