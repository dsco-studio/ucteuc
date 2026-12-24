uniform vec4 uTon; in vec3 vW, vN, vM, vNo; in vec4 vC, vE; out vec4 cikti;
void main(){
  int m=int(vE.w*255.0+0.5); vec3 alb=kare(vC.rgb)*mix(vec3(1.0,1.0,1.0),kareT(uTon.rgb),vC.a); float ao=vE.x, par=vE.z; vec3 an=abs(vNo); vec2 uv; vec3 T1,T2;
  if(an.y>max(an.x,an.z)){ uv=vM.xz; T1=vec3(1.0,0.0,0.0); T2=vec3(0.0,0.0,1.0); } else if(an.x>an.z){ uv=vM.zy; T1=vec3(0.0,0.0,1.0); T2=vec3(0.0,1.0,0.0); } else { uv=vM.xy; T1=vec3(1.0,0.0,0.0); T2=vec3(0.0,1.0,0.0); }
  vec3 N=normalize(vN), V=normalize(uGoz-vW); float met=0.0, bmp=0.0, sar=0.30, kad=0.0, isi=0.0; vec4 g=vec4(0.5,0.5,0.5,0.5), h=g;
  if(m==1){ g=texture(tGur,uv*0.55+vW.xz*0.13); h=texture(tGur,uv*1.9+0.2); alb*=0.82+0.20*g.r+0.16*h.g; bmp=0.30; }
  else if(m==2||m==3||m==13){ vec2 q=m==2?vec2(vM.x,vM.y+vM.z):m==3?vec2(vM.y,vM.x+vM.z):vec2(vM.z,vM.x+vM.y); g=texture(tGur,q*vec2(0.06,0.80)); h=texture(tGur,q*vec2(0.16,2.7)+0.3); alb*=0.74+0.36*g.r+0.18*h.g; bmp=0.14; }
  else if(m==4){ g=texture(tGur,uv*2.2); h=texture(tGur,uv*0.4); alb*=0.86+0.16*g.r+0.10*h.g; kad=0.55; sar=0.45; bmp=0.12; }
  else if(m==5){ g=texture(tGur,uv*0.7); alb*=0.96+0.08*g.r; bmp=0.02; }
  else if(m==6){ met=1.0; g=texture(tGur,uv*1.1); alb*=0.86+0.26*g.r; bmp=0.06; sar=0.0; }
  else if(m==8){ g=texture(tGur,uv*1.2+vW.xz*0.2); alb*=0.80+0.34*g.g; sar=0.60; }
  else if(m==9){ sar=0.50; kad=0.22; }
  else if(m==10){ isi=1.0; }
  else if(m==14){ g=texture(tGur,uv*0.8+vW.xz*0.31); alb*=0.965+0.06*g.r; sar=0.42; kad=0.10; }
  N=normalize(N+(T1*((g.r-0.5)*0.4+(h.r-0.5)*0.6)+T2*((g.g-0.5)*0.4+(h.g-0.5)*0.6))*bmp);
  vec3 L=uGunY; float nl=dot(N,L); float gol=golge(vW,normalize(vN)); float d=doy((nl+sar)/(1.0+sar))*gol; float nv=max(dot(N,V),0.0); float f=1.0-nv;
  vec3 gunl=uGun+cerez(vW)*(3.0*max(N.y,0.0));
  vec3 ort=mix(uYer,uGok,N.y*0.5+0.5)*mix(0.32,1.0,ao); vec3 c=alb*(gunl*d+ort)*(1.0-met*0.80);
  vec3 H=normalize(L+V); float nh=max(dot(N,H),0.0); c+=uGun*pow(nh,mix(10.0,420.0,par*par))*(mix(0.02,1.3,par*par)*max(nl,0.0)*gol)*mix(vec3(1.0,1.0,1.0),alb*1.5,met);
  float fr=mix(0.04,1.0,pow(f,5.0)); vec3 Rr=reflect(-V,N); vec3 o=ortam(Rr,mix(0.75,0.0,par)); c+=o*mix(vec3(fr,fr,fr)*(par*1.10),alb*(0.85+0.6*fr),met)*mix(0.40,1.0,ao);
  c+=alb*(f*f*kad*ao*1.1)*(uGok+uGun*0.35); c=mix(c,alb*2.4,isi);
  cikti=vec4(c,1.0);
}
