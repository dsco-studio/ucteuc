# Ahsap torna insanlar (peg bebek), guvercin, sepetler, cuvallar, fener. z yukari; yuz -y yonune bakar (kameraya)
import os, sys
sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
import kit; from kit import *
CIK=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','UcteUc/Assets/UcteUc/Resources/Model'); TEN='F7CFA5'; r0=np.random.RandomState(4)
# oyun ayrinti duzeyi: sokaktaki insan ekranda ~130 piksel; yuvarlaklar seyrek orulur
K_=.62
def donel_(prof,c=(0,0,0),n=24,**k): return kit.donel_(prof,c,max(8,int(round(n*K_))),**k)
def kure_(c,r,nu=18,nv=11,**k): return kit.kure_(c,r,max(6,int(round(nu*K_))),max(5,int(round(nv*K_))),**k)
def simit_(c,R0,r,n=24,m=10,**k): return kit.simit_(c,R0,r,max(8,int(round(n*K_))),max(5,int(round(m*K_))),**k)
def tup_(p,r,m=9,**k):
    p=np.asarray(p,float); a=2 if len(p)>8 else 1
    if a>1: r=r if np.isscalar(r) else np.asarray(r)[::a]; p=np.vstack([p[::a],p[-1:]]) if (len(p)-1)%a else p[::a]; r=r if np.isscalar(r) else (np.append(r,r[-1]) if len(r)<len(p) else r)
    return kit.tup_(p,r,max(5,int(round(m*K_))),**k)
def govde(f,a,b,adim,hedef=None,**k): return kit.govde(f,a,b,adim,hedef=int(hedef*.45) if hedef else None,**k)
def goz(z,ten=TEN,dx=.115,R=.36,yas=False,kiz=False):
    L=[]
    for s in (1,-1):
        a=np.radians(s*19); e=np.radians(4); c=np.array([np.sin(a)*np.cos(e),-np.cos(a)*np.cos(e),np.sin(e)])*R*1.0; L.append(kure_((c[0],c[1],z+c[2]),(.046,.030,.060),10,7,renk='2B1A14',mal=5,par=.85)); L.append(kure_((c[0]-.014,c[1]-.026,z+c[2]+.022),.013,6,5,renk='FFFFFF',mal=5,par=.8))
        a=np.radians(s*36); e=np.radians(-13); c=np.array([np.sin(a)*np.cos(e),-np.cos(a)*np.cos(e),np.sin(e)])*R*.985; L.append(tasi(P(*[x for x in kure_((0,0,0),(.062,.016,.044),10,5)[:3]],renk='F2A07F',mal=9,par=.1),(c[0],c[1],z+c[2]),rot('z',np.degrees(np.radians(s*36)))))
    L.append(kure_((0,-R*1.02,z-.03),(.042,.045,.036),9,6,renk='F0B788',mal=9,par=.3)); return L
def govde_(ren,ren2,eteK=False,z0=0,R=.40,al=1.0):
    # torna govde: taban halkasi, bel serit, omuz
    b=R*(1.10 if eteK else 1.0); return [donel_([(0,z0),(b*.92,z0+.0),(b,z0+.06),(b*.99,z0+.12,ren2),(b*.96,z0+.17,ren),(b*.88,z0+.42,ren),(b*.80,z0+.47,ren2),(b*.79,z0+.53,ren),(b*.72,z0+.70,ren),(b*.52,z0+.84,ren),(.14,z0+.92,TEN),(.13,z0+.98)],n=26,sert=30,renk=ren2,mal=5,par=.45)]
def kol(ren,s,el=(.0,-.30,.52),om=(.33,-.02,.70)):
    K=egri([(s*om[0],om[1],om[2]),(s*(om[0]+.10),om[1]-.10,(om[2]+el[2])/2-.02),(s*(om[0]+el[0]-.05),el[1],el[2])],9); return [tup_(K,np.linspace(.095,.080,9),9,renk=ren,mal=5,par=.4),kure_(tuple(K[-1]),.082,10,7,renk=TEN,mal=9,par=.3)]
def bas(z=1.22,R=.36,ten=TEN): return [kure_((0,0,z),R,26,17,renk=ten,mal=9,par=.32)]
def sac(z,R,ren,on=.02,alt=-.1):   # arkadan saran yari kure
    f=lambda p: np.maximum(elips(p,(0,0.012,z),(R*1.055,R*1.055,R*1.055)),np.maximum(-(p[...,1]-(-.10+on*1.0)+ (p[...,2]-z)*(-.75)),alt+z-p[...,2])); return [govde(f,(-.5,-.5,z-.5),(.5,.5,z+.5),.028,renk=ren,mal=5,par=.35,hedef=1400)]
def biyik(z,ren,g=.17,k=.052):
    L=[]
    for s in (1,-1): L.append(tup_(egri([(0,-.392,z),(s*g*.55,-.385,z-.012),(s*g,-.335,z-.055)],8),np.linspace(k,k*.25,8),8,renk=ren,mal=9,par=.2))
    return L
def gulus(z): return [tup_(egri([(-.07,-.352,z),(0,-.366,z-.03),(.07,-.352,z)],8),.012,6,renk='8A3A2A',mal=5,par=.3)]
def yaz_(ad,L): return yaz(ad,L,CIK,0,.8)
# 1 simitci: basinda simit tepsisi
def simitci():
    L=govde_('D8402F','FFF1D8')+bas()+goz(1.20)+biyik(1.09,'3A2417')+sac(1.22,.36,'3A2417')+kol('FFF1D8',1,(.05,-.10,1.42),(.32,0,.70))+kol('FFF1D8',-1)
    L+=[donel_([(0,1.52),(.24,1.52),(.26,1.56),(.23,1.63),(0,1.63)],n=20,renk='FFFDF4',mal=5,par=.3),donel_([(0,1.64),(.66,1.64),(.70,1.68),(.70,1.74),(.65,1.74),(.64,1.69),(0,1.69)],n=32,renk='B9763C',mal=2,par=.4)]
    for i,(x,y,z) in enumerate([(-.33,-.22,1.75),(.05,-.40,1.75),(.38,-.12,1.75),(.22,.30,1.75),(-.22,.27,1.75),(-.10,-.06,1.86),(.18,.02,1.90)]): L.append(simit_((x,y,z),.155,.062,20,9,don=rot('x',r0.uniform(-12,12)),renk='C9792E',mal=14,par=.3)); 
    for i in range(28):
        x,y,z=[(-.33,-.22,1.75),(.05,-.40,1.75),(.38,-.12,1.75),(.22,.30,1.75),(-.22,.27,1.75),(-.10,-.06,1.86),(.18,.02,1.90)][i%7]; a=r0.uniform(0,6.28); L.append(kure_((x+np.cos(a)*(.155+r0.uniform(-.03,.03)),y+np.sin(a)*.155,z+.055),(.018,.018,.010),5,4,renk='FFF0C9',mal=5,par=.2))
    return yaz_('k_simitci',L)
# 2 hanim: basortusu, sepet
def hanim(ad='k_hanim',ortu_='8E4EC6',man='2FA7A0',des='FFD25C'):
    z=1.22;R=.36
    def boya(V,N): return None
    f=lambda p: cik(elips(p,(0,.02,z),(R*1.10,R*1.12,R*1.12)),elips(p,(0,-.42,z-.03),(.245,.30,.265)),.03)
    g=lambda p: bir(f(p),elips(p,(0,-.03,.90),(.30,.28,.14)),.08)
    L=govde_(man,des,True)+bas()+goz(1.20)+gulus(1.09)+[govde(g,(-.5,-.55,.70),(.5,.5,1.75),.026,renk=ortu_,mal=5,par=.35,hedef=2600)]+kol(man,1,(.10,-.26,.50))+kol(man,-1,(.02,-.30,.56))
    for a in range(0,360,40): e=np.radians(38); q=np.radians(a); L.append(kure_((np.cos(q)*np.cos(e)*R*1.10,.02+np.sin(q)*np.cos(e)*R*1.12,z+np.sin(e)*R*1.12),(.035,.035,.03),7,5,renk=des,mal=5,par=.4))
    c=(.47,-.30,.36); L+=[donel_([(0,-.13),(.15,-.13),(.21,.04),(.215,.07),(.18,.07),(0,.02)],c,18,renk='C98B44',mal=2,par=.2),tup_(egri([(c[0]-.19,c[1],c[2]+.06),(c[0],c[1],c[2]+.30),(c[0]+.19,c[1],c[2]+.06)],12),.022,7,renk='A8652F',mal=2,par=.3)]
    for x,y,q in ((-.07,-.05,'F58A1F'),(.07,-.04,'E5382E'),(0,.07,'F58A1F'),(.02,-.12,'F9B233')): L.append(kure_((c[0]+x,c[1]+y,c[2]+.10),.075,10,7,renk=q,mal=5,par=.55))
    return yaz_(ad,L)
# 3 dede: kasket, beyaz biyik, baston
def dede():
    L=govde_('6B7A48','E9D8B0')+bas()+goz(1.20)+biyik(1.10,'F4F1EA',.20,.062)+sac(1.22,.36,'EDEAE2',.02,-.12)+kol('6B7A48',1,(.10,-.34,.50))+kol('6B7A48',-1)
    L+=[donel_([(0,1.46),(.37,1.46),(.41,1.51),(.36,1.60),(.18,1.65),(0,1.66)],(0,.02,-.02),24,renk='7D5B3C',mal=4,par=.15),kure_((0,-.33,1.47),(.27,.20,.035),18,8,renk='6A4A30',mal=4,par=.2),kure_((0,.02,1.65),.04,8,6,renk='6A4A30',mal=4)]
    L+=[tup_([(.42,-.36,.0),(.42,-.36,.55)],.028,8,renk='5A3218',mal=13,par=.5),tup_(egri([(.42,-.36,.55),(.42,-.38,.64),(.42,-.28,.66),(.42,-.25,.60)],10),.030,8,renk='5A3218',mal=13,par=.5)]
    return yaz_('k_dede',L)
# 4 cocuk: balon
def cocuk():
    L=[]; q=govde_('F6B73C','2E6FD0',R=.36)+bas(1.20,.37)+goz(1.18,R=.37)+gulus(1.07)+sac(1.20,.37,'6B3B1C',.05)+[donel_([(0,1.42),(.37,1.42),(.43,1.48),(.38,1.60),(.18,1.67),(0,1.68)],(0,.02,-.02),24,renk='3F7D4A',mal=4,par=.12),kure_((0,-.33,1.44),(.27,.20,.035),16,7,renk='2F6238',mal=4,par=.15),kure_((0,.02,1.67),.04,8,6,renk='2F6238',mal=4)]+kol('F6B73C',1,(.04,-.12,1.02),(.30,0,.68))+kol('F6B73C',-1)
    L+=[tasi(x,o=(.80,.80,.80)) for x in q]
    L+=[tup_(egri([(.27,-.10,.83),(.33,-.05,1.35),(.30,.05,1.95)],16),.009,5,renk='FFFFFF',mal=5),kure_((.30,.06,2.28),(.30,.30,.35),22,15,renk='F0453A',mal=5,par=.80),kure_((.30,.06,1.93),(.04,.04,.03),8,5,renk='C8322A',mal=5,par=.5)]
    return yaz_('k_cocuk',L)
# 5 turist: hasir sapka, fotograf makinesi
def turist():
    L=govde_('3FA9E0','F3E4C2')+bas(ten='F9D9BC')+goz(1.20)+gulus(1.09)+sac(1.22,.36,'D9962E',.03)+kol('3FA9E0',1,(-.10,-.36,.62))+kol('3FA9E0',-1,(-.10,-.36,.62))
    L+=[donel_([(0,1.45),(.60,1.43),(.62,1.46),(.34,1.50),(.32,1.52,'D8402F'),(.31,1.60,'F2D48A'),(.27,1.72,'F2D48A'),(0,1.74)],(0,.03,0),28,don=rot('x',7),renk='F2D48A',mal=2,par=.12)]
    L+=[kutu_((0,-.44,.66),(.26,.12,.18),.03,renk='2D2F36',mal=5,par=.5),donel_([(.07,0),(.075,.07),(.06,.08),(.05,.05,'7FB6E8'),(0,.05)],(0,-.50,.66),16,don=rot('x',90),renk='B9C0C8',mal=6,par=.6)]
    return yaz_('k_turist',L)
# 6 hamal: sirtinda kilim balyasi
def hamal():
    L=govde_('B5562B','F3E4C2')+bas()+goz(1.20)+biyik(1.09,'20140E')+sac(1.22,.36,'20140E')+[donel_([(0,1.45),(.33,1.45),(.35,1.50),(.30,1.62),(0,1.64)],n=22,renk='1F9A8E',mal=4,par=.2)]+kol('F3E4C2',1,(.0,-.24,.86),(.33,0,.70))+kol('F3E4C2',-1,(.0,-.24,.86),(.33,0,.70))
    for i,(ren,z) in enumerate((('C8322A',.62),('2E5FB8',.98),('E8A33A',1.34))):
        L.append(tasi(donel_([(0,-.60),(.18,-.60),(.18,-.46),(.18,-.40,'FFF1D8'),(.18,.40),(.18,.46,ren),(.18,.60),(0,.60)],n=18,renk=ren,mal=4,par=.1),(0,.46,z),rot('y',90)))
    return yaz_('k_hamal',L)
# 7 firinci: beyaz baslik, unlu onluk, koltukta ekmek
def firinci():
    L=govde_('B3262E','FFF6E6')+bas()+goz(1.20)+biyik(1.09,'2C1B12',.20,.066)+sac(1.22,.36,'2C1B12',.0,-.08)+kol('FFF6E6',1,(.02,-.26,.56))+kol('FFF6E6',-1,(.06,-.20,.60))
    L+=[donel_([(0,1.44),(.34,1.44),(.355,1.48,'C8323A'),(.35,1.54,'FFFFFF'),(.40,1.62,'FFFFFF'),(.41,1.72,'FFFFFF'),(.33,1.82,'FFFFFF'),(0,1.86)],(0,.02,0),n=24,renk='FFFFFF',mal=4,par=.15)]
    L+=[tasi(kure_((0,0,0),(.27,.06,.33),14,9,renk='FFFDF6',mal=4,par=.1),(0,-.335,.42),rot('x',9))]
    for i,(y,z) in enumerate(((-.10,.66),(.04,.72))): L.append(tasi(kure_((0,0,0),(.085,.30,.075),12,8,renk='D99A4E' if i else 'C9822F',mal=14,par=.2),(-.47,y,z),rot('x',20)))
    return yaz_('k_firinci',L)
# 8 kaptan: lacivert kep ve kaban, beyaz sakal
def kaptan():
    L=govde_('24325C','F4F1EA')+bas()+goz(1.20)+biyik(1.10,'F4F1EA',.19,.060)+sac(1.22,.36,'EDEAE2',.02,-.12)+kol('24325C',1)+kol('24325C',-1)
    f=lambda p: np.maximum(elips(p,(0,-.10,1.06),(.33,.30,.25)),p[...,2]-1.13-.35*np.abs(p[...,0])); L.append(govde(f,(-.45,-.5,.75),(.45,.25,1.4),.026,renk='F6F3EC',mal=9,par=.15,hedef=900))
    L+=[donel_([(0,1.45),(.345,1.45),(.35,1.52),(.36,1.54,'E8B44C'),(.36,1.57,'24325C'),(.44,1.68,'24325C'),(.36,1.74,'24325C'),(0,1.76)],(0,.02,0),26,renk='1C2748',mal=5,par=.35),kure_((0,-.32,1.46),(.25,.17,.030),16,7,renk='12182E',mal=5,par=.7),kure_((0,-.38,1.60),(.05,.02,.05),8,6,renk='F2C14E',mal=6,par=.7)]
    for z in (.42,.58): L+= [kure_((s*.12,-.345 if z<.5 else -.315,z),(.028,.02,.028),7,5,renk='F2C14E',mal=6,par=.7) for s in (1,-1)]
    return yaz_('k_kaptan',L)
# 9 muzisyen: sari atki, sirtinda saz
def muzisyen():
    L=govde_('7A4B8C','F3E4C2')+bas(ten='EDBE90')+goz(1.20)+gulus(1.09)+sac(1.22,.37,'3A2417',.05)+kol('F3E4C2',1)+kol('F3E4C2',-1)
    for a in range(0,360,36): q=np.radians(a); L.append(kure_((.27*np.cos(q),.05+.27*np.sin(q),1.46),(.13,.13,.12),9,6,renk='3A2417' if a%72 else '4B2F1E',mal=5,par=.3))
    L+=[kure_((0,.05,1.55),(.18,.18,.12),10,7,renk='43291A',mal=5,par=.3),simit_((0,0,.92),.21,.085,18,8,renk='E9A93A',mal=4,par=.1),tasi(P(*kit.kutu3((.13,.05,.36),.03,1),renk='F2B94C',mal=4,par=.1),(.10,-.33,.70),rot('y',-8))]
    L+=[tasi(kure_((0,0,0),(.23,.13,.30),16,10,renk='A8562A',mal=2,par=.55),(-.12,.42,.62),rot('y',-22)),tup_([(-.02,.44,.86),(.34,.44,1.66)],.035,7,renk='5A3218',mal=13,par=.5),tasi(kure_((0,0,0),(.05,.05,.02),8,5,renk='2B170E',mal=5,par=.3),(-.12,.29,.66),rot('x',90))]
    return yaz_('k_muzisyen',L)
def guvercin(ad='guvercin',kan=None):
    f=lambda p: bir(bir(elips(p,(0,.04,.20),(.13,.22,.125)),elips(p,(0,-.17,.35),(.078,.085,.082)),.09),elips(p,(0,.30,.20),(.085,.16,.030)),.06)
    def b(V,N):
        C=np.tile(R('9FB0C4'),(len(V),1)); k=yum(V[:,2]+(-V[:,1])*.9,.32,.44)[:,None]; C=C*(1-k)+R('4F6B8C')*k; q=np.exp(-((V[:,2]-.27)/.045)**2)*(V[:,1]<-.05); C=C*(1-q[:,None]*.8)+R('3FA58A')*q[:,None]*.8; q=np.exp(-((V[:,1]-.40)/.03)**2)[:,None]; C=C*(1-q*.8)+R('38445A')*q*.8; return C
    L=[govde(f,(-.25,-.35,0),(.25,.55,.5),.018,boya=b,mal=9,par=.3,hedef=2200)]
    for s in (1,-1):
        if kan is not None:   # acik kanat: iki parca, kan = kalkis acisi
            q1=np.radians(kan); o=(s*.09,.06,.27); u=(s*(.09+.30*np.cos(q1)),.10,.27+.30*np.sin(q1)); q2=np.radians(kan*.35-8); w=(s*(abs(u[0])+.26*np.cos(q2)),.20,u[2]+.26*np.sin(q2))
            for p0,p1,c0,c1,cc in ((o,u,.17,.16,'B9C6D6'),(u,w,.16,.05,'5F7086')):
                V=[(p0[0],p0[1]-c0,p0[2]),(p0[0],p0[1]+c0*1.2,p0[2]-.01),(p1[0],p1[1]-c1,p1[2]),(p1[0],p1[1]+c1*1.4,p1[2]-.01)]; V=np.array(V); n=np.cross(V[2]-V[0],V[1]-V[0]); n/=np.linalg.norm(n); n=n if n[2]>0 else -n; F=[(0,2,3),(0,3,1)] if s>0 else [(0,3,2),(0,1,3)]; L.append(P(V,F,np.tile(n,(4,1)),cc,9,.2)); L.append(P(V-n*.012,[f[::-1] for f in F],np.tile(-n,(4,1)),cc,9,.2))
        else: L.append(tasi(kure_((0,0,0),(.045,.20,.095),14,9,renk='B9C6D6',mal=9,par=.25),(s*.115,.10,.215),rot('z',s*6)))
        kan is None and L.append(tasi(kure_((0,0,0),(.047,.035,.085),10,7,renk='4A586E',mal=9,par=.25),(s*.118,.17,.215),rot('z',s*6)))
        L.append(kure_((s*.068,-.205,.365),(.014,.016,.018),8,6,renk='E8622A',mal=5,par=.7)); L.append(kure_((s*.078,-.208,.366),(.007,.009,.010),6,5,renk='1A1010',mal=5,par=.8)); L.append(tup_([(s*.05,0,.10),(s*.05,-.01,.0)],.014,6,renk='E5574A',mal=5,par=.3))
        for q in (-25,0,25): L.append(tup_([(s*.05,-.01,.012),(s*.05+.07*np.sin(np.radians(q)),-.01-.07*np.cos(np.radians(q)),.010)],.010,5,renk='E5574A',mal=5,par=.3))
    L.append(tasi(donel_([(0,0),(.024,0),(.016,.05),(0,.075)],n=9,renk='3A3F4A',mal=5,par=.4),(0,-.235,.345),rot('x',100))); return yaz_(ad,L)
def sepetler():
    # baharat cuvallari
    for ad,ren in (('cuval_k','C8321E'),('cuval_s','F2A915'),('cuval_y','6F9A2E'),('cuval_m','8A3B8F'),('cuval_t','E0701C')):
        L=[donel_([(0,0),(.36,0),(.45,.10),(.48,.30),(.45,.48),(.50,.54),(.50,.60),(.43,.62),(.40,.56),(0,.52)],n=24,renk='D8B884',mal=4,par=.05)]
        f=lambda p: np.maximum(np.linalg.norm(p[...,:2],axis=-1)*.72+(p[...,2]-1.02)*.70,.50-p[...,2]); L.append(donel_([(.42,.55),(.32,.66),(.20,.82),(.08,.96),(0,1.0)],n=24,sert=60,renk=ren,mal=1,par=.02)); yaz_(ad,L)
    # meyve sepeti
    for ad,rn in (('sepet_nar',('C2203A','D8402F','A81830')),('sepet_port',('F58A1F','F9A033','EE7A12')),('sepet_limon',('F9D342','F4C81E','FFE066'))):
        L=[donel_([(0,0),(.40,0),(.52,.26),(.56,.32),(.56,.38),(.49,.38),(0,.24)],n=26,renk='C98B44',mal=2,par=.2)]
        for k in range(7): L.append(simit_((0,0,.06+k*.038),.415+k*.018,.020,26,6,renk='B5752F' if k%2 else 'D9A15C',mal=2,par=.25))
        P0=[(0,0,.46)]+[(.27*np.cos(a),.27*np.sin(a),.38) for a in np.linspace(0,6.28,6,endpoint=False)]+[(.13*np.cos(a+.5),.13*np.sin(a+.5),.55) for a in np.linspace(0,6.28,3,endpoint=False)]
        for i,c in enumerate(P0): L.append(kure_(c,.155,14,10,renk=rn[i%3],mal=5,par=.55)); L.append(kure_((c[0],c[1]-.05,c[2]+.145),(.022,.022,.02),6,5,renk='5C7A22',mal=5,par=.2))
        yaz_(ad,L)
    # bakir ibrik + testi
    yaz_('ibrik',[donel_([(0,0),(.22,0),(.25,.04),(.18,.10),(.34,.30),(.36,.44),(.26,.62),(.13,.78),(.12,.96),(.17,1.04),(.17,1.08),(.06,1.16),(.05,1.24),(0,1.26)],n=26,renk='D9793A',mal=6,par=.62),tup_(egri([(.30,0,.40),(.52,0,.62),(.60,0,.94)],12),np.linspace(.07,.035,12),9,renk='D9793A',mal=6,par=.62),tup_(egri([(-.13,0,.92),(-.42,0,.88),(-.46,0,.52),(-.30,0,.36)],16),.032,8,renk='E8B44C',mal=6,par=.65)])
    yaz_('testi',[donel_([(0,0),(.20,0),(.36,.28),(.38,.46),(.30,.68),(.15,.82),(.14,.92),(.20,.98),(.16,1.0),(.10,.92),(0,.9)],n=26,renk='D8743C',mal=1,par=.15)]+[donel_([(.372,.40),(.385,.44),(.378,.50)],n=26,renk='FFF1D8',mal=5,par=.2)])
def fener(ad,ren):
    # mozaik cam fener (ustten gorunur): cam kure + pirinc
    L=[]; z=0; n=12
    for i in range(6):
        for j in range(n):
            a0=2*np.pi*j/n; a1=a0+2*np.pi/n; t0=np.pi*(.10+.80*i/6); t1=np.pi*(.10+.80*(i+1)/6); q=ren[(i*2+j)%len(ren)]; R0=.40; pts=[(R0*np.sin(t)*np.cos(a),R0*np.sin(t)*np.sin(a),R0*1.12*np.cos(t)) for t,a in ((t0,a0),(t0,a1),(t1,a1),(t1,a0))]; c=np.mean(pts,0); V=np.array([c+(np.array(p)-c)*.88 for p in pts]); nn=c/np.linalg.norm(c); L.append(P(V*1.02,[(0,3,2),(0,2,1)],np.tile(nn,(4,1)),q,5,.85))
    L+=[kure_((0,0,0),(.39,.39,.44),18,12,renk='6B4A1E',mal=6,par=.5),donel_([(.05,.62),(.10,.55),(.20,.48),(.17,.44)],n=16,renk='E8B44C',mal=6,par=.65),donel_([(.0,-.62),(.05,-.56),(.14,-.47),(.18,-.43)],n=16,renk='E8B44C',mal=6,par=.65),tup_([(0,0,.6),(0,0,3.0)],.018,6,renk='C9973A',mal=6,par=.5)]
    return yaz(ad,L,CIK,None,.4,aoyok=True)
simitci(); hanim(); hanim('k_hanim2','E8622A','6E56CF','FFF1D8'); dede(); cocuk(); turist(); hamal(); firinci(); kaptan(); muzisyen(); guvercin(); guvercin('guvercin_a',48); guvercin('guvercin_b',-28); sepetler()
fener('fener_m',['2E9BE6','F5C542','E5383B','2FB58A','FFFFFF']); fener('fener_k',['E5383B','F58A1F','F5C542','C2185B','FFE9B0'])
