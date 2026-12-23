# Kaptan Tekir pozlari: mutlu (el sallar, gulen gozler), uzgun, isaret (asagiyi gosterir), duz
from goster import *; import kedi as K, dunya as D
from sdf import *
def govde_(p,sag,sol):   # sag/sol: on pati uc noktalari (None = yerde)
    q=ayna(p); d=elips(p,(0,0.05,0.27),(0.275,0.265,0.30)); d=bir(d,elips(q,(0.205,-0.01,0.10),(0.125,0.185,0.10)),0.06)
    for s,u in ((1,sag),(-1,sol)):
        if u is None: d=bir(d,koni(p,(s*0.105,-0.185,0.27),(s*0.115,-0.225,0.06),0.085,0.078),0.05); d=bir(d,elips(p,(s*0.118,-0.255,0.052),(0.088,0.105,0.055)),0.03)
        else: a=(s*0.17,-0.17,0.34); d=bir(d,koni(p,a,u,0.082,0.085),0.045); d=bir(d,elips(p,u,(0.105,0.10,0.105)),0.03)
    return d
def poz(tip,sapka=None):   # sapka=(olcek, yukseklik, geriye yatis derece): ikon icin alni acik birakir
    sag,sol=dict(mutlu=((0.47,-0.26,0.60),(-0.47,-0.26,0.60)),uzgun=(None,None),isaret=((0.44,-0.44,0.27),None),duz=(None,None),selam=((0.40,-0.30,0.86),None))[tip]
    def tum_(p):
        d=bir(bas(p),govde_(p,sag,sol),0.055); d=bir(d,kulak(p),0.045); d=cik(d,kulak_ic(p),0.03); d=bir(d,kuyruk(p),0.04); return np.maximum(d,-p[...,2])
    V,F=orgu(tum_,(-0.68,-0.62,-0.03),(0.68,0.5,1.22),0.013); N=egim(tum_,V); C=renk(V)
    for u in (sag,sol):
        if u is None: continue
        w=(1-yum(np.linalg.norm(V-np.array(u),axis=1),0.095,0.125))[:,None]; C[:,:3]=C[:,:3]*(1-w)+R('FFF6E9')*w; C[:,3]*=(1-w[:,0])
    P=[(V,F,N,C,np.zeros(len(V)))]; Y=yuz()
    if tip=='mutlu':   # kapali gulen gozler + acik agiz
        P+=[Y[6]]
        for s in (1,-1):
            pts=[]
            for t in np.linspace(0.12,np.pi-0.12,11): x=s*0.172+0.082*np.cos(t); z=0.672+0.070*np.sin(t); pts.append((x,yuzey_y(x,z)-0.004,z))
            P.append(tup(pts,0.0165,'2A1A35',0.4,9))
        yy=yuzey_y(0,0.555); P.append(kure((0,yy+0.012,0.553),(0.062,0.030,0.050),'8E2B40',0.3,20,12)); P.append(kure((0,yy-0.004,0.530),(0.040,0.022,0.024),'FF7D8E',0.4,16,10)); P+=Y[7:]
    elif tip=='uzgun':
        P+=Y[:7]
        for s in (1,-1): P.append(tup([(x,yuzey_y(x,z)-0.006,z) for x,z in ((s*0.10,0.868),(s*0.16,0.845),(s*0.225,0.808))],0.014,'5A3426',0.2,8))
        P.append(tup([(x,yuzey_y(x,z)-0.002,z) for x,z in [(0.055*np.cos(t),0.545+0.026*np.sin(t)) for t in np.linspace(0.15,np.pi-0.15,9)]],0.0095,'7A3A4C',0.2,8)); P.append(kure((0.262,yuzey_y(0.262,0.585)-0.008,0.572),(0.030,0.022,0.046),'7FD0FF',1.0,14,10))
    else: P+=Y
    if tip=='selam': x,y,z=sag; P+=[kure((x,y-.098,z-.022),(.044,.020,.034),'FF8CA6',.35,18,12)]+[kure((x+dx,y-.092+abs(dx)*.12,z+dz),(.019,.014,.021),'FF8CA6',.35,12,8) for dx,dz in ((-.062,.022),(-.023,.052),(.023,.052),(.062,.022))]   # pati yastiklari
    o=[birles(P)]; sp=D.sapka(3); ol,sz,yat=sapka or (1.25,.93,-6); M=rot('x',yat)@rot('y',7); o.append(birles([((v*ol)@M.T+np.array([0,-0.03 if not sapka else .05,sz]),f,n@M.T,c,g) for v,f,n,c,g in sp])); return birles(o)
