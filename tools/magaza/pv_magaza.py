"""Pati Vapuru magaza gorselleri (bu oyuna ozgu duzen): zincirle asili emaye tabela + gemi penceresi + onden gecen dalga ve kedili vapur.
python3 pv_magaza.py <ekran_klasoru> <figur_klasoru> <cikti> [diller] [boylar: ios,ios69,play]   ekranlar: <dil>_<sahne>.jpg (402x874 @3x)"""
import sys,os,math
import numpy as np
from PIL import Image,ImageDraw,ImageFont,ImageFilter,ImageChops
S,FG,O=sys.argv[1:4]; DL=sys.argv[4].split(',') if len(sys.argv)>4 else ['tr','en','de','es','fr','pt','it']; BY=sys.argv[5].split(',') if len(sys.argv)>5 else ['ios','ios69','play','ek']; os.makedirs(O,exist_ok=True)
K=os.path.dirname(os.path.abspath(__file__))+'/../../'; A=K+'PatiVapuru/Assets/Pati/Resources/Art/'; F=K+'PatiVapuru/Assets/Pati/Resources/Fonts/PaytoneOne-Regular.ttf'
LAC=(20,49,92); KOYU=(11,35,66); KREM=(255,249,236); ALTIN=(255,201,77)
# sahne, deniz (ust, alt), tabela rengi, figur, taraf (1 sag, -1 sol), figur eni
SAHNE=[('SAHNE1',(58,190,222),(9,104,176),'lac','vapur',1,.60),('SAHNE2',(255,150,120),(214,62,86),'kir','kap',-1,.42),('ev_1_10',(92,214,190),(14,132,150),'lac','uclu',1,.62),('gs_9_0.6',(70,86,178),(16,22,66),'kir','kapm',1,.46),('58_9_0.6',(160,140,240),(74,66,170),'lac','uyku',-1,.50),('kz_149',(255,196,90),(240,120,50),'kir','vapur2',1,.58),('df',(120,206,150),(24,120,96),'lac','ikili',-1,.50),('ev_5_30',(70,120,200),(18,36,92),'kir','uclu2',1,.62)]
SAHNE1,SAHNE2=os.environ.get('S1','112_9_0.6'),os.environ.get('S2','47_9_0.6')
SAHNE=[(dict(SAHNE1=SAHNE1,SAHNE2=SAHNE2).get(s[0],s[0]),)+s[1:] for s in SAHNE]
YAZI={'tr':[('Vapura dokun,','kedileri topla!'),('Yerler dolmadan','karşıya geçir!'),('Kendi elinle kur:','Kedi Sahili'),('Uykucular, halatlar,','sürpriz vapurlar'),('Yüzlerce bölüm,','gitgide zorlaşır'),('Süre yok, can yok:','keyfine bak')],
'en':[('Tap a ferry,','pick up the cats!'),('Get them across','before space runs out!'),('Build your own','Cat Cove'),('Sleepyheads, ropes','and more surprises'),('Hundreds of levels','that get tricky'),('No timers, no lives:','just relax')],
'de':[('Fähre antippen,','Katzen einsammeln!'),('Alle hinüber, bevor','kein Platz mehr ist!'),('Bau sie selbst auf:','die Katzenbucht'),('Schlafmützen, Taue','und Überraschungen'),('Hunderte Level,','immer kniffliger'),('Keine Uhr, keine Leben:','einfach entspannen')],
'es':[('Toca un ferri,','¡recoge los gatos!'),('¡Crúzalos antes de','quedarte sin sitio!'),('Construye tu propia','Cala Gatuna'),('Dormilones, cuerdas','y más sorpresas'),('Cientos de niveles','cada vez más difíciles'),('Sin tiempo ni vidas:','solo relájate')],
'fr':[('Touche un ferry,','embarque les chats !'),('Fais-les traverser','avant le trop-plein !'),('Construis toi-même','la Crique aux Chats'),('Dormeurs, cordages','et autres surprises'),('Des centaines de niveaux','de plus en plus corsés'),('Ni chrono ni vies :','détends-toi')],
'pt':[('Toque na balsa,','busque os gatos!'),('Atravesse todos','antes que lote!'),('Construa a sua','Enseada dos Gatos'),('Dorminhocos, cordas','e mais surpresas'),('Centenas de níveis','cada vez mais difíceis'),('Sem tempo, sem vidas:','só relaxe')],
'it':[('Tocca un traghetto,','raccogli i gatti!'),('Portali di là prima','che finisca il posto!'),('Costruisci la tua','Baia dei Gatti'),('Dormiglioni, funi','e altre sorprese'),('Centinaia di livelli','sempre più tosti'),('Niente tempo né vite:','rilassati')]}
for _l,_g,_d in [('tr', ('Fenerler yandı:', 'Gece Seferi!'), ('Mühürleri topla,', 'seyir defterini doldur!')), ('en', ('Lanterns are lit:', 'Night Sailing!'), ('Collect the stamps,', "fill the Captain's Log!")), ('de', ('Die Laternen leuchten:', 'Nachtfahrt!'), ('Sammle die Stempel,', 'fülle dein Logbuch!')), ('es', ('Se encienden los faroles:', '¡Travesía nocturna!'), ('Reúne los sellos,', '¡llena la bitácora!')), ('fr', ("Les lanternes s'allument :", 'Traversée de nuit !'), ('Réunis les tampons,', 'remplis le journal de bord !')), ('pt', ('Lanternas acesas:', 'Travessia noturna!'), ('Junte os carimbos,', 'encha o diário de bordo!')), ('it', ('Le lanterne si accendono:', 'Traversata notturna!'), ('Raccogli i timbri,', 'riempi il diario di bordo!'))]: YAZI[_l].insert(3,_g); YAZI[_l].insert(6,_d)   # 23 Ara: gece seferi ve defter sahneleri
SU=np.asarray(Image.open(A+'su_isik.png').convert('L')).astype(np.float32)/255
def kapla(im,W,H): r=max(W/im.width,H/im.height); im=im.resize((round(im.width*r)+1,round(im.height*r)+1),Image.LANCZOS); x,y=(im.width-W)//2,(im.height-H)//2; return im.crop((x,y,x+W,y+H))
def fnt(s,b,w):
    f=ImageFont.truetype(F,b)
    while f.getlength(s)>w and b>16: b-=2; f=ImageFont.truetype(F,b)
    return f
def fig(ad): im=Image.open({'kap':A+'kap_isaret.png','kapm':A+'kap_mutlu.png'}.get(ad,f'{FG}/{ad}.png')).convert('RGBA'); return im.crop(im.getbbox())
def deniz(W,H,u,a,guc=.16):
    t=np.linspace(0,1,H)[:,None,None]; g=np.array(u,np.float32)*(1-t)+np.array(a,np.float32)*t; g=np.repeat(g,W,1)
    n=int(W*.62); s=Image.fromarray((SU*255).astype(np.uint8)).resize((n,n),Image.BICUBIC); s=np.tile(np.asarray(s).astype(np.float32)/255,(H//n+1,W//n+1))[:H,:W]; s=np.clip((s-.25)/.75,0,1)[...,None]
    # isinlar: ustten yayilan yumusak huzmeler
    yy,xx=np.mgrid[0:H,0:W]; an=np.arctan2(xx-W/2,yy+W*.35); hz=(np.sin(an*17)>0).astype(np.float32); hz=np.asarray(Image.fromarray((hz*255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(W/160))).astype(np.float32)/255; g+=((hz*(1-t[...,0]*.85))*.085*255)[...,None]
    return Image.fromarray(np.clip(g+s*guc*255*(.35+.65*t),0,255).astype(np.uint8)).convert('RGBA')
def golge(z,m,xy,b,dy,a=110): g=Image.new('RGBA',z.size); g.paste(Image.new('RGBA',m.size,(6,20,45,a)),(xy[0],xy[1]+dy),m); q=4; g=g.resize((z.width//q,z.height//q)).filter(ImageFilter.GaussianBlur(b/q)).resize(z.size); z.alpha_composite(g)
def yuv(W,H,r,q=3): m=Image.new('L',(W*q,H*q)); ImageDraw.Draw(m).rounded_rectangle((0,0,W*q-1,H*q-1),r*q,fill=255); return m.resize((W,H),Image.LANCZOS)
def emaye(w,h,kir,k):
    q=2; im=Image.new('RGBA',(w*q,(h+k*2)*q)); d=ImageDraw.Draw(im); r=int(h*.20); d.rounded_rectangle((0,k*2*q,w*q-1,(h+k*2)*q-1),r*q,fill=KOYU); d.rounded_rectangle((0,0,w*q-1,h*q-1),r*q,fill='white')
    u,a=((246,122,112),(214,46,40)) if kir else ((82,116,170),(24,66,128)); e=int(k*1.5)*q; g=Image.new('RGBA',im.size); gd=ImageDraw.Draw(g)
    for y in range(h*q): t=min(1,y/(h*q)*1.15); gd.line((0,y,w*q,y),fill=tuple(int(u[i]*(1-t)+a[i]*t) for i in range(3))+(255,))
    m=Image.new('L',im.size); ImageDraw.Draw(m).rounded_rectangle((e,e,w*q-1-e,h*q-1-e),r*q-e*.8,fill=255); im.paste(g,(0,0),m); e2=int(k*3.6)*q; d.rounded_rectangle((e2,e2,w*q-1-e2,h*q-1-e2),r*q-e2*.7,outline=(255,255,255,120) if 0 else tuple(int(c*.45+255*.55) for c in u),width=max(2,int(k*.4)*q))
    for x in (e2*2.1,w*q-e2*2.1): c=h*q/2; R=k*1.7*q; d.ellipse((x-R,c-R+k*.5*q,x+R,c+R+k*.5*q),fill=KOYU); d.ellipse((x-R,c-R,x+R,c+R),fill=ALTIN); d.ellipse((x-R*.55,c-R*.65,x+R*.05,c-R*.1),fill=(255,240,190))
    return im.resize((w,h+k*2),Image.LANCZOS)
def zincir(z,x,y0,y1,k):
    im=Image.open(A+'ui_zincir.png').convert('RGBA'); w=int(k*4.6); h=round(w*im.height/im.width); im=im.resize((w,h),Image.LANCZOS); y=y1-h
    while y>y0-h: z.alpha_composite(im,(int(x-w/2),max(0,int(y)))) if y>=0 else z.alpha_composite(im.crop((0,int(-y),w,h)),(int(x-w/2),0)); y-=h*.93
def dalga(z,W,H,y,gen,faz,renk,kop):
    q=2; m=Image.new('L',(W*q,(H-y+gen*3)*q)); p=[(x,(gen*1.5+gen*math.sin(x/W/q*math.pi*2*2.6+faz)+gen*.35*math.sin(x/W/q*math.pi*2*5.1+faz*2))*q) for x in range(0,W*q+8,8)]; d=ImageDraw.Draw(m); d.polygon(p+[(W*q,m.height),(0,m.height)],fill=255); m=m.resize((W,H-y+gen*3),Image.LANCZOS); y0=int(y-gen*1.5)
    hh=min(m.height,H-y0); m=m.crop((0,0,W,hh)); f=Image.new('RGBA',(W,hh),kop+(255,)); f.putalpha(m); z.alpha_composite(f,(0,y0)); d2=int(gen*.62); m2=ImageChops.offset(m,0,d2); m2.paste(0,(0,0,W,d2)); f=Image.new('RGBA',(W,hh),renk+(255,)); f.putalpha(m2); z.alpha_composite(f,(0,y0))
def yaziz(d,xy,s,f,c,k,kr): d.text((xy[0],xy[1]+k*.9),s,font=f,fill=kr,anchor='mm',stroke_width=int(k),stroke_fill=kr); d.text(xy,s,font=f,fill=c,anchor='mm',stroke_width=int(k),stroke_fill=kr); d.text(xy,s,font=f,fill=c,anchor='mm')
def yap(l,i,W,H,ad):
    ek,u,a,tb,fg,yan,fe=SAHNE[i]; dar=W/H<.5; z=deniz(W,H,u,a); k=max(4,W//110); tw=int(W*.93); th=int(H*(.142 if dar else .150)); ty=int(H*(.030 if dar else .028)); tx=(W-tw)//2
    s=Image.open(f'{S}/{l}_{ek}.jpg').convert('RGB'); pw=int(W*(.80 if dar else (.84 if s.width/s.height>.6 else .66) if W/H<.6 else .72)); ph=round(pw*s.height/s.width); s=s.resize((pw,ph),Image.LANCZOS); px=(W-pw)//2; py=ty+th+int(W*(.062 if dar else .05)); fr=int(W*.021); rd=int(pw*.085)
    cw,ch=pw+2*fr,ph+2*fr; M=yuv(cw,ch,rd+fr); golge(z,M,(px-fr,py-fr),W//28,W//40,150)
    dk=yuv(cw+2*k,ch+2*k,rd+fr+k); z.paste(Image.new('RGBA',dk.size,KOYU+(255,)),(px-fr-k,py-fr-k+k//2),dk); z.paste(Image.new('RGBA',M.size,(250,252,255,255)),(px-fr,py-fr),M); z.paste(s.convert('RGBA'),(px,py),yuv(pw,ph,rd))
    d=ImageDraw.Draw(z)
    for x in (px-fr/2,px+pw+fr/2):
        for y in np.arange(py+rd*1.25,H,W*.17): R=fr*.27; d.ellipse((x-R,y-R+k*.2,x+R,y+R+k*.2),fill=(150,110,40)); d.ellipse((x-R,y-R,x+R,y+R),fill=ALTIN)
    for x in (tx+tw*.16,tx+tw*.84): zincir(z,x,0,ty+k*2,k); 
    T=emaye(tw,th,tb=='kir',k); golge(z,T.getchannel('A'),(tx,ty),W//50,W//60,120); z.alpha_composite(T,(tx,ty)); d=ImageDraw.Draw(z); p,q=YAZI[l][i]; ic=tw-k*22; f1=fnt(p,int(th*.27),ic); f2=fnt(q,int(th*.36),ic); kr=(120,18,20) if tb=='kir' else KOYU
    yaziz(d,(W/2,ty+th*.31),p,f1,(255,255,255),k*.55,kr); yaziz(d,(W/2,ty+th*.665),q,f2,(255,214,92),k*.75,kr)
    gen=int(W*.016); wy=int(H*.925) if dar else int(H*.915); koy=tuple(int(c*.86) for c in a); dalga(z,W,H,wy,gen,i*1.3+.6,tuple(int(c*.93+255*.07) for c in a),(236,250,255))
    g=fig(fg); fe=fe*(1 if dar else .80); gw=int(W*fe); gh=round(gw*g.height/g.width); g=g.resize((gw,gh),Image.LANCZOS); gx=int(W-gw*(.93 if fg.startswith('vapur') else 1.0)-W*.01) if yan>0 else int(W*.015); su=.12 if fg.startswith('vapur') else .05; gy=int(H*.962)-int(gh*(1-su)); golge(z,g.getchannel('A'),(gx,gy),W//45,W//70,110) if 1 else 0; z.alpha_composite(g,(max(0,gx),gy)) if gx+gw<=W else z.alpha_composite(g.crop((0,0,W-gx,gh)),(gx,gy))
    dalga(z,W,H,int(H*.962),gen,i*1.7+2.4,koy,(236,250,255)); z.convert('RGB').save(f'{O}/{ad}',quality=93)
def grafik(l):
    W,H=1024,500; z=deniz(W,H,(74,204,232),(10,112,186),.20); lo=Image.open(K+f"tools/art/cikti/logo_{'tr' if l=='tr' else 'en'}.png").convert('RGBA'); lo=lo.crop(lo.getbbox()); w=548; h=round(w*lo.height/lo.width); 
    if h>334: h=334; w=round(h*lo.width/lo.height)
    dalga(z,W,H,390,12,.4,(22,132,200),(236,250,255)); g=fig('vapur'); gh=432; g=g.resize((round(gh*g.width/g.height),gh),Image.LANCZOS); z.alpha_composite(g,(784-g.width//2,452-gh)); dalga(z,W,H,428,11,2.1,(10,100,170),(236,250,255)); lo=lo.resize((w,h),Image.LANCZOS); z.alpha_composite(lo,(290-w//2,18)); d=ImageDraw.Draw(z)
    T=emaye(524,96,True,5); z.alpha_composite(T,(28,364)); d=ImageDraw.Draw(z); s={'tr':'Kedileri vapura bindir!','en':'All aboard, kitties!','de':'Alle Katzen an Bord!','es':'¡Todos a bordo!','fr':'Tous les chats à bord !','pt':'Todos a bordo!','it':'Tutti a bordo!'}[l]; yaziz(d,(290,411),s,fnt(s,46,396),(255,255,255),3.4,(120,18,20)); z.convert('RGB').save(f'{O}/one_cikan_{l}.png')
for l in DL:
    if 'ek' in BY: grafik(l)
    for i in range(8):
        if 'ios' in BY: yap(l,i,1206,2622,f'ios_{l}_{i+1}.jpg')
        if 'ios69' in BY: yap(l,i,1320,2868,f'ios69_{l}_{i+1}.jpg')
        if 'play' in BY: yap(l,i,1080,1920,f'play_{l}_{i+1}.jpg')
        if 'ipad' in BY: yap(l,i,2064,2752,f'ipad_{l}_{i+1}.jpg'); yap(l,i,1440,2560,f'tab_{l}_{i+1}.jpg')      # ekranlar &boyut=1032x1376 turundan
if 'ek' in BY: Image.open(K+'PatiVapuru/Assets/Pati/Icon/app_icon_1024.png').convert('RGB').resize((512,512),Image.LANCZOS).save(O+'/play_ikon_512.png')
print('tamam')
