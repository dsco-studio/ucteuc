# Harf atlasi: R kenar uzakligi (0.5 = kenar), GB kabartma normali, A yumusak golge. 8 sutun x 5 satir, 128 px goz.
import numpy as np, os
from PIL import Image, ImageDraw, ImageFont
from scipy.ndimage import distance_transform_edt as edt, gaussian_filter as gf
K=os.path.dirname(os.path.abspath(__file__)); RES=K+'/../../Vizir/Assets/Vizir/Resources/'; HARF="ABCÇDEFGĞHIİJKLMNOÖPQRSŞTUÜVWXYZÄÑ?"; S=128; U=4; SU,SA=8,5
f=ImageFont.truetype(RES+'Fonts/Baloo2-ExtraBold.ttf',int(S*U*.92)); A=np.zeros((SA*S,SU*S,4),np.float32); A[...,0]=0; A[...,1:3]=.5
for i,h in enumerate(HARF):
    im=Image.new('L',(S*U,S*U),0); d=ImageDraw.Draw(im); b=d.textbbox((0,0),'H',font=f,anchor='ls'); bh=d.textbbox((0,0),h,font=f,anchor='ls'); y=S*U/2-(b[1]+b[3])/2; d.text((S*U/2-(bh[0]+bh[2])/2,y),h,font=f,fill=255,anchor='ls'); a=np.array(im)/255.; m=a>.5
    ic,dis=edt(m),edt(~m); sd=(ic-dis)/U; R_=np.clip(.5+sd/20.,0,1); w=5.2*U; t=np.clip(ic/w,0,1); hh=np.sqrt(np.maximum(0,1-(1-t)**2))*w*.62; hh=gf(hh,1.5*U); gy,gx=np.gradient(hh); al=gf(a,5.0*U)
    q=lambda z: np.array(Image.fromarray(z.astype(np.float32)).resize((S,S),Image.BOX)); r,c=divmod(i,SU); k=A[r*S:(r+1)*S,c*S:(c+1)*S]; k[...,0]=q(R_); k[...,1]=np.clip(.5-q(gx)*.42,0,1); k[...,2]=np.clip(.5+q(gy)*.42,0,1); k[...,3]=q(al)
Image.fromarray((A*255+.5).astype(np.uint8),'RGBA').save(RES+'Doku/harf.png'); print(HARF,len(HARF),A.shape)
