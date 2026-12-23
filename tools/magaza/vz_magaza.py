"""Vizir magaza gorselleri (bu oyuna ozgu duzen): ustten akan bal + baslik, kahve cerceveli telefon, kosede Vizir.
python3 tools/magaza/vz_magaza.py <ekran_klasoru> <cikti> [ipad_ekran_klasoru]   (ekranlar: vizir-ekran dali, <dil>_<ad>.jpg; telefon 540x1170, iPad 1032x1376 turu, 2x)"""
import sys,os,math,random
from PIL import Image,ImageDraw,ImageFont,ImageFilter
S,O=sys.argv[1:3]; IP=sys.argv[3] if len(sys.argv)>3 else None; os.makedirs(O,exist_ok=True); R=os.path.dirname(os.path.abspath(__file__))+'/../../Vizir/Assets/Vizir/Resources/'; A=R+'Art/'; F=R+'Fonts/Baloo2-ExtraBold.ttf'
KAHVE=(74,42,18); KREM=(255,248,226); BAL=(255,196,52); BAL2=(240,154,20)
SAHNE=[('oyun45','bg_1','ari_uc'),('yarim74','bg_3','ari_dusun'),('mektup_oyun','bg_5','ari_kralice'),('koy','bg_4','ari_sevinc'),('sonsuz','bg_6','ari_uc'),('petek','bg_2','ari_kavanoz'),('ana','bg_4','ari_selam'),('harita','bg_1','ari_uc')]
YAZI={'tr':[('Kelimeyi çiz,','arıyı uçur!'),('Bütün çiçeklere','uğrayabilir misin?'),('Her gün yeni mektup:','gizli kelimeyi bul'),('Bal topla,','arı köyünü kur!'),('Bitmeyen gece:','Uzun Uçuş'),('Her harfe','kelimeler bul'),('Yüzlerce bölüm,','25 çiçekli çayır'),('Süre yok, can yok:','keyfine bak')],
 'en':[('Draw a word,','fly the bee!'),('Can you visit','every flower?'),('A new letter daily:','find the secret word'),('Gather honey,','build a bee village!'),('An endless night:','Long Flight'),('Find words','for every letter'),('Hundreds of levels,','25 flower meadows'),('No timers, no lives:','just relax')],
 'de':[('Zeichne ein Wort,','lass die Biene fliegen!'),('Schaffst du es','zu jeder Blume?'),('Jeden Tag ein Brief:','finde das Geheimwort'),('Sammle Honig,','baue ein Bienendorf!'),('Eine endlose Nacht:','der Lange Flug'),('Finde Wörter','zu jedem Buchstaben'),('Hunderte Level,','25 Blumenwiesen'),('Ohne Zeitdruck:','einfach entspannen')],
 'es':[('Dibuja una palabra','¡y haz volar a la abeja!'),('¿Podrás visitar','todas las flores?'),('Una carta cada día:','halla la palabra secreta'),('Reúne miel y','¡crea tu pueblo!'),('Una noche sin fin:','Vuelo Largo'),('Encuentra palabras','con cada letra'),('Cientos de niveles,','25 praderas en flor'),('Sin prisas ni vidas:','solo relájate')]}
def kapla(im,W,H): r=max(W/im.width,H/im.height); im=im.resize((round(im.width*r)+1,round(im.height*r)+1),Image.LANCZOS); x,y=(im.width-W)//2,(im.height-H)//2; return im.crop((x,y,x+W,y+H))
def font(s,b,w):
    f=ImageFont.truetype(F,b)
    while f.getlength(s)>w and b>20: b-=3; f=ImageFont.truetype(F,b)
    return f
def altigen(d,cx,cy,r,**k): d.polygon([(cx+r*math.sin(math.radians(60*i)),cy-r*math.cos(math.radians(60*i))) for i in range(6)],**k)
def bal(W,H,h,seed):
    """ustten akan bal (3x ornekleme)"""
    q=2; im=Image.new('L',(W*q,(h+W//5)*q)); d=ImageDraw.Draw(im); d.rectangle((0,0,W*q,h*q),fill=255); rr=random.Random(seed); x=0; sir=[]
    while x<W: g=rr.randint(W//14,W//7); u=rr.randint(W//30,W//7) if len(sir)%2==0 else -rr.randint(W//40,W//20); sir.append((x,g,u)); x+=g
    for x,g,u in sir:
        if u>0: d.rounded_rectangle((x*q,(h-W//12)*q,(x+g)*q,(h+u)*q),g*q//2,fill=255)
        else: d.pieslice(((x)*q,(h-g//2)*q,(x+g)*q,(h+g//2)*q),180,360,fill=0)
    m=im.resize((W,h+W//5),Image.LANCZOS); g=Image.new('RGBA',m.size); gd=ImageDraw.Draw(g)
    for y in range(m.height): t=y/m.height; gd.line((0,y,W,y),fill=tuple(int(a+(b-a)*t) for a,b in zip(BAL,BAL2))+(255,))
    g.putalpha(m); return g,m
def yap(l,i,W,H,ad,S=S):
    ek,zem,poz=SAHNE[i]; z=kapla(Image.open(A+zem+'.jpg').convert('RGB'),W,H).filter(ImageFilter.GaussianBlur(W//150)).convert('RGBA'); dar=W/H<.5; hb=int(H*(.205 if dar else .2)); b,m=bal(W,H,hb,i*7+3)
    ko=Image.new('RGBA',m.size,KAHVE+(255,)); ko.putalpha(m.filter(ImageFilter.MaxFilter(2*(W//200)+1))); z.alpha_composite(ko,(0,W//160)); z.alpha_composite(b,(0,0)); d=ImageDraw.Draw(z,'RGBA')
    r=W//13
    for y in range(-1,int(hb/(r*1.5))+1):
        for x in range(0,W//int(r*1.73)+2): 
            cx=x*r*1.732+(y%2)*r*.866; cy=y*r*1.5+r*.4
            if cy+r<hb*.96: altigen(d,cx,cy,r*.9,outline=(255,255,255,46),width=max(2,W//300))
    a,c=YAZI[l][i]; fa=font(a,int(W*.082),W*.88); fc=font(c,int(W*.108),W*.9); ya=hb*.50 if W/H<.5 else hb*.42; k=max(3,W//170)
    d.text((W/2,ya-fa.size*.42),a,font=fa,fill=KAHVE,anchor='mm'); d.text((W/2,ya+fc.size*.60),c,font=fc,fill=(255,255,255),anchor='mm',stroke_width=k*2,stroke_fill=KAHVE)
    s=Image.open(next(q for q in (f'{S}/{l}_{ek}.png',f'{S}/{l}_{ek}.jpg') if os.path.exists(q))).convert('RGB'); py=hb+int(W*.12); pw=int(W*(.76 if dar else (.84 if s.width/s.height>.6 else .64) if W/H<.6 else .70)); ph=round(pw*s.height/s.width); s=s.resize((pw,ph),Image.LANCZOS); px=(W-pw)//2; rd=pw//10; fr=W//46
    g=Image.new('RGBA',(W,H)); ImageDraw.Draw(g).rounded_rectangle((px-fr,py-fr+W//40,px+pw+fr,py+ph+fr+W//40),rd+fr,fill=(30,20,5,130)); z.alpha_composite(g.filter(ImageFilter.GaussianBlur(W//50))); q=2
    ce=Image.new('RGBA',((pw+2*fr)*q,(ph+2*fr)*q)); cd=ImageDraw.Draw(ce); cd.rounded_rectangle((0,0,ce.width-1,ce.height-1),(rd+fr)*q,fill=KAHVE+(255,)); e=fr*q//4; cd.rounded_rectangle((e,e,ce.width-1-e,ce.height-1-e),(rd+fr)*q-e,outline=BAL+(255,),width=e); ce=ce.resize((pw+2*fr,ph+2*fr),Image.LANCZOS)
    mk=Image.new('L',(pw*q,ph*q)); ImageDraw.Draw(mk).rounded_rectangle((0,0,pw*q-1,ph*q-1),rd*q,fill=255); mk=mk.resize((pw,ph),Image.LANCZOS)
    kat=Image.new('RGBA',(W,H)); kat.paste(ce,(px-fr,py-fr)); kat.paste(s,(px,py),mk); z.alpha_composite(kat)
    an=int(W*(.36 if dar else .30)); ar=Image.open(A+poz+'.png').resize((an,an),Image.LANCZOS); sag=i%2==0; ay=int(H*.985)-an if W/H<.5 else int(H*.97)-an; ax=W-an-W//60 if sag else W//60
    if ek=='petek': ay+=int(an*.30); ax-=int(an*.10)   # sayac yazisini kapatmasin
    poz=='ari_selam' or z.alpha_composite(ar,(ax,ay)); z.convert('RGB').save(f'{O}/{ad}',quality=92)
def grafik(l):
    W,H=1024,500; z=kapla(Image.open(A+'bg_1.jpg').convert('RGB'),W,2000).crop((0,560,W,560+H)).convert('RGBA'); z=kapla(Image.open(A+'bg_1.jpg').convert('RGB').crop((0,150,1080,680)),W,H).convert('RGBA')
    lo=Image.open(A+('logo_tr.png' if l=='tr' else 'logo_en.png')); lo=lo.resize((560,round(560*lo.height/lo.width)),Image.LANCZOS); z.alpha_composite(lo,(60,34)); ha={'tr':'KELİME','en':'FLIGHT','de':'BLUMEN','es':'FLORES'}[l]; s=96
    for k,c in enumerate(ha):
        hx=Image.open(A+('hex_bal' if k<3 else 'hex_secili' if k<5 else 'hex_ari')+'.png').resize((round(s*1.12),round(s*1.28)),Image.LANCZOS); x=66+k*(s+1); y=352+(0 if k%2==0 else 0); z.alpha_composite(hx,(x,y)); ImageDraw.Draw(z).text((x+s*.56,y+s*.63),c,font=ImageFont.truetype(F,58),fill=KAHVE,anchor='mm')
    a=Image.open(A+'ari_uc.png').resize((400,400),Image.LANCZOS); z.alpha_composite(a,(610,52)); z.convert('RGB').save(f'{O}/one_cikan_{l}.png')
for l in YAZI:
    grafik(l)
    for i in range(len(SAHNE)): yap(l,i,1320,2868,f'ios69_{l}_{i+1}.jpg'); yap(l,i,1080,1920,f'play_{l}_{i+1}.jpg'); IP and (yap(l,i,2064,2752,f'ipad_{l}_{i+1}.jpg',IP),yap(l,i,1440,2560,f'tab_{l}_{i+1}.jpg',IP))
Image.open(R+'../Icon/app_icon_1024.png').resize((512,512),Image.LANCZOS).save(O+'/play_ikon_512.png'); print('tamam')
