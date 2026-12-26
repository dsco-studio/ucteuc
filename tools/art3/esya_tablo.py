# Esya tablosu: SIRA = KIMLIK (bolum verisi buna gore yazilir). (ad, tonlar, duruslar [(rx,ry,olasilik)], okunan yuz yonleri (yerel, z yukari), odalar, kap 0 hasir 1 kasa 2 koli, vitrin durusu (rx,ry,rz: dolapta ve simgede))
# odalar: 0 salon 1 cocuk 2 yatak 3 mutfak 4 banyo 5 balkon
KIR,MAV,YES,HAR,MOR,PEM,LAC,TUR,KRM,TRK='E8503A','3C7DD9','2F9E8F','F6B432','8E5BB5','F2709C','2B3A67','F28C38','FFE9C4','49B8C9'
T=[
 ('yastik1',[KIR,YES,MAV],[(0,0,1)],'z-z',(0,2),0,(-48, 12, 0)),
 ('yastik3',[HAR,PEM,MAV],[(0,0,1)],'z-z',(0,2,1),0,(-48, -10, 0)),
 ('terlik',[PEM,MAV,HAR],[(0,0,.85),(0,180,.15)],'z',(0,2,4),0,(-28, 24, 0)),
 ('kumanda',['FFFFFF'],[(0,0,1)],'z',(0,),2,(-58, 16, 0)),
 ('kitap1',[KIR,TUR],[(0,0,1)],'z-z',(0,3),2,(-42, 14, 0)),
 ('kitap2',[LAC,MOR,YES],[(0,0,1)],'z-z',(0,1,2),2,(-42, -12, 0)),
 ('yumak',[MOR,YES,PEM,HAR],[(0,0,1)],'*',(0,2),0,(0, 0, 0)),
 ('fincan',[MAV,KIR,YES],[(0,0,1)],'z',(0,3),2,(0, -25, 0)),
 ('cerceve',['B9703A','5C7FA8'],[(0,0,1)],'z',(0,2),2,(-55, 0, 0)),
 ('saksi',[TUR,YES],[(0,0,.9),(80,0,.1)],'z-y',(0,5),2,(0, 0, 0)),
 ('corap',[KIR,MAV,YES,PEM],[(0,0,.6),(0,180,.4)],'z-z',(2,1),0,(-40, 15, 0)),
 ('araba',[HAR,KIR,MAV],[(0,0,.85),(0,90,.08),(0,-90,.07)],'zx-x',(1,),1,(0, 35, 0)),
 ('ayicik',['D99A5B','F0C48A','B9774A'],[(78,0,.85),(0,0,.15)],'-yz',(1,2),1,(0, 0, 0)),
 ('top',[KIR,MAV,YES],[(25,20,1)],'*',(1,5),1,(22, 0, 0)),
 ('saat',[YES,KIR,MAV],[(80,0,.85),(0,0,.15)],'-y',(2,0),2,(0, 0, 0)),
 ('semsiye',[KIR,MOR,MAV],[(0,0,1)],'*',(0,5),2,(-30, 32, 0)),
]
AD=[t[0] for t in T]; KIMLIK={a:i for i,a in enumerate(AD)}
def yonler(s):
    L=[]; i=0
    if s=='*': return None
    while i<len(s): e=-1 if s[i]=='-' else 1; i+=(e<0); v=[0,0,0]; v['xyz'.index(s[i])]=e; L.append(v); i+=1
    return L
