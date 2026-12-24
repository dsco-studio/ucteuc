// Vitrin cami: saydam, kenarda parlak, ustunde capraz isik seridi. _Ek: y beyaz parlama, z saydamlik (1 yok)
Shader "UU/Cam"
{
    Properties { uTon ("Ton", Color) = (0.80,0.93,1,1) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+20" }
        Pass
        {
            Name "Ileri" Tags { "LightMode"="UniversalForward" } Cull Back ZWrite Off ZTest LEqual Blend One OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UUOrtak.hlsl"
            CBUFFER_START(UnityPerMaterial) float4 uTon; CBUFFER_END
            UNITY_INSTANCING_BUFFER_START(Ek_)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Ek)
            UNITY_INSTANCING_BUFFER_END(Ek_)
            struct C2F { float4 h : SV_POSITION; float3 vW : TEXCOORD0; float3 vN : TEXCOORD1; float3 vM : TEXCOORD2; nointerpolation float4 ek : TEXCOORD3; };
            C2F vert(Giris i) { UNITY_SETUP_INSTANCE_ID(i); C2F o; o.vW=TransformObjectToWorld(i.p); o.h=TransformWorldToHClip(o.vW); o.vN=TransformObjectToWorldNormal(i.n); o.vM=i.p; o.ek=UNITY_ACCESS_INSTANCED_PROP(Ek_,_Ek); return o; }
            float4 frag(C2F g) : SV_Target
            {
                float3 N=normalize(g.vN), V=normalize(uGoz-g.vW), L=uGunY; float f=1.0-max(dot(N,V),0.0), fr=0.05+0.95*gpow(f,4.0); float ust=step(0.7,N.y);
                float s=g.vM.x*0.9+g.vM.z*0.55; float b=smoothstep(-0.24,-0.20,s)*(1.0-smoothstep(-0.03,0.01,s))+0.7*smoothstep(0.08,0.11,s)*(1.0-smoothstep(0.17,0.20,s)); b*=ust;
                float3 c=ortam(reflect(-V,N),0.10)*(fr*0.9)+uTon.rgb*(0.10+0.30*b); float a=0.12+0.42*fr+0.30*b; float3 H=normalize(L+V); c+=uGun*(gpow(max(dot(N,H),0.0),220.0)*0.8); c=lerp(c,float3(1.0,0.97,0.88),g.ek.y); a=lerp(a,0.9,g.ek.y);
                return float4(bitir(c),saturate(a))*(1.0-g.ek.z);
            }
            ENDHLSL
        }
    }
}
