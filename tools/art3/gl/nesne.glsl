uniform vec4 uTon, uEk; in vec3 vW, vN, vM, vNo; in vec4 vC, vE; in vec2 vU; out vec4 cikti;
void main(){
  float mk=vE.w*255.0+0.5; float dk=step(64.0,mk); float m=floor(mk-dk*64.0); vec4 tx=mix(vec4(1.0,1.0,1.0,1.0),texture(tAtlas,vU),dk);
  vec3 alb=kare(vC.rgb)*kareT(tx.rgb)*mix(vec3(1.0,1.0,1.0),kareT(uTon.rgb),vC.a*tx.a); float ao=vE.x, par=vE.z;
  vec3 an=abs(vNo); float ty=step(max(an.x,an.z),an.y), tx1=step(an.z,an.x)*(1.0-ty); vec2 uv=mix(mix(vM.xy,vM.zy,tx1),vM.xz,ty); vec3 T1=mix(mix(vec3(1.0,0.0,0.0),vec3(0.0,0.0,1.0),tx1),vec3(1.0,0.0,0.0),ty), T2=mix(vec3(0.0,1.0,0.0),vec3(0.0,0.0,1.0),ty);
  vec3 N=normalize(vN), V=normalize(uGoz-vW); float met=0.0, bmp=0.0, sar=0.26, kad=0.0, isi=0.0, gec=0.0; vec4 g=texture(tGur,uv*0.9), h=texture(tGur,uv*2.6+0.3);
  if(m<0.5){ }
  else if(m<1.5){ alb*=0.93+0.10*h.g+0.05*g.r; bmp=0.16; sar=0.45; kad=0.34; }
  else if(m<2.5){ alb*=0.84+0.22*h.g+0.12*g.r; bmp=0.42; sar=0.60; kad=0.62; }
  else if(m<3.5){ vec2 q=vec2(vM.z+vM.y*0.7,vM.x+vM.y*0.4); vec4 a=texture(tGur,q*vec2(0.07,0.72)), b=texture(tGur,q*vec2(0.16,2.6)+0.3); alb*=0.78+0.30*a.r+0.16*b.g; g=a; h=b; bmp=0.10; }
  else if(m<4.5){ met=1.0; alb*=0.88+0.22*g.r; bmp=0.05; sar=0.0; }
  else if(m<5.5){ alb*=0.985+0.03*g.r; }
  else if(m<6.5){ alb*=0.95+0.07*h.g; sar=0.42; bmp=0.06; }
  else if(m<7.5){ kad=0.8; }
  else if(m<8.5){ alb*=0.86+0.22*h.g; bmp=0.30; sar=0.52; kad=0.50; }
  else if(m<9.5){ alb*=0.95+0.08*h.g; sar=0.36; kad=0.12; bmp=0.05; }
  else if(m<10.5){ alb*=0.84+0.28*g.g; sar=0.50; gec=0.5; }
  else if(m<11.5){ isi=1.0; }
  else { alb*=0.86+0.20*h.g; sar=0.40; bmp=0.10; kad=0.16; }
  N=normalize(N+(T1*((g.r-0.5)*0.4+(h.r-0.5)*0.6)+T2*((g.g-0.5)*0.4+(h.g-0.5)*0.6))*bmp);
  vec3 L=uGunY; float nl=dot(N,L); float gol=golge(vW,normalize(vN)); float yg=yigin(vW,normalize(vN)); float d=doy((nl+sar)/(1.0+sar)); d=d*mix(gol,1.0,0.0); float nv=max(dot(N,V),0.0); float f=1.0-nv;
  float a=mix(0.30,1.0,ao)*yg; vec3 gunl=uGun+cerez(vW)*max(N.y,0.0);
  vec3 ort=mix(uYer,uGok,N.y*0.5+0.5); vec3 dolu=alb*mix(alb*1.15+0.05,vec3(1.0,1.0,1.0),0.55+0.45*a);
  vec3 c=alb*gunl*d*mix(1.0,a,0.45)*(1.0-met*0.75)+dolu*ort*a*(1.0-met*0.70);
  c+=alb*vec3(0.75,1.0,0.35)*uGun*gec*doy(0.35-nl*0.5)*0.5;
  vec3 H=normalize(L+V); float nh=max(dot(N,H),0.0); c+=uGun*pow(nh,mix(12.0,480.0,par*par))*mix(0.015,1.25,par*par)*max(nl,0.0)*gol*mix(vec3(1.0,1.0,1.0),alb*1.6,met);
  float fr=mix(0.045,1.0,pow(f,5.0)); vec3 Rr=reflect(-V,N); vec3 o=ortam(Rr,mix(0.72,0.0,par)); c+=o*mix(vec3(fr,fr,fr)*par*1.25,alb*(0.90+0.6*fr),met)*mix(0.35,1.0,a);
  c+=alb*pow(f,2.0)*kad*(uGok*0.9+uGun*0.30)*a*1.2;
  c=mix(c,alb*2.2,isi);
  c=mix(c,c*vec3(0.56,0.55,0.66),uEk.x); c+=(alb*0.55+0.10)*uEk.y; c=mix(c,vec3(1.0,1.0,1.0),uEk.z);
  cikti=vec4(c,1.0);
}
