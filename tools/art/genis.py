"""Genis pencere ve acilis gorselleri: python3 genis.py  (kaynak: Resources/Art; cikti: Art/perde.jpg, Marka/acilis_yatay.png, Art/Acilis/acilis_tam.png)"""
import os
import numpy as np
from PIL import Image,ImageFilter,ImageDraw
H=os.path.dirname(os.path.abspath(__file__)); V=H+'/../../UcteUc/Assets/UcteUc/'; O=V+'Resources/Art/'; SUTUN=0.76
def kapla(im,w,h,cy=.5): r=max(w/im.width,h/im.height); im=im.resize((round(im.width*r)+1,round(im.height*r)+1),Image.LANCZOS); x=(im.width-w)//2; y=round((im.height-h)*cy); return im.crop((x,y,x+w,y+h))
# dikey acilis: carsi + Hayri Usta + uc ayni karo + amblem (yazisiz; her dilde ayni). Hepsi dikey iPad'in gosterdigi 3:4 orta alanda (y 240-1680)
b=kapla(Image.open(O+'bg_home.png').convert('RGB'),1080,1920).filter(ImageFilter.GaussianBlur(2.2)).convert('RGBA')
isik=Image.new('L',(1080,1920)); ImageDraw.Draw(isik).ellipse((90,430,990,1330),fill=150); b.alpha_composite(Image.merge('RGBA',(*[Image.new('L',(1080,1920),c) for c in (255,226,160)],isik.filter(ImageFilter.GaussianBlur(120)))))
u=Image.open(O+'pamuk_cheer.png').convert('RGBA').resize((820,820),Image.LANCZOS)
def golge(im,x,y,dy,bl,al): g=Image.new('RGBA',b.size); g.paste((30,14,4,al),(x,y+dy),im.getchannel('A')); b.alpha_composite(g.filter(ImageFilter.GaussianBlur(bl)))
golge(u,130,470,24,26,120); b.alpha_composite(u,(130,470))
k=Image.open(O+'karo.png').convert('RGBA'); e=Image.open(O+'es_cini_00.png').convert('RGBA'); e=e.crop(e.getchannel('A').getbbox()); e.thumbnail((176,176),Image.LANCZOS)
for i,(x,yy,a) in enumerate(((178,1196,7),(626,1196,-7),(402,1172,0))):
    t=Image.new('RGBA',(276,302)); t.alpha_composite(k.resize((276,302),Image.LANCZOS)); t.alpha_composite(e,((276-e.width)//2,136-e.height//2)); t=t.rotate(a,Image.BICUBIC,expand=True); golge(t,x,yy,18,14,130); b.alpha_composite(t,(x,yy))
m=Image.open(V+'Marka/dsco_amblem.png').convert('RGBA'); m.thumbnail((168,168),Image.LANCZOS); golge(m,(1080-m.width)//2,1506,8,8,150); b.alpha_composite(m,((1080-m.width)//2,1506)); os.makedirs(O+'Acilis',exist_ok=True); b.convert('RGB').save(O+'Acilis/acilis_tam.png')
p=kapla(Image.open(O+'bg_home.png').convert('RGB'),1024,768,.40).filter(ImageFilter.GaussianBlur(11)); q=np.asarray(p).astype(np.float32)*0.66+np.array([8,5,3],np.float32); p=Image.fromarray(q.clip(0,255).astype(np.uint8)); p.save(O+'perde.jpg',quality=88)
# yatay acilis: oyundaki sutun duzeniyle ayni
tam=Image.open(O+'Acilis/acilis_tam.png').convert('RGB'); W,Hh=2048,1536; y=kapla(p,W,Hh); sw=round(Hh*SUTUN); x0=(W-sw)//2; g=Image.new('L',(W,Hh)); ImageDraw.Draw(g).rectangle((x0,0,x0+sw,Hh),fill=150)
y=Image.composite(Image.new('RGB',(W,Hh),(16,10,6)),y,g.filter(ImageFilter.GaussianBlur(26))); y.paste(kapla(tam,sw,Hh),(x0,0)); y.save(V+'Marka/acilis_yatay.png'); print('tamam',tam.size,p.size,y.size)
