"""Editable station forms. Metres, Blender Z up, Unity Y up. Bake normals per face corner."""
import bpy, json, math
from pathlib import Path
from mathutils import Vector
bpy.ops.wm.read_factory_settings(use_empty=True)
base=Path(__file__).resolve().parent
kit=[]
def store(name,bevel=0):
    obj=bpy.context.object
    obj.name=name
    bpy.ops.object.transform_apply(location=False,rotation=True,scale=True)
    if bevel:
        mod=obj.modifiers.new('Enamel rollover','BEVEL')
        mod.width=bevel
        mod.segments=3
        bpy.ops.object.modifier_apply(modifier=mod.name)
        for p in obj.data.polygons:p.use_smooth=True
        m=obj.modifiers.new('Face weights','WEIGHTED_NORMAL')
        m.keep_sharp=True
        bpy.ops.object.modifier_apply(modifier=m.name)
    mesh=obj.data
    mesh.calc_loop_triangles()
    uv=mesh.uv_layers.active.data
    pos=[];norm=[];tex=[]
    for t in mesh.loop_triangles:
        for i in reversed(t.loops):
            v=mesh.vertices[mesh.loops[i].vertex_index].co
            n=mesh.corner_normals[i].vector
            pos.extend((v.x,v.z,v.y));norm.extend((n.x,n.z,n.y));tex.extend(uv[i].uv)
    kit.append(dict(name=name,vertices=pos,normals=norm,uv=tex))
    obj.location.x=1.6*len(kit)
for name,b in [('Panel',.045),('Suit',.22),('Boot',.13)]:
    bpy.ops.mesh.primitive_cube_add(size=1)
    store(name,b)
for name,r,n in [('Band',.029,64),('Wire',.009,72),('Gasket',.065,32)]:
    bpy.ops.mesh.primitive_torus_add(major_radius=.5-r,minor_radius=r,major_segments=n,minor_segments=8)
    bpy.ops.object.shade_smooth()
    store(name)
for name in ['Lens','Leaf','Stone','Cowl']:
    bpy.ops.mesh.primitive_uv_sphere_add(segments=16,ring_count=10,radius=.5)
    m=bpy.context.object.data
    for v in m.vertices:
        x,y,z=v.co
        if name=='Leaf':
            v.co=(x*(.86-z), y*.24+abs(x)*.41+z*z*.6,z)
        if name=='Stone':
            v.co*=1+.16*math.sin(27*x+21*y+z*17)
        if name=='Cowl':
            v.co=(x*(1+z*.38),y,max(-.39,z))
    if name!='Stone':bpy.ops.object.shade_smooth()
    store(name)
bpy.ops.mesh.primitive_cylinder_add(vertices=24,radius=.5,depth=1)
store('Hub',.045)
bpy.ops.wm.save_as_mainfile(filepath=str(base/'Aster.blend'))
(base/'Kit.json').write_text(json.dumps(dict(forms=kit),separators=(',',':')))
