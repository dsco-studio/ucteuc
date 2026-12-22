// Oyuncak yuzey: uc nokta rengi (a = ton maskesi), pismis golge (ao), parlaklik; tek gunes + gok/yer isigi, yumusak kenar isigi.
Shader "PV/Oyuncak"
{
    Properties
    {
        _Ton ("Ton", Color) = (1,1,1,1)
        _Ton2 ("Ikinci ton (sag yari)", Color) = (1,1,1,1)
        _Iki ("Iki renkli", Float) = 0
        _Nefes ("Nefes", Float) = 0
        _Salla ("Agac sallanma", Float) = 0
        _Vurgu ("Vurgu", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            half4 _Ton; half4 _Ton2; float _Iki; float _Nefes; float _Salla; float _Vurgu;
        CBUFFER_END
        struct Giris { float3 p : POSITION; float3 n : NORMAL; half4 c : COLOR; half4 e : TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID };
        float _PVZaman;
        float3 Canlan(float3 p, half4 e)
        {
            float3 o = TransformObjectToWorld(float3(0,0,0)); float f = frac(sin(dot(o.xz, float2(12.99, 78.23))) * 437.5);
            if (_Nefes > 0)
            {
                float s = sin(_PVZaman * 2.6 + f * 6.28) * _Nefes; p.y *= 1 + s; p.xz *= 1 - s * 0.6;
                float t = frac(_PVZaman * (0.19 + f * 0.07) + f); float k = smoothstep(0, 0.012, t) * (1 - smoothstep(0.024, 0.04, t));   // goz kirpma
                p.y = lerp(p.y, 0.695, k * 0.92 * e.y);
            }
            if (_Salla > 0) { float s = _Salla * p.y * p.y; p.x += sin(_PVZaman * 1.3 + f * 6.28) * s; p.z += cos(_PVZaman * 1.05 + f * 9) * s * 0.6; }
            return p;
        }
        ENDHLSL

        Pass
        {
            Name "Ileri" Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            half4 _PVGun, _PVGok, _PVYer;
            struct V2F { float4 h : SV_POSITION; float3 w : TEXCOORD0; half3 n : TEXCOORD1; half4 c : COLOR0; half4 e : TEXCOORD2; half sag : TEXCOORD3; };
            V2F vert(Giris i)
            {
                V2F o; UNITY_SETUP_INSTANCE_ID(i); float3 p = Canlan(i.p, i.e); o.w = TransformObjectToWorld(p); o.h = TransformWorldToHClip(o.w); o.n = (half3)TransformObjectToWorldNormal(i.n);
                o.c = half4(i.c.rgb * i.c.rgb * (0.305306011h * i.c.rgb + 0.682171111h) + 0.012522878h * i.c.rgb, i.c.a); o.e = i.e; o.sag = (half)(i.p.x * 40); return o;
            }
            half4 frag(V2F i) : SV_Target
            {
                half3 ton = _Iki > 0.5 ? lerp(_Ton.rgb, _Ton2.rgb, saturate(i.sag + 0.5h)) : _Ton.rgb;
                half3 alb = lerp(i.c.rgb, i.c.rgb * ton, i.c.a); half ao = i.e.x; half par = i.e.z;
                half3 N = normalize(i.n); half3 V = (half3)GetWorldSpaceNormalizeViewDir(i.w);
                Light g = GetMainLight(TransformWorldToShadowCoord(i.w)); half gol = lerp(1.0h, g.shadowAttenuation, 0.86h);
                half nl = dot(N, g.direction); half d = saturate((nl + 0.32h) / 1.32h); d = d * d * (3 - 2 * d) * 0.4h + d * 0.6h; d *= gol;
                half3 ort = lerp(_PVYer.rgb, _PVGok.rgb, N.y * 0.5h + 0.5h) * lerp(0.42h, 1.0h, ao);
                half3 H = normalize(g.direction + V); half nh = saturate(dot(N, H)); half sp = pow(nh, lerp(22.0h, 260.0h, par)) * lerp(0.10h, 1.15h, par) * saturate(nl * 4) * gol;
                half f = 1 - saturate(dot(N, V)); half kenar = f * f * f * (0.16h + 0.30h * par) * ao;
                half3 c = alb * (ort + _PVGun.rgb * d) + _PVGun.rgb * sp + _PVGok.rgb * kenar; c += alb * _Vurgu;
                return half4(c, 1);
            }
            ENDHLSL
        }
        Pass
        {
            Name "Golge" Tags { "LightMode"="ShadowCaster" } ZWrite On ZTest LEqual ColorMask 0
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection;
            float4 vert(Giris i) : SV_POSITION
            {
                UNITY_SETUP_INSTANCE_ID(i); float3 w = TransformObjectToWorld(Canlan(i.p, i.e)); float4 h = TransformWorldToHClip(ApplyShadowBias(w, TransformObjectToWorldNormal(i.n), _LightDirection));
                #if UNITY_REVERSED_Z
                h.z = min(h.z, UNITY_NEAR_CLIP_VALUE);
                #else
                h.z = max(h.z, UNITY_NEAR_CLIP_VALUE);
                #endif
                return h;
            }
            half4 frag() : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
