"""Gannet Basin crew sculpts, applied in millimetres about the eye line.

See Anatomy/README.md for the two neutral surfaces. Everything here is local to
the head joint. Changing a hairline or jaw does not move the operator's hands.
"""
import json
from mathutils.bvhtree import BVHTree
from math import exp, sqrt, atan2
SKULL=json.loads((Path(__file__).parent/'Anatomy'/'collar.json').read_text())
PALETTE.update(complexion='ffffff',duckcloth='ffffff',linen='bebbad',
               limbal='25211b',pupil='161518',lashes='382826',gleam='edebde',goggle='34423f',
               cinch='343530',smoked='1d2b31',amberglass='54432f',graythread='a49886',
               carbon='272c2d',amberstrap='af8035',hatseal='858276',fibre='8b785b',
               earplug='ca973f',brim='42413c',clasp='737268',radioset='282c2a')
# neutral blend, breadth, face length, jaw, nose width, bridge, cheek,
# expression, brow, age lines, beard coverage, hair length, iris.
IDENTITY=[
    (.19,1.021,1.017,   5, 1, 2, 1,  .4,-2,.62,.54,0,'524b39'),
    (.98, .962, .967,  -2,-1,-3, 2, 3.7, 1,.12,  0,2,'493626'),
    (.09,1.064, .977,   4, 5,-4, 4, 2.4,-1,.38,.83,0,'403123'),
    (.94, .977,1.028,  -1,-3,.7,-1, 1.8, 3,.27,  0,1,'526261'),
    (.13,1.058,1.033,   7, 2, 4,-1,-.8,-1,.96,.72,0,'4d5d50'),
    (.91, .96,1.041,   -3, 1,-4, 1, .65, 3,.44,  0,3,'413025'),
    (.27,1.011, .953,   1, 3,-3, 1, 3.9, 0,.11,.29,0,'453627'),
    (.82,1.029, .974,   2, 1,-6, 3, 2.7, 2,.23,  0,2,'434f39'),
    (.97,1.034, .971,  -2, 2,-6, 4, .63, 1,.28,  0,1,'332e2a'),
    (.25,1.048,1.041,   4, 5,-5, 2, 2.9,-1,.41,.54,0,'382a20'),
    (.09,.974,1.039,    3, 1, 6, 1, 1.9,-2,.93,.82,0,'4a564e'),
    (.89, .956,1.029,  -2,-2, 0,-1,  .8, 2,.49,  0,3,'436364'),
    (.83,1.047, .973,   1, 4,-4, 3, 3.2, 1,.39,  0,1,'422c21')
]

def satin(hexcode):
    h=PALETTE.get(hexcode,hexcode)
    return V([int(h[i:i+2],16)/255 for i in (0,2,4)])

def pigment(o,index,paint):
    o.pigment[index]=tuple(max(.001,min(1,t))**2.2 for t in paint)+(1,)

def ramp(a,b,n):
    p=min(1,max(0,(n-a)/(b-a)))
    return p*p*(3-2*p)

def falloff(p,r):
    return exp(-(p/r)**2)

def face(h,n,skin,hair,hat):
    fem,width,length,jaw,nostril,bridge,bone,smile,brow,age,beard,locks,iris=IDENTITY[n]
    def land(x,y,z):
        u=abs(x)
        # The orbital rims stay sealed against the eyeballs. The mouth and
        # jaw respond separately so the lips meet even in the smiling poses.
        cut=ramp(-61,3,y)
        corner=falloff(u-26,12)*falloff(z+68,15)*cut
        mandible=falloff(z+85,34)*falloff(u-52,28)*ramp(-111,-48,y)
        nose=falloff(z+33,17)*falloff(u,17)*ramp(13,26,y)
        cheek=falloff(z+25,18)*falloff(u-48,22)*cut
        browRidge=falloff(z-18,9)*falloff(u-33,24)*cut
        beardTip=falloff(z+112,13)*falloff(x,38)*cut
        side=1 if x>0 else -1
        chin=age*falloff(z+90,24)*falloff(x,26)*cut
        fore=width*x+side*(jaw*mandible+bone*cheek+nostril*nose*min(1,u/10)+.16*smile*corner)
        reach=y+.61*jaw*chin+.56*bone*cheek+bridge*nose-.35*smile*corner
        height=length*z+smile*corner+brow*browRidge+side*.98*corner*cos(n+.2)-age*mandible*.91
        height+=.44*sin(n*8.17)*browRidge*side
        # A restrained squint and asymmetry in the lid folds.
        socket=falloff(z,10)*falloff(u-33,15)*ramp(1,6,y)
        height-=((z-.7)*(.112+.107*age+.036*smile))*socket
        # Fold beside the nostril and the corner of the lip.
        crease=falloff(u-18+.38*(z+42),3.1)*falloff(z+57,22)*cut
        reach-=crease*(.63+1.47*age)
        reach+=.85*falloff(u-32,13)*falloff(z+17,7)*cut
        reach-=1.02*falloff(u-26,6)*falloff(z+67,5)*cut
        if n in (2,10):height-=beardTip*(6.5 if n==2 else 11)
        if n in (4,10):reach+=beardTip*3.2
        return V((fore*.001,.075+reach*.001,.113+height*.001))

    pigmentSkin=satin(skin)
    fibre=satin(hair)

    rng=random.Random(24007+n)
    inset=len(h.verts)
    pts=[];paint=[]
    for a,b in zip(SKULL['a'],SKULL['b']):
        x,y,z=(j+(k-j)*fem for j,k in zip(a,b))
        p=land(x,y,z);pts.append(p)
        u=abs(x)
        # Windburn on cheek, nose and ears, gentle shadow around the eyes,
        # sun flecks and desaturated stubble worked directly into the surface.
        front=ramp(-44,4,y)
        cheek=falloff(u-41,20)*falloff(z+29,18)*front
        canthus=falloff(u-31,17)*falloff(z,10)*front
        lid=falloff(u-33,21)*falloff(z+11,4.4)*front
        sun=falloff(z+33,12)*ramp(18,41,y)
        ear=ramp(65,80,u)*falloff(z+9,29)
        t=pigmentSkin.copy()
        t.x+=.046*cheek+.036*sun+.045*ear
        t.y-=.026*cheek+.047*sun+.058*ear
        t.z-=.023*sun+.022*ear
        t*=1-.178*canthus-.213*lid*age
        t*=1-(.066+.15*age)*falloff(u-18+.38*(z+42),2.7)*falloff(z+57,22)*front
        t*=1-.16*falloff(u-28,12)*falloff(z+68,4.4)*front
        t*=1-.1*falloff(u-27,15)*falloff(z-9,3)*front
        t*=1-.138*falloff(u-1,8)*falloff(z+56,9)*front
        t*=1-.116*falloff(u,19)*falloff(z+86,3)*front
        t*=1+(.019+.047*age+.021*cheek)*rng.uniform(-.45,.36)
        if n in (3,7,11) and cheek>.21 and rng.random()<.119:t*=.949
        lipcenter=-71.7+4.65*fem+.0031*x*x
        lip=ramp(29,20,u)*ramp(15,26,y)*ramp(11,5,abs(z-lipcenter))
        lip*=.67+.23*ramp(-74,-65,z)
        t=t.lerp(t*V((.929,.642,.704))+V((.031,.002,.026)),lip)
        opening=falloff(z-lipcenter,1.65)*ramp(30,22,u)*ramp(5,18,y)
        t*=1-.23*opening
        t*=1-.24*ramp(22,10,u)*falloff(z+44,3.5)*ramp(8,24,y)
        temple=ramp(20,-25,y)*ramp(55,74,u)*ramp(-36,-8,z)
        patch=ramp(-17,-41,z)*ramp(-87,-49,y)*ramp(34,61,u)*ramp(24,-13,y)
        chin=ramp(-69,-85,z)*ramp(-69,-10,y)*ramp(-133,-102,z)
        cheekBeard=ramp(-84,-27,y)*ramp(-14-.73*(74-u),-28-.69*(74-u),z)*ramp(22,37,u)
        moustache=ramp(33,19,u)*ramp(12,22,y)*ramp(-45,-55,z)*ramp(-67,-59,z)
        shade=max(patch,chin,cheekBeard,moustache)*(1-lip)
        if n==4:shade=max(cheekBeard*.52,.77*chin,.85*patch,.92*moustache)
        t=t.lerp(fibre*(.811+rng.random()*.29),min(.97,max(beard*1.17*shade,.81*temple)))
        paint.append(t)
    h.verts.extend(pts)
    h.faces.extend(tuple(inset+k for k in face) for face in SKULL['quads'])
    h.colors.extend(['complexion']*len(SKULL['quads']))
    for k,t in enumerate(paint):pigment(h,inset+k,t)
    tree=BVHTree.FromPolygons(pts,SKULL['quads'])
    def surface(x,z,pad=0):
        p=land(x,66,z)
        result=tree.ray_cast(p,V((0,-1,0)),.231)[0]
        if result is None:return land(x,-13,z)
        result.y+=pad*.001
        return result

    for s in sides():
        eye=land(s*32.9,0,0)
        capsule(h,eye,(.01202*width,.01199,.01225*length),'a29b91',16,steps=10)
        # Keep the iris behind the palpebral margin and wrap it to the cornea.
        iris_center=eye+V((sin(n*2.17)*.00063,.00035,-.00109+.00128*fem))
        rings=[]
        for r in (.00668,.00601,.0043,.00307,.00258,.00027):
            rings.append([iris_center+V((r*cos(i*pi/8),sqrt(.01231**2-r*r),-r*sin(i*pi/8))) for i in range(16)])
        h.loops(rings,['limbal',iris,iris,'limbal','pupil'],False)
        h.poly(rings[-1],'pupil',eye)
        capsule(h,iris_center+V((-.00166,.0126,.0011)),(.00071,.00031,.00064),'gleam',7,steps=4)
        margin=[pts[i+1713*(s<0)]+V((0,.00061,-.00013)) for i in [277,295,859,296,297,298,800]]
        strand(h,margin,[.00021,.00058,.00077,.00089,.00081,.00062,.00015],hair,5)
        lid=[pts[i+1713*(s<0)]+V((0,.00064,-.00047)) for i in [267,864,268,269,866,270]]
        strand(h,lid,[.00012,.00029,.00026,.00029,.00033,.00009],'785044' if fem>.5 else '54392d')
        # A tapered brow broken into locks. The base follows the sculpted ridge.
        strands=[]
        for j in range(16):
            q=j/15
            x=13+44*q
            z=12.7+sin(q*pi*.94)*6.4-q*2.65+brow*.88+fem*1.1
            r=(.29+.71*sin(pi*(q**.71)))**.53*(3.64-.83*fem)*(1-.57*q)
            strands.append((x,z,r))
        for j in range(15):
            arch=[surface(s*x,z+d*r,1.02) for x,z,r in strands[j:j+2] for d in [-1,1]]
            h.poly([arch[0],arch[1],arch[3],arch[2]],hair,eye)
        for x,z,r in strands[:14]:
            a=surface(s*x,z-r*.78,1.47);b=surface(s*(x+4),z+r*.65,1.48)
            h.rod(a,b,.00056,hair if rng.random()>.31 else 'lashes',4)
    # Shells keep loose hair clear of the collar and the moving boom.
    hair_and_stubble(h,n,locks,beard,hair,surface,rng,tree)
    hardhat(h,n,hat)

def strand(h,path,radii,c,sides=5):
    pts=[V(p) for p in path]
    axis=unit(pts[-1]-pts[0])
    ref=axis.orthogonal().normalized()
    rings=[]
    for j,pt in enumerate(pts):
        axis=unit(pts[min(j+1,len(pts)-1)]-pts[max(0,j-1)])
        ref=unit(ref-axis*ref.dot(axis))
        v=axis.cross(ref).normalized()
        rings.append([pt+radii[j]*(cos(i*2*pi/sides)*ref+sin(i*2*pi/sides)*v) for i in range(sides)])
    h.loops(rings,c,False)

def hair_and_stubble(h,n,locks,beard,hair,surface,rng,tree):
    hue=satin(hair)
    def thread(f):
        return ''.join('%02x'%max(9,min(239,round((x*f+.034*f-.034)*255))) for x in hue)
    tints=[thread(.74),thread(.94),hair,hair,thread(1.148),thread(1.325)]
    if n in (4,10):tints+=['a6a095','787671']
    def tint():return rng.choice(tints)
    # The temple fades under the ratchet strap. Cast into the occiput,
    # leaving clearance around the ear instead of drawing a sphere of hair.
    def scalp(s,q,z,thickness=0):
        a=-.45+q*(.45+pi*.5)
        d=V((s*cos(a),-sin(a),0))
        v=V((0,-.015,z))
        p=tree.ray_cast(v+d*.21,-d,.208)[0]
        if p is None:p=v+d*.054
        return p+d*thickness
    for s in sides():
        rows=[]
        for i in range(23):
            q=i/22
            low=.105+.022*falloff(q-.23,.099)-.071*ramp(.25,.51,q)+.007*sin(19*q+n)
            if locks:low-=.025*ramp(.32,.7,q)
            if q<.1:low-=.048*q*10
            z0=.186-.018*q
            row=[scalp(s,q,low+(z0-low)*j/6,(.006 if locks else .0027)*sin(j*.443+.03)) for j in range(7)]
            rows.append(row)
        for i in range(22):
            for j in range(6):
                h.poly([rows[i][j],rows[i][j+1],rows[i+1][j+1],rows[i+1][j]],tint(),(0,-.012,.12))
        # Tapered flyaways, sideburns and curls clear of the eyes.
        for j in range(19):
            q=(j+.3)/20
            z=.158+rng.uniform(-.006,.009)
            cut=.049+(.011 if locks else 0)+rng.uniform(-.006,.008)+ramp(.31,.59,q)*(.119 if locks else .067)
            if q<.11:cut+=.021 if not locks else .042
            if .125<q<.31:cut-=.029
            pts=[]
            for f in (0,.33,.59,.84,1):
                off=ramp(.35,.94,q)*(.033 if locks else .003)*f*f
                p=scalp(s,q+.032*sin(f*pi*1.27),z-cut*f,.002+.005*sin(f*pi)+off)
                if p.z<.046:p.y-=.012
                pts.append(p)
            r=.0072 if locks else .0034
            strand(h,pts,[r*.41,r,r*.921,r*.487,.00021],tint())
    if locks:
        if locks==1:
            # A low gathering at the nape.
            capsule(h,(0,-.11,.074),(.061,.048,.06),hair,14,steps=9)
            for k in range(16):
                t=k*pi/8
                strand(h,[(.042*cos(t),-.123,.128+.016*sin(t)),(.048*cos(t),-.143,.073+.039*sin(t)),
                    (.029*cos(t),-.132,.044+.017*sin(t)),(0,-.107,.043)],[.001,.0063,.004,.0011],tint())
            h.cyl((0,-.12,.044),.027,.017,'cinch',Z,14)
        else:
            capsule(h,(0,-.11,.066),(.054,.042,.044),hair,13,steps=7)
            h.cyl((0,-.126,.055),.029,.017,'cinch',Z,12)
            # Interleaved plaits fall to the collar.
            for i in range(3):
                for j in range(3):
                    path=[];r=[]
                    for k in range(19):
                        f=k/18;t=f*pi*5.6+2*pi*i/3+.19*j
                        x=.009*sin(f*5.72)+(.019-.007*f)*sin(t)
                        path.append((x,-.129-.051*f+.015*cos(t),.058-.231*f))
                        r.append(.0113*(1-.55*f)*(1 if j==1 else .86))
                    strand(h,path,r,tint(),6)
            h.cyl((-.007,-.179,-.158),.017,.016,'cinch',Z,12)
            for s in sides():
                for j in range(7):
                    path=[]
                    for k in range(7):
                        f=k/6
                        path.append((s*(.064+.015*sin(f*5.6+.21*j)),.027-.007*j-.044*f*f+.014*sin(8*f),.146-.155*f-.009*sin(j)*f))
                    strand(h,path,[.0035,.004,.005,.004,.0028,.0017,.00019],tint())
    if beard<.57:return
    # Each lock is attached to a different point of the actual chin, cheeks
    # and philtrum. The upper lip stays visible under the centre part.
    for s in sides():
        for i in range(17):
            q=(i+.12)/17
            x=s*(.6+23.8*q)
            top=surface(x,-50-.8*q,1.87)
            mid=surface(x+s*3,-55-3*q,3.1)
            bottom=surface(x+s*(4.1+q*3),-61.9-6*q**3,2.73)
            if n==4:bottom+=V((s*.004,.004,-.007*q))
            if n==10: bottom.z-=.003
            r=.0022 if n in (2,4,10) else .00148
            strand(h,[top,mid,bottom],[.00031,r,r*.42],tint(),5)
        if n==4:continue
        for i in range(33):
            q=(i+.5)/33
            x=s*q*61.8
            z=-85+43*ramp(.29,1,q)-4*(1-ramp(.06,.29,q))+rng.uniform(-4,2)
            base=surface(x,z,.54)
            chin=surface(x,-107+46*q*q,1.21)
            if base.y<-.004 or chin.y<-.008:continue
            t=1 if n in (2,10) else .39
            drop=(.016 if n==2 else .024 if n==10 else .006)*(1-q*.45)
            p=base.lerp(chin,.54)+V((s*.002,.0031,0))
            tip=chin+V((-x*.00024,-.008,-drop*rng.uniform(.81,1.12)))
            r=.0038*t
            strand(h,[base,p,chin,tip],[.0007,r,r*1.149,.00064],tint(),5)
            if n in (2,10):
                strand(h,[p,chin+V((0,.004,0)),tip+V((.003,.003,.005))],[.0003,.0011,.0001],tint(),4)

def hardhat(h,n,hat):
    # Three hat profiles. Survey crews wear a lifted narrow peak, plant
    # operators have clip-on ear cups and drivers a deeper all-round brim.
    full=n in (2,6,9,10)
    vent=n in (1,3,7,11,12)
    radio=n in (2,4,5,8,9,10)
    lamp=n in (0,5,8,12)
    shell='hunter' if n==7 else 'ink' if n==4 else hat
    first=len(h.verts)

    lift=.008 if vent else .002
    # Suspension ring, drainage gutter, textured shell and upstand.
    sections=[(.137,.088,.106),(.141,.096,.114),(.145,.099,.119),(.148,.1,.118),
              (.153,.096,.115),(.158,.095,.114),(.178,.094,.112),
              (.197,.091,.108),(.217,.081,.097),(.232,.065,.08),
              (.243,.046,.057),(.248,.022,.031),(.249,.004,.006)]
    def cross(t,z,rx,ry,add=0):
        x=cos(t);y=sin(t)
        return V((x*(rx+add),-.012+y*(ry+add)-.009*ramp(.167,.25,z),
                  z+(.0055*y+.0037*y*y+lift*max(y,0))*ramp(.237,.135,z)))
    rings=[[cross(i*pi/18,*a) for i in range(36)] for a in sections]
    h.loops(rings,['cinch','hatseal']+[shell]*10)
    # The peak emerges from the rain gutter and curves down at the sides.
    def edge(t,rise):
        u=sin(t);f=max(0,u)
        depth=(.024+.014*f) if full else (.006+.04*f**3)
        v=cross(t,.144,.098,.117,depth)
        v.z+=rise+(.007 if vent else .006)*u-(.006 if full else .008)
        v.z-=.006*(cos(t)**2)
        return v
    brim=[[cross(i*pi/22,.143,.095,.111) for i in range(44)]]
    for rise in (-.0033,-.0013,.00072):brim.append([edge(i*pi/22,rise) for i in range(44)])
    brim.append([cross(i*pi/22,.147,.098,.114) for i in range(44)])
    h.loops(brim,['brim',shell,hat,shell],False)
    # Moulded longitudinal ribs and recessed side sockets.
    for lane in ((-.034,.034) if full else (0,) if vent else (-.043,0,.043)):
        path=[]
        for j in range(12):
            t=-1.14+j*2.28/11
            path.append((lane*(1-.13*cos(t)),-.018+.115*sin(t)*sqrt(1-(lane/.114)**2),
                         .151+.0965*cos(t)*sqrt(1-(lane/.107)**2)))
        strand(h,path,[.003,.005]+[.0068 if vent else .0054]*8+[.005,.003],shell,8)
    for s in sides():
        h.box((s*.096,-.007,.158),(.007,.05,.025),'cinch',.003)
        h.box((s*.1,-.008,.163),(.006,.032,.014),'brim',.002)
        h.box((s*.096,.035,.169),(.006,.031,.016),'tape',.002,(0,0,s*21))
        if vent:
            for j in range(4):
                h.box((s*(.089-j*j*.00063),-.02-.012*j,.197),(.004,.005,.019),'slate',.001,(21,-s*19,-s*j*6))
        else:
            h.box((s*.094,-.044,.17),(.005,.034,.017),'tape',.002,(0,-s*6,s*-14))
    # Ratchet wheel and replaceable webbing.
    fabric(h,[(0,-.03,.111,.082,.093),(0,-.027,.123,.084,.096),(0,-.023,.138,.085,.099)],
        ['cinch','hatseal'],22,.98,.008)
    h.cyl((0,-.129,.116),.017,.014,'cinch',Y,16,.002)
    h.cyl((0,-.138,.116),.012,.004,'rubber',Y,14)
    # Crew number and district insignia. The outside face uses -X as print right.
    if lamp:
        fabric(h,[(0,-.014,.166,.096,.116),(0,-.014,.183,.095,.115)],'cinch',32,.988,.0)
        h.box((0,.102,.185),(.067,.031,.046),'soot',.006,(12,0,0))
        h.box((0,.119,.183),(.063,.008,.034),'gunmetal',.003,(12,0,0))
        for k in (-1,0,1):
            radius=.012 if k==0 else .006
            h.cyl((k*.019,.125,.184),radius,.009,'nickel',Y,14,.0011)
            h.cyl((k*.019,.13,.184),radius*.75,.004,'lamp',Y,14)
        h.box((.018,.102,.21),(.012,.013,.006),hat,.001)
    else:
        h.box((0,.101,.182),(.068,.004,.027),'cinch',.001,(12,0,0))
        stencil(h,(0,.10375,.182),(-1,0,0),(0,-.21,1),'GB %02d'%n,.0123,'linen',.827)
        h.box((0,.10375,.172),(.061,.002,.0026),'amberstrap')
    for i in range(first,len(h.verts)):
        p=h.verts[i]
        p.z+=.007 if vent else .002
        p.z+=.003*p.y/.126
    if radio:
        for s in sides():
            h.box((s*.102,-.005,.152),(.018,.027,.035),'rubber',.005,(0,0,s*3))
            h.cyl((s*.113,-.006,.153),.008,.005,'chrome',X,10)
            for d in (-1,1):
                link=[(s*.104,-.006+d*.007,.148),(s*.112,-.004+d*.017,.136),
                      (s*.12,-.003+d*.025,.108),(s*.119,-.003+d*.023,.093)]
                plated_tube(h,link,.0023,'nickel',6)
            capsule(h,(s*.089,-.003,.093),(.016,.034,.047),'rubber',14,(-8,0,0),8)
            cup=hat if n not in (4,8,9) else 'cinch'
            fabric(h,[(s*.104,.003,.052,.009,.012),(s*.105,.002,.057,.015,.024),
                 (s*.106,-.003,.073,.019,.033),(s*.106,-.004,.104,.02,.032),
                 (s*.104,-.006,.124,.016,.022),(s*.103,-.007,.13,.009,.012)],cup,14,.89,.014)
            h.cyl((s*.124,-.003,.093),.013,.003,'rubber',X,12)
            h.box((s*.127,-.003,.093),(.003,.011,.004),'tape')
        if n in (4,5,10):
            plated_tube(h,[(-.106,.01,.076),(-.099,.062,.042),(-.071,.092,.029),(-.027,.116,.024)],.0031,'cinch',6)
            capsule(h,(-.027,.115,.025),(.015,.008,.009),'rubber',10,steps=6)
    if n in (0,4,6,9):
        safety_lens(h,n,.113,False)
    elif n in (3,7,11):
        safety_lens(h,n,.19,True)

def safety_lens(h,n,z,parked):
    # Curved wraparound frames and separate lenses, worn or parked over the peak.
    pane='smoked' if n in (0,6,11) else 'bronze' if n in (4,7) else 'lens'
    for s in sides():
        def uv(x,a,b=0):
            x=x*.001
            return V((s*x,.116+.007*parked-.081*(x/.102)**2+.001*b,
                     z+a*.001+(.002+.005*parked)*(x/.086)))
        profile=[(9,10),(14,15),(33,16),(55,14),(70,11),(76,7),(73,-1),(66,-11),(52,-15),(34,-17),(22,-15),(14,-8)]
        # A full frame on black safety spectacles, a lighter brow bar on the
        # amber pair. The nose bridge stands forward of the tip of the nose.
        center=uv(41,0,1)
        rim=[uv(x,a) for x,a in profile]
        for i in range(len(rim)):
            h.poly([rim[i],rim[(i+1)%len(rim)],center],pane,(0,.013,z))
        plated_tube(h,rim+[rim[0]],.00172 if parked else .00128,'carbon',6)
        plated_tube(h,[uv(x,a,1) for x,a in [(7,12),(23,16),(55,15),(76,9)]],.00287,'ink',6)
        tail=[uv(74,8),(s*(.1 if parked else .083),.017,z+.004),
              (s*(.094 if parked else .08),-.026,z-.008)]
        plated_tube(h,tail,.0035,'carbon',7)
        h.box((s*.079,.06,z+.009),(.005,.013,.005),'tape',.001,(0,0,-s*18))
    plated_tube(h,[(-.014,.116,.01+z),(0,.119,.012+z),(.014,.116,.01+z)],.0031,'carbon',6)
