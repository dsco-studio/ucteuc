// Bogaz suyu: kiyi uzaklik haritasi (R) ile sig/derin gecis, kiyi kopugu ve yayilan dalga halkalari; iki katli isik oyunu.
Shader "PV/Su"
{
    Properties { _Isik ("Isik oyunu", 2D) = "black" {} _Derin ("Derin", Color) = (0.05,0.55,0.78,1) _Sig ("Sig", Color) = (0.30,0.86,0.86,1) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry+10" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_Isik); SAMPLER(sampler_Isik); TEXTURE2D(_PVKiyi); SAMPLER(sampler_PVKiyi);
            CBUFFER_START(UnityPerMaterial) float4 _Isik_ST; half4 _Derin; half4 _Sig; CBUFFER_END
            float4 _PVKiyiST; float _PVZaman; half4 _PVGun, _PVGok;
            struct V2F { float4 h : SV_POSITION; float3 w : TEXCOORD0; };
            V2F vert(float3 p : POSITION) { V2F o; o.w = TransformObjectToWorld(p); o.h = TransformWorldToHClip(o.w); return o; }
            half4 frag(V2F i) : SV_Target
            {
                float2 u = i.w.xz; float t = _PVZaman;
                half a = SAMPLE_TEXTURE2D(_Isik, sampler_Isik, u * 0.135 + float2(t * 0.012, t * 0.020)).r; half b = SAMPLE_TEXTURE2D(_Isik, sampler_Isik, u * 0.19 + float2(-t * 0.017, t * 0.009) + a * 0.06).r;
                half ag = min(a, b);
                float2 wob = float2(sin(u.y * 3.1 + t * 1.7), sin(u.x * 2.7 + t * 1.3)) * 0.035;
                half k = SAMPLE_TEXTURE2D(_PVKiyi, sampler_PVKiyi, (u + wob - _PVKiyiST.xy) * _PVKiyiST.zw).r * 3.0h;   // kiyiya uzaklik (birim)
                half sig = saturate(1 - k * 0.55h); half3 c = lerp(_Derin.rgb, _Sig.rgb, sig * sig * 0.85h + 0.10h + 0.10h * (half)sin(u.y * 0.35 + t * 0.2));
                c += _Sig.rgb * smoothstep(0.34h, 0.90h, ag) * 0.24h;
                half kopuk = 1 - smoothstep(0.05h, 0.13h, k + (a - 0.5h) * 0.10h);
                half faz = k * 3.4h - (half)frac(t * 0.36) * 3.4h; half hal = frac(faz); half cz = smoothstep(0.0h, 0.05h, hal) * (1 - smoothstep(0.07h, 0.17h, hal)) * saturate(1 - k * 0.95h) * step(0.35h, b + 0.25h) * step(0.02h, k);
                Light g = GetMainLight(TransformWorldToShadowCoord(i.w)); half gol = lerp(0.70h, 1.0h, g.shadowAttenuation);
                c *= (_PVGok.rgb * 0.84h + _PVGun.rgb * 0.68h) * lerp(half3(0.62h, 0.74h, 0.92h), half3(1, 1, 1), g.shadowAttenuation);
                c = lerp(c, half3(1, 1, 1) * (_PVGok.rgb * 0.78h + _PVGun.rgb * 0.70h) * gol, saturate(kopuk * 0.92h + cz * 0.55h));
                return half4(c, 1);
            }
            ENDHLSL
        }
    }
}
