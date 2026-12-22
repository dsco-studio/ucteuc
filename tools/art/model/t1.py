from ortak import *
import time
s=temiz(); isik(s); bpy.ops.mesh.primitive_uv_sphere_add(radius=0.6,location=(0,0,0.6)); bpy.ops.object.shade_smooth(); bpy.context.object.data.materials.append(mat('a','FF8A3D'))
t=time.time(); ciz(s,'/tmp/t1.png'); print('sure',time.time()-t)
