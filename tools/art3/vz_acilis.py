# Acilis gorselleri: oyunun kendi 3B ana sayfasindan (mini onizleme), Vizir kutugun ustunde el sallar, altinda yolda studyo amblemi. Yazisiz, her dilde ayni.
# python3 vz_acilis.py  -> Resources/Art/acilis_tam.png (1080x1920) + Resources/Art/acilis_yatay.png (2048x1536)
# D&S ACILIS STANDARDI (butun oyunlarda ayni): kahraman merkezi yukseklik %45-50; amblem merkezi (540,1580), gorunen en 170 px, altinda bulanik koyu golge; y 150-520 sakin (oyun logosu gelir).
# Dikey iPad ortadaki 3:4 alani (y 240-1680), uzun telefon ortadaki 887 pikseli (x 97-983) gosterir. th=2337: sahne uzun telefondaki ana sayfa oraninda cizilir, gecis atlamaz.
import os,subprocess
from PIL import Image,ImageFilter
K=os.path.dirname(os.path.abspath(__file__)); V=os.path.abspath(K+'/../../Vizir/Assets/Vizir'); D='ev ev=15 kat2=6 acilis=1 th=2337 us=230 as=89 ay=1.80 az=-.45 aol=.64 kol=.86 kz=-.3 sn=4 '
subprocess.run(['bash',K+'/mini/dene.sh','/tmp/_acilis.jpg','.5',D+'w=1080 h=1920',D+'w=2048 h=1536'],check=True)
def amblem(kay,cik,x,y,en):
    I=Image.open(kay).convert('RGBA'); m=Image.open(V+'/Marka/dsco_amblem.png').convert('RGBA'); m=m.crop(m.getchannel('A').point(lambda a:255 if a>24 else 0).getbbox()); m=m.resize((en,round(m.height*en/m.width)),Image.LANCZOS); p=(x-m.width//2,y-m.height//2); k=en/170
    g=Image.new('RGBA',I.size); g.paste((40,20,4,170),(p[0],p[1]+round(7*k)),m.getchannel('A')); I.alpha_composite(g.filter(ImageFilter.GaussianBlur(8*k))); I.alpha_composite(m,p); I.convert('RGB').save(cik,optimize=True); print(cik,I.size,os.path.getsize(cik)//1024,'KB',m.size)
amblem('/tmp/_dene0.png',V+'/Resources/Art/acilis_tam.png',540,1580,170); amblem('/tmp/_dene1.png',V+'/Resources/Art/acilis_yatay.png',1024,1264,136)
