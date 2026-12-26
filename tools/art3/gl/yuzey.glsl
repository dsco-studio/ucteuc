uniform vec4 uTon, uEk, uYz, uYo; uniform sampler2D tYuz; in vec3 vW, vN, vM, vNo; in vec4 vC, vE; in vec2 vU; out vec4 cikti;
void main(){
  vec2 u=mix(vM.xz,vM.xy,uYo.w)*uYz.xy+uYz.zw; vec4 tx=texture(tYuz,u); vec4 g=texture(tGur,vM.xz*0.23), h=texture(tGur,vM.xz*1.9+vM.xy*0.7);
  vec3 alb=kareT(tx.rgb)*mix(vec3(1.0,1.0,1.0),kareT(uTon.rgb),tx.a); alb*=0.94+0.10*g.g+0.05*(h.r-0.5)*(1.0+uYo.y*3.0);
  vec3 N=normalize(vN+vec3(h.r-0.5,0.0,h.g-0.5)*(0.05+uYo.y*0.45)), V=normalize(uGoz-vW), L=uGunY; float gol=golge(vW,normalize(vN)); float yg=mix(1.0,yigin(vW,vec3(0.0,0.0,0.0)),uYo.z); float a=vE.x*yg;
  float d=doy((dot(N,L)+uYo.y*0.35)/(1.0+uYo.y*0.35))*gol; float f=1.0-max(dot(N,V),0.0);
  vec3 c=alb*(uGun+cerez(vW))*d*mix(1.0,a,0.35)+alb*mix(alb*1.1+0.05,vec3(1.0,1.0,1.0),0.5+0.5*a)*mix(uYer,uGok,N.y*0.5+0.5)*mix(0.28,1.0,a);
  vec3 H=normalize(L+V); c+=uGun*pow(max(dot(N,H),0.0),mix(14.0,180.0,uYo.x))*uYo.x*0.34*gol; float fr=mix(0.04,1.0,pow(f,5.0)); c+=ortam(reflect(-V,N),mix(0.7,0.12,uYo.x))*fr*uYo.x*1.1*a; c+=alb*f*f*uYo.y*0.55*uGok*a;
  cikti=vec4(c,1.0);
}
