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
        _Desen ("Kedi deseni", Float) = 0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            half4 _Ton; half4 _Ton2; float _Iki; float _Nefes; float _Salla; float _Vurgu; float _Desen;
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
            struct V2F { float4 h : SV_POSITION; float3 w : TEXCOORD0; half3 n : TEXCOORD1; half4 c : COLOR0; half4 e : TEXCOORD2; float3 m : TEXCOORD3; };
            // Kedi deseni model uzayinda, piksel basina: tekir cizgileri, krem agiz/gogus/pati/kuyruk ucu, kulak ici, allik (orgu yogunlugundan bagimsiz keskin)
            half3 Tuy(float3 p, half3 c)
            {
                float x = p.x, ax = abs(p.x), y = p.z, z = p.y, k = 0;
                float ar = max(y, 0); float alin = min(length(float3(x / 0.036, (z - 0.935) / 0.110, ar / 0.19)), length(float3((ax - 0.098) / 0.032, (z - 0.950) / 0.084, ar / 0.13))); k = (1 - smoothstep(0.86, 1.06, alin)) * step(0.78, z);
                float s = 1; for (int i = 0; i < 3; i++) { float cz = 0.70 - 0.085 * i; s = min(s, abs(z - cz - 0.10 * (ax - 0.40)) + step(ax, 0.322 + 0.012 * i)); } s += max(0, y - 0.02) * 0.14; k = max(k, (1 - smoothstep(0.015, 0.027, s)) * step(-0.26, y) * step(0.45, z));
                float a = abs(frac((z - 0.155 + ax * ax * 0.9) / 0.105) - 0.5) * 0.105; k = max(k, smoothstep(0.029, 0.040, a) * step(0.14, y) * step(z, 0.46) * step(0.15, z) * (1 - smoothstep(0.150, 0.175, ax)));       // sirt
                a = abs(frac((z - 0.24) / 0.115) - 0.5) * 0.115; k = max(k, smoothstep(0.034, 0.044, a) * step(0.265, x) * step(0.13, y) * step(0.22, z) * step(z, 0.56));                                                  // kuyruk halkalari
                c *= 1 - 0.36 * k;
                float w = (1 - smoothstep(0.86, 1.0, length(float2(x / 0.20, (z - 0.27) / 0.25)))) * step(y, 0);
                w = max(w, (1 - smoothstep(0.90, 1.0, length(float2(ax / 0.215, (z - 0.555) / 0.135)))) * step(y, -0.2) * step(0.4, z));
                w = max(w, (1 - smoothstep(0.088, 0.104, z)) * step(y, -0.12) * step(ax, 0.24)); float3 q = float3(x - 0.345, y - 0.225, z - 0.57); q -= saturate(dot(q, float3(2.853, -2.335, 6.226))) * float3(0.055, -0.045, 0.120); w = max(w, smoothstep(0.572, 0.588, z) * (1 - smoothstep(0.076, 0.086, length(q))));
                c = lerp(c, half3(1.0, 0.922, 0.815), w);
                float t = saturate(((ax - 0.240) * 0.060 + (z - 0.915) * 0.155) / 0.027625); float d = length(float2(ax - 0.240 - 0.060 * t, z - 0.915 - 0.155 * t)) - lerp(0.072, 0.012, t);
                c = lerp(c, half3(1.0, 0.451, 0.479), (1 - smoothstep(-0.006, 0.006, d)) * step(y, -0.012) * smoothstep(-0.150, -0.135, y) * step(0.86, z));
                return lerp(c, half3(1.0, 0.275, 0.352), 0.72 * (1 - smoothstep(0.35, 1.0, length(float2((ax - 0.262) / 0.072, (z - 0.60) / 0.042)))) * step(y, -0.15));
            }
            V2F vert(Giris i)
            {
                V2F o; UNITY_SETUP_INSTANCE_ID(i); float3 p = Canlan(i.p, i.e); o.w = TransformObjectToWorld(p); o.h = TransformWorldToHClip(o.w); o.n = (half3)TransformObjectToWorldNormal(i.n);
                o.c = half4(i.c.rgb * i.c.rgb * (0.305306011h * i.c.rgb + 0.682171111h) + 0.012522878h * i.c.rgb, i.c.a); o.e = i.e; o.m = i.p; return o;
            }
            half4 frag(V2F i) : SV_Target
            {
                half3 ton = _Iki > 0.5 ? lerp(_Ton.rgb, _Ton2.rgb, saturate((half)(i.m.x * 40) + 0.5h)) : _Ton.rgb;
                half3 alb = lerp(i.c.rgb, _Desen > 0.5 ? Tuy(i.m, ton) : i.c.rgb * ton, i.c.a); half ao = i.e.x; half par = i.e.z;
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
