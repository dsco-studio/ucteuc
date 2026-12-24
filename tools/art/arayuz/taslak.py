# Ucte Uc yeni arayuz taslagi: gercek oyun karesi + yeni parcalar (1080 birim = 1080 px)
import cv2,numpy as np,sys,os
from PIL import Image,ImageDraw,ImageFont,ImageFilter
ART='/home/claude/ucteuc/UcteUc/Assets/UcteUc/Resources/Art/'; FNT='/home/claude/ucteuc/UcteUc/Assets/UcteUc/Resources/Fonts/Rowdies-Bold.ttf'
Q=1.5; KAH=(74,38,20,255); KREM=(255,247,230,255)
def ac(f): return Image.open(f).convert('RGBA')
def ui(ad,ol=1.0): i=ac(f'ui/{ad}.png'); return i.resize((round(i.width/Q*ol),round(i.height/Q*ol)),Image.LANCZOS)
def koy(b,i,cx,cy): b.alpha_composite(i,(round(cx-i.width/2),round(cy-i.height/2)))
def ikon(b,ad,cx,cy,boy,golge=True,tam=None):
    i=ac(tam or ART+ad+'.png'); k=boy/max(i.size); i=i.resize((max(1,round(i.width*k)),max(1,round(i.height*k))),Image.LANCZOS)
    if golge: g=Image.new('RGBA',b.size); g.paste((60,28,10,110),(round(cx-i.width/2)+3,round(cy-i.height/2)+7),i.getchannel('A')); b.alpha_composite(g.filter(ImageFilter.GaussianBlur(5)))
    koy(b,i,cx,cy)
def yaz(b,s,cx,cy,pt,renk=KREM,dis=None,dk=0,yer='mm',en=None,gol=0):
    f=ImageFont.truetype(FNT,pt); 
    while en and ImageDraw.Draw(b).textlength(s,font=f)>en and pt>14: pt-=1; f=ImageFont.truetype(FNT,pt)
    L=Image.new('RGBA',b.size); d=ImageDraw.Draw(L)
    if gol: d.text((cx,cy+gol),s,font=f,fill=(dis or KAH)[:3]+(255,),anchor=yer,stroke_width=dk,stroke_fill=(dis or KAH)[:3]+(255,))
    d.text((cx,cy),s,font=f,fill=renk,anchor=yer,stroke_width=dk,stroke_fill=dis or (0,0,0,0)); b.alpha_composite(L); return f
def rozet(b,cx,cy,s,renk=(216,52,47,255),r=31):
    K=4; w=(2*r+12)*K; L=Image.new('RGBA',(w,w)); d=ImageDraw.Draw(L); c=w/2; d.ellipse((c-(r+4)*K,c-(r+4)*K,c+(r+4)*K,c+(r+4)*K),fill=(255,247,230,255)); d.ellipse((c-(r-1)*K,c-(r-1)*K,c+(r-1)*K,c+(r-1)*K),fill=renk); L=L.resize((w//K,w//K),Image.LANCZOS)
    g=Image.new('RGBA',b.size); g.paste((50,20,8,120),(round(cx-L.width/2),round(cy-L.height/2)+5),L.getchannel('A')); b.alpha_composite(g.filter(ImageFilter.GaussianBlur(4))); koy(b,L,cx,cy); yaz(b,s,cx,cy-1,36)
def hap(b,x0,y0,x1,y1,renk,ic=None):
    K=3; L=Image.new('RGBA',(round((x1-x0)*K),round((y1-y0)*K))); d=ImageDraw.Draw(L); d.rounded_rectangle((0,0,L.width-1,L.height-1),radius=L.height/2,fill=renk); L=L.resize((round(x1-x0),round(y1-y0)),Image.LANCZOS); b.alpha_composite(L,(round(x0),round(y0)))
def ip(b,x,y0,y1): d=ImageDraw.Draw(b); d.line((x,y0,x,y1),fill=(120,78,40,255),width=9); d.line((x-2,y0,x-2,y1),fill=(214,164,104,255),width=4)
def ust(b,sek,yildiz=None,y=92):
    koy(b,ui('topuz'),84,y+6); ikon(b,'ic_settings',84,y,66,False)
    koy(b,ui('hap'),1080-140,y+8); ikon(b,'ic_coin',1080-140-86,y+1,82); yaz(b,sek,1080-140+26,y,42,KAH,en=130)
    if yildiz is not None: koy(b,ui('hap'),1080-396,y+8); ikon(b,'ic_star',1080-396-86,y+1,82); yaz(b,yildiz,1080-396+26,y,42,KAH,en=130)
def tez(b,ad,yust):
    t=ui(ad); x=0
    kat=Image.new('RGBA',b.size); s=t.crop((0,0,t.width,t.height)); k0=(t.width-1080)//2; kat.alpha_composite(s.crop((k0,0,k0+1080,min(t.height,b.height-(yust-40)))),(0,yust-40)); b.alpha_composite(kat)
def ev(zem,cik,alt=94):
    b=ac(zem).resize((1080,2338),Image.LANCZOS); H=b.height; S=H-alt
    e=ac('/home/claude/hw/uu_z/ev.jpg').resize((1080,2338),Image.LANCZOS); m=Image.new('L',b.size); ImageDraw.Draw(m).rectangle((300,120,790,632),fill=255); b.paste(e,(0,0),m.filter(ImageFilter.GaussianBlur(5)))
    yt=S-452; tez(b,'tezgah',yt)
    # logo
    l=ac(ART+'logo_tr.png'); a=np.array(l)[...,3]; 
    k=min(620/l.width,470/l.height); l=l.resize((round(l.width*k),round(l.height*k)),Image.LANCZOS); koy(b,l,540,400)
    # bolum oncesi guclendiriciler: tezgahin ustunde iki kucuk blok
    for x,ic,ad,r in ((128,'ic_apprentice','Çırak','gu_geri'),(952,'ic_slot','Bereket','gu_miknatis')):
        t=ui(r,.80); koy(b,t,x,yt-78); ikon(b,ic,x,yt-104,112); yaz(b,ad,x,yt-34,27,KREM,KAH,4,en=150); rozet(b,x+74,yt-160,'1',r=28)
    # Oyna: tezgahin ustunde duran buyuk blok
    koy(b,ui('oyna',.94),540,yt-104); yaz(b,'OYNA',540,yt-150,104,KREM,(176,84,8,255),9,gol=7); yaz(b,'Bölüm 34',540,yt-62,44,(122,58,8,255))
    # dukkan levhasi: tezgahin onune cakili
    ly=yt+132; koy(b,ui('levha'),540,ly); ikon(b,'es_lokum_00',160,ly-10,108); yaz(b,'Lokumcu',232,ly-38,40,KAH,yer='lm'); 
    hap(b,232,ly-10,760,ly+30,(222,194,150,255)); hap(b,236,ly-6,236+524*.65,ly+26,(18,149,139,255)); yaz(b,'13/20',496,ly+9,28,KREM,(60,30,14,255),4); ikon(b,'ic_chest',886,ly-14,110)
    # dort karo
    for i,(ic,ad) in enumerate((('ic_shop','Çarşı'),('ic_book','Sepetler'),('ic_medal','Haftalık'),('ic_daily','Günlük'))):
        x=540+(i-1.5)*250; y=S-122; koy(b,ui('karo'),x,y+12); ikon(b,ic if ic!='ic_medal' else 'es_saat_00',x,y-24,136,tam=None if ic!='ic_medal' else hafta()); yaz(b,ad,x,y+74,33,KAH,en=196)
        if ad=='Günlük': rozet(b,x+92,y-88,'!',r=26)
        if ad=='Sepetler': rozet(b,x+92,y-88,'1',(46,160,104,255),r=26)
    ust(b,'300','97'); b.convert('RGB').save(cik,quality=93)
def hafta():
    import glob; return ART+'es_saat_00.png'
def bolum(zem,cik,alt=94,yt=1985,zor=True):
    b=ac(zem).resize((1080,2338),Image.LANCZOS); S=b.height-alt; tez(b,'tezgah2',yt)
    for i,(r,ic,ad,n) in enumerate((('gu_geri','ic_undo','Geri Al','2'),('gu_karistir','ic_shuffle','Karıştır','2'),('gu_miknatis','ic_magnet','Mıknatıs','2'),('gu_yan','ic_side','Yan Tezgâh','2'))):
        x=540+(i-1.5)*252; y=(yt+46+b.height-alt*.35)/2+6; koy(b,ui(r,1.03),x,y); ikon(b,ic,x,y-36,138); yaz(b,ad,x,y+56,33,KREM,KAH,5,en=196); rozet(b,x+96,y-104,n,r=30)
    y=96
    for x in (400,680): ip(b,x,0,y-40)
    koy(b,ui('bolum_zor' if zor else 'bolum'),540,y+4); yaz(b,'Bölüm 34',540,y-4,54,KREM,(110,18,16,255) if zor else (6,80,76,255),5)
    if zor: hap(b,464,y+48,616,y+94,(255,247,230,255)); yaz(b,'ZOR',540,y+70,31,(200,40,36,255))
    ust(b,'1300',y=92); b.convert('RGB').save(cik,quality=93)
if __name__=='__main__': 
    if 'ev' in sys.argv: ev(sys.argv[2],'cik/ev_yeni.jpg')
    if 'bolum' in sys.argv: bolum(sys.argv[2],'cik/bolum_yeni.jpg')
