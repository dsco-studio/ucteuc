# Oyun logosu: kabarik harfler, lacivert kontur, A harfinde kedi kulaklari. python3 logo.py <cikti> tr|en
import cairocffi as cairo, math, sys, numpy as np
from PIL import Image, ImageFont
from fontTools.ttLib import TTFont; from fontTools.pens.basePen import BasePen
FN='/home/claude/pati/PatiVapuru/Assets/Pati/Resources/Fonts/PaytoneOne-Regular.ttf'
f=TTFont(FN); gs=f.getGlyphSet(); cm=f.getBestCmap(); UPM=f['head'].unitsPerEm
def h(s,a=1): return tuple(int(s[i:i+2],16)/255 for i in (0,2,4))+(a,)
class Kalem(BasePen):
    def __init__(s,c,x,y,o,d): super().__init__(gs); s.c=c;s.x=x;s.y=y;s.o=o;s.d=d
    def t(s,p): return s.d(s.x+p[0]*s.o,s.y-p[1]*s.o)
    def _moveTo(s,p): s.c.move_to(*s.t(p))
    def _lineTo(s,p): s.c.line_to(*s.t(p))
    def _curveToOne(s,a,b,c_): s.c.curve_to(*s.t(a),*s.t(b),*s.t(c_))
    def _closePath(s): s.c.close_path()
def gen(t,o,ar): return sum(gs[cm[ord(k)]].width*o+ar for k in t)-ar
def satir(c,t,cx,y,o,d,ar=0,zip_=True):
    x=cx-gen(t,o,ar)/2; r=[]
    for i,k in enumerate(t):
        yy=y+(-5 if i%2 else 5 if zip_ else 0)*o*UPM/200; g=gs[cm[ord(k)]]; g.draw(Kalem(c,x,yy,o,d)); r.append((k,x,x+g.width*o,yy)); x+=g.width*o+ar
    return r
def ciz(yol,dil,W=1500):
    ust,alt_=(('PATİ','VAPURU') if dil=='tr' else ('CAT','FERRY')); H=1000; s=cairo.ImageSurface(cairo.FORMAT_ARGB32,W,H); c=cairo.Context(s); c.set_line_join(cairo.LINE_JOIN_ROUND); c.set_line_cap(cairo.LINE_CAP_ROUND)
    def yay(k): return lambda x,y: (x,y+k*((x-W/2)/(W/2))**2)
    o1=1300/gen(alt_,1,0) if dil=='tr' else 1240/gen(alt_,1,0); o1=min(o1,.36*1000/UPM); o0=o1*(1.12 if dil=='tr' else 1.16); Y0,Y1=430,430+o1*UPM*.80
    def yollar(): c.new_path(); a=satir(c,ust,W/2,Y0,o0,yay(46),6); b=satir(c,alt_,W/2,Y1,o1,yay(46),4); return a,b
    a,b=yollar(); ha=[q for q in a if q[0]=='A'][0]; cap=f['OS/2'].sCapHeight*o0 if getattr(f['OS/2'],'sCapHeight',0) else .7*UPM*o0
    def kulak():
        cx=(ha[1]+ha[2])/2; ty=ha[3]-cap+46*((cx-W/2)/(W/2))**2; e=cap*.30
        for sg in (-1,1):
            q=[(cx+sg*e*.02,ty+e*.42),(cx+sg*e*.62,ty-e*.66),(cx+sg*e*1.06,ty+e*.66)]; q=q if sg>0 else q[::-1]; c.move_to(*q[0]); c.line_to(*q[1]); c.line_to(*q[2]); c.close_path()
        return cx,ty,e
    # derinlik + kontur
    for dy,lw,rk in ((34,74,'0A1D3D'),(0,74,'14315C'),(0,40,'FFFFFF')):
        c.save(); c.translate(0,dy); yollar(); kulak(); c.set_line_width(lw); c.set_source_rgba(*h(rk)); c.fill_preserve(); c.stroke(); c.restore()
    for t,y,o,r in ((ust,Y0,o0,('FFD84F','FF9A1F')),(alt_,Y1,o1,('FF6A5C','DB2F2F'))):
        c.new_path(); satir(c,t,W/2,y,o,yay(46),6 if t==ust else 4)
        if t==ust: kulak()
        g=cairo.LinearGradient(0,y-cap,0,y+30); g.add_color_stop_rgba(0,*h(r[0])); g.add_color_stop_rgba(1,*h(r[1])); c.set_source(g); c.set_fill_rule(cairo.FILL_RULE_WINDING); c.fill_preserve(); c.save(); c.clip(); 
        c.new_path(); c.move_to(0,y-cap*1.6); c.line_to(W,y-cap*1.6); c.line_to(W,y-cap*.52+30); c.curve_to(W*.7,y-cap*.66,W*.3,y-cap*.66,0,y-cap*.52+30); c.close_path(); c.set_source_rgba(1,1,1,.24); c.fill(); c.restore()
    cx,ty,e=(lambda q:q)(kulak()); c.new_path()
    for sg in (-1,1): c.move_to(cx+sg*e*.36,ty+e*.12); c.line_to(cx+sg*e*.60,ty-e*.30); c.line_to(cx+sg*e*.80,ty+e*.30); c.close_path()
    c.set_source_rgba(*h('FF9FB0')); c.fill()
    z=np.ndarray((H,W,4),np.uint8,bytes(s.get_data())).astype(np.float32); al=z[...,3:4]; rgb=np.where(al>0,z[...,:3]*255/np.maximum(al,1),0); im=Image.fromarray(np.concatenate([rgb[...,::-1],al],-1).clip(0,255).astype(np.uint8),'RGBA'); im=im.crop(im.getbbox()); im.save(yol); print(yol,im.size)
if __name__=='__main__': ciz(sys.argv[1],sys.argv[2])
