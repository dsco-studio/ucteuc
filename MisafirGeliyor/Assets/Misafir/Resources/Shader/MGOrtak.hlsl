// URETILDI: tools/art3/cevir_mg.py (kaynak: tools/art3/gl/*.glsl). Elle duzenleme.
#ifndef MG_ORTAK
#define MG_ORTAK
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
float3 uGunY, uGun, uGok, uYer; float uZaman; float4 uCerez, uYuk;
#define uGoz _WorldSpaceCameraPos
TEXTURE2D(tGur); SAMPLER(sampler_tGur); TEXTURE2D(tOrtam); SAMPLER(sampler_tOrtam); TEXTURE2D(tCerez); SAMPLER(sampler_tCerez); TEXTURE2D(tAtlas); SAMPLER(sampler_tAtlas); TEXTURE2D(tYuk); SAMPLER(sampler_tYuk);
float golge(float3 w, float3 n){ return MainLightRealtimeShadow(TransformWorldToShadowCoord(w)); }
float3 bitir(float3 c){ c=max(c,0.0); float m=max(c.r,max(c.g,c.b)); float k=m>0.70?(0.70+(1.0-exp(-(m-0.70)/0.36))*0.30)/m:1.0; return lerp(c*k,min(m,1.0).xxx,smoothstep(1.0,2.6,m)*0.45); }
float3 _LightDirection;
float4 golgeYer(float3 w, float3 n){ float4 h=TransformWorldToHClip(ApplyShadowBias(w,n,_LightDirection));
#if UNITY_REVERSED_Z
  h.z=min(h.z,UNITY_NEAR_CLIP_VALUE);
#else
  h.z=max(h.z,UNITY_NEAR_CLIP_VALUE);
#endif
  return h; }
float kare(float x){ return x*x; }
float gpow(float a, float b){ return pow(max(abs(a),1e-6),b); }
float3 gpow(float3 a, float3 b){ return pow(max(abs(a),1e-6),b); }
struct Giris { float3 p : POSITION; float4 n : NORMAL; float4 c : COLOR; float4 e : TEXCOORD0; float2 u : TEXCOORD1; UNITY_VERTEX_INPUT_INSTANCE_ID };
struct V2F { float4 h : SV_POSITION; float3 vW : TEXCOORD0; float3 vN : TEXCOORD1; float3 vM : TEXCOORD2; float3 vNo : TEXCOORD3; float4 vC : COLOR0; float4 vE : TEXCOORD4; float2 vU : TEXCOORD5; nointerpolation float4 ton : TEXCOORD6; nointerpolation float4 ek : TEXCOORD7; };
V2F koseler(Giris i, float3 w, float4 ton, float4 ek){ V2F o; o.vW=w; o.h=TransformWorldToHClip(w); o.vN=TransformObjectToWorldNormal(i.n.xyz); o.vM=i.p; o.vNo=i.n.xyz; o.vC=i.c; o.vE=i.e; o.vU=float2(i.u.x,1.0-i.u.y); o.ton=ton; o.ek=ek; return o; }
  
   
float doy(float x){ return clamp(x,0.0,1.0); }
float3 kare(float3 c){ return c*(c*(c*0.305306011+0.682171111)+0.012522878); }
float3 kareT(float3 c){ return c; }
float3 ortam(float3 r, float puruz){ float4 t=SAMPLE_TEXTURE2D_LOD(tOrtam, sampler_tOrtam, float2(atan2(r.x,r.z)*0.15915494+0.5,asin(clamp(r.y,-1.0,1.0))*0.31830989+0.5),puruz*6.0); return kareT(t.rgb)*(t.a*t.a*4.0); }
float3 cerez(float3 w){ float2 q=w.xz-uGunY.xz*(w.y/max(uGunY.y,0.2)); float4 t=SAMPLE_TEXTURE2D(tCerez, sampler_tCerez, q*uCerez.x+uCerez.yz); return kareT(t.rgb)*(t.a*uCerez.w); }
float yigin(float3 w, float3 n){ float2 u=(w.xz+n.xz*0.22-uYuk.xy)*uYuk.zw; float2 q=SAMPLE_TEXTURE2D(tYuk, sampler_tYuk, u).rg; float a=q.x, b=q.y; float o=doy((a-w.y-0.02)*1.55)*0.62+doy((b-w.y)*0.95)*0.55; return exp(-o*1.55); }

#endif
