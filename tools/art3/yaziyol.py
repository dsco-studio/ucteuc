# yazi -> cairo yolu (fontTools). genislik(ad,s,b), yol(c,ad,s,b,x,y,hiza=.5,ara=0): y taban cizgisi
import os; from fontTools.ttLib import TTFont; from fontTools.pens.basePen import BasePen
K=os.path.dirname(os.path.abspath(__file__)); _f={}
def F(ad):
    if ad not in _f: t=TTFont(f'{K}/yazi/{ad}.ttf'); _f[ad]=(t,t.getGlyphSet(),t.getBestCmap(),t['head'].unitsPerEm)
    return _f[ad]
class Kalem(BasePen):
    def __init__(s,gs,c,x,y,o): super().__init__(gs); s.c,s.x,s.y,s.o=c,x,y,o
    def p(s,q): return s.x+q[0]*s.o,s.y-q[1]*s.o
    def _moveTo(s,a): s.c.move_to(*s.p(a))
    def _lineTo(s,a): s.c.line_to(*s.p(a))
    def _curveToOne(s,a,b,d): s.c.curve_to(*s.p(a),*s.p(b),*s.p(d))
    def _closePath(s): s.c.close_path()
def genislik(ad,s,b,ara=0): t,gs,cm,u=F(ad); return sum(gs[cm[ord(h)]].width*b/u+ara for h in s)-ara
def yol(c,ad,s,b,x,y,hiza=.5,ara=0,zip=None):
    t,gs,cm,u=F(ad); x0=x-genislik(ad,s,b,ara)*hiza
    for i,h in enumerate(s):
        g=gs[cm[ord(h)]]; w=g.width*b/u
        if zip: c.save(); dy,do=zip(i,len(s)); c.translate(x0+w/2,y-b*.35+dy); c.rotate(do); g.draw(Kalem(gs,c,-w/2,b*.35,b/u)); c.restore()
        else: g.draw(Kalem(gs,c,x0,y,b/u))
        x0+=w+ara
