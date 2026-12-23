# 6. mahalle: Uskudar (Salacak kiyisi). Yapilar: kiyi minderleri, dondurmaci, ahsap konak, balikci kayigi, seyir durbunu. Tepede rasathane. sahil.py bunu iceri alir.
import numpy as np
def kur(S):
    K,cub,top_,tasi,saksi,tente,semsiye,ev,P,R,rot,tup,rs,_dort,_kirma=S.K,S.cub,S.top_,S.tasi,S.saksi,S.cizgili_tente,S.semsiye,S.ev,S.P,S.R,S.rot,S.tup,S.rs,S._dort,S._kirma
    def minderler():   # kiyi basamaklari: renkli minderler, cay tepsileri, isik dizisi
        p=[K((0,.42,.17),(2.0,.56,.34),'E3D6C0',.03,.05),K((0,-.10,.085),(2.0,.52,.17),'EFE4D0',.03,.05)]; q=rs(2)
        for i,(x,c) in enumerate(((-.74,'E8483F'),(-.25,'FFC933'),(.25,'2FA39A'),(.74,'8B52E8'))): p+=[K((x,.36,.40),(.40,.38,.11),c,.05,.1,2),K((x,.62,.56),(.40,.13,.30),c,.055,.1,2,rot('x',-14)),K((x,.36,.462),(.26,.05,.012),'FFFFFF',.005)]
        for x,c in ((-.50,'2F80C4'),(.52,'FF7DB4')): p.append(K((x,-.12,.22),(.46,.36,.10),c,.048,.1,2)); p.append(K((x,-.12,.276),(.30,.05,.012),'FFFFFF',.005))
        def tepsi(x,y,z):
            t=[P.donel([(.05,0),(.24,.02),(.26,.05),(.24,.045),(.001,.035)],(x,y,z),20,'D9A05A',0,.55)]
            for a in (40,160,280):
                X,Y=x+.13*np.cos(np.radians(a)),y+.13*np.sin(np.radians(a)); t+=[P.donel([(.06,0),(.068,.012),(.001,.014)],(X,Y,z+.04),12,'FFFFFF',0,.4),P.donel([(.028,.012,'B8441F',0),(.036,.03,'B8441F',0),(.024,.06,'B8441F',0),(.034,.095,'B8441F',0),(.036,.125,'F2FBFF',0),(.001,.125,'B8441F',0)],(X,Y,z+.04),12,parlak=.8)]
            return t+[K((x,y,z+.055),(.05,.05,.04),'FFFFFF',.006)]
        p+=tepsi(0,-.12,.17)+tepsi(0,.36,.345)
        # caydanlik
        p+=[P.donel([(.10,0),(.15,.07),(.13,.16),(.08,.19),(.001,.19)],(.0,-.56,0),16,'DDE3EE',0,.7),P.donel([(.07,.19),(.105,.25),(.09,.32),(.05,.345),(.001,.345)],(.0,-.56,0),16,'DDE3EE',0,.7),top_((0,-.56,.36),.022,'33405C',8,6),cub((.13,-.56,.11),(.23,-.56,.17),.016,'DDE3EE'),cub((.09,-.56,.27),(.17,-.56,.32),.013,'DDE3EE'),tup([(-.13,-.56,.08),(-.21,-.56,.10),(-.21,-.56,.16),(-.12,-.56,.17)],.014,'33405C',.2)]
        for s in (-1,1): p+=[cub((s*.96,.70,0),(s*.96,.70,1.55),.032,'8A5A3B'),top_((s*.96,.70,1.58),.05,'FFD23F')]
        H=[np.array([-.96+1.92*t,.70,1.50-.30*4*t*(1-t)]) for t in np.linspace(0,1,15)]; p.append(tup([tuple(h) for h in H],.010,'33405C',.1)); p+=[top_(tuple(H[i]-np.array([0,0,.055])),.048,['FFE88A','FFB3A0','BFF0C8','FFE88A'][i%4],10,7,.9) for i in range(1,14,2)]
        return p
    def dondurmaci():
        p=[K((0,0,.52),(1.24,.62,.56),'FFF6E0',.05,.2,2),K((0,-.005,.27),(1.26,.63,.07),'FF7DB4',.02),K((0,-.005,.79),(1.32,.70,.05),'FF7DB4',.02,.3)]
        for i in range(5): p.append(K((-.44+i*.22,-.318,.53),(.10,.02,.42),['FFB9D6','BFF0E2'][i%2],.008))
        for s in (-1,1):
            for x in (-.36,.36): p.append(P.simit((x,s*.34,.17),.145,.028,18,7,'33405C',0,.2,rot('x',90))); p.append(cub((x,s*.30,.17),(x,s*.38,.17),.035,'FFD23F')); p+=[cub((x+.13*np.cos(b),s*.34,.17+.13*np.sin(b)),(x-.13*np.cos(b),s*.34,.17-.13*np.sin(b)),.010,'FFFFFF',5) for b in np.arange(0,3.1,.785)]
        for i,c in enumerate(('FF9EC4','FFF0C0','8A5A3B','A8E0C0')): x=-.42+i*.28; p+=[P.donel([(.105,.80),(.11,.86),(.095,.86),(.001,.84)],(x,.08,0),16,'DDE3EE',0,.7),top_((x,.08,.86),(.09,.09,.06),c,12,8,.3)]
        for sx in (-.58,.58):
            for sy in (-.26,.26): p.append(cub((sx,sy,.80),(sx,sy,1.42),.02,'FFFFFF'))
        p+=tente((0,-.17,1.50),1.40,.42,'FF7DB4','FFFFFF',9,.14)+tasi(tente((0,-.17,1.50),1.40,.42,'FF7DB4','FFFFFF',9,.14),(0,0,0),1,180)+[K((0,0,1.565),(1.40,.05,.04),'FFFFFF',.012)]
        # tepede dev kulah
        n=22; kr=[(.001,1.56,'E0A05A',0),(.05,1.60,'E0A05A',0),(.17,1.94,'E0A05A',0),(.19,1.95,'C98237',0),(.19,1.99,'C98237',0),(.001,1.99,'C98237',0)]; p.append(P.donel(kr,(0,0,0),n,parlak=.15))
        p+=[top_((-.085,-.02,2.06),.135,'FF9EC4',14,9,.35),top_((.09,-.02,2.07),.135,'FFF0C0',14,9,.35),top_((0,-.03,2.21),.135,'A8E0C0',14,9,.35),top_((.02,-.05,2.36),.045,'E8483F',10,7,.6)]
        p+=[P.donel([(.05,0),(.06,.10),(.05,.10),(.001,.02)],(.50,-.20,.815),10,'FFFFFF',0,.3)]+[cub((.50+dx,-.20,.84),(.50+dx*2.2,-.20+dx,1.02),.022,'E0A05A',7) for dx in (-.02,.015,.03)]
        return p+saksi((-.92,-.42,0),.12,.2,'F4EBDD','FF7DB4',4)
    def konak():       # asi boyali ahsap konak: cikmali, genis sacakli
        A,B,C='B4493B','FFF6E6','9C5A48'; p=[K((0,.05,.10),(1.72,1.12,.20),'D9CDB8',.025),K((0,.08,.62),(1.46,.94,.86),A,.02),K((0,-.02,1.42),(1.66,1.14,.80),A,.02),K((0,-.02,1.00),(1.74,1.22,.05),B,.012),K((0,-.02,1.83),(1.74,1.22,.05),B,.012)]
        p+=[K((0,-.02,1.875),(2.02,1.48,.045),B,.012),_yer(_kirma(1.03,.76,1.90,2.30,C),(0,-.02,0))]
        for z in (.38,.56,.74): p.append(_dort(0,-.392,z,.72,.006,'9A3B30'))
        for z in (1.20,1.40,1.60): p.append(_dort(0,-.592,z,.82,.006,'9A3B30'))
        for x in (-.62,-.31,0,.31,.62):
            p+=[_dort(x,-.594,1.42,.105,.235,B),_dort(x,-.598,1.42,.075,.205,'FFE7A8' if x in (-.31,.62) else '8FC1E3',.6),_dort(x,-.601,1.42,.006,.205,B),_dort(x,-.601,1.48,.075,.006,B)]
        for x in (-.52,.52):
            p+=[_dort(x,-.394,.64,.13,.20,B),_dort(x,-.398,.64,.095,.165,'8FC1E3',.6),_dort(x,-.401,.64,.006,.165,B)]+[K((x+s*.165,-.402,.64),(.07,.02,.34),'4E8F8A',.006) for s in (-1,1)]
        p+=[_dort(0,-.394,.52,.17,.31,B),K((0,-.40,.50),(.27,.03,.56),'6E4630',.01,.2),top_((.09,-.425,.50),.016,'FFD23F',6,4),K((0,-.56,.06),(.52,.24,.12),'EFE4D0',.015),K((0,-.70,.03),(.62,.20,.06),'EFE4D0',.015)]
        for s in (-1,1): p+=[K((s*.72,-.46,.93),(.06,.18,.10),B,.01,.1,1,rot('x',38))]+saksi((s*.40,-.60,0),.10,.16,'E2895C',['FF7DB4','FFC933'][s>0],s+3)
        p+=[K((.55,.22,2.22),(.15,.15,.42),'E3D6C0',.012),K((.55,.22,2.44),(.20,.20,.05),'B8604A',.01)]; return p
    def kayik():       # kizakta balikci kayigi, ag ve samandiralar
        def cev(o): t=np.linspace(0,2*np.pi,30,endpoint=False); x=np.cos(t); y=np.sin(t); g=np.where(x>0,1-.62*np.clip(x,0,1)**2.2,1-.18*x*x); return np.column_stack([1.02*x*(.72+.28*o),.42*y*g*o])
        z=.30; kat=[(.42,z),(.70,z+.10),(.88,z+.22),(.95,z+.30),(1.0,z+.40),(1.03,z+.47),(.95,z+.47),(.92,z+.38)]; r=[('C9453B',0),('C9453B',0),('FFFFFF',0),('2F80C4',0),('2F80C4',0),('F4EBDD',0),('B98350',0)]
        p=[P.cati(cev,kat,r,None,parlak=.25,sert=24)]; V=cev(.93); n=len(V); ust=np.column_stack([V,np.full(n,z+.37)]); p.append((np.vstack([ust,[[0,0,z+.37]]]),np.array([(j,(j+1)%n,n) for j in range(n)]),np.tile((0,0,1.0),(n+1,1)),np.tile(np.append(R('D9A56A'),0),(n+1,1)),np.full(n+1,.08)))
        p+=[K((x,0,z+.43),(.12,.70,.04),'B98350',.012) for x in (-.62,)]+[K((-.10,0,z+.62),(.50,.44,.44),'FFFFFF',.035,.2,2),K((-.10,0,z+.86),(.62,.56,.05),'E8483F',.02,.3),K((-.10,-.222,z+.68),(.30,.02,.18),'6FA8D6',.01,.8),K((.152,0,z+.68),(.02,.28,.18),'6FA8D6',.01,.8)]
        p+=[cub((-.10,0,z+.86),(-.10,0,z+1.50),.018,'8A5A3B'),_dort(.03,0,z+1.40,.13,.075,'E8483F'),cub((-.10,0,z+1.44),(.86,0,z+.50),.006,'F4EBDD',5)]
        q=rs(9); p+=[top_((.50+q.uniform(-.16,.16),q.uniform(-.12,.12),z+.42+q.uniform(0,.08)),(.12,.11,.07),['7FB08A','6FA07C','8FC09A'][i%3],9,6,.05) for i in range(7)]+[top_((.50+dx,dy,z+.52),.045,'FF8A1F',9,6,.4) for dx,dy in ((-.12,.05),(.08,-.08),(.14,.08))]
        for x in (-.52,.46): p+=[cub((x,-.44,0),(x,.10,z+.16),.035,'8A5A3B'),cub((x,.44,0),(x,-.10,z+.16),.035,'8A5A3B'),K((x,0,z-.02),(.10,.66,.07),'A9744A',.012)]
        p+=[P.simit((-.86,-.62,.05),.13,.036,18,8,'FFFFFF',0,.4,None,lambda a:'E8483F' if int((a+.39)/(np.pi/4))%2==0 else 'FFFFFF'),top_((.80,-.60,.12),.12,'FF8A1F',14,9,.45),cub((.80,-.60,.22),(.80,-.60,.27),.02,'33405C'),top_((.60,-.72,.08),.08,'FFFFFF',12,8,.45),K((-.40,-.62,.10),(.36,.26,.20),'D9A56A',.015),top_((-.46,-.62,.22),(.10,.05,.035),'8FB8D8',9,6,.6),top_((-.34,-.60,.22),(.10,.05,.035),'A9C8E0',9,6,.6)]
        return p
    def durbun():      # seyir terasi: korkuluk, durbun, bank, yon levhasi
        p=[P.donel([(1.0,0),(1.0,.12),(.96,.15),(.001,.15)],(0,0,0),30,'EFE4D0',0,.05),P.donel([(.90,.15),(.90,.158),(.001,.158)],(0,0,0),30,'C98F5A',0,.05)]
        for i in range(-4,5): p.append(_yan((-.0,i*.2,.160),(.88*np.sqrt(max(.02,1-(i*.2/.9)**2)),.006),'A9744A'))
        A=np.radians(np.arange(12,169,19.5)); p+=[cub((.90*np.cos(a),.90*np.sin(a),.15),(.90*np.cos(a),.90*np.sin(a),.66),.026,'2B4B6F') for a in A]+[top_((.90*np.cos(a),.90*np.sin(a),.69),.038,'FFD23F',8,6,.5) for a in A]
        for z in (.36,.58): p.append(tup([(.90*np.cos(a),.90*np.sin(a),z) for a in np.linspace(A[0],A[-1],22)],.016,'2B4B6F',.2))
        p+=[P.donel([(.24,.158),(.22,.20),(.07,.23),(.055,.70),(.09,.76),(.001,.76)],(-.12,-.02,0),16,'2B4B6F',0,.4)]; M=rot('x',-14)
        for s in (-1,1): p.append(P.donel([(.095,-.30,'33405C',0),(.095,-.26,'33405C',0),(.085,-.26,'E8483F',0),(.12,.20,'E8483F',0),(.135,.21,'FFD23F',0),(.135,.27,'FFD23F',0),(.11,.27,'9CD3F0',0),(.001,.262,'9CD3F0',0)],(-.12+s*.125,-.02,.92),16,parlak=.45,don=M@rot('x',-90)))
        p+=[K((-.12,-.02,.92),(.12,.22,.10),'2B4B6F',.02,.4),K((-.12,-.10,.80),(.22,.14,.16),'2B4B6F',.02,.4),K((-.12,-.175,.80),(.08,.02,.012),'FFD23F',.003,.5)]
        # yon levhasi + bank
        p+=[cub((.62,.10,.15),(.62,.10,1.62),.030,'8A5A3B')]+[_ok((.62,.07,z),w,c,s) for z,w,c,s in ((1.48,.46,'E8483F',1),(1.28,.42,'2FA39A',-1),(1.08,.38,'FFC933',1))]
        for i in range(3): p.append(K((.34,-.62+i*.085,.36),(.72,.07,.035),'E0A05A',.012))
        for x in (.06,.62): p+=[cub((x,-.60,.15),(x,-.60,.35),.022,'2B4B6F'),cub((x,-.46,.15),(x,-.46,.35),.022,'2B4B6F')]
        return p+tasi(saksi((-.70,-.44,0),.12,.2,'E2895C','FF7DB4',5),(0,0,.15))
    def _yer(M,d): V,F,N,C,G=M; return (V+np.array(d),F,N,C,G)
    def _yan(c,b,ren): x,y,z=c; a,h=b; return (np.array([(x-a,y-h,z),(x+a,y-h,z),(x+a,y+h,z),(x-a,y+h,z)],float),np.array([(0,1,2),(0,2,3)]),np.tile((0,0,1.0),(4,1)),np.tile(np.append(R(ren),0),(4,1)),np.full(4,.03))
    def _ok(c,w,ren,s):  # ok bicimli levha (one bakar)
        x,y,z=c; h=.075; P_=[(-.10,-h),(w-.10,-h),(w+.02,0),(w-.10,h),(-.10,h)]; V=[(x+s*a,y-.02,z+b) for a,b in P_]+[(x+s*a,y+.02,z+b) for a,b in P_]; n=5; F=[(0,1,2),(0,2,3),(0,3,4)]; F=[f if s>0 else f[::-1] for f in F]; A=np.array(V[:5]); N=np.tile((0,-1.0,0),(5,1)); L=[(A,np.array(F),N)]
        for i in range(5):
            j=(i+1)%5; q=np.array([V[i],V[j],V[j+5],V[i+5]]); nn=np.cross(q[1]-q[0],q[3]-q[0]); nn/=np.linalg.norm(nn); m=np.array(V).mean(0); f=[(0,1,2),(0,2,3)]
            if nn@(q.mean(0)-m)<0: nn=-nn; f=[(0,2,1),(0,3,2)]
            L.append((q,np.array(f),np.tile(nn,(4,1))))
        VV=[];FF=[];NN=[];o=0
        for a,f,nn in L: VV.append(a);FF.append(f+o);NN.append(nn);o+=len(a)
        VV=np.concatenate(VV); return (VV,np.concatenate(FF),np.concatenate(NN),np.tile(np.append(R(ren),0),(len(VV),1)),np.full(len(VV),.2))
    def rasathane():   # tepedeki beyaz gozlemevi
        B,D='FFFFFF','7FA6C4'; kub=lambda c,r,z,k: P.donel([(r,z,B,0),(r,z+k,B,0),(r*1.06,z+k,'E3D6C0',0),(r*1.06,z+k+.05,'E3D6C0',0)]+[(r*np.cos(a),z+k+.05+r*np.sin(a),D,0) for a in np.radians((0,18,36,54,70,82))]+[(.001,z+k+.05+r,D,0)],c,20,parlak=.35)
        p=[K((0,0,.10),(2.5,1.2,.20),'E3D6C0',.02),K((0,.05,.50),(2.10,.86,.70),B,.02),K((0,.05,.87),(2.20,.96,.06),'E3D6C0',.012),kub((0,-.02,0),.52,.20,1.05),kub((-.92,0,0),.27,.20,.62),kub((.92,0,0),.27,.20,.62)]
        for t in np.radians((22,36,50,64,78)): c=(.0,-.02-.535*np.cos(t),1.30+.535*np.sin(t)); p.append(K(c,(.17,.03,.145),'33405C',.004,.3,1,rot('x',-np.degrees(t))))   # kubbe araligi
        p+=[cub((0,-.34,1.62),(0,-.78,1.98),.060,'F4EBDD',10,.4),cub((0,-.76,1.965),(0,-.82,2.015),.072,'E8483F',10,.4)]
        for x in (-.42,.42): p+=[_dort(x,-.385,.52,.07,.17,'E3D6C0'),_dort(x,-.389,.52,.048,.145,'6E93B8',.6)]
        p+=[_dort(0,-.545,.46,.12,.25,'E3D6C0'),_dort(0,-.549,.44,.085,.22,'5B7FB5',.2)]+[_dort(0,-.545,.98,.06,.12,'FFE2A0',.6)]; return p
    return [minderler,dondurmaci,konak,kayik,durbun],rasathane
