//KOSE{
uniform vec4 uT, uD;
void sekil(inout vec3 p, inout vec3 n, vec4 c, vec4 e){ if(e.y>0.5){ float r=length(p.xz); float s=1.0-smoothstep(0.0,0.40,r); p.y+=uT.w*(0.030+0.034*s)*(1.0-uD.x)+uD.x*0.020; } }
//KOSE}
// petek gozu: duvar balmumu; kapak bos / bal / muhurlu. uT: kapak rengi + bal doluluk, uD: muhur, isilti, karartma, -
uniform vec4 uT, uD; in vec3 vW, vN, vM, vNo; in vec4 vC, vE; out vec4 cikti;
float altc(vec2 q){ q=abs(q); return max(q.x,dot(q,vec2(0.5,0.8660254))); }
void main(){
  float kap=step(0.5,vE.y); vec2 q=vM.xz; float r=altc(q), ao=vE.x; vec3 N=normalize(vN), V=normalize(uGoz-vW), L=uGunY; vec4 g=texture(tGur,vW.xz*0.62), h=texture(tGur,q*0.9+vW.xz*0.21), k2=texture(tGur,q*0.26+vW.xz*0.13);
  float gol=golge(vW,N); vec3 gun=uGun*bulut(vW); vec3 fe=vec3(0.0,0.0,0.0); if(uHava.y>0.0) fe=fenerler(vW,N);
  vec3 alb, c; float par;
  // bal: ortadan disa yayilir
  float dol=uT.w*(1.0-uD.x)*kap; float e=length(q)/0.45+(k2.r-0.5)*0.55*(1.0-dol); float bal=dol<=0.0?0.0:smoothstep(dol*1.35,dol*1.35-0.16,e);
  // muhur: yedi kucuk kabarik altigen
  float muh=uD.x*kap, ic=0.0; vec2 ge=vec2(0.0,0.0); if(muh>0.0){ vec2 p=q/0.245; vec2 s=vec2(1.0,1.7320508); vec2 a=p-s*floor(p/s+0.5), b1=p-s*0.5; vec2 b=b1-s*floor(b1/s+0.5); vec2 z=dot(a,a)<dot(b,b)?a:b; vec2 mr=p-z; float d=0.5-altc(z); float var=step(dot(mr,mr),1.2); ic=smoothstep(0.045,0.10,d)*var; float ke=smoothstep(0.02,0.06,d)*(1.0-smoothstep(0.08,0.15,d))*var; vec2 yo=abs(z.x)>dot(abs(z),vec2(0.5,0.8660254))?vec2(sign(z.x),0.0):sign(z+1e-5)*vec2(0.5,0.8660254); ge=yo*ke; }
  alb=mix(kare(vC.rgb)*(0.94+0.12*g.r),kareT(uT.rgb)*(0.955+0.07*g.g),kap); alb=mix(alb,alb*vec3(1.0,0.80,0.46),kap*smoothstep(0.335,0.425,r)*0.75*(1.0-0.65*uD.y));
  vec3 mr2=mix(kare(vec3(0.80,0.55,0.22)),kare(vec3(0.95,0.72,0.36)),ic)*(0.90+0.20*g.r); alb=mix(alb,mr2,muh); par=mix(0.55,0.46,kap);
  N=normalize(N+vec3((g.r-0.5)*0.05-ge.x*-0.75*muh,0.0,(g.g-0.5)*0.05-ge.y*-0.75*muh));
  float nl=dot(N,L), nv=max(dot(N,V),0.0); float d=doy((nl+0.42)/1.42)*mix(0.12,1.0,gol); vec3 ort=mix(uYer,uGok,N.y*0.5+0.5)*mix(0.45,1.0,ao)+fe; c=alb*(gun*d+ort);
  c+=alb*alb*vec3(1.0,0.62,0.22)*gun*(1.0-kap)*0.30*(1.0-0.5*gol);              // duvarda mum isildamasi
  vec3 H=normalize(L+V); float nh=max(dot(N,H),0.0); c+=gun*(pow(nh,70.0)*0.30+pow(nh,14.0)*0.05)*gol*(0.35+par); c+=ortam(reflect(-V,N),0.30)*(0.035+0.5*pow(1.0-nv,5.0))*par;
  if(bal>0.0){ vec2 y=normalize(vec2(-L.x,-L.z)+1e-4); float icb=smoothstep(-0.70,0.80,dot(q,y)*1.5+0.05); vec3 B=mix(vec3(0.66,0.205,0.004),vec3(1.0,0.42,0.016),smoothstep(0.0,0.60,icb+0.12*(h.g-0.5))); B=mix(B,vec3(1.0,0.68,0.13),smoothstep(0.45,1.0,icb)*0.85); B*=mix(0.70,1.0,smoothstep(0.44,0.26,r)); float kb=smoothstep(0.86,0.90,h.b)*smoothstep(0.36,0.2,r); B+=vec3(0.45,0.30,0.08)*kb*0.4;
    B*=mix(0.62,1.0,gol)*(dot(gun,vec3(0.33,0.33,0.33))*0.74+0.34*mix(1.0,0.55,uHava.y))+fe*0.55; float ken=smoothstep(0.0,0.22,bal)*(1.0-smoothstep(0.55,1.0,bal)); vec3 Nb=normalize(N+vec3(q.x,0.0,q.y)*0.9*smoothstep(0.25,0.42,r)); float nb=max(dot(Nb,H),0.0); B+=gun*(pow(nb,190.0)*1.7+pow(nb,26.0)*0.12)*gol+gun*ken*0.22; float nvb=max(dot(Nb,V),0.0); B+=ortam(reflect(-V,Nb),0.05)*(0.045+0.95*pow(1.0-nvb,4.0)); c=mix(c,B,bal); }
  c+=kareT(uT.rgb)*kap*uD.y*(0.16+0.10*sin(uZaman*5.0))*(1.0-bal)*(1.0-smoothstep(0.1,0.45,r)*0.5); c+=vec3(1.0,0.80,0.35)*(1.0-kap)*uD.y*0.16;
  float l=dot(c,vec3(0.3,0.55,0.15)); c=mix(c,vec3(l*0.66,l*0.70,l*0.80),uD.z*0.65)*mix(1.0,0.62,uD.z);
  cikti=vec4(c,1.0);
}
