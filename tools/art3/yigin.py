# Fizikle yigma: esyalari odaya dokup dinlendirir (MuJoCo), konum + donus dondurur. Eksen: Unity (x, y yukari, z ileri)
import mujoco, numpy as np, struct, math, os
K=os.path.dirname(os.path.abspath(__file__)); S=np.array([[1,0,0],[0,0,1],[0,1,0]],float); _hc={}
def noktalar(ad,mod=None):
    if ad in _hc: return _hc[ad]
    from scipy.spatial import ConvexHull
    b=open(f'{mod or K+"/model"}/{ad}.bytes','rb').read(); n,_=struct.unpack('<II',b[4:12]); P=np.frombuffer(b[12:12+n*28],dtype=np.dtype([('p','<f4',3),('k','u1',16)]))['p'].astype(float)@S.T; h=ConvexHull(P); Q=P[h.vertices]
    if len(Q)>90:   # seyrelt: yonlere gore uc noktalar
        i=np.arange(160)+.5; ph=np.arccos(1-2*i/160); th=np.pi*(1+5**.5)*i; D=np.column_stack([np.cos(th)*np.sin(ph),np.sin(th)*np.sin(ph),np.cos(ph)]); Q=Q[np.unique((Q@D.T).argmax(0))]
    _hc[ad]=Q; return Q
def qcarp(a,b): w,x,y,z=a; W,X,Y,Z=b; return np.array([w*W-x*X-y*Y-z*Z,w*X+x*W+y*Z-z*Y,w*Y-x*Z+y*W+z*X,w*Z+x*Y-y*X+z*W])
def qeks(ax,d): a=math.radians(d)/2; q=np.zeros(4); q[0]=math.cos(a); q['xyz'.index(ax)+1]=math.sin(a); return q
def yig(ESYA,alan=(-4.3,4.3,-5.4,5.4),engel=(),tohum=0,durus=None,sure=3.2,ort=.55,duvar=6.,adim=.005,yuz=None,kuv=9.):
    """ESYA: ad listesi (dokulme sirasi). alan: x0,x1,z0,z1. engel: [(merkez xyz, yari boy xyz, y donus)] Unity ekseni. durus[ad]=[(rx,ry,olasilik)]"""
    r=np.random.RandomState(tohum); adlar=sorted(set(ESYA)); x0,x1,z0,z1=alan; m=[]
    for a in adlar: Q=noktalar(a); m.append(f'<mesh name="{a}" vertex="'+' '.join(f'{v:.4f}' for v in Q.ravel())+'"/>')
    w=[f'<geom type="plane" size="30 30 .1" friction=".9 .02 .002"/>']; d=duvar
    for (px,py,sx,sy) in ((x0-1,(z0+z1)/2,1,40),(x1+1,(z0+z1)/2,1,40),((x0+x1)/2,z0-1,40,1),((x0+x1)/2,z1+1,40,1)): w.append(f'<geom type="box" pos="{px} {py} {d}" size="{sx} {sy} {d}" friction=".05 .01 .001"/>')
    for c,b,yd in engel: w.append(f'<geom type="box" pos="{c[0]} {c[2]} {c[1]}" size="{b[0]} {b[2]} {b[1]}" euler="0 0 {-yd}" friction=".8 .02 .002"/>')
    n=len(ESYA); nx=max(1,int((x1-x0)/2.05)); nz=max(1,int((z1-z0)/2.05)); kat=nx*nz; yer=[]
    for k in range(math.ceil(n/kat)):
        g=[(x0+(i+.5)*(x1-x0)/nx,z0+(j+.5)*(z1-z0)/nz) for i in range(nx) for j in range(nz)]; r.shuffle(g)
        if ort: ag=np.array([math.exp(-((a-(x0+x1)/2)**2/(x1-x0)**2+(b-(z0+z1)/2)**2/(z1-z0)**2)*4*ort)*r.uniform(.6,1.4) for a,b in g]); g=[g[i] for i in np.argsort(-ag)]
        yer+=[(a+r.uniform(-.25,.25),b+r.uniform(-.25,.25),.9+k*1.45+r.uniform(0,.2)) for a,b in g]
    for i,a in enumerate(ESYA):
        x,y,z=yer[i]; q=np.array([1.,0,0,0]); D=(durus or {}).get(a)
        if D: p=np.array([t[2] for t in D],float); t=D[r.choice(len(D),p=p/p.sum())]; q=qcarp(qeks('y',t[1]),qeks('x',t[0]))
        ya=r.uniform(-65,65) if r.uniform()<.72 else r.uniform(-180,180); q=qcarp(qeks('z',ya),qcarp(qeks('x',r.uniform(-9,9)),qcarp(qeks('y',r.uniform(-9,9)),q)))
        w.append(f'<body pos="{x} {y} {z}" quat="{q[0]} {q[1]} {q[2]} {q[3]}"><freejoint/><geom type="mesh" mesh="{a}" density="1" friction=".75 .02 .004" margin=".002"/></body>')
    X=f'<mujoco><compiler angle="degree" inertiafromgeom="true"/><option timestep="{adim}" gravity="0 0 -14" cone="pyramidal" iterations="14" ls_iterations="8" integrator="implicitfast"/><default><geom solref=".012 1" solimp=".92 .98 .004" condim="4"/></default><size memory="256M"/><asset>{"".join(m)}</asset><worldbody>{"".join(w)}</worldbody></mujoco>'
    M=mujoco.MjModel.from_xml_string(X); M.dof_damping[:]=0; D=mujoco.MjData(M); N=int(sure/adim)
    # her esyanin okunan yuzu (yuz[ad]: yerel yonler; None: fark etmez) kameraya donsun diye hafif tork
    YY=np.zeros((n,4,3)); VAR=np.zeros((n,4),bool); hed=np.array([0,-.42,1.]); hed/=np.linalg.norm(hed); kut=M.body_mass[1:n+1].copy()
    for i,a in enumerate(ESYA):
        for j,v in enumerate((yuz or {}).get(a) or []): YY[i,j]=v; VAR[i,j]=True
    tv=VAR.any(1)
    for t in range(N):
        if yuz and t%2==0:
            if t<N*.82:
                R_=D.xmat[1:n+1].reshape(n,3,3); W=np.einsum('nij,nkj->nki',R_,YY); d=np.where(VAR,W@hed,-9.); j=d.argmax(1); w=W[np.arange(n),j]; dd=d[np.arange(n),j]; c=np.cross(w,hed); c=np.where((dd<-.9)[:,None],np.array([1.,.2,0]),c); D.xfrc_applied[1:n+1,3:6]=c*(kuv*kut*tv*np.clip(1.25-dd,0,1))[:,None]
            else: D.xfrc_applied[:]=0
        mujoco.mj_step(M,D); 
        if t%4==0:
            Q=D.qvel.reshape(-1,6); k=.985 if t<N*.55 else .94; Q[:,:3]*=k; Q[:,3:]*=.90 if t<N*.55 else .90
        if t>N*.5 and t%40==0 and np.abs(D.qvel).max()<.03: break
    P=[]
    for i in range(n): p=D.xpos[i+1]; R=D.xmat[i+1].reshape(3,3); ip=M.mesh_pos if False else None; gi=[g for g in range(M.ngeom) if M.geom_bodyid[g]==i+1][0]; P.append((D.geom_xpos[gi].copy(),D.geom_xmat[gi].reshape(3,3).copy(),gi))
    # MuJoCo orguyu kutle merkezine ve asal eksenlere tasir: geri al
    s=[]
    for i,(p,R,gi) in enumerate(P): k=M.geom_dataid[gi]; mp=M.mesh_pos[k]; mq=M.mesh_quat[k]; r0=np.zeros(9); mujoco.mju_quat2Mat(r0,mq); r0=r0.reshape(3,3); R1=R@r0.T; t=p-R1@mp; s.append((S@t,S@R1@S))
    return s,float(np.abs(D.qvel).max())
def mat16(t,R,o=1.): return [R[0,0]*o,R[1,0]*o,R[2,0]*o,0,R[0,1]*o,R[1,1]*o,R[2,1]*o,0,R[0,2]*o,R[1,2]*o,R[2,2]*o,0,float(t[0]),float(t[1]),float(t[2]),1]
