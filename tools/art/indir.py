"""ElevenLabs sonuc dosyasindan gorsel/ses indirir: indir.py <sonuc.txt> <klasor> ad1 ad2 ... (sira = generation sirasi)"""
import json,sys,subprocess,os
d=json.load(open(sys.argv[1])); out=sys.argv[2]; names=sys.argv[3:]
ids=[g['id'] for g in d['generations']]; url={m['download_url'] and m['generation_id']:m['download_url'] for m in d.get('generation_links',[])}
for n,i in zip(names,ids):
    p=f'{out}/{n}'
    if i not in url: print('hazir degil',n); continue
    if os.path.exists(p) and os.path.getsize(p)>1000: continue
    r=subprocess.run(['curl','-sS','-o',p,url[i]]); print(n,os.path.getsize(p))
