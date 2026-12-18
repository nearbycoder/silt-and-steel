"""The second set of castings is made from the assembled master, before posing.

The decimator carries the master paint slots, per-corner dye and sharp edges.
Pins, pivots, flexible skin and all collision shapes remain the original parts.
Run by pack.py with the same writer and hemisphere lighting as the close meshes.
"""
from types import SimpleNamespace
from io import BytesIO

def distance_pack():
    export=BytesIO()
    count=before=after=0
    def simplify(item,root):
        nonlocal count,before,after
        ob=item.obj
        name=item.name
        me=ob.data
        triangles=sum(len(face.vertices)-2 for face in me.polygons)
        # Rocks remain true silhouettes, even the pale and dark mineral bands.
        if root.startswith("Stone"): ratio=.195
        elif root.startswith(("Bluff","Boulder")): ratio=.092
        elif root.startswith("Talus"): ratio=.123
        elif root=="Snag": ratio=.32
        elif root.startswith("Crew") or root=="Miner":
            if name not in {"Chest","Head","FootL","FootR"}:return
            ratio=.149 if name=="Head" else .211
        elif root in {"TestTray","Scale"} or name in {
                "Runoff","RunoffB","TubWater","Jets","Laminated","HaulGlass",
                "Mirrors","NavPanel","Monitor"}:return
        elif triangles>=2630:ratio=.194
        else:return
        stub=ob.copy()
        stub.parent=None
        stub.hide_render=False
        stub.hide_viewport=False
        scene.collection.objects.link(stub)
        try:
            modifier=stub.modifiers.new("Long view","DECIMATE")
            modifier.ratio=ratio
            modifier.use_collapse_triangulate=True
            reduced=stub.evaluated_get(bpy.context.evaluated_depsgraph_get())
            mesh=reduced.to_mesh()
            try:
                if not mesh.polygons:raise ValueError("Empty low detail mesh for "+ob.name)
                mesh.set_sharp_from_angle(angle=rad(72 if root=="Miner" or root.startswith("Crew") else 34 if root.startswith("Bluff") else 49))
                # The named part is addressed within its rig. Its parent and
                # animation data live only in the full-resolution library.
                label=root if name==root else root+"."+name
                part=SimpleNamespace(name=label,pivot=item.pivot,obj=SimpleNamespace(data=mesh),parts=[])
                part_data(part,export,root)
                before+=triangles
                after+=len(mesh.loop_triangles)
                count+=1
            finally:reduced.to_mesh_clear()
        finally:bpy.data.objects.remove(stub,do_unlink=True)

    def visit(item,name):
        simplify(item,name)
        for child in item.parts:visit(child,name)
    for name,part in models.items():visit(part,name)
    target=ROOT/'Game/Assets/Resources/Art/Distance.bytes'
    target.write_bytes(struct.pack("<4sI",b"SS04",count)+export.getvalue())
    print("DISTANCE",count,"parts",before,"->",after,"triangles",target.stat().st_size,"bytes")
distance_pack()
