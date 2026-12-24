# parcacik atlasi (4x4, 128 px goz): Resources/Doku/parca.png  (duz renk + alfa)
import numpy as np, cv2, os
K=os.path.dirname(os.path.abspath(__file__)); S=256; X,Y=np.meshgrid(np.linspace(-1,1,S),np.linspace(1,-1,S)); r=np.hypot(X,Y); A=np.zeros((4*128,4*128,4),np.uint8)
ss=lambda a,b,x: (lambda t: t*t*(3-2*t))(np.clip((x-a)/(b-a),0,1))
def koy(i,rgb,al): im=np.concatenate([np.broadcast_to(np.clip(rgb,0,1),(S,S,3))[...,::-1],np.clip(al,0,1)[...,None]],-1); q=cv2.resize((im*255).astype(np.uint8),(128,128),interpolation=cv2.INTER_AREA); y,x=divmod(i,4); A[y*128:y*128+128,x*128:x*128+128]=q
B=np.ones((S,S,3)); isik=np.clip(.62+.38*(-X*.5+Y*.7),.3,1.1)[...,None]
koy(0,B,ss(.62,.50,r))                                                   # 0 nokta
koy(1,B,ss(.10,.0,np.abs(r-.72)))                                        # 1 halka
# 2 bal damlasi
dy=(Y+.18); w=.46*np.sqrt(np.clip(1-((dy)/.52)**2,0,1)); ust=np.clip((Y-.02)/.80,0,1); en=np.where(Y>.02,.45*(1-ust)**.75,w); d=en-np.abs(X); al=ss(0,.05,d)*ss(-.72,-.68,Y)*ss(.85,.80,Y); c=np.stack([np.ones_like(X),.62+.22*(Y-X*.6)+.10,.08+.20*np.clip(Y+.3,0,1)],-1); par=ss(.15,.08,np.hypot((X+.18)*1.4,Y+.12)); koy(2,c+par[...,None]*.7,al)
# 3 pirilti (dort kollu)
p=np.exp(-np.abs(X)*7)*np.exp(-np.abs(Y)*28)+np.exp(-np.abs(Y)*7)*np.exp(-np.abs(X)*28)+np.exp(-r*9); koy(3,B,np.clip(p*1.25*ss(1.0,.7,r),0,1))
# 4 tac yaprak
yq=np.clip((Y+.85)/1.7,0,1); en=.50*np.sin(np.pi*np.clip(.06+.80*yq,0,1))**.8; al=ss(0,.05,en-np.abs(X))*ss(-.86,-.80,Y)*ss(.86,.78,Y); koy(4,B*(.80+.22*yq[...,None])-np.exp(-np.abs(X)*30)[...,None]*.10,al)
koy(5,B,np.exp(-(r/.45)**2)*ss(1.0,.8,r)*.95)                              # 5 toz / duman yumusak
koy(6,B*isik,ss(.02,.0,np.maximum(np.abs(X)-.42,np.abs(Y)-.62)))          # 6 konfeti
h=((X*1.15)**2+(Y*1.15+.05-.62*np.sqrt(np.abs(X*1.15)))**2); koy(7,B*isik*1.05,ss(.62,.55,h))   # 7 kalp
a=np.arctan2(X,Y); s5=.80*np.cos(np.pi/5)/np.cos((a+np.pi/5)%(2*np.pi/5)-np.pi/5); s5=.40+.42*((np.cos(5*a)+1)/2)**1.3; koy(8,B*isik*1.05,ss(0,.05,s5-r))    # 8 yildiz
koy(9,B,np.clip(np.exp(-(r/.33)**2)*.75+np.exp(-(r/.62)**2)*.30,0,1)*ss(1.0,.75,r))        # 9 isik
koy(10,B,np.clip(np.exp(-(r/.12)**2)*1.2+np.exp(-(r/.42)**2)*.42,0,1)*ss(1.0,.7,r))         # 10 ates bocegi
n=cv2.resize(np.random.RandomState(4).rand(9,9).astype(np.float32),(S,S),interpolation=cv2.INTER_CUBIC); koy(11,B*(.86+.2*n[...,None]),ss(.95,.25,r+.35*(n-.5))*.85)  # 11 duman
# 12 mum kirigi (kucuk altigen parca)
q=np.maximum(np.abs(X),np.abs(X)*.5+np.abs(Y)*.866); koy(12,np.stack([.93*np.ones_like(X),.70*np.ones_like(X),.36*np.ones_like(X)],-1)*isik*1.12,ss(.66,.60,q)*ss(-.05,.0,.62-.25*X-.9*Y+.2))
koy(13,np.stack([np.ones_like(X),.84*np.ones_like(X),.28*np.ones_like(X)],-1)*isik*1.1,ss(.55,.45,r))   # 13 polen
bk=ss(.80,.76,r); koy(14,B,(ss(.62,.78,r)*.75+.12+.8*ss(.16,.06,np.hypot(X+.32,Y-.36)))*bk)          # 14 kabarcik
koy(15,np.stack([.62+.3*yq,.86*np.ones_like(X),.36*np.ones_like(X)],-1),al)                              # 15 yesil yaprak
cv2.imwrite(K+'/../../Vizir/Assets/Vizir/Resources/Doku/parca.png',A); g=np.full((512,512,3),(70,120,80),np.uint8); g=(g*(1-A[...,3:]/255.)+A[...,:3]*(A[...,3:]/255.)).astype(np.uint8); cv2.imwrite('/home/claude/vz3d/cik/_parca.jpg',g)
