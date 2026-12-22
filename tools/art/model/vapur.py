# Vapur modeli. ileri yon +y. satir: oturma sirasi (kapasite = 2*satir)
import numpy as np
from kedi import R, rot, kure
import parca as P
W=1.36; SIRA=0.50; YAN=0.275; GZ=0.66     # GZ: kedilerin oturdugu yukseklik
def olcu(satir): 
    L=satir*SIRA+1.62; arka=-L/2; return L,arka
def koltuk(satir):   # koltuk merkezleri (arkadan one)
    L,a=olcu(satir); y0=a+0.36+SIRA/2; return [(s*YAN,y0+i*SIRA) for i in range(satir) for s in (-1,1)]
def anahat(satir):
    L,a=olcu(satir)
    def f(ol,n=44):
        t=np.linspace(0,2*np.pi,n,endpoint=False); x=np.sin(t); y=-np.cos(t)   # -y kictan baslar
        # kic: yuvarlak kose; bas: sivrilen
        w=W/2*ol; e=2/3.4
        X=np.sign(x)*np.abs(x)**e*w; Y=np.where(y<0,np.sign(y)*np.abs(y)**e,y)
        kic=a*(1-(1-ol)*0.35)+0.42; bas=-a*(1-(1-ol)*0.55)-0.95
        Yy=np.where(y<0,kic+Y*0.42*1.0,bas+Y**1.0*0.95)
        k=np.clip((Yy-bas)/0.95,0,1); X=np.where(y>=0,np.sign(x)*w*np.sqrt(np.clip(1-k**1.75,0,1)),X)
        return np.column_stack([X,Yy])
    return f
def vapur(satir):
    L,a=olcu(satir); A=anahat(satir); Pp=[]
    # govde: su alti koyu, renkli bordo, beyaz serit, kupeste
    Pp.append(P.cati(A,[(0.80,-0.10),(0.93,0.07),(0.965,0.20),(0.99,0.33),(1.012,0.36),(1.005,0.465),(0.925,0.475),(0.905,0.40)],
        [('C0C0CE',1),('F4F4FA',1),('FFFFFF',0),('FFFFFF',0),('FFFFFF',1),('FFFFFF',1),('E9E9F2',1)],kapak=1,kapakrenk=('E9C08A',0),parlak=0.35))
    # lastik usturmacalar
    for s in (-1,1):
        for k in range(max(2,satir)):
            y=a+0.55+k*(L-1.55)/max(1,satir-1) if satir>1 else 0
            Pp.append(P.simit((s*(W/2+0.0),y,0.245),0.085,0.036,12,6,'3A3F4D',0,0.05,rot('y',90)))
    # salon
    sl=satir*SIRA+0.22; sy=a+0.25+sl/2; Pp.append(P.kutu((0,sy,0.52),(1.14,sl,0.27),0.06,'FFFFFF',0,0.25))
    np_=satir+1
    for s in (-1,1):
        for k in range(np_):
            y=sy-sl/2+sl*(k+0.5)/np_; Pp.append(P.kutu((s*0.572,y,0.525),(0.02,sl/np_*0.62,0.115),0.009,'2F6E9E',0,0.9,1))
    # guverte + koltuk minderleri
    Pp.append(P.kutu((0,sy,GZ-0.012),(1.02,sl-0.12,0.03),0.012,'F0CB95',0,0.1,1))
    for (x,y) in koltuk(satir): Pp.append(P.donel([(0.0,GZ-0.005),(0.165,GZ-0.005),(0.175,GZ+0.012),(0.15,GZ+0.026),(0.0,GZ+0.026)][1:]+[(0.001,GZ+0.026)],(x,y,0),16,'FFFFFF',0.55,0.1))
    # korkuluk
    zz=GZ+0.115
    for s in (-1,1): Pp.append(P.kutu((s*0.535,sy,zz),(0.035,sl-0.08,0.035),0.017,'FFFFFF',0,0.4,1))
    Pp.append(P.kutu((0,sy-sl/2+0.045,zz),(1.07,0.035,0.035),0.017,'FFFFFF',0,0.4,1))
    for s in (-1,1):
        for k in range(satir+1): Pp.append(P.kutu((s*0.535,sy-sl/2+0.05+(sl-0.10)*k/satir,GZ+0.05),(0.03,0.03,0.13),0.012,'FFFFFF',0,0.4,1))
    # baca (salonun onunde) ve kaptan koskü
    by=sy+sl/2+0.02
    Pp.append(P.kutu((0,by+0.30,0.61),(0.92,0.50,0.40),0.075,'FFFFFF',0,0.25,2,None,(0.94,0.92)))
    Pp.append(P.kutu((0,by+0.31,0.695),(0.90,0.505,0.13),0.045,'27557F',0,0.95,2))
    for x in (-0.30,-0.10,0.10,0.30): Pp.append(P.kutu((x,by+0.31,0.695),(0.028,0.52,0.135),0.01,'FFFFFF',0,0.2,1))
    Pp.append(P.kutu((0,by+0.31,0.80),(0.99,0.60,0.075),0.036,'FFFFFF',1,0.35))
    Pp.append(P.donel([(0.165,0.82,'FFFFFF',1),(0.155,0.98,'FFFFFF',0),(0.152,1.05,'FFFFFF',1),(0.146,1.13,'2E3140',0),(0.150,1.19,'2E3140',0),(0.118,1.19,'16181F',0),(0.110,1.12,'16181F',0),(0.002,1.12,'16181F',0)],(0,by+0.25,0),18,parlak=0.35))
    # direk + bayrak, fener, can simidi
    Pp.append(P.donel([(0.016,0.83),(0.012,1.16),(0.001,1.165)],(0,by+0.53,0),8,'FFFFFF',0,0.3)); Pp.append(kure((0,by+0.53,1.17),(0.035,)*3,'FFD23F',0.8,10,7))
    for s in (-1,1): Pp.append(P.simit((s*0.475,by+0.30,0.545),0.068,0.026,16,7,parlak=0.3,don=rot('y',90),renkf=lambda t:'FF6A3D' if int(t/(np.pi/4))%2==0 else 'FFFFFF'))
    # bas ustu halat babasi
    Pp.append(P.donel([(0.05,0.40),(0.04,0.47),(0.06,0.49),(0.055,0.52),(0.001,0.525)],(0,by+0.80,0),10,'6B7283',0,0.4))
    return Pp
