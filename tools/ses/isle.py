# Ham sesleri kirpar, esitler, ogg yapar. ElevenLabs kaynaklari + koddan uretilen kisa dokunus sesleri.
import numpy as np, subprocess, os
SR=44100; C='/home/claude/pati/PatiVapuru/Assets/Pati/Resources/Audio/'
def oku(f,ch=1):
    r=subprocess.run(['ffmpeg','-v','error','-i',f,'-ac',str(ch),'-ar',str(SR),'-f','f32le','-'],capture_output=True).stdout
    x=np.frombuffer(r,np.float32).copy(); return x if ch==1 else x.reshape(-1,ch)
def yaz(x,ad,q=5):
    ch=1 if x.ndim==1 else x.shape[1]
    subprocess.run(['ffmpeg','-v','error','-y','-f','f32le','-ar',str(SR),'-ac',str(ch),'-i','-','-c:a','libvorbis','-q:a',str(q),C+ad+'.ogg'],input=x.astype(np.float32).tobytes(),check=True)
def kirp(x,esik=.03,on=.004,son=.05):
    m=np.abs(x).max(); w=np.where(np.abs(x)>m*esik)[0]; a=max(0,w[0]-int(on*SR)); b=min(len(x),w[-1]+int(son*SR)); y=x[a:b].copy()
    n=min(len(y),int(.003*SR)); y[:n]*=np.linspace(0,1,n); n=min(len(y),int(son*SR)); y[-n:]*=np.linspace(1,0,n)**1.5; return y
def yuksek(x,rms=.16,tepe=.92):   # en yuksek 120 ms penceresini esitle, tepeyi yumusak sinirla
    h=int(.12*SR); k=np.convolve(x**2,np.ones(h)/h,'same') if len(x)>h else np.array([(x**2).mean()]); x=x*(rms/np.sqrt(k.max()+1e-12)); return np.tanh(x/tepe)*tepe
def alcak(x,f):
    S=np.fft.rfft(x); fr=np.fft.rfftfreq(len(x),1/SR); return np.fft.irfft(S/np.sqrt(1+(fr/f)**6),len(x))
def ust(x,f):
    S=np.fft.rfft(x); fr=np.fft.rfftfreq(len(x),1/SR); return np.fft.irfft(S*(fr/f)**3/np.sqrt(1+(fr/f)**6),len(x))
H='ham/'
for i in range(4): yaz(yuksek(kirp(ust(oku(H+f'mi_0_{i+1}.mp3'),200)),.13),f'sfx_miyav{i+1}')
for i in range(4): yaz(yuksek(kirp(ust(oku(H+f'mi_1_{i+1}.mp3'),200)),.12),f'sfx_mir{i+1}')
yaz(yuksek(kirp(oku(H+'mi_2_2.mp3'),son=.12),.15),'sfx_duduk1'); yaz(yuksek(kirp(oku(H+'mi_2_3.mp3'),son=.12),.15),'sfx_duduk2')
yaz(yuksek(kirp(ust(oku(H+'mi_3_1.mp3'),90)),.17),'sfx_suya1'); yaz(yuksek(kirp(ust(oku(H+'mi_3_2.mp3'),90)),.17),'sfx_suya2')
yaz(yuksek(kirp(ust(oku(H+'uz_0_3.mp3'),200)),.14),'sfx_uzgun')
yaz(yuksek(kirp(ust(oku(H+'uz_2_1.mp3'),120)),.15),'sfx_zipla1'); yaz(yuksek(kirp(ust(oku(H+'uz_2_4.mp3'),120)),.15),'sfx_zipla2')
yaz(yuksek(kirp(ust(oku(H+'uz_3_1.mp3'),120)),.14),'sfx_ac')
yaz(yuksek(kirp(oku(H+'za_0_2.mp3'),son=.3),.18),'sfx_kazan')
b=ust(oku(H+'za_1_3.mp3'),70); b=kirp(np.tanh(b*2.2)/1.6,.05,son=.25); yaz(yuksek(b,.16),'sfx_insa')
yaz(yuksek(kirp(alcak(oku(H+'za_2_4.mp3'),9000)),.12),'sfx_balik')
# liman ambiyansi: 15 sn -> 12.5 sn kusursuz dongu (capraz gecis), stereo
x=oku(H+'uz_1_1.mp3',2); n=int(2.4*SR); w=np.linspace(0,1,n)[:,None]; y=x[:len(x)-n].copy(); y[:n]=x[:n]*np.sqrt(w)+x[-n:]*np.sqrt(1-w); y*=.09/np.sqrt((y**2).mean()); y=np.tanh(y/.8)*.8; yaz(y,'amb_liman',4)
# muzikler: sessiz bas/son kirpilir, vurusa oturan uzunlukta capraz gecisli dongu
def dongu(f,ad,hedef):
    x=oku(f,2); m=x.mean(1); e=np.sqrt(np.convolve(m**2,np.ones(2205)/2205,'same')); w=np.where(e>e.max()*.04)[0]; x=x[w[0]:w[-1]]; m=x.mean(1)
    # baslangic 2 sn'lik parcaya sondaki en benzer yeri bul (spektral akis ile)
    h=512; F=lambda s:np.log1p(20*np.abs(np.fft.rfft(np.lib.stride_tricks.sliding_window_view(s,2048)[::h]*np.hanning(2048))))[:, :300]
    S=F(m); d=np.maximum(0,np.diff(S,axis=0)); L=int(4*SR/h); a0=int(.0*SR/h); en=None
    for a in range(a0,int(8*SR/h),2):
        A=S[a:a+L]; 
        for t in range(int(len(S)*.72),len(S)-L,1):
            pass
        break
    A=S[:L]; An=A/np.linalg.norm(A); sk=[]
    for t in range(int(len(S)*.6),len(S)-L): B=S[t:t+L]; sk.append((float((An*B).sum()/np.linalg.norm(B)),t))
    sk.sort(reverse=True); c,t=sk[0]; T=t*h
    # ornek duzeyinde ince ayar
    ref=m[:SR]; best=max(range(-h,h+1,4),key=lambda k:float((ref*m[T+k:T+k+SR]).sum())); T+=best
    n=int(.35*SR); w=np.linspace(0,1,n)[:,None]; y=x[:T].copy(); y[:n]=x[:n]*np.sin(w*np.pi/2)+x[T:T+n]*np.cos(w*np.pi/2)
    y*=hedef/np.sqrt((y**2).mean()); y=np.tanh(y/.95)*.95; print(ad,'benzerlik',round(c,3),'uzunluk',round(T/SR,2)); yaz(y,ad,5)
dongu(H+'za_3_1.mp3','mus_menu',.16); dongu(H+'za_4_1.mp3','mus_game',.15)
# koddan: dokunus baloncugu, kilitli tahta sesi, binen kedi "pat", yildiz/koltuk dolusu tinisi, kaybetme icin sis dudugu
t=lambda s:np.arange(int(s*SR))/SR
def balon(f0,f1,s,a=30): x=t(s); f=f0+(f1-f0)*(x/s)**.6; return np.sin(2*np.pi*np.cumsum(f)/SR)*np.exp(-x*a)*np.minimum(1,x/.002)
yaz(balon(420,900,.09,45)*.5+balon(900,1500,.05,80)[:1].sum()*0,'sfx_tik')
x=t(.16); yaz((np.sin(2*np.pi*190*x)*np.exp(-x*38)+.6*np.sin(2*np.pi*287*x)*np.exp(-x*50))*.45*np.minimum(1,x/.001),'sfx_kilit')
x=t(.12); r=np.random.default_rng(3); yaz((balon(300,560,.12,38)*.55+alcak(r.standard_normal(len(x)),2600)*np.exp(-x*85)*.35),'sfx_pat')
x=t(.7); yaz(sum(np.sin(2*np.pi*f*x+.3*np.sin(2*np.pi*f*2*x)*np.exp(-x*9))*np.exp(-x*(5+i*2))*a for i,(f,a) in enumerate([(1046.5,.3),(1318.5,.2),(2093,.14)]))*np.minimum(1,x/.002)*.8,'sfx_tin')
