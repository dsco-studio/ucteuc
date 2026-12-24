#!/usr/bin/env python3
# Ucte Uc ekonomi simulasyonu. Girdi: tools/levels/rapor.txt (bolum basina bot kazanma oranlari).
# Kullanim: python3 tools/sim/uu_ekonomi.py   -> 3 oyuncu tipi icin butun bolumler boyunca Akce dengesi.
import random, re, os, statistics as st
R = os.path.join(os.path.dirname(__file__), '..', 'levels', 'rapor.txt')
L = []
for ln in open(R):
    m = re.match(r'\s*(\d+)\s+\d+\s+\d+\s+\d+\s+\d+\s+(?:\S*[a-z]\S*\s+)?[\d.]+\s*\|\s*([\d.]+)\s+([\d.]+)\s+([\d.]+)\s*\|\s*(\d+)', ln)
    if m: L.append((int(m[1]), float(m[2]), float(m[3]), float(m[4]), int(m[5])))
P = dict(start=300, tier=[30, 30, 48, 80], star=[5, 10, 20], order_per_level=16, shop=300, purse=50,
         mile={100: 400, 250: 400, 500: 800}, cont=[150, 300, 500], booster=165, ad_continue=1)
SHOP = (20, 40, 60, 80, 100, 120, 140, 160, 200, 240, 280, 320, 360, 400, 450, 500)
def run(kind, seed, buys):
    rng = random.Random(seed); coins = P['start']; attempts = 0; ads = 0; spent = 0; broke = 0; track = {}
    for n, pc, pm, pl, band in L:
        p = (pc, pm, pl)[kind]
        while True:
            attempts += 1; used = False; pp = p
            if buys and pp < 0.75 and coins >= P['booster'] and rng.random() < 0.5:
                coins -= P['booster']; spent += P['booster']; pp = min(0.97, pp + 0.2); used = True
            win = rng.random() < pp; conts = 0
            if not win:
                if rng.random() < 0.6: ads += 1; conts += 1; win = rng.random() < 0.55          # reklamla devam
                if not win and buys and rng.random() < 0.5:
                    if coins >= P['cont'][0]: coins -= P['cont'][0]; spent += P['cont'][0]; conts += 1; win = rng.random() < 0.6
                    else: broke += 1
            if win:
                stars = 1 if conts else 2 if used else (3 if rng.random() < 0.6 else 2)
                coins += P['tier'][band] + P['star'][stars - 1] + P['order_per_level'] + (P['purse'] if n % 10 == 0 else 0)
                if n in SHOP: coins += P['shop']
                coins += P['mile'].get(n, 0)
                break
        if n in (50, 100, 150, 250, 350, 500): track[n] = coins
    return track, attempts, ads, spent, broke
for kind, name in enumerate(['dikkatli', 'orta', 'dikkatsiz']):
    for buys in (False, True):
        rs = [run(kind, s, buys) for s in range(400)]
        tr = {n: int(st.mean(r[0][n] for r in rs)) for n in rs[0][0]}
        print(f"{name:9s} {'harcayan' if buys else 'biriktiren':10s} deneme {st.mean(r[1] for r in rs):6.0f}  reklamli devam {st.mean(r[2] for r in rs):5.1f}  harcanan {st.mean(r[3] for r in rs):6.0f}  parasiz kaldi {st.mean(r[4] for r in rs):5.1f}  Akce: " + ' '.join(f"{n}:{v}" for n, v in tr.items()))
