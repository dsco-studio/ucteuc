# Kod ile ses: ortak yapi taslari (44.1 kHz, float)
import numpy as np, subprocess, os
from scipy.signal import butter, sosfilt, fftconvolve, lfilter
SR=44100; rs=np.random.RandomState(7)
def t_(s): return np.arange(int(s*SR))/SR
def zarf(n,a=.002,d=.2,p=1.): t=np.arange(n)/SR; return np.clip(t/max(a,1e-5),0,1)*np.exp(-np.maximum(t-a,0)/d)**p
def bp(x,lo,hi,o=2): return sosfilt(butter(o,[lo/(SR/2),min(hi/(SR/2),.99)],'band',output='sos'),x)
def lp(x,f,o=2): return sosfilt(butter(o,min(f/(SR/2),.99),output='sos'),x)
def hp(x,f,o=2): return sosfilt(butter(o,f/(SR/2),'high',output='sos'),x)
def gur(s): return rs.normal(size=int(s*SR))
def mod(f,oran,sur,guc,s): t=t_(s); return sum(g*np.sin(2*np.pi*f*o*t+i*1.3)*np.exp(-t/d) for i,(o,d,g) in enumerate(zip(oran,sur,guc)))
def marimba(f,s=.9,v=1.): x=mod(f,(1,3.93,9.6),(.34*(440/f)**.35,.09,.03),(1,.34,.12),s); n=int(.012*SR); x[:n]+=bp(gur(.012),900,4200)*.25*np.linspace(1,0,n); return x*v*np.clip(np.arange(len(x))/60,0,1)
def can(f,s=1.4): return mod(f,(1,2.0,2.76,4.2,5.4),(.75,.5,.36,.2,.12),(1,.45,.35,.18,.10),s)
def ksp(f,s=1.2,par=.5,ses=1.):   # karplus-strong tel
    n=int(s*SR); p=int(SR/f); b=lp(rs.uniform(-1,1,p),2200+6000*par,1); a=np.zeros(p+2); a[0]=1; a[p]=-.5*.996; a[p+1]=-.5*.996; x=np.zeros(n); x[:p]=b; return lfilter([1],a,x)*ses
def topla(*L):
    n=max(int(o*SR)+len(x) for o,x in L); y=np.zeros(n)
    for o,x in L: k=int(o*SR); y[k:k+len(x)]+=x
    return y
def oda(x,sure=.5,kar=.12,ton=3800):   # kisa oda yankisi
    h=lp(gur(sure),ton)*np.exp(-t_(sure)/(sure*.26)); h[:int(.006*SR)]=0; h/=np.sqrt((h**2).sum()); y=fftconvolve(x,h)*kar; y[:len(x)]+=x; return y
def norm(x,tepe=.8): return x/max(np.abs(x).max(),1e-9)*tepe
def kes(x,esik=.0008): k=np.where(np.abs(x)>esik)[0]; return x[:min(len(x),k[-1]+800)] if len(k) else x
def yaz(ad,x,cik,tepe=.8,kalite=5,yumus=True):
    x=norm(np.asarray(x),tepe); 
    if x.ndim==1: x=kes(x)
    if yumus: n=min(300,len(x)//4); x=x.copy(); x[-n:]=(x[-n:].T*np.linspace(1,0,n)).T
    os.makedirs(cik,exist_ok=True); p=subprocess.run(['ffmpeg','-y','-loglevel','error','-f','f32le','-ar',str(SR),'-ac',str(1 if x.ndim==1 else 2),'-i','-','-c:a','libvorbis','-q:a',str(kalite),f'{cik}/{ad}.ogg'],input=x.astype(np.float32).tobytes()); assert p.returncode==0; print(f'{ad:14s} {len(x)/SR:5.2f} sn')
