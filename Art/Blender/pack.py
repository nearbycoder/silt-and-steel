"""Build the Blender library and write evaluated triangles to the Unity resource pack."""
import struct, os
from mathutils.bvhtree import BVHTree
from pathlib import Path
source=Path(__file__).resolve().parent
for library in ["foundry", "iron", "runninggear", "transport", "trucks", "hauler", "loader", "valley", "crossing", "plant", "shift", "tools", "portraits", "outerwear", "gloves", "crew", "pay", "erratics", "assay", "fleet", "service", "separation"]:
    p=source/(library+".py")
    if p.exists(): exec(compile(p.read_text(),str(p),'exec'))
office();garage();wall_tent();stores();signs();wilderness()
test_tray();test_motor();cores();cones();handplants()
for rig in ('Mini','Excavator','Shovel'): digger(rig)
loader()
p=source/'works.py'
exec(compile(p.read_text(),str(p),'exec'))
outfit()
for library in ('sections','heritage'):
    p=source/(library+'.py')
    exec(compile(p.read_text(),str(p),'exec'))
for modelName, part in models.items():
    coll=bpy.data.collections.new(modelName)
    scene.collection.children.link(coll)
    part.build(coll,modelName)

def text(file,s):
    d=s.encode('ascii')
    file.write(struct.pack('B',len(d))+d)
def stock(name,root):
    if root=='Scale':
        if name in ('elm1','elm2','elm3','elm4'):return 23
        if name in ('gilt','aurum','ochre','honey','sedge','hot','gold','electrum'):return 114
        if name=='spun':return 117
        if name=='burnished':return 118
        if name=='machined':return 119
        if name=='drawsteel':return 121
    if name in ('gneiss','chert','amphibole','gneisscut','calcite','contact','lime','musco','riverstone',
                'slatecut','hornfels','schist','washout','band','dike','freshrock','pitface','wedge','umber'):return 34
    if name in ('wearpad','rustspot','limonite','slag','rivetsteel','scuff','grill','soiledrim','oilmark','patina'):return 48
    if name in ('rubberlug','ribscrub'):return 54
    if name in ('rubberwall','sidewall','mouldletter','valve'):return 55
    if name in ('haulpaint','haulskin','ochreband'):return 43
    if name in ('beltblack','sandcoat','tirelock'):return 56
    if name in relicWood:return 22
    if name in relicSteel:return 50
    if name=='deadsash':return 96
    if name=='complexion':return 78
    if name=='duckcloth':return 65
    if root in coats:
        if name in coats[root] or name=='fleetcoat':return 41
        if name=='fleetstripe' or name=='railgold' and root in ('Shaker','Twin','Trommel'):return 42
    if root.startswith(("Boulder","Bluff","Talus")):return 34
    if name=='paystreak':return 166
    if name in ('riverpan','panbody','panwear'):return 56
    if name in ('till','pay'): return 156
    if name in ('vein','shale','pebble','pebble2'): return 32
    if name in ('gold','hot','electrum','gilt'): return 112
    if name=='readout': return 133
    if name in ('light','lamp','foglamp','ice','dial','glimmer'): return 128
    if name=='stop': return 136
    if name in ('water','foam','silt'): return 104
    if name in ('lens','bronze'): return 88
    if name in ('glass','shine','windowpan','windowlit'): return 96
    if name in ('chrome','nickel','anodized','chromeplate','foil'): return 120
    if name in ('galv','stainless','oldzinc','gunmetal','oldsteel','cabinet','bronzecoupling','steel','edge','bluegray','oldsteel','rail','worn','plate','shoe','jaw','blacksteel','oilcoat','zinc',
                'rim','web','forge','gunmetal','ironblack'): return 48
    if name in ('russet','oakfat','oiledhide','skive','roughout','chamois','hidepalm','weltcord','saddle','workhide','burnish','counter','edgewelt','boot','welt','leather','lace','hide','buckskin','twine'): return 72
    if name in ('lugsole','patella','tire','tyre','tread','rubber','soot','sole','black','rubberwall','rubberlug','sidewall',
                'char','mudflap','valleysoil','roadsoil','tyrelabel','leatherette'): return 56
    if name in ('canvas','duck','flax','drab','tarp','sandbag'):return 64
    if name in ('creosote','pitched','tie','joint','larch','weatherboard','washedout','pitchwood','stud','kiln','cambium','pulpwood',
                'plankend','sapwood','hemlock','beetle'): return 22
    if name in ('wood','oldcedar','cedar','plank','bark','bark2','pinewood','hardwood'): return 24
    if name in ('rock','gravel','darkrock','sand','slate','granite','mud','quartz') or root.startswith('Stone') or root=='Boulder': return 32
    if root in ('Aspen','Fir','Pine','Birch','Grass','Reed','Lupin','Sapling'): return 144
    if root=='Miner' or root.startswith('Crew'):
        if name in ('cap','brick','fog','hunter','marine','yellow'): return 40
        if name in ('face','stubble','shadow','hair') or len(name)==6 and name not in PALETTE:return 80
        return 64
    return 40

samples=int(os.environ.get("SILT_AO",12))
probes=[V((cos(j*2.399963)*math.sqrt(1-((j+.5)/samples)**2),
           sin(j*2.399963)*math.sqrt(1-((j+.5)/samples)**2),(j+.5)/samples)) for j in range(samples)]
def accessibility(me,root):
    # Vertex visibility in the local hemisphere, baked on rigid members. The
    # same visibility travels with a lever or sleeve, even on the web player.
    if not samples or not me.polygons: return [255]*len(me.vertices)
    bvh=BVHTree.FromPolygons([v.co for v in me.vertices],[p.vertices[:] for p in me.polygons])
    radius=.165 if root=='Miner' or root.startswith('Crew') else .58
    values=[]
    for v in me.vertices:
        up=v.normal
        q=up.to_track_quat('Z','Y')
        origin=v.co+up*.0022
        occluded=0
        for ray in probes:
            hit=bvh.ray_cast(origin,q@ray,radius)[3]
            if hit is not None:occluded+=1-hit/radius
        amount=.595 if root in ("Lodge","Shop","Tent","Crate","Logs") else 1
        values.append(round(255*max(.24,1-amount*occluded/samples)))
    return values

def part_data(part, file, root):
    text(file,part.name)
    ob=part.obj
    me=ob.data
    me.calc_loop_triangles()
    # In the left-handed Unity basis X, Z, Y the winding is reversed.
    data=[]; indices=[]; merged={}
    accessibility_map=accessibility(me,root)
    flat=me.corner_normals
    pigment=me.color_attributes.get('Pigment')
    for tri in me.loop_triangles:
        mat=me.materials[tri.material_index]
        tint=tuple(round(255*max(0,min(1,c))**(1/2.2)) for c in mat.diffuse_color[:3])
        flag=stock(mat.name,root)
        for loop in reversed(list(tri.loops)):
            if pigment and mat.name in ('complexion','duckcloth'):
                tint=tuple(round(255*max(0,min(1,c))**(1/2.2)) for c in pigment.data[loop].color[:3])
            if part.name=='Jets':
                # Per-corner coordinates across each fan and distance from the
                # nozzle, plus a stable seed. This stream otherwise holds paint.
                corner=loop-me.polygons[tri.polygon_index].loop_start
                tint=(255 if corner>=2 else 0,255 if corner in (1,2) else 0,(tri.polygon_index*141)%256)
            idx=me.loops[loop].vertex_index
            normal=flat[loop].vector
            vert=me.vertices[idx].co
            packed=struct.pack('<fffbbbBBBBB',vert.x,vert.z,vert.y,*[round(c*127) for c in (normal.x,normal.z,normal.y)],*tint,flag,accessibility_map[idx])
            if packed not in merged:
                merged[packed]=len(data); data.append(packed)
            indices.append(merged[packed])
    file.write(struct.pack('<fffii',part.pivot.x,part.pivot.z,part.pivot.y,len(data),len(indices)))
    # Keep all 20 bytes per original vertex. Group adjacent bytes of the
    # same significance for the player compressor, with one first difference
    # per plane. Index changes are zigzag encoded and use 7 bits per byte.
    if len(data)>1000000: raise ValueError("Split mesh "+part.name)
    raw=b''.join(data)
    for offset in range(20):
        channel=raw[offset::20]
        if channel:
            file.write(channel[:1])
            file.write(bytes((x-y)&255 for x,y in zip(channel[1:],channel)))
    packed_indices=bytearray()
    last=0
    for index in indices:
        delta=index-last
        last=index
        value=(delta<<1)^(delta>>31)
        while value>127:
            packed_indices.append(128|(value&127))
            value>>=7
        packed_indices.append(value)
    file.write(packed_indices)
    file.write(struct.pack('B',len(part.parts)))
    for c in part.parts: part_data(c,file,root)
out=ROOT/'Game/Assets/Resources/Art/Foundry.bytes'
with open(out,'wb') as f:
    f.write(b'SS04'); f.write(struct.pack('i',len(models)))
    for part in models.values(): part_data(part,f,part.name)
print("PACK",len(models),"models in",out.stat().st_size,"bytes")
p=source/"distance.py"
exec(compile(p.read_text(),str(p),"exec"))
for index,(name,part) in enumerate(models.items()):
    part.obj.location=((index%7)*18,(index//7)*19,0)
    active=schedule(name)
    if active:
        chosen=active[-1]['tier']
        part.obj['Catalogue model']=active[-1]['badge']
        for attachment in part.obj.children_recursive:
            code=attachment.name.split('.')[-1]
            if code.startswith('Fit') and int(code[3:5])!=chosen:
                attachment.hide_render=True
                attachment.hide_viewport=True
    # Editorial rest pose only. The animated rig is supplied by Baku.
    for sub,angle in [('Boom',44),('Stick',-115),('Bucket',52)]:
        ob=bpy.data.objects.get(name+'.'+sub)
        if ob and name in ('Excavator','Mini','Shovel'): ob.rotation_euler.x=rad(angle)
scene.world=bpy.data.worlds.new('Northlight')
scene.world.color=(.26,.38,.5)
scene.render.engine='BLENDER_EEVEE'
for area in bpy.context.screen.areas:
    if area.type=='VIEW_3D':
        area.spaces.active.shading.type='SOLID'
        area.spaces.active.shading.color_type='MATERIAL'
        area.spaces.active.region_3d.view_distance=58
        area.spaces.active.region_3d.view_location=(54,48,1)
bpy.context.preferences.filepaths.save_version=0
bpy.ops.wm.save_as_mainfile(filepath=str(source/'Foundry.blend'),compress=True)
