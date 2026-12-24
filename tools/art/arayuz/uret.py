# oyuna giden arayuz parcalari -> Resources/Art/ab_*.png   (python3 uret.py)
import sys,shutil,json
from blok import *
O='/home/claude/ucteuc/UcteUc/Assets/UcteUc/Resources/Art/'
def yuz_yan(w=220,h=150,kal=18,kr=36,pad=20):
    """panel dugmeleri: boyanabilir beyaz yuz + ahsap yan (ayni tuval, ayni 9 dilim)"""
    X,Y=izgara(w+2*pad,h+kal+2*pad); X=X-pad; Y=Y-pad*.7; c1,a1,d1=_yuz_(X,Y,0,0,w,h,kr); kaydet(c1,a1,'ab_yuz')
    i=cv2.imread('ui/ab_yuz.png',-1); cv2.imwrite('ui/ab_yuz.png',i[21:21+252,30:30+330])      # golge payi yok: yuz kutuyu tam doldurur
    c2,a2,_=yan(X,Y,0,0,w,h,kal,kr,'C98F52'); c2=c2*(1-np.exp(-np.clip(d1,0,None)/3.0)*.45)[...,None]; kaydet(c2,a2,'ab_yan',(hx('2A1408'),np.clip(dusen(a2,2,6,6,.42)+dusen(a2,1,2,2,.22),0,.8)))
def _yuz_(X,Y,x0,y0,w,h,kr): 
    from blok import _yuz
    c,a,d=_yuz(X,Y,x0,y0,w,h,kr,'F6F6F6',.60,ovk=11,bombe=1.4); return c*1.06,a,d
yuz_yan()
blok(660,212,'ab_oyna','FFAE00',kal=30,kr=58,ovk=20,bombe=4); blok(222,214,'ab_karo','FFF6E2',kal=22,kr=40); cerceveli(900,140,'ab_levha',kr=46)
for a,r in (('ab_geri','4DB5EC'),('ab_karistir','FFCB2E'),('ab_miknatis','35C9A4'),('ab_yantez','FF8672')): blok(216,206,a,r,kal=26,kr=48)
daire(52,'ab_topuz','FFF6E2'); blok(236,78,'ab_hap','FFF6E2',kal=12,kr=39,ovk=10,bombe=1.2); blok(430,118,'ab_bolum','12958B',kal=20,kr=36); blok(430,118,'ab_bolum_zor','D8342F',kal=20,kr=36)
e=temel.Q; temel.Q=1.0; temel.K=1.0*temel.SS; tezgah('ab_tezgah'); ahsaptezgah('ab_tezgah2',W=1440,H=560); temel.Q=e; temel.K=e*temel.SS
for a in ('yuz','yan','oyna','karo','levha','geri','karistir','miknatis','yantez','topuz','hap','bolum','bolum_zor','tezgah','tezgah2'): shutil.copy(f'ui/ab_{a}.png',O+f'ab_{a}.png'); i=cv2.imread(f'ui/ab_{a}.png',-1); print(a,i.shape[1],i.shape[0])
