# Brandali vapur: gri govde + branda + baca; branda uzerinde pati izi
from goster import *; from vapur import vapur, olcu, anahat, W, SIRA; import parca as P, dunya as D
from sdf import *
def ortu(r):
    L,a=olcu(r); by=a+.25+r*SIRA+.22+.02; hep=vapur(r); p=[hep[0]]+hep[1:1+2*max(2,r)]+[x for x in hep if False]
    V,F,N,C,G=p[0]; C=C.copy(); m=C[:,3:4]; C[:,:3]=C[:,:3]*(1-m)+C[:,:3]*R('8EA2C6')*m; C[:,3]=0; p[0]=(V,F,N,C,G)
    f=lambda q: np.maximum(bir(super_(q,(0,a+.25+(r*SIRA+.22)/2,.52),(.63,(r*SIRA+.22)/2+.10,.33),4),super_(q,(0,by+.31,.60),(.56,.42,.36),3.4),.14)+.010*np.sin(q[...,1]*13)*np.clip(1.25-q[...,2]*1.3,0,1),-(q[...,2]-.40))
    def boya(V,N):
        s=(np.abs(((V[:,1:2]+5)%.5)-.25)<.125); C=np.where(s,R('F4F6FB'),R('9FB4D6')); 
        return C
    V,F=orgu(f,(-.8,a-.1,.36),(.8,-a+.1,1.05),.054); N=egim(f,V); C=np.concatenate([boya(V,N),np.zeros((len(V),1))],1); p.append((V,F,N,C,np.full(len(V),.12)))
    p.append(P.donel([(.165,.86,'8EA2C6',0),(.155,.98,'FFFFFF',0),(.152,1.05,'8EA2C6',0),(.146,1.13,'2E3140',0),(.150,1.19,'2E3140',0),(.118,1.19,'16181F',0),(.110,1.12,'16181F',0),(.002,1.12,'16181F',0)],(0,by+.25,0),18,parlak=.35))
    cy=a+.25+(r*SIRA+.22)/2; p.append(P.donel([(.37,.80,'4E6FA6',0),(.36,.862,'4E6FA6',0),(.33,.872,'4E6FA6',0),(.001,.876,'4E6FA6',0)],(0,cy,0),28,parlak=.12)); k=lambda x,y,rx,ry: kure((x,cy+y,.872),(rx,ry,.022),'FFFFFF',.15,16,8)
    p+=[k(0,-.085,.135,.105),k(-.195,.055,.052,.066),k(-.075,.155,.056,.070),k(.075,.155,.056,.070),k(.195,.055,.052,.066)]
    return p
if __name__=='__main__':
    import sys
    if len(sys.argv)>1 and sys.argv[1]=='goster':
        import ikon as I; s=I.kur(512,58,0); 
        for i,r in enumerate((2,3,4)): I.ekle(ortu(r),yer=((i-1)*1.7,0,0))
        I.cek('_ortu',s)
        s=I.kur(512,40,-24); I.ekle(ortu(3)); I.cek('og_ortu',s)
    else:
        sys.argv=[sys.argv[0]]; from disa import yaz
        for r in (2,3,4): yaz(f'ortu{r*2}',birles(ortu(r)),False)
