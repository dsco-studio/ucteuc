# Blender ciktilarini (cik/) oyuna yerlestirir: boyutlar
from PIL import Image; import glob, os
A='/home/claude/pati/PatiVapuru/Assets/Pati/Resources/Art/'; C=os.path.dirname(os.path.abspath(__file__))+'/cik/'
B={'ic_balik':192,'ic_balik1':256,'ic_balik2':256,'ic_balik3':256,'ic_kedi':160,'ic_paket':384,'ic_el':256}
for f in sorted(glob.glob(C+'*.png')):
    ad=os.path.basename(f)[:-4]; n=B.get(ad, 256 if ad.startswith('ic_') else 420 if ad.startswith('og_') else 560 if ad.startswith('kap_') else 200 if ad.startswith('yapi_') else None)
    if n is None: continue
    im=Image.open(f).convert('RGBA'); im.resize((n,n),Image.LANCZOS).save(A+ad+'.png')
print(len(glob.glob(A+'*.png')),'gorsel')
