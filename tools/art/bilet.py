"""Sefer bileti (bolum sonu karti) ve pati muhru: cairo ile cizilir, tek basina calisir.
python3 tools/art/bilet.py  ->  Resources/Art/ui_bilet.png, ui_bilet_gece.png, ui_muhur.png, ui_muhur_ay.png  (2 kat boy)"""
import cairocffi as cr,math,os,random
A=os.path.dirname(os.path.abspath(__file__))+'/../../PatiVapuru/Assets/Pati/Resources/Art/'
def renk(h,a=1): return tuple(int(h[i:i+2],16)/255 for i in (0,2,4))+(a,)
W,H,KES=1480,472,1086      # bilet boyu (gorunen 740x236), koparma cizgisi x
def govde(c,p,r=44,cen=30,dis=20):
    """disi tirtikli (yarim daire) kenarlar + koparma yerinde ust ve altta centik"""
    x0,y0,x1,y1=p,p,W-p,H-p; c.new_path(); n=int((y1-y0-2*r)//(2*dis)); adim=(y1-y0-2*r)/n; d=adim/2*.62
    c.arc(x0+r,y0+r,r,math.pi,1.5*math.pi); c.line_to(KES-cen,y0); c.arc_negative(KES,y0,cen,math.pi,0); c.line_to(x1-r,y0); c.arc(x1-r,y0+r,r,1.5*math.pi,0)
    for i in range(n): m=y0+r+adim*(i+.5); c.line_to(x1,m-d); c.arc_negative(x1,m,d,1.5*math.pi,.5*math.pi)
    c.arc(x1-r,y1-r,r,0,.5*math.pi); c.line_to(KES+cen,y1); c.arc_negative(KES,y1,cen,0,math.pi); c.line_to(x0+r,y1); c.arc(x0+r,y1-r,r,.5*math.pi,math.pi)
    for i in range(n): m=y1-r-adim*(i+.5); c.line_to(x0,m+d); c.arc_negative(x0,m,d,.5*math.pi,1.5*math.pi)
    c.close_path()
def dalga(c,y,g,faz,x0,x1):
    c.move_to(x0,H)
    for x in range(int(x0),int(x1)+6,6): c.line_to(x,y+g*math.sin(x/86+faz)+g*.4*math.sin(x/37+faz*2))
    c.line_to(x1,H); c.close_path()
def bilet(ad,kagit,kagit2,cizgi,serit,su1,su2):
    s=cr.ImageSurface(cr.FORMAT_ARGB32,W,H+16); c=cr.Context(s)
    c.save(); c.translate(0,12); govde(c,6); c.set_source_rgba(*renk(cizgi,.30)); c.fill(); c.restore()            # alt golge
    govde(c,6); g=cr.LinearGradient(0,0,0,H); g.add_color_stop_rgba(0,*renk(kagit)); g.add_color_stop_rgba(1,*renk(kagit2)); c.set_source(g); c.fill_preserve(); c.save(); c.clip()
    c.set_source_rgba(*renk(serit)); c.rectangle(0,0,W,58); c.fill(); c.set_source_rgba(1,1,1,.55); c.rectangle(0,58,W,5); c.fill()
    dalga(c,H-74,9,.4,0,W); c.set_source_rgba(*renk(su1)); c.fill(); dalga(c,H-46,8,2.2,0,W); c.set_source_rgba(*renk(su2)); c.fill()
    # serit uzerinde can simidi noktalari
    for x in range(70,W,92): c.arc(x,29,7,0,7); c.set_source_rgba(1,1,1,.85); c.fill()
    c.restore(); govde(c,6); c.set_source_rgba(*renk(cizgi)); c.set_line_width(9); c.stroke()
    c.set_dash([17,15]); c.set_line_width(6); c.set_line_cap(cr.LINE_CAP_ROUND); c.set_source_rgba(*renk(cizgi,.75)); c.move_to(KES,52); c.line_to(KES,H-52); c.stroke(); s.write_to_png(A+ad+'.png'); print(ad,W,H+16)
def pati(c,x,y,k):
    c.save(); c.translate(x,y); c.scale(k,k); c.move_to(0,-6); c.curve_to(22,-8,44,20,40,42); c.curve_to(37,60,18,54,0,54); c.curve_to(-18,54,-37,60,-40,42); c.curve_to(-44,20,-22,-8,0,-6); c.fill()
    for px,py,a,b,d in ((-46,-4,13,18,-.45),(-18,-36,14,20,-.12),(18,-36,14,20,.12),(46,-4,13,18,.45)): c.save(); c.translate(px,py); c.rotate(d); c.scale(a,b); c.arc(0,0,1,0,7); c.restore(); c.fill()
    c.restore()
def muhur(ad,h,ay):
    N=360; s=cr.ImageSurface(cr.FORMAT_ARGB32,N,N); c=cr.Context(s); m=N/2; c.set_source_rgba(*renk(h)); n=28
    c.new_path()
    for i in range(n*2): r=168 if i%2==0 else 154; a=i*math.pi/n; (c.line_to if i else c.move_to)(m+r*math.cos(a),m+r*math.sin(a))
    c.close_path(); c.arc_negative(m,m,140,2*math.pi,0); c.set_fill_rule(cr.FILL_RULE_EVEN_ODD); c.fill(); c.set_fill_rule(cr.FILL_RULE_WINDING); c.set_line_width(7); c.arc(m,m,124,0,7); c.stroke()
    if ay:
        c.arc(m-12,m-4,76,0,7); c.fill(); c.set_operator(cr.OPERATOR_CLEAR); c.arc(m+26,m-26,68,0,7); c.fill(); c.set_operator(cr.OPERATOR_OVER); c.set_source_rgba(*renk(h)); pati(c,m+38,m-16,.74)
    else: pati(c,m,m-2,1.32)
    # murekkep dokusu: kucuk bosluklar
    random.seed(7); c.set_operator(cr.OPERATOR_DEST_OUT)
    for i in range(420): a,r=random.random()*6.3,random.random()**.5*170; c.arc(m+r*math.cos(a),m+r*math.sin(a),random.uniform(.6,2.6),0,7); c.set_source_rgba(0,0,0,random.uniform(.25,.8)); c.fill()
    s.write_to_png(A+ad+'.png'); print(ad,N)
bilet('ui_bilet','FFFDF4','FFF1CF','14315C','E8483F','BFE6F7','8FCDEB'); bilet('ui_bilet_gece','F3F0FF','DCD6F7','14315C','3D3A8C','A9B4EA','7F8CD6')
muhur('ui_muhur','D8342E',False); muhur('ui_muhur_ay','4A3FA8',True)
