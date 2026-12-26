// URETILDI: tools/art3/cevir_mg.py
Shader "MG/Nesne"
{
    Properties { _Ton ("Ton", Color) = (1,1,1,1) _Ek ("Ek: karart, isi, beyaz, -", Vector) = (0,0,0,0)  }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "MGOrtak.hlsl"
        
        UNITY_INSTANCING_BUFFER_START(MGEk)
            UNITY_DEFINE_INSTANCED_PROP(float4, _Ton)
            UNITY_DEFINE_INSTANCED_PROP(float4, _Ek)
        UNITY_INSTANCING_BUFFER_END(MGEk)
        
        ENDHLSL
        Pass
        {
            Name "Ileri" Tags { "LightMode"="UniversalForward" } Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_instancing
            V2F vert(Giris i) { UNITY_SETUP_INSTANCE_ID(i); return koseler(i,TransformObjectToWorld(i.p),UNITY_ACCESS_INSTANCED_PROP(MGEk,_Ton),UNITY_ACCESS_INSTANCED_PROP(MGEk,_Ek)); }
            float4 frag(V2F gir) : SV_Target { float4 cikti;
  float mk=gir.vE.w*255.0+0.5; float dk=step(64.0,mk); float m=floor(mk-dk*64.0); float4 tx=lerp(float4(1.0,1.0,1.0,1.0),SAMPLE_TEXTURE2D(tAtlas, sampler_tAtlas, gir.vU),dk);
  float3 alb=kare(gir.vC.rgb)*kareT(tx.rgb)*lerp(float3(1.0,1.0,1.0),kareT(gir.ton.rgb),gir.vC.a*tx.a); float ao=gir.vE.x, par=gir.vE.z;
  float3 an=abs(gir.vNo); float ty=step(max(an.x,an.z),an.y), tx1=step(an.z,an.x)*(1.0-ty); float2 uv=lerp(lerp(gir.vM.xy,gir.vM.zy,tx1),gir.vM.xz,ty); float3 T1=lerp(lerp(float3(1.0,0.0,0.0),float3(0.0,0.0,1.0),tx1),float3(1.0,0.0,0.0),ty), T2=lerp(float3(0.0,1.0,0.0),float3(0.0,0.0,1.0),ty);
  float3 N=normalize(gir.vN), V=normalize(uGoz-gir.vW); float met=0.0, bmp=0.0, sar=0.26, kad=0.0, isi=0.0, gec=0.0; float4 g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*0.9), h=SAMPLE_TEXTURE2D(tGur, sampler_tGur, uv*2.6+0.3);
  if(m<0.5){ }
  else if(m<1.5){ alb*=0.93+0.10*h.g+0.05*g.r; bmp=0.16; sar=0.45; kad=0.34; }
  else if(m<2.5){ alb*=0.84+0.22*h.g+0.12*g.r; bmp=0.42; sar=0.60; kad=0.62; }
  else if(m<3.5){ float2 q=float2(gir.vM.z+gir.vM.y*0.7,gir.vM.x+gir.vM.y*0.4); float4 a=SAMPLE_TEXTURE2D(tGur, sampler_tGur, q*float2(0.07,0.72)), b=SAMPLE_TEXTURE2D(tGur, sampler_tGur, q*float2(0.16,2.6)+0.3); alb*=0.78+0.30*a.r+0.16*b.g; g=a; h=b; bmp=0.10; }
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
  float3 L=uGunY; float nl=dot(N,L); float gol=golge(gir.vW,normalize(gir.vN)); float yg=yigin(gir.vW,normalize(gir.vN)); float d=doy((nl+sar)/(1.0+sar)); d=d*lerp(gol,1.0,0.0); float nv=max(dot(N,V),0.0); float f=1.0-nv;
  float a=lerp(0.30,1.0,ao)*yg; float3 gunl=uGun+cerez(gir.vW)*max(N.y,0.0);
  float3 ort=lerp(uYer,uGok,N.y*0.5+0.5); float3 dolu=alb*lerp(alb*1.15+0.05,float3(1.0,1.0,1.0),0.55+0.45*a);
  float3 c=alb*gunl*d*lerp(1.0,a,0.45)*(1.0-met*0.75)+dolu*ort*a*(1.0-met*0.70);
  c+=alb*float3(0.75,1.0,0.35)*uGun*gec*doy(0.35-nl*0.5)*0.5;
  float3 H=normalize(L+V); float nh=max(dot(N,H),0.0); c+=uGun*gpow(nh,lerp(12.0,480.0,par*par))*lerp(0.015,1.25,par*par)*max(nl,0.0)*gol*lerp(float3(1.0,1.0,1.0),alb*1.6,met);
  float fr=lerp(0.045,1.0,gpow(f,5.0)); float3 Rr=reflect(-V,N); float3 o=ortam(Rr,lerp(0.72,0.0,par)); c+=o*lerp(float3(fr,fr,fr)*par*1.25,alb*(0.90+0.6*fr),met)*lerp(0.35,1.0,a);
  c+=alb*kare(f)*kad*(uGok*0.9+uGun*0.30)*a*1.2;
  c=lerp(c,alb*2.2,isi);
  c=lerp(c,c*float3(0.56,0.55,0.66),gir.ek.x); c+=(alb*0.55+0.10)*gir.ek.y; c=lerp(c,float3(1.0,1.0,1.0),gir.ek.z);
  cikti=float4(c,1.0);
 return float4(bitir(cikti.rgb),1.0); }
            ENDHLSL
        }
        Pass
        {
            Name "Golge" Tags { "LightMode"="ShadowCaster" } ZWrite On ZTest LEqual ColorMask 0 Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            struct G2 { float4 h : SV_POSITION; };
            G2 vert(Giris i) { UNITY_SETUP_INSTANCE_ID(i); G2 o; float3 w=TransformObjectToWorld(i.p); o.h=golgeYer(w,TransformObjectToWorldNormal(i.n.xyz)); return o; }
            half4 frag(G2 i) : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
