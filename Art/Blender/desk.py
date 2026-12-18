"""Objects on the tables in the Gannet field office. Blender 5.3.1.

Run node Art/Brand/desk.cjs first. The scale set by the ruler is 0.50 mm
per drawing unit. All three setups share their paper trim and desk height.
Photograph with the three Baku cameras in Art/Baku/office.js.
"""
import os, sys, math, random, bpy, bmesh
from math import cos,sin,pi,radians as rad,atan2
from mathutils import Vector as V, Euler
from pathlib import Path

bpy.ops.wm.read_factory_settings(use_empty=True)
C=bpy.context
D=bpy.data
scene=C.scene
root=Path(__file__).resolve().parents[2]
paper=root/'Builds/Studio/paper'
resources=root/'Game/Assets/Resources'
S=.0005
random.seed(392)
rand=random.uniform
rot=lambda a: (rad(a[0]),rad(a[1]),rad(a[2])) if isinstance(a,tuple) else (0,0,rad(a))
def color(v):
    return tuple((int(v[i:i+2],16)/255.)**2.2 for i in (0,2,4))+(1.,)
def paint(label,base,rough=.55,metal=0,map=None,scuff=0.,grain=0.,patina=None):
    m=D.materials.new(label)
    if not m.use_nodes:m.use_nodes=True
    m.diffuse_color=color(base)
    nodes=m.node_tree.nodes
    put=m.node_tree.links.new
    sh=nodes.get('Principled BSDF')
    sh.inputs['Base Color'].default_value=color(base)
    sh.inputs['Metallic'].default_value=metal
    sh.inputs['Roughness'].default_value=rough
    uv=nodes.new('ShaderNodeTexCoord')
    uv.location=(-1300,0)
    def node(typ,x,y):
        a=nodes.new('ShaderNode'+typ);a.location=(x,y);return a
    if map:
        tex=node('TexImage',-943,360)
        tex.image=D.images.load(str(map),check_existing=True)
        put(uv.outputs['UV'],tex.inputs[0])
        mult=node('MixRGB',-603,329)
        mult.blend_type='MULTIPLY';mult.inputs[0].default_value=1.
        mult.inputs[2].default_value=color(base)
        put(tex.outputs[0],mult.inputs[1]);put(mult.outputs[0],sh.inputs[0])
    if scuff>0 or grain>0:
        vec=node('TexCoord',-1362,-542)
        geo=node('NewGeometry',-1360,-350)
        scale=node('VectorMath',-1159,-488)
        scale.operation='MULTIPLY'
        scale.inputs[1].default_value=(1,12,3) if label=='Adze marks' else (.95,1.23,1.2)
        put(geo.outputs['Position'],scale.inputs[0])
        n=node('TexNoise',-966,-483)
        n.inputs['Scale'].default_value=grain
        n.inputs['Detail'].default_value=6.4
        n.inputs['Roughness'].default_value=.69
        put(scale.outputs[0],n.inputs[0])
        height=n.outputs[0]
        ramp=node('ValToRGB',-686,-192)
        ramp.color_ramp.elements[0].position=.327
        ramp.color_ramp.elements[1].position=.69
        low=max(rough-.193,.051); hi=min(rough+.237,.99)
        for e,v in zip(ramp.color_ramp.elements,[low,hi]):e.color=(v,v,v,1)
        put(height,ramp.inputs[0]);put(ramp.outputs[0],sh.inputs['Roughness'])
        if scuff:
            b=node('Bump',-244,-459)
            b.inputs['Strength'].default_value=scuff
            b.inputs['Distance'].default_value=.000136 if grain>300 else .000379
            put(height,b.inputs['Height']);put(b.outputs['Normal'],sh.inputs['Normal'])
        if patina:
            a=node('ValToRGB',-527,148)
            a.color_ramp.elements[0].position=.265
            a.color_ramp.elements[0].color=color(base)
            a.color_ramp.elements[1].position=.74
            a.color_ramp.elements[1].color=color(patina)
            put(height,a.inputs[0]);put(a.outputs[0],sh.inputs[0])
    return m

wood=paint('Adze marks','baa183',.585,0,resources/'Surfaces/wood_planks_diff_1k.jpg',.381,127)
rust=paint('Machinist steel','b3c2ce',.385,.673,resources/'Surfaces/metal_plate_02_diff_1k.jpg',.262,460)
ash=paint('Fresh cut','ae723f',.62,0,None,.188,513,'e1ad75')
scratch=paint('Cut','d8a268')
old=paint('Old sealant','342116',.42)
fog=paint('Waxed linen','3d4c42',.742,0,None,.153,2206,'242d28')
leather=paint('Oiled canvas','33281d',.577,0,None,.28,610,'564332')
tweed=paint('Waxed thread','b2946b',.81,0,None,.187,1747)
foil=paint('Gunmetal','383f40',.336,.76,None,.17,366,'62695f')
brass=paint('Cast brass','ae6b27',.281,.87,None,.244,361,'d8b969')
gold=paint('Worn gauge metal','f9c35a',.227,.886,None,.236,249,'b58537')
zinc=paint('Zinc','9a9586',.327,.836,None,.229,470,'d5d4c5')
polish=paint('Ratchet','ced0c1',.231,.867,None,.092,657,'7b837c')
black=paint('Black oxide','141c1b',.295,.47,None,.192,339,'434745')
rubber=paint('Soft grip','111a1e',.666,0,None,.18,873,'222c2b')
shadow=paint('Occluded','16100c',.77)
red=paint('Marker red','c13b21',.369,.042,None,.115,677,'7b1f15')
yellow=paint('Machinery yellow','f69926',.413,.071,None,.142,327,'eead2f')
forest=paint('Dark green','14362b',.47,.027,None,.149,941,'3a4337')
pencil=paint('Graphite','44413b',.335,.482)
eraser=paint('Faded rubber','c56558',.791,0,None,.213,869,'ae5953')
white=paint('Ivory paint','f2eacf',.33,.047,None,.119,783,'d6d3bd')
matte=paint('File edges','bda882',.934,0,None,.22,1126,'e0d0aa')
slip={p.stem:paint(p.stem,'fffaef',.765 if p.stem!='Rule' else .346,0 if p.stem!='Rule' else .374,p,.143,1439) for p in sorted(paper.glob('*.png'))}
coffee=paint('Dark roast','281409',.092,.024)
froth=paint('Coffee bubbles','994c1c',.204,0,None,.18,825,'dda561')
blue=paint('Enamel','18333e',.205,.128,None,.121,753,'214765')
porcelain=paint('Porcelain','eee0bd',.226,.062,None,.11,613,'dad6bd')
glass=paint('Flint','f6f6e6',.106,0)
glass.node_tree.nodes['Principled BSDF'].inputs['Transmission Weight'].default_value=.963
glass.node_tree.nodes['Principled BSDF'].inputs['IOR'].default_value=1.465
cork=paint('Stopper','774927',.847,0,None,.649,986,'d8a873')
stock={}
def prop(name,data,at,parent=None,angle=0):
    o=D.objects.new(name,data)
    collection.objects.link(o)
    if parent:o.parent=parent
    o.location=V(at)*S
    o.rotation_euler=rot(angle)
    return o
def shape(name,parent,verts,faces,material,at=(0,0,0),angle=0,bevel=0,smooth=False,uvs=None):
    me=D.meshes.new(name)
    me.from_pydata([V(v)*S for v in verts],[],faces)
    me.materials.append(material)
    if uvs:
        layer=me.uv_layers.new()
        for i,loop in enumerate(me.loops):layer.uv[i].vector=uvs[loop.vertex_index]
    me.update()
    if smooth:me.shade_smooth();me.set_sharp_from_angle(angle=rad(54))
    ob=prop(name,me,at,parent,angle)
    if bevel:
        b=ob.modifiers.new('Broken edges','BEVEL')
        b.width=bevel*S;b.segments=3;b.limit_method='ANGLE'
        b.angle_limit=rad(34);b.harden_normals=True
    return ob
def box(parent,at,span,mat,angle=0,bevel=.7,name='Block'):
    a,b,h=(d*.5 for d in span)
    verts=[(x,y,z) for z in (-h,h) for x,y in ((-a,-b),(a,-b),(a,b),(-a,b))]
    return shape(name,parent,verts,[(0,3,2,1),(4,5,6,7),(0,1,5,4),(1,2,6,5),(2,3,7,6),(3,0,4,7)],mat,at,angle,bevel)
def lathe(parent,at,t,mat,angle=0,n=64,name='Turning',closed=False,uv=False,smooth=True,bevel=0,phase=0):
    v=[];f=[];coords=[]
    R=max(r for z,r in t)
    for j,(z,r) in enumerate(t):
        for i in range(n):
            a=2*pi*i/n+phase
            x,y=cos(a)*r,sin(a)*r;v.append((x,y,z))
            if uv:coords.append((.5+.5*x/R,.5+.5*y/R))
            if j or closed:
                b=(j-1)%len(t)*n
                v1=b+i;v2=b+(i+1)%n
                f.append((v1,v2,j*n+(i+1)%n,j*n+i))
    if not closed:
        f.append(tuple(reversed(range(n))));f.append(tuple(range(len(v)-n,len(v))))
    return shape(name,parent,v,f,mat,at,angle,bevel,smooth,coords if uv else None)
def disk(parent,at,r,t,mat,angle=0,n=56,bevel=.21,**kw):
    return lathe(parent,at,[(-t*.5,r),(.5*t,r)],mat,angle,n,bevel=bevel,**kw)
def ring(parent,at,r,t,mat,angle=0,n=72,profile=10):
    return lathe(parent,at,[(t*sin(pi*2*j/profile),r+t*cos(pi*2*j/profile)) for j in range(profile)],mat,angle,n,closed=True)
def curve(parent,pts,d,mat,name='Wire'):
    b=D.curves.new(name,'CURVE')
    b.dimensions='3D';b.bevel_depth=d*S;b.bevel_resolution=3;b.resolution_u=10
    spl=b.splines.new('POLY')
    spl.points.add(len(pts)-1)
    for p,q in zip(spl.points,pts):p.co=(*[S*i for i in q],1)
    b.materials.append(mat)
    return prop(name,b,(0,0,0),parent)
def arc(parent,at,r,d,start,end,mat,n=24):
    curve(parent,[(at[0]+r*cos(a),at[1]+r*sin(a),at[2]) for a in [start+(end-start)*i/n for i in range(n+1)]],d,mat)
def billet(parent,at,mat,L=32,r=9,phase=0):
    disk(parent,at,r,L,mat,angle=(0,90,0),n=6,smooth=False,phase=phase)
def sheet(parent,at,w,h,mat,angle=0,curl=0,fold=False,uv=(0,0,1,1)):
    u,v=(40,28) if curl else (1,1)
    pts=[];faces=[];coords=[]
    for j in range(v+1):
        for i in range(u+1):
            x=i/u;y=j/v
            z=curl*((1-y)**12*(.7+.3*sin(9*x))+.37*y**14+1.42*x**18+.87*(1-x)**15+.1*sin(4*y+2*x))
            if fold:
                z+=.91*abs(x*8%2-1)+.62*abs(y*4%2-1)
            k=j*(u+1)+i
            pts.append(((x-.5)*w,(y-.5)*h,z))
            coords.append((uv[0]+x*uv[2],uv[1]+y*uv[3]))
            if i!=u and j!=v:faces.append((k,k+1,k+u+2,k+u+1))
    ob=shape(mat.name,parent,pts,faces,mat,at,angle,smooth=True,uvs=coords)
    if curl:
        b=ob.modifiers.new('Paper stock','SOLIDIFY');b.thickness=S*.33
    return ob

def board(parent,id):
    # Sawn timber with an inset steel edge and a canvas writing pad.
    sheet(parent,(0,0,-.2),2030,1400,wood,uv=(.3701*id,.127+.024*id,1.235,.8517))
    for y in [-448,419]:
        for x in (-812,-427,55,627,871):
            disk(parent,(x,y,0),8,.92,rust,bevel=.41)
            disk(parent,(x,y,.48),6,.77,zinc,bevel=.36)
            box(parent,(x,y,.91),(10,1.2,.26),shadow,rand(-57,72),.13)
    # Old knife cuts and drops of oil break the repeat in the timber photo.
    for j in range(167):
        x=rand(-958,958);y=rand(-600,600)
        s=rand(3,92)
        pt=[(x,y,.023),(x+s*.424,y+rand(-6,6),.014),(x+s,y+rand(-9,9),.022)]
        curve(parent,pt,rand(.09,.41),random.choice([old,leather,ash]),'Scuff')
    for k in range(3):
        x=[593,-736,134][k];y=[-89,240,-387][k]
        for j in range(13):
            a=rand(-3,3)
            arc(parent,(x,y,0),rand(72.5,76.7),rand(.22,.84),a,a+rand(.09,1.71),old)
    box(parent,(0,0,3.71),(1138,688,6),leather,bevel=3.1,name='Writing pad')
    box(parent,(0,0,7.33),(1130,682,2.52),fog,bevel=1.18,name='Felt')
    for sign in [-1,1]:
        for i in range(67):
            y=-328+i*9.86
            curve(parent,[(sign*561,y,8.491),(sign*561,y+6.86,8.58)],.62,tweed,'Seam')
        for i in range(113):
            x=-555+i*9.84
            curve(parent,[(x,sign*337,8.511),(x+6.61,sign*337,8.51)],.58,tweed,'Seam')
        for x in [-557,557]:
            disk(parent,(x,sign*333,8.65),3.7,1.36,brass,bevel=.48)
            box(parent,(x,sign*333,9.38),(5.98,1,.29),old,rand(-31,37),.14)
def drawing_pencil(parent,x,y,z,angle,mat):
    o=prop('Survey pencil',None,(x,y,z),parent,angle)
    billet(o,(-7,0,0),mat,291,8,.52)
    disk(o,(-149,0,0),8.25,18,zinc,(0,90,0),32)
    for i in [-157,-154,-147,-142,-140]:
        ring(o,(i,0,0),8.26,.67,polish,(0,90,0),36,7)
    disk(o,(-166,0,0),7.67,16.47,eraser,(0,90,0),32,1.19)
    lathe(o,(139,0,0),[(-4,7.4),(0,7.91),(29,1.91)],ash,(0,90,0),12)
    lathe(o,(168,0,0),[(0,2),(5,.7)],pencil,(0,90,0),8)
    for j in range(4,104,6):
        box(o,(j,0,7.04),(rand(.43,3),2.57,.09),gold,0,.031)
    for j in range(8):
        x=rand(-126,127)
        curve(o,[(x,-3.9,6.99),(x+rand(1,6),-3.9,6.99)],.35,ash,'Wear')
    return o
def mug(parent,x,y,z,angle,outer):
    o=prop('Enamel cup',None,(x,y,z),parent,angle)
    lathe(o,(0,0,0),[(0,70),(.71,76),(3,79),(8,81),(16,82),(142,84),(161,84),(168,87),(169,85),(165,83.41),(18,80.67),(6,77)],outer,n=126,closed=True)
    # The cup wall faces in. An open surface allows the coffee to catch the sky.
    lathe(o,(0,0,0),[(169,86),(168,81.9),(148,81.5),(28,79),(14,73),(12,69),(14,78),(158,82.87)],porcelain,n=120,closed=True)
    ring(o,(0,0,168),84,3.3,blue,n=120,profile=16)
    curve(o,[(78+72*sin(i*pi/64),0,92+54*cos(i*pi/64)) for i in range(65)],10,outer,'Cup handle')
    for h in (37,147):disk(o,(80,0,h),15,9,outer,(0,90,0),42,2.5)
    disk(o,(0,0,132),81.87,12,coffee,n=130)
    ring(o,(0,0,137),79.77,2.23,coffee,n=120)
    # Broken foam around the meniscus.
    for i in range(106):
        a=rand(-3.2,3.2) if i%3==1 else rand(.71,3.1);r=rand(71,79) if i%4 else rand(54,77)
        b=rand(.51,2.82)
        disk(o,(r*cos(a),r*sin(a),138.39),b,.573,random.choice([froth,old]),n=9)
        if b>1.98:ring(o,(r*cos(a),r*sin(a),138.74),b*.83,.172,froth,n=13,profile=5)
    for j in range(11):
        a=rand(-pi,pi)
        arc(o,(0,0,171.38),84,rand(.34,1.69),a,a+rand(.023,.0923),black,12)
    return o
def transit(parent,x,y,z,angle):
    o=prop('Pocket compass',None,(x,y,z),parent,angle)
    lathe(o,(0,0,0),[(0,64),(3,70),(8,74),(18,76),(28,74),(29,70)],brass,n=96)
    disk(o,(0,0,31),72,4,black,n=97)
    for i in range(86):
        a=i*2*pi/86
        box(o,(74*cos(a),74*sin(a),24),(3,1.37,8),gold,i*360/86,.42)
    disk(o,(0,0,33.431),65,.68,slip['Compass'],n=128,uv=True)
    ring(o,(0,0,36),69,3.28,gold,n=128,profile=14)
    ring(o,(0,0,38),65.3,1.05,zinc,n=128)
    # Twin counterbalanced ends, ground facet and ruby bearing.
    for k,m in enumerate([red,black]):
        axis=13+k*180
        shape('Bearing needle',o,[(-5.7,0,34.93),(0,60,34.93),(5.7,0,34.93),(0,0,37.43)],
              [(0,3,1),(3,2,1),(0,2,3),(0,1,2)],m,angle=axis)
    disk(o,(0,0,37.59),5,2.2,brass)
    disk(o,(0,0,39.24),2.6,1.7,black)
    disk(o,(0,0,40.63),65,.41,glass,n=86)
    ring(o,(0,0,41),65,1.3,brass,n=128)
    disk(o,(0,76,14),9.26,17,brass,(-90,0,0),22)
    disk(o,(0,86,14),13,7,gold,(-90,0,0),22)
    ring(o,(0,103,14),18,3,brass)
    return o
def dram(parent,x,y,z,a):
    o=prop('Assay vial',None,(x,y,z),parent,a)
    tube=prop('Container',None,(0,0,0),o,(0,90,0))
    lathe(tube,(0,0,0),[(-54,14),(-53,16),(-49,17),(33,17),(37,15),(41,11),(57,11),(58.6,8.25),(40,8.54),(33,15),(-48,15),(-49,13)],glass,n=72,closed=True)
    ring(tube,(0,0,55),11,1.64,glass)
    for i in range(4):ring(tube,(0,0,43+i*2.25),11,.91,glass)
    lathe(tube,(0,0,0),[(42,7.731),(55,8.3),(59.7,8.79),(60,11),(74,11.4)],cork,n=24)
    for i in range(180):
        h=rand(1.3,2.95); xx=rand(-43,25);yy=rand(-10,10)
        zz=rand(-11,-3-.092*xx)
        if yy*yy+zz*zz<145:
            disk(o,(xx,yy,zz),h,h*.696,random.choice([brass,gold,gold]),(rand(-32,44),rand(-47,43),rand(0,360)),7,.15)
    return o

def washer(parent,x,y,z,outer,bore,t,mat,sides=56,angle=0,name='Washer'):
    return lathe(parent,(x,y,z),[(0,outer*.921),(.15*t,outer),(t*.85,outer),(t,outer*.921),(t,bore*1.036),(t*.927,bore),(.084*t,bore),(0,bore*1.036)],mat,angle,sides,name,closed=True,smooth=sides>18)
def nut(parent,x,y,z,r,angle):
    o=washer(parent,x,y,z,r,.51*r,r*.891,zinc,6,angle,'Hex nut')
    for i in range(5):ring(o,(0,0,r*(.135+.141*i)),r*.524,r*.045,foil,n=27,profile=6)
    return o
def wrench(parent,x,y,z,angle):
    o=prop('Ring spanner',None,(x,y,z),parent,angle)
    washer(o,-174,0,0,37,25,19.6,polish,65,name='Ring')
    washer(o,-174,0,.61,26,21.46,18.28,foil,12,12,'Twelve point')
    a=lathe(o,(-137,0,9.73),[(-10,18),(8,15),(23,12),(230,12),(247,16),(273,21)],polish,(0,90,0),28)
    a.scale.x=.497
    box(o,(0,0,15.41),(212,14.47,1.75),zinc,bevel=.87)
    box(o,(0,0,16.31),(204,11,.433),foil,bevel=.213)
    box(o,(0,0,16.61),(200,10.122,.29),zinc,bevel=.142)
    profile=[(-44,-11),(-39,-22),(-32,-33),(-19,-42),(-5,-46),(18,-41),(29,-36),(42,-22),(42,-19),(-3,-19),(-12,-16),(-18,-7),(-18,7),(-12,16),(-3,19),(42,19),(42,22),(29,36),(18,41),(-5,46),(-19,42),(-34,31),(-43,16)]
    count=len(profile)
    shape('Jaw',o,[(u,v,d) for d in [0,20] for u,v in profile],
          [tuple(reversed(range(count))),tuple(range(count,count*2))]+
          [(i,(i+1)%count,count+(i+1)%count,count+i) for i in range(count)],polish,(156,0,0),-16,2.19)
    return o
def punch(parent,x,y,z,angle):
    o=prop('Steel punch',None,(x,y,z),parent,angle)
    lathe(o,(0,0,0),[(-137,4.84),(-134,8.5),(-94,9.43),(-84,13.71),(16,13.71),(22,12.3),(55,11.6),(125,2.53),(129,.532)],foil,(0,90,0),36)
    for i in range(34):ring(o,(-83+i*2.87,0,0),13.63,.774,zinc,(0,90,0),33,5)
    for i in range(2):ring(o,(23+i*3,0,0),12.37,.79,gold,(0,90,0),28,6)
def dividers(parent,x,y,z,angle):
    top=prop('Dividers',None,(x,y,z),parent,angle)
    ring(top,(0,0,20),37,5.4,foil,n=96)
    for sign in [-1,1]:
        o=prop('Point',None,(sign*6,-17,0),top,sign*16)
        a=lathe(o,(0,0,0),[(-43,2.4),(-12,13),(1,17),(42,16),(62,13),(189,11),(251,7),(323,2.84),(332,.37)],zinc,(90,0,0),24)
        a.scale.y=.426
        disk(o,(0,-16,8),12.7,5.2,brass,n=12)
        disk(o,(0,-16,12),9.87,6,polish)
        box(o,(0,-16,15.09),(13,2.37,.27),shadow,18,.096)
    disk(top,(0,-15,13),20,9,brass,n=88)
    disk(top,(0,-15,19),12,5,polish,n=65)
    disk(top,(0,-121,2),3.7,167,polish,(0,90,0),21)
    disk(top,(60,-121,2),16.4,16,brass,(0,90,0),31)
    for i in range(32):
        a=i*pi/16
        box(top,(60,-121+16*cos(a),2+16*sin(a)),(16.1,1.52,1.89),gold,(i*360/32,0,0),.26)
def fastener(parent,x,y,z,angle):
    o=prop('Clip',None,(x,y,z),parent,angle)
    pts=[(-8,-12,.2),(-8,33,.2)]
    for i in range(15):
        a=(1-i/14)*pi;pts.append((3+11*cos(a),32+11*sin(a),.2+i*.171))
    pts.extend([(14,-27,2.84)])
    for i in range(15):
        a=-i*pi/14;pts.append((-.5+14.5*cos(a),-27+14.5*sin(a),2.84))
    pts.extend([(-15,17,2.84)])
    for i in range(15):
        a=pi*(1-i/14);pts.append((-3+12*cos(a),17+12*sin(a),2.84))
    pts.append((9,-20,2.84))
    curve(o,pts,1.46,zinc,'Paper clip')
def spatula(parent,x,y,z,angle):
    o=prop('Specimen tray',None,(x,y,z),parent,angle)
    lathe(o,(0,0,0),[(0,46),(1,52),(20,78),(23,78),(23,75),(4,50),(3,43)],brass,n=84)
    ring(o,(0,0,23),77,1.48,gold)
    for j in range(244):
        a=rand(-pi,pi);r=rand(1,43)
        tr=rand(1.54,5.37)
        ob=disk(o,(cos(a)*r,sin(a)*r,3.6+max(0,1-r/41)*rand(2,8)),tr,.4*tr,random.choice([gold,gold,gold,brass,foil]),
             (rand(-57,47),rand(-51,48),rand(-55,63)),7,.36)
        ob.scale.x=rand(.561,1.62)
    return o
def ruler(parent,x,y,z,angle):
    obj=prop('Rule',None,(x,y,z),parent,angle)
    box(obj,(0,0,0),(423,56,2.69),polish,0,1.02)
    sheet(obj,(0,0,1.38),421,55,slip['Rule'])
    return obj

# The camera sees a different work station for each discipline. The same
# writing pad gives the menus a consistent scale when the aspect ratio changes.
for shelf,title in enumerate(('Assay office','Survey office','Motor pool')):
    collection=D.collections.new(title)
    scene.collection.children.link(collection)
    desk=prop(title,None,(2420*shelf,0,0))
    board(desk,shelf)
    if shelf==0:
        sheet(desk,(-572,184,1.06),463,319,slip['TS'],-13,.531)
        sheet(desk,(-560,187,2.49),463,319,slip['TS'],-8,.49)
        sheet(desk,(-625,132,4.21),173,207,slip['Portrait1'],8,.42)
        sheet(desk,(-655,151,5.57),173,207,slip['Portrait0'],16,.44)
        fastener(desk,-673,242,6.4,-24)
        drawing_pencil(desk,-604,-145,8.29,-79,yellow)
        drawing_pencil(desk,-649,-139,8.23,99,forest)
        mug(desk,674,246,1.73,-27,blue)
        spatula(desk,661,-228,.56,-11)
        dram(desk,639,-76,17.25,41)
        for i in range(18):
            x=rand(582,763);y=rand(-169,-92)
            if(x-661)**2+(y+228)**2>83**2:disk(desk,(x,y,1.42),rand(1.51,4.36),1.76,gold,n=9)
        sheet(desk,(-129,437,1.03),379,261,slip['WO'],3,.42)
        fastener(desk,-238,371,3.,-7)
        ruler(desk,184,-396,1.751,4)
    elif shelf==1:
        sheet(desk,(-495,58,1.24),688,521,slip['Traverse'],-17,.83,True)
        transit(desk,-654,168,4.3,23)
        drawing_pencil(desk,-609,-143,10.8,97,yellow)
        drawing_pencil(desk,-665,-149,10.3,-86,red)
        sheet(desk,(648,-132,1.12),586,444,slip['Traverse'],8,1.1,True)
        ruler(desk,659,-129,6.32,-73)
        dividers(desk,682,296,16.,-1)
        mug(desk,276,472,1.2,20,forest)
        sheet(desk,(-214,-412,.93),418,288,slip['WO'],-6,.63)
        for i in range(3):fastener(desk,-390,-349+i*-21,6.17,81+i*9)
    else:
        sheet(desk,(-497,46,.74),628,437,slip['Sprocket'],-14,.721)
        wrench(desk,-650,39,2.393,78)
        washer(desk,-605,307,2.73,23,9,4.71,polish)
        nut(desk,-676,326,2.22,29,-15)
        nut(desk,-704,260,2.17,19,7)
        washer(desk,-637,-211,2.34,39,24,12.7,foil)
        nut(desk,-597,-267,3.17,24,27)
        punch(desk,-212,405,13.9,-6)
        sheet(desk,(542,204,1.28),508,350,slip['WO'],8,.731)
        sheet(desk,(589,177,3.25),485,334,slip['WO'],17,.6)
        fastener(desk,603,314,5.24,13)
        drawing_pencil(desk,625,125,11.51,-98,red)
        ruler(desk,717,178,6.48,71)
        punch(desk,665,-167,15.49,72)
        for j,(xx,yy) in enumerate([(609,-80),(599,-213),(716,-243)]):
            nut(desk,xx,yy,1.48,22+j*1.62,rand(-66,37))
        for i in range(4):washer(desk,762-45*i,-361+rand(-16,15),1.032,19,8.7,4.17,foil if i%2 else zinc)
        sheet(desk,(226,-372,.74),502,348,slip['Sprocket'],4,.67)
    # A high transom throws broad, soft shadows across each bench.
    for x in [-654,167,807]:
        post=box(desk,(x+142,-320,591),(57,3800,19),shadow,14,0,'Muntin')
        post.visible_camera=False;post.visible_diffuse=False;post.visible_glossy=False
    beam=box(desk,(368,-928,588),(4000,119,15),shadow,7,0,'Transom')
    beam.visible_camera=False;beam.visible_diffuse=False;beam.visible_glossy=False
scene.unit_settings.system='METRIC'
scene.render.engine='CYCLES'
scene.render.film_transparent=False
scene.render.resolution_x=1800
scene.render.resolution_y=1080
scene.render.resolution_percentage=100
scene.render.fps=24
scene.frame_start=1
scene.frame_end=3
scene.view_settings.view_transform="AgX"
scene.view_settings.look="AgX - Medium High Contrast"
scene.world=D.worlds.new('Whitewashed ceiling')
scene.world.color=(.381,.417,.48)
bpy.context.preferences.filepaths.save_version=0
for tex in D.images:
    if tex.source=='FILE' and tex.filepath:
        full=Path(bpy.path.abspath(tex.filepath))
        if full.exists():
            tex.pack()
            tex.filepath='//paper/'+full.name
print("OFFICE",len(D.objects),"props and trim,",len(D.materials),"finishes")
bpy.ops.wm.save_as_mainfile(filepath=str(root/'Art/Blender/Office.blend'),compress=True)
