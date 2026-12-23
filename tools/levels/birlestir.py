"""Iki parcada uretilen bolumleri birlestirir: python3 birlestir.py out/p1.json out/p2.json -> Resources/Levels/levels.json"""
import sys, json, os
a, b = (open(x).read().strip() for x in sys.argv[1:3]); s = a[:-1].rstrip() + "\n," + b[1:]; d = json.loads(s); assert [x['n'] for x in d] == list(range(1, len(d) + 1))
open(os.path.dirname(os.path.abspath(__file__)) + '/../../UcteUc/Assets/UcteUc/Resources/Levels/levels.json', 'w').write(s); print(len(d), 'bolum')
