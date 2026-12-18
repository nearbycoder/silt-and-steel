"""Glacial till, broken bedrock, rounded river cobbles and deformed gravel."""
from mathutils import noise as geology
# noise_vector draws its three spatial offsets from Blender's generator.
# A Python random seed alone leaves each rebuild with new stone silhouettes.
geology.seed_set(939)
PALETTE.update(till='856d54',pay='5d5448',sandstone='998169',
               vein='9c9484',shale='565751',pebble='786754',pebble2='736e68')
stones=['rock','gravel','slate','granite','darkrock','sand','quartz','vein','shale','pebble','pebble2']
def outcrop(x,y,z):
    return geology.noise_vector(V((x,y,z)),noise_basis='PERLIN_ORIGINAL').x
def cobble(o,p,dimensions,shade,n=8,belts=5,smooth=.19):
    # Wind rings around a chipped ellipsoid. Several clipping planes intersect
    # the kernel before smaller surface noise is added. Neighbouring rocks never
    # share an identical shape even when the same vertex budget is requested.
    offset=V((R(1,99),R(1,99),R(1,99)))
    matrix=Euler((R(-.45,.45),R(-.33,.33),R(-pi,pi))).to_matrix()
    squash=R(.61,.96)
    planes=[(V((R(-1,1),R(-1,1),R(-1,1))).normalized(),R(.61,.96)) for _ in range(5)]
    rings=[]
    for j in range(belts):
        a=(j+.19)/(belts-.62)*pi-pi*.5
        circle=[]
        for i in range(n):
            t=(i+j*.33+R(-.09,.09))*2*pi/n
            u=cos(t)*cos(a);v=sin(t)*cos(a);w=sin(a)
            q=V(tuple(math.copysign(abs(b)**squash,b) for b in (u,v,w)))
            for normal,d in planes:q-=normal*max(0,q.dot(normal)-d)*.915
            wav=geology.noise_vector(q*1.75+offset,noise_basis='PERLIN_ORIGINAL').x
            q*=1+wav*smooth
            circle.append(V(p)+matrix@V(tuple(.5*dim*b for dim,b in zip(dimensions,q))))
        rings.append(circle)
    o.loops(rings,shade)

def gravelbank(o):
    # A single continuous indexed bed. Pebbles on the surface share the same
    # material space, and the same removal function, when the bench recedes.
    def profile(u,t):
        flair=max(0,1-u*u)**.753
        wav=.108*cos(9*u)+.064*sin(20*u+t*4.2)+.043*sin(3.3*u+1.44)
        x=4.94*u
        y=-1.13+t*5.57+.367*cos(u*6)+.1*sin(7*t)
        h=1.96*max(0,sin(pi*t))**1.19*(.653+.623*t)
        z=(h+wav-.06)*flair-(1-flair)*.176
        z+=.236*outcrop(x*.85,y*.85,13.3)+.122*outcrop(x*2.3,y*2.3,11.1)+.055*outcrop(x*8,y*8,22.92)
        return (x,y,z)
    n=77;b=48
    rows=[]
    for j in range(b+1):
        row=[]
        for i in range(n+1):
            x=(i+R(-.176,.176))/n*2-1 if i not in (0,n) else i/n*2-1
            y=(j+R(-.147,.147))/b if j not in (0,b) else j/b
            row.append(profile(x,y))
        rows.append(row)
    for j in range(b):
        for i in range(n):
            a,b0,c,d=rows[j][i],rows[j][i+1],rows[j+1][i+1],rows[j+1][i]
            o.poly([a,b0,c,d],'till')
    for j in range(795):
        u=R(-.94,.94);v=R(.032,.98)
        x,y,z=profile(u,v)
        length=R(.072,.393) if j<143 else R(.027,.142)
        if j<19:length=R(.31,.592)
        dims=(length*R(.92,1.42),length*R(.766,1.21),length*R(.413,.879))
        cobble(o,(x,y,z-.025),dims,random.choice(stones),7 if j<190 else 5,5 if j<190 else 3,.213)
def ballast(o):
    # A compacted conical pile with a wide apron. Interspersed oversize gives the
    # conveyor a visible destination as material moves through the recovery plant.
    def point(a,f):
        d=2.692*f
        x=cos(a)*d;y=sin(a)*d*.885
        return (x,y,1.47-f*1.55+outcrop(x*2,y*2,35.8)*.146)
    rings=[]
    for j in range(18):
        rings.append([point(i*pi/24,1.04-j*.06) for i in range(48)])
    o.loops(rings,'pay')
    for j in range(258):
        x,y,z=point(R(-pi,pi),math.sqrt(R(.005,1.09)))
        k=R(.093,.412)
        cobble(o,(x,y,z),(k*1.22,k*.95,k*.743),random.choice(stones),6,3)
random.seed(17213)
for j,c in enumerate(['rock','gravel','slate','granite','darkrock','sand','quartz','gold']):
    o=Part('Stone'+str(j))
    cobble(o,(0,0,0),(R(.967,1.243),R(.89,1.17),R(.762,1.01)),c,9,6,.175)
ballast(Part('Tailings'))
gravelbank(Part('CutBank'))
