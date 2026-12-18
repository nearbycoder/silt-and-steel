"""Procedural understory nursery. Loaded by forest.py in Blender."""
random.seed(73024)
for ob in list(scene.objects):
    if ob!=view:bpy.data.objects.remove(ob,do_unlink=True)
for m in list(bpy.data.meshes):
    if not m.users:bpy.data.meshes.remove(m)
scene.name='Gannet Basin / banks and ditches'
scene.render.filepath=str(ROOT/'Game/Assets/Resources/Surfaces/Thicket.png')
species=['Tufted hairgrass','Brown sedge','Bent grass','Dried grass',
         'Willow shoots','Fireweed','Reedmace','Cotton grass',
         'Lady fern','Bracken','Bilberry','Rust brush',
         'Dwarf birch','Cottonwood scrub','Goat willow','Riparian alder']
def paper(o,origin,axis,girth,pigment,roundness=.73,n=5):
    # A folded blade with two differently lit surfaces and a tapering petiole.
    normal=axis.cross(zaxis).normalized()
    span=(normal+V((0,0,R(-.7,.7)))).normalized()*girth
    light=R(.79,1.21)
    bend=V((R(-.18,.19),R(-.04,.55),R(.031,.55)))*axis.length
    a=origin
    for i in range(n):
        t=i/n
        u=(i+1)/n
        b=origin+axis*u+bend*sin(pi*u)
        for side in [-1,1]:
            w=span*side
            p=a+w*(max(.02,sin(pi*t))**roundness)*(1-.25*t)
            q=b+w*(max(.02,sin(pi*u))**roundness)*(1-.25*u)
            o.emit([a,p,q,b],pigment*(light+side*.068)*(.742+.4*u))
        a=b

def dot(o,mid,r,c):
    v=V((.591,1,.271))*r;w=V((.96,-.49,-.652))*r
    o.emit([mid-v,mid+w,mid+v,mid-w],c)
    o.emit([mid-w*.25,mid+v*.63,mid+v*.63-w*.236],c*1.54)

def swale(o,k):
    mid=rgb(['728249','967530','7f803e','a88756','5d733b','6c7736','6d8544','7d753f'][k])
    stems=[3,4,5,4,4,6,6,5][k]
    dry=rgb('ae844b')
    for tuft in range(stems):
        pos=V((R(-.332,.309),R(.016,.063),R(-.14,.13)))
        spread=R(.14,.267)
        H=R(.477,.84) if k<4 else R(.271,.648)
        for i in range(I(24,51)):
            a=pos+V((R(-.068,.072),0,R(-.061,.061)))
            v=R(-1,1)
            c=mid.lerp(dry,R(.025,.36))*R(.66,1.29)
            length=R(.48,1.2)*H*(1-.466*v*v)
            width=R(.0026,.00934)
            end=a+V((v*spread,min(length,.922),R(-.066,.069)))
            end.x=max(-.469,min(.469,end.x))
            droop=R(.13,.41)*abs(v)*H
            drift=R(-.092,.05)
            b=a;old=width
            for j in range(6):
                t=(j+1)/6
                p=a.lerp(end,t)+V((drift*t*(1-t),-droop*t*t,R(-.011,.012)*t))
                w=width*((1-t)**.511)*R(.749,1.103)
                o.emit([b-V((old,0,0)),b+V((old,0,0)),p+V((w,0,0)),p-V((w,0,0))],c*(.45+t*.739))
                old=w;b=p
    for j in range([17,31,6,9,12,10,9,15][k]):
        x=R(-.313,.318);z=R(-.26,.26)
        h=R(.557,.932)*min(1,1.3-abs(x)*1.31)
        p=V((x,.013,z));q=V((x+R(-.121,.113),h,z+R(-.047,.059)))
        if abs(q.x)>.41:continue
        off=V((R(-.093,.069),R(.021,.052),R(-.114,.088)))
        def curve(t):return p.lerp(q,t)+sin(t*pi)*off
        c=mid*R(.803,1.32)
        for n in range(10):
            t=n/10
            a=curve(t);b=curve(t+.1)
            w=.0017 if k<4 else .005 if k!=7 else .0025
            o.wood(a,b,w,w*.822,c*(.72+t*.53))
            if k in (4,5,6) and n<8:
                for s in (1,-1):
                    v=V((s*R(.033,.134),R(.062,.184),R(-.07,.082)))*(1.032-t*.831)
                    if abs(a.x+v.x)>.466:continue
                    paper(o,a,v,v.length*R(.044,.187),c*(.69+t*.642),1.1 if k==6 else .748,4)
        if k==6:o.wood(curve(.78),q,.015,.011,rgb('674323'))
        elif k==7:
            for n in range(52):dot(o,q+V((R(-.023,.023),R(-.027,.027),R(-.036,.031))),R(.004,.01),rgb('dbcdb0')*R(.8,1.13))
        elif k==5:
            for n in range(83):
                t=n/83;v=R(.007,.033)*(1-t*.621)
                center=curve(.681+t*.34)+V((v*cos(2.39*n),0,v*sin(2.39*n)))
                pigment=rgb('c6658c').lerp(rgb('e09cc8'),R(.18,.87))
                for j in range(4):
                    angle=j*pi*.5+n*2.39
                    petal=center+V((sin(angle),cos(angle),.1))*.008
                    dot(o,petal,R(.004,.009),pigment*R(.77,1.08))
        elif k<3:
            for n in range(62):
                t=n/62;a=curve(.768+.232*t)
                angle=n*2.399
                end=a+V((.028*sin(angle),.041*R(.67,1.18),.018*cos(angle)))*(1-t*.4)
                o.blade(a,end,V((.0032,0,.0034)),rgb('b2a16a')*R(.57,1.3))

def fronds(o,k):
    for i in range(19):
        s=R(-.399,.399)
        p=V((R(-.137,.137),.018,R(-.11,.117)))
        h=R(.49,.946)*(1-abs(s)*.71)
        tip=V((s,h,p.z+R(-.19,.21)))
        knee=V((.51*s,.29+R(.62,.83)*h,tip.z))
        def spine(t):return p*((1-t)**2)+knee*2*t*(1-t)+tip*t*t
        c=rgb('5a783f' if k==8 else '82753a').lerp(rgb('a29745'),R(.07,.48))*R(.612,1.281)
        for j in range(24):
            t=j/24
            a=spine(t);b=spine(t+.04167)
            o.wood(a,b,.004*(1-t*.693),.0038*(1-t*.693),c*.82)
            if j<5:continue
            for u in (-1,1):
                tangent=(b-a).normalized()
                d=V((tangent.y,-tangent.x,R(-.361,.332))).normalized()
                axis=(u*d+tangent*.511)*(.104*(1-t**2)*R(.681,1.167))
                if abs(a.x+axis.x)>.461:continue
                paper(o,a,axis,min(.014,.258*axis.length),c*(t*.698+.584),.67,3)

def shrub(o,k):
    c0,c1=[('536037','899348'),('894521','cf8238'),('636431','929f47'),
           ('526435','a8a349'),('505c38','8d964e'),('39492e','83904c')][k-10]
    wood=rgb('62432d')
    pear=k in (10,12,13,15)
    for j in range(23):
        x=R(-.32,.32)
        h=R(.493,.913)*(1-.43*abs(2*x)**2)
        if k==14:h*=1.1
        base=V((x*.32,.019,R(-.171,.161)))
        end=V((x,min(.901,h),R(-.14,.15)))
        curv=V((R(-.29,.273),R(-.13,.141),R(-.113,.12)))
        def axis(t):return base.lerp(end,t)+curv*sin(t*pi)*t
        tint=rgb(c0).lerp(rgb(c1),R(.054,.87))*R(.66,1.26)
        for f in range(11):
            t=f*.091
            a=axis(t);b=axis(t+.091)
            o.wood(a,b,.008-.005*t,.007-.005*t,wood*(.645+t*.41))
            if f<(2 if k<12 else 3):continue
            az=f*2.399
            n=V((cos(az),R(.471,1.47),sin(az)))*R(.061,.162)*(1.166-t*.52)
            if abs(a.x+n.x)>.41 or a.y+n.y>.88:continue
            twig=a+n
            o.wood(a,twig,.0038,.0017,heart)
            for m in range(10):
                at=a.lerp(twig,m*.107)
                az+=2.399
                length=R(.027,.063) if pear else R(.048,.109)
                d=V((cos(az),R(-.61,1.14),sin(az))).normalized()*length
                if abs(at.x+d.x)>.454 or at.y+d.y>.942:continue
                paper(o,at,d,length*R(.279,.477) if pear else length*R(.091,.181),
                      tint*(.616+.542*t)*R(.71,1.31),.66,3)
            if k==10 and I(0,9)<3:
                dot(o,twig,.012,rgb('403758'))
                dot(o,twig+V((.014,0,.008)),.011,rgb('2e2d4c'))

for i,name in enumerate(species):
    unit=Stock()
    if i<8:swale(unit,i)
    elif i<10:fronds(unit,i)
    else:shrub(unit,i)
    grow(unit.finish(name),(i%4+.5,3-i//4,0),1)
bpy.ops.wm.save_as_mainfile(filepath=str(ROOT/'Art/Blender/Thicket.blend'),compress=True)
bpy.ops.render.render(write_still=True)
