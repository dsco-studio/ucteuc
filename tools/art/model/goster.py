import sys; from ortak import *; from kedi import *; import numpy as np
def birles(parca):
    V=[];F=[];N=[];C=[];G=[];o=0
    for p in parca: V.append(p[0]);F.append(np.asarray(p[1])+o);N.append(p[2]);C.append(p[3]);G.append(p[4]);o+=len(p[0])
    return np.concatenate(V),np.concatenate(F),np.concatenate(N),np.concatenate(C),np.concatenate(G)
def srgb2lin(c): return np.where(c<=0.04045,c/12.92,((c+0.055)/1.055)**2.4)
def nesne(ad,M,ton,puruz=0.42,kap=0.25):
    V,F,N,C,G=M; me=bpy.data.meshes.new(ad); me.from_pydata(V.tolist(),[],F.tolist()); me.update()
    t=R(ton); rgb=C[:,:3]*(1-C[:,3:4])+C[:,:3]*t*C[:,3:4]
    a=me.color_attributes.new('Renk','FLOAT_COLOR','POINT'); a.data.foreach_set('color',np.concatenate([srgb2lin(rgb),np.ones((len(V),1))],1).ravel())
    g=me.attributes.new('Parlak','FLOAT','POINT'); g.data.foreach_set('value',G)
    me.shade_smooth(); me.normals_split_custom_set_from_vertices(N.tolist())
    m=bpy.data.materials.get('vc') 
    if m is None:
        m=mat('vc','FFFFFF',puruz,0.4,kap,vc=True); n=m.node_tree.nodes; b=n['Principled BSDF']; at=n.new('ShaderNodeAttribute'); at.attribute_name='Parlak'
        mr=n.new('ShaderNodeMapRange'); mr.inputs[3].default_value=puruz; mr.inputs[4].default_value=0.05; m.node_tree.links.new(at.outputs['Fac'],mr.inputs[0]); m.node_tree.links.new(mr.outputs[0],b.inputs['Roughness'])
    me.materials.append(m); o=bpy.data.objects.new(ad,me); bpy.context.scene.collection.objects.link(o); return o
def kedi_orgu(adim=0.02):
    V,F=orgu(tum,(-0.5,-0.55,-0.03),(0.5,0.5,1.22),adim); N=egim(tum,V); return birles([(V,F,N,renk(V),np.zeros(len(V)))]+yuz())
if __name__=='__main__':
    M=kedi_orgu(); print('uc',len(M[0]),'ucgen',len(M[1]))
    s=temiz(); s.cycles.samples=24; isik(s,(0,0,0.5),9.5,40,19,0,'7FD3E6',boy=(1000,560))
    for i,(x,y,d,r) in enumerate([(-0.95,0,18,'FF9A3C'),(0,0,-12,'4FA8FF'),(0.95,0,40,'FF6FA3')]):
        o=nesne('k%d'%i,M,r); o.location=(x,y,0); o.rotation_euler=(0,0,math.radians(d))
    ciz(s,'/tmp/kedi1.png')
