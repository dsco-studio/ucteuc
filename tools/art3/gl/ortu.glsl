uniform vec4 uTon, uO1, uO2, uO3, uO4, uOl; uniform sampler2D tLale, tDam; in vec3 vW, vN, vM, vNo; in vec4 vC, vE; out vec4 cikti;
// Sergi ortusu. vM.xz -0.5..0.5; uOl: x en, y boy (ekranda gorunen), z kenar seridinin genisligi, w motif dokusunun mip duzeyi.
// uO1 zemin (w desen gucu), uO2 kenar seridi, uO3 lale, uO4 altin cizgi. Dizi ve dongu yok.
void main(){
  vec2 p=vec2(vM.x*uOl.x,vM.z*uOl.y); vec2 e=uOl.xy*0.5-abs(p); float s=uOl.z, en=min(e.x,e.y), w=0.012;
  float bant=smoothstep(-w,w,s-en);
  // kenar boyunca tam sayida lale; kosede gul. Yerel konum: x kenar boyunca, y disaridan iceri
  vec2 uz=max(uOl.xy-2.0*s,vec2(0.1,0.1)); float yanda=step(e.x,e.y); float boy=mix(uz.x,uz.y,yanda), t=mix(p.x,p.y,yanda); float n=max(1.0,floor(boy/(s*1.12)+0.5)); float h=(t/boy+0.5)*n; float kose=step(max(e.x,e.y),s);
  vec2 q=mix(vec2(fract(h),en/s),e/s,kose); q=(q-0.5)*mix(1.42,1.12,kose)+0.5; float ic=step(0.0,q.x)*step(q.x,1.0)*step(0.0,q.y)*step(q.y,1.0); float m=textureLod(tLale,vec2(q.x*0.5+0.5*kose,q.y),uOl.w).r*ic*bant;
  float d=texture(tDam,p*0.27+0.13).r;
  float c1=1.0-smoothstep(-w,w,abs(en-s*0.10)-s*0.030), c2=1.0-smoothstep(-w,w,abs(en-s*1.03)-s*0.045), c3=1.0-smoothstep(-w,w,abs(en-s*1.42)-s*0.020);
  float fe=mod(floor(h)+kose,2.0);
  vec3 alb=mix(kareT(uO1.rgb)*(1.0+(d-0.30)*uO1.w),kareT(uO2.rgb)*(0.94+0.12*d),bant); alb=mix(alb,mix(kareT(uO3.rgb),kareT(uO4.rgb),fe*0.75),m); alb=mix(alb,kareT(uO4.rgb),max(max(c1,c2),c3*0.85));
  vec4 g=texture(tGur,vW.xz*1.7); vec4 z4=texture(tGur,vW.xz*0.22); alb*=0.84+0.18*g.r+0.12*z4.g;
  vec3 N=normalize(normalize(vN)+vec3(g.r-0.5,0.0,g.g-0.5)*0.22), V=normalize(uGoz-vW); float gol=golge(vW,normalize(vN)); float df=doy((dot(N,uGunY)+0.35)/1.35)*gol; float f=1.0-max(dot(N,V),0.0);
  vec3 z=cerez(vW); vec3 c=alb*((uGun+z*3.2)*df+mix(uYer,uGok,0.9)); c+=alb*(f*f*0.6)*uGok; c+=z*(0.10*gol); cikti=vec4(c,1.0);
}
