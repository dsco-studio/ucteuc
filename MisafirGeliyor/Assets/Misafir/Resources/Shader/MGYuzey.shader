// URETILDI: tools/art3/cevir_mg.py
Shader "MG/Yuzey"
{
    Properties { _Ton ("Ton", Color) = (1,1,1,1) _Ek ("Ek: karart, isi, beyaz, -", Vector) = (0,0,0,0) tYuz ("Doku", 2D) = "white" {} uYz ("Olcek, kayma", Vector) = (1,1,0,0) uYo ("Parlak, hav, yigin, dik", Vector) = (0.5,0,1,0) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "MGOrtak.hlsl"
        CBUFFER_START(UnityPerMaterial) float4 uYz; float4 uYo; CBUFFER_END
        UNITY_INSTANCING_BUFFER_START(MGEk)
            UNITY_DEFINE_INSTANCED_PROP(float4, _Ton)
            UNITY_DEFINE_INSTANCED_PROP(float4, _Ek)
        UNITY_INSTANCING_BUFFER_END(MGEk)
        TEXTURE2D(tYuz); SAMPLER(sampler_tYuz);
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
            V2F vert(Giris i) { UNITY_SETUP_INSTANCE_ID(i); return koseler(i,TransformObjectToWorld(i.p),UNITY_ACCESS_INSTANCED_PROP(MGEk,_Ton),UNITY_ACCESS_INSTANCED_PROP(MGEk,_Ek)); }
            float4 frag(V2F gir) : SV_Target { float4 cikti;
  float2 u=lerp(gir.vM.xz,gir.vM.xy,uYo.w)*uYz.xy+uYz.zw; float4 tx=SAMPLE_TEXTURE2D(tYuz, sampler_tYuz, u); float4 g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, gir.vM.xz*0.23), h=SAMPLE_TEXTURE2D(tGur, sampler_tGur, gir.vM.xz*1.9+gir.vM.xy*0.7);
  float3 alb=kareT(tx.rgb)*lerp(float3(1.0,1.0,1.0),kareT(gir.ton.rgb),tx.a); alb*=0.94+0.10*g.g+0.05*(h.r-0.5)*(1.0+uYo.y*3.0);
  float3 N=normalize(gir.vN+float3(h.r-0.5,0.0,h.g-0.5)*(0.05+uYo.y*0.45)), V=normalize(uGoz-gir.vW), L=uGunY; float gol=golge(gir.vW,normalize(gir.vN)); float yg=lerp(1.0,yigin(gir.vW,float3(0.0,0.0,0.0)),uYo.z); float a=gir.vE.x*yg;
  float d=doy((dot(N,L)+uYo.y*0.35)/(1.0+uYo.y*0.35))*gol; float f=1.0-max(dot(N,V),0.0);
  float3 c=alb*(uGun+cerez(gir.vW))*d*lerp(1.0,a,0.35)+alb*lerp(alb*1.1+0.05,float3(1.0,1.0,1.0),0.5+0.5*a)*lerp(uYer,uGok,N.y*0.5+0.5)*lerp(0.28,1.0,a);
  float3 H=normalize(L+V); c+=uGun*gpow(max(dot(N,H),0.0),lerp(14.0,180.0,uYo.x))*uYo.x*0.34*gol; float fr=lerp(0.04,1.0,gpow(f,5.0)); c+=ortam(reflect(-V,N),lerp(0.7,0.12,uYo.x))*fr*uYo.x*1.1*a; c+=alb*f*f*uYo.y*0.55*uGok*a;
  cikti=float4(c,1.0);
 return float4(bitir(cikti.rgb),1.0); }
            ENDHLSL
        }
    }
}
