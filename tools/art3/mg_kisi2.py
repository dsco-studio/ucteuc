# Apartman sakinleri, ikinci takim
from mg_kisi import *; from mg_kisi import _puan
def baba():
    t='F0B98C'; el='5E8C6A'; L=yumurta([(.10,koyu('5A4A3E',.8),KUMAS),(.46,'5A4A3E',KUMAS),(1.0,el,YUN),(2*HH,t,DUZ)]); sac='5A3A2A'
    def kes(p): return np.maximum(np.minimum(-p[...,1]-.10,1.92-.18*np.abs(p[...,0]+.25)-p[...,2]),1.22-p[...,2])
    L.append(kabuk(.080,kes,ek=lambda p:elips(p,(-.14,-.30,2.13),(.50,.32,.16)),renk=sac,mal=TUY,par=.18,hedef=2400)); L+=goz(z=1.48)+gozluk('2B3A67',r=.158)+kas(sac,z=1.735,egim=-.10,kal=.036)+burun(kar(t,'E58E7A',.35),z=1.34,r=.088)+agiz('gul',z=1.13)+yanak(z=1.24)
    P=[yuz(x,.99-.30*(1-(abs(x)/.26)),.02) for x in np.linspace(-.26,.26,9)]; L.append(boru(P,.040,6,renk='FFF3DC',mal=KUMAS)); L.append(levha([(-.20,.0),(.20,.0),(0,-.27)],.03,.01,1,renk='FFFFFF',mal=KUMAS).don('x',84).yer(0,-.835,.985))
    for z in (.58,.44): L.append(kure(.034,.02,.034,8,5,renk='FFF3DC',par=.5).yer(*yuz(0,z,.0)))
    for s in (1,-1): L.append(kure(.095,.055,.125,10,7,renk=t,par=.3).yer(s*.735,.02,1.40))
    k,b=kol(el,t,1,38,.36,mal=YUN); L+=k; k,b2=kol(el,t,-1,38,.36,mal=YUN); L+=k; return L
def dede():
    t='EFC09A'; el='B5524A'; L=yumurta([(.10,koyu('6A6F86',.8),KUMAS),(.50,'6A6F86',KUMAS),(1.0,'F4F1EA',KUMAS),(2*HH,t,DUZ)]); sac='F4F1EA'
    def kes(p): return np.maximum(np.minimum(-p[...,1]+.02,2.6-p[...,2]),np.maximum(1.30-p[...,2],np.minimum(p[...,2]-1.78,1)))
    L.append(kabuk(.095,kes,renk=sac,mal=TUY,par=.1,hedef=1600))
    def sk(p): yz=(1-np.hypot(p[...,0]/.50,(p[...,2]-1.62)/.42))*.4; return np.maximum(np.maximum(yz,p[...,2]-1.56),np.maximum(p[...,1]+.02,(.62+.62*np.abs(p[...,0])**1.35+.022*np.cos(p[...,0]*22))-p[...,2]))
    L.append(kabuk(.10,sk,alt=.40,ek=lambda p:koni(p,(0,-.80,.98),(0,-.86,.62),.20,.07),renk=sac,mal=TUY,par=.08,hedef=2600))
    for s in (1,-1): P=egri([yuz(s*.02,1.235,.060),yuz(s*.13,1.215,.075),yuz(s*.25,1.19,.065),yuz(s*.33,1.22,.050)],8); L.append(boru(P,np.array([.070,.078,.078,.072,.060,.045,.030,.012]),8,renk='FFFFFF',mal=TUY,par=.1)); L.append(kure(.10,.055,.13,10,7,renk=t,par=.3).yer(s*.735,-.02,1.46))
    L+=goz(z=1.50,s=.92)+gozluk('8A6A3A',z=1.49,r=.150)+kas('FFFFFF',z=1.73,egim=-.22,kal=.050)+burun(kar(t,'E58E7A',.5),z=1.36,r=.110,b=1.1)+yanak(z=1.27,x=.44)
    for s in (1,-1): L.append(boru([yuz(s*(.30-.02*i),.98-.09*i,.02) for i in range(7)],.045,6,yas=.4,renk=el,mal=KUMAS)); L.append(kure(.04,.02,.04,8,5,renk='F6CF6E',mal=METAL,par=.7).yer(*yuz(s*.19,.50,.03)))
    k,b=kol('F4F1EA',t,1,24,.34); L+=k; k,b2=kol('F4F1EA',t,-1,24,.34); L+=k; g=b+np.array([.03,-.05,0]); L.append(boru(egri([(g[0],g[1],.02),(g[0],g[1],g[2]+.10),(g[0]-.02,g[1]-.10,g[2]+.26),(g[0]-.04,g[1]-.26,g[2]+.20)],16),.038,8,renk='8A4F2A',mal=AHSAP,par=.5)); return L
def nine():
    t='EDBE98'; el='8E6BB0'; L=yumurta([(.10,koyu(el,.8),YUN),(1.0,el,YUN),(2*HH,t,DUZ)]); ort='FFFDF6'
    def kes(p): yuzde=(1-np.hypot(p[...,0]/.56,(p[...,2]-1.43)/.49))*.42; return np.maximum(np.minimum(yuzde,-p[...,1]-.02),.92-p[...,2])
    L.append(kabuk(.075,kes,ek=lambda p:np.minimum(koni(p,(0,-.70,.96),(-.24,-.78,.66),.12,.08),koni(p,(0,-.70,.96),(.24,-.78,.66),.12,.08)),alt=.4,renk=ort,mal=KUMAS,par=.15,hedef=3000)); r=np.random.RandomState(3); L.append(yuz_kenar(.565,.500,1.43,.060,.030,renk='E8503A',mal=KUMAS,par=.2))
    for i in range(22): a=2*np.pi*i/22; c=yuz(math.cos(a)*.60,1.43+math.sin(a)*.535,.075); L.append(kure(.030,nu=6,nv=4,renk=['E8503A','F6B432','2F9E8F'][i%3],mal=KUMAS,par=.2).yer(*c))
    L.append(boru([yuz(x,1.80-.05*(x/.3)**2,.02) for x in np.linspace(-.34,.34,9)],.050,7,renk='E9E6EE',mal=TUY)); L+=goz(z=1.45,s=.88)+gozluk('C9A24A',z=1.42,r=.145)+kas('D9D3DF',z=1.66,egim=-.20,kal=.030)+burun(kar(t,'E58E7A',.4),z=1.31,r=.078)+agiz('gul',z=1.13,w=.12)+yanak(z=1.23)
    for i in range(14): a=-1.35+i*2.7/13; q=float(yr(.62))+.04; L.append(kure(.045,.03,.075,6,4,renk='FFF3DC',mal=YUN).yer(math.sin(a)*q,-math.cos(a)*q,.60))
    k,b=kol(el,t,1,16,.30,one=.48,mal=YUN); L+=k; k,b2=kol(el,t,-1,16,.30,one=.48,mal=YUN); L+=k; m=(b+b2)/2+np.array([0,-.06,.06]); L.append(kure(.21,nu=14,nv=9,renk='F2709C',mal=YUN,par=.1).yer(*m)); 
    for ax,d in (('x',20),('y',60),('x',-50)): L.append(simit(.215,.018,20,5,renk='F78FB3',mal=YUN).don(ax,d).yer(*m))
    for s in (1,-1): L.append(boru([m+np.array([-s*.34,-.02,.30]),m+np.array([s*.10,.0,-.05])],.018,6,renk='E9C48A',mal=AHSAP)); L.append(kure(.036,nu=7,nv=5,renk='E8503A').yer(*(m+np.array([-s*.34,-.02,.30]))))
    return birles(L).olc(.94)
def kiz():
    t='F7CBA4'; el='F28C38'; L=yumurta([(.10,koyu(el,.85),KUMAS),(.98,el,KUMAS),(2*HH,t,DUZ)]); sac='3A2A2E'
    def kes(p): return np.maximum(np.minimum(-p[...,1]-.16,1.86-.10*np.cos(p[...,0]*9)-p[...,2]),1.30-p[...,2])
    L.append(kabuk(.085,kes,renk=sac,mal=TUY,par=.2,hedef=2200))
    for s in (1,-1): L.append(kure(.20,.19,.27,14,9,renk=sac,mal=TUY,par=.2).don('y',s*24).yer(s*.98,.02,1.66)); L.append(simit(.095,.040,12,6,renk='E8503A',mal=KUMAS).don('y',90).yer(s*.79,.02,1.80)); L.append(kure(.045,nu=8,nv=5,renk='FFF3DC').yer(s*.80,-.10,1.86))
    L+=goz(z=1.45,s=1.15,kirpik=True)+kas(sac,z=1.68,egim=-.2,kal=.024)+burun(kar(t,'E58E7A',.4),z=1.32,r=.055)+agiz('acik',z=1.13)+yanak(z=1.23)
    for a in np.linspace(-.9,.9,9): q=float(yr(.98))+.03; L.append(kure(.085,.04,.055,8,5,renk='FFF3DC',mal=KUMAS).don('z',math.degrees(a)).yer(math.sin(a)*q,-math.cos(a)*q,.965))
    for i,(a,z) in enumerate(((-.7,.60),(.0,.72),(.7,.58),(-.35,.36),(.38,.34),(1.4,.66),(-1.4,.66))): q=float(yr(z))+.004; p=np.array([math.sin(a)*q,-math.cos(a)*q,z]); n=np.array([math.sin(a),-math.cos(a),0]); L.append(_puan(p,n,.075,'FFF3DC'))
    k,b=kol(el,t,1,62,.36); L+=k; k,b2=kol(el,t,-1,62,.36); L+=k; return birles(L).olc(.80)
def komsu():   # bigudili, yuz maskeli komsu
    t='9FD9A0'; ten='F7CBA4'; el='F2709C'; L=yumurta([(.10,koyu(el,.8),TUY),(1.0,el,TUY),(1.06,'FFF3DC',TUY),(2*HH,ten,DUZ)]); sac='C9683A'
    def kes(p): return np.maximum(np.minimum(-p[...,1]-.10,1.80-p[...,2]),1.16-p[...,2])
    L.append(kabuk(.075,kes,renk=sac,mal=TUY,par=.2,hedef=2000))
    def msk(U,V): a=(U-.5)*2.1; z=1.10+V*.66; b=np.sqrt(np.clip(1-((V-.5)*2)**4,0,1)); a=a*b*.72; q=np.array(yr(z))+.018; return np.stack([np.sin(a)*q,-np.cos(a)*q,z],-1)
    L.append(yuzey(msk,20,14,(0,1),(0,1),renk=t,mal=SERAMIK,par=.45))
    for q in ((-.36,-.36,2.14),(.0,-.44,2.20),(.36,-.36,2.14),(-.42,.05,2.24),(.0,.02,2.36),(.42,.05,2.24),(-.72,.02,1.82),(.72,.02,1.82),(-.70,.10,1.48),(.70,.10,1.48)):
        yn=abs(q[0])>.6; g=birles([donel([(.0,-.17),(.145,-.17),(.16,-.14),(.16,.14),(.145,.17),(.0,.17)],16,renk='7CCBE8' if int(abs(q[0])*10)%2 else 'F6B432',mal=LASTIK,par=.3)]+[simit(.162,.018,16,5,renk='FFFFFF',mal=LASTIK).yer(0,0,z) for z in (-.09,0,.09)]).don('y',90); g=g.don('z',90) if yn else g; L.append(g.yer(*q))
    for i in (1,-1): c=yuz(i*.235,1.50,.035); L.append(donel([(.0,-.025),(.125,-.025),(.135,.0),(.125,.025),(.0,.028)],20,renk='7FBF5A',par=.5).don('x',90).don('z',i*18).yer(*c)); d=yuz(i*.235,1.50,.066); L.append(kure(.100,.012,.100,14,6,renk='D9F0B0',par=.5).don('z',i*18).yer(*d)); [L.append(kure(.013,.010,.024,5,4,renk='FFF6D0').yer(*yuz(i*.235+math.cos(k)*.05,1.50+math.sin(k)*.05,.078))) for k in np.linspace(0,6.28,6,endpoint=False)]
    L+=kas(sac,z=1.735,egim=.10,kal=.030)+burun('8CCB8E',z=1.34,r=.070)+agiz('ruj','E8412F',z=1.17)
    for s in (1,-1): L.append(boru([yuz(s*.42,1.03,.05),yuz(s*.14,.80,.055),yuz(s*.02,.62,.05)],.075,8,yas=.55,renk='FFD3E0',mal=TUY))
    L.append(boru([yuz(x,.56,.045) for x in np.linspace(-.72,.72,13)],.050,7,renk='FFD3E0',mal=TUY)); k,b=kol(el,ten,1,44,.36,mal=TUY); L+=k; k,b2=kol(el,ten,-1,44,.36,mal=TUY); L+=k; return L
def genc():
    t='F0B98C'; el='4B4F6B'; L=yumurta([(.10,koyu('3C5CA8',.8),KUMAS),(.40,'3C5CA8',KUMAS),(1.02,el,KUMAS),(2*HH,t,DUZ)]); sac='2E2A38'
    def kes(p): return np.maximum(np.minimum(-p[...,1]-.10,1.70+.26*p[...,0]+.05*np.sin(p[...,0]*14)-p[...,2]),1.24-p[...,2])
    L.append(kabuk(.110,kes,ek=lambda p:koni(p,(-.10,-.10,2.24),(.36,-.38,2.40),.18,.05),renk=sac,mal=TUY,par=.22,hedef=2600)); L+=goz(z=1.42)+burun(kar(t,'E58E7A',.35),z=1.30,r=.066)+agiz('gul',z=1.13,w=.09)+yanak(z=1.22)
    a=np.linspace(math.radians(4),math.radians(176),26); L.append(boru(np.column_stack([np.cos(a)*.86,a*0+.04,1.46+np.sin(a)*.96]),.055,8,yas=1.4,up=(0,1,0),renk='E8503A',par=.6))
    for s in (1,-1): L.append(donel([(.0,0),(.20,0),(.24,.05),(.23,.12),(.0,.15)],20,renk='E8503A',par=.6).don('y',s*90).yer(s*.79,.03,1.46)); L.append(simit(.16,.06,18,7,renk='34323E',mal=LASTIK).don('y',90).yer(s*.79,.03,1.46)); L.append(boru([yuz(s*.10,.98,.03),yuz(s*.09,.72,.03)],.016,5,renk='FFF3DC'))
    L.append(boru([yuz(x,.96-.08*(1-(x/.5)**2),.055) for x in np.linspace(-.5,.5,11)],.075,8,renk=koyu(el,1.12),mal=KUMAS)); k,b=kol(el,t,1,16,.28,one=.46); L+=k; k,b2=kol(el,t,-1,40,.34); L+=k; L.append(kutu(.20,.05,.34,.03,2,renk='2A3350',par=.7).don('x',-35).yer(b[0]-.05,b[1]-.08,b[2]+.13)); L.append(kutu(.16,.012,.27,.01,1,renk='9FE8FF',mal=ISIK).don('x',-35).yer(b[0]-.05,b[1]-.055,b[2]+.155)); return birles(L).olc(.96)
def gelin():
    t='F9CDA6'; el='FFFDF8'; L=yumurta([(.10,koyu(el,.9),KUMAS),(.92,el,KUMAS),(2*HH,t,DUZ)]); sac='6B3E26'
    def kes(p): return np.maximum(np.minimum(-p[...,1]-.12,1.90-.35*np.abs(p[...,0]+.16)**1.7-p[...,2]),1.24-p[...,2])
    L.append(kabuk(.090,kes,ek=lambda p:elips(p,(0,.16,2.36),(.30,.28,.24)),renk=sac,mal=TUY,par=.25,hedef=2800))
    def duv(U,V):
        a=np.pi*.5+(U-.5)*np.pi*1.16; z=2.62-2.30*V; q=np.where(z>2.05,.30+.62*np.sqrt(np.clip((2.62-z)/.57,0,1)),.92+.16*((2.05-z)/1.7)**1.2); q=q*(1+.022*np.cos(U*44)*np.clip(V*2,0,1)); return np.stack([np.cos(a)*q,np.sin(a)*q+.04,z],-1)
    L.append(yuzey(duv,64,16,(0,1),(0,1),renk='FFFFFF',mal=KUMAS,par=.3,ters=True)); L.append(yuzey(lambda U,V:duv(U,V)*np.array([.975,.975,1]),64,16,(0,1),(0,1),renk='F4F0F6',mal=KUMAS,par=.3)); e=np.linspace(0,1,20); L.append(boru(duv(e*0,e),.026,5,renk='FFFFFF',mal=KUMAS)); L.append(boru(duv(e*0+1,e),.026,5,renk='FFFFFF',mal=KUMAS)); e=np.linspace(0,1,64); L.append(boru(duv(e,e*0+1),.030,5,renk='FFFFFF',mal=KUMAS))
    for i in range(9): a=math.radians(200+i*17.5); L.append(kure(.070 if i%2==0 else .050,nu=9,nv=6,renk=['FFFFFF','F9C9D6'][i%2],mal=KUMAS,par=.4).yer(math.cos(a)*.62,math.sin(a)*.52+.04,2.12+.06*math.sin(i*.4)))
    L+=goz(z=1.47,s=1.05,kirpik=True)+kas(sac,z=1.70,egim=-.12,kal=.030)+burun(kar(t,'E58E7A',.35),z=1.34,r=.066)+agiz('ruj','D83A4E',z=1.15)+yanak(z=1.25)
    for a in np.linspace(-.85,.85,11): q=float(yr(.96))+.02; L.append(kure(.034,nu=8,nv=5,renk='FFF6E6',par=.95).yer(math.sin(a)*q,-math.cos(a)*q,.98-.06*math.cos(a)))
    k,b=kol(el,t,1,14,.30,one=.50); L+=k; k,b2=kol(el,t,-1,14,.30,one=.50); L+=k; m=(b+b2)/2+np.array([0,-.06,.10]); r=np.random.RandomState(2); L.append(donel([(.05,-.26),(.10,.0)],12,renk='4DB06A',mal=YAPRAK).yer(*m))
    for i in range(13): d=r.normal(size=3); d[2]=abs(d[2]); d/=np.linalg.norm(d); L.append(kure(.085,nu=8,nv=6,renk=['E8412F','F9A9C0','FFFFFF'][i%3],mal=KUMAS,par=.3).yer(*(m+d*np.array([.17,.15,.14])+np.array([0,0,.04]))))
    return L
def damat():
    t='F0B98C'; el='2A2E45'; L=yumurta([(.10,'1E2133',KUMAS),(1.0,el,KUMAS),(2*HH,t,DUZ)]); sac='2E2A38'
    def kes(p): return np.maximum(np.minimum(-p[...,1]-.12,1.96-.22*np.abs(p[...,0]-.24)-p[...,2]),1.26-p[...,2])
    L.append(kabuk(.085,kes,ek=lambda p:elips(p,(.12,-.34,2.16),(.46,.26,.17)),renk=sac,mal=TUY,par=.45,hedef=2400)); L+=goz(z=1.47)+kas(sac,z=1.70,egim=.02,kal=.038)+burun(kar(t,'E58E7A',.35),z=1.33,r=.082)+agiz('gul',z=1.13,w=.14)+yanak(z=1.23)
    def gom(U,V): z=.42+V*.58; q=np.array(yr(z))+.012; a=(U-.5)*2*(.04+.32*V); return np.stack([np.sin(a)*q,-np.cos(a)*q,z],-1)
    L.append(yuzey(gom,9,8,(0,1),(0,1),renk='FFFFFF',mal=KUMAS,par=.2))
    for s in (1,-1): L.append(kure(.13,.055,.085,12,7,renk='E8412F',mal=KUMAS,par=.35).don('y',s*8).yer(*(np.array(yuz(s*.115,1.0,.05))))); L.append(boru([yuz(s*.34,1.0,.03),yuz(s*.20,.72,.035),yuz(s*.05,.44,.03)],[.03,.09,.03],6,yas=.4,renk='3A4060',mal=KUMAS,par=.5)); L.append(kure(.095,.055,.125,10,7,renk=t,par=.3).yer(s*.735,.02,1.40))
    L.append(kure(.05,.045,.06,8,6,renk='C2281F',mal=KUMAS).yer(*yuz(0,1.0,.06))); [L.append(kure(.026,.016,.026,7,4,renk='2A2130',par=.8).yer(*yuz(0,z,.022))) for z in (.84,.70,.56)]; c=yuz(.44,.86,.05); L.append(kure(.07,.045,.07,9,6,renk='FFFFFF',mal=KUMAS).yer(*c)); L.append(kure(.030,.03,.030,7,4,renk='F6B432').yer(c[0],c[1]-.04,c[2]))
    k,b=kol(el,t,1,30,.36); L+=k; k,b2=kol(el,t,-1,30,.36); L+=k; return L
def bebek():
    t='FBD9BC'; el='9AD4EE'; L=yumurta([(.10,koyu(el,.9),TUY),(1.02,el,TUY),(2*HH,t,DUZ)]); L+=goz(z=1.44,s=1.30)+yanak('F59A86',z=1.18,s=1.2)+burun(kar(t,'E58E7A',.4),z=1.27,r=.050); L.append(boru(egri([(0,-.10,2.22),(.04,-.22,2.42),(.16,-.24,2.44),(.14,-.18,2.34),(.06,-.20,2.36)],16),np.linspace(.050,.016,16),7,renk='8A4B2A',mal=TUY)); c=yuz(0,1.10,.03); L.append(kure(.13,.045,.10,12,7,renk='F6B432',par=.7).yer(*c)); L.append(simit(.075,.022,14,6,renk='E8503A',par=.7).don('x',80).yer(c[0],c[1]-.07,c[2]-.05))
    for s in (1,-1): L.append(kure(.09,.05,.11,10,7,renk=t,par=.3).yer(s*.745,.02,1.36)); L.append(kure(.16,.15,.13,10,7,renk=el,mal=TUY).yer(s*.70,-.30,.72)); L.append(kure(.09,nu=9,nv=6,renk=t).yer(s*.74,-.44,.74))
    for a in np.linspace(-1.0,1.0,9): q=float(yr(1.0))+.03; L.append(kure(.095,.045,.06,8,5,renk='FFFFFF',mal=KUMAS).don('z',math.degrees(a)).yer(math.sin(a)*q,-math.cos(a)*q,.985))
    return birles(L).olc(.52)
KISI2=dict(k_baba=baba,k_dede=dede,k_nine=nine,k_kiz=kiz,k_komsu=komsu,k_genc=genc,k_gelin=gelin,k_damat=damat,k_bebek=bebek)
if __name__=='__main__':
    from mg_kisi import _puan
    for ad in (sys.argv[1:] or KISI2): yaz(ad,KISI2[ad](),CIK,0,.6)
