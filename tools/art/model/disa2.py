import sys; sys.argv=[sys.argv[0]]+sys.argv[1:]
from disa import *; import disa, sahil as S
sec=sys.argv[2].split(',') if len(sys.argv)>2 else ['yapi','meydan','yamac','diger']
if 'yapi' in sec or 'yapi24' in sec:
    for m,g in enumerate(S.YAPI):
        if 'yapi24' in sec and m not in (1,2,4): continue
        for i,f in enumerate(g): yaz(f'yapi_{m}_{i}',birles(f()))
if 'meydan' in sec:
    for m in range(6): yaz(f'meydan{m}',birles(S.meydan(m)),False,uzak=.6)
if 'yamac' in sec:
    for m in range(6): yaz(f'yamac{m}',birles(S.yamac(m)),False,uzak=1.2)
if 'diger' in sec:
    yaz('arsa',birles(S.arsa())); yaz('bulut1',birles(S.bulut(0)),False); yaz('bulut2',birles(S.bulut(1)),False); yaz('salincak_ip',birles(S.salincak_ip()),False)
