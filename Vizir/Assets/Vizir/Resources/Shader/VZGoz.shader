// URETILDI: tools/art3/cevir_vz.py
Shader "VZ/Goz"
{
    Properties { uOlc ("goz boyu", Vector) = (1,0,0,0) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "VZOrtak.hlsl"
        CBUFFER_START(UnityPerMaterial) float4 uOlc; CBUFFER_END
        
        struct GirisG { float3 p : POSITION; float3 n : NORMAL; float4 c : COLOR; float4 e : TEXCOORD0; float4 t : TEXCOORD1; float4 d : TEXCOORD2; float2 l : TEXCOORD3; };
        struct V2G { float4 h : SV_POSITION; float3 vW : TEXCOORD0; float3 vN : TEXCOORD1; float2 vL : TEXCOORD2; float4 vC : COLOR0; float4 vE : TEXCOORD4; float4 vT : TEXCOORD5; float4 vD : TEXCOORD6; };
        float sekilY(float2 l, float4 uT, float4 uD){ float r=length(l); float s=1.0-smoothstep(0.0,0.40,r); return uT.w*(0.030+0.034*s)*(1.0-uD.x)+uD.x*0.020; }
        ENDHLSL
        Pass
        {
            Name "Ileri" Tags { "LightMode"="UniversalForward" } Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            float altc(float2 q){ q=abs(q); return max(q.x,dot(q,float2(0.5,0.8660254))); }
            V2G vert(GirisG i) { V2G o; float3 w=TransformObjectToWorld(i.p); w.y+=i.e.y>0.5?sekilY(i.l,i.t,i.d)*uOlc.x:0.0; o.vW=w; o.h=TransformWorldToHClip(w); o.vN=i.n; o.vL=i.l; o.vC=i.c; o.vE=i.e; o.vT=i.t; o.vD=i.d; return o; }
            float4 frag(V2G gir) : SV_Target { float4 cikti;
  float kap=step(0.5,gir.vE.y); float2 q=gir.vL; float r=altc(q), ao=gir.vE.x; float3 N=normalize(gir.vN), V=normalize(uGoz-gir.vW), L=uGunY; float4 g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, gir.vW.xz*0.62), h=SAMPLE_TEXTURE2D(tGur, sampler_tGur, q*0.9+gir.vW.xz*0.21), k2=SAMPLE_TEXTURE2D(tGur, sampler_tGur, q*0.26+gir.vW.xz*0.13);
  float gol=golge(gir.vW,N); float3 gun=uGun*bulut(gir.vW); float3 fe=float3(0.0,0.0,0.0); if(uHava.y>0.0) fe=fenerler(gir.vW,N);
  float3 alb, c; float par;
  
  float dol=gir.vT.w*(1.0-gir.vD.x)*kap; float e=length(q)/0.45+(k2.r-0.5)*0.55*(1.0-dol); float bal=dol<=0.0?0.0:smoothstep(dol*1.35,dol*1.35-0.16,e);
  
  float muh=gir.vD.x*kap, ic=0.0; float2 ge=float2(0.0,0.0); if(muh>0.0){ float2 p=q/0.245; float2 s=float2(1.0,1.7320508); float2 a=p-s*floor(p/s+0.5), b1=p-s*0.5; float2 b=b1-s*floor(b1/s+0.5); float2 z=dot(a,a)<dot(b,b)?a:b; float2 mr=p-z; float d=0.5-altc(z); float var=step(dot(mr,mr),1.2); ic=smoothstep(0.045,0.10,d)*var; float ke=smoothstep(0.02,0.06,d)*(1.0-smoothstep(0.08,0.15,d))*var; float2 yo=abs(z.x)>dot(abs(z),float2(0.5,0.8660254))?float2(sign(z.x),0.0):sign(z+1e-5)*float2(0.5,0.8660254); ge=yo*ke; }
  alb=lerp(kare(gir.vC.rgb)*(0.94+0.12*g.r),kareT(gir.vT.rgb)*(0.955+0.07*g.g),kap); alb=lerp(alb,alb*float3(1.0,0.80,0.46),kap*smoothstep(0.335,0.425,r)*0.75*(1.0-0.65*gir.vD.y));
  float3 mr2=lerp(kare(float3(0.80,0.55,0.22)),kare(float3(0.95,0.72,0.36)),ic)*(0.90+0.20*g.r); alb=lerp(alb,mr2,muh); par=lerp(0.55,0.46,kap);
  N=normalize(N+float3((g.r-0.5)*0.05-ge.x*-0.75*muh,0.0,(g.g-0.5)*0.05-ge.y*-0.75*muh));
  float nl=dot(N,L), nv=max(dot(N,V),0.0); float d=doy((nl+0.42)/1.42)*lerp(0.12,1.0,gol); float3 ort=lerp(uYer,uGok,N.y*0.5+0.5)*lerp(0.45,1.0,ao)+fe; c=alb*(gun*d+ort);
  c+=alb*alb*float3(1.0,0.62,0.22)*gun*(1.0-kap)*0.30*(1.0-0.5*gol);              
  float3 H=normalize(L+V); float nh=max(dot(N,H),0.0); c+=gun*(gpow(nh,70.0)*0.30+gpow(nh,14.0)*0.05)*gol*(0.35+par); c+=ortam(reflect(-V,N),0.30)*(0.035+0.5*gpow(1.0-nv,5.0))*par;
  if(bal>0.0){ float2 y=normalize(float2(-L.x,-L.z)+1e-4); float icb=smoothstep(-0.70,0.80,dot(q,y)*1.5+0.05); float3 B=lerp(float3(0.66,0.205,0.004),float3(1.0,0.42,0.016),smoothstep(0.0,0.60,icb+0.12*(h.g-0.5))); B=lerp(B,float3(1.0,0.68,0.13),smoothstep(0.45,1.0,icb)*0.85); B*=lerp(0.70,1.0,smoothstep(0.44,0.26,r)); float kb=smoothstep(0.86,0.90,h.b)*smoothstep(0.36,0.2,r); B+=float3(0.45,0.30,0.08)*kb*0.4;
    B*=lerp(0.62,1.0,gol)*(dot(gun,float3(0.33,0.33,0.33))*0.74+0.34*lerp(1.0,0.55,uHava.y))+fe*0.55; float ken=smoothstep(0.0,0.22,bal)*(1.0-smoothstep(0.55,1.0,bal)); float3 Nb=normalize(N+float3(q.x,0.0,q.y)*0.9*smoothstep(0.25,0.42,r)); float nb=max(dot(Nb,H),0.0); B+=gun*(gpow(nb,190.0)*1.7+gpow(nb,26.0)*0.12)*gol+gun*ken*0.22; float nvb=max(dot(Nb,V),0.0); B+=ortam(reflect(-V,Nb),0.05)*(0.045+0.95*gpow(1.0-nvb,4.0)); c=lerp(c,B,bal); }
  c+=kareT(gir.vT.rgb)*kap*gir.vD.y*(0.16+0.10*sin(uZaman*5.0))*(1.0-bal)*(1.0-smoothstep(0.1,0.45,r)*0.5); c+=float3(1.0,0.80,0.35)*(1.0-kap)*gir.vD.y*0.16;
  float l=dot(c,float3(0.3,0.55,0.15)); c=lerp(c,float3(l*0.66,l*0.70,l*0.80),gir.vD.z*0.65)*lerp(1.0,0.62,gir.vD.z);
  cikti=float4(c,1.0);
 return float4(bitir(cikti.rgb),1.0); }
            ENDHLSL
        }
        Pass
        {
            Name "Golge" Tags { "LightMode"="ShadowCaster" } ZWrite On ZTest LEqual ColorMask 0 Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct G2 { float4 h : SV_POSITION; };
            G2 vert(GirisG i) { G2 o; float3 w=TransformObjectToWorld(i.p); w.y+=i.e.y>0.5?sekilY(i.l,i.t,i.d)*uOlc.x:0.0; o.h=golgeYer(w,i.n); return o; }
            half4 frag(G2 i) : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
