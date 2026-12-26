# Oyun sesleri (kodla): python3 efekt.py -> Resources/Audio/sfx_*.ogg
from sentez import *
C=os.path.dirname(os.path.abspath(__file__))+'/../../MisafirGeliyor/Assets/Misafir/Resources/Audio'
def tik(): x=mod(1650,(1,2.4),(.018,.008),(1,.4),.09); x[:200]+=gur(200/SR)[:200]*.25*np.linspace(1,0,200); return x
def tak(f=330,s=.22,g=.4): x=mod(f,(1,2.31,4.1,6.3),(.060,.038,.02,.012),(1,.6,.35,.2),s); n=int(.006*SR); x[:n]+=gur(.006)*g*np.linspace(1,0,n); return x
def olmaz(): f=lambda a:np.sin(2*np.pi*np.cumsum(np.linspace(a,a*.72,int(.11*SR)))/SR)*zarf(int(.11*SR),.003,.05); return topla((0,f(230)),(.105,f(190)))
def pat(): t=t_(.26); f=np.linspace(170,70,len(t)); return np.sin(2*np.pi*np.cumsum(f)/SR)*np.exp(-t/.055)+lp(gur(.26),900)*np.exp(-t/.028)*.9+tak(250,.26,.2)[:len(t)]*.35
def sepet(): return oda(topla((0,marimba(698.5,.7)),(.012,marimba(1396.9,.5)*.28)),.25,.10)
def dolap(): return oda(topla((0,tak(210,.3,.7)),(.035,tak(300,.2,.4)*.45)),.3,.16,2600)
def vin():
    n=int(.30*SR); x=gur(.30); y=np.zeros(n); k=16
    for i in range(k): a=np.sin(np.pi*(i+.5)/k); f=600+1900*a; s=slice(i*n//k,(i+1)*n//k); q=bp(x,f*.7,f*1.45); w=np.clip(1-np.abs(np.arange(n)/n*k-(i+.5)),0,1); y+=q*w*a
    return y
def tamam(): return oda(topla(*[(i*.075,marimba(f,.8)*(.8+.05*i)) for i,f in enumerate((523.3,659.3,784,1046.5))],(.30,can(2093,.7)*.16)),.4,.14)
def gicirti():
    s=.95; n=int(s*SR); t=t_(s); hiz=38+34*np.sin(t*5.2)**2+22*t; ph=np.cumsum(hiz)/SR; d=np.zeros(n); k=np.where(np.diff(np.floor(ph))>0)[0]; d[k]=1+.3*rs.normal(size=len(k)); y=sum(bp(d,f*.93,f*1.07,1)*g for f,g in ((620,1),(1180,1.1),(1950,.8),(3050,.4))); return y*np.clip(t/.05,0,1)*np.clip((s-t)/.08,0,1)*(.6+.6*t)
def patlama():
    s=1.7; t=t_(s); b=np.sin(2*np.pi*np.cumsum(np.interp(t,[0,.25,1],[95,42,34]))/SR)*np.exp(-t/.26)*1.3+lp(gur(s),1400)*np.exp(-t/.10)*1.2; L=[(0,b)]
    for i in range(34): o=.05+rs.uniform(0,1)**1.4*1.05; f=rs.choice([180,240,320,430,560,760]); x=tak(f*rs.uniform(.9,1.1),.25,.5)*rs.uniform(.15,.5)*(1-.55*o); L.append((o,x))
    for i in range(5): o=.12+rs.uniform(0,.8); L.append((o,mod(rs.uniform(900,1900),(1,1.52,2.3,3.1),(.16,.12,.08,.05),(1,.7,.5,.3),.6)*.14))   # tencere tangirtisi
    L.append((1.15,mod(1240,(1,1.48,2.17),(.25,.2,.1),(1,.6,.4),.5)*np.sin(2*np.pi*13*t_(.5))**2*.16)); return oda(topla(*L),.6,.22,3000)
def sap(): s=.24; t=t_(s); return bp(gur(s),900,3800)*np.exp(-t/.018)*2.2+lp(gur(s),700)*np.exp(-t/.04)*1.2+np.sin(2*np.pi*150*t)*np.exp(-t/.05)*.7
def supur(): st=lambda:hp(bp(gur(.24),1200,6500),1000)*np.sin(np.pi*np.clip(t_(.24)/.24,0,1))**1.6; return topla((0,st()),(.21,st()*.9),(.42,st()*.8))
def supurge():
    s=1.75; t=t_(s); f=np.interp(t,[0,.35,1.35,1.75],[60,205,215,70]); ph=2*np.pi*np.cumsum(f)/SR; x=sum(np.sin(ph*k+.7*k)*g for k,g in ((1,1),(2,.7),(3,.5),(5,.35),(8,.22),(13,.12))); a=np.interp(t,[0,.25,1.4,1.75],[0,1,1,0]); return (x*.35+bp(gur(s),500,3600)*.55)*a
def zil(): return oda(topla((0,can(659.3,1.3)),(.40,can(523.3,1.6)*1.05)),.6,.16)
def kapi(): return oda(topla((0,tak(520,.12,.5)*.7),(.07,tak(340,.16,.5)*.8),(.14,gicirti()[:int(.45*SR)]*np.linspace(1,0,int(.45*SR))*.30)),.35,.16,2600)
def hop(): n=int(.13*SR); f=np.linspace(260,560,n)**1.0; return np.sin(2*np.pi*np.cumsum(f)/SR)*zarf(n,.004,.05)+tak(240,.13,.15)[:n]*.25
def konus(f0,hz,sey,for_=1.):   # anlamsiz mirildanma: formantli heceler
    V={'a':(760,1250,2600),'e':(480,1900,2550),'i':(300,2250,3000),'o':(480,860,2500),'u':(320,760,2300)}; L=[]; o=0
    for i,h in enumerate(sey):
        s=hz*rs.uniform(.85,1.2); n=int(s*SR); t=np.arange(n)/SR; f=f0*(1+.10*np.sin(i*1.9)+.05*rs.uniform(-1,1))*(1+.10*np.sin(np.pi*t/s)-.08*t/s)*(1+.012*np.sin(2*np.pi*6*t)); ph=np.cumsum(f)/SR; k=(ph%1); src=(1-2*k)*.6+np.where(k<.35,np.sin(np.pi*k/.35),0)*.6-.2; y=sum(bp(src,q*for_*.86,q*for_*1.16,1)*g for q,g in zip(V[h],(1,.62,.22))); y*=np.clip(t/.018,0,1)*np.clip((s-t)/.03,0,1); m=int(.016*SR); y[:m]+=bp(gur(.016),1500,5000)*.25; L.append((o,y)); o+=s*.94
    return topla(*L)
def kazan():
    N=dict(C=523.3,D=587.3,E=659.3,F=698.5,G=784,A=880,B=987.8,c=1046.5,e=1318.5,g=1568); L=[]
    for o,k in ((0,'G'),(.13,'G'),(.26,'G'),(.39,'c'),(.66,'A'),(.79,'c'),(.92,'e'),(1.22,'g')): L.append((o,marimba(N[k],.9)*.9)); L.append((o,ksp(N[k]/2,.6,.6)*.45))
    for o,ak in ((.39,(261.6,329.6,392)),(.92,(349.2,440,523.3)),(1.22,(392,523.3,659.3,784))): [L.append((o+j*.008,ksp(f,1.3,.5)*.38)) for j,f in enumerate(ak)]
    for o in (0,.13,.26,.39,.66,.79,.92,1.22): L.append((o,hp(gur(.05),5000)*np.exp(-t_(.05)/.012)*.30))
    L.append((1.24,can(2093,1.1)*.10)); L.append((.39,np.sin(2*np.pi*130.8*t_(.4))*np.exp(-t_(.4)/.16)*.6)); L.append((1.22,np.sin(2*np.pi*130.8*t_(.7))*np.exp(-t_(.7)/.25)*.6)); return oda(topla(*L),.7,.18)
def uzgun():   # komik "vak vak vaaak" (borulu)
    L=[]; o=0
    for f,s in ((311.1,.24),(293.7,.24),(277.2,.24),(261.6,.85)):
        n=int(s*SR); t=np.arange(n)/SR; vib=1+(.018*np.sin(2*np.pi*5.6*t)*np.clip((t-.12)/.2,0,1) if s>.5 else 0); ph=np.cumsum(f*vib*(1-.05*np.clip((t-s*.55)/s,0,1)))/SR; x=2*(ph%1)-1; w=np.sin(np.pi*np.clip(t/s,0,1))**.5; y=sum(lp(x,c,2)*g for c,g in ((700,.8),(1500,.5)))*np.clip(t/.02,0,1)*np.clip((s-t)/.05,0,1); y=y*(.7+.3*w); L.append((o,y)); o+=s*1.04
    return oda(topla(*L),.5,.16,3000)
def altin(): return topla((0,can(1975.5,.5)*.8),(.065,can(2637,.8)))
if __name__=='__main__':
    for ad,x,tp in (('tik',tik(),.5),('olmaz',olmaz(),.6),('pat',pat(),.8),('sepet',sepet(),.75),('dolap',dolap(),.8),('vin',vin(),.6),('tamam',tamam(),.8),('gicirti',gicirti(),.7),('patlama',patlama(),.95),('sap',sap(),.9),('supur',supur(),.6),('supurge',supurge(),.7),('zil',zil(),.8),('kapi',kapi(),.7),('hop',hop(),.6),('konus1',konus(215,.115,'eaiouae'),.7),('konus2',konus(108,.13,'oaueoa',.92),.75),('konus3',konus(330,.10,'iaeiaea',1.18),.65),('kazan',kazan(),.85),('uzgun',uzgun(),.75),('altin',altin(),.6)): yaz('sfx_'+ad,x,C,tp)
    # ev ambiyansi: cok hafif saat tik taki + oda ugultusu (16 sn dongu)
    n=16*SR; u=lp(gur(16),220)*.5; u=u*np.ones(n); z=np.zeros(n)
    for i in range(16): k=int(i*SR)+200; q=tak(1250 if i%2 else 980,.08,.3)*(.5 if i%2 else .42); z[k:k+len(q)]+=q
    f=4000; m=np.linspace(0,1,f); u[:f]=u[:f]*m+u[-f:]*(1-m); yaz('amb_ev',norm(u,.10)+z*.10,C,.22,3,False)
