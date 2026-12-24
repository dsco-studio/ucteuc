uniform sampler2D tParca; in vec3 vW, vN, vM, vNo; in vec4 vC, vE; out vec4 cikti;
void main(){ vec4 t=texture(tParca,vE.xy); float a=t.a*vC.a; cikti=vec4(kare(t.rgb)*vC.rgb*a,a*(1.0-vE.z)); }
