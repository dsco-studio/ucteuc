# Acilis resmi: oyunun kendi 3B carsisi + sevincli 3B Hayri Usta + uc ayni karo + D&S amblemi (merkez 540,1580, en 170). Olcu standardi: alti oyunda ayni.
# Ciktilar: Resources/Art/Acilis/acilis_tam.png (1080x1920), Marka/acilis_yatay.png (2048x1536).
# Bakis gelistirme klasorunde (sah.js, gl, dok, model/ac) calisir; model/ac: ACILIS=<klasor> python3 uu_ev.py + Resources/Model + esya kabartma orguleri.
# Genis pencere yan perdesi: python3 uu_acilis.py perde -> Resources/Art/perde.jpg
import json,math,re,sys,os,subprocess
import numpy as np, cv2
MD='/K/home/claude/uu3d/model/ac'; ES='/K/home/claude/ucteuc/UcteUc/Assets/UcteUc/Resources/Art/'; U='/home/claude/ucteuc/UcteUc/Assets/UcteUc/'
T=[re.findall(r'"([^"]+)"',l) for l in open(U+'Scripts/Gor/UUSokak.cs').read().split('\n') if l.strip().startswith('new Tema(')]
hx=lambda h:[((int(h[i:i+2],16)/255)) for i in (0,2,4)]; ES0='es_cini_00'; SH='cay lokum nazar bakir baharat cini kahve hali kuyum saat sahaf cicek firin antika oyuncak kervan'.split()
def n(m,x,y,z,r=0,s=1,**k): d=dict(m=m,p=[x,y,z],r=r,s=s,u=dict(uKap=[0,0,0,0],uCerez=[.075,.31,.42,.55])); u=k.pop('u',None); d.update(k); u and d['u'].update(u); return d
def donus(rx,ry,rz):   # motor.js trs ile ayni sira olmali: Ry*Rx*Rz
    a,b,c=[math.radians(q) for q in (rx,ry,rz)]; X=np.array([[1,0,0],[0,math.cos(a),-math.sin(a)],[0,math.sin(a),math.cos(a)]]); Y=np.array([[math.cos(b),0,math.sin(b)],[0,1,0],[-math.sin(b),0,math.cos(b)]]); Z=np.array([[math.cos(c),-math.sin(c),0],[math.sin(c),math.cos(c),0],[0,0,1]]); return Y@X@Z
def sahne(w,h,cik,yari=4.5,hy=0.0,arka=False,onde=False):
    Eg=24; L=[]; Yan=3.05; Si=3.7
    if not onde:
        L+=[n('kaldirim',0,-.02,-2),n('kaldirim',0,-.02,24.4),n('kaldirim',-19.2,-.02,-2),n('kaldirim',19.2,-.02,-2),n('kaldirim',-19.2,-.02,24.4),n('kaldirim',19.2,-.02,24.4)]
        def esya(p,r0,ad,q,a,o): c,s=math.cos(math.radians(r0)),math.sin(math.radians(r0)); L.append(n(ad,p[0]+c*q[0]+s*q[2],p[1]+q[1],p[2]-s*q[0]+c*q[2],r0+a,o))
        for sut in ((1,Yan),(2,Yan+3.1),(3,Yan+6.2)):
            for sr in range(0,8):
                for sg in (-1,1):
                    i=(sr*2+(sg>0)+sut[0]*5+11)%16; t=T[i]; p=(sg*sut[1],0,1.9+sr*Si+(sut[0]-1)*1.4); L.append(n('dukkan',*p,sg*16,1.12,u=dict(uTon=hx(t[4])+[1])))
                    c_,s_=math.cos(math.radians(sg*16)),math.sin(math.radians(sg*16)); q_=np.array([0,2.72,.56])+donus(-52,0,0)@np.array([0,.062,0]); q_=q_*1.12; ad=f'es_{SH[i]}_00'; L.append(n(ad,p[0]+c_*q_[0]+s_*q_[2],q_[1],p[2]-s_*q_[0]+c_*q_[2],sg*16,.70,rx=-52,g='esya',say=1,golgeli=1,golgesiz=0,yuz='iki',tabela=1,doku=dict(tEs=[ES+ad+'.png',1,0])))
                    for q in range(3): esya(p,sg*16,t[7+[1,0,3][q]],(-.80+q*.80,.80,-.60),q*23-20,.56)
        L.append(n('ip_fener',0,.9,3.4+5*Si,0,1.5))
    # usta: yolun ortasinda, iki kolu havada
    s=1.90; ux,uz=0,hy; L.append(n('usta_sev',ux,0,uz,0,s,rx=-4)); 
    for ad,x in (('usta_kol',.40),('usta_kol_s',-.40)): k=donus(-4,0,0)@np.array([x*s,.80*s,-.03*s]); L.append(n(ad,ux+k[0],k[1],uz+k[2],0,s,rx=-4,rz=8 if x>0 else -8))
    # onunde uc ayni karo: yelpaze
    for i,(x,y,z,rz) in enumerate(((-1.10,.16,-1.42,9),(0,.30,-1.58,0),(1.10,.16,-1.42,-9))):
        o=1.18; rx=-50; k=donus(rx,0,rz)@np.array([0,.236*o,0]); L.append(n('karo',x,y+.62,z+uz,0,o,rx=rx,rz=rz)); L.append(n(ES0,x+k[0],y+.62+k[1],z+uz+k[2],0,[o*.78,o,o*.78/.8660254],rx=rx,rz=rz,g='esya',say=1,golgeli=1,golgesiz=0,yuz='iki',doku=dict(tEs=[ES+ES0+'.png',1,0])))
    return dict(w=w,h=h,egim=Eg,uzak=40,yari=yari,hedef=[0,1.72,0],gun=[-.46,.80,-.42],gunR=[1.24,1.07,.82],gok=[.42,.44,.52],yer=[.32,.24,.18],zaman=2.0,yol=MD,nesneler=L,dokular=[['tGur','dok/gurultu.png',1,1],['tOrtam','dok/ort_uu.png',1,2],['tCerez','dok/uu_cerez.png',1,1]],gOrta=[0,0,4],gBoy=16,cik=cik)
def birlestir(tam,sb,bb,cik,amb,en,w,h):
    from PIL import Image,ImageFilter
    T_=cv2.imread(tam)[...,:3].astype(np.float32)/255; B=cv2.imread(sb)[...,:3].astype(np.float32)/255; W=cv2.imread(bb)[...,:3].astype(np.float32)/255
    al=np.clip(1-(W-B).mean(-1),0,1); al=np.where(al>.985,1,np.where(al<.02,0,al)); on=B/np.maximum(al,1e-3)[...,None]
    # arka plan: on nesneler disarida birakilarak yumusatilir; uzaga (yukari) gittikce daha cok
    w0=(cv2.dilate(al,np.ones((7,7)))<.02).astype(np.float32); bl=lambda q: cv2.GaussianBlur(T_*w0[...,None],(0,0),q)/np.maximum(cv2.GaussianBlur(w0,(0,0),q),1e-4)[...,None]
    dol=bl(24); az=T_*w0[...,None]+dol*(1-w0[...,None]); kat=[az]+[cv2.GaussianBlur(az,(0,0),q) for q in (1.4,3.0,6.0,10.0)]; y=np.arange(h)/h; d=np.interp(y,[0,.25,.55,.74,.80,1],[4,3.4,2.0,.6,0,0]); a=np.zeros_like(az)
    for r in range(h): k=int(min(3,np.floor(d[r]))); f=d[r]-k; a[r]=kat[k][r]*(1-f)+kat[k+1][r]*f
    isi=np.array([220,243,255],np.float32)/255; g=np.interp(y,[0,.10,.36],[.42,.34,0])[:,None,None]; a=a*(1-g)+(1-(1-a)*(1-isi*.55))*g; a=a*np.interp(y,[0,.80,1],[1,1,.93])[:,None,None]
    o=a*(1-al[...,None])+on*al[...,None]; im=Image.fromarray((np.clip(o[...,::-1],0,1)*255+.5).astype(np.uint8)).convert('RGBA')
    m=Image.open('/home/claude/pati/tools/art/dsco_amblem.png').convert('RGBA'); m=m.crop(m.getbbox()); m=m.resize((en,round(m.height*en/m.width)),Image.LANCZOS); p=(amb[0]-m.width//2,amb[1]-m.height//2); g=Image.new('RGBA',im.size); g.paste((40,20,6,190),(p[0]+2,p[1]+7),m.getchannel('A')); im.alpha_composite(g.filter(ImageFilter.GaussianBlur(8))); im.alpha_composite(m,p); im.convert('RGB').save(cik,optimize=True); print(cik,im.size,os.path.getsize(cik)//1024,'KB')
def perde():   # genis pencerede sutunun iki yanini dolduran bulanik, hafif koyu sokak (UI/UUSutun.cs)
    q=sahne(1600,1200,'cik/perde.png',yari=5.2); q['nesneler']=[z for z in q['nesneler'] if not (z['m'].startswith('usta') or z['m'] in ('karo',ES0) and not z.get('tabela'))]; json.dump([q],open('ac.json','w')); subprocess.run('nice node sah.js ac.json 2>&1 | grep -v proxy',shell=True)
    im=cv2.imread('cik/perde.png')[...,:3].astype(np.float32); im=cv2.resize(im,(1024,768),interpolation=cv2.INTER_AREA); im=cv2.GaussianBlur(im,(0,0),7.5); im=im*.74+np.array([22,30,46],np.float32)*.26*1.2; cv2.imwrite(U+'Resources/Art/perde.jpg',np.clip(im,0,255).astype(np.uint8),[cv2.IMWRITE_JPEG_QUALITY,90]); print('perde',os.path.getsize(U+'Resources/Art/perde.jpg')//1024,'KB')
if __name__=='__main__' and 'perde' in sys.argv: perde(); sys.exit()
if __name__=='__main__':
    L=[]
    for ad,w,h,y in (('d',1080,1920,4.5),('y',2048,1536,4.0)):
        L.append(sahne(w,h,f'cik/ac_{ad}.png',yari=y))
        for r,c in (('s',[0,0,0]),('b',[1,1,1])): q=sahne(w,h,f'cik/ac_{ad}_{r}.png',yari=y); q['nesneler']=[z for z in q['nesneler'] if z['m'].startswith('usta') or z['m'] in ('karo',ES0) and not z.get('tabela')]; q['arka']=c; L.append(q)
    json.dump(L,open('ac.json','w')); subprocess.run('nice node sah.js ac.json 2>&1 | grep -v proxy',shell=True)
    birlestir('cik/ac_d.png','cik/ac_d_s.png','cik/ac_d_b.png',U+'Resources/Art/Acilis/acilis_tam.png',(540,1580),170,1080,1920); birlestir('cik/ac_y.png','cik/ac_y_s.png','cik/ac_y_b.png',U+'Marka/acilis_yatay.png',(1024,1316),150,2048,1536)
