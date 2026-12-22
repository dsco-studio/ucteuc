from goster import *; import sahil as S, sys
def sheet(ad,L,yol,bosluk=2.4,per=5,boy=(1500,760),egim=38,ol=None,ornek=24):
    s=temiz(); s.cycles.samples=ornek; n=len(L); sat=(n+per-1)//per
    for i,fn in enumerate(L):
        o=nesne('p%d'%i,birles(fn()),'FFFFFF'); o.location=((i%per-(per-1)/2)*bosluk,-(i//per)*bosluk*1.45,0)
    isik(s,(0,-(sat-1)*bosluk*1.45/2,0.7),60,egim,12,0,'B9DDE8',boy=boy); c=s.camera; c.data.type='ORTHO'; c.data.ortho_scale=per*bosluk*1.02; ciz(s,yol)
if __name__=='__main__':
    k=sys.argv[1]
    if k=='yapi': sheet('y',[f for g in S.YAPI for f in g],'/tmp/yapi.png',2.5,5,(1500,2350))
    if k=='diger': sheet('d',[S.arsa,lambda:S.bulut(0),lambda:S.bulut(1),S.salincak_ip],'/tmp/diger.png',2.5,4,(1200,500))
