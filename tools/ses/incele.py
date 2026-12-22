import subprocess,glob,numpy as np,sys
def oku(f,sr=44100):
    r=subprocess.run(['ffmpeg','-v','error','-i',f,'-ac','1','-ar',str(sr),'-f','f32le','-'],capture_output=True).stdout
    return np.frombuffer(r,np.float32)
for f in sorted(glob.glob('ham/*.mp3')):
    x=oku(f); sr=44100
    if len(x)>sr*20: 
        print(f,'uzun rms',round(float(np.sqrt((x**2).mean())),3)); continue
    h=441; e=np.array([np.sqrt((x[i:i+h]**2).mean()) for i in range(0,len(x)-h,h)]); pk=e.max()
    on=np.where(e>pk*0.08)[0]; b,s=on[0],on[-1]
    seg=x[b*h:(s+1)*h]; S=np.abs(np.fft.rfft(seg*np.hanning(len(seg)))); fr=np.fft.rfftfreq(len(seg),1/sr); c=(S*fr).sum()/S.sum(); tepe=fr[S.argmax()]
    # kac ayri vurus
    k=0;ac=False
    for v in e:
        if v>pk*.35 and not ac: k+=1;ac=True
        if v<pk*.12: ac=False
    env=''.join(' .:-=+*#%@'[min(9,int(v/pk*9.99))] for v in e[::max(1,len(e)//50)])
    print(f,f'tepe {np.abs(x).max():.2f} bas {b*10}ms son {s*10}ms merkez {c:.0f}Hz tepe {tepe:.0f}Hz vurus {k} |{env}|')
