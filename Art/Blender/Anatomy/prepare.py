"""One-time, optional regeneration of the CC0 head landmarks.

Run Blender with the downloaded Human Base Meshes bundle open, from this
repository. Text-only geometry is shipped so a game build needs no downloads.
Only the region above the collar is retained. No rig, driver or texture data.
"""
from pathlib import Path
import bpy
import json

def reference(which):
    name="GEO-body_"+which+"_realistic"
    mesh=bpy.data.objects[name]
    eyes=[bpy.data.objects[name+'.eye.'+s].matrix_world.translation for s in "LR"]
    midpoint=(eyes[0]+eyes[1])*.5
    east=(eyes[0]-eyes[1]).normalized()
    points=[]
    for vert in mesh.data.vertices:
        p=(mesh.matrix_world@vert.co-midpoint)*1000
        points.append([round(q,2) for q in (-east.dot(p),east.y*p.x-east.x*p.y,p.z)])
    return points,[list(p.vertices) for p in mesh.data.polygons]

first,polygons=reference("male")
second,other=reference("female")
assert {tuple(sorted(p)) for p in polygons}=={tuple(sorted(p)) for p in other}
def fits(i):
    x,y,z=first[i]
    return z>-171 and abs(x)<94 and (z>-119 or (y+99)**2+(x*.74)**2<78**2)
mask=[face for face in polygons if all(fits(i) for i in face)]
used=sorted({i for f in mask for i in f})
indices={n:i for i,n in enumerate(used)}
out={'a':[first[i] for i in used],'b':[second[i] for i in used],
     'quads':[[indices[i] for i in f] for f in mask]}
target=Path(__file__).parent/'collar.json'
target.write_text('{' + ',\n'.join('"'+k+'":[\n'+',\n'.join(json.dumps(row,separators=(',',':')) for row in rows)+'\n]' for k,rows in out.items())+'}\n')
print('Reference shapes',len(used),'points',len(mask),'faces',target.name)
