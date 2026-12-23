# Kardes kediler: ayni ponponlu bereyi takan, birbirinden ayrilmayan iki kedi; aralarinda kalp.
# python3 kardes.py model  -> Resources/Model/bere.bytes, kalp.bytes      python3 kardes.py ikon -> og_kardes.png (ikon.py ile ayni cikti klasoru)
import sys, math, numpy as np
from kedi import *; import parca as P, dunya as D
from sdf import *
def bere():   # taban z=0 (kafanin tepesi); kulaklarin arasina sigar
    k,b='FF6F91','FFFFFF'; p=[]
    prof=[(.176,.0,k,0),(.182,.045,k,0),(.174,.085,k,0),(.172,.087,b,0),(.156,.118,b,0),(.153,.120,k,0),(.120,.152,k,0),(.070,.176,k,0),(.001,.186,k,0)]
    p.append(P.donel(prof,(0,0,0),22,k,0,.12,None,50)); p.append(P.simit((0,0,.012),.172,.036,22,8,b,0,.10))   # katlanmis kenar
    def pf(q): return elips(q,(0,0,.225),(.074,.074,.068))+.010*np.sin(q[...,0]*70)*np.sin(q[...,1]*70)*np.sin(q[...,2]*70)
    V,F=orgu(pf,(-.12,-.12,.13),(.12,.12,.32),.014); N=egim(pf,V); p.append((V,F,N,np.tile(np.append(R(b),0),(len(V),1)),np.full(len(V),.05))); return p
def kalp(ren='FF4F7B'):   # merkez orijinde, eni ~.36
    def f(q): a=ayna(q); a[...,1]*=1.35; d=koni(a,(.010,0,-.138),(.080,0,.058),.030,.090); return bir(d,elips(q,(0,0,-.012),(.128,.078,.098)),.035)
    g=f
    V,F=orgu(g,(-.24,-.12,-.22),(.24,.12,.20),.014); N=egim(g,V); C=np.tile(np.append(R(ren),0),(len(V),1)); p=[(V,F,N,C,np.full(len(V),.75))]
    p.append(kure((-.080,-.066,.085),(.030,.010,.020),'FFFFFF',.9,10,7)); return p
if __name__=='__main__':
    is_=sys.argv[1]
    if is_=='model':
        sys.argv=[sys.argv[0]]; import disa; from goster import birles
        M=birles(bere()); disa.yaz('bere',M,False,uzak=.3); V,F,N,C,G=birles(kalp()); disa.yaz('kalp',(V,F,N,C,G),False,aoyok=True)
    if is_=='ikon':
        import ikon as I
        s=I.kur(512,24,0); a=16
        for x,do in ((-.40,a),(.40,-a)):
            I.ekle(I.kd(),I.RENK[int(sys.argv[2]) if len(sys.argv)>2 else 1],(x,0,0),do,1,ham=True); I.ekle(bere(),yer=(x,-.03,.985),don=(math.radians(8),0,0),ol=1.12)
        I.ekle(kalp(),yer=(0,-.12,1.42),ol=1.55); I.cek('og_kardes',s)
