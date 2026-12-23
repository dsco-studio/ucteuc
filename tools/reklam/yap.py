"""Ucte Uc oynanabilir reklam: sablon.html + oyun varliklari -> cikti/<dil>/<ag>/index.html (+ Google zip). python3 yap.py"""
import base64,io,json,zipfile,pathlib,subprocess
from PIL import Image
K=pathlib.Path(__file__).parent; R=K/'../../UcteUc/Assets/UcteUc/Resources'; A=R/'Art'; C=K/'cikti'
IOS='https://apps.apple.com/app/idXXXXXXXXXX'; AND='https://play.google.com/store/apps/details?id=com.dsco.ucteuc'
T={'tr':dict(appName='Üçte Üç',bul='Raf doluyor! Hangisi kurtarır?',yanlis='Rafta ikisi olanı seç!',sira='Şimdi tezgâhı bitir!',harika='Harika!',super='Kurtardın!',kombo='Kombo',indir='İNDİR',oyna='HEMEN OYNA',kazan='Tezgâh tertemiz!',kaybet='Az kaldı, raf doldu!',alt='Yüzlerce tezgâh seni bekliyor'),
   'en':dict(appName='Triple Bazaar',bul='Almost full! Which one saves it?',yanlis='Pick one that already has two!',sira='Now clear the counter!',harika='Great!',super='You saved it!',kombo='Combo',indir='INSTALL',oyna='PLAY NOW',kazan='All tidied up!',kaybet='So close, the shelf is full!',alt='Hundreds of counters are waiting')}
E=['es_cay_00','es_nazar_00','es_lokum_01','es_cini_01','es_kahve_00','es_bakir_02','es_baharat_02','es_hali_00','es_lokum_04']
def uri(b,m): return f'data:{m};base64,'+base64.b64encode(b).decode()
def webp(f,n,q=86):
    im=Image.open(A/f).convert('RGBA'); im.thumbnail((n,n),Image.LANCZOS); b=io.BytesIO(); im.save(b,'WEBP',quality=q); return uri(b.getvalue(),'image/webp')
def ses(f,ek=()): return uri(subprocess.run(['ffmpeg','-loglevel','error','-i',str(R/f'Audio/{f}.ogg'),*ek,'-ac','1','-ar','32000','-b:a','56k','-f','mp3','-'],capture_output=True).stdout,'audio/mpeg')
im={f'e{i}':webp(f+'.png',150) for i,f in enumerate(E)}; im.update(karo=webp('karo.png',200),usta=webp('pamuk_cheer.png',420),usta2=webp('pamuk_think.png',420))
b=Image.open(A/'bg_tezgah.png').convert('RGB'); b.thumbnail((720,1400),Image.LANCZOS); o=io.BytesIO(); b.save(o,'JPEG',quality=76); im['bg']=uri(o.getvalue(),'image/jpeg')
sn=dict(sec=ses('sfx_select'),esle=ses('sfx_found'),hata=ses('sfx_error'),kazan=ses('sfx_win'),kaybet=ses('sfx_fail'),mus=ses('mus_game',('-t','28','-af','afade=t=out:st=27:d=1')))
hrf=''.join(sorted(set(''.join(v for t in T.values() for v in t.values())+' x0123456789'))); subprocess.run(['pyftsubset',str(R/'Fonts/Rowdies-Bold.ttf'),'--text='+hrf,'--flavor=woff2','--output-file=/tmp/uu.woff2','--layout-features='],check=True); fnt=uri(open('/tmp/uu.woff2','rb').read(),'font/woff2')
for l in T:
    g=dict(im,logo=webp(f'logo_{l}.png',640))
    for ag in ('genel','mraid','google','meta'):
        head='<meta name="ad.size" content="width=320,height=480">\n<meta name="ad.orientation" content="portrait">\n<script type="text/javascript" src="https://tpc.googlesyndication.com/pagead/gadgets/html5/api/exitapi.js"></script>' if ag=='google' else '<script src="mraid.js"></script>' if ag=='mraid' else ''
        s=(K/'sablon.html').read_text()
        for a,c in (('__LANG__',l),('__HEAD__',head),('__APPNAME__',T[l]['appName']),('__TEXTS__',json.dumps(T[l],ensure_ascii=False)),('__ESYA__',str(len(E))),('__FONT__',fnt),('__IMAGES__',json.dumps(g)),('__SOUNDS__',json.dumps(sn)),('__IOS_URL__',IOS),('__ANDROID_URL__',AND)): s=s.replace(a,c)
        d=C/l/ag; d.mkdir(parents=True,exist_ok=True); (d/'index.html').write_text(s)
        if ag=='google':
            with zipfile.ZipFile(C/f'ucteuc_oynanabilir_{l}_google.zip','w',zipfile.ZIP_DEFLATED) as z: z.write(d/'index.html','index.html')
    print(l,round((C/l/'genel/index.html').stat().st_size/1024),'KB')
