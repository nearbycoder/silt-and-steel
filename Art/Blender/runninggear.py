"""Welded tubes, turned rims, tread blocks and running gear. +X is the axle.
The wheel mesh is built around its hub. Steering and rolling therefore commute
with the vertical displacement of the suspension.
"""
PALETTE.update(rubberwall='202322', rubberlug='272826', valleysoil='493e30', roadsoil='665849',
    sidewall='30322f',mouldletter='45433b',ribscrub='3a3834', valve='211f1e', forge='373a38', gunmetal='464846', web='646761',rim='98998f',
    fadedred='80372a',reflector='ae341a', tyrelabel='716e58', tailglass='711b14',
    amber='d18a3b',cold='adc6ca', blueblack='242f30', leatherette='272723', char='171d1c',
    foil='b4b2a6', tow='a58047', ice='d5dbd8', vermilion='a54021', forestpaint='465949')

def plated_tube(o,path,r,c,k=8):
    pts=[V(p) for p in path];rings=[];q=unit(pts[1]-pts[0])
    up=q.orthogonal().normalized()
    for i,p in enumerate(pts):
        u=(pts[min(i+1,len(pts)-1)]-pts[max(0,i-1)]).normalized()
        up=(up-u*up.dot(u)).normalized()
        left=u.cross(up).normalized()
        rings.append([p+r*(cos(j*2*pi/k)*up+sin(j*2*pi/k)*left) for j in range(k)])
    o.loops(rings,c)

def helix(o,a,b,radius,turns,gauge,c):
    a,b=V(a),V(b);v=(b-a).normalized()
    x=v.orthogonal().normalized();y=v.cross(x)
    n=int(turns*10)
    path=[a+(b-a)*(j/n)+radius*(x*cos(j*2*pi*turns/n)+y*sin(j*2*pi*turns/n)) for j in range(n+1)]
    plated_tube(o,path,gauge,c,5)

def strut(o,a,b,r,c,spring=True):
    a,b=V(a),V(b);q=b-a
    o.rod(a,b,r*.48,'chrome',10)
    o.rod(a+q*.1,a+q*.585,r,'plate',12)
    for t in (.12,.76):
        o.cyl(a+q*t,r*1.63,r*.5,'blacksteel',q,12)
    if spring:helix(o,a+q*.14,a+q*.75,r*1.39,6.25,r*.177,c)
    for p in (a,b):o.cyl(p,r*.9,r*2.4,'zinc',X,10)

def wheel(o,p,r,w,paint='rim',n=24,side=0,kind='trail'):
    s=side if side else (1 if p[0]>=0 else -1)
    center=V(p); heavy=kind=='quarry'; quad=kind=='atv'; cargo=kind=='dual'
    rr=.427 if heavy else .486 if quad else .549 if cargo else .524
    bead=.77 if heavy else .836
    # Radiused shoulder, narrow lip around the bead and two rings of raised lettering.
    shape=[(0,.958),(.263,.956),(.377,.937),(.431,bead+.023),(.49,.782),(.508,.714),(.49,.625),(.473,rr+.022),(.451,rr)]
    shape=[(-x,y) for x,y in reversed(shape[1:])]+shape
    profile=[(x*w,y*r) for x,y in shape]
    ctr=max(n*2 if heavy else n,28)
    o.lathe(center,profile,'rubberwall',X,ctr,False)
    for sign in (-1,1):
        for rad0,d in [(.682,.505),(.754,.494)]:
            o.lathe(center,[(sign*w*d,r*(rad0-.007)),(sign*w*(d+.007),r*rad0),(sign*w*d,r*(rad0+.007))],'sidewall',X,ctr,False)
    def tread(angle,polygon,base,outer,c):
        # Moulded blocks wrap the shoulders. Use the actual arc rather than flat ribbons.
        def point(t,z,q):
            a=angle+z*2*pi/n
            return center+V((t*w,-r*q*sin(a),r*q*cos(a)))
        mx=sum(v[0] for v in polygon)/len(polygon);my=sum(v[1] for v in polygon)/len(polygon)
        if sum(x*v-y*u for (x,y),(u,v) in zip(polygon,polygon[1:]+polygon[:1]))<0:polygon=polygon[::-1]
        poly=lambda scale,h:[point(mx+(x-mx)*scale,my+(y-my)*scale,h-.029*max(0,abs(x)-.3)*6) for x,y in polygon]
        o.loops([poly(1.08,base),poly(.97,outer)],c)
    for j in range(n):
        a=j*2*pi/n
        for t in [-1,1]:
            mirror=t<0;at=a+(pi/n if mirror else 0)
            color='rubberlug' if j%5 else 'sidewall'
            if heavy:
                lug=[(-.044,-.43),(.27,-.19),(.426,-.178),(.467,.31),(.32,.33),(.082,.093),(-.045,.039)]
            elif quad:
                lug=[(.015,-.331),(.195,-.245),(.216,-.087),(.461,.157),(.435,.461),(.153,.245),(.13,.102),(-.046,-.011)]
            else:
                lug=[(.183,-.28),(.29,-.322),(.441,-.263),(.455,.107),(.39,.246),(.235,.245),(.167,.11)]
            tread(at,[(x*t,y) for x,y in lug],.899,1,color)
            if not heavy and not quad:
                tread(a+(-.29 if mirror else .11)*pi/n,[(x*t,y) for x,y in [(.009,-.34),(.164,-.197),(.145,.251),(.035,.35),(-.011,.151)]],.935,.999,'rubberlug')
            if heavy:
                # Tie the lugs into a radiused shoulder. Shallow relief tapers
                # toward the casing so the blocks read as one molded tire.
                y0=.402*w*t;y1=.48*w*t
                def atwall(x,u,v):
                    z=at+u*2*pi/n
                    return center+V((x,-r*v*sin(z),r*v*cos(z)))
                edge=[atwall(y0,-.19,.939),atwall(y0,.289,.939),atwall(y0,.21,.787),atwall(y0,-.16,.79)]
                bevel=[atwall(y1,-.124,.903),atwall(y1,.226,.904),atwall(y1,.124,.794),atwall(y1,-.107,.798)]
                if (edge[1]-edge[0]).cross(edge[2]-edge[0]).x*t<0:
                    edge.reverse();bevel.reverse()
                o.loops([edge,bevel],color)
                if j%2==0 and t==s:
                    o.poly([atwall(.482*t,x,y) for x,y in [(-.09,.894),(.19,.891),(.169,.865),(-.078,.871)]],'ribscrub',center)
            if j%3==0 and t==s and not heavy:
                o.box(center+V((s*.508*w,r*.676*-sin(a),r*.676*cos(a))),(.009,r*.104,r*.018),'tyrelabel',0,(math.degrees(a),0,0))
    if heavy:
        # Raised compound, lot and load marks on the rounded sidewall.
        for a,word in [(0,'GANNET'),(pi,'GRIT 36'),(pi*.5,'R 20'),(-pi*.5,'HT 05')]:
            for index,ch in enumerate(word):
                u=a+s*(index-.5*(len(word)-1))*.085
                up=V((0,sin(u),cos(u)))
                axis=V((0,s*cos(u),-s*sin(u)))
                stencil(o,center+V((s*.511*w,0,0))+up*(r*.716),axis,up,ch,r*.069,'mouldletter',.813)
        for d0,d1 in [(.551,.477),(.573,.482),(.61,.487)]:
            o.lathe(center,[(s*w*d1,r*(d0-.011)),(s*w*(d1+.008),r*d0),
                             (s*w*d1,r*(d0+.011))],'ribscrub',X,ctr,False)
    # Recessed steel wheel. The open spoke beds sit in front of a cast brake rotor.
    def axial(d):return center+V((s*w*d,0,0))
    o.cyl(axial(0),r*(rr+.006),w*.81,'forge',X,ctr,.009)
    o.cyl(axial(.412),r*(rr-.012),w*.028,'tyre',X,ctr)
    o.cyl(axial(.431),r*.367,w*.032,'gunmetal',X,ctr)
    flange=[(.45,rr+.014),(.497,rr+.012),(.503,rr-.012),(.472,rr-.038),(.418,rr-.04),(.405,rr-.078)]
    o.lathe(center,[(s*x*w,y*r) for x,y in flange],['rim',paint,paint,paint,'gunmetal'],X,ctr,False)
    bolts=10 if heavy else 4 if quad else 8 if cargo else 6
    if heavy or cargo:
        o.cyl(axial(.437),r*(rr-.076),w*.041,paint,X,ctr,.015)
        o.cyl(axial(.458),r*.277,w*.101,paint,X,22,.009)
    else:
        for j in range(bolts+2):
            a=j*2*pi/(bolts+2)
            profile=[(sin(a+da)*r*t,cos(a+da)*r*t) for t,da in ((.163,-.22),(.404,-.13),(rr-.027,-.217),(rr-.023,.184),(.329,.133),(.17,.244))]
            o.side(center.x+s*w*.455,w*.052,[(y+center.y,z+center.z) for y,z in profile],paint)
        o.cyl(axial(.46),r*.227,w*.077,paint,X,20,.007)
    o.cyl(axial(.494),r*(.166 if heavy else .116),w*.136,'web' if heavy else 'forge',X,18,.009)
    o.cyl(axial(.563),r*(.114 if heavy else .084),w*.012,'plate' if heavy else paint,X,14)
    if heavy:
        o.lathe(center,[(w*x*s,r*y) for x,y in [(.485,.312),(.487,.329),(.474,.34)]],
                [paint,'soiledrim'],X,ctr,False)
        for i in range(6):
            a=pi*i/3
            o.cyl(axial(.572)+V((0,sin(a)*r*.083,cos(a)*r*.083)),r*.018,.024,'rivetsteel',X,6)
        o.rod(axial(.482)+V((0,r*.317,.02)),axial(.541)+V((0,r*.306,.017)),r*.014,'valve',7)
    for j in range(bolts):
        a=2*pi*j/bolts;k=r*(.218 if heavy else .172)
        b=axial(.514)+V((0,k*sin(a),k*cos(a)))
        o.cyl(b,r*.031,w*.042,'blacksteel',X,8)
        o.cyl(b+V((s*w*.028,0,0)),r*.0223,w*.049,'zinc',X,6)

def quarter(o,s,y0,z0,x0,x1,r,inner,extent,c,steps=20):
    # Constant-section rolled mudguard with exposed outer hem.
    arcs=[]
    for j in range(steps+1):
        a=rad(-extent+j*2*extent/steps)
        def pt(x,d):return (s*x,y0+d*sin(a),z0+d*cos(a))
        arcs.append([pt(x0,r-.012),pt(x1-.013,r),pt(x1,r-.017),pt(x1,inner),
                     pt(x1-.017,inner-.009),pt(x1-.03,inner+.016),pt(x0,inner)])
    if s<0:arcs=[ring[::-1] for ring in arcs]
    o.loops(arcs,c)
