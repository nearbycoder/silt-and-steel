"""Glove lasts in the forearm frame. Grip centre is 326 mm below the elbow.
The palm can turn about that centre without losing purchase on a tool. Each
finger has separate proximal, middle and terminal pieces. The thumb has two.
"""
PALETTE.update(russet='714934',oakfat='8d653f',oiledhide='584537',skive='806751',
    roughout='a27f56',chamois='ae895c',hidepalm='674632',weltcord='c7a46e',
    saddle='62432e',workhide='413831')

def glove_link(piece,to,r,w,colour,tip=False,detail=False):
    # Flattened fourchettes at the sides, with a narrow dark gusset
    # where the leather doubles under the next knuckle.
    axis=V(to).normalized()
    edge=V((0,1,0))
    edge=(edge-axis*edge.dot(axis)).normalized()
    tall=axis.cross(edge).normalized()
    length=V(to).length
    n=12 if detail else 9
    def section(d,rx,ry):
        ring=[]
        for j in range(n):
            a=2*pi*j/n
            u=math.copysign(abs(cos(a))**.801,cos(a))
            v=math.copysign(abs(sin(a))**.858,sin(a))
            ring.append(axis*d+edge*(w*u*rx)+tall*(r*v*ry))
        return ring
    stations=[(-r*.68,.61,.657),(-r*.286,.873,.949),(0,1.02,1.037),
           (length*.18,1,.96),(length*.39,.943,.887),(length*.655,.991,.943)]
    if tip:
        stations.extend([(length-r*.233,.87,.859),(length+r*.211,.641,.642),
                         (length+r*.416,.318,.334)])
    else:
        stations.extend([(length*.882,.948,.95),(length,.941,.969),
                         (length+.004,.777,.809),(length+.0067,.421,.453)])
    rings=[section(*q) for q in stations]
    piece.loops(rings,['saddle','skive',colour,colour,colour,colour,colour,colour,'hidepalm'])
    # The seam and the crescent reinforcement are proud of the leather.
    if detail or tip:
        for side in (-1,1) if detail else (1,):
            seam=[axis*d+edge*(side*w*rx*.92)+tall*(r*ry*.401) for d,rx,ry in stations[1:-1]]
            plated_tube(piece,seam,.00091,'weltcord' if detail else 'oakfat',5)
    if detail:
        for j in (2,5):
            arc=rings[j][:n//2+1]
            plated_tube(piece,arc,.000706,'hidepalm',5)

def hand(elbow,s,person):
    close=person==0
    side='L' if s<0 else 'R'
    colour,back,piping=[
        ('roughout','oakfat','weltcord'),('skive','oiledhide','twine'),
        ('chamois','oakfat','weltcord'),('oakfat','russet','saddle'),
        ('skive','workhide','twine')][person%5]
    # An elasticated wrist under a heavy strap, two studs and a folded label.
    fabric(elbow,[(0,.001,-.269,.037,.042),(0,.001,-.267,.04,.045),
        (0,.001,-.26,.042,.048),(0,.001,-.247,.045,.05),(0,0,-.236,.046,.05)],
        ['hidepalm',back,'webbing','bindtape'],18,.853,.024)
    for z in (-.264,-.25):
        edge=oval(0,.001,z,.044,.05,19,.866,.005)
        plated_tube(elbow,edge+[edge[0]],.001341,piping if close else 'welt',5)
    for z in (-.256,-.243):elbow.cyl((s*.044,.003,z),.003,.006,'oldzinc',X,7)
    elbow.box((s*.041,-.017,-.255),(.008,.026,.018),'seal',.002,(0,0,-s*13))
    for j in range(3):
        elbow.box((s*(.045+j*.0007),-.022+j*.005,-.255),(.002,.0026,.011),'signal',0,(0,0,-s*11))
    if close:
        for k in range(6):
            elbow.box((s*(.008-.005*k),.051-abs(.008-.005*k)*.194,-.253),
                  (.0024,.0017,.008),'ducktrim',.00061,(0,0,s*11))
        elbow.box((s*.023,.046,-.253),(.021,.006,.014),'brasscold',.001,(0,0,-s*21))
        elbow.box((s*.023,.049,-.253),(.016,.003,.009),'seal',.001,(0,0,-s*21))
        elbow.cyl((s*.02,.0511,-.253),.0027,.002,'snaps',(s*.23,1,0),8)
    palm=elbow.child('Grip'+side,(0,.006,-.326))
    # Raised back and heel. The hollow inside face bears against the handle.
    fabric(palm,[(s*.023,0,-.003,.01,.035),(s*.026,0,.008,.014,.044),
        (s*.022,0,.016,.016,.046),(s*.019,-.002,.029,.019,.045),
        (s*.01,-.004,.044,.024,.041),(s*.003,-.005,.058,.031,.038),
        (0,-.006,.068,.031,.041),(0,-.005,.081,.03,.04)],
        ['hidepalm',colour,back,back,back,colour,back],16,.829,.015)
    # A folded leather thumb saddle. Exposed on the operator's side of the pan.
    capsule(palm,(-s*.009,.02,.038),(.019,.022,.023),back,11,(-16,12*s,0),6)
    capsule(palm,(s*.012,.023,.029),(.016,.016,.026),colour,11,(6,-15*s,0),6)
    saddle=[(s*.024,.037,.019),(s*.016,.037,.031),(s*.005,.038,.045),
            (-s*.009,.038,.047),(-s*.019,.036,.041),(-s*.025,.03,.033)]
    plated_tube(palm,saddle,.00206,'saddle',6)
    if close:
        plated_tube(palm,[(x,y+.001,z-.0026) for x,y,z in saddle],.00093,piping,5)
        for j in range(3):
            u=.021-j*.017
            plated_tube(palm,[(s*.022,u,.057),(s*.029,u+.001,.048),
                       (s*.034,u+.001,.038),(s*.04,u,.021)],.00133,'saddle',5)
            for k in range(3):
                palm.rod((s*(.0295+.003*k),u,.048-.007*k),
                         (s*(.0312+.003*k),u,.045-.007*k),.00074,piping,5)
        for i in range(3):
            z=.033-.0051*i
            plated_tube(palm,[(-s*(.01+i*.002),.04,z+.002),(-s*(.015+i*.002),.042,z),
                              (-s*(.021+i*.002),.039,z-.002)],.00104,'hidepalm',5)
    for j,label in enumerate(('Index','Middle','Ring','Little')):
        # The knuckle line is a shallow arc and the little finger is shorter.
        y=(.0321,.0102,-.0114,-.0317)[j]
        offset=(.0015,0,.0016,.0065)[j]
        width=(.0111,.0112,.0108,.0097)[j]
        a=V((s*(.025-.001*j),y,.015+offset))
        b=V((s*(.024-.001*j),y+.0017,-.013+offset))
        c=V((s*(-.0047+.00021*j),y-.00097,-.024+offset))
        d=V((-s*(.023-.00091*j),y-.0025,.0008+(.002 if j<2 else -.003)))
        root=palm.child(label+side,a)
        mid=root.child(label+'Mid'+side,b-a)
        end=mid.child(label+'Tip'+side,c-b)
        glove_link(root,b-a,width*1.17,width,colour,False,close)
        glove_link(mid,c-b,width*1.054,width*.979,colour,False,close)
        glove_link(end,d-c,width*.966,width*.944,back,True,close)
        if close:
            # Flex strips sit along each knuckle, short enough to let it bend.
            for k in range(3):
                root.box((s*.0135,0,-.0061-.0046*k),(.0035,.016,.0036),
                         'workhide',.0011,(0,-s*2,0))
            capsule(root,(s*.0111,0,.0033),(.0032,.0097,.0082),'oiledhide',8,(0,s*12,0),4)
        elif j!=3:
            capsule(root,(s*.0111,0,-.0036),(.0036,.0093,.013),'oiledhide',7,(0,s*12,0),4)
    # Web, proximal thumb and opposed tip. The flat is against the index.
    a=V((-s*.015,.023,.041));b=V((-s*.032,.037,.015));c=V((-s*.037,.014,-.004))
    first=palm.child('Thumb'+side,a)
    tip=first.child('ThumbTip'+side,b-a)
    glove_link(first,b-a,.0145,.0151,back,False,True)
    glove_link(tip,c-b,.0134,.0142,colour,True,True)
    plated_tube(first,[(-s*.003,.013,.004),(-s*.009,.023,-.006),
                (-s*.016,.028,-.019),(-s*.019,.026,-.025)],.00113,piping,6)
