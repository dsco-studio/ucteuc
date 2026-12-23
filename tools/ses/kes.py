import subprocess,numpy as np,sys
SR=44100
def oku(f): r=subprocess.run(['ffmpeg','-v','error','-i',f,'-af','highpass=f=70','-f','f32le','-ac','1','-ar',str(SR),'-'],capture_output=True).stdout; return np.frombuffer(r,np.float32).copy()
def yaz(x,f): p=subprocess.Popen(['ffmpeg','-v','error','-y','-f','f32le','-ac','1','-ar',str(SR),'-i','-','-c:a','libvorbis','-q:a','5',f],stdin=subprocess.PIPE); p.communicate(x.astype(np.float32).tobytes())
UU='/home/claude/ucteuc/UcteUc/Assets/UcteUc/Resources/Audio/'; VZ='/home/claude/vizir/Vizir/Assets/Vizir/Resources/Audio/'
# kaynak, bas, son, tepe, sonme, hedef
for f,a,b,tepe,son,h in [('kilit_3',.405,.86,.80,.18,UU+'sfx_zincir.ogg'),('cam_3',.040,.62,.75,.25,UU+'sfx_cam.ogg'),('musteri_2',.010,1.30,.60,.45,UU+'sfx_musteri.ogg'),('cuval_2',.285,.62,.70,.18,UU+'sfx_cuval.ogg'),('mektup_2',.055,.98,.70,.22,VZ+'sfx_mektup.ogg'),('insa_3',.150,1.10,.80,.30,VZ+'sfx_insa.ogg'),('ciy_4',.0,.84,.75,.40,VZ+'sfx_ciy.ogg'),('nisan_3',.0,1.27,.75,.50,VZ+'sfx_nisan.ogg')]:
    x=oku(f+'.mp3')[int(a*SR):int(b*SR)]; n=int(son*SR); x[-n:]*=np.linspace(1,0,n)**1.6; k=int(.003*SR); x[:k]*=np.linspace(0,1,k); x*=tepe/np.abs(x).max(); yaz(x,h); print(h.split('/')[-1],len(x)/SR, 'rms %.1f'%(20*np.log10(np.sqrt(np.mean(x*x)))))
