"""Original Silt & Steel model library. Run in Blender 5.3.1 with --background --factory-startup.
Each named part has a local mechanical pivot. The game pack preserves the Blender hierarchy and
material properties and corner normals. +Y is the nose, +Z is up.
"""
import bpy, bmesh, math, os, random, struct, sys
from math import sin, cos, pi, radians as rad
from mathutils import Vector as V, Euler, Matrix
from pathlib import Path
ROOT = Path(__file__).resolve().parents[2]
random.seed(135)
R = random.uniform
bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
scene.render.fps = 30
scene.render.resolution_x = 1600
scene.render.resolution_y = 1000
scene.unit_settings.system = 'METRIC'
scene.view_settings.view_transform = 'Standard'
# Paint mixed for the amber sun and cool skylight in the valley.
PALETTE = dict(
    tire="20272c", tread="303940", soot="141f27", edge="475762", steel="718793", chrome="b4c8c9",
    black="111b21", blue="304f61", glass="236380", shine="70bdd1", pale="b8e2de", yellow="f8a915",
    sun="ffce32", orange="d56a15", ochre="9b5119", rust="a84724", red="d54424", signal="ff6532",
    stop="fc3729", white="eee6cd", light="fff3b0", gold="ffcb27", hot="fff39b", copper="ce793b",
    teal="197a79", sea="249996", mint="59b99b", fern="345649", pine="1c4037", spruce="226054",
    leaf="4c8458", tip="79a658", autumn="e59428", citrus="f9c746", bark="643f32", bark2="895638",
    cedar="b86e3a", wood="d19050", plank="e6ac6d", cream="f6dfad", mud="745143", gravel="8f7461",
    sand="c39970", rock="71716a", slate="576069", granite="929487", darkrock="4c5152", quartz="dbc99e",
    bluegray="4a626a", vest="f06524", stripe="e7ebbf", denim="25465c", pants="2b3842", cloth="315a68",
    skin="be7144", cheek="d68b57", shadow="904831", hair="382926", beard="523530", sole="252827",
    leather="73402a", lace="a56134", hazard="ffb600", moss="899444", water="41b8bf", foam="caf3e9"
)
MATS = {}
PALETTE.update(tire='252525',tread='32302c',soot='1c1f1e',edge='4c5150',steel='656964',chrome='b2b5ad',
    black='131817',blue='32434a',glass='253335',shine='344244',pale='a8b1a6',yellow='c1851d',
    sun='c5942a',orange='a65d20',ochre='825022',rust='864326',red='904032',signal='af5128',
    stop='992a17',white='c2c2b7',light='e9dec2',gold='d89b28',hot='f3c95b',copper='ab7344',
    teal='2e5953',sea='49665a',mint='6f8a78',fern='3d4b38',pine='2c3b30',spruce='344638',
    leaf='56623c',tip='747339',autumn='a57735',citrus='a5853a',bark='564438',bark2='6a5441',
    cedar='755440',wood='876748',plank='b29672',cream='c8b896',mud='59493c',gravel='7a6a5d',
    sand='94816c',rock='676963',slate='5a5c58',granite='898981',darkrock='454542',quartz='aba699',
    hazard='c99121',moss='68694c',water='607870',foam='b9c5b8')
ORDER = []
models = {}
def color(name):
    if name not in MATS:
        value = PALETTE.get(name, name)
        rgb = tuple(int(value[i:i+2],16)/255. for i in (0,2,4))
        m = bpy.data.materials.new(name)
        m.diffuse_color = tuple(c ** 2.2 for c in rgb) + (1,)
        m.metallic = .52 if name in ('steel','chrome','gold','glass') else .05
        m.roughness = .25 if name in ('gold','glass') else .72
        # Workbench, the source library and the Baku print cameras share the same pigments.
        # Author a full material for Cycles so metal and fabric also read under soft light.
        m.use_nodes=True
        tree=m.node_tree; bsdf=tree.nodes.get("Principled BSDF")
        if bsdf:
            steel=name in ('steel','chrome','nickel','rail','oldsteel','worn','zinc','plate','edge','jaw','gold','hot','shoe','spun','drawsteel','burnished','machined','honey','aurum','electrum','gilt','ochre')
            slick=name in ('glass','shine','lens','water','lamp','light','bronze')
            leather=name in ('boot','welt','leather','hide','buckskin','boot','rubber')
            cloth=name in ('seam','work','overalls','canvas','stormblue','storm','flame','fluoro','oxblood','lemon','tape')
            paint=name in ('sun','orange','yellow','signal','teal','mint','tread','brick','fog','cap','cream')
            bsdf.inputs['Base Color'].default_value=m.diffuse_color
            skin=name=='complexion'
            woven=name=='duckcloth'
            if skin or woven:
                # Vertex pigment is shared with the packed player mesh. Use the
                # loop domain so two fabrics can meet at a single sewn edge.
                pigment=tree.nodes.new('ShaderNodeVertexColor')
                pigment.layer_name='Pigment'
                pigment.location=(-408,151)
                pigment.location=(-808,269)
                fibre=tree.nodes.new('ShaderNodeTexNoise')
                fibre.inputs['Scale'].default_value=93. if skin else 214.
                fibre.inputs['Detail'].default_value=3
                fibre.inputs['Roughness'].default_value=.717
                fibre.location=(-903,-138)
                thread=tree.nodes.new('ShaderNodeBump')
                thread.location=(-254,-195)
                thread.inputs['Distance'].default_value=.00034 if skin else .0013
                thread.inputs['Strength'].default_value=.171 if skin else .38
                tree.links.new(fibre.outputs['Fac'],thread.inputs['Height'])
                tree.links.new(thread.outputs['Normal'],bsdf.inputs['Normal'])
                mottling=tree.nodes.new('ShaderNodeTexNoise')
                mottling.location=(-914,22)
                mottling.inputs['Scale'].default_value=15 if skin else 17
                mottling.inputs['Detail'].default_value=5
                mottling.inputs['Roughness'].default_value=.826
                dye=tree.nodes.new('ShaderNodeValToRGB')
                dye.location=(-613,127)
                dye.color_ramp.elements[0].position=.303
                dye.color_ramp.elements[0].color=(.786,.637,.578,1) if skin else (.286,.229,.194,1)
                dye.color_ramp.elements[1].position=.693
                dye.color_ramp.elements[1].color=(1.07,1.085,1.084,1) if skin else (1.13,1.14,1.15,1)
                tree.links.new(mottling.outputs['Fac'],dye.inputs['Fac'])
                overlay=tree.nodes.new('ShaderNodeMixRGB')
                overlay.location=(-308,179)
                overlay.blend_type='MULTIPLY'
                overlay.inputs[0].default_value=.811 if skin else .824
                tree.links.new(pigment.outputs['Color'],overlay.inputs[1])
                tree.links.new(dye.outputs['Color'],overlay.inputs[2])
                tree.links.new(overlay.outputs[0],bsdf.inputs['Base Color'])
                if skin:
                    bsdf.inputs['Subsurface Weight'].default_value=.087
                    bsdf.inputs['Subsurface Scale'].default_value=.0044
                    bsdf.inputs['Subsurface Radius'].default_value=(1,.337,.198)
            bsdf.inputs['Metallic'].default_value=.8 if steel else .46 if slick else .22 if paint else .02
            bsdf.inputs['Roughness'].default_value=.32 if steel else .158 if slick else .475 if paint else .665 if leather else .76
            if cloth: bsdf.inputs['Sheen Weight'].default_value=.24
            if woven:
                bsdf.inputs['Sheen Weight'].default_value=.228
                bsdf.inputs['Sheen Roughness'].default_value=.74
            if skin:bsdf.inputs['Roughness'].default_value=.597
            if paint or leather:bsdf.inputs['Coat Weight'].default_value=.086
            if name=='glass': bsdf.inputs['Transmission Weight'].default_value=.32
            if steel or leather or cloth or paint:
                noise=tree.nodes.new("ShaderNodeTexNoise")
                noise.location=(-700,15)
                noise.inputs["Scale"].default_value=97. if cloth else 36. if steel else 59. if leather else 15.
                noise.inputs["Detail"].default_value=3.
                noise.inputs["Roughness"].default_value=.76
                bump=tree.nodes.new("ShaderNodeBump")
                bump.location=(-368,-234)
                bump.inputs["Distance"].default_value=.0026 if cloth else .005
                bump.inputs["Strength"].default_value=.49 if cloth else .26
                tree.links.new(noise.outputs["Fac"],bump.inputs["Height"])
                tree.links.new(bump.outputs["Normal"],bsdf.inputs["Normal"])
                tone=tree.nodes.new("ShaderNodeValToRGB");tone.location=(-348,123)
                tone.color_ramp.elements[0].position=.29
                tone.color_ramp.elements[1].position=.691
                tone.color_ramp.elements[0].color=(*[c*(.61 if steel else .72) for c in m.diffuse_color[:3]],1)
                tone.color_ramp.elements[1].color=(*[min(1,c*1.14+.0072) for c in m.diffuse_color[:3]],1)
                tree.links.new(noise.outputs["Fac"],tone.inputs["Fac"])
                tree.links.new(tone.outputs["Color"],bsdf.inputs["Base Color"])
        MATS[name] = m
        ORDER.append(name)
    return MATS[name]

def unit(a): return V(a).normalized()
def xyz(p): return tuple(float(a) for a in p)
def neg(v): return tuple(-a for a in v)
X=(1,0,0); Y=(0,1,0); Z=(0,0,1)
class Part:
    def __init__(self, name, parent=None, pivot=(0,0,0)):
        self.name, self.parent, self.pivot = name, parent, V(pivot)
        self.verts=[]; self.faces=[]; self.colors=[]; self.parts=[]
        self.obj = None
        self.pigment={}
        if parent: parent.parts.append(self)
        else: models[name]=self
    def child(self, name, pivot): return Part(name,self,pivot)
    def poly(self, points, c, center=None):
        points=list(map(V,points))
        if center is not None:
            n=(points[1]-points[0]).cross(points[2]-points[0])
            if n.dot(points[0]-V(center)) < 0: points.reverse()
        i=len(self.verts); self.verts.extend(points)
        self.faces.append(tuple(range(i,i+len(points))))
        self.colors.append(c)
    def loops(self, rings, c, caps=True, close=True):
        # Each layer runs counter-clockwise seen from the upper cap.
        count=len(rings[0])
        if caps:
            self.poly(rings[0][::-1], c if isinstance(c,str) else c[0])
            self.poly(rings[-1], c if isinstance(c,str) else c[-1])
        for j,(bot,top) in enumerate(zip(rings,rings[1:])):
            for i in range(count if close else count-1):
                k=(i+1)%count
                self.poly([bot[i],bot[k],top[k],top[i]], c if isinstance(c,str) else c[j%len(c)])
    def box(self, at, size, c, bevel=0, rot=(0,0,0)):
        a,b,h=[v*.5 for v in size]
        mat = Euler(tuple(rad(x) for x in rot),'XYZ').to_matrix() if not isinstance(rot,Matrix) else rot
        d=max(0,min(bevel,a*.8,b*.8,h*.8))
        def ring(z,inset,corner):
            u,v=a-inset,b-inset
            pts=[(-u,-v),(u,-v),(u,v),(-u,v)] if not d else [
                (-u+corner,-v),(u-corner,-v),(u,-v+corner),(u,v-corner),
                (u-corner,v),(-u+corner,v),(-u,v-corner),(-u,-v+corner)]
            return [V(at)+mat@V((x,y,z)) for x,y in pts]
        shape=[ring(-h,0,0),ring(h,0,0)] if d==0 else [
             ring(-h,d*.82,d*.4),ring(-h+d,0,d),ring(h-d,0,d),ring(h,d*.82,d*.4)]
        self.loops(shape,c)
    def bar(self,a,b,w,c,h=None,bevel=0):
        a,b=V(a),V(b); d=b-a
        if d.length < .0001: return
        self.box((a+b)*.5,(w,h or w,d.length),c,bevel,d.to_track_quat('Z','Y').to_matrix())
    def lathe(self, at, profile, c, axis=Z, n=12, caps=True, phase=0):
        q=V(axis).normalized().to_track_quat('Z','Y')
        rings=[[V(at)+q@V((r*cos(i*2*pi/n+phase),r*sin(i*2*pi/n+phase),z)) for i in range(n)] for z,r in profile]
        self.loops(rings,c,caps)
    def cyl(self, at, radius, length, c, axis=Z, n=12, lip=0, tip=None):
        h=length*.5; r=radius; t=tip if tip is not None else r
        profile=[(-h,r),(h,t)] if not lip else [(-h,r-lip),(-h+lip,r),(h-lip,t),(h,t-lip)]
        self.lathe(at,profile,c,axis,n)
    def rod(self, a, b, r, c, n=8):
        a,b=V(a),V(b); d=b-a
        if d.length > .0001: self.cyl((a+b)*.5,r,d.length,c,d,n)
    def pipe(self,points,r,c,n=8):
        for a,b in zip(points,points[1:]): self.rod(a,b,r,c,n)
    def side(self, x, width, profile, c):
        # Profile in the YZ plane, made from a side elevation drawing.
        area=sum(y*z2-z*y2 for (y,z),(y2,z2) in zip(profile,profile[1:]+profile[:1]))
        if area<0: profile=profile[::-1]
        self.loops([[(x+s*width*.5,y,z) for y,z in profile] for s in (-1,1)],c)
    def blob(self,p,size,c,n=7,rough=.14,rot=(0,0,0)):
        q=Euler(tuple(rad(a) for a in rot)).to_matrix()
        rings=[]
        for j,(z,r) in enumerate(((-.94,.35),(-.42,.92),(.42,.96),(.94,.38))):
            ring=[]
            for i in range(n):
                t=(i+.3*(j%2))*2*pi/n
                pt=(cos(t)*r,sin(t)*r,z)
                ring.append(V(p)+q@V([a*b*.5*R(1-rough,1+rough) for a,b in zip(size,pt)]))
            rings.append(ring)
        self.loops(rings,c)
    def bolt(self, p, axis=X, r=.04): self.cyl(p,r,.025,'chrome',axis,6)
    def build(self, coll, root):
        name=root if not self.parent else root+'.'+self.name
        me=bpy.data.meshes.new(name)
        # Weld shared edges so adjacent rings form smooth continuous surfaces.
        points=[]; vertices={}; lookup=[]
        for v in self.verts:
            key=tuple(round(x,5) for x in v)
            if key not in vertices:
                vertices[key]=len(points)
                points.append(v)
            lookup.append(vertices[key])
        me.from_pydata(points,[],[tuple(lookup[i] for i in f) for f in self.faces])
        mats=list(dict.fromkeys(self.colors))
        for c in mats: me.materials.append(color(c))
        ix={v:i for i,v in enumerate(mats)}
        for i,f in enumerate(me.polygons): f.material_index=ix[self.colors[i]]
        me.update()
        if self.pigment:
            values=me.color_attributes.new(name='Pigment',type='FLOAT_COLOR',domain='CORNER')
            for i,face in enumerate(self.faces):
                for loop,vertex in zip(me.polygons[i].loop_indices,face):
                    values.data[loop].color=self.pigment.get(vertex,(1,1,1,1))
        if len(me.polygons):
            me.shade_smooth()
            me.set_sharp_from_angle(angle=rad(72 if root=='Miner' or root.startswith('Crew') else 34 if root.startswith('Bluff') else 49))
        self.obj=bpy.data.objects.new(name,me); coll.objects.link(self.obj)
        if self.parent: self.obj.parent=self.parent.obj
        self.obj.location=self.pivot
        for child in self.parts: child.build(coll,root)
        return self.obj

def sides(): return [-1,1]
def marked_plate(o,x,y,z,w,h,side=1,c='soot',accent='sun'):
    o.box((x,y,z),(.024,w,h),c)
    for j in (-1,0,1):
        o.box((x+.016*side,y+j*w*.228,z),(.014,w*.133,h*.76),accent,0,(-23,0,0))
def stripe(o,x,y,z,w,h,c='black',other='yellow'):
    o.box((x,y,z),(w,.034,h),other)
    for i in range(int(w/(h*1.45))):
        o.box((x-w/2+h*.8+i*h*1.45,y-.023,z),(h*.53,.02,h*1.02),c,0,(0,29,0))
