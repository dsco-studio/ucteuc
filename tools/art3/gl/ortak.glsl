uniform vec3 uGunY, uGun, uGok, uYer; uniform float uZaman; uniform vec3 uGoz; uniform vec4 uHava, uFen0, uFen1, uFen2, uFen3;
uniform sampler2D tGur, tOrtam; uniform highp sampler2DShadow tGolge; uniform mat4 uGVP;
float golge(vec3 w, vec3 n){ vec4 p=uGVP*vec4(w+n*0.03,1.0); vec3 q=p.xyz*0.5+0.5; float s=0.0; for(int i=-2;i<=2;i++) for(int j=-2;j<=2;j++) s+=texture(tGolge,vec3(q.xy+vec2(float(i),float(j))*1.4/4096.0,q.z-0.0007)); return s/25.0; }
float doy(float x){ return clamp(x,0.0,1.0); }
vec3 kare(vec3 c){ return c*(c*(c*0.305306011+0.682171111)+0.012522878); }
vec3 kareT(vec3 c){ return kare(c); }
vec3 ortam(vec3 r, float puruz){ vec4 t=textureLod(tOrtam,vec2(atan(r.x,r.z)*0.15915494+0.5,asin(clamp(r.y,-1.0,1.0))*0.31830989+0.5),puruz*6.0); return kareT(t.rgb)*(t.a*t.a*4.0)*mix(1.0,0.16,uHava.y); }
float bulut(vec3 w){ float b=texture(tGur,(w.xz-uGunY.xz*w.y)*0.017+vec2(uZaman*0.0045,uZaman*0.0016)).r; return 1.0-uHava.x*smoothstep(0.50,0.74,b); }
vec3 fen(vec4 f, vec3 w, vec3 n){ vec3 d=f.xyz-w; float k=dot(d,d); return vec3(1.0,0.58,0.22)*f.w*(doy(dot(n,d)*inversesqrt(k+0.01))*0.75+0.25)/(1.0+k*0.55); }
vec3 fenerler(vec3 w, vec3 n){ return fen(uFen0,w,n)+fen(uFen1,w,n)+fen(uFen2,w,n)+fen(uFen3,w,n); }
