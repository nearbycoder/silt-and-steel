"""Dry fit the exported mechanical orders against the Baku motion samples.

Run with Blender in background using Foundry.blend. No animation is authored or
re-baked here. Matrices are evaluated separately from the scene to test even
the fittings hidden in the reference file. Loads the same samples as Unity.
"""
import bpy, json, math, numpy as np
from mathutils import Vector, Matrix, Euler
from mathutils.bvhtree import BVHTree
from pathlib import Path
art=Path(__file__).resolve().parents[2]/'Game/Assets/Resources/Art'
clips={c['name']:c for c in json.loads((art/'Motion.json').read_text())['clips']}
kits=json.loads((art/'Liveries.json').read_text())['orders']
faults={}
comparisons=samples=exact=0
def pointset(part):
    me=part.data
    points=np.empty(len(me.vertices)*3,np.float32)
    me.vertices.foreach_get('co',points)
    faces=np.empty(len(me.loop_triangles)*3,np.int32)
    me.loop_triangles.foreach_get('vertices',faces)
    return points.reshape((-1,3)),faces.reshape((-1,3)).tolist()
class Rigid:
    def __init__(self,part):
        self.obj=part
        self.name=part.name.split('.')[-1]
        self.pivot=part.location.copy()
        self.data=pointset(part)
        self.previous=None
    def apply(self,t):
        if self.previous==t:return
        self.previous=t
        self.xyz=self.data[0]@np.asarray(t.to_3x3(),np.float32).T+np.asarray(t.translation,np.float32)
        self.low=self.xyz.min(axis=0)
        self.high=self.xyz.max(axis=0)
        self.tree=None
    def mesh(self):
        if self.tree is None:self.tree=BVHTree.FromPolygons(self.xyz.tolist(),self.data[1],all_triangles=True)
        return self.tree
def test(a,b,frame):
    global comparisons,exact
    comparisons+=1
    if np.any(a.high<b.low) or np.any(a.low>b.high):return
    exact+=1
    overlap=a.mesh().overlap(b.mesh())
    if not overlap:return
    key=a.obj.name+' / '+b.obj.name
    row=faults.setdefault(key,[0,frame,0,0,[]])
    row[0]+=1;row[2]=frame
    if len(overlap)>row[3]:
        row[3]=len(overlap)
        row[4]=np.mean(a.xyz[a.data[1][overlap[0][0]]],axis=0).round(3).tolist()
def run(order):
    global samples
    root=order['model'];tier=order['tier']
    base=bpy.data.objects[root]
    if root=='Banker':return
    clip=clips[{'Loader':'load','Trommel':'rotate','Shaker':'screen','Twin':'rotateTwin'}.get(root,'excavate')]
    loader=root=='Loader';plant=not order.get('width')
    label='Fit%02d'%tier
    hull=label+('Gantry' if plant else 'RearDeck' if loader else 'Bonnet')
    if plant:
        moving=['Screen'] if root=='Shaker' else ['Drum','DrumB']
    else:
        moving=['Lift','Bell','Pull','WheelBR','WheelBL','TiltBarrel','TiltRod','LiftLBarrel','LiftRBarrel',
                'LiftLRod','LiftRRod',label+'Carrier'] if loader else ['Boom','Stick','Rocker','Dogbone',
                'MainLBarrel','MainRBarrel','MainLRod','MainRRod','CrowdRod','CrowdBarrel','CurlRod','CurlBarrel',
                label+'Fishplate',label+'Aux']
        moving.append(label+'Bowl')
    names=set(moving+[hull])
    if not loader and not plant:names.add(label+'Blade')
    parts={}
    pointers={base:None}
    for obj in base.children_recursive:
        key=obj.name.split('.')[-1]
        if key not in names:continue
        if obj.type!='MESH' or not len(obj.data.vertices):continue
        parts[key]=Rigid(obj)
    names=[k for k in moving if k in parts]
    tracks={(t['part'],t['axis']):t['values'] for t in clip['tracks']}
    for frame in range(clip['frames']+1):
        samples+=1
        matrices={base:Matrix.Identity(4)}
        def matrix(obj):
            if obj in matrices:return matrices[obj]
            key=obj.name.split('.')[-1]
            vec=obj.location.copy()
            rot=Euler()
            for axis in range(6):
                values=tracks.get((key,axis))
                if not values:continue
                if axis>=3:vec[axis-3]+=values[frame]
                elif key!='House' or not loader:rot[axis]=math.radians(values[frame])
            m=matrix(obj.parent)@Matrix.Translation(vec)@rot.to_matrix().to_4x4()
            if key.endswith(('Rod','Barrel')):
                other=key[:-3]+'Barrel' if key.endswith('Rod') else key[:-6]+'Rod'
                pin=bpy.data.objects[root+'.'+other]
                target=matrix(pin.parent)@pin.location
                look=(target-m.translation).normalized()
                m=Matrix.Translation(m.translation)@Vector((0,1,0)).rotation_difference(look).to_matrix().to_4x4()
            matrices[obj]=m
            return m
        for part in parts.values():part.apply(matrix(part.obj))
        for name in names:
            test(parts[hull],parts[name],frame)
            if label+'Blade' in parts:test(parts[label+'Blade'],parts[name],frame)
for entry in kits:run(entry)
print('DRYFIT',samples,'samples',comparisons,'pairs',exact,'mesh tests')
for key,value in faults.items():
    print('STRIKE',key,*value[:4],','.join('%.3f'%c for c in value[-1]))
if faults:raise ValueError('Clearance failed at %d joints'%len(faults))
