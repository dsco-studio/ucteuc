// Karo blogu (fildisi ust + bambu alt). Graphics.RenderMeshInstanced ile hepsi tek cizimde.
// _Ek: x kapali (0 acik .. 1.2 derinde), y beyaz parlama, z altin karo, w cuval bezi
Shader "UU/Karo"
{
    Properties { uTon ("Ton", Color) = (1,1,1,1) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "UUOrtak.hlsl"
        CBUFFER_START(UnityPerMaterial) float4 uTon; CBUFFER_END
        UNITY_INSTANCING_BUFFER_START(Ek_)
            UNITY_DEFINE_INSTANCED_PROP(float4, _Ek)
        UNITY_INSTANCING_BUFFER_END(Ek_)
        ENDHLSL
        Pass
        {
            Name "Ileri" Tags { "LightMode"="UniversalForward" } Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_instancing
            struct K2F { float4 h : SV_POSITION; float3 vW : TEXCOORD0; float3 vN : TEXCOORD1; float3 vM : TEXCOORD2; float4 vC : COLOR0; float4 vE : TEXCOORD3; nointerpolation float4 ek : TEXCOORD4; nointerpolation float2 yer : TEXCOORD5; };
            K2F vert(Giris i) { UNITY_SETUP_INSTANCE_ID(i); K2F o; o.vW=TransformObjectToWorld(i.p); o.h=TransformWorldToHClip(o.vW); o.vN=TransformObjectToWorldNormal(i.n); o.vM=i.p; o.vC=i.c; o.vE=i.e; o.ek=UNITY_ACCESS_INSTANCED_PROP(Ek_,_Ek); float4x4 m=GetObjectToWorldMatrix(); o.yer=float2(m._m03,m._m23); return o; }
            float4 frag(K2F g) : SV_Target
            {
                float fil=step(g.vE.w*255.0,14.5)*step(13.5,g.vE.w*255.0), par=g.vE.z, ao=g.vE.x; float3 alb=kare(g.vC.rgb); float3 N=normalize(g.vN), V=normalize(uGoz-g.vW), L=uGunY;
                float2 q=lerp(float2(g.vM.x,g.vM.y+g.vM.z)*float2(0.06,0.80),g.vM.xz*0.8+g.yer*0.31,fil); float4 t=SAMPLE_TEXTURE2D(tGur,sampler_tGur,q); alb*=lerp(0.80+0.40*t.r,0.965+0.06*t.r,fil);
                alb=lerp(alb,alb*float3(0.92,0.76,0.52)*(0.90+0.20*t.a),g.ek.w*fil);   // cuvalli karo: bez rengi
                // altin karo: ustu varak gibi
                float3 alt=float3(0.98,0.52,0.085)*(0.82+0.36*t.g); alb=lerp(alb,alt,g.ek.z*fil); par=lerp(par,0.66,g.ek.z*fil);
                // kenara dogru ince oyuk cizgi (taş hissi)
                float2 k=abs(g.vM.xz)/float2(0.475,0.5485); float kn=max(k.x,k.y); alb*=1.0-fil*0.10*smoothstep(0.80,0.835,kn)*smoothstep(0.875,0.84,kn)*step(0.9,N.y);
                float nl=dot(N,L), gol=golge(g.vW,N), sar=lerp(0.30,0.42,fil), d=doy((nl+sar)/(1.0+sar))*gol, nv=max(dot(N,V),0.0), f=1.0-nv;
                float3 c=alb*((uGun+cerez(g.vW)*(3.0*max(N.y,0.0)))*d+lerp(uYer,uGok,N.y*0.5+0.5)*lerp(0.45,1.0,ao));
                float3 H=normalize(L+V); float nh=max(dot(N,H),0.0); c+=uGun*(gpow(nh,lerp(24.0,150.0,par))*lerp(0.10,0.55,par)*gol); float fr=0.04+0.96*gpow(f,5.0); c+=ortam(reflect(-V,N),0.45)*(fr*par*0.9)*lerp(float3(1.0,1.0,1.0),float3(3.0,2.2,1.0),g.ek.z*fil*0.6);
                float kap=g.ek.x, l=dot(c,float3(0.30,0.55,0.15)); c=lerp(c,l*float3(0.62,0.72,0.95),saturate(0.45*kap))*lerp(1.0,0.52,min(kap,1.35)); c=lerp(c,float3(1.0,0.97,0.88),g.ek.y);
                return float4(bitir(c),1.0);
            }
            ENDHLSL
        }
        Pass
        {
            Name "Golge" Tags { "LightMode"="ShadowCaster" } ZWrite On ZTest LEqual ColorMask 0 Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            struct G2 { float4 h : SV_POSITION; };
            G2 vert(Giris i) { UNITY_SETUP_INSTANCE_ID(i); G2 o; float3 w=TransformObjectToWorld(i.p); o.h=golgeYer(w,TransformObjectToWorldNormal(i.n)); return o; }
            half4 frag(G2 i) : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
