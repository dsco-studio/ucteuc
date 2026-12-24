# GLSL kaynaklar (gl/*.glsl) -> Unity HLSL (Resources/Shader/VZ*.shader). Kullanim: python3 cevir_vz.py
import re,sys,os
K=os.path.dirname(os.path.abspath(__file__)); KAY=K+'/gl/'; CIK=K+'/../../Vizir/Assets/Vizir/Resources/Shader'; os.makedirs(CIK,exist_ok=True)
def tex(s):
    out='';i=0
    while True:
        m=re.search(r'\btexture(Lod)?\(',s[i:])
        if not m: return out+s[i:]
        j=i+m.start(); k=i+m.end(); bas=k; d=1; out+=s[i:j]
        while d: d+={'(':1,')':-1}.get(s[k],0); k+=1
        ic=s[bas:k-1]; v=ic.index(','); ad=ic[:v].strip(); ek='_LOD' if m.group(1) else ''; out+=f'SAMPLE_TEXTURE2D{ek}({ad}, sampler_{ad}, {tex(ic[v+1:].strip())})'; i=k
def guvenli(s):   # pow(x,2.0) -> kare(x); diger pow -> gpow (Apple ekran kartlarinda pow(eksi, ..) NaN verir)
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
    for a,b in (('vec2','float2'),('vec3','float3'),('vec4','float4'),('mix','lerp'),('fract','frac'),('atan','atan2'),('inversesqrt','rsqrt')): s=re.sub(rf'\b{a}\b',b,s)
    return guvenli(s)
def oku(ad):
    s=open(KAY+ad+'.glsl').read(); m=re.search(r'//KOSE\{(.*?)//KOSE\}',s,re.S); ks=''
    if m: ks=m.group(1); s=s.replace(m.group(0),''); ks=cev(re.sub(r'uniform[^;]*;','',ks))
    s=re.sub(r'//[^\n]*','',s); s=re.sub(r'uniform[^;]*;','',s); s=re.sub(r'\bin (vec\d|float) [^;]*;','',s).replace('out vec4 cikti;',''); return cev(s),ks
o,_=oku('ortak'); o=re.sub(r'float golge\(.*?\n','',o,count=1); o=re.sub(r'float3 kareT\(.*?\}','float3 kareT(float3 c){ return c; }',o)
ORT='''// URETILDI: tools/art3/cevir_vz.py (kaynak: tools/art3/gl/*.glsl). Elle duzenleme.
#ifndef VZ_ORTAK
#define VZ_ORTAK
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
float3 uGunY, uGun, uGok, uYer; float uZaman; float4 uHava, uFen0, uFen1, uFen2, uFen3, uSis, uSisR;
#define uGoz _WorldSpaceCameraPos
TEXTURE2D(tGur); SAMPLER(sampler_tGur); TEXTURE2D(tOrtam); SAMPLER(sampler_tOrtam);
float golge(float3 w, float3 n){ return MainLightRealtimeShadow(TransformWorldToShadowCoord(w)); }
float3 sis(float3 c, float3 w){ float d=max(length(w-uGoz)-uSis.x,0.0)*uSis.y; return lerp(uSisR.rgb,c,exp(-d*d)); }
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
struct Giris { float3 p : POSITION; float3 n : NORMAL; float4 c : COLOR; float4 e : TEXCOORD0; };
struct V2F { float4 h : SV_POSITION; float3 vW : TEXCOORD0; float3 vN : TEXCOORD1; float3 vM : TEXCOORD2; float3 vNo : TEXCOORD3; float4 vC : COLOR0; float4 vE : TEXCOORD4; };
V2F koseler(Giris i, float3 p, float3 n, float3 w){ V2F o; o.vW=w; o.h=TransformWorldToHClip(w); o.vN=TransformObjectToWorldNormal(n); o.vM=p; o.vNo=n; o.vC=i.c; o.vE=i.e; return o; }
'''
open(f'{CIK}/VZOrtak.hlsl','w').write(ORT+o+'\n#endif\n')
LMB='''#pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH'''
def ana(s,son,degis=()):
    i=s.index('void main()'); on,g=s[:i].strip(),s[i:]; g=re.sub(r'void main\(\)\s*\{','{ float4 cikti;',g,count=1).rstrip(); assert g.endswith('}'); g=g[:-1]+' '+son+' }'
    for a,b in degis: g=re.sub(rf'\b{a}\b',b,g); on=re.sub(rf'\b{a}\b',b,on)
    for v in ('vW','vN','vM','vNo','vC','vE'): g=re.sub(rf'\b{v}\b','gir.'+v,g)
    return on,g
SAB='''// URETILDI: tools/art3/cevir_vz.py
Shader "VZ/%(AD)s"
{
    Properties { %(PR)s }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="%(RT)s" "Queue"="%(Q)s" }
        HLSLINCLUDE
        #include "VZOrtak.hlsl"
        CBUFFER_START(UnityPerMaterial) %(CB)s CBUFFER_END
        %(TX)s
        %(KS)s
        ENDHLSL
        Pass
        {
            Name "Ileri" Tags { "LightMode"="UniversalForward" } %(DUR)s
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            %(LMB)s
            %(ON)s
            %(VERT)s
            float4 frag(V2F gir) : SV_Target %(F)s
            ENDHLSL
        }
%(GP)s    }
}
'''
GOL='''        Pass
        {
            Name "Golge" Tags { "LightMode"="ShadowCaster" } ZWrite On ZTest LEqual ColorMask 0 Cull %(C)s
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct G2 { float4 h : SV_POSITION; };
            %(GV)s
            half4 frag(G2 i) : SV_Target { return 0; }
            ENDHLSL
        }
'''
VERT='V2F vert(Giris i) { float3 p=i.p, n=i.n; sekil(p,n,i.c,i.e); return koseler(i,p,n,yerles(TransformObjectToWorld(p),i.e)); }'
GV='G2 vert(Giris i) { G2 o; float3 p=i.p, n=i.n; sekil(p,n,i.c,i.e); o.h=golgeYer(yerles(TransformObjectToWorld(p),i.e),TransformObjectToWorldNormal(n)); return o; }'
BOS='void sekil(inout float3 p, inout float3 n, float4 c, float4 e){}'; DUZY='float3 yerles(float3 w, float4 e){ return w; }'
# ruzgar: e.y agirligiyla savrulan ot, yaprak, cicek
RUZ='float3 yerles(float3 w, float4 e){ float a=uZaman; float s=sin(a*1.7+w.x*0.8+w.z*0.6)*0.5+sin(a*3.3+w.x*2.1+w.z*0.9)*0.22; return w+float3(s,-0.10*s*s,cos(a*1.4+w.z*1.1+w.x*0.4)*0.30)*e.y*uHava.z; }'
def yaz(AD,src,PR,CB,TX='',RT='Opaque',Q='Geometry',DUR='Cull [_Cull]',GOLGE=None,say=False,sonek='',yer=DUZY,sisli=False,vert=VERT,gv=GV,degis=(),ekh=''):
    s,ks=oku(src); son=sonek+(' cikti.rgb=sis(cikti.rgb,vW);' if sisli else '')+(' return float4(bitir(cikti.rgb),cikti.a);' if say else ' return float4(bitir(cikti.rgb),1.0);'); on,f=ana(s,son.strip(),degis)
    tx=' '.join(f'TEXTURE2D({t}); SAMPLER(sampler_{t});' for t in TX.split()); ks=(ks or BOS)+'\n        '+yer+ekh
    open(f'{CIK}/VZ{AD}.shader','w').write(SAB%dict(AD=AD,PR=PR,RT=RT,Q=Q,CB=CB,TX=tx,KS=ks,DUR=DUR,LMB=LMB,ON=on,F=f,VERT=vert,GP=GOL%dict(C=GOLGE,GV=gv) if GOLGE else ''))
yaz('Nesne','nesne','uTon ("Ton", Color) = (1,1,1,1) _Isi ("Vurgu", Float) = 0 _Cull ("Yuz", Float) = 2','float4 uTon; float _Isi;',GOLGE='Off',sonek='cikti.rgb+=cikti.rgb*_Isi;',yer=RUZ,sisli=True)
V4=lambda *a: (' '.join(f'{x} ("{x}", Vector) = (0,0,0,0)' for x in a),' '.join(f'float4 {x};' for x in a))
p,c=V4('uBas','uKol','uYuz','uGov'); yaz('Ari','ari','uTon ("Ton", Color) = (1,1,1,1) '+p,'float4 uTon; '+c,DUR='Cull Back',GOLGE='Off',sisli=True)
p,c=V4('uKan'); yaz('Kanat','kanat','uTon ("Ton", Color) = (1,1,1,1) '+p,'float4 uTon; '+c,RT='Transparent',Q='Transparent',DUR='Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Off',GOLGE='Off',say=True)
yaz('Cimen','cimen','uTon ("Ton", Color) = (1,1,1,1) uRenk1 ("Koyu", Color) = (0.27,0.56,0.16,1) uRenk2 ("Acik", Color) = (0.55,0.80,0.26,1) uRenk3 ("Leke", Color) = (0.80,0.93,0.45,1) uYol ("Yol", Color) = (0.90,0.78,0.55,1)','float4 uTon; float4 uRenk1; float4 uRenk2; float4 uRenk3; float4 uYol;',DUR='Cull Back',sisli=True)
# petek gozu: goze ozel veriler uc noktada (dizi yok)
GG='struct GirisG { float3 p : POSITION; float3 n : NORMAL; float4 c : COLOR; float4 e : TEXCOORD0; float4 t : TEXCOORD1; float4 d : TEXCOORD2; float2 l : TEXCOORD3; };\n        struct V2G { float4 h : SV_POSITION; float3 vW : TEXCOORD0; float3 vN : TEXCOORD1; float2 vL : TEXCOORD2; float4 vC : COLOR0; float4 vE : TEXCOORD4; float4 vT : TEXCOORD5; float4 vD : TEXCOORD6; };'
s,ks=oku('goz'); s=s.replace('kareT(','kare(')   # goz rengi uc noktadan gelir (sRGB): burada dogrusala cevrilir
ks='float sekilY(float2 l, float4 uT, float4 uD){ float r=length(l); float s=1.0-smoothstep(0.0,0.40,r); return uT.w*(0.030+0.034*s)*(1.0-uD.x)+uD.x*0.020; }'
on,f=ana(s,'return float4(bitir(cikti.rgb),1.0);',(('vM.xz','gir.vL'),('uT','gir.vT'),('uD','gir.vD'))); f=f.replace('gir.vM.xz','gir.vL'); assert 'vM' not in f,f
# uHava, uFen.. duz kalir; uT/uD yalniz tam kelime eslesir
VG='V2G vert(GirisG i) { V2G o; float3 w=TransformObjectToWorld(i.p); w.y+=i.e.y>0.5?sekilY(i.l,i.t,i.d)*uOlc.x:0.0; o.vW=w; o.h=TransformWorldToHClip(w); o.vN=i.n; o.vL=i.l; o.vC=i.c; o.vE=i.e; o.vT=i.t; o.vD=i.d; return o; }'
GG2='G2 vert(GirisG i) { G2 o; float3 w=TransformObjectToWorld(i.p); w.y+=i.e.y>0.5?sekilY(i.l,i.t,i.d)*uOlc.x:0.0; o.h=golgeYer(w,i.n); return o; }'
open(f'{CIK}/VZGoz.shader','w').write((SAB%dict(AD='Goz',PR='uOlc ("goz boyu", Vector) = (1,0,0,0)',RT='Opaque',Q='Geometry',CB='float4 uOlc;',TX='',KS=GG+'\n        '+ks,DUR='Cull Back',LMB=LMB,ON=on,F=f,VERT=VG,GP=GOL%dict(C='Off',GV=GG2))).replace('frag(V2F gir)','frag(V2G gir)'))
# harf: atlas dikdortgenleri (renk uc noktada)
s,_=oku('harf'); s=s.replace('kareT(','kare('); s=s.replace('float2 uv=uUv.xy+(vM.xz+0.5)*uUv.zw;',''); on,f=ana(s,'return float4(bitir(cikti.rgb),cikti.a);',(('uTon','gir.c'),('uv','gir.uv'))); f=f.replace('gir.vW','gir.w')
GH='struct GirisH { float3 p : POSITION; float4 c : COLOR; float2 uv : TEXCOORD0; };\n        struct V2H { float4 h : SV_POSITION; float3 w : TEXCOORD0; float2 uv : TEXCOORD1; float4 c : COLOR0; };'
VH='V2H vert(GirisH i) { V2H o; o.w=TransformObjectToWorld(i.p); o.h=TransformWorldToHClip(o.w); float4 on=TransformWorldToHClip(o.w+normalize(uGoz-o.w)*0.07); o.h.z=on.z/on.w*o.h.w; o.uv=i.uv; o.c=i.c; return o; }'
open(f'{CIK}/VZHarf.shader','w').write((SAB%dict(AD='Harf',PR='tHarf ("Harf", 2D) = "black" {}',RT='Transparent',Q='Transparent',CB='float4 uBos;',TX='TEXTURE2D(tHarf); SAMPLER(sampler_tHarf);',KS=GH,DUR='Blend One OneMinusSrcAlpha ZWrite Off Cull Off',LMB=LMB,ON=on,F=f,VERT=VH,GP='')).replace('frag(V2F gir)','frag(V2H gir)').replace('uBos ("','uBos ("').replace('Properties { tHarf','Properties { uBos ("-", Vector) = (0,0,0,0) tHarf'))
SY='Blend One OneMinusSrcAlpha ZWrite Off Cull [_Cull]'
p,c=V4('uCam'); yaz('Cam','cam','uTon ("Ton", Color) = (1,1,1,1) _Cull ("Yuz", Float) = 2 '+p,'float4 uTon; '+c,RT='Transparent',Q='Transparent',DUR=SY,say=True)
p,c=V4('uBal'); yaz('Bal','balic','uTon ("Ton", Color) = (1,1,1,1) '+p,'float4 uTon; '+c,DUR='Cull Back',GOLGE='Off')
p,c=V4('uUst','uAlt','uGunes'); yaz('Gok','gok','uTon ("Ton", Color) = (1,1,1,1) '+p.replace('uUst ("uUst", Vector) = (0,0,0,0)','uUst ("Ust", Color) = (0.36,0.66,0.96,1)').replace('uAlt ("uAlt", Vector) = (0,0,0,0)','uAlt ("Alt", Color) = (0.86,0.95,0.98,1)'),'float4 uTon; '+c,DUR='Cull Off ZWrite Off',Q='Background')
open(f'{CIK}/VZEfekt.shader','w').write('''// URETILDI: tools/art3/cevir_vz.py  parcaciklar (on carpilmis renk; alfa 0 ise ekleyerek parlar)
Shader "VZ/Efekt"
{
    Properties { _Atlas ("Atlas", 2D) = "white" {} }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" } Blend One OneMinusSrcAlpha ZWrite Off Cull Off
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            TEXTURE2D(_Atlas); SAMPLER(sampler_Atlas);
            CBUFFER_START(UnityPerMaterial) float4 _Atlas_ST; CBUFFER_END
            struct A { float3 p : POSITION; float4 c : COLOR; float3 u : TEXCOORD0; };
            struct B { float4 h : SV_POSITION; float4 c : COLOR0; float3 u : TEXCOORD0; };
            B vert(A i) { B o; o.h=TransformObjectToHClip(i.p); o.c=i.c; o.u=i.u; return o; }
            half4 frag(B i) : SV_Target { half4 t=SAMPLE_TEXTURE2D(_Atlas,sampler_Atlas,i.u.xy); half a=t.a*i.c.a; return half4(t.rgb*i.c.rgb*a,a*(1.0-i.u.z)); }
            ENDHLSL
        }
    }
}
''')
# iPhone guvencesi: uretilen hicbir golgelendiricide dizi, dongu ya da parca atma olmasin
for f in sorted(os.listdir(CIK)):
    if f.startswith('VZ') and f.endswith(('.shader','.hlsl')):
        t=re.sub(r'//[^\n]*','',open(f'{CIK}/{f}').read()); assert not re.search(r'\b(for|while)\s*\(',t), f+': dongu var'; assert not re.search(r'\b(float|half|int)[234]?\s+\w+\[',t), f+': dizi var'; assert not re.search(r'\b(discard|clip)\b',t), f+': parca atma var'; assert 'gl_' not in t,f+': gl_ kaldi'
print([f for f in sorted(os.listdir(CIK)) if not f.endswith('.meta')])
