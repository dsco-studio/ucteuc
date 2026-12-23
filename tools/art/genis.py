"""Genis pencere ve acilis gorselleri: python3 genis.py  (kaynak: Resources/Art; cikti: Art/perde.jpg, Marka/acilis_yatay.png, Art/acilis_tam.png)"""
import os
import numpy as np
from PIL import Image,ImageFilter,ImageDraw
H=os.path.dirname(os.path.abspath(__file__)); V=H+'/../../PatiVapuru/Assets/Pati/'; O=V+'Resources/Art/'; SUTUN=0.76
def kapla(im,w,h,cy=.5): r=max(w/im.width,h/im.height); im=im.resize((round(im.width*r)+1,round(im.height*r)+1),Image.LANCZOS); x=(im.width-w)//2; y=round((im.height-h)*cy); return im.crop((x,y,x+w,y+h))
# dikey acilis: vapur sahnesi (tools/art/model/afis.py acilis) + amblem. Hepsi dikey iPad'in gosterdigi 3:4 orta alanda (y 240-1680)
b=Image.open(H+'/acilis_ham.png').convert('RGBA'); m=Image.open(V+'Marka/dsco_amblem.png').convert('RGBA'); m.thumbnail((150,150),Image.LANCZOS); g=Image.new('RGBA',b.size); g.paste((4,50,95,130),((1080-m.width)//2,1510),m.getchannel('A')); b.alpha_composite(g.filter(ImageFilter.GaussianBlur(8))); b.alpha_composite(m,((1080-m.width)//2,1504)); b.convert('RGB').save(O+'acilis_tam.png')
p=kapla(Image.open(O+'acilis_tam.png').convert('RGB'),1024,768,.38).filter(ImageFilter.GaussianBlur(17)); q=np.asarray(p).astype(np.float32)*0.78+np.array([2,8,14],np.float32); p=Image.fromarray(q.clip(0,255).astype(np.uint8)); p.save(O+'perde.jpg',quality=88)
# yatay acilis: oyundaki sutun duzeniyle ayni
tam=Image.open(O+'acilis_tam.png').convert('RGB'); W,Hh=2048,1536; y=kapla(p,W,Hh); sw=round(Hh*SUTUN); x0=(W-sw)//2; g=Image.new('L',(W,Hh)); ImageDraw.Draw(g).rectangle((x0,0,x0+sw,Hh),fill=150)
y=Image.composite(Image.new('RGB',(W,Hh),(16,10,6)),y,g.filter(ImageFilter.GaussianBlur(26))); y.paste(kapla(tam,sw,Hh),(x0,0)); y.save(V+'Marka/acilis_yatay.png'); print('tamam',tam.size,p.size,y.size)
