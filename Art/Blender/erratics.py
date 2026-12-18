"""Jointed blocks left behind by the ice and exposed by the river.
Loaded by pack.py. Each group fits one of the large obstacle cylinders.
"""
PALETTE.update(
    gneiss='6c6961',gabbro='514f4c',granodiorite='746d63',amphibole='525752',
    band='807565',fracture='423c34',argillite='646462',horizon='686256',chert='736b60')
def erratic(body,origin,radius,height,slant,size,kind,order=0,loose=False):
    n=21 if not loose else 10
    b=16 if not loose else 6
    seed=V((R(10,22),R(27,139),R(-3,9)))
    yaw=R(-.233,.193)
    turn=Euler((R(-.31,.34),slant,yaw)).to_matrix()
    planes=[]
    for axis in [V((1,0,0)),V((0,1,0)),V((0,0,1))]:
        for sign in (-1,1):
            normal=(axis*sign+V((R(-.199,.165),R(-.153,.219),R(-.178,.179)))).normalized()
            planes.append((normal,R(.761,.967)))
    for i in range(9):
        normal=V((R(-1,1),R(-1,1),R(-1,1))).normalized()
        planes.append((normal,R(.746,1.036)))
    bearing=V((R(-.87,.83),R(-1,1),R(-.219,.194))).normalized()
    other=V((R(-.13,.294),R(-.34,.316),1)).normalized()
    strike=R(-.42,.33)
    def grain(v,f):
        return geology.noise_vector(v*f+seed,noise_basis='PERLIN_ORIGINAL').x
    rings=[]
    for j in range(b):
        phi=((.149+j)/(b-.713))*pi-pi*.5
        row=[]
        for i in range(n):
            az=(i+R(-.21,.24)+.17*j)*2*pi/n
            direction=V((cos(az)*cos(phi),sin(az)*cos(phi),sin(phi)))
            # The distance along the ray is bounded by the intersections of
            # several joint planes. Do not repeatedly squash a sphere.
            edge=min([1.007]+[limit/dp for normal,limit in planes if (dp:=direction.dot(normal))>.05])
            q=direction*edge
            fault=q.dot(bearing)-strike+.163*grain(q,1.449)
            dip=q.dot(other)+grain(q,1.177)*.141
            line=.012*math.sin(dip*28.1)
            seam=max(0,1-abs(fault)*8.132)**2
            crack=max(0,1-abs(dip-.23)*10.21)**2
            h=.172*grain(q,1.631)+.083*grain(q,4.737)+.055*grain(q,10.94)+line
            v=q*(1+h-.136*seam-.083*crack)
            v.z*=height
            v.x*=radius
            v.y*=radius*size
            row.append(V(origin)+turn@v)
        rings.append(row)
    body.loops(rings,kind)
random.seed(726849)
for j,k in enumerate(['gneiss','gabbro','granodiorite','argillite','amphibole','chert']):
    o=Part('Boulder'+str(j))
    lean=R(-.56,.523)
    if j==0:
        erratic(o,(.139,.07,.286),1.26,1.06,lean,.881,k)
    elif j==1:
        for n in range(3):
            erratic(o,(-.623+n*.717,.184*cos(n),.191),.938,.84+R(-.214,.569),-.552,.921,k)
    elif j==2:
        erratic(o,(-.326,-.119,.254),1.044,1.224,.397,.891,k)
        erratic(o,(.681,.19,.084),.87,.765,.295,1.213,k)
    elif j==3:
        for n in range(3):
            erratic(o,(.036*n,.084*n,-.116+n*.322),1.298-.078*n,.293,-.179,.737,k)
    elif j==4:
        erratic(o,(-.227,.084,.169),1.262,.792,-.077,1.147,k)
    else:
        erratic(o,(.218,.145,.059),.892,1.348,-.326,1.087,k)
        erratic(o,(-.613,-.274,.031),.642,.978,.112,1.147,k)
    for n in range(random.randint(7,14)):
        angle=R(-pi,pi)
        r=R(.118,.612)
        d=R(.837,1.654)
        size=R(.717,1.337)
        pos=(d*cos(angle),d*sin(angle),-.035+r*.106)
        erratic(o,pos,r,r*R(.693,1.21),lean,size,random.choice([k,k,'band','horizon']),n,True)
