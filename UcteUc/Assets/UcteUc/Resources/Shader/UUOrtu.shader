// URETILDI: tools/art3/cevir_uu.py
Shader "UU/Ortu"
{
    Properties { uTon ("Ton", Color) = (1,1,1,1) uO1 ("Zemin", Color) = (0.05,0.33,0.38,0.5) uO2 ("Kenar", Color) = (0.6,0.1,0.2,1) uO3 ("Motif", Color) = (1,0.9,0.7,1) uO4 ("Cizgi", Color) = (0.9,0.7,0.3,1) uOl ("En, boy, serit, mip", Vector) = (9,13,0.75,1) tLale ("Lale", 2D) = "black" {} tDam ("Damask", 2D) = "black" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "UUOrtak.hlsl"
        CBUFFER_START(UnityPerMaterial) float4 uTon; float4 uO1; float4 uO2; float4 uO3; float4 uO4; float4 uOl; CBUFFER_END
        TEXTURE2D(tLale); SAMPLER(sampler_tLale); TEXTURE2D(tDam); SAMPLER(sampler_tDam);
        float3 Yer(Giris i) { return TransformObjectToWorld(i.p); }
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
            
            V2F vert(Giris i) { UNITY_SETUP_INSTANCE_ID(i); return koseler(i,Yer(i)); }
            float4 frag(V2F gir) : SV_Target { float4 cikti;
  float2 p=float2(gir.vM.x*uOl.x,gir.vM.z*uOl.y); float2 e=uOl.xy*0.5-abs(p); float s=uOl.z, en=min(e.x,e.y), w=0.012;
  float bant=smoothstep(-w,w,s-en);
  
  float2 uz=max(uOl.xy-2.0*s,float2(0.1,0.1)); float yanda=step(e.x,e.y); float boy=lerp(uz.x,uz.y,yanda), t=lerp(p.x,p.y,yanda); float n=max(1.0,floor(boy/(s*1.12)+0.5)); float h=(t/boy+0.5)*n; float kose=step(max(e.x,e.y),s);
  float2 q=lerp(float2(frac(h),en/s),e/s,kose); q=(q-0.5)*lerp(1.42,1.12,kose)+0.5; float ic=step(0.0,q.x)*step(q.x,1.0)*step(0.0,q.y)*step(q.y,1.0); float m=SAMPLE_TEXTURE2D_LOD(tLale, sampler_tLale, float2(q.x*0.5+0.5*kose,q.y),uOl.w).r*ic*bant;
  float d=SAMPLE_TEXTURE2D(tDam, sampler_tDam, p*0.27+0.13).r;
  float c1=1.0-smoothstep(-w,w,abs(en-s*0.10)-s*0.030), c2=1.0-smoothstep(-w,w,abs(en-s*1.03)-s*0.045), c3=1.0-smoothstep(-w,w,abs(en-s*1.42)-s*0.020);
  float fe=fmod(floor(h)+kose,2.0);
  float3 alb=lerp(kareT(uO1.rgb)*(1.0+(d-0.30)*uO1.w),kareT(uO2.rgb)*(0.94+0.12*d),bant); alb=lerp(alb,lerp(kareT(uO3.rgb),kareT(uO4.rgb),fe*0.75),m); alb=lerp(alb,kareT(uO4.rgb),max(max(c1,c2),c3*0.85));
  float4 g=SAMPLE_TEXTURE2D(tGur, sampler_tGur, gir.vW.xz*1.7); float4 z4=SAMPLE_TEXTURE2D(tGur, sampler_tGur, gir.vW.xz*0.22); alb*=0.84+0.18*g.r+0.12*z4.g;
  float3 N=normalize(normalize(gir.vN)+float3(g.r-0.5,0.0,g.g-0.5)*0.22), V=normalize(uGoz-gir.vW); float gol=golge(gir.vW,normalize(gir.vN)); float df=doy((dot(N,uGunY)+0.35)/1.35)*gol; float f=1.0-max(dot(N,V),0.0);
  float3 z=cerez(gir.vW); float3 c=alb*((uGun+z*3.2)*df+lerp(uYer,uGok,0.9)); c+=alb*(f*f*0.6)*uGok; c+=z*(0.10*gol); cikti=float4(c,1.0);
 return float4(bitir(cikti.rgb),1.0); }
            ENDHLSL
        }
    }
}
