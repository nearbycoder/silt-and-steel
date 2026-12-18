"""Remove author-machine paths before publishing a Blender source, preserving
the meshes, cameras, curves, textures, filenames and packed resource payloads.

blender --background Art/Blender/Office.blend --python-exit-code 1 --python Art/Blender/portable.py
"""
import bpy
from pathlib import Path
from os.path import relpath
def prepare(path):
    for screen in bpy.data.screens:
        for area in screen.areas:
            for space in area.spaces:
                if space.type=='FILE_BROWSER' and space.params:
                    space.params.directory=b'//'
    for scene in bpy.data.scenes:
        if scene.render.filepath.startswith('//'):continue
        folder=path.parents[2]/'Game/Assets/Resources/Surfaces'
        if path.stem in ('Nursery','Thicket'):
            name='Boreal.png' if path.stem=='Nursery' else 'Thicket.png'
            dest=folder/name
            scene.render.filepath='//'+relpath(dest,path.parent).replace('\\','/')
        else:scene.render.filepath='//renders/'
    for tex in bpy.data.images:
        if tex.source!='FILE' or not tex.filepath:continue
        name=Path(tex.filepath).name
        if not tex.packed_files:raise RuntimeError('Texture must be packed before publication: '+name)
        tex.filepath='//paper/'+name
        for f in tex.packed_files:f.filepath=tex.filepath
if __name__=='__main__':
    src=Path(bpy.data.filepath)
    if not src.is_file():raise RuntimeError("Pass the .blend library to be prepared.")
    prepare(src)
    bpy.context.preferences.filepaths.save_version=0
    bpy.ops.wm.save_as_mainfile(filepath=str(src),compress=True,relative_remap=False)
