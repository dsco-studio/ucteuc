"""Genis pencere ve acilis gorselleri: python3 tools/art/genis.py
perde.jpg (sutunun yanlari), acilis_tam.png (dikey acilis; yazisiz, her dilde ayni), Marka/acilis_yatay.png (yatay iPad acilisi)."""
import os
import numpy as np, cv2
from PIL import Image,ImageFilter,ImageDraw
H=os.path.dirname(os.path.abspath(__file__)); V=H+'/../../Vizir/Assets/Vizir'; O=V+'/Resources/Art/'; SUTUN=0.76
def kapla(im,w,h,cy=.5): r=max(w/im.width,h/im.height); im=im.resize((round(im.width*r)+1,round(im.height*r)+1),Image.LANCZOS); x=(im.width-w)//2; y=round((im.height-h)*cy); return im.crop((x,y,x+w,y+h))
# dikey acilis: bahce + ari + masadaki amblem. Her sey dikey iPad'in gosterdigi 3:4 orta alanin icinde (y 240-1680)
b=Image.open(O+'bg_ev.jpg').convert('RGBA'); a=Image.open(O+'ari_uc.png').resize((560,560),Image.LANCZOS)
g=Image.new('RGBA',b.size); gd=ImageDraw.Draw(g); gd.ellipse((390,1392,700,1446),fill=(60,30,8,120)); b.alpha_composite(g.filter(ImageFilter.GaussianBlur(16))); b.alpha_composite(a,(270,800))
m=Image.open(V+'/Marka/dsco_amblem.png').convert('RGBA'); m.thumbnail((170,170),Image.LANCZOS); g=Image.new('RGBA',b.size); g.paste((40,18,4,150),(540-m.width//2,1478),m.getchannel('A')); b.alpha_composite(g.filter(ImageFilter.GaussianBlur(9))); b.alpha_composite(m,((1080-m.width)//2,1468)); tam=b.convert('RGB'); tam.save(O+'acilis_tam.png')
# perde: ayni bahcenin bulanik, biraz koyu hali
p=kapla(Image.open(O+'bg_ev.jpg').convert('RGB'),1024,768,.60).filter(ImageFilter.GaussianBlur(11)); q=np.asarray(p).astype(np.float32); q=q*0.76+np.array([8,10,4],np.float32); p=Image.fromarray(q.clip(0,255).astype(np.uint8)); p.save(O+'perde.jpg',quality=88)
# yatay acilis: oyundaki sutun duzeniyle ayni
W,Hh=2048,1536; y=kapla(p,W,Hh); sw=round(Hh*SUTUN); x0=(W-sw)//2; g=Image.new('L',(W,Hh)); ImageDraw.Draw(g).rectangle((x0,0,x0+sw,Hh),fill=150); y=Image.composite(Image.new('RGB',(W,Hh),(30,20,5)),y,g.filter(ImageFilter.GaussianBlur(26))); y.paste(kapla(tam,sw,Hh),(x0,0)); y.save(V+'/Marka/acilis_yatay.png'); print('tamam',tam.size,p.size,y.size)
