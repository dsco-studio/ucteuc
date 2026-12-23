#!/usr/bin/env python3
"""Vizir sozlukleri: kabul listesi (oyuncunun yazabilecegi) + uretim listesi (bolumlerde kullanilan yaygin kelimeler).
Kaynaklar (paket kayitlarindan indirilir, /tmp/sozluk):
  TR: Zemberek ana sozlugu (zeyrek paketi, Apache-2.0). EN: an-array-of-english-words (MIT).
  Siklik siralamasi: wordfreq (yalnizca siralamak icin; veri oyuna girmez).
Cikti: Resources/Words/{tr,en}.txt (kabul, sirali, BUYUK harf) ve tools/kelime/{tr,en}_yaygin.txt (uretim)."""
import re, json, os, sys, unicodedata
from wordfreq import zipf_frequency
S='/tmp/sozluk'; HERE=os.path.dirname(os.path.abspath(__file__)); OUT=HERE+'/../../Vizir/Assets/Vizir/Resources/Words'
os.makedirs(OUT,exist_ok=True)
TRL='ABCÇDEFGĞHIİJKLMNOÖPRSŞTUÜVYZ'
def trup(w): return w.replace('i','İ').replace('ı','I').upper()
# asla kabul edilmeyen (kufur/asagilama) kokler ve uretimde kullanilmayan (olum, hastalik, din, siyaset, cinsellik...) kelimeler
exec(open(HERE+'/yasak.py').read())
def tr():
    acc={}
    for f in ('master-dictionary.dict','non-tdk.dict'):
        for ln in open(f'{S}/zey/zeyrek/resources/tr/{f}'):
            ln=ln.split('#')[0].strip()
            if not ln: continue
            w=ln.split()[0]; tag=ln[len(w):]
            if re.search(r'P:\s*(Punc|Abbrv|Dup|Interj|Ques|.*Prop)',tag) or not w.islower(): continue
            if 'Unk' in tag: continue
            u=trup(w.replace('â','a').replace('î','i').replace('û','u'))
            if not all(c in TRL for c in u) or not 3<=len(u)<=10: continue
            z=zipf_frequency(w,'tr')
            if f=='non-tdk.dict' and z<3.0: continue
            if f=='master-dictionary.dict' and 'NonTransitive' in tag: pass
            acc[u]=max(acc.get(u,0),z)
    # turetmeler (-lik -li -siz -ci -ce -cik -sel): kok ana sozlukte, bicim genis listede olmali
    genis={trup(w) for w in json.load(open('/tmp/sozluk/an-array-of-turkish-words-1.2.0/package/words.json')) if w.isalpha()}
    low=lambda u:u.replace('İ','i').replace('I','ı').lower()
    ek=[a+b for a,b in ()]+[x for x in 'LIK LİK LUK LÜK LI Lİ LU LÜ SIZ SİZ SUZ SÜZ CI Cİ CU CÜ ÇI Çİ ÇU ÇÜ CA CE ÇA ÇE CIK CİK CUK CÜK ÇIK ÇİK ÇUK ÇÜK SAL SEL DAŞ DEŞ CILIK CİLİK CULUK CÜLÜK ÇILIK ÇİLİK'.split()]
    kok=set(acc)
    for g in genis:
        if g in acc or not 3<=len(g)<=10 or not all(c in TRL for c in g): continue
        if any(g.endswith(e) and g[:-len(e)] in kok for e in ek):
            z=zipf_frequency(low(g),'tr')
            if z>=1.5: acc[g]=min(z,3.3)
    # is adlari (-ma/-me, -ış): fiil koku + ek
    for m in list(kok):
        if m.endswith(('MAK','MEK')):
            r=m[:-1]
            if r in genis and zipf_frequency(low(r),'tr')>=2 and len(r)>=3: acc.setdefault(r,min(3.3,zipf_frequency(low(r),'tr')))
    # -is adlari (donus, gecis, yuruyus) ve catili mastarlar (edilmek, yaptirmak); olumsuz mastar alinmaz
    import re as _r
    fiil={m[:-3] for m in kok if m.endswith(('MAK','MEK'))}
    for g in genis:
        if not 4<=len(g)<=10 or g in acc or not all(c in TRL for c in g): continue
        z=zipf_frequency(low(g),'tr')
        if g[-1]=='Ş' and g[-2] in 'IİUÜ' and z>=2.3 and (g[:-2] in fiil or g[:-3] in fiil and g[-3]=='Y' or g[:-2]+'E' in fiil or g[:-3]+'T' in fiil or any(g[:-2]==f+x for f in fiil for x in ('IL','İL','UL','ÜL','IN','İN','UN','ÜN','L','N'))): acc[g]=min(z,3.3)
        elif g.endswith(('MAK','MEK')) and not g.endswith(('MAMAK','MEMEK')) and z>=1.8 and ([c for c in g[:-3] if c in 'AIOUEİÖÜ'] or 'A')[-1] in ('AIOU' if g.endswith('MAK') else 'EİÖÜ'): acc[g]=min(z,3.3)
    for w in 'İNTERNET BONUS EŞLİK ÇARPAN DÖNÜŞ GİDİŞ ARTIŞ BRAVO TAVSİYE HAKSIZLIK İŞSİZLİK FARKLILIK BAĞLILIK PIRIL YILDIRIM KURTULUŞ DİRİLİŞ DOĞUŞ YÖRÜK'.split(): acc.setdefault(w,3.3)
    for w in open(HERE+'/tr_secme.txt').read().split():
        if 3<=len(w)<=10 and w not in ('ICAT','ZINCIR','ÜZERİK'): acc.setdefault(w,3.3)
    return acc
def en():
    acc={}
    for w in json.load(open(f'{S}/an-array-of-english-words-2.0.0/package/index.json')):
        if not (w.isascii() and w.isalpha() and 3<=len(w)<=10): continue
        z=zipf_frequency(w,'en')
        if z<1.6: continue
        acc[w.upper()]=z
    return acc
def genel(lang,yol,harf,donustur,es):   # Almanca, Ispanyolca: an-array-of-*-words (MIT); siklik wordfreq
    acc={}; low=set()
    for w in json.load(open(yol)):
        if not w or not w[0].isalpha(): continue
        u=donustur(w)
        if not 3<=len(u)<=10 or not all(c in harf for c in u): continue
        z=zipf_frequency(w,lang)
        if z<es: continue
        acc[u]=max(acc.get(u,0),z)
    for w in open(f'{HERE}/{lang}_secme.txt').read().split():
        if 3<=len(w)<=10: acc[w]=max(acc.get(w,0),3.4)
    return acc
def de(): return genel('de',f'{S}/an-array-of-german-words-1.2.0/package/words.json','ABCDEFGHIJKLMNOPQRSTUVWXYZÄÖÜ',lambda w:w.replace('ß','ss').upper(),1.8)
def es(): return genel('es',f'{S}/an-array-of-spanish-words-2.0.0/package/index.json','ABCDEFGHIJKLMNÑOPQRSTUVWXYZÜ',lambda w:''.join({'Á':'A','É':'E','Í':'I','Ó':'O','Ú':'U'}.get(c,c) for c in w.upper()),2.0)
DILLER=sys.argv[1].split(',') if len(sys.argv)>1 else ['tr','en','de','es']
for lang,fn in [x for x in (('tr',tr),('en',en),('de',de),('es',es)) if x[0] in DILLER]:
    a=fn(); bad=KUFUR[lang]; soft=UYGUNSUZ[lang]
    a={w:z for w,z in a.items() if w not in bad and not any(w.startswith(k) for k in KUFUR_ON[lang])}
    words=sorted(a, key=lambda w:[ord(c) for c in w])
    open(f'{OUT}/{lang}.txt','w').write('\n'.join(words))
    lim={'tr':3.35,'en':4.0,'de':4.05,'es':4.05}[lang]
    com=[w for w in words if a[w]>=lim and w not in soft and not any(k in w for k in UYGUNSUZ_IC[lang]) and len(w)<=8]
    if lang=='en':   # uretimde ozel ad/kisaltma/cekim gurultusunu azalt: yalniz hunspell kucuk harf kokleri
        roots={l.split('/')[0].strip() for l in open(f'{S}/dictionary-en-4.0.0/package/index.dic')}
        com=[w for w in com if w.lower() in roots]
    # bolumlerde yalniz elle secilmis kelimeler + cok yaygin olanlar kullanilir
    sec=set(open(f'{HERE}/{lang}_secme.txt').read().split())
    com=[w for w in dict.fromkeys(com+[x for x in words if x in sec]) if len(w)<=9]
    com.sort(key=lambda w:-a[w])
    open(f'{HERE}/{lang}_yaygin.txt','w').write('\n'.join(f'{w} {a[w]:.2f} {int(w in sec)}' for w in com))
    open(f'{OUT}/{lang}_y.txt','w').write('\n'.join(sorted(com,key=lambda w:[ord(c) for c in w])))
    from collections import Counter
    print(lang,'kabul',len(words),'yaygin',len(com),Counter(len(w) for w in com))
    print(' ilk harf',Counter(w[0] for w in com).most_common(30)); print(' son harf',Counter(w[-1] for w in com).most_common(30))
