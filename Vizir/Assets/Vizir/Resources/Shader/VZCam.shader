// URETILDI: tools/art3/cevir_vz.py
Shader "VZ/Cam"
{
    Properties { uTon ("Ton", Color) = (1,1,1,1) _Cull ("Yuz", Float) = 2 uCam ("uCam", Vector) = (0,0,0,0) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        HLSLINCLUDE
        #include "VZOrtak.hlsl"
        CBUFFER_START(UnityPerMaterial) float4 uTon; float4 uCam; CBUFFER_END
        
        void sekil(inout float3 p, inout float3 n, float4 c, float4 e){}
        float3 yerles(float3 w, float4 e){ return w; }
        ENDHLSL
        Pass
        {
            Name "Ileri" Tags { "LightMode"="UniversalForward" } Blend One OneMinusSrcAlpha ZWrite Off Cull [_Cull]
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            
            V2F vert(Giris i) { float3 p=i.p, n=i.n; sekil(p,n,i.c,i.e); return koseler(i,p,n,yerles(TransformObjectToWorld(p),i.e)); }
            float4 frag(V2F gir) : SV_Target { float4 cikti; float3 V=normalize(uGoz-gir.vW); float on=uCam.x; float3 N=normalize(gir.vN)*(on>0.5?1.0:-1.0); float nv=abs(dot(N,V)); float f=gpow(1.0-nv,2.6); float3 R=reflect(-V,N); float3 o=ortam(R,0.03); float ken=smoothstep(0.50,0.06,nv); float al=lerp(0.012,0.40,ken)*lerp(0.50,1.0,on); float3 c=float3(0.60,0.74,0.80)*al*lerp(0.55,1.0,ken)*(uGok+uGun*0.4); c+=max(o-float3(0.45,0.45,0.45),float3(0.0,0.0,0.0))*lerp(0.10,0.45,f)*lerp(0.35,1.0,on)+o*f*0.40*lerp(0.4,1.0,on); float3 H=normalize(uGunY+V); c+=uGun*gpow(max(dot(N,H),0.0),420.0)*2.4*on+uGun*gpow(max(dot(N,H),0.0),40.0)*0.16*on; float kn=(nv-0.24)/0.06; c+=float3(1.0,1.0,1.0)*exp(-kn*kn)*0.20*lerp(0.35,1.0,on); cikti=float4(c,al);  return float4(bitir(cikti.rgb),cikti.a); }
            ENDHLSL
        }
    }
}
