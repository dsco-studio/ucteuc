# Oyun muzikleri (kodla). mus_oyun1: 9/8 hafif Roman havasi, mus_oyun2: 4/4 mutfak bossasi, mus_ev: 3/4 apartman valsi
from sentez import *; import re,sys
C=os.path.dirname(os.path.abspath(__file__))+'/../../MisafirGeliyor/Assets/Misafir/Resources/Audio'
YR={'C':0,'D':2,'E':4,'F':5,'G':7,'A':9,'B':11}
def hz(n): m=re.fullmatch(r'([A-G])([#b]?)(\d)',n); return 440*2**((YR[m[1]]+(1 if m[2]=='#' else -1 if m[2]=='b' else 0)+12*(int(m[3])-4)-9)/12)
class Par:
    def __init__(s,sure): s.n=int(sure*SR); s.L=np.zeros(s.n+6*SR); s.R=np.zeros(s.n+6*SR)
    def koy(s,o,x,v=1.,pan=0.): k=int(o*SR); m=min(len(x),len(s.L)-k); s.L[k:k+m]+=x[:m]*v*np.sqrt(.5*(1-pan)); s.R[k:k+m]+=x[:m]*v*np.sqrt(.5*(1+pan))
    def al(s,yan=.16,sure=1.0):   # yanki + dongu sarma
        o=[]
        for i,x in enumerate((s.L,s.R)):
            h=lp(np.random.RandomState(11+i).normal(size=int(sure*SR)),4200)*np.exp(-t_(sure)/(sure*.24)); h[:int(.011*SR)]=0; h/=np.sqrt((h**2).sum()); y=x+fftconvolve(x,h)[:len(x)]*yan; k=y[s.n:]; y=y[:s.n].copy(); y[:len(k)]+=k[:s.n]; o.append(y)
        y=np.stack(o,1); y=np.tanh(y/np.percentile(np.abs(y),99.7)*.95); return y
def klarnet(f,s,v=1.):
    n=int((s+.08)*SR); t=np.arange(n)/SR; vb=1+.006*np.sin(2*np.pi*5.4*t)*np.clip((t-.18)/.25,0,1); g=1-.045*np.exp(-t/.028); ph=2*np.pi*np.cumsum(f*vb*g)/SR; x=sum(np.sin(ph*k)*a for k,a in ((1,1),(2,.07),(3,.42),(4,.05),(5,.20),(7,.10),(9,.05))); x=lp(x,min(5200,f*7)); e=np.clip(t/.030,0,1)*np.clip((s+.05-t)/.07,0,1)*(.86+.14*np.exp(-t/.25)); return (x+bp(rs.normal(size=n),900,4000)*.018)*e*v*.42
def akordeon(f,s,v=1.):
    n=int((s+.12)*SR); t=np.arange(n)/SR; x=sum(2*((f*d*t+i*.37)%1)-1 for i,d in enumerate((.9965,1.0,1.0038)))/3; x=lp(x,1900,2)+hp(lp(x,3800),1200)*.25; return x*np.clip(t/.07,0,1)*np.clip((s+.08-t)/.12,0,1)*v*.5
def dum(): t=t_(.42); return np.sin(2*np.pi*np.cumsum(np.linspace(118,78,len(t)))/SR)*np.exp(-t/.12)+lp(gur(.42),500)*np.exp(-t/.02)*.5
def tek(): t=t_(.16); return mod(365,(1,1.62,2.4,3.3),(.045,.03,.022,.014),(1,.7,.6,.4),.16)+bp(gur(.16),1800,7000)*np.exp(-t/.016)*.55
def ka(): t=t_(.12); return mod(410,(1,1.7,2.6),(.026,.018,.012),(1,.7,.4),.12)*.7+bp(gur(.12),2200,8000)*np.exp(-t/.012)*.40
def sal(a=.035): t=t_(.09); return hp(gur(.09),5600)*np.clip(t/.010,0,1)*np.exp(-t/a)
def firca(): t=t_(.22); return bp(gur(.22),900,5200)*np.clip(t/.006,0,1)*np.exp(-t/.055)
def davul(): t=t_(.32); return np.sin(2*np.pi*np.cumsum(np.linspace(96,52,len(t)))/SR)*np.exp(-t/.10)
def mel(p,enst,bas,bir,metin,v=1.,pan=0.,uz=1.0,okt=0,tuy=0.):
    """metin: 'B4:2 D5:1 -:3' ; bir: bir birimin suresi"""
    o=bas; r=np.random.RandomState(3)
    for k in metin.replace('|',' ').split():
        a,d=k.split(':'); d=float(d)
        if a!='-': p.koy(o+r.uniform(0,tuy),enst(hz(a)*2**okt,d*bir*uz),v*r.uniform(.90,1.06),pan)
        o+=d*bir
    return o
AK={'G':('G3','B3','D4'),'Am':('A3','C4','E4'),'D':('F#3','A3','D4'),'D7':('F#3','C4','D4'),'C':('G3','C4','E4'),'Em':('G3','B3','E4'),'F':('A3','C4','F4'),'Bb':('Bb3','D4','F4'),'Gm':('G3','Bb3','D4'),'C7':('G3','Bb3','E4'),'Dm':('A3','D4','F4'),'A7':('G3','A3','C#4'),'Fm':('Ab3','C4','F4'),'E7':('G#3','B3','D4'),'Am7':('G3','C4','E4'),'Fj':('A3','C4','E4'),'Dm7':('F3','C4','D4'),'G7':('F3','B3','D4')}
BA={'G':('G2','D2'),'Am':('A2','E2'),'D':('D2','A2'),'D7':('D2','A2'),'C':('C2','G2'),'Em':('E2','B2'),'F':('F2','C2'),'Bb':('Bb2','F2'),'Gm':('G2','D2'),'C7':('C2','G2'),'Dm':('D2','A2'),'A7':('A2','E2'),'Fm':('F2','C2'),'E7':('E2','B2'),'Am7':('A2','E2'),'Fj':('F2','C2'),'Dm7':('D2','A2'),'G7':('G2','D2')}
def oyun1():
    b=.182; ol=9*b; A='B4:2 D5:2 B4:2 G4:1 A4:1 B4:1 | D5:2 E5:1 D5:1 B4:2 G4:3 | C5:2 E5:2 C5:2 A4:1 B4:1 C5:1 | B4:2 A4:2 F#4:2 D4:3 | E5:2 C5:2 E5:2 G5:1 F#5:1 E5:1 | D5:2 B4:2 D5:2 B4:3 | C5:2 A4:2 F#4:2 A4:1 B4:1 C5:1 | B4:2 G4:2 G4:2 -:3'; aA=['G','G','Am','D','C','G','D7','G']
    B='G5:4 F#5:2 E5:3 | B4:2 E5:2 G5:2 F#5:1 E5:1 D5:1 | C5:4 E5:2 A5:3 | F#5:2 E5:2 D5:2 C5:1 B4:1 A4:1 | B4:4 D5:2 G5:3 | E5:2 G5:2 E5:2 C5:3 | D5:1 E5:1 F#5:2 E5:2 D5:1 C5:1 A4:1 | G4:4 -:5'; aB=['Em','Em','Am','D','G','C','D7','G']
    ak=aA+aA+aB+aA; p=Par(len(ak)*ol); mr=lambda f,s:marimba(f,max(.5,s*1.6)); r=np.random.RandomState(1)
    mel(p,mr,0,b,A,.55,-.12); mel(p,mr,8*ol,b,A,.40,-.2,okt=0); mel(p,klarnet,8*ol,b,A,.46,.10,.94); mel(p,klarnet,16*ol,b,B,.58,.08,.96); mel(p,mr,24*ol,b,A,.48,-.12); mel(p,mr,24*ol,b,A,.20,.25,okt=1)
    # ikinci sesli cevaplar
    for i in (3,7,11,15,27,31): mel(p,lambda f,s:ksp(f,.7,.7),i*ol+6*b,b,'D5:1 E5:1 F#5:1' if i%8==3 else 'G5:1 F#5:1 D5:1',.26,.35)
    D,T,Kk=dum(),tek(),ka()
    for i,a in enumerate(ak):
        o=i*ol; g=.85 if i>=8 else .62
        for k,x,v in ((0,D,1),(1,Kk,.35),(2,T,.62),(3,Kk,.30),(4,D,.70),(5,Kk,.32),(6,T,.72),(7,Kk,.42),(8,T,.50)): p.koy(o+k*b+r.uniform(0,.006),x,v*g*.62,.05 if x is D else .22)
        for k in range(9): p.koy(o+k*b,sal(.030 if k%2 else .045),(.11 if k in(0,2,4,6) else .07),-.35)
        x,y=BA[a]
        for k,n,s in ((0,x,2),(4,y,2),(6,x,3)): p.koy(o+k*b,ksp(hz(n)*1,s*b*1.5,.12),.78,0)
        for k in (2,6): [p.koy(o+k*b+j*.010,ksp(hz(n)*1,.42,.55),.20,-.30+.12*j) for j,n in enumerate(AK[a])]
        if i>=16 and i<24: [p.koy(o,akordeon(hz(n),ol*.92),.085,.30) for n in AK[a]]
    yaz('mus_oyun1',p.al(.15,.9),C,.80,4,False)
def oyun2():
    q=60/104; e=q/2; ol=4*q; ak=['Fj','Fj','Gm','C7','Am7','Dm','Gm','C7','Fj','F','Bb','Bb','F','Dm','Gm','F']; ak=ak+ak; p=Par(len(ak)*ol); r=np.random.RandomState(2); sw=lambda k:k*e+(.030 if k%2 else 0)
    M1='A4:3 C5:1 F5:2 E5:2 | C5:4 -:2 A4:1 C5:1 | D5:3 Bb4:1 G4:2 Bb4:2 | E5:3 D5:1 C5:4 | C5:3 E5:1 G5:2 E5:2 | F5:3 D5:1 A4:4 | Bb4:2 D5:2 F5:2 D5:2 | C5:4 -:4 | A4:3 C5:1 F5:2 E5:2 | F5:2 G5:2 A5:4 | Bb5:3 A5:1 F5:2 D5:2 | F5:4 -:2 D5:1 F5:1 | A5:3 F5:1 C5:2 F5:2 | D5:2 F5:2 A4:4 | Bb4:2 A4:2 G4:2 E4:2 | F4:4 -:4'
    fl=lambda f,s:klarnet(f,s*.9); mr=lambda f,s:marimba(f,max(.6,s*1.5)); mel(p,mr,0,e,M1,.56,-.10); mel(p,mr,16*ol,e,M1,.30,-.2); mel(p,fl,16*ol,e,M1,.40,.12,okt=0)
    for i,a in enumerate(ak):
        o=i*ol; x,y=BA[a]; [p.koy(o+sw(k),ksp(hz(n),d*e*1.4,.10),.80) for k,n,d in ((0,x,3),(3,y,1),(4,y,3),(7,x,1))]
        for k in (1,3,4,6) if i%2==0 else (0,2,3,5,7): [p.koy(o+sw(k)+j*.007,ksp(hz(n),.38,.5),.17,.28-.1*j) for j,n in enumerate(AK[a])]
        for k in range(8): p.koy(o+sw(k),sal(.028),.10 if k%2==0 else .065,-.32)
        p.koy(o,davul(),.42); p.koy(o+4*e,davul(),.30); p.koy(o+2*e,firca(),.16,.1); p.koy(o+6*e,firca(),.18,.1)
        if i%4==3: p.koy(o+7*e,tak_(),.14,.4)
        if i>=16: [p.koy(o,akordeon(hz(n),ol*.9),.060,-.32) for n in AK[a]]
    yaz('mus_oyun2',p.al(.16,1.0),C,.80,4,False)
def tak_(): return mod(1150,(1,1.5,2.4),(.05,.03,.02),(1,.5,.3),.2)
def ev():
    q=60/126; ol=3*q; ak=['C','Am','Dm7','G7','C','Am','Dm7','G7','Fj','G7','Em','Am','Dm7','G7','C','C']; ak=ak+ak; p=Par(len(ak)*ol); M='E5:2 G5:1 | C5:2 E5:1 | D5:1 E5:1 F5:1 | D5:3 | E5:2 G5:1 | A5:2 G5:1 | F5:1 E5:1 D5:1 | B4:3 | A4:2 C5:1 | B4:1 D5:1 G5:1 | E5:2 B4:1 | C5:3 | F5:1 E5:1 D5:1 | B4:1 A4:1 G4:1 | C5:3 | -:3'
    kt=lambda f,s:topla((0,can(f,max(1.0,s*1.6))*.55),(0,marimba(f,.8)*.45)); mel(p,kt,0,q,M,.46,-.08); mel(p,lambda f,s:akordeon(f,s*.92),16*ol,q,M,.40,.12); mel(p,kt,16*ol,q,M,.18,-.25,okt=1)
    for i,a in enumerate(ak):
        o=i*ol; x,y=BA[a]; p.koy(o,ksp(hz(x if i%2==0 else y),q*2.6,.10),.78)
        for k in (1,2): [p.koy(o+k*q+j*.008,ksp(hz(n),.5,.45),.20,.25-.1*j) for j,n in enumerate(AK[a])]; p.koy(o+k*q,firca(),.09,.15)
        p.koy(o,davul(),.22); [p.koy(o+k*q/2,sal(.025),.045,-.3) for k in range(6)]
    yaz('mus_ev',p.al(.20,1.3),C,.78,4,False)
if __name__=='__main__': [globals()[k]() for k in (sys.argv[1:] or ('oyun1','oyun2','ev'))]
