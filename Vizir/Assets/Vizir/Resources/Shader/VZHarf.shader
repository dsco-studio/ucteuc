// URETILDI: tools/art3/cevir_vz.py
Shader "VZ/Harf"
{
    Properties { uBos ("-", Vector) = (0,0,0,0) tHarf ("Harf", 2D) = "black" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        HLSLINCLUDE
        #include "VZOrtak.hlsl"
        CBUFFER_START(UnityPerMaterial) float4 uBos; CBUFFER_END
        TEXTURE2D(tHarf); SAMPLER(sampler_tHarf);
        struct GirisH { float3 p : POSITION; float4 c : COLOR; float2 uv : TEXCOORD0; };
        struct V2H { float4 h : SV_POSITION; float3 w : TEXCOORD0; float2 uv : TEXCOORD1; float4 c : COLOR0; };
        ENDHLSL
        Pass
        {
            Name "Ileri" Tags { "LightMode"="UniversalForward" } Blend One OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            
            V2H vert(GirisH i) { V2H o; o.w=TransformObjectToWorld(i.p); o.h=TransformWorldToHClip(o.w); float4 on=TransformWorldToHClip(o.w+normalize(uGoz-o.w)*0.07); o.h.z=on.z/on.w*o.h.w; o.uv=i.uv; o.c=i.c; return o; }
            float4 frag(V2H gir) : SV_Target { float4 cikti;  float4 t=SAMPLE_TEXTURE2D(tHarf, sampler_tHarf, gir.uv); float w=clamp(fwidth(t.r)*0.75,0.004,0.25); float a=smoothstep(0.5-w,0.5+w,t.r); float3 N=normalize(float3((t.g-0.5)*2.6,1.0,(t.b-0.5)*2.6)); float3 V=normalize(uGoz-gir.w), L=uGunY; float gol=lerp(0.35,1.0,golge(gir.w,float3(0.0,1.0,0.0))); float3 gun=uGun*bulut(gir.w)*gol;
  float nl=dot(N,L); float3 alb=kareT(gir.c.rgb); float3 c=alb*(gun*doy((nl+0.35)/1.35)+uGok*0.80); if(uHava.y>0.0) c+=alb*fenerler(gir.w,N); float3 H=normalize(L+V); float nh=max(dot(N,H),0.0); c+=gun*gpow(nh,60.0)*0.42; c+=ortam(reflect(-V,N),0.25)*(0.012+0.25*gpow(1.0-max(dot(N,V),0.0),4.0));
  float g=SAMPLE_TEXTURE2D(tHarf, sampler_tHarf, gir.uv+float2(-0.0062,0.0100)).a*(1.0-a)*0.46*gir.c.a; float k=a*gir.c.a; cikti=float4(c*k,k+g*(1.0-k));  return float4(bitir(cikti.rgb),cikti.a); }
            ENDHLSL
        }
    }
}
