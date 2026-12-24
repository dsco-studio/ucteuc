import cv2,numpy as np,sys
A=sys.argv[2:]; C=np.full((2600,2200,3),(150,190,215),np.float32); x=y=10; hh=0
for a in A:
    i=cv2.imread(f'ui/{a}.png',-1).astype(np.float32); h,w=i.shape[:2]
    if x+w>2190: x=10; y+=hh+10; hh=0
    al=i[...,3:]/255; C[y:y+h,x:x+w]=C[y:y+h,x:x+w]*(1-al)+i[...,:3]*al; x+=w+10; hh=max(hh,h)
cv2.imwrite(sys.argv[1],cv2.resize(C[:y+hh+10],None,fx=.72,fy=.72,interpolation=cv2.INTER_AREA).astype(np.uint8),[1,90])
