// URETILDI: tools/art3/cevir_vz.py
Shader "VZ/Gok"
{
    Properties { uTon ("Ton", Color) = (1,1,1,1) uUst ("Ust", Color) = (0.36,0.66,0.96,1) uAlt ("Alt", Color) = (0.86,0.95,0.98,1) uGunes ("uGunes", Vector) = (0,0,0,0) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Background" }
        HLSLINCLUDE
        #include "VZOrtak.hlsl"
        CBUFFER_START(UnityPerMaterial) float4 uTon; float4 uUst; float4 uAlt; float4 uGunes; CBUFFER_END
        
        void sekil(inout float3 p, inout float3 n, float4 c, float4 e){}
        float3 yerles(float3 w, float4 e){ return w; }
        ENDHLSL
        Pass
        {
            Name "Ileri" Tags { "LightMode"="UniversalForward" } Cull Off ZWrite Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            
            V2F vert(Giris i) { float3 p=i.p, n=i.n; sekil(p,n,i.c,i.e); return koseler(i,p,n,yerles(TransformObjectToWorld(p),i.e)); }
            float4 frag(V2F gir) : SV_Target { float4 cikti; float2 u=float2(gir.vM.x+0.5,gir.vM.z+0.5); float t=gpow(clamp(u.y,0.0,1.0),0.8); float3 c=lerp(kareT(uAlt.rgb),kareT(uUst.rgb),t); float2 q=(u-uGunes.xy)*float2(1.0,uGunes.z); float r=length(q); c+=float3(1.0,0.86,0.55)*(exp(-r*r*14.0)*0.42+exp(-r*r*140.0)*0.55)*uGunes.w; float4 g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, u*float2(1.1,2.6)+float2(uZaman*0.0012,0.0)); float4 h=SAMPLE_TEXTURE2D(tGur, sampler_tGur, u*float2(3.1,6.5)+float2(uZaman*0.0021,0.3)); float b=smoothstep(0.52,0.80,g.r*0.72+h.g*0.34)*smoothstep(0.05,0.35,u.y); c=lerp(c,float3(1.0,1.0,1.0)*(uGok*0.9+uGun*0.35),b*0.42*uTon.a); cikti=float4(c,1.0);  return float4(bitir(cikti.rgb),1.0); }
            ENDHLSL
        }
    }
}
