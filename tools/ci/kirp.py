"""Ham kayittan secili kare araliklarini birlestirir (video + ses satirlari kaydirilir): python3 kirp.py <ham> <dil> <cikti> bas-son bas-son ...   (30 kare/sn)"""
import sys,subprocess,os
H,L,O=sys.argv[1:4]; K=[tuple(map(int,x.split('-'))) for x in sys.argv[4:]]; os.makedirs(O,exist_ok=True)
sec='+'.join(f'between(n,{a},{b-1})' for a,b in K); subprocess.run(['ffmpeg','-y','-loglevel','error','-i',f'{H}/sessiz_{L}.mp4','-vf',f"select='{sec}',setpts=N/30/TB",'-r','30','-c:v','libx264','-preset','medium','-crf','14','-pix_fmt','yuv420p',f'{O}/sessiz.mp4'],check=True)
kay=0; r=[]
for a,b in K:
    for s in open(f'{H}/sesler_{L}.txt'):
        p=s.split()
        if len(p)>3 and a<=int(p[0])<b: r.append((int(p[0])-a+kay,' '.join(p[1:])))
    kay+=b-a
open(f'{O}/sesler.txt','w').write(''.join(f'{k} {s}\n' for k,s in sorted(r))); print(L,kay,'kare',round(kay/30,1),'sn')
