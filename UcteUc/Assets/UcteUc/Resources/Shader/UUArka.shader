// Ana sayfanin arka plan resmi: isiksiz, en arkada; dukkan degisince eskisinden yenisine erir
Shader "UU/Arka"
{
    Properties { _Yeni ("Yeni", 2D) = "white" {} _Eski ("Eski", 2D) = "white" {} _Gecis ("Gecis", Float) = 1 }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Background" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Yeni); SAMPLER(sampler_Yeni); TEXTURE2D(_Eski); SAMPLER(sampler_Eski);
            CBUFFER_START(UnityPerMaterial) float4 _Yeni_ST; float4 _Eski_ST; float _Gecis; CBUFFER_END
            struct V2F { float4 h : SV_POSITION; float2 u : TEXCOORD0; };
            V2F vert(float3 p : POSITION, float2 u : TEXCOORD0) { V2F o; o.h=TransformObjectToHClip(p); o.u=u; return o; }
            half4 frag(V2F i) : SV_Target { half3 a=SAMPLE_TEXTURE2D(_Yeni,sampler_Yeni,i.u).rgb, b=SAMPLE_TEXTURE2D(_Eski,sampler_Eski,i.u).rgb; return half4(lerp(b,a,(half)_Gecis),1); }
            ENDHLSL
        }
    }
}
