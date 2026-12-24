//KOSE{
uniform vec4 uBas, uKol, uYuz, uGov;
void don_(inout vec2 v, float a){ float c=cos(a), s=sin(a); v=vec2(v.x*c-v.y*s,v.x*s+v.y*c); }
void sekil(inout vec3 p, inout vec3 n, vec4 c, vec4 e){
  float k=floor(e.y*15.9375+0.5); vec3 km=vec3(0.0,2.02,0.0);
  if(k>3.5&&k<4.5){ p.y=2.02+(p.y-2.02)*(1.0-0.94*uYuz.y); p=mix(p,km,uYuz.x); }
  if(k>4.5&&k<5.5) p=mix(km,p,uYuz.x);
  if(k>5.5&&k<6.5) p=mix(p,km,uYuz.z);
  if(k>6.5&&k<7.5) p=mix(km,p,uYuz.z);
  if(k>7.5&&k<8.5){ float h=max(p.y-2.75,0.0); p.x+=sin(uZaman*5.3+p.x*2.0)*0.10*h*uBas.w; p.z+=cos(uZaman*4.1+p.x)*0.14*h*uBas.w; }
  if(k>0.5&&k<8.5&&!(k>1.5&&k<3.5)){ vec3 q=p-vec3(0.0,1.25,0.0); don_(q.yz,uBas.x); don_(n.yz,uBas.x); don_(q.xy,uBas.z); don_(n.xy,uBas.z); don_(q.xz,uBas.y); don_(n.xz,uBas.y); p=q+vec3(0.0,1.25,0.0); }
  if(k>1.5&&k<2.5){ vec2 q=p.xy-vec2(-0.46,0.98); don_(q,uKol.x); don_(n.xy,uKol.x); p.xy=q+vec2(-0.46,0.98); }
  if(k>2.5&&k<3.5){ vec2 q=p.yz-vec2(0.98,-0.05); don_(q,uKol.y); don_(n.yz,uKol.y); p.yz=q+vec2(0.98,-0.05); }
  if(k>8.5&&k<9.5){ vec2 q=p.yz-vec2(0.20,0.0); don_(q,uKol.z*sign(p.x)+uKol.w); don_(n.yz,uKol.z*sign(p.x)+uKol.w); p.yz=q+vec2(0.20,0.0); }
  if(k>9.5&&k<10.5){ float h=max(p.x-0.40,0.0); p.y+=sin(uZaman*6.0+p.x*4.0)*0.13*h; p.z+=cos(uZaman*4.7+p.x*3.0)*0.22*h; }
  p.y*=uGov.x; p.xz*=uGov.y;
}
//KOSE}
uniform vec4 uTon; in vec3 vW, vN, vM, vNo; in vec4 vC, vE; out vec4 cikti;
void main(){
  int m=int(vE.w*255.0+0.5); vec3 alb=kare(vC.rgb)*mix(vec3(1.0,1.0,1.0),kareT(uTon.rgb),vC.a); float ao=vE.x, par=vE.z; vec3 an=abs(vNo); vec2 uv; vec3 T1,T2;
  if(an.y>max(an.x,an.z)){ uv=vM.xz; T1=vec3(1.0,0.0,0.0); T2=vec3(0.0,0.0,1.0); } else if(an.x>an.z){ uv=vM.zy; T1=vec3(0.0,0.0,1.0); T2=vec3(0.0,1.0,0.0); } else { uv=vM.xy; T1=vec3(1.0,0.0,0.0); T2=vec3(0.0,1.0,0.0); }
  vec3 N=normalize(vN), V=normalize(uGoz-vW); N-=V*min(dot(N,V),0.0)*2.0; float met=0.0, bmp=0.0, sar=0.30, kad=0.0, isi=0.0, gec=0.0; vec4 g=vec4(0.5,0.5,0.5,0.5), h=g;
  if(m==1){ g=texture(tGur,uv*0.55+vW.xz*0.13); h=texture(tGur,uv*1.9+0.2); alb*=0.82+0.20*g.r+0.16*h.g; bmp=0.30; }
  else if(m==2||m==3||m==13){ vec2 q=m==2?vec2(vM.x,vM.y+vM.z):m==3?vec2(vM.y,vM.x+vM.z):vec2(vM.z,vM.x+vM.y); g=texture(tGur,q*vec2(0.06,0.80)); h=texture(tGur,q*vec2(0.16,2.7)+0.3); alb*=0.74+0.36*g.r+0.18*h.g; bmp=0.14; }
  else if(m==4){ g=texture(tGur,uv*2.2); h=texture(tGur,uv*0.4); alb*=0.86+0.16*g.r+0.10*h.g; kad=0.55; sar=0.45; bmp=0.12; }
  else if(m==5){ g=texture(tGur,uv*0.7); alb*=0.96+0.08*g.r; bmp=0.02; }
  else if(m==6){ met=1.0; g=texture(tGur,uv*1.1); alb*=0.86+0.26*g.r; bmp=0.06; sar=0.0; }
  else if(m==8){ g=texture(tGur,uv*1.2+vW.xz*0.2); alb*=0.84+0.30*g.g; sar=0.55; gec=0.60; }
  else if(m==9){ sar=0.50; kad=0.22; }
  else if(m==10){ isi=1.0; }
  else if(m==11){ isi=uHava.y; }
  else if(m==14){ g=texture(tGur,uv*0.8+vW.xz*0.31); alb*=0.965+0.06*g.r; sar=0.42; kad=0.10; }
  else if(m==26){ vec2 q=vM.xz*2.6; vec2 r=vec2(1.0,1.7320508); vec2 a=q-r*floor(q/r)-r*0.5, b0=q-r*0.5; vec2 b=b0-r*floor(b0/r)-r*0.5; vec2 z=dot(a,a)<dot(b,b)?a:b; z=abs(z); float e=0.5-max(z.x,dot(z,vec2(0.5,0.8660254))); float cz=smoothstep(0.02,0.10,e); alb*=mix(1.28,0.86,cz); g=texture(tGur,uv*0.5); alb*=0.88+0.22*g.r; sar=0.42; bmp=0.05; }
  N=normalize(N+(T1*((g.r-0.5)*0.4+(h.r-0.5)*0.6)+T2*((g.g-0.5)*0.4+(h.g-0.5)*0.6))*bmp);
  vec3 L=uGunY; float nl=dot(N,L); float gol=golge(vW,normalize(vN)); float d=doy((nl+sar)/(1.0+sar))*gol; float nv=max(dot(N,V),0.0); float f=1.0-nv; vec3 gun=uGun*bulut(vW);
  vec3 ort=mix(uYer,uGok,N.y*0.5+0.5)*mix(0.32,1.0,ao); if(uHava.y>0.0) ort+=fenerler(vW,N)*mix(0.45,1.0,ao); vec3 c=alb*(gun*d+ort)*(1.0-met*0.80);
  c+=alb*mix(alb,vec3(1.0,1.0,1.0),0.35)*gun*gec*doy(0.35-nl*0.6)*mix(0.35,1.0,gol)*0.70;
  vec3 H=normalize(L+V); float nh=max(dot(N,H),0.0); c+=gun*pow(nh,mix(10.0,420.0,par*par))*mix(0.02,1.3,par*par)*max(nl,0.0)*gol*mix(vec3(1.0,1.0,1.0),alb*1.5,met);
  float fr=mix(0.04,1.0,pow(f,5.0)); vec3 Rr=reflect(-V,N); vec3 o=ortam(Rr,mix(0.75,0.0,par)); c+=o*mix(vec3(fr,fr,fr)*par*1.10,alb*(0.85+0.6*fr),met)*mix(0.40,1.0,ao);
  c+=alb*f*f*kad*(uGok+gun*0.35)*ao*1.1; c=mix(c,alb*(m==11?vec3(2.6,1.7,0.7):vec3(2.4,2.4,2.4)),isi);
  cikti=vec4(c,1.0);
}
