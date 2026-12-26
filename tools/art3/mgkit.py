# Misafir Geliyor! model kiti. Eksenler: x sag, y uzak (ileri), z yukari. Unity'ye (x, z, y) olarak yazilir.
# O = orgu: V konum, F ucgen, N normal, C rgb+ton maskesi, G parlaklik, M malzeme, W esneme, U atlas uv (0..1, sol ust kose = 0,0)
# Dosya MGM1: 28 bayt/uc = p f32x3 | n i8x3, bos | renk u8x3, ton maskesi u8 | ao u8, esneme u8, parlaklik u8, malzeme u8 | uv u16x2
import numpy as np, struct, os, json, math
from sdf import *

DUZ, KUMAS, TUY, AHSAP, METAL, SERAMIK, KAGIT, CAM, YUN, LASTIK, YAPRAK, ISIK, HASIR = range(13)
DOKU = 64   # malzeme + 64 = renk atlasla carpilir
K = os.path.dirname(os.path.abspath(__file__))

def rgb(h):
    return np.array([int(h[i:i+2], 16)/255 for i in (0, 2, 4)]) if isinstance(h, str) else np.asarray(h, float)
def koyu(h, k): return np.clip(rgb(h)*k, 0, 1)
def kar(a, b, t): return rgb(a)*(1-t)+rgb(b)*t
def rot(ax, d):
    a = math.radians(d); c, s = math.cos(a), math.sin(a)
    return {'x': np.array([[1,0,0],[0,c,-s],[0,s,c]]), 'y': np.array([[c,0,s],[0,1,0],[-s,0,c]]), 'z': np.array([[c,-s,0],[s,c,0],[0,0,1]])}[ax]

class O:
    def __init__(s, V, F, N, renk='FFFFFF', mal=0, par=.3, ton=0., w=0., U=None, C=None):
        s.V = np.asarray(V, float).reshape(-1, 3); n = len(s.V); s.F = np.asarray(F, int).reshape(-1, 3); s.N = np.asarray(N, float).reshape(-1, 3)
        s.C = np.tile(np.append(rgb(renk), ton), (n, 1)) if C is None else C
        s.G = np.full(n, float(par)) if np.isscalar(par) else np.asarray(par, float); s.M = np.full(n, int(mal)) if np.isscalar(mal) else np.asarray(mal, int)
        s.W = np.full(n, float(w)) if np.isscalar(w) else np.asarray(w, float); s.U = np.zeros((n, 2)) if U is None else np.asarray(U, float)
    def kopya(s): o = O.__new__(O); [setattr(o, a, getattr(s, a).copy()) for a in 'VFNCGMWU']; return o
    def yer(s, x=0, y=0, z=0): s.V = s.V+np.array([x, y, z], float); return s
    def don(s, ax, d=0): R = rot(ax, d) if isinstance(ax, str) else ax; s.V = s.V@R.T; s.N = s.N@R.T; return s
    def olc(s, a, b=None, c=None):
        o = np.array([a, a if b is None else b, a if c is None else c], float); s.V = s.V*o; s.N = s.N/o; s.N /= np.maximum(np.linalg.norm(s.N, axis=1, keepdims=True), 1e-9)
        if np.prod(o) < 0: s.F = s.F[:, ::-1]
        return s
    def boya(s, f):   # f(V,N) -> (n,3) ya da (n,4)
        c = np.asarray(f(s.V, s.N), float); s.C = np.column_stack([c, s.C[:, 3]]) if c.shape[1] == 3 else c; return s
    def renk(s, h, ton=None): s.C[:, :3] = rgb(h); s.C[:, 3] = s.C[:, 3] if ton is None else ton; return s
    def ton(s, m=1.): s.C[:, 3] = m; return s
    def bfl(s, f):    # egrilt: V -> f(V); normaller yeniden (ucgen ortalamasi)
        s.V = np.asarray(f(s.V), float); s.N = puruz_normal(s.V, s.F); return s
    def __add__(s, o): return birles([s, o])
    def __radd__(s, o): return s if o == 0 else birles([o, s])

def puruz_normal(V, F, kay=1e-5):
    k = np.round(V/kay).astype(np.int64); _, ters = np.unique(k, axis=0, return_inverse=True); ters = ters.ravel(); n = np.zeros((ters.max()+1, 3))
    f = np.cross(V[F[:, 1]]-V[F[:, 0]], V[F[:, 2]]-V[F[:, 0]])
    for i in range(3): np.add.at(n, ters[F[:, i]], f)
    n /= np.maximum(np.linalg.norm(n, axis=1, keepdims=True), 1e-12); return n[ters]
def birles(L):
    L = [x for x in duz(L)]; o = O.__new__(O); k = 0; F = []
    for p in L: F.append(p.F+k); k += len(p.V)
    o.F = np.concatenate(F)
    for a in 'VNCGMWU': setattr(o, a, np.concatenate([getattr(p, a) for p in L]))
    return o
def duz(L):
    for x in L:
        if isinstance(x, (list, tuple)): yield from duz(x)
        elif x is not None: yield x

# ---------------- ilkeller ----------------
def _izgara(nu, nv, ku=False, kv=False, ters=False):
    F = []
    for i in range(nu if ku else nu-1):
        for j in range(nv if kv else nv-1):
            a = i*nv+j; b = ((i+1) % nu)*nv+j; c = i*nv+(j+1) % nv; d = ((i+1) % nu)*nv+(j+1) % nv
            F += [(a, b, d), (a, d, c)] if not ters else [(a, d, b), (a, c, d)]
    return F
def yuzey(f, nu, nv, u=(0, 1), v=(0, 1), ku=False, kv=False, ters=False, uv=None, e=1e-4, **k):
    """f(U,V)->(...,3); normal = df/du x df/dv (ters: eksi). uv=(x0,y0,x1,y1) atlas dikdortgeni"""
    a = np.linspace(*u, nu, endpoint=not ku); b = np.linspace(*v, nv, endpoint=not kv); A, B = np.meshgrid(a, b, indexing='ij'); P = f(A, B)
    lo = (min(u), min(v)); hi = (max(u), max(v)); E = lambda q, i: q if (ku if i == 0 else kv) else np.clip(q, lo[i], hi[i]); du = f(E(A+e, 0), B)-f(E(A-e, 0), B); dv = f(A, E(B+e, 1))-f(A, E(B-e, 1)); N = np.cross(du, dv); L = np.linalg.norm(N, axis=-1, keepdims=True)
    kotu = L[..., 0] < 1e-14
    if kotu.any():   # kutup: komsu satirin ortalamasi
        A2 = A+(np.mean(u)-A)*.01; B2 = B+(np.mean(v)-B)*.01; N2 = np.cross(f(A2+e, B2)-f(A2-e, B2), f(A2, B2+e)-f(A2, B2-e)); N = np.where(kotu[..., None], N2, N); L = np.linalg.norm(N, axis=-1, keepdims=True)
    N = N/np.maximum(L, 1e-14)*(-1 if ters else 1); U = None
    if uv is not None: s = (A-u[0])/(u[1]-u[0]); t = (B-v[0])/(v[1]-v[0]); U = np.stack([uv[0]+s*(uv[2]-uv[0]), uv[1]+t*(uv[3]-uv[1])], -1).reshape(-1, 2)
    return O(P.reshape(-1, 3), _izgara(nu, nv, ku, kv, ters), N.reshape(-1, 3), U=U, **k)
def kutu(bx, by, bz, r=.05, seg=2, ust=None, **k):
    """yuvarlatilmis kutu, merkezi 0. ust=(kx,ky): ust yuzun daralmasi"""
    h = np.array([bx, by, bz], float)/2; r = min(r, h.min()*.999); V = []; F = []; N = []; o = 0; E = []
    def eks(i): a = np.linspace(0, 1, seg+1); d = r*np.tan(a*np.pi/4); return np.concatenate([-h[i]+r-d[::-1], h[i]-r+d])
    for ax in range(3):
        u, v = (ax+1) % 3, (ax+2) % 3; eu, ev = eks(u), eks(v)
        for s in (1, -1):
            g = np.zeros((len(eu), len(ev), 3)); g[..., u] = eu[:, None]; g[..., v] = ev[None, :]; g[..., ax] = s*h[ax]; p = g.reshape(-1, 3); ic = np.clip(p, -(h-r), h-r); n = p-ic; n /= np.linalg.norm(n, axis=1, keepdims=True)
            V.append(ic+n*r); N.append(n); E.append(np.full(len(p), ax*2+(0 if s > 0 else 1))); F += [tuple(q+o for q in t) for t in _izgara(len(eu), len(ev), ters=s < 0)]; o += len(p)
    V = np.concatenate(V); N = np.concatenate(N); x = O(V, F, N, **k); x.yuz = np.concatenate(E); x.h = h
    if ust is not None: t = (V[:, 2]+h[2])/(2*h[2]); x.V[:, 0] *= 1+(ust[0]-1)*t; x.V[:, 1] *= 1+(ust[1]-1)*t; x.N = puruz_normal(x.V, x.F)
    return x
def etiket(x, yuz, rect, don=0, mal=None):
    """kutunun bir yuzune (0:+x 1:-x 2:+y 3:-y 4:+z 5:-z) atlas parcasi giydirir"""
    m = x.yuz == yuz; ax = yuz//2; V, h = x.V[m], x.h
    if ax == 2: a, b = V[:, 0]/h[0], V[:, 1]/h[1]; a = a if yuz == 4 else -a
    elif ax == 1: a, b = V[:, 0]/h[0], V[:, 2]/h[2]; a = -a if yuz == 2 else a
    else: a, b = V[:, 1]/h[1], V[:, 2]/h[2]; a = a if yuz == 0 else -a
    for _ in range(don % 4): a, b = b, -a
    x.U[m] = np.column_stack([rect[0]+(a*.5+.5)*(rect[2]-rect[0]), rect[3]-(b*.5+.5)*(rect[3]-rect[1])]); x.M[m] = (x.M[m] % DOKU if mal is None else mal)+DOKU; return x
def donel(prof, n=26, sert=35, yay=None, ek=None, uvb=None, **k):
    """prof: [(r,z[,renk[,mal[,par[,ton]]]])] alttan uste. uvb={bant: rect} cevreyi atlasa sarar"""
    P = [(p[0], p[1]) for p in prof]; vr = k.pop('renk', 'FFFFFF'); vm = k.pop('mal', 0); vp = k.pop('par', .3); vt = k.pop('ton', 0.); al = lambda p, i, d: p[i] if len(p) > i and p[i] is not None else d; L = []; S = []; kap = yay is None
    an = np.linspace(0, 2*np.pi, n+1) if kap else np.linspace(math.radians(yay[0]), math.radians(yay[1]), n+1); cs = np.stack([np.cos(an), np.sin(an)], 1); m = n+1
    for i in range(len(P)-1): d = np.subtract(P[i+1], P[i]); l = np.hypot(*d); S.append((d[1]/l, -d[0]/l) if l > 1e-9 else (1, 0))
    for i in range(len(P)-1):
        V = []; N = []
        for q, kk in ((i, i-1), (i+1, i+1)):
            a = np.array(S[i])
            if 0 <= kk < len(S):
                b = np.array(S[kk])
                if math.degrees(math.acos(np.clip(a@b, -1, 1))) < sert: a = a+b; a /= np.linalg.norm(a)
            r, z = P[q]; V.append(np.column_stack([cs*r, np.full(m, z)])); N.append(np.column_stack([cs*a[0], np.full(m, a[1])]))
        F = []
        for j in range(n): F += [(j, j+1, j+1+m), (j, j+1+m, j+m)]
        p = prof[i]; U = None; mm = al(p, 3, vm)
        if uvb and i in uvb: R = uvb[i]; t = np.linspace(0, 1, m); U = np.concatenate([np.column_stack([R[0]+t*(R[2]-R[0]), np.full(m, R[3])]), np.column_stack([R[0]+t*(R[2]-R[0]), np.full(m, R[1])])]); mm += DOKU
        L.append(O(np.concatenate(V), F, np.concatenate(N), al(p, 2, vr), mm, al(p, 4, vp), al(p, 5, vt), U=U, **k))
    return birles(L)
def egri(Kn, n=40, kap=False):
    from scipy.interpolate import CubicSpline
    Kn = np.array(Kn, float); Kn = np.vstack([Kn, Kn[:1]]) if kap else Kn; t = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(Kn, axis=0), axis=1))]); return CubicSpline(t/t[-1], Kn, bc_type='periodic' if kap else 'not-a-knot')(np.linspace(0, 1, n, endpoint=not kap))
def boru(pts, r, m=8, kapak=True, yas=1., up=None, kap=False, bant=None, **k):
    """pts boyunca boru. r sayi ya da dizi; yas: kesitin ikinci eksende basikligi; bant=[(t0,t1,renk,ton)]"""
    X = np.asarray(pts, float); n = len(X); r = np.full(n, r) if np.isscalar(r) else np.asarray(r, float); T = (np.roll(X, -1, 0)-np.roll(X, 1, 0)) if kap else np.gradient(X, axis=0); T /= np.linalg.norm(T, axis=1, keepdims=True)
    u = np.cross(T[0], up if up is not None else ((0, 0, 1) if abs(T[0][2]) < .9 else (1, 0, 0))); u /= np.linalg.norm(u); V = np.zeros((n, m, 3)); N = np.zeros((n, m, 3)); b = 2*np.pi*np.arange(m)/m; ys = np.full(n, yas) if np.isscalar(yas) else np.asarray(yas, float)
    dr = np.gradient(r)/np.maximum(np.linalg.norm(np.gradient(X, axis=0), axis=1), 1e-9)
    for i in range(n):
        if up is not None: u = np.cross(T[i], up); u /= max(np.linalg.norm(u), 1e-9)
        else: u = u-T[i]*(u@T[i]); u /= np.linalg.norm(u)
        w = np.cross(T[i], u); c, s = np.cos(b)[:, None], np.sin(b)[:, None]; V[i] = X[i]+(c*u+s*w*ys[i])*r[i]; q = c*u*ys[i]+s*w-T[i]*dr[i]*(0 if kap else 1)*ys[i]; N[i] = q/np.linalg.norm(q, axis=1, keepdims=True)
    if bant is None: L = [O(V.reshape(-1, 3), _izgara(n, m, kap, True, ters=True), N.reshape(-1, 3), **k)]
    else:
        L = []; vr = k.pop('renk', 'FFFFFF'); vt = k.pop('ton', 0.); t = np.linspace(0, 1, n); s = [0];
        for q in bant: s.append(int(round(q[1]*(n-1))))
        for (a, b2), q in zip(zip(s[:-1], s[1:]), bant):
            if b2 > a: L.append(O(V[a:b2+1].reshape(-1, 3), _izgara(b2-a+1, m, False, True, ters=True), N[a:b2+1].reshape(-1, 3), q[2], ton=q[3] if len(q) > 3 else vt, **k))
    if kapak and not kap:
        for uc, s in ((0, -1), (n-1, 1)):
            C = L[0 if uc == 0 else -1].C[0]; o = np.vstack([V[uc], X[uc]+T[uc]*r[uc]*.45*s*ys[uc]]); nn = np.vstack([N[uc]*.55+T[uc]*s*.8, T[uc]*s]); nn /= np.linalg.norm(nn, axis=1, keepdims=True); F = [((j+1) % m, j, m) if s < 0 else (j, (j+1) % m, m) for j in range(m)]; kk = {a: v for a, v in k.items()}; L.append(O(o, F, nn, C=np.tile(C, (m+1, 1)), **kk))
    return birles(L)
def simit(R0, r, n=26, m=9, yay=None, yas=1., **k):
    if yay is None: a = np.linspace(0, 2*np.pi, n, endpoint=False); return boru(np.column_stack([np.cos(a)*R0, np.sin(a)*R0, a*0]), r, m, kap=True, up=(0, 0, 1), yas=yas, **k)
    a = np.radians(np.linspace(yay[0], yay[1], n)); return boru(np.column_stack([np.cos(a)*R0, np.sin(a)*R0, a*0]), r, m, up=(0, 0, 1), yas=yas, **k)
def kure(rx, ry=None, rz=None, nu=18, nv=11, dilim=None, us=1., **k):
    """elipsoit; dilim=[renk,..] boylam dilimleri; us<1 koseli (superelips)"""
    r = np.array([rx, rx if ry is None else ry, rx if rz is None else rz]); s = lambda q: np.sign(q)*np.abs(q)**us
    f = lambda A, B: np.stack([r[0]*s(np.sin(B))*s(np.cos(A)), r[1]*s(np.sin(B))*s(np.sin(A)), r[2]*s(np.cos(B))], -1)
    if dilim is None: x = yuzey(f, nu, nv, (0, 2*np.pi), (0, np.pi), ku=True, ters=True, **k); return x
    n = len(dilim); q = max(2, round(nu/n)+1); ek = dict(k); L = []
    for i, c in enumerate(dilim): c = c if isinstance(c, tuple) else (c, 0.); L.append(yuzey(f, q, nv, (2*np.pi*i/n, 2*np.pi*(i+1)/n), (0, np.pi), ters=True, renk=c[0], ton=c[1], **ek))
    return birles(L)
def yarim(rx, ry=None, rz=None, nu=18, nv=7, taban=True, **k):
    r = (rx, rx if ry is None else ry, rx if rz is None else rz); f = lambda A, B: np.stack([r[0]*np.sin(B)*np.cos(A), r[1]*np.sin(B)*np.sin(A), r[2]*np.cos(B)], -1); L = [yuzey(f, nu, nv, (0, 2*np.pi), (0, np.pi/2), ku=True, ters=True, **k)]
    if taban: a = 2*np.pi*np.arange(nu)/nu; V = np.vstack([np.column_stack([np.cos(a)*r[0], np.sin(a)*r[1], a*0]), [0, 0, 0]]); L.append(O(V, [((j+1) % nu, j, nu) for j in range(nu)], np.tile((0, 0, -1.), (nu+1, 1)), **k))
    return birles(L)
def _ucgenle(P):
    import bpy
    from mathutils.geometry import tessellate_polygon; from mathutils import Vector
    t = tessellate_polygon([[Vector((p[0], p[1], 0)) for p in P]]); A = P; F = []
    for a, b, c in t: s = (A[b][0]-A[a][0])*(A[c][1]-A[a][1])-(A[b][1]-A[a][1])*(A[c][0]-A[a][0]); F.append((a, b, c) if s > 0 else (a, c, b))
    return F
def _ic(P, d):   # anahatin iceri kaydirilmisi
    P = np.asarray(P, float); a = np.roll(P, 1, 0); b = np.roll(P, -1, 0); e1 = P-a; e2 = b-P; e1 /= np.maximum(np.linalg.norm(e1, axis=1, keepdims=True), 1e-9); e2 /= np.maximum(np.linalg.norm(e2, axis=1, keepdims=True), 1e-9); n1 = np.column_stack([-e1[:, 1], e1[:, 0]]); n2 = np.column_stack([-e2[:, 1], e2[:, 0]]); n = n1+n2; n /= np.maximum((n*n).sum(1, keepdims=True), .35)/2.; return P+n*d*.5*2/2
def levha(P, h, r=.05, seg=3, uv=None, alt=True, yan=None, **k):
    """2B anahat (saat yonunun tersi) -> kalinligi h olan, kenari yuvarlak levha; tabani z=0. uv: ust yuze atlas. yan: yan rengi"""
    P = np.asarray(P, float); al = ((P[:, 0]*np.roll(P[:, 1], -1)-np.roll(P[:, 0], -1)*P[:, 1]).sum()) ; P = P if al > 0 else P[::-1]; n = len(P); r = min(r, h/2*.999) if alt else min(r, h*.999)
    a = np.linspace(0, np.pi/2, seg+1); H = [];
    if alt: H += [(r*(1-math.sin(t)), r*(1-math.cos(t))) for t in a]
    else: H += [(0, 0)]
    H += [(r*(1-math.cos(t)), h-r+r*math.sin(t)) for t in a]; H2 = []; [H2.append(q) for q in H if not H2 or abs(q[1]-H2[-1][1])+abs(q[0]-H2[-1][0]) > 1e-9]; H = H2
    R = [np.column_stack([_ic(P, d), np.full(n, z)]) for d, z in H]; V = np.concatenate(R); F = []
    for i in range(len(R)-1):
        for j in range(n): a_ = i*n+j; b_ = i*n+(j+1) % n; F += [(a_, b_, b_+n), (a_, b_+n, a_+n)]
    N = puruz_normal(V, np.array(F)); kr = dict(k);
    if yan is not None: kr['renk'] = yan
    L = [O(V, F, N, **kr)]; T = _ucgenle(R[-1][:, :2]); U = None; kk = dict(k)
    # ust kenar normalini yukariya yaklastir (parlak kenar korunur)
    if uv is not None: lo, hi = P.min(0), P.max(0); q = (R[-1][:, :2]-lo)/(hi-lo); U = np.column_stack([uv[0]+q[:, 0]*(uv[2]-uv[0]), uv[3]-q[:, 1]*(uv[3]-uv[1])]); kk['mal'] = kk.get('mal', 0)+DOKU
    L.append(O(R[-1], T, np.tile((0, 0, 1.), (n, 1)), U=U, **kk))
    if alt: L.append(O(R[0], [t[::-1] for t in T], np.tile((0, 0, -1.), (n, 1)), **kr))
    return birles(L)
def oval(a, b, n=28, us=2.): t = np.linspace(0, 2*np.pi, n, endpoint=False); return np.column_stack([a*np.sign(np.cos(t))*np.abs(np.cos(t))**(2/us), b*np.sign(np.sin(t))*np.abs(np.sin(t))**(2/us)])
def yastik(a, b, t, n=22, cek=.10, us=.46, uv=None, uv2=None, **k):
    """sis yastik: kenarlar iceri cekik, koseler sivri"""
    def f(s):
        def g(U, V): x = U*(1-cek*(1-V*V)); y = V*(1-cek*(1-U*U)); z = s*t/2*np.maximum((1-U*U)*(1-V*V), 0)**us; return np.stack([x*a/2, y*b/2, z], -1)
        return g
    q = np.sin(np.linspace(-np.pi/2, np.pi/2, n)); q = np.sign(q)*np.abs(q)**1.; L = []
    for s in (1, -1):
        A, B = np.meshgrid(q, q, indexing='ij'); P = f(s)(A, B); F = _izgara(n, n, ters=s < 0); N = puruz_normal(P.reshape(-1, 3), np.array(F)); R = uv if s > 0 else (uv2 or uv); U = None; kk = dict(k)
        if R is not None: U = np.stack([R[0]+(A*.5+.5)*(R[2]-R[0]), R[3]-(B*.5+.5)*(R[3]-R[1])], -1).reshape(-1, 2); kk['mal'] = kk.get('mal', 0)+DOKU
        L.append(O(P.reshape(-1, 3), F, N, U=U, **kk))
    return birles(L)
def yastik_kenar(a, b, cek=.10, n=60):
    t = np.linspace(-1, 1, n//4, endpoint=False); L = [np.column_stack([t, -np.ones_like(t)]), np.column_stack([np.ones_like(t), t]), np.column_stack([-t, np.ones_like(t)]), np.column_stack([-np.ones_like(t), -t])]; q = np.concatenate(L); x = q[:, 0]*(1-cek*(1-q[:, 1]**2)); y = q[:, 1]*(1-cek*(1-q[:, 0]**2)); return np.column_stack([x*a/2, y*b/2, x*0])
def govde(f, alt, ust, adim, boya=None, hedef=2500, e=.006, **k):
    """SDF -> orgu, sadelestirilmis"""
    V, F = orgu(f, alt, ust, adim); V, F = azalt(V, F, hedef); N = egim(f, V, e); x = O(V, F, N, **k)
    if boya is not None: x.boya(boya)
    return x
def azalt(V, F, hedef):
    if len(F) <= hedef: return V, F
    import bpy
    me = bpy.data.meshes.new('t'); me.from_pydata(V.tolist(), [], F.tolist()); o = bpy.data.objects.new('t', me); bpy.context.scene.collection.objects.link(o); m = o.modifiers.new('d', 'DECIMATE'); m.ratio = hedef/len(F)
    d = bpy.context.evaluated_depsgraph_get(); e = o.evaluated_get(d).to_mesh(); e.calc_loop_triangles(); V = np.array([v.co[:] for v in e.vertices]); F = np.array([t.vertices[:] for t in e.loop_triangles]); bpy.data.objects.remove(o); return V, F

# ---------------- ortam karanligi ve yazma ----------------
_r = np.random.RandomState(1); _Y = _r.normal(size=(64, 3)); _Y /= np.linalg.norm(_Y, axis=1, keepdims=True)
def ao(V, F, N, zemin, uzak):
    import bpy; from mathutils.bvhtree import BVHTree; from mathutils import Vector
    T = BVHTree.FromPolygons(V.tolist(), F.tolist()); A = np.zeros(len(V)); e = uzak*.015
    for i, (v, n) in enumerate(zip(V, N)):
        o = Vector(v+n*e); h = 0; t = 0
        for d in _Y:
            k = d@n; dd = d if k > 0 else -d; w = abs(k); t += w; hit = T.ray_cast(o, Vector(dd), uzak)
            if hit[0] is not None: h += w*(1-hit[3]/uzak*.6)
            elif zemin is not None and dd[2] < 0 and (o[2]-zemin)/-dd[2] < uzak: h += w*.55*(1-((o[2]-zemin)/-dd[2])/uzak)
        A[i] = 1-h/max(t, 1e-6)
    return np.clip(A, 0, 1)
def yaz(ad, x, cik, zemin=None, uzak=.6, aoyok=False, orta=False, sus=False):
    if isinstance(x, (list, tuple)): x = birles(x)
    if orta: lo, hi = x.V.min(0), x.V.max(0); x.V = x.V-(lo+hi)/2
    a = np.ones(len(x.V)) if aoyok else ao(x.V, x.F, x.N, zemin, uzak); n = len(x.V); os.makedirs(cik, exist_ok=True)
    d = np.zeros(n, dtype=[('p', '<f4', 3), ('n', 'i1', 3), ('b', 'u1'), ('c', 'u1', 4), ('ao', 'u1'), ('w', 'u1'), ('g', 'u1'), ('m', 'u1'), ('u', '<u2', 2)]); d['p'] = x.V[:, [0, 2, 1]]; d['n'] = np.round(x.N[:, [0, 2, 1]]*127).clip(-127, 127); d['g'] = np.round(np.clip(x.G, 0, 1)*255)
    d['c'] = np.round(np.clip(x.C, 0, 1)*255); d['ao'] = np.round(a*255); d['w'] = np.round(np.clip(x.W, 0, 1)*255); d['m'] = x.M; d['u'] = np.round(np.clip(x.U, 0, 1)*65535)
    with open(f'{cik}/{ad}.bytes', 'wb') as f: f.write(b'MGM1'+struct.pack('<II', n, x.F.size)); f.write(d.tobytes()); f.write(np.ascontiguousarray(x.F[:, ::-1]).astype('<u2' if n < 65535 else '<u4').tobytes())
    if not sus: print(f'{ad:16s} uc {n:6d} ucgen {len(x.F):6d} {os.path.getsize(cik+"/"+ad+".bytes")//1024:4d} KB  boy {np.round(np.ptp(x.V, axis=0), 2)}')
    return x
_at = None
def at(ad):   # atlas parcasi (doku_mg.py yazar): (u0,v0,u1,v1), v asagi dogru
    global _at
    if _at is None: _at = json.load(open(K+'/dok/atlas.json'))
    return _at[ad]
