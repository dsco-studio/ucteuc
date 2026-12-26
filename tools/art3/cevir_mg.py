# GLSL ilk ornekleri (gl/ortak, nesne, yuzey) -> Unity HLSL (Resources/Shader/MG*.shader). Kullanim: python3 cevir_mg.py
import re,os
K=os.path.dirname(os.path.abspath(__file__)); CIK=K+'/../../MisafirGeliyor/Assets/Misafir/Resources/Shader'; KAY=K+'/gl/'; os.makedirs(CIK,exist_ok=True)
def tex(s):
    out='';i=0
    while True:
        m=re.search(r'texture(Lod)?\(',s[i:])
        if not m: return out+s[i:]
        j=i+m.start(); k=i+m.end(); bas=k; d=1; out+=s[i:j]
        while d: d+={'(':1,')':-1}.get(s[k],0); k+=1
        ic=s[bas:k-1]; v=ic.index(','); ad=ic[:v].strip(); ek='_LOD' if m.group(1) else ''; out+=f'SAMPLE_TEXTURE2D{ek}({ad}, sampler_{ad}, {tex(ic[v+1:].strip())})'; i=k
def guvenli(s):   # pow(x,2.0) -> kare(x); diger pow -> gpow: Apple ekran kartlarinda pow(eksi, ..) NaN (siyah nokta) verir
    out='';i=0
    while True:
        m=re.search(r'\bpow\(',s[i:])
        if not m: return out+s[i:]
        j=i+m.start(); k=i+m.end(); bas=k; d=1; v=-1; out+=s[i:j]
        while d:
            if s[k]==',' and d==1: v=k
            d+={'(':1,')':-1}.get(s[k],0); k+=1
        a,b=s[bas:v],s[v+1:k-1]; out+=(f'kare({guvenli(a)})' if re.fullmatch(r'\s*2\.0*\s*',b) else f'gpow({guvenli(a)},{guvenli(b)})'); i=k
def cev(s):
    s=re.sub(r'//[^\n]*','',s); s=tex(s)
    for a,b in (('vec2','float2'),('vec3','float3'),('vec4','float4'),('mix','lerp'),('fract','frac'),('mod','fmod'),('atan','atan2')): s=re.sub(rf'\b{a}\b',b,s)
    return guvenli(s)
def oku(ad):
    s=open(KAY+ad+'.glsl').read(); s=re.sub(r'uniform[^;]*;','',s); s=re.sub(r'\bin (vec\d|float) [^;]*;','',s).replace('out vec4 cikti;',''); return cev(s)
o=oku('ortak'); o=re.sub(r'float golge\(.*?\n','',o,count=1); o=re.sub(r'float3 kareT\(.*?\}','float3 kareT(float3 c){ return c; }',o)
# yukseklik haritasi: x yakin bulanik, y genis bulanik (islemcide hazirlanir, mip yok)
o=re.sub(r'float a=SAMPLE_TEXTURE2D_LOD\(tYuk, sampler_tYuk, u,2\.6\)\.r, b=SAMPLE_TEXTURE2D_LOD\(tYuk, sampler_tYuk, u,4\.1\)\.r;','float2 q=SAMPLE_TEXTURE2D(tYuk, sampler_tYuk, u).rg; float a=q.x, b=q.y;',o); assert 'float2 q=SAMPLE_TEXTURE2D(tYuk' in o
ORT='''// URETILDI: tools/art3/cevir_mg.py (kaynak: tools/art3/gl/*.glsl). Elle duzenleme.
#ifndef MG_ORTAK
#define MG_ORTAK
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
float3 uGunY, uGun, uGok, uYer; float uZaman; float4 uCerez, uYuk;
#define uGoz _WorldSpaceCameraPos
TEXTURE2D(tGur); SAMPLER(sampler_tGur); TEXTURE2D(tOrtam); SAMPLER(sampler_tOrtam); TEXTURE2D(tCerez); SAMPLER(sampler_tCerez); TEXTURE2D(tAtlas); SAMPLER(sampler_tAtlas); TEXTURE2D(tYuk); SAMPLER(sampler_tYuk);
float golge(float3 w, float3 n){ return MainLightRealtimeShadow(TransformWorldToShadowCoord(w)); }
float3 bitir(float3 c){ c=max(c,0.0); float m=max(c.r,max(c.g,c.b)); float k=m>0.70?(0.70+(1.0-exp(-(m-0.70)/0.36))*0.30)/m:1.0; return lerp(c*k,min(m,1.0).xxx,smoothstep(1.0,2.6,m)*0.45); }
float3 _LightDirection;
float4 golgeYer(float3 w, float3 n){ float4 h=TransformWorldToHClip(ApplyShadowBias(w,n,_LightDirection));
#if UNITY_REVERSED_Z
  h.z=min(h.z,UNITY_NEAR_CLIP_VALUE);
#else
  h.z=max(h.z,UNITY_NEAR_CLIP_VALUE);
#endif
  return h; }
float kare(float x){ return x*x; }
float gpow(float a, float b){ return pow(max(abs(a),1e-6),b); }
float3 gpow(float3 a, float3 b){ return pow(max(abs(a),1e-6),b); }
struct Giris { float3 p : POSITION; float4 n : NORMAL; float4 c : COLOR; float4 e : TEXCOORD0; float2 u : TEXCOORD1; UNITY_VERTEX_INPUT_INSTANCE_ID };
struct V2F { float4 h : SV_POSITION; float3 vW : TEXCOORD0; float3 vN : TEXCOORD1; float3 vM : TEXCOORD2; float3 vNo : TEXCOORD3; float4 vC : COLOR0; float4 vE : TEXCOORD4; float2 vU : TEXCOORD5; nointerpolation float4 ton : TEXCOORD6; nointerpolation float4 ek : TEXCOORD7; };
V2F koseler(Giris i, float3 w, float4 ton, float4 ek){ V2F o; o.vW=w; o.h=TransformWorldToHClip(w); o.vN=TransformObjectToWorldNormal(i.n.xyz); o.vM=i.p; o.vNo=i.n.xyz; o.vC=i.c; o.vE=i.e; o.vU=float2(i.u.x,1.0-i.u.y); o.ton=ton; o.ek=ek; return o; }
'''
open(f'{CIK}/MGOrtak.hlsl','w').write(ORT+o+'\n#endif\n')
def ana(ad,son):
    s=oku(ad); i=s.index('void main()'); on,g=s[:i].strip(),s[i:]; g=re.sub(r'void main\(\)\s*\{','{ float4 cikti;',g,count=1).rstrip(); assert g.endswith('}'); g=g[:-1]+' '+son+' }'
    for v in ('vW','vN','vM','vNo','vC','vE','vU'): g=re.sub(rf'\b{v}\b','gir.'+v,g)
    g=re.sub(r'\buTon\b','gir.ton',g); g=re.sub(r'\buEk\b','gir.ek',g); return on,g
SAB='''// URETILDI: tools/art3/cevir_mg.py
Shader "MG/%(AD)s"
{
    Properties { _Ton ("Ton", Color) = (1,1,1,1) _Ek ("Ek: karart, isi, beyaz, -", Vector) = (0,0,0,0) %(PR)s }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        HLSLINCLUDE
        #include "MGOrtak.hlsl"
        %(CB)s
        UNITY_INSTANCING_BUFFER_START(MGEk)
            UNITY_DEFINE_INSTANCED_PROP(float4, _Ton)
            UNITY_DEFINE_INSTANCED_PROP(float4, _Ek)
        UNITY_INSTANCING_BUFFER_END(MGEk)
        %(TX)s
        ENDHLSL
        Pass
        {
            Name "Ileri" Tags { "LightMode"="UniversalForward" } Cull %(CU)s
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_instancing
            V2F vert(Giris i) { UNITY_SETUP_INSTANCE_ID(i); return koseler(i,TransformObjectToWorld(i.p),UNITY_ACCESS_INSTANCED_PROP(MGEk,_Ton),UNITY_ACCESS_INSTANCED_PROP(MGEk,_Ek)); }
            float4 frag(V2F gir) : SV_Target %(F)s
            ENDHLSL
        }
%(GP)s    }
}
'''
GOL='''        Pass
        {
            Name "Golge" Tags { "LightMode"="ShadowCaster" } ZWrite On ZTest LEqual ColorMask 0 Cull Back
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            struct G2 { float4 h : SV_POSITION; };
            G2 vert(Giris i) { UNITY_SETUP_INSTANCE_ID(i); G2 o; float3 w=TransformObjectToWorld(i.p); o.h=golgeYer(w,TransformObjectToWorldNormal(i.n.xyz)); return o; }
            half4 frag(G2 i) : SV_Target { return 0; }
            ENDHLSL
        }
'''
def yaz(AD,src,PR='',CB='',TX='',GP='',CU='Back'):
    on,f=ana(src,'return float4(bitir(cikti.rgb),1.0);'); tx=' '.join(f'TEXTURE2D({t}); SAMPLER(sampler_{t});' for t in TX.split()); open(f'{CIK}/MG{AD}.shader','w').write(SAB%dict(AD=AD,PR=PR,CB=CB,TX=tx,F=f,GP=GP,CU=CU))
yaz('Nesne','nesne',GP=GOL)
yaz('Yuzey','yuzey',PR='tYuz ("Doku", 2D) = "white" {} uYz ("Olcek, kayma", Vector) = (1,1,0,0) uYo ("Parlak, hav, yigin, dik", Vector) = (0.5,0,1,0)',CB='CBUFFER_START(UnityPerMaterial) float4 uYz; float4 uYo; CBUFFER_END',TX='tYuz')
def denetle(ad,t):   # iPhone guvencesi: dizi, dongu, parca atma yok
    t=re.sub(r'//[^\n]*','',t); assert not re.search(r'\b(for|while)\s*\(',t), ad+': dongu var'; assert not re.search(r'float[234]?\s+\w+\[',t), ad+': dizi var'; assert not re.search(r'\b(discard|clip)\b',t), ad+': parca atma var'
for f in os.listdir(CIK):
    if f.startswith('MG') and f.endswith(('.shader','.hlsl')): denetle(f,open(f'{CIK}/{f}').read())
print(sorted(os.listdir(CIK)))
