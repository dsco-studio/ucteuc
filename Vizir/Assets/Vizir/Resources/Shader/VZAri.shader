// URETILDI: tools/art3/cevir_vz.py
Shader "VZ/Ari"
{
    Properties { uTon ("Ton", Color) = (1,1,1,1) uBas ("uBas", Vector) = (0,0,0,0) uKol ("uKol", Vector) = (0,0,0,0) uYuz ("uYuz", Vector) = (0,0,0,0) uGov ("uGov", Vector) = (0,0,0,0) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "VZOrtak.hlsl"
        CBUFFER_START(UnityPerMaterial) float4 uTon; float4 uBas; float4 uKol; float4 uYuz; float4 uGov; CBUFFER_END
        
        

void don_(inout float2 v, float a){ float c=cos(a), s=sin(a); v=float2(v.x*c-v.y*s,v.x*s+v.y*c); }
void sekil(inout float3 p, inout float3 n, float4 c, float4 e){
  float k=floor(e.y*15.9375+0.5); float3 km=float3(0.0,2.02,0.0);
  if(k>3.5&&k<4.5){ p.y=2.02+(p.y-2.02)*(1.0-0.94*uYuz.y); p=lerp(p,km,uYuz.x); }
  if(k>4.5&&k<5.5) p=lerp(km,p,uYuz.x);
  if(k>5.5&&k<6.5) p=lerp(p,km,uYuz.z);
  if(k>6.5&&k<7.5) p=lerp(km,p,uYuz.z);
  if(k>7.5&&k<8.5){ float h=max(p.y-2.75,0.0); p.x+=sin(uZaman*5.3+p.x*2.0)*0.10*h*uBas.w; p.z+=cos(uZaman*4.1+p.x)*0.14*h*uBas.w; }
  if(k>0.5&&k<8.5&&!(k>1.5&&k<3.5)){ float3 q=p-float3(0.0,1.25,0.0); don_(q.yz,uBas.x); don_(n.yz,uBas.x); don_(q.xy,uBas.z); don_(n.xy,uBas.z); don_(q.xz,uBas.y); don_(n.xz,uBas.y); p=q+float3(0.0,1.25,0.0); }
  if(k>1.5&&k<2.5){ float2 q=p.xy-float2(-0.46,0.98); don_(q,uKol.x); don_(n.xy,uKol.x); p.xy=q+float2(-0.46,0.98); }
  if(k>2.5&&k<3.5){ float2 q=p.yz-float2(0.98,-0.05); don_(q,uKol.y); don_(n.yz,uKol.y); p.yz=q+float2(0.98,-0.05); }
  if(k>8.5&&k<9.5){ float2 q=p.yz-float2(0.20,0.0); don_(q,uKol.z*sign(p.x)+uKol.w); don_(n.yz,uKol.z*sign(p.x)+uKol.w); p.yz=q+float2(0.20,0.0); }
  if(k>9.5&&k<10.5){ float h=max(p.x-0.40,0.0); p.y+=sin(uZaman*6.0+p.x*4.0)*0.13*h; p.z+=cos(uZaman*4.7+p.x*3.0)*0.22*h; }
  p.y*=uGov.x; p.xz*=uGov.y;
}

        float3 yerles(float3 w, float4 e){ return w; }
        ENDHLSL
        Pass
        {
            Name "Ileri" Tags { "LightMode"="UniversalForward" } Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            
            V2F vert(Giris i) { float3 p=i.p, n=i.n; sekil(p,n,i.c,i.e); return koseler(i,p,n,yerles(TransformObjectToWorld(p),i.e)); }
            float4 frag(V2F gir) : SV_Target { float4 cikti;
  int m=int(gir.vE.w*255.0+0.5); float3 alb=kare(gir.vC.rgb)*lerp(float3(1.0,1.0,1.0),kareT(uTon.rgb),gir.vC.a); float ao=gir.vE.x, par=gir.vE.z; float3 an=abs(gir.vNo); float2 uv; float3 T1,T2;
  if(an.y>max(an.x,an.z)){ uv=gir.vM.xz; T1=float3(1.0,0.0,0.0); T2=float3(0.0,0.0,1.0); } else if(an.x>an.z){ uv=gir.vM.zy; T1=float3(0.0,0.0,1.0); T2=float3(0.0,1.0,0.0); } else { uv=gir.vM.xy; T1=float3(1.0,0.0,0.0); T2=float3(0.0,1.0,0.0); }
  float3 N=normalize(gir.vN), V=normalize(uGoz-gir.vW); N-=V*min(dot(N,V),0.0)*2.0; float met=0.0, bmp=0.0, sar=0.30, kad=0.0, isi=0.0, gec=0.0; float4 g=float4(0.5,0.5,0.5,0.5), h=g;
  if(m==1){ g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*0.55+gir.vW.xz*0.13); h=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*1.9+0.2); alb*=0.82+0.20*g.r+0.16*h.g; bmp=0.30; }
  else if(m==2||m==3||m==13){ float2 q=m==2?float2(gir.vM.x,gir.vM.y+gir.vM.z):m==3?float2(gir.vM.y,gir.vM.x+gir.vM.z):float2(gir.vM.z,gir.vM.x+gir.vM.y); g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, q*float2(0.06,0.80)); h=SAMPLE_TEXTURE2D(tGur, sampler_tGur, q*float2(0.16,2.7)+0.3); alb*=0.74+0.36*g.r+0.18*h.g; bmp=0.14; }
  else if(m==4){ g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*2.2); h=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*0.4); alb*=0.86+0.16*g.r+0.10*h.g; kad=0.55; sar=0.45; bmp=0.12; }
  else if(m==5){ g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*0.7); alb*=0.96+0.08*g.r; bmp=0.02; }
  else if(m==6){ met=1.0; g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*1.1); alb*=0.86+0.26*g.r; bmp=0.06; sar=0.0; }
  else if(m==8){ g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*1.2+gir.vW.xz*0.2); alb*=0.84+0.30*g.g; sar=0.55; gec=0.60; }
  else if(m==9){ sar=0.50; kad=0.22; }
  else if(m==10){ isi=1.0; }
  else if(m==11){ isi=uHava.y; }
  else if(m==14){ g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*0.8+gir.vW.xz*0.31); alb*=0.965+0.06*g.r; sar=0.42; kad=0.10; }
  else if(m==26){ float2 q=gir.vM.xz*2.6; float2 r=float2(1.0,1.7320508); float2 a=q-r*floor(q/r)-r*0.5, b0=q-r*0.5; float2 b=b0-r*floor(b0/r)-r*0.5; float2 z=dot(a,a)<dot(b,b)?a:b; z=abs(z); float e=0.5-max(z.x,dot(z,float2(0.5,0.8660254))); float cz=smoothstep(0.02,0.10,e); alb*=lerp(1.28,0.86,cz); g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*0.5); alb*=0.88+0.22*g.r; sar=0.42; bmp=0.05; }
  N=normalize(N+(T1*((g.r-0.5)*0.4+(h.r-0.5)*0.6)+T2*((g.g-0.5)*0.4+(h.g-0.5)*0.6))*bmp);
  float3 L=uGunY; float nl=dot(N,L); float gol=golge(gir.vW,normalize(gir.vN)); float d=doy((nl+sar)/(1.0+sar))*gol; float nv=max(dot(N,V),0.0); float f=1.0-nv; float3 gun=uGun*bulut(gir.vW);
  float3 ort=lerp(uYer,uGok,N.y*0.5+0.5)*lerp(0.32,1.0,ao); if(uHava.y>0.0) ort+=fenerler(gir.vW,N)*lerp(0.45,1.0,ao); float3 c=alb*(gun*d+ort)*(1.0-met*0.80);
  c+=alb*lerp(alb,float3(1.0,1.0,1.0),0.35)*gun*gec*doy(0.35-nl*0.6)*lerp(0.35,1.0,gol)*0.70;
  float3 H=normalize(L+V); float nh=max(dot(N,H),0.0); c+=gun*gpow(nh,lerp(10.0,420.0,par*par))*lerp(0.02,1.3,par*par)*max(nl,0.0)*gol*lerp(float3(1.0,1.0,1.0),alb*1.5,met);
  float fr=lerp(0.04,1.0,gpow(f,5.0)); float3 Rr=reflect(-V,N); float3 o=ortam(Rr,lerp(0.75,0.0,par)); c+=o*lerp(float3(fr,fr,fr)*par*1.10,alb*(0.85+0.6*fr),met)*lerp(0.40,1.0,ao);
  c+=alb*f*f*kad*(uGok+gun*0.35)*ao*1.1; c=lerp(c,alb*(m==11?float3(2.6,1.7,0.7):float3(2.4,2.4,2.4)),isi);
  cikti=float4(c,1.0);
 cikti.rgb=sis(cikti.rgb,gir.vW); return float4(bitir(cikti.rgb),1.0); }
            ENDHLSL
        }
        Pass
        {
            Name "Golge" Tags { "LightMode"="ShadowCaster" } ZWrite On ZTest LEqual ColorMask 0 Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct G2 { float4 h : SV_POSITION; };
            G2 vert(Giris i) { G2 o; float3 p=i.p, n=i.n; sekil(p,n,i.c,i.e); o.h=golgeYer(yerles(TransformObjectToWorld(p),i.e),TransformObjectToWorldNormal(n)); return o; }
            half4 frag(G2 i) : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
