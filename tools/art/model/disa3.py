# 1.0 (23) ekleri: balikci sandigi (gunluk hediye) ve gece feneri
import sys; sys.argv=[sys.argv[0]]+sys.argv[1:]
from disa import *; import ikon as I, dunya as D, parca as P
def sandik():
    p=[]; W,L,Hh=1.10,.78,.50
    for s in (-1,1):
        for k in range(3): p.append(P.kutu((0,s*L/2,.10+k*.16),(W,.055,.135),.018,['E7B77C','DDA96B','EDC48E'][k],0,.08,1))
        for k in range(3): p.append(P.kutu((s*W/2,0,.10+k*.16),(.055,L-.02,.135),.018,['DDA96B','EDC48E','E7B77C'][k],0,.08,1))
        for q in (-1,1): p.append(P.kutu((s*(W/2-.02),q*(L/2-.02),.24),(.11,.11,.54),.02,'B98350',0,.05,1))
    p.append(P.kutu((0,0,.03),(W-.04,L-.04,.06),.02,'A9744A',0,.05,1)); p.append(P.kutu((0,0,.30),(W-.10,L-.10,.10),.03,'CFEFFA',0,.5,1))   # buz
    r=np.random.RandomState(5)
    for (x,y,z,a,b,ren) in ((-.26,.06,.50,18,-14,'FF9F2E'),(.22,-.08,.52,-24,10,'37A6F2'),(-.02,.16,.60,8,-26,'FF6FA0')):
        M=I.rot('z',a)@I.rot('y',b); b_=I.balik(ren); V,F,N,C,G=b_[0]; V2,F2=azalt(V,F,700); from scipy.spatial import cKDTree; _,ix=cKDTree(V).query(V2); p+=I.dnd([(V2,F2,N[ix],C[ix],G[ix])]+b_[1:],M,(x,y,z),.52)
    p.append(P.simit((0,-L/2-.06,.27),.235,.062,28,10,'FFFFFF',0,.45,rot('x',90),lambda a:'E5484D' if int((a+.39)/(np.pi/4))%2==0 else 'FFFFFF'))   # can simidi
    return p
def fener():
    return [P.donel([(.075,0,'B98350',0),(.075,.03,'2B4A7A',0),(.045,.07,'2B4A7A',0),(.04,1.02,'2B4A7A',0),(.09,1.05,'2B4A7A',0),(.10,1.08,'2B4A7A',0)],(0,0,0),14,parlak=.4),P.donel([(.085,1.08),(.125,1.22),(.095,1.34)],(0,0,0),16,'FFE9A0',0,1),P.donel([(.13,1.34,'2B4A7A',0),(.05,1.44,'2B4A7A',0),(.001,1.46,'2B4A7A',0)],(0,0,0),16,parlak=.4)]
yaz('sandik',birles(sandik()),False); yaz('fener',birles(fener()))
