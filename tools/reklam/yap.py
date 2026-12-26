"""Misafir Geliyor oynanabilir reklam: sablon.html + gorseller -> cikti/<dil>/<ag>/index.html (+ Google zip).
Once: ciz.py zemin|kedi|vapur ace (Blender, /tmp/rk) + zemin kopugu (zemin2.png). Sonra python3 yap.py. Kaynak webp'ler tools/reklam/gorsel'de saklanir."""
import base64,io,json,zipfile,pathlib,subprocess,os
from PIL import Image
K=pathlib.Path(__file__).parent; R=K/'../../MisafirGeliyor/Assets/Misafir/Resources'; A=R/'Art'; C=K/'cikti'; G=K/'gorsel'; G.mkdir(exist_ok=True); RK=pathlib.Path('/tmp/rk')
IOS=os.environ.get('PATI_IOS','https://apps.apple.com/app/id6850791064'); AND='https://play.google.com/store/apps/details?id=com.dsco.misafir'
# kisa ve gergin baslangic: 3 baglama yeri dolu, 1 yer kaldi; 16 kedi, 6 hamlede biter (ara: 23 Ara 2026)
SEVIYE=dict(p=['eaccc','eee','cceee','eec'],s=['ea','ce','ec'],y=[['e',3],['c',2],['a',3],None])
L_=2*.5+1.62; y0=-L_/2+.36+.25; SEVIYE['k']=[(s*.275,round(y0+i*.5,3)) for i in range(2) for s in (-1,1)][::-1]
T={'tr':dict(appName='Misafir Geliyor',goster='Sadece 1 yer kaldı!',ipucu='Bu vapuru gönder',hedef='Kedileri karşıya geçir',indir='İNDİR',oyna='HEMEN OYNA',kazan='Miyavtastik!',kaybet='Az kaldı!',alt='Yüzlerce bölüm seni bekliyor'),
   'en':dict(appName='Cat Ferry',goster='Only 1 spot left!',ipucu='Send this ferry',hedef='Get every cat across',indir='INSTALL',oyna='PLAY NOW',kazan='Meow-velous!',kaybet='So close!',alt='Hundreds of levels are waiting')}
def uri(b,m): return f'data:{m};base64,'+base64.b64encode(b).decode()
def webp(ad,yol,n,q=84):
    f=G/(ad+'.webp')
    if yol and pathlib.Path(yol).exists(): im=Image.open(yol).convert('RGBA'); im.thumbnail((n,n),Image.LANCZOS); im.save(f,'WEBP',quality=q,method=6)
    return uri(f.read_bytes(),'image/webp')
def ses(f,ek=(),b='48k'): return uri(subprocess.run(['ffmpeg','-loglevel','error','-i',str(R/f'Audio/{f}.ogg'),*ek,'-ac','1','-ar','32000','-b:a',b,'-f','mp3','-'],capture_output=True).stdout,'audio/mpeg')
def main():
    im={'zemin':webp('zemin',RK/'zemin2.png',1920,82),'su':webp('su',A/'su_isik.png',256,70),'el':webp('el',A/'ic_el.png',200),'kedi':webp('kedi',A/'ic_kedi.png',130),'kapm':webp('kapm',A/'kap_mutlu.png',520),'kapu':webp('kapu',A/'kap_uzgun.png',520)}
    for r in 'ace': im['v_'+r]=webp('v_'+r,RK/f'v_{r}.png',2880,80); im['k_'+r]=webp('k_'+r,RK/f'k_{r}.png',200,86)
    sn=dict(tik=ses('sfx_tik'),zip=ses('sfx_zipla1'),miyav1=ses('sfx_miyav1'),miyav2=ses('sfx_miyav2'),miyav3=ses('sfx_miyav3'),duduk=ses('sfx_duduk1'),suya1=ses('sfx_suya1'),suya2=ses('sfx_suya2'),kazan=ses('sfx_kazan'),uzgun=ses('sfx_uzgun'),mus=ses('mus_game',('-t','26','-af','afade=t=out:st=25:d=1'),'48k'))
    hrf=''.join(sorted(set('0123456789+'+''.join(v for t in T.values() for v in t.values()))))
    subprocess.run(['pyftsubset',str(R/'Fonts/PaytoneOne-Regular.ttf'),'--text='+hrf,'--flavor=woff2','--output-file=/tmp/pay.woff2','--layout-features='],check=True); fnt=uri(open('/tmp/pay.woff2','rb').read(),'font/woff2')
    for l in T:
        g=dict(im,logo=webp('logo_'+l,K/f'../art/cikti/logo_{l}.png',620))
        for ag in ('genel','mraid','google','meta'):
            head='<meta name="ad.size" content="width=320,height=480">\n<meta name="ad.orientation" content="portrait">\n<script type="text/javascript" src="https://tpc.googlesyndication.com/pagead/gadgets/html5/api/exitapi.js"></script>' if ag=='google' else '<script src="mraid.js"></script>' if ag=='mraid' else ''
            s=(K/'sablon.html').read_text()
            for a,b in (('__LANG__',l),('__HEAD__',head),('__APPNAME__',T[l]['appName']),('__TEXTS__',json.dumps(T[l],ensure_ascii=False)),('__LEVEL__',json.dumps(SEVIYE)),('__FONT__',fnt),('__IMAGES__',json.dumps(g)),('__SOUNDS__',json.dumps(sn)),('__IOS_URL__',IOS),('__ANDROID_URL__',AND)): s=s.replace(a,b)
            d=C/l/ag; d.mkdir(parents=True,exist_ok=True); (d/'index.html').write_text(s)
            if ag=='google':
                with zipfile.ZipFile(C/f'pati_oynanabilir_{l}_google.zip','w',zipfile.ZIP_DEFLATED) as z: z.write(d/'index.html','index.html')
        print(l,round((C/l/'genel/index.html').stat().st_size/1024),'KB')
main()
