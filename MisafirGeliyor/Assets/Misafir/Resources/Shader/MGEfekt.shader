// Parcacik ve yer izleri: uc nokta rengi x atlas
Shader "MG/Efekt"
{
    Properties { _Atlas ("Atlas", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Blend One OneMinusSrcAlpha ZWrite Off Cull Off Offset -1, -1
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Atlas); SAMPLER(sampler_Atlas);
            CBUFFER_START(UnityPerMaterial) float4 _Atlas_ST; CBUFFER_END
            struct G { float3 p : POSITION; half4 c : COLOR; float2 u : TEXCOORD0; }; struct V2F { float4 h : SV_POSITION; half4 c : COLOR0; float2 u : TEXCOORD0; };
            V2F vert(G i) { V2F o; o.h = TransformWorldToHClip(i.p); o.c = half4(i.c.rgb * i.c.rgb, i.c.a); o.u = i.u; return o; }
            half4 frag(V2F i) : SV_Target { half4 t = SAMPLE_TEXTURE2D(_Atlas, sampler_Atlas, i.u); half a = t.a * i.c.a; return half4(t.rgb * i.c.rgb * a, a); }
            ENDHLSL
        }
    }
}
