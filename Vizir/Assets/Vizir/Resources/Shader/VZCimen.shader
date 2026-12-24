// URETILDI: tools/art3/cevir_vz.py
Shader "VZ/Cimen"
{
    Properties { uTon ("Ton", Color) = (1,1,1,1) uRenk1 ("Koyu", Color) = (0.27,0.56,0.16,1) uRenk2 ("Acik", Color) = (0.55,0.80,0.26,1) uRenk3 ("Leke", Color) = (0.80,0.93,0.45,1) uYol ("Yol", Color) = (0.90,0.78,0.55,1) }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "VZOrtak.hlsl"
        CBUFFER_START(UnityPerMaterial) float4 uTon; float4 uRenk1; float4 uRenk2; float4 uRenk3; float4 uYol; CBUFFER_END
        
        void sekil(inout float3 p, inout float3 n, float4 c, float4 e){}
        float3 yerles(float3 w, float4 e){ return w; }
        ENDHLSL
        Pass
        {
            Name "Ileri" Tags { "LightMode"="UniversalForward" } Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            
            V2F vert(Giris i) { float3 p=i.p, n=i.n; sekil(p,n,i.c,i.e); return koseler(i,p,n,yerles(TransformObjectToWorld(p),i.e)); }
            float4 frag(V2F gir) : SV_Target { float4 cikti; float4 g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, gir.vW.xz*0.047); float4 h=SAMPLE_TEXTURE2D(tGur, sampler_tGur, gir.vW.xz*0.27); float4 k=SAMPLE_TEXTURE2D(tGur, sampler_tGur, gir.vW.xz*float2(2.1,1.35)); float4 l=SAMPLE_TEXTURE2D(tGur, sampler_tGur, gir.vW.xz*float2(5.3,2.6)+0.37); float t=0.42*g.r+0.34*h.g+0.30*k.r+0.16*l.g-0.12; float3 a=lerp(kareT(uRenk1.rgb),kareT(uRenk2.rgb),clamp(t,0.0,1.0)); float be=smoothstep(0.78,0.86,k.b)*smoothstep(0.50,0.68,h.r); a=lerp(a,kareT(uRenk3.rgb),be*0.55); a*=0.90+0.20*smoothstep(0.35,0.75,l.r); float yo=smoothstep(0.42,0.56,(1.0-gir.vC.r)+(k.g-0.5)*0.55+(h.b-0.5)*0.25); a=lerp(a,kareT(uYol.rgb)*(0.86+0.26*k.r)*(0.92+0.16*l.g),yo);
 float3 N=normalize(float3((k.r-0.5)*0.55+(l.r-0.5)*0.35,1.0,(k.g-0.5)*0.55+(l.g-0.5)*0.35)+gir.vN-float3(0.0,1.0,0.0)); float gol=golge(gir.vW,float3(0.0,1.0,0.0)); float3 gun=uGun*bulut(gir.vW); float d=doy((dot(N,uGunY)+0.35)/1.35)*gol; float3 c=a*(gun*d+uGok*0.80); if(uHava.y>0.0) c+=a*fenerler(gir.vW,N); cikti=float4(c,1.0);  cikti.rgb=sis(cikti.rgb,gir.vW); return float4(bitir(cikti.rgb),1.0); }
            ENDHLSL
        }
    }
}
