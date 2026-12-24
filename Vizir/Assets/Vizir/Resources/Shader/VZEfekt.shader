// URETILDI: tools/art3/cevir_vz.py  parcaciklar (on carpilmis renk; alfa 0 ise ekleyerek parlar)
Shader "VZ/Efekt"
{
    Properties { _Atlas ("Atlas", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Blend One OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Atlas); SAMPLER(sampler_Atlas);
            CBUFFER_START(UnityPerMaterial) float4 _Atlas_ST; CBUFFER_END
            struct A { float3 p : POSITION; float4 c : COLOR; float3 u : TEXCOORD0; };
            struct B { float4 h : SV_POSITION; float4 c : COLOR0; float3 u : TEXCOORD0; };
            B vert(A i) { B o; o.h=TransformObjectToHClip(i.p); o.c=i.c; o.u=i.u; return o; }
            half4 frag(B i) : SV_Target { half4 t=SAMPLE_TEXTURE2D(_Atlas,sampler_Atlas,i.u.xy); half a=t.a*i.c.a; return half4(t.rgb*i.c.rgb*a,a*(1.0-i.u.z)); }
            ENDHLSL
        }
    }
}
