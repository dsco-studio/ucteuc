// kavanozdaki bal: seviye uBal.x (dunya y), yuzey dalgasi, kabarcik, arkadan aydinlanan kehribar
//KOSE{
uniform vec4 uBal;
void sekil(inout vec3 p, inout vec3 n, vec4 c, vec4 e){ float a=uBal.y*p.x*0.9+sin(uZaman*2.1+p.x*3.0+p.z*2.0)*0.012; float s=uBal.x+a; if(p.y>s-0.0005){ p.y=s; n=normalize(vec3(-uBal.y*0.9,1.0,0.0)); } }
//KOSE}
uniform vec4 uTon, uBal; in vec3 vW, vN, vM, vNo; in vec4 vC, vE; out vec4 cikti;
void main(){ vec3 N=normalize(vN), V=normalize(uGoz-vW), L=uGunY; float ust=smoothstep(0.80,0.97,vNo.y); vec4 g=texture(tGur,vW.xy*0.45+vec2(0.0,-uZaman*0.012)); vec4 h=texture(tGur,vW.xy*1.5+vec2(0.13,-uZaman*0.03)); float nv=max(dot(N,V),0.0); float der=clamp((uBal.x-vM.y)/1.6,0.0,1.0); vec3 c=mix(vec3(0.95,0.36,0.008),vec3(0.55,0.125,0.001),der*0.90+0.12*(g.r-0.5)); float ark=smoothstep(-0.4,0.9,dot(N,normalize(vec3(-L.x,0.2,-0.4)))); c=mix(c,vec3(1.0,0.50,0.030),ark*0.50); c+=vec3(1.0,0.42,0.03)*pow(1.0-nv,2.0)*0.30; float kb=smoothstep(0.87,0.90,h.b); c+=vec3(0.60,0.38,0.10)*kb*0.45*(1.0-ust); c=mix(c,vec3(1.0,0.58,0.07),ust*0.80); c*=dot(uGun,vec3(0.33,0.33,0.33))*0.72+0.36; vec3 H=normalize(L+V); c+=uGun*pow(max(dot(N,H),0.0),160.0)*1.2; c+=ortam(reflect(-V,N),0.08)*(0.03+0.45*pow(1.0-nv,4.0)); cikti=vec4(c,1.0); }
