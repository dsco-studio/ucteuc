// Karonun ustundeki kabartma esya. Renk: oyunun kendi resmi (tEs); tKb: rg normal, b yukseklik, a yumusak golge (tools/art3/kabart.py).
// Izgara orgu (10x10) yukseklikle kabarir; resmin disinda kalan yerde esyanin karoya dusen golgesi cizilir.
// _Ek: x kapali, y beyaz parlama, z saydamlik (0 tam, 1 yok), w kabarma carpani (0 = 1)
Shader "UU/Esya"
{
    Properties { tEs ("Resim", 2D) = "white" {} tKb ("Kabartma", 2D) = "gray" {} uKab ("Yukseklik, golge, parlaklik", Vector) = (0.12,0.5,0.7,0) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            Name "Ileri" Tags { "LightMode"="UniversalForward" } Cull Off ZWrite Off ZTest LEqual Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_instancing
            #include "UUOrtak.hlsl"
            TEXTURE2D(tEs); SAMPLER(sampler_tEs); TEXTURE2D(tKb); SAMPLER(sampler_tKb);
            CBUFFER_START(UnityPerMaterial) float4 uKab; CBUFFER_END
            UNITY_INSTANCING_BUFFER_START(Ek_)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Ek)
            UNITY_INSTANCING_BUFFER_END(Ek_)
            struct E2F { float4 h : SV_POSITION; float3 vW : TEXCOORD0; float2 u : TEXCOORD1; nointerpolation float4 ek : TEXCOORD2; nointerpolation float3 ex : TEXCOORD3; nointerpolation float3 ey : TEXCOORD4; nointerpolation float3 ez : TEXCOORD5; float3 zW : TEXCOORD6; };
            E2F vert(Giris i)
            {
                UNITY_SETUP_INSTANCE_ID(i); E2F o; o.u=i.p.xz+0.5; o.ek=UNITY_ACCESS_INSTANCED_PROP(Ek_,_Ek); float y=SAMPLE_TEXTURE2D_LOD(tKb,sampler_tKb,o.u,1.0).b; float3 p=i.p; o.zW=TransformObjectToWorld(p); p.y+=(y*(1.0+o.ek.w)+0.02)*uKab.x;
                o.vW=TransformObjectToWorld(p); o.h=TransformWorldToHClip(o.vW); float4x4 m=GetObjectToWorldMatrix(); o.ex=normalize(m._m00_m10_m20); o.ey=normalize(m._m01_m11_m21); o.ez=normalize(m._m02_m12_m22); return o;
            }
            float4 frag(E2F g) : SV_Target
            {
                float4 t=SAMPLE_TEXTURE2D(tEs,sampler_tEs,g.u); float4 k=SAMPLE_TEXTURE2D(tKb,sampler_tKb,g.u); float2 n2=k.rg*2.0-1.0; float3 N=normalize(g.ex*n2.x+g.ez*n2.y+g.ey*sqrt(max(0.05,1.0-dot(n2,n2))));
                float3 V=normalize(uGoz-g.vW), L=uGunY; float gol=golge(g.zW,g.ey), nl=dot(N,L), d=doy((nl+0.35)/1.35)*gol, f=1.0-max(dot(N,V),0.0); float is=dot(uGun,float3(0.34,0.34,0.34)), go=dot(uGok,float3(0.34,0.34,0.34));
                float3 c=t.rgb*(is*float3(1.036,1.0,0.94)*(d*1.16)+go*0.92); float3 H=normalize(L+V); float nh=max(dot(N,H),0.0); c+=uGun*(gpow(nh,120.0)*uKab.z*gol); c+=ortam(reflect(-V,N),0.22)*((0.04+0.96*gpow(f,5.0))*0.30);
                float kap=g.ek.x, l=dot(c,float3(0.30,0.55,0.15)); c=lerp(c,l*float3(0.62,0.72,0.95),saturate(0.45*kap))*lerp(1.0,0.50,min(kap,1.35)); c=lerp(c,float3(1.0,0.97,0.88),g.ek.y);
                float2 kay=float2(dot(L,g.ex),dot(L,g.ez))*(0.075/max(dot(L,g.ey),0.25)); float s=SAMPLE_TEXTURE2D(tKb,sampler_tKb,g.u+kay).a*uKab.y*lerp(0.55,1.0,gol); float a=t.a+(1.0-t.a)*s, op=1.0-g.ek.z;
                return float4(bitir(c)*t.a,a)*op;
            }
            ENDHLSL
        }
    }
}
