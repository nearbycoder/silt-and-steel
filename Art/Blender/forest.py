"""Produce the two distances of foliage used by the terrain streamer.
The top row shows the crowns from the side. Row two is the actual limb
viewed from above. Row three is a ground-level slice through the sedges.
No image inputs. The camera photographs the same meshes on the two scales.
"""
from pathlib import Path
from mathutils import Vector as V, Euler
import bpy, math, random, os
from math import cos, sin, tau, pi
import array
random.seed(865)
R=random.uniform
I=random.randint
ROOT=Path(__file__).resolve().parents[2]
bpy.ops.wm.read_factory_settings(use_empty=True)
scene=bpy.context.scene
scene.name='Gannet Basin / tree nursery'
scene.render.engine='CYCLES'
scene.cycles.samples=int(os.getenv('SILT_SAMPLES','20'))
scene.cycles.max_bounces=0
scene.cycles.use_denoising=False
scene.render.film_transparent=True
scene.render.image_settings.file_format='PNG'
scene.render.image_settings.color_mode='RGBA'
scene.render.resolution_x=scene.render.resolution_y=2048
scene.render.resolution_percentage=100
scene.render.filepath=str(ROOT/'Game/Assets/Resources/Surfaces/Boreal.png')
scene.view_settings.view_transform='Standard'
cam=bpy.data.cameras.new("Canopy atlas")
cam.type='ORTHO'
cam.ortho_scale=4
view=bpy.data.objects.new("Canopy proof",cam)
view.location=(2,2,12)
scene.collection.objects.link(view)
scene.camera=view
base=bpy.data.materials.new("Pigment")
base.use_nodes=True
tree=base.node_tree
tree.nodes.clear()
colour=tree.nodes.new('ShaderNodeAttribute')
colour.attribute_name="Tone"
colour.location=(-370,0)
pigment=tree.nodes.new("ShaderNodeEmission")
out=tree.nodes.new("ShaderNodeOutputMaterial")
out.location=(210,0)
tree.links.new(colour.outputs[0],pigment.inputs[0])
tree.links.new(pigment.outputs[0],out.inputs[0])

def rgb(text):
    return V([float(int(text[k:k+2],16)) for k in (0,2,4)])
def lin(c):return tuple((max(0,min(255,v))/255)**2.2 for v in c)+(1,)
class Stock:
    def __init__(self):
        self.pts=[];self.polys=[]
        self.colours=array.array('f')
    def emit(self,poly,c):
        n=len(self.pts)
        self.pts.extend(poly)
        self.polys.append(tuple(range(n,n+len(poly))))
        self.colours.extend(lin(c))
    def wood(self,a,b,r1,r2,c):
        a,b=V(a),V(b)
        axis=(b-a).normalized()
        side=axis.cross(V((0,0,1)))
        if side.length<.01:side=V((1,0,0))
        side.normalize()
        up=axis.cross(side)
        for i in range(3):
            d1=side*cos(i*tau/3)+up*sin(i*tau/3)
            d2=side*cos((i+1)*tau/3)+up*sin((i+1)*tau/3)
            self.emit([a+r1*d1,a+r1*d2,b+r2*d2,b+r2*d1],c*(1-i*.116))
    def blade(self,a,b,span,c):
        self.emit([a-span,a+span,b],c)
    def finish(self,name):
        m=bpy.data.meshes.new(name)
        m.from_pydata(self.pts,[],self.polys)
        m.materials.append(base)
        colour=m.attributes.new(name="Tone",type='FLOAT_COLOR',domain='FACE')
        colour.data.foreach_set("color",self.colours)
        m.update()
        return m

def grow(m,at,scale,rot=(0,0,0)):
    o=bpy.data.objects.new(m.name,m)
    scene.collection.objects.link(o)
    o.location=at
    o.scale=V((1,1,1))*scale if isinstance(scale,(int,float)) else scale
    o.rotation_euler=rot
    return o

heart=rgb('6c553c')
sap=rgb('897052')
bark=rgb('4d4235')
zaxis=V((0,0,1))
def laterals(seed,tip,n,reach,angle):
    delta=tip-seed
    tangent=delta.normalized()
    base=tangent.cross(zaxis).normalized()
    for j in range(n):
        t=(j+.2)/n
        a=seed+delta*t
        direction=base*(1 if j%2==0 else -1)
        lam=angle*R(.69,1.28)
        axis=tangent*cos(lam)+direction*sin(lam)+zaxis*R(-.34,.27)
        length=reach*(1-t*.745)*R(.648,1.133)
        yield a,a+axis*length,t

def spray(o,x,y,length,reaches,needles,pigment):
    axis=(y-x).normalized()
    across=axis.cross(zaxis).normalized()
    normal=across.cross(axis).normalized()
    for k in range(reaches):
        t=(k+R(.1,.98))/reaches
        at=x+(y-x)*t
        angle=k*2.399
        up=normal*(.67*cos(angle)+.316)
        side=sin(angle)
        face=across*side+up+axis*R(.32,1.291)
        w=R(.00121,.00234) if needles else R(.00311,.00563)
        v=at+face.normalized()*length*(1.29-t*.531)*R(.6,1.26)
        c=pigment*R(.722,1.189)*(.719+t*.63)
        o.blade(at,v,(across*.707+normal*.346+axis*.318)*w,c)

def evergreen(kind,full,lean):
    o=Stock()
    shadow=rgb('304139' if kind==0 else '435037')
    mid=rgb('465c4a' if kind==0 else '586644')
    bud=rgb('8b9766' if kind==0 else '9b9e5b')
    N=15 if full else 12
    def rib(t):
        return V((.041*sin(5*t)+.019*t,.028+t*.895,(1.74*t*t-1.77*t)*lean+.013*sin(t*19)))
    for n in range(N):
        t=n/N
        o.wood(rib(t),rib((n+1)/N),.011*(1.072-t),.01*(1.066-t),heart if n<10 else sap)
        if n<2:continue
        for side in (1,-1):
            if R(0,1)<(.186 if full else .086):continue
            d=t+R(-.015,.021)
            x=rib(d)
            angle=R(.626,1.18)
            reach=(.381*(1-d)**.55+.026)*R(.65,1.087)
            to=V((side*sin(angle),cos(angle),R(-.29,.25)))
            reach=min(reach,(.361-side*x.x)/sin(angle),(.935-x.y)/max(.15,cos(angle)))
            y=x+to*reach
            y.z+=.022
            elbow=x.lerp(y,.52)+V((0,-.022,-.029))
            o.wood(x,elbow,.006,.004,heart);o.wood(elbow,y,.004,.0018,sap)
            power=R(.724,1.228)*(.75+t*.495)
            c=shadow.lerp(mid,R(.2,1))*power
            spray(o,x,y,.028,28 if full else 10,full,c)
            for u,v,s in laterals(x.lerp(y,.11),y,9 if full else 7,min(.098,reach*.732),.763):
                u.z-=.021*sin(pi*s)
                v.y+=.021
                if abs(v.x)>.43:v.x*=.901
                if v.y>.956:v.y=.956
                v.z-=R(.021,.088)*(1-s)
                p=c.lerp(bud,R(.0,.32)*s)
                if full:
                    o.wood(u,v,.0025,.00093,heart)
                    spray(o,u,v,.031,28,True,p)
                    for a,b,k in laterals(u,v,4,.041,.618):
                        spray(o,a,b,.021,12,True,p*R(.74,1.261))
                else:
                    spray(o,u,v,.042,14,False,p)
    spray(o,rib(.841),rib(1.025),.031,84,True,mid)
    return o.finish(('Black spruce' if kind==0 else 'Lodgepole')+(' / detail' if full else ' / crown'))
def broadleaf(kind,detailed):
    o=Stock()
    dark=rgb('57623e' if kind==2 else '95632d')
    light=rgb('8f944b' if kind==2 else 'd9a646')
    origin=V((0,.014,0))
    tip=V((R(-.064,.064),.871,.038))
    o.wood(origin,tip,.011,.003,bark)
    for a,b,t in laterals(origin+V((0,.109,0)),tip,17 if detailed else 12,.422,1.191):
        b.x=max(-.394,min(.394,b.x));b.y=min(b.y,.891)
        elbow=a.lerp(b,.392)-V((0,.038,.03))
        o.wood(a,elbow,.006,.004,heart);o.wood(elbow,b,.005,.001,heart)
        tint=dark.lerp(light,R(.19,.892))*R(.73,1.13)
        for e,f,g in laterals(a.lerp(b,.292),b,9 if detailed else 6,.157,.94):
            e.y-=.025*sin(g*pi);f.y+=.026
            f.x=max(-.361,min(.354,f.x));f.y=min(.913,f.y)
            o.wood(e,f,.0026,.0013,bark)
            for j in range(10 if detailed else 6):
                s=j/11
                l=e.lerp(f,s)+V((R(-.039,.039),R(-.015,.014),R(-.032,.046)))
                v=V((sin(j*2.413),R(-.69,1.28),R(-.51,.49))).normalized()
                axis=v.cross(zaxis).normalized()
                length=R(.024,.055) if detailed else R(.045,.094)
                col=tint*R(.73,1.27)*(1+s*.14)
                end=l+v*length
                if end.y>.965 or abs(end.x)>.462:continue
                wa=axis*length*R(.19,.409)
                mid=l.lerp(end,.39)
                if detailed:
                    for s in (-1,1):
                        o.emit([l,mid+wa*s,l.lerp(end,.798)+wa*s*.57,end],col*(1+s*.071))
                else:o.emit([l,mid+wa,end,mid-wa],col)
    return o.finish(('Cottonwood' if kind==2 else 'Aspen')+' sprays')

def crown(kind,bank):
    leafy=kind>1
    x=kind+.498
    y=2.027
    height=1.82 if not leafy else 1.73
    lean=R(-.078,.076)
    def center(f):return V((x+lean*f+.009*sin(f*11),y+height*f,-.012))
    tree=Stock()
    c=rgb('887c60') if leafy else bark
    for j in range(13):
        h=j/13
        tree.wood(center(h),center((j+1)/13),.0211*(1-h*.905),.02*(1-h*.97),c)
    for j in range(34):
        h=R(.031,.41 if leafy else .198)
        at=center(h)
        tree.wood(at,at+V((R(-.187,.194),R(-.055,.144),0)),.003,.00088,heart)
    grow(tree.finish('Leader'),(0,0,0),1)
    levels=(23,19,14,12)[kind]
    bare=(.089,.232,.339,.379)[kind]
    for j in range(levels):
        frac=j/levels;z=bare+(1-bare)*frac
        length=.421*(.074+pow(1-frac,.814)) if not leafy else .39*max(.24,sin((frac+.14)*pi*.846))**.61
        for k in range(6 if not leafy else 5):
            az=k*tau/6+j*2.399+R(-.487,.486)
            pitch=R(-.441,.182)+z*.59-.113 if not leafy else R(.605,1.206)
            pitch+=max(0,(z-.78)*2.675)
            p=center(z+R(-.021,.021))
            if R(0,1)<.073:continue
            size=min(length*R(.711,1.233),.413,(3.961-p.y)/max(.26,sin(pitch)+.22))
            size=min(size,max(.02,(.463-abs(p.x-x))/(.35+abs(cos(az))*.788)))
            up=V((cos(pitch)*cos(az),sin(pitch),sin(az)*cos(pitch)))
            orientation=up.to_track_quat('Y','Z')
            roll=Euler((0,R(-.61,.64),0)).to_quaternion()
            grow(random.choice(bank),p,size,(orientation@roll).to_euler())
    grow(bank[0],center(.918),.20)

def meadow(kind):
    o=Stock()
    foot=rgb('52422b')
    grass=rgb(('8d874e','968252','617342','898047')[kind])
    for j in range((178,186,155,137)[kind]):
        x=R(-.319,.316)
        l=R(.088,.959)*(1-.462*abs(x)*2.9)
        d=R(-.28,.279)+x*.332
        z=R(-.064,.065)
        thick=R(.0028,.0079)
        base=V((x,.023,z))
        hue=grass*R(.61,1.16)
        dx=max(-.466,min(.466,x+d))-x
        age=R(.04,.54)
        height=l*(1-age*.724)
        def pt(t):return base+V((dx*(t*.24+.76*t*t),l*t*(1-age*t),t*(age-.14)*.254))
        for k in range(5):
            a=k*.2;b=a+.2
            w=V((.82*thick,0,.5*thick))
            A=pt(a);B=pt(b)
            o.emit([A-w*(1-a),A+w*(1-a),B+w*(1-b),B-w*(1-b)],
                foot.lerp(hue,a+.15)*(.54+a*.97))
    if kind in (1,3):
        for j in range(21 if kind==1 else 10):
            x=R(-.311,.312)
            y=R(.478,.909)*(1-.49*abs(x))
            b=V((x,.023,R(-.051,.066)))
            t=V((x+R(-.143,.131),y,R(-.05,.048)))
            o.wood(b,t,.0031,.0016,grass)
            pigment=rgb('aa965f') if kind==1 else rgb('937391')
            for i in range(28):
                a=i*2.399
                r=i/28
                pos=b.lerp(t,.907+.158*r)+V((.011*cos(a),0,.011*sin(a)))
                to=pos+V((cos(a),1.372,sin(a)))*(.012*(2-r))
                o.blade(pos,to,V((.0037 if kind==1 else .012,0,.003)),pigment*R(.7,1.38))
    return o.finish('Fireweed' if kind==3 else 'Sedge')

for kind in range(4):
    maker=evergreen if kind<2 else broadleaf
    bank=[maker(kind,False,.072) if kind<2 else maker(kind,False) for i in range(3)]
    crown(kind,bank)
    bough=maker(kind,True,.039) if kind<2 else maker(kind,True)
    grow(bough,(kind+.5,1,0),1)
    grow(meadow(kind),(kind+.5,0,0),1)
bpy.ops.wm.save_as_mainfile(filepath=str(ROOT/'Art/Blender/Nursery.blend'),compress=True)
bpy.ops.render.render(write_still=True)

# Render the undergrowth separately. A fresh scene keeps the folded blades and
# willows independently inspectable, and lets both plates keep their mipmaps.
exec(compile((Path(__file__).with_name("thicket.py")).read_text(),"thicket.py","exec"))
