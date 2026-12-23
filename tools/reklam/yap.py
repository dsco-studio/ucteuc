"""Vizir oynanabilir reklam: sablon.html + oyun varliklari -> cikti/<dil>/<ag>/index.html (+ Google zip). python3 yap.py"""
import base64,io,json,zipfile,pathlib,subprocess
from PIL import Image
K=pathlib.Path(__file__).parent; R=K/'../../Vizir/Assets/Vizir/Resources'; A=R/'Art'; C=K/'cikti'; BOLUM={'tr':6,'en':8}; ATLA=2   # bolum ortasindan baslar: ilk ATLA kelime ucmus, son iki kelime oyuncuda
IOS='https://apps.apple.com/app/id6850545342'; AND='https://play.google.com/store/apps/details?id=com.dsco.vizir'
T={'tr':dict(appName='Vızır',surukle='Harfleri sürükle, arıyı uçur!',kanca='Son 2 kelime! Bitirebilir misin?',basla='“%” ile başlayan kelime',kisa='En az 3 harf',yok='“%” sözlükte yok',indir='İNDİR',oyna='HEMEN OYNA',kazan='Harika uçuş!',kaybet='Az kaldı!',alt='Yüzlerce bölüm seni bekliyor'),
   'en':dict(appName='Winged Words',surukle='Drag letters to fly the bee!',kanca='Only 2 words left! Can you finish?',basla='A word starting with “%”',kisa='At least 3 letters',yok='“%” isn’t a word',indir='INSTALL',oyna='PLAY NOW',kazan='Great flight!',kaybet='So close!',alt='Hundreds of levels are waiting')}
def uri(b,m): return f'data:{m};base64,'+base64.b64encode(b).decode()
def webp(f,n,q=86):
    im=Image.open(A/f).convert('RGBA'); im.thumbnail((n,n),Image.LANCZOS); b=io.BytesIO(); im.save(b,'WEBP',quality=q); return uri(b.getvalue(),'image/webp')
def level(l):
    s=(R/f'Levels/{l}.txt').read_text().split('\n')[BOLUM[l]-1].strip().split('|'); w,h=int(s[1]),int(s[2]); H=s[3]; B='0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz-_'
    W=[x for x in (R/f'Words/{l}.txt').read_text().split('\n') if x]; soz=set(W); on={x[:k] for x in W for k in range(1,len(x)+1)}
    def kom(i):
        x,y=i%w,i//w; d=[(1,0),(-1,0),(0,-1),(-1,-1),(0,1),(-1,1)] if y%2==0 else [(1,0),(-1,0),(1,-1),(0,-1),(1,1),(0,1)]
        return [(y+b)*w+x+a for a,b in d if 0<=x+a<w and 0<=y+b<h and H[(y+b)*w+x+a]!='.']
    bul,onb=set(),set()
    def git(i,p,yol):
        if p not in on: return
        onb.add(p)
        if len(p)>=3 and p in soz: bul.add(p)
        if len(p)<9:
            for j in kom(i):
                if j not in yol: git(j,p+H[j],yol|{j})
    for i in range(w*h):
        if H[i]!='.': git(i,'G' if H[i]=='Ğ' else H[i],{i})
    coz=[[B.index(c) for c in p] for p in s[8].split(',')]; bal=sorted({i for p in coz[:ATLA] for i in p}); bas=coz[ATLA][0]; kal=coz[ATLA:]; print(' ',l,[''.join(H[i] for i in p) for p in coz])
    return dict(w=w,h=h,h_=H,start=bas,limit=len(kal)+1,d=bal,f=[i for i,c in enumerate(s[4]) if c in 'fbx' and i not in bal],cozum=kal,words=sorted(bul),on={p:1 for p in onb},ipucu=T[l]['basla'].replace('%','G' if H[bas]=='Ğ' else H[bas]))
def ses(f,ek=()):
    return uri(subprocess.run(['ffmpeg','-loglevel','error','-i',str(R/f'Audio/{f}.ogg'),*ek,'-ac','1','-ar','32000','-b:a','56k','-f','mp3','-'],capture_output=True).stdout,'audio/mpeg')
def main():
    im={k:webp(f+'.png',n) for k,f,n in (('h_bos','hex_bos',170),('h_sec','hex_secili',170),('h_bal','hex_bal',170),('h_ari','hex_ari',170),('h_hata','hex_hata',170),('ari','ari_uc',300),('sevinc','ari_sevinc',360),('cicek','c_papatya',130),('kanat','ic_kanat',120))}
    b=Image.open(A/'bg_1.jpg').convert('RGB').resize((720,1280),Image.LANCZOS); o=io.BytesIO(); b.save(o,'JPEG',quality=74); im['bg']=uri(o.getvalue(),'image/jpeg')
    sn=dict(harf=ses('sfx_harf'),ucus=ses('sfx_ucus'),cicek=ses('sfx_cicek'),hata=ses('sfx_hata'),kazan=ses('sfx_kazan'),mus=ses('mus_game',('-t','28','-af','afade=t=out:st=27:d=1')))
    hrf=''.join(sorted(set('ABCÇDEFGĞHIİJKLMNOÖPQRSŞTUÜVWXYZ0123456789'+''.join(v for t in T.values() for v in t.values()))))
    subprocess.run(['pyftsubset',str(R/'Fonts/Baloo2-ExtraBold.ttf'),'--text='+hrf,'--flavor=woff2','--output-file=/tmp/baloo.woff2','--layout-features='],check=True); fnt=uri(open('/tmp/baloo.woff2','rb').read(),'font/woff2')
    for l in T:
        lv=json.dumps(level(l),ensure_ascii=False,separators=(',',':')); g=dict(im,logo=webp(f'logo_{l}.png',560))
        for ag in ('genel','mraid','google','meta'):
            head='<meta name="ad.size" content="width=320,height=480">\n<meta name="ad.orientation" content="portrait">\n<script type="text/javascript" src="https://tpc.googlesyndication.com/pagead/gadgets/html5/api/exitapi.js"></script>' if ag=='google' else '<script src="mraid.js"></script>' if ag=='mraid' else ''
            s=(K/'sablon.html').read_text()
            for a,b in (('__LANG__',l),('__HEAD__',head),('__APPNAME__',T[l]['appName']),('__TEXTS__',json.dumps(T[l],ensure_ascii=False)),('__LEVEL__',lv),('__FONT__',fnt),('__IMAGES__',json.dumps(g)),('__SOUNDS__',json.dumps(sn)),('__IOS_URL__',IOS),('__ANDROID_URL__',AND)): s=s.replace(a,b)
            d=C/l/ag; d.mkdir(parents=True,exist_ok=True); (d/'index.html').write_text(s)
            if ag=='google':
                with zipfile.ZipFile(C/f'vizir_oynanabilir_{l}_google.zip','w',zipfile.ZIP_DEFLATED) as z: z.write(d/'index.html','index.html')
        print(l,round((C/l/'genel/index.html').stat().st_size/1024),'KB',len(json.loads(lv)['words']),'kelime')
main()
