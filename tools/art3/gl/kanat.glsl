//KOSE{
uniform vec4 uKan;
void don_(inout vec2 v, float a){ float c=cos(a), s=sin(a); v=vec2(v.x*c-v.y*s,v.x*s+v.y*c); }
void sekil(inout vec3 p, inout vec3 n, vec4 c, vec4 e){ float k=floor(e.y*15.9375+0.5); float ust=1.0-step(13.5,k); float sx=sign(p.x); vec3 o=vec3(0.34*sx,mix(0.86,1.02,ust),0.42); vec3 q=p-o; float a=mix(uKan.y,uKan.x,ust)*sx; don_(q.xy,a); don_(n.xy,a); float b=uKan.z*sx; don_(q.xz,b); don_(n.xz,b); p=q+o; }
//KOSE}
uniform vec4 uTon, uKan; in vec3 vW, vN, vM, vNo; in vec4 vC, vE; out vec4 cikti;
void main(){ vec3 N=normalize(vN), V=normalize(uGoz-vW); float nv=abs(dot(N,V)); float r=vC.a; vec4 g=texture(tGur,vM.xy*0.23+vec2(0.1,0.3)); float dm=smoothstep(0.045,0.0,abs(g.r-0.50))*0.5; vec3 c=mix(vec3(0.34,0.66,1.0),vec3(0.90,0.97,1.0),0.20+0.80*r*r); vec3 gun=uGun; c*=gun*0.52+uGok*0.60; if(uHava.y>0.0) c+=fenerler(vW,vec3(0.0,1.0,0.0))*0.35;
 vec3 H=normalize(uGunY+V); c+=gun*pow(abs(dot(N,H)),70.0)*0.8; c+=ortam(reflect(-V,N),0.1)*0.10; float kn=smoothstep(0.80,1.0,r); float a=0.46+0.34*kn+dm*0.14+0.20*pow(1.0-nv,2.0); c=mix(c,c*vec3(0.62,0.82,1.0),uKan.w); a=mix(a,min(1.0,a*1.25+0.10*kn),uKan.w); cikti=vec4(c*mix(1.0,0.86,dm*0.6),a*uTon.a); }
