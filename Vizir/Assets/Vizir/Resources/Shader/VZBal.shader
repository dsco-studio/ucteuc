// URETILDI: tools/art3/cevir_vz.py
Shader "VZ/Bal"
{
    Properties { uTon ("Ton", Color) = (1,1,1,1) uBal ("uBal", Vector) = (0,0,0,0) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "VZOrtak.hlsl"
        CBUFFER_START(UnityPerMaterial) float4 uTon; float4 uBal; CBUFFER_END
        
        

void sekil(inout float3 p, inout float3 n, float4 c, float4 e){ float a=uBal.y*p.x*0.9+sin(uZaman*2.1+p.x*3.0+p.z*2.0)*0.012; float s=uBal.x+a; if(p.y>s-0.0005){ p.y=s; n=normalize(float3(-uBal.y*0.9,1.0,0.0)); } }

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
            float4 frag(V2F gir) : SV_Target { float4 cikti; float3 N=normalize(gir.vN), V=normalize(uGoz-gir.vW), L=uGunY; float ust=smoothstep(0.80,0.97,gir.vNo.y); float4 g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, gir.vW.xy*0.45+float2(0.0,-uZaman*0.012)); float4 h=SAMPLE_TEXTURE2D(tGur, sampler_tGur, gir.vW.xy*1.5+float2(0.13,-uZaman*0.03)); float nv=max(dot(N,V),0.0); float der=clamp((uBal.x-gir.vM.y)/1.6,0.0,1.0); float3 c=lerp(float3(0.95,0.36,0.008),float3(0.55,0.125,0.001),der*0.90+0.12*(g.r-0.5)); float ark=smoothstep(-0.4,0.9,dot(N,normalize(float3(-L.x,0.2,-0.4)))); c=lerp(c,float3(1.0,0.50,0.030),ark*0.50); c+=float3(1.0,0.42,0.03)*kare(1.0-nv)*0.30; float kb=smoothstep(0.87,0.90,h.b); c+=float3(0.60,0.38,0.10)*kb*0.45*(1.0-ust); c=lerp(c,float3(1.0,0.58,0.07),ust*0.80); c*=dot(uGun,float3(0.33,0.33,0.33))*0.72+0.36; float3 H=normalize(L+V); c+=uGun*gpow(max(dot(N,H),0.0),160.0)*1.2; c+=ortam(reflect(-V,N),0.08)*(0.03+0.45*gpow(1.0-nv,4.0)); cikti=float4(c,1.0);  return float4(bitir(cikti.rgb),1.0); }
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
