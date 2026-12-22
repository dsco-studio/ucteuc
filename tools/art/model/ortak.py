import bpy, math, sys, os
from mathutils import Vector, Matrix
import addon_utils
def temiz():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    try: addon_utils.enable('cycles', default_set=True)
    except Exception as e: print('cycles', e)
    s = bpy.context.scene; s.render.engine = 'CYCLES'; c = s.cycles
    c.device = 'CPU'; c.samples = 48; c.use_denoising = True; c.max_bounces = 5
    s.view_settings.view_transform = 'Standard'; s.view_settings.look = 'None'
    s.render.film_transparent = False
    return s
def h(x, a=1):   # sRGB hex -> dogrusal
    v = [int(x[i:i+2], 16)/255 for i in (0, 2, 4)]
    return tuple([(c/12.92 if c <= 0.04045 else ((c+0.055)/1.055)**2.4) for c in v] + [a])
def mat(ad, renk, puruz=0.45, spek=0.4, kaplama=0.0, isik=None, vc=False):
    m = bpy.data.materials.new(ad); m.use_nodes = True; n = m.node_tree.nodes; b = n.get('Principled BSDF')
    b.inputs['Base Color'].default_value = h(renk) if isinstance(renk, str) else renk
    b.inputs['Roughness'].default_value = puruz
    b.inputs['Specular IOR Level'].default_value = spek
    b.inputs['Coat Weight'].default_value = kaplama; b.inputs['Coat Roughness'].default_value = 0.15
    if isik: b.inputs['Emission Color'].default_value = h(isik); b.inputs['Emission Strength'].default_value = 1
    if vc:
        a = n.new('ShaderNodeVertexColor'); a.layer_name = 'Renk'; m.node_tree.links.new(a.outputs['Color'], b.inputs['Base Color'])
    return m
def isik(s, kamera_hedef=(0,0,0.5), uzak=9, egim=52, fov=24, donus=0, zemin='7FD3E6', gun=3.2, ortam=0.9, boy=(640,640)):
    w = bpy.data.worlds.new('W'); s.world = w; w.use_nodes = True
    w.node_tree.nodes['Background'].inputs[0].default_value = h('DCEBFF'); w.node_tree.nodes['Background'].inputs[1].default_value = ortam
    l = bpy.data.lights.new('G', 'SUN'); l.energy = gun; l.angle = 0.12; l.color = (1, 0.94, 0.84); o = bpy.data.objects.new('G', l); o.rotation_euler = (math.radians(38), math.radians(-28), math.radians(20)); s.collection.objects.link(o)
    c = bpy.data.cameras.new('K'); c.lens_unit = 'FOV'; c.angle = math.radians(fov); k = bpy.data.objects.new('K', c); s.collection.objects.link(k)
    e = math.radians(egim); d = math.radians(donus); t = Vector(kamera_hedef); k.location = t + Vector((math.sin(d)*math.cos(e), -math.cos(d)*math.cos(e), math.sin(e))) * uzak
    k.rotation_euler = (t - k.location).to_track_quat('-Z', 'Y').to_euler(); s.camera = k
    s.render.resolution_x, s.render.resolution_y = boy
    if zemin:
        bpy.ops.mesh.primitive_plane_add(size=80); p = bpy.context.object; p.data.materials.append(mat('zemin', zemin, 0.8, 0.1)); return p
def ciz(s, yol): s.render.filepath = yol; bpy.ops.render.render(write_still=True)
