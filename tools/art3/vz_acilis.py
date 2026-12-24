# Acilis gorselleri: oyunun kendi 3B ana sayfasindan (mini onizleme), Vizir kutugun ustunde, kutugun onunde studyo amblemi. Yazisiz, her dilde ayni.
# python3 vz_acilis.py  -> Resources/Art/acilis_tam.png (1080x1920) + Marka/acilis_yatay.png (2048x1536)
# Dikey iPad ortadaki 3:4 alani (y 240-1680), uzun telefon ortadaki 887 pikseli (x 96-983) gosterir: onemli her sey oranin icinde.
import os,subprocess
from PIL import Image,ImageFilter
K=os.path.dirname(os.path.abspath(__file__)); V=os.path.abspath(K+'/../../Vizir/Assets/Vizir'); D='ev ev=15 kat2=6 acilis=1 ay=1.60 az=-.45 aol=.50 kol=.80 us=0 as=0 sn=4 '
subprocess.run(['bash',K+'/mini/dene.sh','/tmp/_acilis.jpg','.5',D+'w=1080 h=1920',D+'w=2048 h=1536'],check=True)
def amblem(kay,cik,x,y,b):
    I=Image.open(kay).convert('RGBA'); m=Image.open(V+'/Marka/dsco_amblem.png').convert('RGBA'); m=m.crop(m.getbbox()); m.thumbnail((b,b),Image.LANCZOS); p=(x-m.width//2,y-m.height//2)
    g=Image.new('RGBA',I.size); g.paste((28,12,2,200),(p[0]+3,p[1]+7),m.getchannel('A')); I.alpha_composite(g.filter(ImageFilter.GaussianBlur(7))); I.alpha_composite(m,p); I.convert('RGB').save(cik,optimize=True); print(cik,I.size,os.path.getsize(cik)//1024,'KB')
amblem('/tmp/_dene0.png',V+'/Resources/Art/acilis_tam.png',540,1318,212); amblem('/tmp/_dene1.png',V+'/Marka/acilis_yatay.png',1024,1050,170)
