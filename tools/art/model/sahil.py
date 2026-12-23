# Kedi Sahili modelleri: 6 mahalle x 5 yapi (6. uskudar.py), meydan zeminleri, yamac evleri, bulut, arsa. Olcu: birim ~ bir kedi boyu 0.84
import numpy as np, sys
from sdf import *
from kedi import R, rot, kure, tup
import parca as P, dunya as D
rs=np.random.RandomState
def K(c,b,ren,r=0.03,parlak=0.12,seg=1,don=None,ust=None): return P.kutu(c,b,r,ren,0,parlak,seg,don,ust)
def cub(a,b,r,ren,n=8,parlak=0.15):   # iki nokta arasi silindir
    a=np.array(a,float); b=np.array(b,float); d=b-a; L=np.linalg.norm(d); d/=L; z=np.array([0,0,1.0]); v=np.cross(z,d); c=d[2]
    if np.linalg.norm(v)<1e-6: M=np.eye(3) if c>0 else np.diag([1,-1,-1.0])
    else: k=np.array([[0,-v[2],v[1]],[v[2],0,-v[0]],[-v[1],v[0],0]]); M=np.eye(3)+k+k@k/(1+c)
    return P.donel([(0.001,0),(r,0),(r,L),(0.001,L)],a,n,ren,0,parlak,M)
def top_(c,r,ren,n=10,m=7,parlak=0.3): return kure(c,(r,r,r) if np.isscalar(r) else r,ren,parlak,n,m)
def tasi(p,d,ol=1,aci=0):
    M=rot('z',aci); return [((V*ol)@M.T+np.array(d),F,N@M.T,C,G) for V,F,N,C,G in p]
def saksi(c,r=0.13,h=0.2,ren='C8643C',cicek='FF7DB4',t=0):
    p=[P.donel([(r*0.72,0),(r,h),(r*1.12,h),(r*1.12,h*1.18),(r*0.9,h*1.18),(r*0.85,h*1.02),(0.001,h*1.02)],c,12,ren,0,0.15)]; q=rs(t)
    p.append(top_((c[0],c[1],c[2]+h*1.5),(r*1.05,r*1.05,r*0.85),'5DAE4B',9,6,0.05))
    for i in range(7): a=i*0.9+q.uniform(0,.4); e=q.uniform(0.3,1.2); p.append(top_((c[0]+r*1.05*np.cos(a)*np.sin(e),c[1]+r*1.05*np.sin(a)*np.sin(e),c[2]+h*1.5+r*0.85*np.cos(e)),r*0.26,cicek,7,5,0.2))
    return p
def cizgili_tente(c,w,d,r1='E8483F',r2='FFFFFF',n=7,eg=0.18,kal=0.035):   # one egimli
    p=[]; 
    for i in range(n): x=c[0]-w/2+w*(i+.5)/n; M=rot('x',np.degrees(np.arctan2(eg,d))); p.append(K((x,c[1],c[2]),(w/n+.002,d,kal),r1 if i%2==0 else r2,0.012,0.15,1,M)); p.append(K((x,c[1]-d/2+.01,c[2]-eg/2-.05),(w/n+.002,.03,.09),r1 if i%2==0 else r2,0.012,0.15))
    return p
def semsiye(c,r,h,ren='E8483F',r2='FFFFFF',dil=8):   # plaj/kafe semsiyesi
    p=[P.donel([(0.022,0),(0.022,h)],c,8,'EDE4D3',0,0.2)]; V=[];N=[];F=[];C=[]; n=dil*4; kat=5
    for i in range(kat+1):
        t=i/kat
        for j in range(n):
            a=2*np.pi*j/n; rr=r*t*(1-0.03*(0.5+0.5*np.cos(dil*a))); z=h-0.30*r*t**1.7; V.append((rr*np.cos(a),rr*np.sin(a),z)); C.append(np.append(R(ren if (j//4)%2==0 else r2),0))
    for i in range(kat):
        for j in range(n): a=i*n+j;b=i*n+(j+1)%n; F+=[(a,a+n,b),(b,a+n,b+n)]
    V=np.array(V); F=np.array(F); N=np.zeros_like(V); fn=np.cross(V[F[:,1]]-V[F[:,0]],V[F[:,2]]-V[F[:,0]])
    for k in range(3): np.add.at(N,F[:,k],fn)
    N[:n]=(0,0,1); N/=np.maximum(np.linalg.norm(N,axis=1,keepdims=True),1e-9); C=np.array(C); V=V+np.array(c); F2=F[:,::-1]+len(V)
    p.append((np.concatenate([V,V-np.array([0,0,.012])]),np.concatenate([F,F2]),np.concatenate([N,-N]),np.concatenate([C,C*np.array([.8,.8,.85,1])]),np.full(2*len(V),0.15))); p.append(top_((c[0],c[1],c[2]+h+.02),0.035,ren)); return p
def ev(en,der,H,ren,cati='D9694F',pen='6FA8D6',kap='7A5236',bay=True,t=0,ek=1):   # orta ayrintili ev
    p=[K((0,0,H/2),(en,der,H),ren,0.03),K((0,0,0.04),(en+.05,der+.05,.08),'EDE4D3',0.02),K((0,0,H),(en+.14,der+.14,.06),'FFFFFF',0.02)]
    a=[(-1,-1),(1,-1),(1,1),(-1,1)]; ex,ey=(en+.12)/2,(der+.12)/2; rg=max(.04,ex-ey) if ex>ey else .04; z0=H+.03; z1=H+.34; V=[];N=[];F=[]
    T=[np.array([-rg,0,z1]),np.array([rg,0,z1])]; Q=[np.array([x*ex,y*ey,z0]) for x,y in a]
    for poly in ([Q[0],Q[1],T[1],T[0]],[Q[1],Q[2],T[1]],[Q[2],Q[3],T[0],T[1]],[Q[3],Q[0],T[0]]):
        nn=np.cross(poly[1]-poly[0],poly[2]-poly[0]); nn/=np.linalg.norm(nn); o=len(V); V+=poly; N+=[nn]*len(poly); F+=[(o,o+i,o+i+1) for i in range(1,len(poly)-1)]
    p.append((np.array(V),np.array(F),np.array(N),np.tile(np.append(R(cati),0),(len(V),1)),np.full(len(V),.05))); kat=max(1,int(round(H/.58))); n=max(1,int(round(en/.36)))
    for k in range(kat):
        z=.34+(H/kat)*k
        for i in range(n):
            x=-en/2+en*(i+.5)/n
            if k==0 and i==n//2: p.append(K((x,-der/2,.24),(.21,.05,.42),kap,.012,.2)); p.append(top_((x+.06,-der/2-.03,.24),.014,'FFD23F',6,4)); continue
            if bay and k>0 and i==n//2: continue
            p.append(K((x,-der/2,z),(.20,.03,.28),'FFFFFF',.01)); p.append(K((x,-der/2-.008,z),(.14,.03,.21),pen,.01,.8))
        for s in (-1,1): p.append(K((s*en/2,0,z),(.03,.20,.28),'FFFFFF',.01)); p.append(K((s*(en/2+.008),0,z),(.03,.14,.21),pen,.01,.8))
    if bay and kat>1:
        z=.34+(H/kat); p.append(K((0,-der/2-.09,z),(en*.46,.22,H/kat*.86),ren,.025)); p.append(K((0,-der/2-.09,z+H/kat*.43),(en*.46+.06,.28,.04),'FFFFFF',.012)); p.append(K((0,-der/2-.09,z-H/kat*.43),(en*.46+.06,.28,.04),'FFFFFF',.012)); p.append(K((0,-der/2-.205,z),(en*.30,.02,.24),pen,.008,.8))
    return p

# ---------------- MODA ----------------
def bank():
    p=[]
    for i in range(3): p.append(K((0,-.12+i*.13,.30),(1.25,.10,.045),'E0A05A',.018))
    for i in range(3): p.append(K((0,.24+i*.022,.44+i*.12),(1.25,.04,.09),'E0A05A',.018,don=rot('x',-10)))
    for s in (-1,1):
        x=s*.52; p+= [cub((x,-.20,0),(x,-.16,.29),.03,'2B4B6F'),cub((x,.24,0),(x,.30,.76),.03,'2B4B6F'),cub((x,-.20,.28),(x,.26,.28),.026,'2B4B6F'),cub((x,-.18,.46),(x,.27,.48),.024,'2B4B6F'),cub((x,-.18,.29),(x,-.18,.46),.024,'2B4B6F')]
        p+=saksi((s*.86,.05,0),.16,.24,'F4EBDD','FF7DB4' if s<0 else 'FFC933',s+2)
    p.append(K((.30,.02,.345),(.30,.24,.04),'FFFFFF',.01)); p.append(K((.30,.02,.37),(.28,.22,.012),'9CC7E8',.004)); return p   # gazete
def lamba():
    p=[P.donel([(.42,0,'D9D0BF',0),(.42,.09,'D9D0BF',0),(.30,.10,'D9D0BF',0),(.30,.19,'D9D0BF',0),(.001,.19,'D9D0BF',0)],(0,0,0),20,parlak=.05),P.donel([(.13,.19),(.13,.26),(.075,.32),(.055,.45),(.045,1.7),(.06,1.74),(.045,1.78),(.035,1.98),(.001,1.98)],(0,0,0),14,'24506E',0,.45)]
    for a in (0,120,240):
        an=np.radians(a-90); x,y=.36*np.cos(an),.36*np.sin(an); p+=[cub((0,0,1.60),(x*.7,y*.7,1.72),.022,'24506E'),cub((x*.7,y*.7,1.72),(x,y,1.66),.022,'24506E'),P.donel([(.05,0),(.07,.03),(.001,.03)],(x,y,1.64),10,'24506E',0,.45),top_((x,y,1.79),.115,'FFF3C4',12,8,.9)]
        p.append(P.donel([(.001,-.1),(.09,-.06),(.115,0),(.001,0)],(x*.86,y*.86,1.30),10,'A9744A')); p.append(cub((x*.86,y*.86,1.30),(x*.7,y*.7,1.70),.007,'24506E',5)); 
        q=rs(a); [p.append(top_((x*.86+q.uniform(-.09,.09),y*.86+q.uniform(-.09,.09),1.33+q.uniform(0,.05)),.045,['FF7DB4','E8483F','FFFFFF','FFC933'][i%4],7,5)) for i in range(9)]
    p.append(top_((0,0,2.08),.13,'FFF3C4',14,9,.9)); p.append(P.donel([(.05,0),(.075,.03),(.001,.03)],(0,0,1.95),10,'24506E',0,.45)); p.append(top_((0,0,2.22),.03,'FFD23F')); return p
def ciceklik():
    p=[]; q=rs(4); ren=['FF7DB4','FFC933','E8483F','FFFFFF','B06BE8']
    for k,(r,z) in enumerate([(.92,0),(.62,.20),(.34,.40)]):
        p.append(P.donel([(r,z,'EFE6D6',0),(r,z+.22,'EFE6D6',0),(r-.07,z+.22,'EFE6D6',0),(r-.07,z+.17,'EFE6D6',0),(.001,z+.17,'6B4A33',0)],(0,0,0),26,parlak=.08)); n=int(r*30)
        for i in range(n):
            a=2*np.pi*i/n+k*.3; rr=r-.07-.12; x,y=rr*np.cos(a)+q.uniform(-.03,.03),rr*np.sin(a)+q.uniform(-.03,.03); p.append(top_((x,y,z+.20),(.085,.085,.07),'5DAE4B' if i%2 else '6FC05A',7,5,.05)); p.append(top_((x,y,z+.28+q.uniform(-.01,.03)),.052,ren[(i+k*2)%5 if k!=1 else (i//2)%5],8,5,.2))
    p+=tasi(D.agac('erguvan',9),(0,0,.52),.62); return p
def simit_araba():
    p=[K((0,0,.50),(1.25,.62,.42),'E8483F',.04,.3),K((0,-.315,.50),(1.10,.02,.28),'FFF4DC',.01),K((0,0,.73),(1.32,.70,.05),'FFFFFF',.02),K((0,0,.32),(1.28,.65,.04),'FFD23F',.015,.5)]
    for i in range(5): p.append(P.simit((-.44+i*.22,-.33,.50),.07,.026,12,6,'C98237',0,.2,rot('x',90)))
    for s in (-1,1):
        for y in (-.30,.30): p.append(P.simit((s*.40,y,.20),.17,.032,18,6,'33405C',0,.2,rot('x',90))); p.append(cub((s*.40,y-.02,.20),(s*.40,y+.02,.20),.05,'FFD23F')); [p.append(cub((s*.40+.16*np.cos(a),y,.20+.16*np.sin(a)),(s*.40-.16*np.cos(a),y,.20-.16*np.sin(a)),.012,'FFD23F',5)) for a in (0,1.05,2.1)]
    for sx in (-1,1):
        for sy in (-1,1): p.append(cub((sx*.58,sy*.29,.74),(sx*.58,sy*.29,1.50),.02,'FFFFFF'))
    p.append(K((0,.02,.80),(1.0,.44,.09),'E7C08A',.02)); q=rs(1)
    for i in range(16): p.append(P.simit((-.42+(i%6)*.165,-.13+(i//6)*.16+q.uniform(-.01,.01),.87+(i//12)*.03),.066,.026,12,6,['C98237','D9943F','B9702C'][i%3],0,.2))
    p+=cizgili_tente((0,-.04,1.56),1.46,.86,n=9,eg=.14); p+=[cub((.62,0,.55),(.95,0,.72),.022,'33405C'),cub((.95,-.22,.72),(.95,.22,.72),.024,'33405C')]; return p
def kedi_evi():
    p=[K((0,.05,.46),(1.15,1.0,.80),'FFE1C2',.06),K((0,.05,.05),(1.30,1.14,.12),'C9A27A',.03)]
    for s in (-1,1):
        M=rot('y',s*38); p.append(K((s*.36,.05,1.10),(.90,1.24,.07),'FF8A5C',.025,.15,1,M))
        for y in np.linspace(-.5,.55,6): p.append(K((s*.36+.0,.05+y,1.14),(.88,.02,.045),'F2744A',.01,.1,1,M))
    V=np.array([(-.53,-.45,.84),(.53,-.45,.84),(0,-.45,1.33)]); F=np.array([(0,1,2)]); p.append((V,F,np.tile((0,-1.0,0),(3,1)),np.tile(np.append(R('FFE1C2'),0),(3,1)),np.full(3,.1)))
    for s in (-1,1): p.append(P.donel([(.20,0,'FF8A5C',0),(.11,.18,'FF8A5C',0),(.03,.32,'FF8A5C',0),(.001,.34,'FF8A5C',0)],(s*.40,-.25,1.16),4 if False else 14,parlak=.15)); p.append(P.donel([(.11,0,'FFC2D4',0),(.05,.12,'FFC2D4',0),(.001,.20,'FFC2D4',0)],(s*.40,-.35,1.18),10,parlak=.15))
    p.append(P.donel([(.001,-.02),(.29,-.02),(.29,.02),(.001,.02)],(0,-.455,.42),24,'FFFFFF',0,.2,rot('x',90))); p.append(P.donel([(.001,-.03),(.235,-.03),(.235,.03),(.001,.03)],(0,-.455,.42),24,'5A3A2E',0,.05,rot('x',90)))
    p.append(top_((0,-.66,.14),(.34,.20,.09),'7FC4F0',14,8,.1)); p+=[top_((0,-.47,.98),(.055,.03,.045),'E8483F',8,5)]+[top_((x,-.47,1.04),(.026,.02,.03),'E8483F',7,5) for x in (-.06,-.02,.02,.06)]
    p.append(P.donel([(.11,0),(.15,.06),(.12,.07),(.10,.04),(.001,.04)],(.52,-.70,.02),14,'5FB4E8',0,.4)); p.append(top_((.52,-.70,.07),(.09,.09,.03),'B9702C',10,5,.1)); return p
# ---------------- BALAT ----------------
def renkli_evler(): return tasi(ev(.70,.80,1.55,'F4776B','B24A3C',t=1),(-.72,0,0))+tasi(ev(.70,.80,1.95,'FFC94A','C9583F',t=2),(0,.06,0))+tasi(ev(.70,.80,1.38,'5FB8D9','B24A3C',t=3),(.72,0,0))+saksi((-.36,-.52,0),.09,.14,t=2)+saksi((.38,-.50,0),.09,.14,'F4EBDD','FFC933',3)
def camasir():
    p=[]
    for s in (-1,1): p+=[cub((s*.92,0,0),(s*.92,0,1.72),.045,'A9744A'),cub((s*.92,-.22,1.60),(s*.92,.22,1.60),.03,'A9744A'),P.donel([(.18,0),(.16,.10),(.001,.10)],(s*.92,0,0),12,'D9D0BF')]
    ren=['E8483F','FFFFFF','5FB4E8','FFC933','FF7DB4','7AC47F']
    for y,ofs in ((-.20,0),(.20,3)):
        Pt=[np.array([-.92+1.84*t,y,1.60-.34*t*(1-t)]) for t in np.linspace(0,1,11)]; [p.append(cub(Pt[i],Pt[i+1],.010,'FFFFFF',5)) for i in range(10)]
        for i in range(4 if ofs==0 else 3):
            x=-.62+i*(.41 if ofs==0 else .6); t=(x+.92)/1.84; z=1.60-.34*t*(1-t); c=ren[(i+ofs)%6]; M=rot('y',(-4,5,-3,4)[i])
            if (i+ofs)%3==0: p+= [K((x,y,z-.25),(.26,.035,.42),c,.015,.05,1,M),K((x-.17,y,z-.13),(.13,.035,.14),c,.015,.05,1,rot('y',28)),K((x+.17,y,z-.13),(.13,.035,.14),c,.015,.05,1,rot('y',-28))]
            elif (i+ofs)%3==1: p.append(K((x,y,z-.27),(.34,.03,.50),c,.012,.05,1,M)); p.append(K((x,y-.004,z-.45),(.34,.03,.05),'E8483F' if c=='FFFFFF' else 'FFFFFF',.01,.05,1,M))
            else: p+=[K((x-.07,y,z-.26),(.11,.035,.46),c,.015,.05,1,rot('y',4)),K((x+.07,y,z-.26),(.11,.035,.46),c,.015,.05,1,rot('y',-4)),K((x,y,z-.06),(.27,.036,.10),c,.015)]
            p+= [K((x+d,y,z),(.022,.05,.07),'FFD98A',.006) for d in (-.09,.09)]
    p.append(P.donel([(.17,0),(.23,.20),(.20,.20),(.16,.05),(.001,.05)],(.30,-.55,0),14,'D9A264')); p+= [top_((.24,-.55,.17),(.12,.10,.07),'5FB4E8',9,6,.05),top_((.38,-.52,.17),(.10,.10,.07),'FFFFFF',9,6,.05)]; return p
def cesme():
    p=[P.donel([(.95,0,'E9E2D2',0),(.95,.10,'E9E2D2',0),(.84,.11,'E9E2D2',0),(.84,.34,'F6F1E6',0),(.89,.36,'F6F1E6',0),(.89,.42,'F6F1E6',0),(.76,.42,'F6F1E6',0),(.76,.30,'5CCBE8',0),(.001,.30,'5CCBE8',0)],(0,0,0),8 if False else 24,parlak=.3)]
    p.append(P.donel([(.16,.28,'F6F1E6',0),(.11,.40,'F6F1E6',0),(.09,.66,'F6F1E6',0),(.14,.70,'F6F1E6',0),(.42,.80,'F6F1E6',0),(.45,.86,'F6F1E6',0),(.39,.86,'F6F1E6',0),(.36,.81,'5CCBE8',0),(.001,.81,'5CCBE8',0)],(0,0,0),22,parlak=.3))
    p.append(P.donel([(.09,.78,'F6F1E6',0),(.06,.98,'F6F1E6',0),(.10,1.02,'F6F1E6',0),(.20,1.08,'F6F1E6',0),(.21,1.12,'F6F1E6',0),(.15,1.12,'5CCBE8',0),(.001,1.12,'5CCBE8',0)],(0,0,0),18,parlak=.3)); p.append(top_((0,0,1.18),.055,'FFD23F'))
    for i in range(8): a=i*np.pi/4+.39; p.append(K((.832*np.cos(a),.832*np.sin(a),.225),(.03,.20,.12),['2F80C4','E8483F'][i%2],.01,.4,1,rot('z',np.degrees(a))))
    return p
def saksilar():
    p=[K((0,.42,.62),(1.7,.14,1.24),'F7EFE0',.03),K((0,.42,1.26),(1.8,.22,.07),'E2895C',.02),K((-.45,.34,.42),(.42,.05,.80),'2F80C4',.02,.3),K((-.45,.32,.42),(.34,.05,.72),'4A9BDB',.015,.3),top_((-.34,.28,.42),.022,'FFD23F')]
    p+=[K((.35,.34,.78),(.50,.05,.46),'FFFFFF',.015),K((.35,.33,.78),(.40,.05,.36),'6FA8D6',.01,.8)]+[K((.35+s*.33,.34,.78),(.14,.05,.46),'2F80C4',.015,.3) for s in (-1,1)]+[K((.35,.26,.52),(.62,.20,.05),'A9744A',.012)]
    r2=['FF7DB4','E8483F','FFC933','FFFFFF','B06BE8']
    for i in range(3): p+=saksi((.15+i*.20,.25,.54),.075,.10,['2F80C4','E2895C','FFFFFF'][i],r2[i],i)
    for k in range(2): p.append(K((.30,-.05-k*.26,.14-k*.07),(1.15,.24,.28-k*.14),'C98F5A',.015))
    for i in range(4): p+=saksi((-.12+i*.29,-.05,.28),.10,.14,['E2895C','2F80C4','FFC933','E2895C'][i],r2[(i+1)%5],i+4)
    for i in range(4): p+=saksi((-.14+i*.29,-.31,.14),.105,.15,['FFFFFF','E2895C','2F80C4','E8483F'][i],r2[(i+3)%5],i+9)
    p+=saksi((-.80,-.02,0),.17,.26,'E2895C','B06BE8',21); return p
def merdiven():
    p=[]; ren=['E8483F','FF8A1F','FFC928','37B34A','2F80FF','8B52E8']
    for i in range(6): h=.17*(i+1); p.append(K((0,-.62+i*.25,h/2),(1.35,.26,h),ren[i],.02,.2)); p.append(K((0,-.62+i*.25,h),(1.38,.27,.03),'FFFFFF',.01))
    for s in (-1,1):
        p+=[cub((s*.70,-.66+i*.42,.17*(i*1.68+1)),(s*.70,-.66+i*.42,.17*(i*1.68+1)+.42),.022,'33405C') for i in range(4)]; p.append(cub((s*.70,-.70,.57),(s*.70,.64,1.47),.028,'33405C')); p+=saksi((s*.88,-.72,0),.12,.18,'F4EBDD',['FF7DB4','FFC933'][s>0],s+5)
    return p
# ---------------- EMIRGAN ----------------
def lale(c,ren,h=.26,t=0): return [cub(c,(c[0],c[1],c[2]+h),.013,'4F9E45',5),P.donel([(.001,0),(.045,.02),(.056,.06),(.05,.10),(.03,.125),(.022,.10),(.001,.085)],(c[0],c[1],c[2]+h-.01),9,ren,0,.3),K((c[0]+.03,c[1],c[2]+h*.42),(.02,.045,.18),'6FC05A',.008,.05,1,rot('y',14))]
def laleler():
    p=[]; ren=['E8483F','FFC933','FF7DB4','FFFFFF','B06BE8','FF8A1F']; q=rs(7)
    for k in range(4):
        y=-.60+k*.40; p.append(K((0,y,.055),(1.80,.30,.11),'7A5236',.03,.03)); p.append(K((0,y,.03),(1.88,.37,.06),'EFE6D6',.02))
        for i in range(11): p+=lale((-.80+i*.16+q.uniform(-.015,.015),y+(-.06 if i%2 else .06),.10),ren[k if k<4 else 0],.25+q.uniform(-.02,.04))
    return p
def kamelya():
    p=[P.donel([(.98,0),(.98,.10),(.92,.12),(.001,.12)],(0,0,0),6*1 if False else 24,'E9E2D2')]; 
    for i in range(8):
        a=np.radians(i*45+22.5); x,y=.78*np.cos(a),.78*np.sin(a); p.append(cub((x,y,.10),(x,y,1.22),.038,'FFFFFF',10)); b=np.radians((i+1)*45+22.5); x2,y2=.78*np.cos(b),.78*np.sin(b)
        if i!=5: p+=[cub((x,y,.46),(x2,y2,.46),.02,'FFFFFF',6),cub((x,y,.20),(x2,y2,.20),.018,'FFFFFF',6)]+[cub((x+(x2-x)*t,y+(y2-y)*t,.20),(x+(x2-x)*t,y+(y2-y)*t,.46),.012,'FFFFFF',5) for t in (.25,.5,.75)]
        p.append(cub((x,y,1.18),(x2,y2,1.18),.03,'FFFFFF',6))
    p.append(P.donel([(1.02,1.22,'3FA58A',0),(.96,1.27,'3FA58A',0),(.55,1.52,'3FA58A',0),(.20,1.72,'3FA58A',0),(.12,1.80,'FFFFFF',0),(.12,1.90,'FFFFFF',0),(.16,1.92,'3FA58A',0),(.05,2.06,'3FA58A',0),(.001,2.09,'3FA58A',0)],(0,0,0),8*3,parlak=.25)); p.append(top_((0,0,2.14),.05,'FFD23F')); p.append(P.donel([(1.02,1.22),(.001,1.20)],(0,0,0),24,'FFFFFF'))
    p+=[P.donel([(.05,.12),(.05,.40),(.24,.42),(.24,.46),(.001,.46)],(0,0,0),14,'E0A05A')]; return p
def salincak():
    p=[]
    for s in (-1,1): p+=[cub((s*.78,-.40,0),(s*.70,0,1.62),.045,'E0A05A'),cub((s*.78,.40,0),(s*.70,0,1.62),.045,'E0A05A'),cub((s*.755,-.26,.55),(s*.755,.26,.55),.03,'E0A05A')]
    p.append(cub((-.86,0,1.62),(.86,0,1.62),.05,'C98237')); p+= [top_((s*.86,0,1.62),.065,'E8483F') for s in (-1,1)]; q=rs(3)
    for i in range(15): x=-.8+i*.115; p.append(top_((x,-.03+q.uniform(-.03,.03),1.67+q.uniform(-.02,.03)),q.uniform(.05,.075),'5DAE4B',7,5,.05)); p.append(top_((x+.03,-.08,1.68+q.uniform(-.02,.04)),.034,['FF7DB4','FFFFFF'][i%2],6,4))
    p.append(P.donel([(.80,0),(.80,.025),(.001,.025)],(0,0,0),22,'A6D467',0,.03)); return p
def salincak_ip():   # asma noktasi z=0
    return [cub((-.34,0,.14),(-.34,0,-.98),.012,'F4EBDD',5),cub((.34,0,.14),(.34,0,-.98),.012,'F4EBDD',5),K((0,0,-1.0),(.82,.26,.05),'E8483F',.018,.3)]
def golet():
    q=rs(2); p=[]; n=22; V=[(0,0,.07)]+[((.86+.09*np.sin(3*a+.6))*np.cos(a),(.72+.06*np.sin(2*a))*np.sin(a),.07) for a in np.linspace(0,2*np.pi,36,endpoint=False)]; F=[(0,1+i,1+(i+1)%36) for i in range(36)]; p.append((np.array(V),np.array(F),np.tile((0,0,1.0),(37,1)),np.tile(np.append(R('55C6E6'),0),(37,1)),np.full(37,.8)))
    for i in range(n): a=2*np.pi*i/n; x=(.90+.09*np.sin(3*a+.6))*np.cos(a); y=(.76+.06*np.sin(2*a))*np.sin(a); s=q.uniform(.09,.14); p.append(top_((x,y,.05),(s,s*.85,s*.75),['D3CABB','BDB3A4','E3DBCD'][i%3],8,5,.05))
    for (x,y,s) in ((-.40,.20,.15),(-.25,.36,.11),(.35,-.30,.14),(.50,.12,.11)): p.append(P.donel([(s,0),(s,.015),(.001,.015)],(x,y,.075),12,'5DAE4B')); 
    p+= [top_((-.40,.20,.12),(.055,.055,.045),'FF9EC4',8,5),top_((.35,-.30,.12),(.055,.055,.045),'FFFFFF',8,5)]
    for (x,y,a,c) in ((-.05,-.18,30,'FFFFFF'),(.22,.10,-40,'FFD23F')):
        M=rot('z',a); o=np.array([x,y,.10]); f=lambda v: tuple(o+M@np.array(v)); p+=[top_(f((0,0,.04)),(.13,.13,.08),c,10,7,.15),top_(f((0,-.10,.15)),.066,c,9,7,.15),top_(f((0,-.165,.145)),(.03,.035,.016),'FF8A1F',7,5),top_(f((0,.13,.07)),(.05,.05,.03),c,7,5)]+[top_(f((s*.035,-.145,.17)),.011,'23202E',6,4) for s in (-1,1)]
    p.append(P.donel([(.17,.05,'D3CABB',0),(.10,.12,'D3CABB',0),(.05,.26,'D3CABB',0),(.07,.30,'D3CABB',0),(.001,.30,'D3CABB',0)],(.02,.42,0),12)); 
    for i in range(6): a=i*.35+2.0; x,y=1.0*np.cos(a),.84*np.sin(a); p+=[cub((x+d,y,.0),(x+d*1.7,y,.42+abs(d)*2),.012,'4F9E45',5) for d in (-.05,0,.05)]+[cub((x,y,.38),(x,y,.54),.026,'8A5A3B',6)]
    return p
def erguvan():
    p=D.agac('erguvan',2); p=tasi(p,(0,0,0),1.62); 
    p.append(P.donel([(.62,.24),(.66,.25),(.66,.31),(.42,.31),(.42,.25),(.62,.24)],(0,0,0),20,'E0A05A')); p+= [cub((.54*np.cos(a),.54*np.sin(a),0),(.54*np.cos(a),.54*np.sin(a),.26),.035,'C98237') for a in np.arange(0,6.2,1.047)]; q=rs(5)
    for i in range(26): a=q.uniform(0,6.28); r=q.uniform(.4,1.05); p.append(top_((r*np.cos(a),r*np.sin(a),.012),(.045,.035,.01),'F58AC0',6,4)); 
    return p
# ---------------- GALATA ----------------
def kule():
    p=[P.donel([(.82,0,'CFC2AC',0),(.82,.10,'CFC2AC',0),(.72,.11,'CFC2AC',0),(.72,.20,'CFC2AC',0),(.60,.21,'E6D6BC',0),(.565,1.72,'E6D6BC',0),(.63,1.76,'D9C6A6',0),(.63,1.83,'D9C6A6',0),(.56,1.84,'E6D6BC',0),(.56,2.10,'E6D6BC',0),(.66,2.13,'D9C6A6',0),(.66,2.19,'D9C6A6',0),(.001,2.19,'D9C6A6',0)],(0,0,0),28,parlak=.05)]
    p.append(P.donel([(.50,2.18,'E6D6BC',0),(.50,2.36,'E6D6BC',0),(.60,2.37,'4E7F9E',0),(.42,2.66,'4E7F9E',0),(.20,3.02,'4E7F9E',0),(.05,3.28,'4E7F9E',0),(.02,3.40,'FFD23F',0),(.001,3.52,'FFD23F',0)],(0,0,0),28,parlak=.3)); 
    for i in range(16): a=i*np.pi/8; p.append(K((.635*np.cos(a),.635*np.sin(a),2.26),(.03,.10,.12),'D9C6A6',.01,.05,1,rot('z',np.degrees(a))))
    for z,n,r in ((1.96,12,.56),(.75,5,.588),(1.25,5,.576)):
        for i in range(n):
            a=2*np.pi*i/n-np.pi/2; M=rot('z',np.degrees(a)); p.append(K((r*np.cos(a),r*np.sin(a),z),(.04,.15,.20),'F5ECD9',.012,.05,1,M)); p.append(K(((r+.012)*np.cos(a),(r+.012)*np.sin(a),z),(.04,.10,.15),'FFD98A',.01,.7,1,M))
    p.append(K((0,-.585,.42),(.30,.06,.44),'F5ECD9',.02)); p.append(K((0,-.605,.39),(.21,.06,.36),'7A4A2E',.015)); 
    for z in np.arange(.35,1.7,.17): p.append(P.simit((0,0,z),.603-(z-.21)*.0235,.006,28,4,'D2BF9E',0,.02))
    return p
def tramvay():
    p=[]
    for y in (-.22,.22): p.append(K((0,y,.02),(2.2,.045,.04),'8A93A6',.01,.6))
    for i in range(8): p.append(K((-1.0+i*.285,0,.008),(.09,.66,.03),'8A6440',.01))
    b=[K((0,0,.36),(1.62,.66,.36),'D8322C',.05,.45),K((0,0,.60),(1.64,.68,.05),'FFE9C2',.015),K((0,0,.80),(1.58,.62,.38),'FFF4DC',.04,.3),K((0,0,1.03),(1.70,.74,.09),'D8322C',.04,.45),K((0,0,1.11),(1.20,.46,.09),'FFF4DC',.03),K((0,0,.19),(1.50,.50,.10),'33405C',.03)]
    for i in range(5): 
        for s in (-1,1): b.append(K((-.60+i*.30,s*.315,.80),(.21,.02,.26),'6FA8D6',.008,.9))
    for s in (-1,1): b+= [K((s*.795,0,.80),(.02,.44,.27),'6FA8D6',.008,.9),top_((s*.82,0,.42),(.03,.085,.085),'FFF3C4',10,7,.9),K((s*.84,0,.24),(.08,.60,.07),'33405C',.02)]
    for x in (-.45,.45):
        for y in (-.25,.25): b.append(P.donel([(.001,-.03),(.13,-.03),(.13,.03),(.001,.03)],(x,y,.15),14,'3F4656',0,.3,rot('x',90)))
    b+=[cub((0,0,1.15),(.35,0,1.52),.016,'33405C'),K((.35,0,1.53),(.05,.40,.03),'33405C',.01),K((0,-.345,.42),(.60,.012,.14),'FFD23F',.004,.4)]
    return tasi(p+b,(0,0,0),1.0,14)
def plakci():
    p=[K((0,.12,.50),(1.35,.95,1.0),'2FA39A',.04),K((0,.12,.04),(1.42,1.02,.08),'EDE4D3',.02),K((0,.12,1.02),(1.48,1.08,.08),'FFFFFF',.02),K((-.25,-.36,.50),(.72,.04,.62),'FFFFFF',.012),K((-.25,-.375,.50),(.62,.04,.52),'FFE2A0',.01,.8),K((.44,-.36,.42),(.34,.05,.76),'7A4A2E',.015),K((.44,-.375,.55),(.22,.04,.36),'FFE2A0',.01,.8)]
    for i,(x,c) in enumerate(((-.42,'E8483F'),(-.10,'2F80FF'))): p+=[P.donel([(.001,-.01),(.14,-.01),(.14,.01),(.001,.01)],(x,-.41,.52),22,'2A2738',0,.8,rot('x',90)),P.donel([(.001,-.014),(.05,-.014),(.05,.014),(.001,.014)],(x,-.412,.52),14,c,0,.3,rot('x',90))]
    p+=cizgili_tente((0,-.52,.98),1.44,.42,'8B52E8','FFFFFF',9,.14)
    p+=[K((0,.10,1.14),(.46,.46,.16),'A9744A',.02),P.donel([(.18,1.22),(.18,1.24),(.001,1.24)],(0,.10,0),18,'2A2738',0,.8)]; M=rot('x',62)@np.eye(3)
    p.append(P.donel([(.03,0,'FFD23F',0),(.045,.14,'FFD23F',0),(.08,.28,'FFD23F',0),(.16,.40,'FFD23F',0),(.30,.48,'FFD23F',0),(.33,.485,'FFD23F',0),(.28,.46,'E0A21F',0),(.14,.37,'E0A21F',0),(.05,.22,'E0A21F',0),(.001,.20,'B9801A',0)],(0,.22,1.42),20,parlak=.7,don=M)); p.append(tup([(0,.28,1.24),(0,.32,1.34),(0,.27,1.42),(0,.18,1.46)],.028,'FFD23F',.7))
    p+=saksi((-.82,-.50,0),.12,.2,'F4EBDD','FF7DB4',3); return p
def kafe():
    p=[P.donel([(.98,0),(.98,.03),(.001,.03)],(0,0,0),26,'E7C9A0',0,.05)]
    for (x,y) in ((-.36,-.18),(.42,.22)):
        p+=[P.donel([(.13,.03),(.03,.06),(.03,.40),(.24,.41),(.25,.45),(.001,.45)],(x,y,0),16,'FFFFFF',0,.3)]
        for i,a in enumerate((20,160,270) if x<0 else (0,110,215)):
            an=np.radians(a); X,Y=x+.40*np.cos(an),y+.40*np.sin(an); c=['E8483F','2FA39A'][x>0]; p+=[P.donel([(.11,.26),(.12,.29),(.001,.30)],(X,Y,0),12,c,0,.3)]+[cub((X+.08*np.cos(b),Y+.08*np.sin(b),.03),(X+.06*np.cos(b),Y+.06*np.sin(b),.27),.013,'33405C',5) for b in (.8,2.4,3.9,5.5)]; bx,by=X+.11*np.cos(an),Y+.11*np.sin(an); p.append(K((bx,by,.43),(.03,.20,.22),c,.012,.3,1,rot('z',a)))
        for d in (-.08,.09): p+=[P.donel([(.03,0),(.045,.05),(.035,.05),(.03,.02),(.001,.02)],(x+d,y+d*.5,.455),10,'FFFFFF',0,.4),P.donel([(.034,.04),(.001,.04)],(x+d,y+d*.5,.455),10,'6B3E22',0,.4),P.donel([(.001,0),(.07,.008),(.001,.012)],(x+d,y+d*.5,.448),12,'FFFFFF',0,.4)]
    p+=semsiye((-.36,-.18,.40),.62,1.05,'E8483F','FFF4DC'); p+=[K((.70,-.55,.24),(.36,.04,.44),'3A2C28',.015,.05,1,rot('x',-12)),K((.70,-.57,.25),(.30,.03,.36),'4B6B57',.008,.02,1,rot('x',-12)),K((.70,-.59,.30),(.18,.02,.02),'FFFFFF',.003,.02,1,rot('x',-12)),K((.70,-.585,.24),(.22,.02,.02),'FFFFFF',.003,.02,1,rot('x',-12))]; return p
def kus_evi():
    p=[P.donel([(.36,0),(.34,.10),(.12,.12),(.07,.20),(.06,1.0),(.10,1.05),(.001,1.05)],(0,0,0),14,'C8B79C'),K((0,0,1.08),(.98,.74,.07),'C98F5A',.02),K((0,0,1.36),(.74,.50,.50),'FFF4DC',.03),K((0,0,1.63),(.90,.66,.06),'E2895C',.02)]
    p.append(P.donel([(.30,1.66,'5FB8A8',0),(.29,1.74,'5FB8A8',0),(.22,1.86,'5FB8A8',0),(.10,1.95,'5FB8A8',0),(.03,1.98,'FFD23F',0),(.012,2.12,'FFD23F',0),(.001,2.14,'FFD23F',0)],(0,0,0),18,parlak=.3))
    for s in (-1,1): p+=[P.donel([(.12,1.66,'5FB8A8',0),(.10,1.74,'5FB8A8',0),(.02,1.80,'FFD23F',0),(.001,1.86,'FFD23F',0)],(s*.36,-.20,0),12,parlak=.3),P.donel([(.055,1.08),(.045,1.60)],(s*.42,-.29,0),10,'FFFFFF'),P.donel([(.055,1.08),(.045,1.60)],(s*.42,.29,0),10,'FFFFFF')]
    for x in (-.22,0,.22): p+=[P.donel([(.001,-.01),(.085,-.01),(.085,.01),(.001,.01)],(x,-.25,1.38),14,'E2895C',0,.1,rot('x',90)),P.donel([(.001,-.015),(.06,-.015),(.06,.015),(.001,.015)],(x,-.252,1.38),14,'4A3226',0,.05,rot('x',90))]
    for (x,y,z,a,c) in ((-.34,-.44,1.115,20,'DDE6F0'),(.38,-.42,1.115,-30,'B9C6DA'),(.05,-.30,1.66,0,'DDE6F0'),(-.55,-.60,0,40,'B9C6DA'),(.60,-.55,0,-60,'DDE6F0'),(.35,-.80,0,10,'9FB0CC')):
        M=rot('z',a); o=np.array([x,y,z]); f=lambda v: tuple(o+M@np.array(v)); p+=[top_(f((0,.02,.075)),(.062,.10,.062),c,9,7,.15),top_(f((0,-.06,.15)),.044,c,8,6,.15),top_(f((0,-.10,.145)),(.012,.022,.012),'FF8A1F',6,4),top_(f((0,.12,.08)),(.03,.06,.015),'6B7890',7,4)]+[top_(f((s*.028,-.085,.16)),.008,'23202E',5,4) for s in (-1,1)]
    return p
# ---------------- ADALAR ----------------
def bisikletler():
    p=[K((0,.30,.05),(1.7,.08,.06),'8A93A6',.02,.5)]+[cub((x,.30,.06),(x,.30,.42),.022,'8A93A6') for x in (-.75,-.25,.25,.75)]+[cub((-.8,.30,.42),(.8,.30,.42),.022,'8A93A6')]
    def bis(o,a,ren):
        q=[]; r=.255
        for x in (-.40,.40): q.append(P.simit((x,0,r+.02),r,.026,24,6,'33405C',0,.2,rot('x',90))); q.append(cub((x,-.03,r+.02),(x,.03,r+.02),.03,'DDE3EE')); q+=[cub((x+.24*np.cos(b),0,r+.02+.24*np.sin(b)),(x-.24*np.cos(b),0,r+.02-.24*np.sin(b)),.006,'DDE3EE',4) for b in np.arange(0,3.1,.52)]
        A,B,C_,E,G=(-.40,0,r+.02),(-.05,0,r),(-.16,0,.66),(.28,0,.70),(.40,0,r+.02); q+=[cub(u,v,.024,ren,8,.5) for u,v in ((A,B),(A,C_),(B,C_),(C_,E),(B,E),(E,G))]+[cub(C_,(-.19,0,.74),.018,'DDE3EE'),top_((-.20,0,.76),(.11,.06,.035),'5A3A2E',9,6),cub(E,(.25,0,.84),.018,'DDE3EE'),cub((.25,-.20,.86),(.25,.20,.86),.018,'DDE3EE')]+[cub((.25,s*.20,.86),(.16,s*.21,.86),.022,'5A3A2E') for s in (-1,1)]
        q+=[P.donel([(.09,0),(.13,.16),(.115,.16),(.08,.03),(.001,.03)],(.44,0,.60),12,'D9A264')]+[top_((.44+dx,dy,.78),.045,c,7,5) for dx,dy,c in ((-.05,.03,'FF7DB4'),(.05,.02,'FFFFFF'),(0,-.05,'FFC933'))]; return tasi(q,o,1.0,a)
    return p+bis((-.12,-.05,0),24,'E8483F')+bis((.18,-.48,0),20,'2FA39A')
def cam():
    p=[tup([(0,0,-.02),(.06,0,.5),(-.03,.02,1.05),(.02,0,1.55)],.11,'8A5A3B',.05),tup([(.0,0,1.05),(.25,.05,1.35),(.42,.05,1.55)],.05,'8A5A3B',.05),tup([(0,0,.95),(-.28,0,1.25),(-.45,0,1.45)],.05,'8A5A3B',.05)]
    m=[((0,0,1.86),(.62,.55,.24)),((.48,.05,1.66),(.42,.40,.19)),((-.50,0,1.58),(.44,.40,.19)),((.05,-.25,1.68),(.45,.32,.18)),((0,0,2.08),(.36,.34,.18))]
    def f(q):
        d=None
        for c,s in m: e=elips(q,c,s); d=e if d is None else bir(d,e,.06)
        return d+.018*np.sin(q[...,0]*21)*np.sin(q[...,1]*19)*np.sin(q[...,2]*23)
    p+=D.sdfp(f,(-1.05,-.75,1.25),(1.05,.7,2.4),.06,lambda V,N: R('5FA84E')*yum(V[:,2:3]+.2*N[:,2:3],1.5,2.2)+R('2F7445')*(1-yum(V[:,2:3]+.2*N[:,2:3],1.5,2.2)),.04); q=rs(3)
    p+=[top_((q.uniform(-.8,.8),q.uniform(-.7,.5),.02),(.045,.045,.04),'8A5A3B',6,4) for _ in range(7)]
    p+=[cub((.86,-.30,0),(.86,-.30,.72),.035,'A9744A')]; H=[np.array([.05+.81*t,-.05-.25*t,.70-.36*4*t*(1-t)*.62]) for t in np.linspace(0,1,9)]
    for i in range(1,7): p.append(K(tuple((H[i]+H[i+1])/2),(.115,.34,.03),['E8483F','FFF4DC'][i%2],.01,.05,1,rot('y',-np.degrees(np.arctan2(H[i+1][2]-H[i][2],H[i+1][0]-H[i][0])))))
    p+=[cub(H[0],H[1],.012,'F4EBDD',5),cub(H[7],H[8],.012,'F4EBDD',5)]; return p
def kosk():
    p=ev(1.25,.95,1.20,'FFFFFF','8FA9B8','8FC1E3','2F6B8F',True); p+=tasi(ev(.55,.60,1.72,'FFFFFF','8FA9B8','8FC1E3','2F6B8F',False),(.72,.05,0)); 
    p+=[K((-.18,-.66,.03),(1.05,.36,.07),'E7C9A0',.015)]+[cub((-.18+x,-.80,.06),(-.18+x,-.80,.60),.022,'FFFFFF') for x in (-.48,-.16,.16,.48)]+[K((-.18,-.64,.62),(1.14,.42,.05),'8FA9B8',.015)]
    for i in range(10): p.append(K((-.60+i*.12,-.49,1.13),(.06,.02,.07),'DDE6F0',.004))
    p+=saksi((-.78,-.72,0),.11,.18,'E2895C','B06BE8',2)+saksi((.55,-.62,0),.11,.18,'E2895C','FF7DB4',5); return p
def fener():
    p=[]; q=rs(6); [p.append(top_((.78*np.cos(a)+q.uniform(-.06,.06),.72*np.sin(a),.03),(q.uniform(.16,.24),q.uniform(.15,.2),q.uniform(.10,.17)),['D3CABB','BDB3A4','A39B90'][i%3],8,6,.03)) for i,a in enumerate(np.arange(0,6.2,.62))]
    prof=[(.62,0,'E9E2D2',0),(.60,.16,'E9E2D2',0)]; z=.16; 
    for i in range(6): r0=.46-.030*i; prof+=[(r0,z,['E8483F','FFFFFF'][i%2],0),(r0-.030,z+.29,['E8483F','FFFFFF'][i%2],0)]; z+=.29
    p.append(P.donel(prof+[(.38,z,'33405C',0),(.38,z+.06,'33405C',0),(.001,z+.06,'33405C',0)],(0,0,0),24,parlak=.25)); 
    for i in range(12): a=i*np.pi/6; p.append(cub((.35*np.cos(a),.35*np.sin(a),z+.05),(.35*np.cos(a),.35*np.sin(a),z+.20),.010,'33405C',5))
    p.append(P.simit((0,0,z+.20),.35,.013,24,5,'33405C')); p.append(P.donel([(.19,z+.06),(.19,z+.36)],(0,0,0),16,'FFE88A',0,.9)); p+=[cub((.195*np.cos(a),.195*np.sin(a),z+.06),(.195*np.cos(a),.195*np.sin(a),z+.36),.012,'33405C',5) for a in np.arange(0,6.2,1.047)]
    p.append(P.donel([(.26,z+.35,'E8483F',0),(.24,z+.40,'E8483F',0),(.10,z+.54,'E8483F',0),(.03,z+.58,'FFD23F',0),(.012,z+.70,'FFD23F',0),(.001,z+.71,'FFD23F',0)],(0,0,0),20,parlak=.35)); p.append(K((0,-.455,.36),(.20,.08,.38),'7A4A2E',.015)); p+= [K((0,-.42+.055*k,.95+.55*k),(.11,.06,.16),'33405C',.01,.6) for k in (0,1)]; return p
def sezlong():
    p=[P.donel([(1.0,0),(.96,.035),(.001,.04)],(0,0,0),26,'F2DDA9',0,.03)]
    for k,(x,c) in enumerate(((-.44,'2F80C4'),(.44,'E8483F'))):
        for y in (-.62,.10): p+=[cub((x+s*.17,y,.03),(x+s*.17,y,.20),.02,'E0A05A',6) for s in (-1,1)]
        p.append(K((x,-.26,.21),(.40,.92,.045),'E0A05A',.015)); p.append(K((x,.30,.36),(.40,.44,.045),'E0A05A',.015,.1,1,rot('x',42)))
        for i in range(5): p.append(K((x,-.62+i*.18,.245),(.36,.18,.035),c if i%2==0 else 'FFFFFF',.012,.05))
        for i in range(2): p.append(K((x,.21+i*.135,.315+i*.12),(.36,.19,.035),['FFFFFF',c][i],.012,.05,1,rot('x',42)))
        p.append(top_((x,.42,.52),(.15,.05,.07),'FFFFFF',10,6,.05))
    p+=semsiye((0,.28,.0),.80,1.55,'FFC933','FFFFFF'); q=rs(1); p+=[top_((.02,-.66,.13),.125,'FFFFFF',16,10,.4)]
    V,F,N,C,G=p[-1]; ang=np.arctan2(V[:,1]+.66,V[:,0]-.02); C=C.copy(); C[:,:3]=np.where((np.floor((ang+np.pi)/(np.pi/3)).astype(int)%2==0)[:,None],R('E8483F'),R('FFFFFF')); p[-1]=(V,F,N,C,G)
    p+=[P.donel([(.03,0),(.055,.14),(.045,.14),(.001,.12)],(0,-.12,.04),10,'FF8A1F',0,.4),cub((0,-.12,.12),(.03,-.12,.24),.008,'FFFFFF',5)]; p.append(P.donel([(.001,0),(.10,.01),(.001,.03)],(.72,-.62,.03),5,'FF8A5C')); return p
YAPI=[[bank,lamba,ciceklik,simit_araba,kedi_evi],[renkli_evler,camasir,cesme,saksilar,merdiven],[laleler,kamelya,erguvan,golet,salincak],[kule,tramvay,plakci,kafe,kus_evi],[fener,cam,kosk,bisikletler,sezlong]]
def arsa():
    q=rs(3); p=[P.donel([(.86,0),(.80,.03),(.001,.035)],(0,0,0),22,'C9A27A',0,.02)]
    for a in np.arange(.4,6.6,1.047): p.append(cub((.80*np.cos(a),.80*np.sin(a),0),(.80*np.cos(a),.80*np.sin(a),.34),.035,'E0A05A')); b=a+1.047; p.append(tup([(.80*np.cos(a+(b-a)*t),.80*np.sin(a+(b-a)*t),.29-.09*4*t*(1-t)) for t in np.linspace(0,1,7)],.013,'FFFFFF',.05))
    p+=[K((-.22,.10,.16),(.34,.34,.28),'D9A264',.02),K((-.22,.10,.16),(.36,.06,.30),'B98350',.01),K((.22,-.02,.07),(.52,.13,.07),'E7B77C',.012),K((.24,.05,.14),(.52,.13,.07),'DDA96B',.012,.1,1,rot('z',12)),cub((.02,-.30,.06),(.36,-.34,.06),.022,'A9744A'),K((.02,-.30,.07),(.08,.20,.09),'8A93A6',.02,.6)]; return p
def bulut(t=0):
    q=rs(t+3); m=[((x,q.uniform(-.10,.10),.16+q.uniform(0,.06)),q.uniform(.30,.40)) for x in (-.34,-.02,.32)]+[((q.uniform(-.2,.2),.05,.36),.30),((-.12,-.22,.12),.26),((.24,-.20,.12),.25)]
    def f(p_):
        d=None
        for c,s in m: e=np.linalg.norm((p_-np.array(c))*np.array([1,1,1.15]),axis=-1)-s; d=e if d is None else bir(d,e,.07)
        return d
    return D.sdfp(f,(-.9,-.75,-.4),(.9,.6,.85),.05,lambda V,N: R('FFFFFF')*yum(V[:,2:3]+.3*N[:,2:3],-.1,.35)+R('C9D8EC')*(1-yum(V[:,2:3]+.3*N[:,2:3],-.1,.35)),.02)
def tas(x,y,z,w,d,ren,pah=.02,h=.05):   # ust yuzu pahli tas
    a,b=w/2,d/2; t=[(-a+pah,-b+pah),(a-pah,-b+pah),(a-pah,b-pah),(-a+pah,b-pah)]; o=[(-a,-b),(a,-b),(a,b),(-a,b)]; V=[];N=[];F=[]
    V+=[(x+p[0],y+p[1],z) for p in t]; N+=[(0,0,1.0)]*4; F+=[(0,1,2),(0,2,3)]
    for i in range(4):
        j=(i+1)%4; k=len(V); n=np.array([(0,-1,1),(1,0,1),(0,1,1),(-1,0,1)][i],float); n/=np.linalg.norm(n); V+=[(x+o[i][0],y+o[i][1],z-h),(x+o[j][0],y+o[j][1],z-h),(x+t[j][0],y+t[j][1],z),(x+t[i][0],y+t[i][1],z)]; N+=[n]*4; F+=[(k,k+1,k+2),(k,k+2,k+3)]
    return (np.array(V,float),np.array(F),np.array(N,float),np.tile(np.append(R(ren),0),(len(V),1)),np.full(len(V),.05))
def meydan(m):
    q=rs(m); X=10.5; p=[]; cim=['A6D467','9ACB62','A9DB6C','86B56A','B7D77A','9FCF72'][m]; tasr=['EFE3CC','E9DCC6','F1E8D6','D9D2C6','F2E4C4','ECE6DA'][m]
    p.append(K((0,.30,.05),(2*X,9.4,.50),tasr,.08,.05)); p.append(K((0,.55,.09),(2*X-.3,8.9,.48),cim,.06,.03))
    for i in range(int(2*X/.9)): p.append(K((-X+.45+i*.9,-4.24,.31),(.88,.34,.12),['F7EEDC','EDE1CB'][i%2],.03,.05))
    pal=[['F3DFC1','E9B48F','F7E9D2'],['E0D2BE','CDBBA5','EADFCF','D9A98C'],['F4E6C8','EBD9B4'],['CFC8C4','BDB5B2','DCD6D0'],['E9C48E','DDB074','F0D2A2'],['F1ECE2','E2DACB']][m]
    p.append(K((0,.05,.20),(10.75 if m!=4 else 10.4,8.12,.30),['D9BFA0','A8957E','D8C39C','9F9896','A87C48','B9B0A0'][m],.03,.03)) if m!=2 else None
    if m==4:   # ahsap guverte
        for i in range(17):
            y=-3.86+i*.45
            for x0,w in ((-2.6,5.0),(2.6,5.2)) if i%2 else ((-3.6,3.2),(0,3.9),(3.6,3.2)): p.append(tas(x0,y,.36,w-.03,.43,pal[q.randint(3)]))
    elif m==2:  # cimende genis yol + orta daire
        for i in range(24):
            for j in range(18):
                x,y=-5.2+i*.45,-3.85+j*.45; r=np.hypot(x,(y+.2)*1.1)
                if r<2.35 or abs(y+3.6)<.5 or (abs(x)<.75): p.append(tas(x,y,.36,.43,.43,pal[(i+j)%2],.02))
    else:
        s={0:.62,1:.46,3:.56,5:.50}[m]; nx=int(10.8/s); ny=int(8.0/s)
        for i in range(nx):
            for j in range(ny):
                x=-5.4+s*(i+.5)+(s/2 if m==1 and j%2 else 0); y=-3.95+s*(j+.5)
                if abs(x)>5.3: continue
                r=np.hypot(x,y+.1); c=pal[(i+j)%2] if m==0 else pal[q.randint(len(pal))] if m==1 else pal[0 if (i//2+j//2)%2 else 1]
                if m==0 and 1.5<r<2.1: c='7FB7C9'
                if m==3 and (abs(r-1.7)<.32): c='E8B25C'
                if m==5: c={0:'7FB4C9',1:'A9CFDC'}.get(int(np.floor((y+.55*np.sin(x*1.15))/.50+40))%4,pal[(i+j)%2])   # dalga deseni
                p.append(tas(x,y,.36,s-.02,s-.02,c))
    for s in (-1,1):
        for y in np.arange(-3.2,4.4,1.5): t=q.randint(3); p+=tasi(D.cali(cicek=['FFFFFF','FF9EC4','FFC933'][t],t=int(q.randint(9))),(s*(6.05+q.uniform(-.1,.2)),y,.33),1.15) if q.rand()<.75 else tasi(D.agac(['cinar','selvi','erguvan'][t],int(q.randint(9))),(s*6.4,y,.33),1.0)
        for y in (-3.95,): p.append(P.donel([(.09,.30),(.09,.62),(.13,.65),(.13,.72),(.001,.74)],(s*4.2,y-.05,0),12,'33405C',0,.4)); p.append(P.donel([(.09,.30),(.09,.62),(.13,.65),(.13,.72),(.001,.74)],(s*1.2-.2,y-.05,0),12,'33405C',0,.4))
    return p
def _dort(x,y,z,a,b,ren,parlak=.05): return (np.array([(x-a,y,z-b),(x+a,y,z-b),(x+a,y,z+b),(x-a,y,z+b)],float),np.array([(0,1,2),(0,2,3)]),np.tile((0,-1.0,0),(4,1)),np.tile(np.append(R(ren),0),(4,1)),np.full(4,parlak))
def _kirma(ex,ey,z0,z1,cati,rg=None):   # kirma cati (dort egim)
    V=[];N=[];F=[]; rg=max(.05,ex-ey) if rg is None else rg; T=[np.array([-rg,0,z1]),np.array([rg,0,z1])]; Q=[np.array([x*ex,y*ey,z0]) for x,y in ((-1,-1),(1,-1),(1,1),(-1,1))]
    for poly in ([Q[0],Q[1],T[1],T[0]],[Q[1],Q[2],T[1]],[Q[3],Q[0],T[0]],[Q[2],Q[3],T[0],T[1]]):
        nn=np.cross(poly[1]-poly[0],poly[2]-poly[0]); nn/=np.linalg.norm(nn); o=len(V); V+=poly; N+=[nn]*len(poly); F+=[(o,o+i,o+i+1) for i in range(1,len(poly)-1)]
    return (np.array(V),np.array(F),np.array(N),np.tile(np.append(R(cati),0),(len(V),1)),np.full(len(V),.05))
def _besik(ex,ey,z0,z1,cati,duvar):   # besik cati: ucgen alin one bakar
    A=[np.array([-ex,-ey,z0]),np.array([ex,-ey,z0]),np.array([0,-ey,z1]),np.array([-ex,ey,z0]),np.array([ex,ey,z0]),np.array([0,ey,z1])]; V=[];N=[];F=[];C=[]
    for poly,r in (([A[0],A[2],A[5],A[3]],cati),([A[1],A[4],A[5],A[2]],cati),([A[0]*[.93,.96,1],A[1]*[.93,.96,1],A[2]-[0,-.03*ey,.05]],duvar)):
        nn=np.cross(poly[1]-poly[0],poly[2]-poly[0]); nn/=np.linalg.norm(nn); nn=nn if nn[2]>=0 and r==cati or r==duvar and nn[1]<0 else -nn; o=len(V); V+=poly; N+=[nn]*len(poly); C+=[np.append(R(r),0)]*len(poly); t=[(o,o+i,o+i+1) for i in range(1,len(poly)-1)]
        if np.dot(np.cross(poly[1]-poly[0],poly[2]-poly[0]),nn)<0: t=[(a,c,b) for a,b,c in t]
        F+=t
    return (np.array(V),np.array(F),np.array(N),np.array(C),np.full(len(V),.05))
KEP=['4E8F8A','5B7FB5','C8643C','6E9A55','B5566B','8A6A4A']
def uzak_ev(en,der,H,ren,cati,q,tip=None):
    """yamac evi: kirma / besik cati, teras, cumba; kapi, kepenk, sove, baca, saksi. tip None = rastgele"""
    tip=['kirma','kirma','besik','teras','cumba','cumba'][q.randint(6)] if tip is None else tip; kat=max(1,int(H/.55)); n=max(2,int(en/.42)); y=-der/2-.006; z1=H+.30+.1*en
    if tip=='cumba' and kat<2: tip='kirma'
    p=[K((0,0,H/2),(en,der,H),ren,.02),_dort(0,y-.002,.055,en/2,.055,'D9CDB8')]
    if tip=='teras':
        p+=[K((0,0,H+.03),(en+.10,der+.10,.06),'FFF6E8',.015),K((0,-der/2-.02,H+.13),(en+.08,.05,.16),ren,.012),K((-en/2-.02,0,H+.13),(.05,der+.06,.16),ren,.012),K((en/2+.02,0,H+.13),(.05,der+.06,.16),ren,.012)]
        k=q.randint(3)
        if k==0: p+=[cub((0,.05,H),(0,.05,H+.62),.018,'EDE4D3',5),P.donel([(.36,.44,['E8483F','FFC928','4E8F8A'][q.randint(3)],0),(.20,.56,'FFFFFF',0),(.001,.64,'E8483F',0)],(0,.05,H),8,parlak=.1)]
        elif k==1: p+=[cub((-en*.38,.1,H),(-en*.38,.1,H+.52),.016,'8A6A4A',4),cub((en*.38,.1,H),(en*.38,.1,H+.52),.016,'8A6A4A',4)]+[_dort(-en*.38+en*.76*(i+.5)/5,.1,H+.37,.055,.11,['FFFFFF','F4776B','5FB8D9','FFC94A','FFFFFF'][i]) for i in range(5)]
        else: p+=[top_((sx*en*.30,-.05,H+.22),(.15,.13,.15),['5DAE4B','F58AC0','6DB84E'][q.randint(3)],6,4,.03) for sx in (-1,1)]
    elif tip=='besik': p+=[_besik((en+.16)/2,(der+.14)/2,H-.01,H+.34+.16*en,cati,ren),_dort(0,y-.03,H+.14,.075,.09,'6E93B8',.6)]
    else: p+=[K((0,0,H-.005),(en+.10,der+.10,.045),'FFF6E8',.01),_kirma((en+.16)/2,(der+.16)/2,H+.012,z1,cati)]
    if tip!='teras' and q.rand()<.55: s=1 if q.rand()<.5 else -1; p+=[K((s*en*.24,.12,H+.30),(.11,.11,.42),'D9C6A6',.012),K((s*en*.24,.12,H+.52),(.15,.15,.045),'B8604A',.01)]
    kep=KEP[q.randint(len(KEP))] if q.rand()<.45 else None; kp=q.randint(n); cum=n//2 if n%2 else None
    for k in range(kat):
        z=.34+k*(H-.12)/kat
        if tip=='cumba' and k>=1: continue
        for i in range(n):
            x=-en/2+en*(i+.5)/n
            if k==0 and i==kp: p+=[_dort(x,y-.003,.235,.115,.20,'FFF6E8'),_dort(x,y-.007,.225,.085,.175,['7A4A2E','4E6E8F','5C8A5A','A8483C'][q.randint(4)],.2)]; continue
            p+=[_dort(x,y-.002,z,.108,.148,'FFFBF0'),_dort(x,y-.005,z,.080,.120,'6E93B8' if q.rand()<.8 else 'FFE2A0',.6)]
            if kep: p+=[_dort(x+s*.135,y-.004,z,.030,.135,kep) for s in (-1,1)]
    if tip=='cumba':   # ust katlar one cikar
        z0=.34+(H-.12)/kat-.24; h=H-z0-.02; cw=en*(.62 if n>2 else .72); yc=-der/2-.09; p+=[K((0,yc,z0+h/2),(cw,.20,h),ren,.018),K((0,yc,z0-.01),(cw+.05,.24,.045),'FFF6E8',.01)]; yw=(en-cw)/4-.025
        if yw>.035: p+=[_dort(s*(cw+en)/4,y-.003,.34+k*(H-.12)/kat,min(yw,.06),.11,'6E93B8',.6) for s in (-1,1) for k in range(1,kat)]
        for k in range(1,kat):
            z=.34+k*(H-.12)/kat; m=max(2,int(cw/.30))
            for i in range(m): x=-cw/2+cw*(i+.5)/m; p+=[_dort(x,yc-.103,z,.095,.145,'FFFBF0'),_dort(x,yc-.106,z,.068,.118,'6E93B8' if q.rand()<.8 else 'FFE2A0',.6)]
    if q.rand()<.25 and kat>1: x=en*q.uniform(-.25,.25); p+=[K((x,y-.06,.26+(H-.12)/kat-.03),(.34,.14,.03),'B98350',.006)]+[top_((x+d,y-.07,.30+(H-.12)/kat),(.07,.06,.06),['F0525F','FF7DB4','FFC928'][q.randint(3)],5,4,.05) for d in (-.10,.02,.13)]
    return p
# ---- semtlerin yamactaki simge yapilari ----
def saat_kulesi():   # Moda
    p=[K((0,0,.10),(1.0,1.0,.20),'D9CDB8',.03),K((0,0,1.15),(.62,.62,1.95),'F4E3C4',.03),K((0,0,.62),(.70,.70,.06),'FFF6E8',.01),K((0,0,1.30),(.70,.70,.06),'FFF6E8',.01),K((0,0,2.14),(.78,.78,.10),'FFF6E8',.02),K((0,0,2.42),(.60,.60,.52),'F4E3C4',.02),K((0,0,2.70),(.74,.74,.07),'FFF6E8',.015),_kirma(.38,.38,2.73,3.30,'4E8F8A',.02),cub((0,0,3.28),(0,0,3.52),.02,'FFD23F',5),top_((0,0,3.54),.05,'FFD23F',6,4)]
    D_=[(P.donel([(.001,0),(.21,0),(.21,.03),(.001,.03)],(0,0,0),18,c,0,.2),r) for c,r in (('8A5A3B',1),)]
    for ren,r,dy in (('8A5A3B',.235,0),('FFFDF4',.20,.012)): V,F,N,C,G=P.donel([(r,0),(r,.02),(.001,.021)],(0,0,0),18,ren,0,.25); M=np.array([[1,0,0],[0,0,-1],[0,1,0]],float); p.append((V@M.T+np.array([0,-.305-dy,2.43]),F,N@M.T,C,G))
    p+=[_dort(0,-.345,2.49,.013,.075,'33405C'),_dort(.045,-.345,2.43,.055,.012,'33405C')]+[_dort(0,-.316,z,.09,.16,'6E93B8',.6) for z in (.98,1.72)]+[_dort(0,-.317,.42,.13,.22,'7A4A2E',.2)]; return p
def kirmizi_mektep():   # Balat: tepedeki kirmizi tugla okul
    T,B='B8483C','F2DEC2'; p=[K((0,0,.80),(2.35,.80,1.60),T,.02),K((0,0,1.62),(2.45,.90,.07),B,.012),K((0,-.05,1.15),(.66,.95,2.30),'C2503F',.02),K((0,-.05,2.32),(.76,1.05,.08),B,.012),P.donel([(.30,0,'C2503F',0),(.30,.34,'C2503F',0),(.35,.35,B,0),(.35,.40,B,0),(.31,.41,'8FA9B8',0),(.27,.60,'8FA9B8',0),(.15,.76,'8FA9B8',0),(.02,.82,'8FA9B8',0),(.018,1.0,'FFD23F',0),(.001,1.02,'FFD23F',0)],(0,-.05,2.34),16,parlak=.2)]
    for s in (-1,1): p+=[K((s*1.02,-.02,.98),(.40,.90,1.96),'C2503F',.02),K((s*1.02,-.02,1.98),(.48,.98,.07),B,.012),_kirma(.23,.48,2.01,2.34,'8FA9B8',.02)]
    for z in (.42,.92,1.36):
        for x in (-.66,-.47,.47,.66): p+=[_dort(x,-.408,z,.062,.145,B),_dort(x,-.412,z,.042,.12,'6E93B8',.6)]
        for s in (-1,1): p+=[_dort(s*1.02,-.476,z,.085,.15,B),_dort(s*1.02,-.480,z,.058,.12,'FFE2A0' if z>.9 and z<1 else '6E93B8',.6)]
    p+=[_dort(0,-.532,.30,.15,.28,B),_dort(0,-.536,.28,.11,.24,'7A4A2E',.2)]+[_dort(x,-.532,z,.07,.15,B) for x in (-.18,.18) for z in (1.05,1.62)]+[_dort(x,-.536,z,.048,.12,'6E93B8',.6) for x in (-.18,.18) for z in (1.05,1.62)]; return p
def sari_kosk():   # Emirgan: korudaki sari kosk
    D1,B,Ct='FFD873','FFFDF4','A85F45'; p=[K((0,0,.08),(2.3,1.15,.16),'E3D6C0',.02),K((0,0,.86),(1.90,.85,1.42),D1,.02),K((0,-.06,.98),(.72,1.02,1.66),D1,.02),K((0,0,.86),(1.96,.91,.05),B,.01),K((0,0,1.58),(2.10,1.02,.06),B,.012),_kirma(1.12,.60,1.61,2.05,Ct),K((0,-.10,1.84),(.86,1.14,.06),B,.012),_kirma(.50,.62,1.87,2.32,Ct,.02),cub((0,-.10,2.28),(0,-.10,2.56),.016,'FFD23F',5)]
    for s in (-1,1):
        for x in (.50,.78):
            for z in (.48,1.22): p+=[_dort(s*x,-.434,z,.085,.17,B),_dort(s*x,-.438,z,.058,.14,'6E93B8',.6)]
    p+=[_dort(x,-.578,1.34,.085,.20,B) for x in (-.2,.02,.24)]+[_dort(x,-.582,1.34,.058,.17,'6E93B8',.6) for x in (-.2,.02,.24)]+[_dort(0,-.578,.42,.14,.26,B),_dort(0,-.582,.40,.10,.23,'8A5A3B',.2)]+[cub((s*.42,-.74,.14),(s*.42,-.74,.86),.028,B,6) for s in (-1,1)]+[K((0,-.66,.90),(1.0,.30,.06),B,.012)]+[top_((s*1.02,-.55,.24),(.17,.15,.17),'F58AC0' if s>0 else '6DB84E',7,5,.03) for s in (-1,1)]; return p
def kamondo():   # Galata: kivrimli merdiven
    p=[K((0,.55,.62),(2.3,.30,1.24),'DCCDB4',.02),K((0,.40,1.27),(2.36,.12,.07),'F2E6CF',.012)]
    for s in (-1,1):
        for i in range(1,9): a=i/8; x=s*(.16+.72*np.sin(a*np.pi*.94)); yy=-.62+1.05*a; h=.10+1.05*a; p.append(K((x,yy,h/2),(.50,.15,h),['EFE3CD','E3D4B8'][i%2],.01)); p.append(top_((x+s*.27,yy,h+.12),(.05,.05,.12),'F7EEDC',6,4,.05))
        p+=[cub((s*1.0,.34,1.28),(s*1.0,.34,1.78),.022,'33405C',5),top_((s*1.0,.34,1.84),.075,'FFE88A',7,5,.9)]
    p+=[K((0,-.62,.05),(.98,.15,.10),'EFE3CD',.01),K((0,-.10,.30),(.40,.40,.60),'E3D4B8',.03),P.donel([(.17,.60,'C8643C',0),(.21,.76,'C8643C',0),(.001,.76,'C8643C',0)],(0,-.10,0),10),top_((0,-.10,.90),(.22,.22,.19),'F0525F',8,5,.05)]; return p
def degirmen():   # Adalar: yel degirmeni
    p=[P.donel([(.74,0,'D3CABB',0),(.72,.14,'D3CABB',0),(.60,.15,'FFFDF6',0),(.47,1.52,'FFFDF6',0),(.50,1.56,'E8DCC4',0),(.50,1.62,'E8DCC4',0),(.52,1.63,'5B7FB5',0),(.34,1.92,'5B7FB5',0),(.08,2.16,'5B7FB5',0),(.001,2.18,'FFD23F',0)],(0,0,0),18,parlak=.1),_dort(0,-.625,.36,.13,.24,'5B7FB5',.2),cub((0,-.30,1.72),(0,-.80,1.72),.045,'8A5A3B',6),top_((0,-.82,1.72),.075,'FFD23F',7,5,.3)]
    for i in range(4):
        a=np.pi/4+i*np.pi/2+.18; u=np.array([np.cos(a),0,np.sin(a)]); v=np.array([-np.sin(a),0,np.cos(a)]); c=np.array([0,-.80,1.72]); p.append(cub(c,c+u*1.10,.018,'8A5A3B',4))
        Q=[c+u*.24+v*.02,c+u*1.06+v*.02,c+u*1.06+v*.30,c+u*.24+v*.24]; V=np.array(Q); nn=np.cross(V[1]-V[0],V[2]-V[0]); F=np.array([(0,1,2),(0,2,3)]) if nn[1]<0 else np.array([(0,2,1),(0,3,2)]); p.append((V,F,np.tile((0,-1.0,0),(4,1)),np.tile(np.append(R('F4776B' if i%2 else 'FFFFFF'),0),(4,1)),np.full(4,.05)))
    p+=[_dort(0,-.545,1.02,.075,.11,'6E93B8',.6)]; return p
SIMGE=[(saat_kulesi,.62,2,-2.55),(kirmizi_mektep,1.36,2,2.10),(sari_kosk,1.30,1,-2.35),(kamondo,1.30,1,2.30),(degirmen,1.05,2,2.45)]   # yapi, yarim en, sira, x
import uskudar as _U, sys as _s
_y,_ras=_U.kur(_s.modules[__name__]); YAPI.append(_y); SIMGE.append((_ras,1.28,2,-2.35))
def uzak_agac(c,s,ren,q,ince=False): 
    p=[P.donel([(.05*s,0),(.05*s,.5*s)],c,6,'8A5A3B',0,.03)]; k=[(0,0,.72,.40),(.20,.05,.58,.26),(-.20,-.03,.60,.27),(.02,-.12,.90,.26)]
    for x,y,z,r in k: v=top_((c[0]+x*s,c[1]+y*s,c[2]+z*s),r*s,ren,*((9,6) if ince else (7,5)),.03); p.append(v)
    return p
def serit_(X,y0,y1,z,ren,n):   # ust yuzey
    V=[];F=[]
    for i in range(n+1): x=-X+2*X*i/n; V+=[(x,y0,z),(x,y1,z)]
    for i in range(n): a=2*i; F+=[(a,a+2,a+3),(a,a+3,a+1)]
    return (np.array(V,float),np.array(F),np.tile((0,0,1.0),(len(V),1)),np.tile(np.append(R(ren),0),(len(V),1)),np.full(len(V),.03))
def duvar_(X,y0,z,ren,n):   # istinat duvari + kapak tasi
    V=[];F=[];N=[]
    for (a,b),(c,d),nn in (((y0,-.2),(y0,z-.02),(0,-1,0)),((y0-.05,z-.10),(y0-.05,z+.05),(0,-1,0)),((y0-.05,z+.05),(y0+.12,z+.05),(0,0,1))):
        o=len(V)
        for i in range(n+1): x=-X+2*X*i/n; V+=[(x,a,b),(x,c,d)]; N+=[nn,nn]
        for i in range(n): k=o+2*i; F+=[(k,k+2,k+3),(k,k+3,k+1)]
    return (np.array(V,float),np.array(F),np.array(N,float),np.tile(np.append(R(ren),0),(len(V),1)),np.full(len(V),.04))
def bir_(L):   # parcalari tek orguye toplar (koy bukulmesinde ev butun kalsin)
    V=[];F=[];N=[];C=[];G=[];o=0
    for v,f,n,c,g in L: V.append(v);F.append(np.asarray(f)+o);N.append(n);C.append(c);G.append(g);o+=len(v)
    return np.concatenate(V),np.concatenate(F),np.concatenate(N),np.concatenate(C),np.concatenate(G)
def yamac(m):   # y: 0 -> 20 geriye, basamaklar
    q=rs(m+20); p=[]; X=10.5; evr=[['F6B8A0','FFE0A8','F4F0E6','A8D0E6','F2A6A6'],['F4776B','FFC94A','5FB8D9','8ED08A','F09AC0','B48AE0'],['FFF1DC','F7D9B0','DDEBD0','F4F0E6'],['E9D8BE','DDC3A2','F0E4D0','D9B79A','C9D3DE'],['FFFFFF','FFF4DC','E6F1F7','FDE6D0'],['D9705C','F3E3C6','9CC4C9','E8B07A','F6EFE2']][m]; cat=['D9694F','C9583F','B8604A'] if m!=4 else ['8FA9B8','D9694F','6F93A6']; cim=['93C95C','8ABF5A','9AD063','7DAE66','8CBF62','88C064'][m]; ag=[['6DB84E','5AA648','F58AC0'],['6DB84E','5AA648'],['6DB84E','F58AC0','7CC75A','E8C04A'],['5F9E55','4E8C4C'],['3F8A4C','4F9A50','2F7445'],['5DAE4E','4C9A48','F58AC0','6DB84E']][m]; evo=[.78,.92,.42,.92,.34,.66][m]
    for r in range(9):
        y0=.0+r*2.15; h=.55+r*.80; p+=[serit_(X,y0,y0+2.9+(12 if r==8 else 0),h,cim,24),duvar_(X,y0,h,['EADFCB','DCCDB4'][r%2],24)]
        x=-X+.3+q.uniform(0,.6); koyuldu=False
        while x<X-.4:
            if r==SIMGE[m][2] and not koyuldu and x+1.3>SIMGE[m][3]-SIMGE[m][1]: koyuldu=True; p.append(bir_(tasi(SIMGE[m][0](),(SIMGE[m][3],y0+1.35,h-.02),1.0))); x=SIMGE[m][3]+SIMGE[m][1]+.08; continue   # semtin simge yapisi
            if q.rand()<evo*(1 if r<7 else .5) and r<8: w=q.uniform(.95,1.55); H=[.62,1.18,1.18,1.72][q.randint(4)]; ey=y0+1.18+q.uniform(-.28,.22); p+=[bir_(tasi(uzak_ev(w,.95,H,evr[q.randint(len(evr))],cat[q.randint(3)],q),(x+w/2,ey,h-.02)))]; x+=w+q.uniform(.06,.40)
            else: s=q.uniform(.85,1.35); p+=uzak_agac((x+.35,y0+1.1+q.uniform(-.35,.5),h-.03),s,ag[q.randint(len(ag))],q,r<2); x+=.72*s+q.uniform(0,.12)
            if q.rand()<.60: p+=uzak_agac((x+q.uniform(-.2,.2),y0+q.uniform(.38,.62),h-.03),q.uniform(.5,.95),ag[q.randint(len(ag))],q)
    # koy bicimi: siralar yay cizer; uzaklastikca renkler gok mavisine karisir
    ck=[]
    for V,F,N,C,G in p:
        V=V.copy(); C=C.copy(); o=(V.min(0)+V.max(0))/2 if len(V)<4000 and np.ptp(V[:,0])<3 else None; k=np.clip(V[:,1]/3,0,1) if o is None else np.clip(o[1]/3,0,1); x=V[:,0] if o is None else o[0]; Y=V[:,1] if o is None else o[1]
        V[:,1]+=k*(.022*x*x+.34*np.sin(x*.55+Y*.13+m)); V[:,2]+=k*.16*np.sin(x*.8+Y*.35); t=np.clip((V[:,1:2]-2)/26,0,.52); C[:,:3]=C[:,:3]*(1-t)+R('CFE6F5')*t; ck.append((V,F,N,C,G))
    return ck
