"""Muzik parcasindan kusursuz dongu: benzer iki an bulunur, sondan basa 1,4 sn capraz gecis. python3 dongu.py giris.mp3 cikis.ogg [en az sure]"""
import subprocess,numpy as np,sys
SR=44100
def oku(f): r=subprocess.run(['ffmpeg','-v','error','-i',f,'-f','f32le','-ac','2','-ar',str(SR),'-'],capture_output=True).stdout; return np.frombuffer(r,np.float32).reshape(-1,2)
x=oku(sys.argv[1]); enaz=float(sys.argv[3]) if len(sys.argv)>3 else 38; m=x.mean(1); H=1024; N=4096; n=(len(m)-N)//H; w=np.hanning(N); F=np.fft.rfftfreq(N,1/SR)
S=np.stack([np.abs(np.fft.rfft(m[i*H:i*H+N]*w)) for i in range(n)]); 
# 60 bantli log spektrum + 12 kroma + vurus
b=np.geomspace(60,9000,61); M=np.stack([S[:,(F>=b[i])&(F<max(b[i+1],b[i]+12))].sum(1) for i in range(60)],1); M=np.log1p(M*20); M=(M-M.mean(0))/(M.std(0)+1e-6); g=(F>80)&(F<4000); no=np.round(12*np.log2(F[g]/440))%12; C=np.stack([S[:,g][:,no==k].sum(1) for k in range(12)],1); C/=C.sum(1,keepdims=True)+1e-6; C=(C-C.mean(0))/(C.std(0)+1e-6); O=np.maximum(0,np.diff(M,axis=0,prepend=M[:1])).sum(1,keepdims=True); O=(O-O.mean())/O.std()*3
X=np.concatenate([M,C*1.6,O],1); L=int(2.6*SR/H); en=(1e9,0,0); son=n-L-int(.9*SR/H)
rms=np.sqrt(np.convolve(m*m,np.ones(SR//2)/(SR//2),'same')); t=len(m)-1
while t>0 and rms[t]<np.median(rms)*.55: t-=200
son=min(son,int(t/H)-L)
for a in range(0,int(9*SR/H)):
    for e in range(a+int(enaz*SR/H),son):
        d=np.mean((X[a:a+L]-X[e:e+L])**2)
        d*=1-.004*((e-a)*H/SR-enaz)/10
        if d<en[0]: en=(d,a,e)
d,a,e=en; a0,e0=a*H,e*H
# ornek duzeyinde ince ayar
s=m[a0:a0+SR//2]; k=np.array([np.dot(s,m[e0+q:e0+q+SR//2]) for q in range(-1200,1200,2)]); e0+=-1200+2*int(np.argmax(k))
cf=int(1.4*SR); y=x[a0:e0].copy(); f=np.linspace(0,1,cf)[:,None]; y[:cf]=x[a0:a0+cf]*np.sin(f*np.pi/2)+x[e0:e0+cf]*np.cos(f*np.pi/2)
y*=.70/np.abs(y).max(); p=subprocess.Popen(['ffmpeg','-v','error','-y','-f','f32le','-ac','2','-ar',str(SR),'-i','-','-af','loudnorm=I=-18:TP=-2:LRA=11','-ar',str(SR),'-c:a','libvorbis','-q:a','5',sys.argv[2]],stdin=subprocess.PIPE); p.communicate(y.astype(np.float32).tobytes()); print(sys.argv[2],f'uzaklik {d:.3f} bas {a0/SR:.2f} son {e0/SR:.2f} dongu {(e0-a0)/SR:.2f} sn')
