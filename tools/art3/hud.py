# ekran taslagi: oda karesi ustune arayuz
import cairocffi as cairo, numpy as np, cv2, json, math, sys
from PIL import Image,ImageDraw,ImageFont
K='/home/claude/misafir/tools/art3'; hx=lambda h,a=1.:(int(h[0:2],16)/255,int(h[2:4],16)/255,int(h[4:6],16)/255,a)
im=Image.open(K+'/kare/oda.png').convert('RGBA'); W,H=im.size; Y=json.load(open(K+'/kare/oda_yer.json')); KREM,LAC,KIR,HAR,YES='FFF6E4','2B2A4C','E8503A','F6B432','2F9E8F'
def kat(f):
    s=cairo.ImageSurface(cairo.FORMAT_ARGB32,W,H); c=cairo.Context(s); f(c); a=np.frombuffer(s.get_data(),np.uint8).reshape(H,W,4).astype(np.float32); al=np.maximum(a[...,3:],1e-3); return Image.fromarray(np.dstack([np.clip(a[...,2::-1]*255/al,0,255),a[...,3]]).astype(np.uint8),'RGBA')
def dk(c,x,y,w,h,r): c.new_sub_path(); c.arc(x+w-r,y+r,r,-math.pi/2,0); c.arc(x+w-r,y+h-r,r,0,math.pi/2); c.arc(x+r,y+h-r,r,math.pi/2,math.pi); c.arc(x+r,y+r,r,math.pi,1.5*math.pi); c.close_path()
def golge(f,dx=0,dy=8,b=9,al=.34):
    g=np.array(kat(f))[...,3]; g=cv2.GaussianBlur(g,(0,0),b); g=np.roll(np.roll(g,dy,0),dx,1); o=np.zeros((H,W,4),np.uint8); o[...,:3]=(60,28,24); o[...,3]=(g*al).astype(np.uint8); im.alpha_composite(Image.fromarray(o))
def koy(f,g=True,**k):
    if g: golge(f,**k)
    im.alpha_composite(kat(f))
F=lambda ad,b:ImageFont.truetype(f'{K}/yazi/{ad}.ttf',b)
def yaz(x,y,t,b,renk=LAC,ad='Paytone',kontur=None,kk=0,an='mm',don=0):
    q=tuple(int(v*255) for v in hx(renk)); kw={}
    if kontur: kw=dict(stroke_width=kk,stroke_fill=tuple(int(v*255) for v in hx(kontur)))
    if don: L=Image.new('RGBA',(W,300)); ImageDraw.Draw(L).text((W/2,150),t,font=F(ad,b),fill=q,anchor=an,**kw); L=L.rotate(don,Image.BICUBIC,center=(W/2,150)); im.alpha_composite(L.crop((max(0,int(W/2-x)),0,W,300)) if x<W/2 else L.crop((0,0,int(W-(x-W/2)),300)),(max(0,int(x-W/2)),int(y-150))); return
    ImageDraw.Draw(im).text((x,y),t,font=F(ad,b),fill=q,anchor=an,**kw)
def resim(p,x,y,n,g=True):
    a=Image.open(p).convert('RGBA'); a=a.resize((int(a.width*n/max(a.size)),int(a.height*n/max(a.size))),Image.LANCZOS); X,Y_=int(x-a.width/2),int(y-a.height/2)
    if g: s=np.zeros((H,W),np.uint8); s[Y_:Y_+a.height,X:X+a.width]=np.array(a)[...,3]; s=np.roll(cv2.GaussianBlur(s,(0,0),5),5,0); o=np.zeros((H,W,4),np.uint8); o[...,:3]=(60,28,24); o[...,3]=(s*.35).astype(np.uint8); im.alpha_composite(Image.fromarray(o))
    im.alpha_composite(a,(X,Y_))
def dolgu(c,q,q2=None,y0=0,y1=1):
    if q2: p=cairo.LinearGradient(0,y0,0,y1); p.add_color_stop_rgba(0,*hx(q)); p.add_color_stop_rgba(1,*hx(q2)); c.set_source(p)
    else: c.set_source_rgba(*hx(q))
# --- durdur
x,y=98,206
koy(lambda c:(dk(c,x-52,y-52,104,104,32),dolgu(c,'FFFBF0','F6E3C2',y-52,y+52),c.fill()))
koy(lambda c:(dk(c,x-24,y-25,17,50,8),c.new_sub_path(),dk(c,x+7,y-25,17,50,8),dolgu(c,LAC),c.fill()),g=False)
# --- not kagidi
nx,ny,nw,nh=440,214,500,150
def not_(c): c.translate(nx,ny); c.rotate(-.030); c.move_to(-nw/2,-nh/2); c.line_to(nw/2,-nh/2); c.line_to(nw/2,nh/2-30); c.line_to(nw/2-34,nh/2); c.line_to(-nw/2,nh/2); c.close_path()
koy(lambda c:(not_(c),dolgu(c,'FFFDF4','FFF1D2',-nh/2,nh/2),c.fill()),dy=10,b=12)
koy(lambda c:(not_(c),c.clip(),[ (c.move_to(-nw/2,-nh/2+34+i*30),c.line_to(nw/2,-nh/2+34+i*30)) for i in range(5)],c.set_source_rgba(*hx('8FC1DE',.55)),c.set_line_width(2),c.stroke()),g=False)
koy(lambda c:(c.translate(nx,ny),c.rotate(-.030),c.move_to(nw/2,nh/2-30),c.line_to(nw/2-34,nh/2-30),c.line_to(nw/2-34,nh/2),c.close_path(),dolgu(c,'E9D3A4'),c.fill()),g=False)
yaz(nx,ny-26,'Bölüm 24',58,don=1.7); yaz(nx+2,ny+38,'Kaynana geliyor!',42,KIR,'Mali',don=1.7)
def miknatis(c): c.arc(nx-6,ny-nh/2+4,19,0,7)
koy(lambda c:(miknatis(c),dolgu(c,'F2705A','D93A26',ny-nh/2-16,ny-nh/2+22),c.fill()),dy=5,b=5); koy(lambda c:(c.arc(nx-12,ny-nh/2-3,5,0,7),c.set_source_rgba(1,1,1,.75),c.fill()),g=False)
# --- kapi deligi
px,py,pr=926,236,122
koy(lambda c:(c.arc(px,py,pr+20,0,7),dolgu(c,'FFFBF0','EBD4A6',py-pr,py+pr),c.fill()),dy=10,b=12)
koy(lambda c:(c.arc(px,py,pr+9,0,7),c.set_source_rgba(*hx('E3C48E')),c.set_line_width(15),c.stroke()),g=False)
koy(lambda c:(c.arc(px,py,pr+9,-math.pi/2,-math.pi/2+2*math.pi*.42),c.set_source_rgba(*hx('3FB56F')),c.set_line_width(15),c.set_line_cap(cairo.LINE_CAP_ROUND),c.stroke()),g=False)
d=Image.open(K+'/kare/delik.png').convert('RGBA').resize((2*pr,2*pr),Image.LANCZOS); m=Image.new('L',(8*pr,8*pr)); ImageDraw.Draw(m).ellipse((4,4,8*pr-4,8*pr-4),fill=255); d.putalpha(m.resize((2*pr,2*pr),Image.LANCZOS)); im.alpha_composite(d,(px-pr,py-pr))
koy(lambda c:(c.arc(px,py,pr,0,7),c.set_source_rgba(*hx('7A5A34',.9)),c.set_line_width(5),c.stroke()),g=False)
koy(lambda c:(dk(c,px-62,py+pr-6,124,50,25),dolgu(c,LAC),c.fill()),dy=4,b=5); yaz(px,py+pr+18,'5/12',34,'FFFFFF')
# --- sepet etiketleri
for (sx,sy),ik,t in zip(Y['sepet'],('corap','araba','kitap'),('3/4','2/3','3/6')):
    w,h=212,92; sy+=26
    def et(c,sx=sx,sy=sy): dk(c,sx-w/2,sy-h/2,w,h,24)
    koy(lambda c:(et(c),dolgu(c,'FFFDF4','F8E6C4',sy-h/2,sy+h/2),c.fill()),dy=7,b=7); koy(lambda c:(dk(c,sx-w/2+6,sy-h/2+6,w-12,h-12,18),c.set_source_rgba(*hx('E3C48E')),c.set_line_width(3),c.stroke()),g=False)
    resim(f'{K}/kare/ik/{ik}.png',sx-50,sy-6,104); yaz(sx+48,sy,t,46)
# --- guclendiriciler
gy=2118
for i,(ik,s,ad) in enumerate((('terlik','3','Terlik'),('hali','2','Halı altı'),('supurge','1','Süpürge'),('anne','4','Anne bulur'))):
    gx=W/2+(i-1.5)*248; n=192
    koy(lambda c:(dk(c,gx-n/2,gy-n/2,n,n,56),dolgu(c,'E9D2A2'),c.fill()),dy=12,b=11); koy(lambda c:(dk(c,gx-n/2,gy-n/2-10,n,n,56),dolgu(c,'FFFDF6','FBEBCB',gy-n/2,gy+n/2),c.fill()),g=False)
    resim(f'{K}/kare/ik/{ik}.png',gx,gy-16,168)
    koy(lambda c:(c.arc(gx+n/2-20,gy-n/2+6,33,0,7),dolgu(c,'FFFFFF'),c.fill(),c.arc(gx+n/2-20,gy-n/2+6,28,0,7),dolgu(c,'F2705A','D93A26',gy-n/2-20,gy-n/2+34),c.fill()),dy=4,b=5); yaz(gx+n/2-20,gy-n/2+5,s,38,'FFFFFF')
im.convert('RGB').save(K+'/kare/ekran1.jpg',quality=93)
