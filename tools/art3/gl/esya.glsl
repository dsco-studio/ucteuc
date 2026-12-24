uniform vec4 uTon, uKap; uniform sampler2D tEs; in vec3 vW, vN, vM, vNo; in vec4 vC, vE; out vec4 cikti;
void main(){
  vec4 t=texture(tEs,vec2(vM.x+0.5,vM.z+0.5)); if(t.a<0.02) discard; vec3 alb=kareT(t.rgb); vec3 N=normalize(vN), V=normalize(uGoz-vW), L=uGunY; float nl=dot(N,L); float gol=golge(vW,vec3(0.0,1.0,0.0)); float d=doy((nl+0.35)/1.35)*gol; float f=1.0-max(dot(N,V),0.0);
   vec3 c=alb*(vec3(dot(uGun,vec3(0.34)))*mix(vec3(1.0),vec3(1.06,1.0,0.90),0.6)*d*1.16+vec3(dot(uGok,vec3(0.34)))*0.92); vec3 H=normalize(L+V); float nh=max(dot(N,H),0.0); c+=uGun*pow(nh,120.0)*0.70*gol; float fr=0.04+0.96*pow(f,5.0); c+=ortam(reflect(-V,N),0.22)*fr*0.30;
  if(uKap.x>0.0){ float l=dot(c,vec3(0.3,0.55,0.15)); c=mix(c,vec3(l)*vec3(0.62,0.72,0.95),0.45*uKap.x)*mix(1.0,0.50,uKap.x); }
  cikti=vec4(c,t.a*(1.0-uKap.w));
}
