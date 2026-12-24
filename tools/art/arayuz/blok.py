# Ucte Uc arayuzu: boyali ahsap oyuncak bloklar. Cikti ui/*.png (Q=1.5 yogunluk)
from temel import *
import temel
temel.GUN=np.array([1.20,1.14,1.03]); temel.GOK=np.array([.48,.50,.55]); temel.YER=np.array([.36,.30,.24])
def kaydet(c,a,ad,golge=None): return son(c,a,ad,golge)
def _yuz(X,Y,x0,y0,w,h,kr,renk,par=.66,ovk=13,bombe=2.2,ahsapmi=False,koyu=.90,iz=.05):
    d=ykd(X,Y,x0,y0,x0+w,y0+h,kr); t=np.clip(-d,0,None); r=ovk; H=np.where(t<r,np.sqrt(np.maximum(r*r-(r-t)**2,0)),r)*.62; nx=(X-x0)/w*2-1; ny=(Y-y0)/h*2-1; H=H+bombe*(1-np.clip(ny,-1,1)**2)*(1-np.clip(nx,-1,1)**4*.5)*min(1,h/120)
    if ahsapmi: alb,kab=ahsap(X,Y,renk,'x',.011); kab=kab*.5
    else:
        g=gur(X/900+.13,Y/70)[...,0]; g2=gur(X/240,Y/240+.4)[...,1]; alb=lin(hx(renk))*np.ones(X.shape+(3,)); alb=alb*(1+iz*(g-.5)+.05*(g2-.5))[...,None]; kab=(g-.5)*.10
    v=np.clip((Y-y0)/h,0,1)[...,None]; alb=alb*(1.04*(1-v)+koyu*v); alb=alb*(1-.16*np.exp(-t/3.2))[...,None]+(.05*np.exp(-t/2.0))[...,None]
    c=cizdir(H,alb,par,0.0,ao=1-.25*np.exp(-t/4),kab=kab)
    # vitrin parlagi: ustte genis yumusak, kosede kisa parlak
    ust=np.exp(-((Y-y0-h*.17)/(h*.10+4))**2)*np.clip((t-7)/9,0,1)*(1-np.clip(np.abs(nx)-.55,0,1)*1.6).clip(0,1)*.055
    c=c+ust[...,None]*(alb*2.2+.35 if not ahsapmi else .4)
    return c,aa(d),d
def yan(X,Y,x0,y0,w,h,kal,kr,renk,ahsapmi=True):
    d=ykd(X,Y,x0,y0,x0+w,y0+h+kal,kr); v=np.clip((Y-(y0+h-kr*.30))/(kal+kr*.30),0,1)
    if ahsapmi: alb,_=ahsap(X,Y,renk,'x',.013)
    else: alb=lin(hx(renk))*np.ones(X.shape+(3,))
    nx=np.abs((X-x0)/w*2-1); kose=np.clip((nx-(1-2*kr/w))/(2*kr/w),0,1); c=alb*(1.02-.42*v-.38*kose**2)[...,None]
    alt=np.clip(-d,0,None); c=c*(1-.35*np.exp(-alt/2.4))[...,None]; return c,aa(d),d
def blok(w,h,ad,renk,yanrenk='C98F52',kal=22,kr=40,pad=26,yanahsap=True,par=.66,golge=.50,**k):
    X,Y=izgara(w+2*pad,h+kal+2*pad); X=X-pad; Y=Y-pad*.7; c1,a1,d1=_yuz(X,Y,0,0,w,h,kr,renk,par,**k); c2,a2,d2=yan(X,Y,0,0,w,h,kal,kr,yanrenk,yanahsap)
    dud=np.exp(-np.clip(d1,0,None)/3.0)*.45; c2=c2*(1-dud)[...,None]; c=c1*a1[...,None]+c2*(1-a1[...,None]); A=np.maximum(a1,a2)
    g=(hx('2A1408'),np.clip(dusen(a2,3,9,8,golge)+dusen(a2,1,3,2,golge*.55),0,.85)) if golge else None
    return kaydet(c,A,ad,g)
def daire(r,ad,renk,yanrenk='C98F52',kal=14,pad=20,**k): return blok(2*r,2*r,ad,renk,yanrenk,kal,r-.01,pad,**k)
def cerceveli(w,h,ad,ic='FFF4DE',cer='D49A58',kr=44,kal=18,bor=20,pad=26,golge=.5):
    """ahsap cerceveli krem levha"""
    X,Y=izgara(w+2*pad,h+kal+2*pad); X=X-pad; Y=Y-pad*.7; c1,a1,d1=_yuz(X,Y,0,0,w,h,kr,cer,.5,ovk=9,bombe=.0,ahsapmi=True); c2,a2,_=yan(X,Y,0,0,w,h,kal,kr,'A86C38')
    d=ykd(X,Y,bor,bor,w-bor,h-bor,max(8,kr-bor)); m=aa(d); t=np.clip(-d,0,None); alb=lin(hx(ic))*np.ones(X.shape+(3,)); alb=alb*(1-.34*np.exp(-t/6)-.05*np.clip(Y/h,0,1))[...,None]; H=np.zeros_like(X); ci=cizdir(H,alb,.35,0,ao=1-.4*np.exp(-t/7)); ust=np.exp(-np.clip(Y-bor,0,None)/10)*.22; ci=ci*(1-ust)[...,None]
    c1=c1*(1-m[...,None])+ci*m[...,None]; c2=c2*(1-np.exp(-np.clip(d1,0,None)/3.0)*.45)[...,None]; c=c1*a1[...,None]+c2*(1-a1[...,None]); A=np.maximum(a1,a2)
    return kaydet(c,A,ad,(hx('2A1408'),np.clip(dusen(a2,3,9,8,golge)+dusen(a2,1,3,2,golge*.5),0,.85)))
def dusuk(f):      # genis parcalar tek ornekle cizilir (bellek)
    def g(*a,**k):
        e=(temel.K,temel.SS); temel.K,temel.SS=temel.Q,1
        try: return f(*a,**k)
        finally: temel.K,temel.SS=e
    return g
@dusuk
def tezgah(ad='tezgah',W=1500,H=760,ust=62,ser=125,kirmizi='BF302B',krem='FFF1DA',cizgi=False):
    """pazar tezgahi: ustte kalin ahsap tabla, altinda kumas etek (yatayda dikissiz: ser*2 ile bolunur). 25 Ara 2026: tek renk, goz yormaz; cizgi=True eski cizgili hali"""
    X,Y=izgara(W,H+40); Y=Y-40
    # kumas
    p=((X-W/2)/ser+.5); s=np.floor(p)%2; e=np.abs((p%1)-.5)*2; ky=lin(hx(kirmizi)); kr=lin(hx(krem)); m=np.clip((((p%2)-1))*ser*K*.0+0,0,1)
    kap=yum(-.012,.012,np.sin(np.pi*p)) if cizgi else np.ones_like(X); alb=kr*(1-kap[...,None])+ky*kap[...,None]; dal=np.sin(2*np.pi*(p*.5+.12))*.5+.5; dal2=np.sin(2*np.pi*(p*1.0+.3))*.5+.5; v=np.clip((Y-ust)/(H-ust),0,1)
    g=gur(X/W*4,Y/300)[...,0]; f=(.80+.26*dal*.6+.14*dal2*.5)*(1-.20*v)*(1+.06*(g-.5)); tk=gur(X/W*60,Y/26)[...,1]; f=f*(1+.05*(tk-.5)); c=alb*f[...,None]*np.array([1.30,1.25,1.17]); gol=np.exp(-np.clip(Y-ust,0,None)/22)*.60; c=c*(1-gol)[...,None]
    # tabla
    t=np.clip(Y/ust,0,1); ta,kab=ahsap(X*(1440/W),Y+300,'D69A57','x',.0111*1); 
    Hh=np.where(Y<16,np.sqrt(np.maximum(256-(16-np.clip(Y,0,16))**2,0)),16)*.8-np.where(Y>ust-12,((Y-(ust-12))/12)**2*7,0); tabla=cizdir(Hh,ta*(1.08-.30*t)[...,None],.45,0,kab=kab*.5); ma=(aa(-Y)*aa(Y-ust))[...,None]; c=c*(1-ma)+tabla*ma; A=aa(-Y)
    return kaydet(c,A,ad,(hx('2A1408'),np.clip(dusen(A,0,-10,12,.45),0,.6)))
@dusuk
def ahsaptezgah(ad='tezgah2',W=1440,H=420,ust=46):
    """bolum ici alt tezgah: ahsap tabla + dikey boyali tahtalar"""
    X,Y=izgara(W,H+40); Y=Y-40; en=160; p=X/en; u=(p%1); ta,kab=ahsap(X,Y,'EBC48C','y',.012,(0,0)); fark=np.array([1.0,.965,1.02,.98,1.01,.955,1.03,.985,1.0])[np.floor(p).astype(int)%9]; t=np.minimum(u,1-u)*en; Hh=np.where(t<7,np.sqrt(np.maximum(49-(7-t)**2,0)),7)*.7; v=np.clip((Y-ust)/(H-ust),0,1)
    c=cizdir(Hh,ta*(fark*(1-.16*v))[...,None],.30,0,ao=1-.5*np.exp(-t/2.2),kab=kab*.5); c=c*(1-np.exp(-np.clip(Y-ust,0,None)/20)*.55)[...,None]
    for bx in np.arange(en/2,W,en):
        vh=np.hypot(X-bx,Y-(ust+34)); m=aa(vh-6.5)[...,None]; c=c*(1-.35*np.exp(-np.clip(vh-6.5,0,None)/3)[...,None]*(1-m)); c=c*(1-m)+lin(hx('8C5A2E'))*(1.15-.05*vh[...,None])*m
    tb,kb=ahsap(X,Y+500,'C98A4A','x',.0111); Hs=np.where(Y<13,np.sqrt(np.maximum(169-(13-np.clip(Y,0,13))**2,0)),13)*.8-np.where(Y>ust-10,((Y-(ust-10))/10)**2*6,0); tabla=cizdir(Hs,tb*(1.10-.28*np.clip(Y/ust,0,1))[...,None],.45,0,kab=kb*.5); ma=(aa(-Y)*aa(Y-ust))[...,None]; c=c*(1-ma)+tabla*ma; A=aa(-Y)
    return kaydet(c,A,ad,(hx('2A1408'),np.clip(dusen(A,0,-10,12,.45),0,.6)))
if __name__=='__main__':
    import time; t=time.time()
    blok(660,212,'oyna','FFAE00',kal=30,kr=58,ovk=20,bombe=4); blok(222,214,'karo','FFF6E2',kal=22,kr=40); cerceveli(900,140,'levha',kr=46); tezgah(); ahsaptezgah(H=560)
    for a,r in (('gu_geri','4DB5EC'),('gu_karistir','FFCB2E'),('gu_miknatis','35C9A4'),('gu_yan','FF8672')): blok(216,206,a,r,kal=26,kr=48)
    daire(52,'topuz','FFF6E2'); blok(236,78,'hap','FFF6E2',kal=12,kr=39,ovk=10,bombe=1.2); blok(430,118,'bolum','12958B',kal=20,kr=36); blok(430,118,'bolum_zor','D8342F',kal=20,kr=36); print('%.0f sn'%(time.time()-t))
