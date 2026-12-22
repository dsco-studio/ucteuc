"""Kayittan (sessiz.mp4 + sesler.txt) tanitim videolari uretir. python3 video_yap.py <ayar.json> <dil> <kayit_klasoru> <cikti_klasoru>
Ciktilar: <ad>_<dil>_appstore.mp4 (886x1920, en cok 29,8 sn) · _dikey.mp4 (1080x1920 + bitis karti) · _yatay.mp4 (1920x1080 + bitis karti)
ayar: {ad, ses, muzik, font, zemin, renk:[zemin, yazi, vurgu], logo:{dil}, maskot, yazi:{dil:[ust, alt, dugme]}}"""
import sys,json,subprocess,os,numpy as np
from PIL import Image,ImageDraw,ImageFont,ImageFilter
A=json.load(open(sys.argv[1])); L,K,O=sys.argv[2:5]; os.makedirs(O,exist_ok=True); SR=48000; TMP=f'/tmp/vy_{A["ad"]}_{L}'; os.makedirs(TMP,exist_ok=True)
def ff(*a): subprocess.run(['ffmpeg','-y','-loglevel','error',*a],check=True)
def ses(p): return np.frombuffer(subprocess.run(['ffmpeg','-loglevel','error','-i',p,'-f','f32le','-ac','2','-ar',str(SR),'-'],capture_output=True,check=True).stdout,np.float32).reshape(-1,2)
V=f'{K}/sessiz.mp4'; sure=float(subprocess.run(['ffprobe','-v','error','-show_entries','format=duration','-of','csv=p=0',V],capture_output=True,text=True).stdout)
hiz=max(1.0,sure/29.6); S=sure/hiz; KART=2.8
def karistir(T,out):
    N=int(T*SR); m=ses(f"{A['ses']}/{A['muzik']}.ogg"); m=np.concatenate([m]*(N//len(m)+1))[:N]*.40; f=int(.3*SR); g=int(1.1*SR); m[:f]*=np.linspace(0,1,f)[:,None]; m[-g:]*=np.linspace(1,0,g)[:,None]; mix=m.copy(); c={}
    for s in open(f'{K}/sesler.txt'):
        p=s.split()
        if len(p)<4: continue
        n=p[1]
        if n not in c: q=f"{A['ses']}/{n}.ogg"; c[n]=ses(q) if os.path.exists(q) else None
        if c[n] is None: continue
        x=c[n]; pr=float(p[3])
        if abs(pr-1)>.01: i=np.arange(0,len(x),pr); x=np.stack([np.interp(i,np.arange(len(x)),x[:,k]) for k in (0,1)],1)
        a=int(int(p[0])/30/hiz*SR); e=min(N,a+len(x))
        if a<N: mix[a:e]+=x[:e-a]*float(p[2])*.8
    mix*=min(1,.93/np.abs(mix).max()); r=(mix*32767).astype(np.int16).tobytes(); subprocess.run(['ffmpeg','-y','-loglevel','error','-f','s16le','-ar',str(SR),'-ac','2','-i','-',out],input=r,check=True)
karistir(S,TMP+'/a.wav'); karistir(S+KART,TMP+'/b.wav')
ff('-i',V,'-i',TMP+'/a.wav','-vf',f'setpts=PTS/{hiz:.5f},fps=30,format=yuv420p','-t',f'{S:.3f}','-c:v','libx264','-preset','medium','-crf','17','-profile:v','high','-level','4.0','-c:a','aac','-b:a','256k','-ar','48000','-movflags','+faststart',f"{O}/{A['ad']}_{L}_appstore.mp4")
Z,Y,R=[tuple(int(c[i:i+2],16) for i in (0,2,4)) for c in A['renk']]; F=A['font']; tx=A['yazi'][L]
def fnt(s,b,w):
    f=ImageFont.truetype(F,b)
    while f.getlength(s)>w and b>18: b-=2; f=ImageFont.truetype(F,b)
    return f
def kapla(im,W,H): r=max(W/im.width,H/im.height); im=im.resize((round(im.width*r)+1,round(im.height*r)+1),Image.LANCZOS); x,y=(im.width-W)//2,(im.height-H)//2; return im.crop((x,y,x+W,y+H))
def yaz(d,s,x,y,b,w,c,k): f=fnt(s,b,w); d.text((x,y),s,font=f,fill=c,anchor='mm',stroke_width=max(3,b//12),stroke_fill=k)
def zemin(W,H,ka): z=kapla(Image.open(A['zemin']).convert('RGB'),W,H).filter(ImageFilter.GaussianBlur(9)); return Image.blend(z,Image.new('RGB',(W,H),Z),ka).convert('RGBA')
def koy(z,p,cx,cy,w,h): im=Image.open(p).convert('RGBA'); r=min(w/im.width,h/im.height); im=im.resize((round(im.width*r),round(im.height*r)),Image.LANCZOS); z.alpha_composite(im,(round(cx-im.width/2),round(cy-im.height/2)))
def dugme(z,s,cx,cy,w,h): q=ImageDraw.Draw(z); q.rounded_rectangle((cx-w/2,cy-h/2+8,cx+w/2,cy+h/2+8),h*.42,fill=tuple(int(c*.62) for c in R)); q.rounded_rectangle((cx-w/2,cy-h/2,cx+w/2,cy+h/2),h*.42,fill=R); f=fnt(s,int(h*.46),w-60); q.text((cx,cy-2),s,font=f,fill=A.get('dugmeYazi','#2a1a10'),anchor='mm')
def kart(W,H):
    z=zemin(W,H,A.get('kart',.45)); d=ImageDraw.Draw(z)
    if W<H: koy(z,A['logo'][L],W/2,H*.27,W*.86,H*.27); koy(z,A['maskot'],W/2,H*.52,W*.55,H*.27); yaz(d,tx[0],W/2,H*.70,66,W*.88,Y,Z if sum(Y)>380 else (255,255,255)); dugme(z,tx[2],W/2,H*.80,W*.62,150)
    else: koy(z,A['logo'][L],W*.32,H*.40,W*.48,H*.52); koy(z,A['maskot'],W*.78,H*.50,W*.34,H*.80); yaz(d,tx[0],W*.32,H*.715,58,W*.52,Y,Z if sum(Y)>380 else (255,255,255)); dugme(z,tx[2],W*.32,H*.86,560,120)
    p=f'{TMP}/k{W}.png'; z.convert('RGB').save(p); return p
def birlestir(W,H,fx,ek,out):
    k=kart(W,H); ff('-i',V,*ek,'-loop','1','-framerate','30','-t',str(KART),'-i',k,'-i',TMP+'/b.wav','-filter_complex',fx.format(k=1+len(ek)//2,h=f'{hiz:.5f}',S=f'{S-.35:.3f}'),'-map','[v]','-map',f'{2+len(ek)//2}:a','-t',f'{S+KART-.35:.3f}','-c:v','libx264','-preset','medium','-crf','19','-r','30','-c:a','aac','-b:a','192k','-movflags','+faststart',out)
birlestir(1080,1920,"[0:v]setpts=PTS/{h},fps=30,split[a][b];[a]scale=270:480:force_original_aspect_ratio=increase,crop=270:480,gblur=8,scale=1080:1920,setsar=1[g];[b]scale=-2:1920[f];[g][f]overlay=(W-w)/2:0,format=yuv420p,settb=1/30[x];[{k}:v]fps=30,format=yuv420p,setsar=1,settb=1/30[y];[x][y]xfade=transition=fade:duration=0.35:offset={S}[v]",[],f"{O}/{A['ad']}_{L}_dikey.mp4")
# yatay: solda logo + yazi, sagda telefon
z=zemin(1920,1080,A.get('yatay',.30)); d=ImageDraw.Draw(z); koy(z,A['logo'][L],560,350,900,470); yaz(d,tx[0],560,680,62,960,Y,Z if sum(Y)>380 else (255,255,255)); yaz(d,tx[1],560,765,42,900,Y,Z if sum(Y)>380 else (255,255,255)); koy(z,A['maskot'],1180,880,310,310)
ph=1000; pw=round(ph*886/1920/2)*2; px,py=1390,40; g=Image.new('RGBA',z.size); ImageDraw.Draw(g).rounded_rectangle((px-14,py-14,px+pw+14,py+ph+14),50,fill=tuple(R)+(255,)); z.alpha_composite(g); z.convert('RGB').save(TMP+'/y.png')
mk=Image.new('L',(pw,ph)); ImageDraw.Draw(mk).rounded_rectangle((0,0,pw-1,ph-1),38,fill=255); mk.save(TMP+'/m.png')
k=kart(1920,1080)
ff('-i',V,'-loop','1','-framerate','30','-i',TMP+'/y.png','-loop','1','-framerate','30','-i',TMP+'/m.png','-loop','1','-framerate','30','-t',str(KART),'-i',k,'-i',TMP+'/b.wav','-filter_complex',f"[0:v]setpts=PTS/{hiz:.5f},fps=30,scale={pw}:{ph},setsar=1[p];[2:v]format=gray,setsar=1[m];[p][m]alphamerge=shortest=1[q];[1:v]setsar=1[z];[z][q]overlay={px}:{py}:shortest=1,format=yuv420p,setsar=1,settb=1/30[x];[3:v]fps=30,format=yuv420p,setsar=1,settb=1/30[y];[x][y]xfade=transition=fade:duration=0.35:offset={S-.35:.3f}[v]",'-map','[v]','-map','4:a','-t',f'{S+KART-.35:.3f}','-c:v','libx264','-preset','medium','-crf','19','-r','30','-c:a','aac','-b:a','192k','-movflags','+faststart',f"{O}/{A['ad']}_{L}_yatay.mp4")
print('tamam',A['ad'],L,f'{sure:.1f} sn -> {S:.1f} sn')
