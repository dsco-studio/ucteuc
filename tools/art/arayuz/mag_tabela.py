# Magaza gorselleri icin asili ahsap tabela (oyundaki bloklarla ayni cizim): ui/mg_<renk>.png + ui/mg_ip.png
import temel; temel.Q=1.35; temel.K=temel.Q*temel.SS
import blok as B; from temel import *
import temel as T
for m in (B,): m.K=T.K; m.Q=T.Q
R=dict(teal='12958B',kir='D8342F',mor='7A45B8',tur='F07A1E',yes='2E9E58',mav='2A7FD0',pem='E0468C',kah='A3672F')
import sys
for ad in (sys.argv[1:] or R): B.blok(1010,268,'mg_'+ad,R[ad],kal=34,kr=62,ovk=20,bombe=3.2,golge=.62)
# burgulu ip
w,h=30,420; X,Y=izgara(w,h); x=(X-w/2)/(w*.36); a=aa(np.abs(X-w/2)-w*.36); s=np.sin((Y+X*1.5)*2*np.pi/26); H=np.sqrt(np.clip(1-x*x,0,1))*9+s*1.9*np.sqrt(np.clip(1-x*x,0,1)); alb=lin(hx('D9B27C'))*(.88+.20*s)[...,None]; son(cizdir(H,alb,.12,0,ao=.75+.25*(s*.5+.5)),a,'mg_ip',(hx('2A1408'),np.clip(dusen(a,2,4,4,.45),0,.6)))
