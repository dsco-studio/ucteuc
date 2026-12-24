// URETILDI: tools/art3/cevir_vz.py
Shader "VZ/Kanat"
{
    Properties { uTon ("Ton", Color) = (1,1,1,1) uKan ("uKan", Vector) = (0,0,0,0) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        HLSLINCLUDE
        #include "VZOrtak.hlsl"
        CBUFFER_START(UnityPerMaterial) float4 uTon; float4 uKan; CBUFFER_END
        
        

void don_(inout float2 v, float a){ float c=cos(a), s=sin(a); v=float2(v.x*c-v.y*s,v.x*s+v.y*c); }
void sekil(inout float3 p, inout float3 n, float4 c, float4 e){ float k=floor(e.y*15.9375+0.5); float ust=1.0-step(13.5,k); float sx=sign(p.x); float3 o=float3(0.34*sx,lerp(0.86,1.02,ust),0.42); float3 q=p-o; float a=lerp(uKan.y,uKan.x,ust)*sx; don_(q.xy,a); don_(n.xy,a); float b=uKan.z*sx; don_(q.xz,b); don_(n.xz,b); p=q+o; }

        float3 yerles(float3 w, float4 e){ return w; }
        ENDHLSL
        Pass
        {
            Name "Ileri" Tags { "LightMode"="UniversalForward" } Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            
            V2F vert(Giris i) { float3 p=i.p, n=i.n; sekil(p,n,i.c,i.e); return koseler(i,p,n,yerles(TransformObjectToWorld(p),i.e)); }
            float4 frag(V2F gir) : SV_Target { float4 cikti; float3 N=normalize(gir.vN), V=normalize(uGoz-gir.vW); float nv=abs(dot(N,V)); float r=gir.vC.a; float4 g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, gir.vM.xy*0.23+float2(0.1,0.3)); float dm=smoothstep(0.045,0.0,abs(g.r-0.50))*0.5; float3 c=lerp(float3(0.34,0.66,1.0),float3(0.90,0.97,1.0),0.20+0.80*r*r); float3 gun=uGun; c*=gun*0.52+uGok*0.60; if(uHava.y>0.0) c+=fenerler(gir.vW,float3(0.0,1.0,0.0))*0.35;
 float3 H=normalize(uGunY+V); c+=gun*gpow(abs(dot(N,H)),70.0)*0.8; c+=ortam(reflect(-V,N),0.1)*0.10; float kn=smoothstep(0.80,1.0,r); float a=0.46+0.34*kn+dm*0.14+0.20*kare(1.0-nv); c=lerp(c,c*float3(0.62,0.82,1.0),uKan.w); a=lerp(a,min(1.0,a*1.25+0.10*kn),uKan.w); cikti=float4(c*lerp(1.0,0.86,dm*0.6),a*uTon.a);  return float4(bitir(cikti.rgb),cikti.a); }
            ENDHLSL
        }
        Pass
        {
            Name "Golge" Tags { "LightMode"="ShadowCaster" } ZWrite On ZTest LEqual ColorMask 0 Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct G2 { float4 h : SV_POSITION; };
            G2 vert(Giris i) { G2 o; float3 p=i.p, n=i.n; sekil(p,n,i.c,i.e); o.h=golgeYer(yerles(TransformObjectToWorld(p),i.e),TransformObjectToWorldNormal(n)); return o; }
            half4 frag(G2 i) : SV_Target { return 0; }
            ENDHLSL
        }
    }
}
