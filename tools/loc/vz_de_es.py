# vz_de_es.txt -> Core/VZLocEk.cs (Almanca, Ispanyolca). VZLoc.cs (tr,en) elle yazilir, VZLocEk.cs URETILMISTIR.
import re,os,sys
H=os.path.dirname(os.path.abspath(__file__)); C=H+'/../../Vizir/Assets/Vizir/Scripts/Core/'
s=open(C+'VZLoc.cs',encoding='utf-8').read(); s=s[s.index('static readonly string[,] M'):]
rows=re.findall(r'\{\s*"((?:[^"\\]|\\.)*)",\s*"((?:[^"\\]|\\.)*)",\s*"((?:[^"\\]|\\.)*)"\s*\}',s); en={k:e for k,t,e in rows}
ek={}
for l in open(H+'/vz_de_es.txt',encoding='utf-8'):
    l=l.rstrip('\n')
    if not l: continue
    p=l.split('|'); assert len(p)==3,l; assert p[0] not in ek,p[0]; ek[p[0]]=p[1:]
eksik=[k for k in en if k not in ek]; fazla=[k for k in ek if k not in en]
print('anahtar',len(en),'eksik',eksik,'fazla',fazla)
yer=lambda x:sorted(re.findall(r'\{\d\}',x)); renk=lambda x:x.count('<color=')
for k in en:
    for i,v in enumerate(ek.get(k,())):
        if yer(v)!=yer(en[k]) or renk(v)!=renk(en[k]) or v.count('</color>')!=renk(v): print('UYUSMAZ',k,'de es'.split()[i],v)
if eksik or fazla: sys.exit(1)
o='// URETILMIS DOSYA: tools/loc/vz_de_es.py (kaynak vz_de_es.txt). Elle duzenleme.\nnamespace Vizir\n{\n    public static class VZLocEk\n    {\n        // { anahtar, Almanca, Ispanyolca }\n        public static readonly string[,] M =\n        {\n'
for k in en: o+='            { "%s", "%s", "%s" },\n'%(k,ek[k][0].replace('"','\\"'),ek[k][1].replace('"','\\"'))
o+='        };\n    }\n}\n'; open(C+'VZLocEk.cs','w',encoding='utf-8').write(o)
