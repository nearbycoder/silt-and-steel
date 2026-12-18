"""Surviving industrial fabric of the Gannet drainage.

Loaded after sections.py. Members are in metres, with +Y toward the
working. Heights below zero accommodate the grade at each recorded site.
"""
PALETTE.update(ashpole='7c6f5e',timbergrey='837968',wetsill='443b2d',wetspar='494439',splinter='998365',
               sapbrown='68533c',heartpine='77593d',firrib='5a4839',fumed='36312b',trun='685744',
               firebrick='6d392d',oldflue='543a31',verdigris='496155',bracket='4b453f',
               delam='776956',weathered='7f7163',bolthead='493d31',rustiron='583a2d',deepoxide='483228',
               oxideplate='824c32',zincgrey='636864',patchtin='817765',deadsash='2c3333',boilertin='6b6056',
               bluegrease='262d2d',charred='272a28',greasepot='95805d',chalkpaint='baac81',
               oldgreen='4c5141',enamel='9c8871',cinderred='793f32',drill='57595a',coalblack='2e312e',
               boundary='a87933',gaugewhite='d5cdb4',marinegrey='4e5250',barge='574a41',tannin='53392a')
relicWood=('ashpole','timbergrey','wetsill','wetspar','splinter','sapbrown','heartpine','firrib','fumed','trun')
relicSteel=('firebrick','oldflue','verdigris','bracket','delam','weathered','bolthead','rustiron',
            'deepoxide','oxideplate','zincgrey','patchtin','boilertin','bluegrease','charred','greasepot',
            'oldgreen','enamel','cinderred','drill','coalblack','boundary','marinegrey','barge','tannin')
spar=('timbergrey','trun','sapbrown','ashpole','firrib','heartpine','wetspar')
tin=('oxideplate','rustiron','oldflue','patchtin','boilertin','delam')
pick=random.choice

def timbers(o,start,end,gauge,mat=None,depth=None):
    o.bar(start,end,gauge,mat or pick(spar),depth)

def shackle(o,at,face=Y,diam=.057):
    o.cyl(at,diam*.67,.024,'bracket',face,9)
    o.cyl(V(at)+V(face)*.026,diam*.5,.044,'bolthead',face,6)

def slack(o,a,b,drop,r=.019,mat='wire',steps=13):
    nodes=[]
    for i in range(steps+1):
        t=i/steps
        nodes.append(V(a).lerp(V(b),t)+V((0,0,-4*t*(1-t)*drop)))
    plated_tube(o,nodes,r,mat,5)

def steps_up(o,x,y,z,elev,width=.49,n=9):
    for s in sides():timbers(o,(x+s*width*.5,y,z-.06),(x+s*width*.5,y,elev+.32),.063,'firrib',.102)
    for k in range(n):
        h=z+.16+(elev-z-.24)*k/(n-1)
        o.box((x,y+.064,h),(width+.131,.074,.056),pick(spar))

def handrail(o,a,b,height=.989,thick=.081,n=4):
    for j in range(n+1):
        v=V(a).lerp(V(b),j/n)
        timbers(o,v-V((0,0,.149)),v+V((0,0,height)),thick)
    for s in (.48,1):
        v=V((0,0,height*s))
        timbers(o,V(a)+v,V(b)+v,.053,pick(spar),.095)

def sheet(o,a,b,across,width,mat,curl=.032,seams=12):
    """One bent sheet with raised seams, rolled ends and an underside."""
    a,b,right=V(a),V(b),V(across).normalized()
    up=right.cross(b-a).normalized()
    if up.z<0:up=-up
    base=[]
    for j in (0,.064,.56,.93,1):
        row=[]
        for k in range(seams*2+1):
            along=k/(2*seams)-.5
            p=a.lerp(b,j)+right*(along*width)
            zz=.0125*(k%2)+.018*sin(along*6.09+j*3.7)
            zz+=curl*(.3+.7*along)*max(0,j-.824)*5
            if j==1:p+=R(-.041,.018)*(b-a).normalized()
            row.append(p+up*zz)
        base.append(row)
    for j in range(len(base)-1):
        for k in range(2*seams):
            pts=(base[j][k],base[j][k+1],base[j+1][k+1],base[j+1][k])
            o.poly(pts,mat,pts[0]-up*5)
            o.poly([p-up*.017 for p in pts],mat,pts[0]+up*5)
    for ring in (base[0],base[-1]):
        for p,q in zip(ring,ring[1:]):
            o.poly([p,p-up*.017,q-up*.017,q],mat,a.lerp(b,.5))

def wheel_spokes(o,at,r,d,axis='x',mat='rustiron',teeth=0):
    axisvec=X if axis=='x' else Y
    pos=V(at)
    aim=V(Y if axis=='x' else X)
    def along(phi):return aim*cos(phi)+V(Z)*sin(phi)
    profile=[(-.5*d,r*.897),(-.5*d,r),(.5*d,r),(.5*d,r*.897),(-.5*d,r*.897)]
    o.lathe(at,profile,[mat,'wetspar',mat,'deepoxide'],axisvec,36,False)
    o.cyl(at,r*.224,d*1.49,'deepoxide',axisvec,14)
    for i in range(8):
        radial=along(pi*i/4)
        o.bar(pos+radial*r*.14,pos+radial*r*.93,r*.101,mat,d*.61)
    if teeth:
        basis=V(axisvec)
        for j in range(teeth):
            q=along(j*2*pi/teeth)
            tangent=basis.cross(q)
            mat3=Matrix((basis,tangent,q)).transposed()
            o.box(pos+q*r*1.022,(d*.947,r*3.26/teeth,r*.086),mat,0,mat3)

def mill_house():
    """Copper Mill. A five-stamp battery under a cut-away timber bent,
    remaining head bin, drive pulley, flue, loading floor and ragged roof."""
    random.seed(9711)
    o=Part("StampMill")
    for x in (-3.61,-1.094,1.151,3.626):
        for y in (-2.344,.129,2.15):
            head=7.85 if y<.23 else 6.143
            o.box((x,y,-.196),(.611,.622,1.117),'hornfels')
            timbers(o,(x,y,.324),(x,y,head),.291)
            for z in (.51,3.175,5.83):
                o.box((x,y,z),(.305,.299,.127),'rustiron')
                shackle(o,(x,y+.161,z))
            if y>1:
                timbers(o,(x,y,4.16),(x,y-1.386,5.94),.159)
        for y in (2.15,-2.344):
            if x<-3 or x>3:
                timbers(o,(x,y,1.93),(x-(1.151 if x>0 else -1.151),y,3.396),.21)
        for z in (3.39,5.96):timbers(o,(x,-2.721,z),(x,2.463,z),.237,'sapbrown',.294)
    for y in (-2.344,.129,2.15):
        for z in (3.495,5.97):o.box((0,y,z),(7.957,.287,.291),'heartpine')
        for j in (0,1,2):
            x0=(-3.62,-1.09,1.15)[j]
            if y>1 and j==1:continue
            timbers(o,(x0,y-.05,3.562),(x0+2.34,y-.05,5.863),.146)
    for s in sides():
        x=3.621*s
        for y in (-2.366,.129):
            for q in sides():
                timbers(o,(x+s*(.146 if q<0 else .071),y,1.94+1.387*q),
                     (x+s*(.146 if q<0 else .071),y+2.111,1.94-1.387*q),.113)
        for j in range(22):
            y=-2.466+.221*j
            top=7.88-max(0,y-.17)*.739
            start=.371 if s<0 else 3.567
            if j in ((4,17,18) if s<0 else (1,2,11,19)):continue
            if j in (3,5,9,16,20):start+=R(.27,1.814)
            o.box((x+s*.185,y,(top+start)*.5),(.069,.214,top-start),pick(spar),0,(R(-.173,.387),0,0))
        for z in (3.681,5.961):o.box((x+s*.254,-.163,z),(.086,4.98,.127),'firrib')
    for j in range(34):
        x=-3.677+j*.223
        if j in (6,7,8,9,18,28,31):continue
        start=R(-.17,.32) if j%4 else R(1.06,2.953)
        o.box((x,-2.54,3.88+start*.5),(.216,.06,7.76-start),pick(spar))
        if j in (3,4,16,17,27):continue
        o.box((x,-1.146,3.678),(.217,2.678,.144),pick(spar))
    # Weatherboard front has two empty sashes and one blackened top row.
    for j in range(34):
        x=-3.653+.221*j
        low=3.58
        if j<5 or j>27:
            o.box((x,2.351,4.807),(.214,.081,2.477),pick(spar))
        else:
            if j not in (9,10,11,14):
                h=R(.47,.88)
                o.box((x,2.35,low+h*.5),(.213,.084,h),pick(spar))
            o.box((x,2.35,5.723),(.214,.076,.522),pick(spar))
        if j%8!=0:o.box((x,.291,6.967),(.214,.067,1.965),pick(spar))
    for x in (-2.519,-1.42,-.29,.815,1.934,2.586):o.box((x,2.428,4.862),(.091,.095,1.702),'wetspar')
    for z in (4.226,5.473):o.box((0,2.4,z),(5.19,.103,.12),'firrib')
    for j in range(9):
        x=-3.67+.921*j
        timbers(o,(x,.233,6.96),(x,2.788,6.09),.113)
        timbers(o,(x,.682,8.126),(x,-2.969,7.717),.147)
        if j not in (1,7):
            sheet(o,(x,.186,7.058),(x,2.927,6.157),X,.941,pick(tin),R(-.17,.22),7)
        if j!=5:sheet(o,(x,.724,8.19),(x,-2.98,7.801),X,.948,pick(tin),R(-.14,.183),7)
    for y,z in ((2.73,6.073),(.531,8.03),(-2.74,7.69)):o.box((0,y,z),(8.192,.152,.166),'firrib')
    # Set plate, mortar box, guides, tappets and shaft below the feed deck.
    o.box((.039,.854,.236),(3.063,1.814,.736),'wetsill')
    o.box((.039,1.253,.82),(2.478,.702,.612),'deepoxide',.043)
    o.box((.039,1.654,.816),(2.318,.095,.372),'rustiron',.024)
    for x in (-1.294,1.387):
        timbers(o,(x,1.221,.517),(x,1.221,4.314),.273)
        timbers(o,(x,.111,.374),(x,1.221,2.696),.151)
    for z in (1.655,3.122,4.178):o.box((.042,1.298,z),(3.317,.483,.187),'trun')
    for k in range(5):
        x=-.857+k*.443
        lift=(.212,.02,.146,0,.064)[k]
        o.cyl((x,1.259,2.598+lift),.067,2.99,'drill',Z,10)
        o.cyl((x,1.259,1.112+lift),.165,.479,'firebrick',Z,12)
        o.cyl((x,1.259,2.646+lift),.147,.209,'bracket',Z,10)
        o.cyl((x,1.446,2.451),.193,.16,'rustiron',X,12)
        for side in sides():shackle(o,(x+side*.091,1.7,.846),Y,.061)
    o.cyl((.389,1.554,2.516),.091,4.942,'drill',X)
    wheel_spokes(o,(2.31,1.554,2.516),.853,.274,teeth=29)
    wheel_spokes(o,(2.734,1.554,2.516),.693,.33)
    wheel_spokes(o,(-1.913,1.554,2.516),.635,.251)
    steps_up(o,-2.98,2.826,.084,3.632,.566,12)
    for x in (-3.406,-2.624,-1.778):
        o.box((x,2.627,3.433),(.153,1.578,.213),'wetspar')
    for j in range(6):o.box((-2.6,2.111+.212*j,3.592),(2.196,.204,.123),pick(spar))
    handrail(o,(-3.527,3.231,3.615),(-3.527,2.552,3.615),n=1)
    handrail(o,(-2.676,3.231,3.615),(-1.676,3.231,3.615),n=1)
    # Riveted iron stovepipe and three stays.
    x,y=-2.698,-.747
    o.lathe((x,y,0),[(-.224,.684),(2.951,.684),(3.787,.411),(11.656,.316),
            (11.77,.346),(11.85,.337),(11.85,.273),(11.549,.259)],'oldflue',Z,20,False)
    o.cyl((x,y,11.553),.29,.017,'charred',Z,20)
    for z in (4.08,5.66,7.241,8.819,10.408,11.716):
        r=.419-.01132*(z-4.08)
        o.cyl((x,y,z),r,.078,'bracket',Z,21)
        if z>8.2:
            for k in range(13):
                a=2*pi*k/13
                o.cyl((x+r*cos(a),y+r*sin(a),z),.014,.022,'deepoxide',(cos(a),sin(a),0),6)
    for pin in [(-3.671,.482,8.168),(.38,-2.764,7.817),(-2.863,2.454,6.382)]:
        slack(o,(x,y,10.433),pin,.079,.014)
    o.box((0,.436,7.589),(5.471,.123,.768),'oldgreen',.013)
    for h in (7.283,7.898):o.box((0,.509,h),(5.38,.031,.022),'chalkpaint')
    stencil(o,(0,.507,7.589),(-1,0,0),Z,'COPPER MILL',.448,'chalkpaint')
mill_house()

def mooring(o,x,y,z,r=.311,count=4):
    rope=[]
    for j in range(34*count):
        a=2*pi*j/34
        q=r-.0236*j/34
        rope.append((x+q*cos(a)+.035*sin(a*3),y+q*.761*sin(a),z+.014+.011*sin(a*2.39)))
    plated_tube(o,rope,.0147,'twine',5)

def woodwalk(o,x,y,z,w,d):
    n=math.ceil(d/.223)
    for v in (-w*.432,0,w*.432):
        timbers(o,(x+v,y-d*.5,z-.136),(x+v,y+d*.5,z-.136),.184,'wetspar',.224)
    for j in range(n):
        a=y-d*.5+d/n*(j+.5)
        o.box((x+R(-.031,.03),a,z+R(-.004,.004)),(w+R(-.042,.031),d/n-.007,.093),pick(spar))
        for side in sides():o.cyl((x+w*.434*side,a,z+.048),.014,.013,'bolthead',Z,6)
    for s in sides():
        for v in (-d*.433,d*.433):
            pos=(x+.434*w*s,y+v)
            o.cyl((*pos,(z-1.682)*.5),.103,z+1.779,'wetsill',Z,10)
            o.cyl((*pos,z+.033),.115,.067,'rustiron',Z,11)
            o.cyl((*pos,z+.077),.093,.038,'trun',Z,10)

def gauge_house():
    """Alder Bend. A small recorder house on piles above low water."""
    random.seed(6214)
    o=Part("GaugeHouse")
    woodwalk(o,0,0,.367,4.16,2.689)
    for s in sides():
        y=1.107*s
        timbers(o,(-1.797,y,-.681),(0,y,.172),.109)
        timbers(o,(0,y,-.676),(1.821,y,.167),.109)
    handrail(o,(-1.991,-1.217,.411),(1.551,-1.217,.411),1.049,.082,4)
    handrail(o,(-1.957,1.197,.411),(-.327,1.197,.411),1.049,.082,2)
    handrail(o,(-1.992,-1.203,.411),(-1.992,1.203,.411),1.049,.082,3)
    for j in range(12):
        x=-.581+j*.191
        for s in sides():
            o.box((x,-.183+.761*s,1.629),(.188,.07,2.441),pick(('sapbrown','trun','heartpine','ashpole')))
    for s in sides():
        x=.466+s*1.116
        for j in range(9):
            y=-.907+j*.185
            top=2.865+.339*(1-abs(j-4)/4)
            o.box((x,y,(.409+top)*.5),(.071,.182,top-.409),pick(spar))
        for y in (-.956,.586):
            timbers(o,(x,y,.396),(x,y,2.892),.132,'wetspar')
            o.box((x,y,.711),(.139,.14,.163),'rustiron')
        for j in range(4):
            y=-1.291+.69*j
            timbers(o,(x,y,2.778),(x,y+.289,2.717),.083)
    for height in (.48,2.79):
        for y in (-.982,.626):o.box((.461,y,height),(2.361,.082,.109),'firrib')
    for k in range(4):
        x=-.566+.689*k
        for s in sides():
            sheet(o,(x,-.191,3.279),(x,-.191+s*1.126,2.804),X,.71,'zincgrey' if k!=2 else 'patchtin',.027,6)
    o.cyl((.466,-.188,3.277),.069,2.874,'patchtin',X,8)
    # Divided window, lock box and enamel station number.
    o.box((-.174,.653,1.981),(.717,.063,.94),'deadsash')
    for x in (-.534,-.178,.177):o.box((x,.719,1.973),(.047,.084,.981),'timbergrey')
    for h in (1.525,1.981,2.434):o.box((-.181,.716,h),(.781,.09,.052),'ashpole')
    o.box((.863,.683,1.46),(.891,.067,2.037),'oldgreen',.014)
    for j in range(5):o.box((.529+.164*j,.722,1.498),(.012,.024,1.937),'wetspar')
    for z in (.737,2.144):
        o.box((1.22,.741,z),(.284,.037,.078),'deepoxide')
        shackle(o,(1.117,.759,z))
    o.box((.588,.765,1.46),(.199,.033,.053),'bracket')
    o.box((.546,.783,1.416),(.074,.054,.102),'chrome',.009)
    o.box((.46,.748,2.672),(1.952,.062,.304),'greeniron')
    stencil(o,(.463,.785,2.686),(-1,0,0),Z,'GANNET  01',.16,'gaugewhite')
    o.cyl((-.896,-.634,.219),.263,2.776,'zincgrey',Z,16)
    for z in (-.182,.431,1.529):
        o.cyl((-.896,-.634,z),.277,.061,'bracket',Z,16)
    # Graduated staff sunk below the waterline, intake pipe, rescue float.
    o.box((-1.974,.864,.493),(.123,.137,3.68),'wetspar')
    o.box((-1.982,.945,.497),(.205,.031,3.571),'gaugewhite')
    for k in range(33):
        z=-1.018+.1*k
        o.box((-2.039 if k%5 else -1.981,.968,z),(.083 if k%5 else .196,.017,.024),'cinderred' if k%5==0 else 'coalblack')
        if k%10==0:stencil(o,(-1.935,.984,z+.074),(-1,0,0),Z,str(k//10),.083,'coalblack')
    p=V((-1.113,1.327,1.123))
    for i in range(28):
        def point(k):return p+V((.328*cos(k*pi/14),0,.328*sin(k*pi/14)))
        o.rod(point(i),point(i+1),.069,'flame' if i%7>=2 else 'gaugewhite',10)
    mooring(o,-.81,.826,.418,.284)
    for s in sides():
        timbers(o,(1.22+s*.31,.903,.314),(1.22+s*.31,1.893,-.166),.133,'firrib')
    for j in range(3):
        o.box((1.19,1.42+j*.261,.297-j*.137),(.978,.231,.104),pick(spar))
    o.box((1.209,1.941,-.103),(1.086,.194,.175),'wetsill')
    for s in sides():
        o.cyl((1.211+s*.394,1.933,-.829),.091,1.426,'wetspar',Z,9)
        timbers(o,(.191+s*.286,.073,-.253),(1.211+s*.394,1.891,-.15),.087,'firrib')
    o.box((1.211,2.113,-.068),(1.076,.294,.127),'wetsill')
    o.cyl((1.394,-.85,3.281),.032,2.788,'alloy',Z,8)
    for j in range(4):o.cyl((1.394,-.85,4.099+.167*j),.016,.89-.113*j,'drill',X,7)
gauge_house()

def timber_crossing():
    """Split Timber. Flood-scoured cribwork and two surviving trestle bents."""
    random.seed(6119)
    o=Part("OldCrib")
    for j in range(5):
        z=.111+.193*j
        for s in sides():
            o.cyl((s*1.53,-3.113,z),.171,5.15+R(-.219,.17),pick(spar),Y,11)
            o.cyl((0,-3.133+s*1.97,z+.1),.136,3.862+R(-.165,.139),pick(spar),X,11)
    for j in range(24):
        x=R(-1.403,1.371);y=R(-4.799,-1.197);z=R(.487,.71)
        erratic(o,(x,y,z),R(.221,.51),R(.263,.528),R(-.447,.29),R(.787,1.191),pick(('gneiss','band','amphibole')),j,True)
    for k,y in enumerate((-.836,2.172,5.416)):
        for s in sides():
            x=1.376*s
            h=1.336 if k!=2 or s<0 else .343
            a=V((x*1.159,y+.172*k,-2.136))
            b=V((x+R(-.1,.1),y,h))
            o.rod(a,b,.174,pick(spar),11)
            o.rod(b-V((0,0,.176)),b-V((0,0,.105)),.189,'rustiron',12)
            o.cyl(b,.153,.036,'splinter',Z,11)
            for q in range(6):
                j=q*pi/3
                t=b+V((.115*cos(j),.115*sin(j),0))
                o.cyl(t,.025,R(.089,.274) if k==2 else R(.019,.076),pick(spar),Z,5,0,.003)
            if k<2:
                for z in (.207,1.087):
                    o.cyl((x,y-.187,z),.036,.056,'bracket',Y,8)
                timbers(o,(x,y-.167*s,1.179),(-x,y-.167*s,-.092),.129,'wetspar')
        if k<2:
            o.box((0,y,1.25),(3.913,.331,.298),'sapbrown')
    for x in (-1.2,-.404,.404,1.2):
        z=1.476+R(-.043,.034)
        timbers(o,(x,-5.34,z),(x+R(-.143,.153),R(2.29,3.95),z+R(-.21,.029)),.214,depth=.291)
    for j in range(28):
        y=-5.134+j*.273
        if j in (3,13,19,24,25):continue
        dz=R(-.132,.165) if j>21 else .012
        w=3.524-R(0,1.843) if j in (16,22,26,27) else 3.612
        o.box((R(-.041,.041),y,1.681+dz),(w,.249,.127),pick(spar),0,(R(-5,5),R(-.48,.428),R(-1.93,2.39)))
        if w>3:
            for s in sides():o.cyl((1.21*s,y,1.748+dz),.023,.021,'bracket',Z,7)
    for j in range(6):
        x=R(-1.51,1.321)
        timbers(o,(x,1.67,1.554),(x+R(-.846,.736),R(3.141,5.579),R(-.891,.708)),R(.103,.226))
    for s in sides():
        handrail(o,(s*1.587,-5.075,1.714),(s*1.587,.376+s*.817,1.714),1.053,.115,3)
    slack(o,(-1.57,.71,2.619),(-1.271,5.391,1.361),1.379,.021,'wire')
    o.box((-.161,-5.209,2.129),(3.28,.144,.163),'wetspar')
    o.box((-.027,-5.312,2.143),(1.668,.09,.389),'cinderred')
    stencil(o,(-.027,-5.362,2.157),X,Z,'CLOSED',.219,'gaugewhite')
timber_crossing()

def river_scow():
    """The abandoned channel has closed around the keel of a clinker-built
    freighter. Loft both faces of the planking through measured stations."""
    random.seed(1197)
    o=Part("FreightBoat")
    def loft(t,k,s,skin=0):
        breadth=.907*max(.001,1-abs(t+.086)**(1.89 if t>-.09 else 3.7))**.646
        if t>.833:breadth=.16*(.927-t)/.094
        breadth=max(.027,breadth)
        flare=.327+.785*k**.574
        keel=.091+.334*abs(t)**2.3
        angle=.113*sin(2.631*t)+.084
        v=V((s*max(.012,breadth*flare-skin),t*3.426,keel+.79*k+.097*k*k))
        return V((v.x+v.z*angle,v.y,v.z-angle*v.x))
    n=26
    stations=[-.976+(j/n)*1.896 for j in range(n+1)]
    def edge(t,k,s):return loft(t,k,s)
    for s in sides():
        for j in range(8):
            h0=j*.125
            mat=pick(spar) if j<6 else 'oldgreen' if j==6 else 'cinderred'
            for k,t in enumerate(stations[1:]):
                a=stations[k]
                if s>0 and j in (4,5) and k in (10,11):continue
                line=[edge(a,h0,s),edge(t,h0,s),edge(t,h0+.128,s),edge(a,h0+.128,s)]
                o.poly(line,mat,(0,t*3.426,.719))
                inner=[loft(a,h0,s,.027),loft(t,h0,s,.027),loft(t,h0+.126,s,.027),loft(a,h0+.126,s,.027)]
                o.poly(inner,'ashpole',(s*2,t*3.426,.271))
                if (j+k)%3==0:o.cyl(edge(t,h0+.059,s),.0087,.021,'bracket',X,6)
            plated_tube(o,[edge(t,h0,s) for t in stations],.011,'wetsill',4)
        plated_tube(o,[edge(t,1,s) for t in stations],.039,'splinter',7)
        for k,t in enumerate(stations[1:-1:2]):
            rib=[loft(t,j/8,s,.063) for j in range(9)]
            plated_tube(o,rib,.037,'trun',5)
            timbers(o,rib[0],(.048,t*3.426,rib[0].z+.041),.073,'trun')
    for a,b in zip(stations,stations[1:]):
        o.poly([edge(a,0,-1),edge(a,0,1),edge(b,0,1),edge(b,0,-1)],'wetspar')
        timbers(o,edge(a,0,-1),edge(b,0,-1),.094,'wetspar')
    for t in stations[0],stations[-1]:
        for j in range(8):
            pts=[edge(t,j/8,-1),edge(t,j/8,1),edge(t,(j+1)/8,1),edge(t,(j+1)/8,-1)]
            o.poly(pts,pick(spar),(0,0,.51))
            o.poly([p-V((0,.035*math.copysign(1,t),0)) for p in pts],'wetspar',(0,5*math.copysign(1,t),.54))
    timbers(o,(0,3.092,.277),(.121,3.246,1.493),.116,'heartpine')
    for t in (-.701,-.265,.298,.62):
        a,b=loft(t,.677,-1,.056),loft(t,.677,1,.056)
        o.bar(a,b,.306,pick(spar),.068)
    for j in range(5):o.box((-.393+j*.199,-.173,.242),(.189,3.296,.051),pick(spar))
    o.rod((-.409,-1.716,.911),(-.183,2.137,.871),.042,'splinter',9)
    o.box((-.192,1.987,.877),(.137,.703,.051),'ashpole',.019,(-1,0,-3))
    for x in (-.521,.591):
        for y in (-1.45,.96):
            o.cyl((x,y,.097),.149,.979,'wetspar',X,9)
            o.box((x*.826,y,-.022),(.57,.39,.393),'wetsill',.04)
    mooring(o,.136,-.931,.693,.236)
    slack(o,(.071,3.169,1.32),(-.735,3.697,.176),.276,.02,'twine')
    o.cyl((-.743,3.683,.02),.062,.764,'heartpine',Z,9)
river_scow()

def flange(o,center,axis,radius=.33,thickness=.081,n=12,colour='rustiron'):
    o.cyl(center,radius,thickness,colour,axis,22,.008)
    axis=V(axis).normalized()
    basis=axis.to_track_quat('Z','Y')
    for j in range(n):
        a=2*pi*j/n
        p=V(center)+basis@V((.843*radius*cos(a),.843*radius*sin(a),0))
        o.cyl(p,radius*.063,thickness+.043,'bracket',axis,6)

def monitor():
    """Heron Flats. Riveted supply line, ball joint, steering bar and
    the converging mint-green barrel of an abandoned hydraulic monitor."""
    random.seed(1482)
    o=Part("WaterGiant")
    for s in sides():
        o.box((s*.843,0,.054),(.341,4.382,.374),'wetsill')
    for k in range(12):
        o.box((.029*sin(k),-1.941+.36*k,.267),(2.58+R(-.12,.08),.347,.203),pick(spar))
    for s in sides():
        for y in (-1.872,1.846):
            o.cyl((s*1.061,y,-.1),.127,1.268,'wetspar',Z,12)
            o.cyl((s*1.061,y,.43),.132,.061,'bracket',Z,14)
    # The long leg is pinned in the bank. The nozzle points back toward
    # the wash cutting. Gaskets and the two greased trunnions remain visible.
    for i,y in enumerate((-4.29,-2.991,-1.672)):
        o.cyl((-.147,y,.712),.324,1.374,'oldflue' if i!=1 else 'boilertin',Y,26)
        flange(o,(-.147,y-.661,.712),Y,.403,.071,14)
        for k in range(10):
            o.cyl((.095,y-.561+.126*k,.936),.016,.033,'deepoxide',(.716,0,.697),6)
        o.box((-.158,y,.061),(.912,.326,.646),'wetspar')
    o.cyl((-.148,-4.999,.712),.301,.036,'charred',Y,22)
    path=[(-.147,-.985+.482*sin(t*.157),1.193-.481*cos(t*.157)) for t in range(11)]
    plated_tube(o,path,.317,'rustiron',15)
    flange(o,(-.147,-.991,.712),Y,.406)
    flange(o,(-.147,-.503,1.192),Z,.409,.117,16)
    flange(o,(-.147,-.503,1.299),Z,.388,.084,14,'verdigris')
    capsule(o,(-.147,-.503,1.516),(.429,.425,.419),'oldgreen',21,steps=10)
    c=V((-.147,-.482,1.582))
    axis=V((0,.978,.204)).normalized()
    o.lathe(c,[(-.22,.327),(.34,.353),(.397,.369),(.458,.336),(.874,.318),(2.519,.153),
                (2.621,.166),(2.73,.138),(3.031,.094),(3.05,.094),(3.05,.066),(2.873,.057)],
            ['oldgreen','bracket','rustiron','verdigris','verdigris','oldgreen','greasepot',
             'bronze','bracket','bracket','charred'],axis,24,False)
    o.cyl(c+axis*2.876,.065,.016,'charred',axis,19)
    for at,r in ((.41,.421),(.907,.379),(2.57,.216)):flange(o,c+axis*at,axis,r,.074,14)
    for s in sides():
        o.cyl(c+V((s*.407,0,0)),.154,.271,'bracket',X,18,.018)
        o.cyl(c+V((s*.554,0,0)),.122,.051,'oldflue',X,8)
        a=c+V((s*.462,0,-.111))
        timbers(o,a,c+V((s*.257,-1.762,-.473)),.084,'rustiron',.112)
        timbers(o,(-.147+s*.598,-1.173,.393),(-.147+s*.413,-.503,1.569),.115,'verdigris')
        timbers(o,(-.147+s*.563,.29,.376),(-.147+s*.413,-.503,1.566),.123,'bracket')
        o.cyl((-.147+s*.551,-.426,.406),.119,.134,'rustiron',Z,8)
    o.cyl((-.147,-2.268,1.123),.077,1.139,'wetspar',X,10)
    for s in sides():o.cyl((-.147+s*.537,-2.266,1.123),.082,.062,'bracket',X,10)
    o.box((-.155,.514,.416),(1.012,.871,.079),'oldgreen')
    mooring(o,.38,1.488,.368,.312)
    # Hose clips still attached to the skids.
    plated_tube(o,[(.8,-1.817,.367),(.966,-1.207,.431),(1.152,-.563,.421),
                    (1.197,.787,.436),(.753,1.398,.416),(.67,1.131,.423)],.043,'coalblack',8)
    for p in ((1.152,-.563,.42),(.922,-1.232,.428),(.687,1.127,.432)):o.cyl(p,.061,.085,'zincgrey',Y,9)
monitor()

def spool(o,center,r,l,n=15):
    x,y,z=center
    o.cyl(center,r,l,'bracket',X,24)
    o.cyl(center,r*.214,l*1.53,'drill',X,12)
    for s in sides():
        flange(o,(x+s*l*.5,y,z),X,r*1.341,.073,11,'deepoxide')
        o.cyl((x+s*l*.636,y,z),r*.361,.184,'rustiron',X,10)
    for j in range(n):
        t=(j+.5)/n-.5
        o.cyl((x+l*.94*t,y,z),r*R(1.013,1.074),l*.818/n,'wire',X,20,.008)

def counterweight():
    """A cable hoist on a log skid, with a riveted upright boiler.
    The broken haul line has been wound back onto the upper drum."""
    random.seed(7171)
    o=Part("SkidHoist")
    for s in sides():
        x=s*1.069
        o.cyl((x,0,.196),.287,5.46,'firrib',Y,14)
        for y in (-2.226,2.222):
            o.cyl((x,y,.196),.303,.24,'rustiron',Y,14)
            o.cyl((x,y*1.224,.196),.238,.061,'splinter',Y,12)
            o.cyl((x,y,.42),.053,.252,'bracket',Z,8)
        o.box((x,0,.601),(.237,4.691,.233),'wetsill')
    for j in range(12):o.box((0,-2.093+.389*j,.498),(2.694,.346,.159),pick(spar))
    # Cast-iron grate, shell seams, riser and spark catcher.
    a,b=-.012,-1.051
    o.lathe((a,b,0),[(.519,.941),(.824,.961),(1.442,.91),(1.612,.762),(3.372,.761),
        (3.419,.823),(3.548,.832),(3.638,.762),(3.67,.427)],
        ['deepoxide','oldflue','rustiron','boilertin','bracket','deepoxide','oldflue','bracket'],Z,24)
    o.lathe((a,b,0),[(3.574,.331),(3.741,.287),(4.977,.229),(5.063,.247),(5.737,.439),(5.798,.429),
        (5.821,.37),(5.512,.321)],['deepoxide','oldflue','bracket','oldflue','bracket','bracket','charred'],Z,19,False)
    o.cyl((a,b,5.52),.333,.016,'coalblack',Z,19)
    for z,r in ((.874,.958),(1.296,.938),(1.921,.764),(2.74,.763),(3.424,.812)):
        o.cyl((a,b,z),r+.013,.093,'deepoxide',Z,28)
        for k in range(21):
            phase=2*pi*k/21
            n=V((cos(phase),sin(phase),0))
            o.cyl(V((a,b,z))+n*(r+.019),.026,.03,'bracket',n,7)
    o.box((-.022,-1.983,1.049),(.667,.103,.542),'bluegrease',.051)
    for j in range(7):o.box((-.243+j*.077,-2.05,.977),(.037,.043,.21),'deepoxide')
    o.cyl((.318,-2.067,1.203),.038,.291,'bracket',X,9)
    for s in sides():
        plated_tube(o,[(s*.497,-1.088,3.551),(s*.503,-1.081,3.916),(s*.863,-.697,3.836),
            (s*1.024,-.21,3.223),(s*1.036,.056,1.467),(s*1.036,.671,1.363)],.049,'firebrick',8)
        for y in (.786,1.754):
            timbers(o,(s*.986,y-.321,.681),(s*.984,y+.062,1.688),.154,'bracket')
            timbers(o,(s*.983,y+.511,.648),(s*.984,y+.062,1.688),.157,'bracket')
        for z in (1.164,1.53):
            o.box((s*.972,1.319,z),(.204,1.671,.137),'rustiron')
        o.cyl((s*.863,.389,.92),.226,.743,'oldgreen',Y,17,.016)
        flange(o,(s*.863,.742,.92),Y,.24,.061,8)
    spool(o,(0,.868,1.395),.337,1.512,19)
    spool(o,(0,1.847,1.391),.308,1.489,19)
    wheel_spokes(o,(-1.185,1.835,1.388),.743,.191,'x','rustiron',31)
    wheel_spokes(o,(1.178,.865,1.379),.631,.169,'x','oxideplate',23)
    for s in sides():
        big=V((s*1.26,2.059,.415))
        upper=V((s*.237,1.48,4.861))
        o.rod(big,upper,.114,'ashpole',10)
        o.rod(upper-V((0,0,.19)),upper+V((0,0,.093)),.133,'rustiron',12)
        slack(o,upper,(s*1.083,-2.184,.561),.148,.02)
    o.cyl((0,1.505,4.672),.094,.943,'bracket',X,10)
    wheel_spokes(o,(0,1.505,4.672),.286,.094)
    slack(o,(-.194,1.111,1.631),(-.04,1.22,4.684),.016,.024)
    slack(o,(0,1.791,4.681),(.295,2.129,1.621),.059,.021)
    for z in (1.863,1.904,1.953):
        o.cyl((.911,-.85,z),.055,.24,'patina',X,8)
    o.cyl((-.822,-.773,2.321),.148,.227,'rustiron',X,18)
    o.cyl((-.94,-.773,2.321),.131,.027,'gaugewhite',X,18)
    o.bar((-.965,-.773,2.321),(-.965,-.689,2.374),.011,'charred')
counterweight()

def triangulation():
    """Larkspur. A sighting mark above the former tree line with
    a smaller instrument platform isolated from the lookout deck."""
    random.seed(7983)
    o=Part("SignalTower")
    def corners(z,layer=0):
        t=1.938-.178*z-layer
        return [V((x*t,y*t,z)) for x,y in [(-1,-1),(-1,1),(1,1),(1,-1)]]
    for j in range(4):
        a=corners(-1.074)[j];b=corners(6.721)[j]
        o.rod(a,b,.119,'ashpole',10)
        o.cyl(corners(.129)[j],.223,.472,'wetspar',Z,9)
        o.cyl(corners(.219)[j],.238,.094,'bracket',Z,9)
    for z in (.37,2.221,4.316,6.173):
        near=corners(z)
        for i in range(4):
            a,b=near[i],near[(i+1)%4]
            timbers(o,a,b,.169,'firrib',.143)
            n=V(((a.x+b.x)*.5,(a.y+b.y)*.5,0)).normalized()
            shackle(o,a+n*.097,n)
            if z<6:
                far=corners(z+1.909)
                timbers(o,a+n*.069,far[(i+1)%4]+n*.092,.109)
                timbers(o,b-n*.083,far[i]-n*.096,.106)
    for s in sides():
        a=V((s*.297,2.373,0));b=V((s*.297,1.682,6.564))
        timbers(o,a,b,.074,'wetspar')
    for j in range(22):
        z=.29*j+.21
        o.cyl((0,2.374-.106*z,z),.028,.711,'timbergrey',X,8)
    for j in range(12):
        v=-1.333+.243*j
        o.box((0,v,6.341),(2.843,.235,.157),pick(spar))
    for s in sides():
        handrail(o,(s*1.327,-1.326,6.408),(s*1.327,1.332,6.408),n=2)
        handrail(o,(s*.383,1.352,6.408),(s*1.327,1.352,6.408),n=1)
        handrail(o,(0,-1.32,6.408),(s*1.327,-1.32,6.408),n=1)
        timbers(o,(s*1.21,0,6.206),(0,0,8.571),.043,'wire')
    o.cyl((0,0,4.941),.087,10.487,'timbergrey',Z,12)
    o.cyl((0,0,10.286),.055,.527,'alloy',Z,10)
    for j in range(4):
        z=9.071+j*.337
        c='cinderred' if j in (0,3) else 'gaugewhite'
        o.box((0,0,z),(1.645,.059,.335),c)
        o.box((0,0,z),(.061,1.624,.331),c)
    for s in sides():
        o.box((.019,s*.042,9.574),(.39,.043,1.362),'coalblack')
        o.box((s*.047,-.021,9.578),(.032,.414,1.361),'coalblack')
    o.box((0,1.578,3.153),(1.547,.117,.36),'greeniron')
    stencil(o,(0,1.645,3.153),(-1,0,0),Z,'LARK  6',.217,'chalkpaint')
    for s in sides():timbers(o,(s*.64,1.594,3.259),(s*1.332,1.329,3.218),.061)
triangulation()

def ladder_line():
    """Cold Iron. A length of discarded bucket ladder including two
    sprockets, the chain pins and individual sand-catching lips."""
    random.seed(5597)
    o=Part("DigLadder")
    r=.81;length=5.341
    center=V((0,0,1.278))
    turn=Euler((-.058,-.13,-.061)).to_matrix()
    def point(x,y,z):return center+turn@V((x,y,z))
    for j in range(3):
        for y in (-.363,.337):
            h=.119+.128*j
            o.box((.014,y,h),(7.36,.366,.226),pick(spar),0,(0,-1.33*j,-1.6))
    for x in (-1.984,1.624):
        for y in (-.562,.562):o.box((x,y,.587),(.619,.319,1.521 if x>0 else 1.097),'wetspar',.02)
    for s in sides():
        h=.6*s
        for z in (-.367,.367):
            timbers(o,point(-length*.5,h,z),point(length*.5,h,z),.176,'rustiron',.138)
        for k in range(6):
            x=(k-3)*length/6
            timbers(o,point(x,h,-.364),point(x+length/6,h,.369),.102,'oldflue')
            timbers(o,point(x,h,.827*(-.5)),point(x,h,.366),.081,'drill')
        o.rod(point(s*length*.5,-1.09,0),point(s*length*.5,1.09,0),.16,'drill',16)
        for side in sides():
            c=point(s*length*.5,side*.271,0)
            o.cyl(c,.668,.111,'deepoxide',turn@V(Y),22)
            o.cyl(c,.233,.318,'rustiron',turn@V(Y),16)
            for j in range(11):
                a=j*2*pi/11
                radial=V((cos(a),0,sin(a)))
                mat=turn@Euler((0,-a,0)).to_matrix()
                o.box(c+turn@radial*.697,(.111,.095,.156),'bracket',0,mat)
    circumference=2*length+2*pi*r
    def link(t):
        t=t%circumference
        if t<length:return t-length*.5,r,0
        if t<length+r*pi:
            a=(t-length)/r
            return length*.5+sin(a)*r,cos(a)*r,a
        if t<2*length+r*pi:
            return length*.5-(t-length-r*pi),-r,pi
        a=(t-2*length-r*pi)/r
        return -length*.5-sin(a)*r,-cos(a)*r,pi+a
    for j in range(19):
        d=circumference*j/19
        x,z,a=link(d)
        bx,bz,_=link(d+circumference/19)
        p,q=point(x,0,z),point(bx,0,bz)
        for s in sides():
            offset=turn@V((0,s*(.366 if j%2 else .288),0))
            timbers(o,p+offset,q+offset,.093,pick(('rustiron','deepoxide')),.147)
        o.cyl(p,.098,.994,'oldflue',turn@V(Y),10)
        for s in sides():o.cyl(p+turn@V((0,.509*s,0)),.153,.071,'bracket',turn@V(Y),10)
        if j in (4,13):continue
        rot=turn@Euler((0,a,0)).to_matrix()
        c=p+(q-p)*.331
        def at(x,y,z):return c+rot@V((x,y,z))
        # Curved back plate with triangular cheek pieces and a turned lip.
        profile=[(-.274,.039),(-.193,.297),(-.093,.409),(.108,.429),(.364,.301)]
        col=pick(('rustiron','deepoxide','oxideplate','oldflue','boilertin'))
        for s in sides():
            o.poly([at(x,s*.493,z) for x,z in profile]+[at(.244,s*.493,.082)],col,at(0,0,.2))
            for k in range(4):
                x,z=profile[k];px,pz=profile[k+1]
                timbers(o,at(x,s*.496,z),at(px,s*.496,pz),.041,'bracket')
        for (x,z),(px,pz) in zip(profile,profile[1:]):
            corners=[at(x,-.508,z),at(px,-.508,pz),at(px,.508,pz),at(x,.508,z)]
            o.poly(corners,col,at(.05,0,.067))
            o.poly([p-rot@V((0,0,.023)) for p in corners], 'deepoxide',at(.05,0,.71))
        timbers(o,at(.361,-.532,.307),at(.361,.532,.307),.069,'drill',.091)
        for y in (-.394,-.241,-.089,.076,.235,.392):
            o.box(at(.405,y,.319),(.128,.082,.068),'drill',0,rot)
ladder_line()

def stave_tank():
    """Warden Gate. Sawn conical tank, individual staves and binding rods
    standing on the flared sill of a gravity-feed pressure tower."""
    random.seed(9931)
    o=Part("Penstock")
    for k in range(6):
        a=2*pi*k/6
        def loc(z,corner=0):
            r=2.241-z*.119
            return V((cos(a+corner)*r,sin(a+corner)*r,z))
        o.cyl(loc(.137),.36,1.32,'gneiss',Z,9)
        timbers(o,loc(.211),loc(4.394),.285)
        for h in (.417,2.19,4.177):
            timbers(o,loc(h),loc(h,pi/3),.181)
            shackle(o,loc(h)+V((.153*cos(a),.153*sin(a),0)),(cos(a),sin(a),0),.078)
        for z in (.386,2.268):
            timbers(o,loc(z),loc(z+1.798,pi/3),.141)
            timbers(o,loc(z+.122,pi/3),loc(z+1.856),.102,'wetspar')
    for x in (-1.759,-.833,0,.863,1.769):
        o.box((x,0,4.267),(.277,4.312,.314),'wetspar')
    for j in range(22):
        o.box((0,-2.147+j*.202,4.48),(4.828,.195,.138),pick(spar))
    n=68
    for j in range(n):
        a=2*pi*j/n
        width=2*pi*1.886/n
        o.box((1.889*cos(a),1.889*sin(a),5.944),(.102,width*.993,R(2.919,2.982)),
              pick(('heartpine','wetspar','ashpole','trun','timbergrey')),0,(0,0,360*j/n))
    o.cyl((0,0,6.072),1.869,2.539,'fumed',Z,48)
    for z in (4.681,4.917,5.389,6.036,6.716,7.212):
        o.cyl((0,0,z),1.951,.071,'deepoxide',Z,55)
        for s in sides():
            o.box((s*.092,1.959,z),(.076,.166,.138),'bracket')
            o.cyl((s*.139,2.012,z),.021,.25,'drill',X,7)
    o.lathe((0,0,0),[(7.351,2.088),(7.416,2.083),(8.147,.238),(8.226,.246),(8.352,.226)],
            ['deepoxide','zincgrey','boilertin','bracket'],Z,29)
    for j in range(24):
        a=2*pi*j/24
        o.rod((.214*cos(a),.214*sin(a),8.158),(2.07*cos(a),2.07*sin(a),7.431),.022,pick(tin),5)
    steps_up(o,1.208,2.288,.153,4.603,.57,15)
    for y in (-2.173,2.173):handrail(o,(-2.29,y,4.511),(.787,y,4.511),n=3)
    for s in sides():handrail(o,(s*2.279,-2.171,4.505),(s*2.279,2.162,4.505),n=3)
    line=[(0,.041,4.491),(0,.041,1.267),(0,.186,.917),(0,.411,.811),(0,2.711,.811)]
    plated_tube(o,line,.269,'oldflue',16)
    for z in (1.481,2.948,4.016):flange(o,(0,.043,z),Z,.358,.064)
    for y in (.792,1.92,2.729):flange(o,(0,y,.811),Y,.361,.092)
    o.cyl((0,2.763,.811),.234,.009,'charred',Y,16)
    o.cyl((0,1.533,1.214),.054,.931,'bracket',Z,12)
    o.cyl((0,1.533,.874),.287,.491,'oldgreen',Y,16)
    o.lathe((0,1.533,1.663),[(-.023,.284),(-.023,.333),(.022,.333),(.022,.284),(-.023,.284)],'rustiron',Z,23,False)
    for k in range(4):
        a=k*pi/4
        o.cyl((0,1.533,1.662),.016,.627,'deepoxide',(cos(a),sin(a),0),6)
stave_tank()

def railway(o,length):
    """Narrow iron rails with splice plates and unevenly split ties."""
    count=math.ceil(length/.531)
    for j in range(count):
        x=(j+.5-count/2)*length/count
        if j==count-3:continue
        o.box((x,R(-.074,.077),.079),(.168,R(1.18,1.383),.149),pick(spar),0,(0,0,R(-6.63,4.5)))
        for s in sides():
            o.cyl((x,.458*s,.153),.026,.076,'deepoxide',Z,7)
    for s in sides():
        y=.381*s
        for z,w,h,mat in ((.16,.139,.028,'deepoxide'),(.224,.046,.111,'rustiron'),(.282,.084,.038,'bracket')):
            o.box((0,y,z),(length,w,h),mat)
        for x in (-2.68,.343,3.286):
            if abs(x)>length*.47:continue
            o.box((x,y+s*.032,.219),(.572,.032,.098),'deepoxide')
            for j in range(4):
                o.cyl((x-.218+j*.14,y+s*.054,.219),.027,.034,'bracket',Y,6)

def tip_skip(o,x,angle,skin,top=False):
    # The rounded base of the little side-tipping tub sits on the pin
    # through both standards. Its latch is on the aisle side.
    for s in sides():
        o.box((x,s*.397,.691),(2.229,.132,.131),'bracket')
        o.box((x+s*1.136,0,.669),(.146,1.109,.21),'wetspar')
        o.cyl((x+s*1.241,0,.669),.125,.146,'deepoxide',X,11)
        a=x+s*.633
        o.cyl((a,0,.496),.071,1.171,'drill',Y,11)
        for side in sides():
            o.lathe((a,side*.379,.494),[(-.089,.081),(-.071,.211),(-.052,.222),(-.041,.194),
                (.044,.194),(.058,.179),(.07,.121),(.075,.061)],'deepoxide',(0,side,0),17)
            o.cyl((a,side*.502,.513),.098,.13,'bracket',Y,11)
            timbers(o,(x+s*.916,.032*side,1.133),(x+s*.916,.431*side,.687),.087,'deepoxide')
    axis=Euler((rad(angle),0,0)).to_matrix()
    center=V((x,0,1.126))
    def q(x,y,z):return center+axis@V((x,y,z))
    profile=[(-.633,.642),(-.271,-.197),(-.173,-.302),(0,-.336),(.177,-.296),(.276,-.202),(.642,.639)]
    for k,((y1,z1),(y2,z2)) in enumerate(zip(profile,profile[1:])):
        block=[q(-.856,y1,z1),q(.856,y1,z1),q(.856,y2,z2),q(-.856,y2,z2)]
        o.poly(block,skin,q(0,0,.26))
        inset=[p.lerp(q(0,0,.183),.042) for p in block]
        o.poly(inset,'deepoxide',q(0,y1*2,z1*2-.682))
        for s in sides():
            timbers(o,q(s*.831,y1,z1),q(s*.831,y2,z2),.048,'bracket')
    for s in sides():
        pts=[q(s*.856,y,z) for y,z in profile]
        o.poly(pts,skin,center)
        o.poly([p+V((-s*.024,0,0)) for p in pts],'rustiron',q(s*2,0,0))
        timbers(o,q(s*.856,-.643,.628),q(s*.856,.643,.628),.06,'deepoxide')
        timbers(o,q(-.901,s*.639,.636),q(.901,s*.639,.636),.059,'bracket')
        o.cyl(q(s*.911,0,0),.108,.201,'rustiron',X,12)
        o.cyl(q(s*1.025,0,0),.068,.067,'drill',X,7)
        for j in range(3):
            for d in sides():
                o.cyl(q(s*.714,d*(.348+.113*j),-.009+.26*j),.024,.052,'bracket',axis@V((0,d,-.4)),7)
    if top:
        for k in range(27):
            x0=R(-.613,.614);y0=R(-.429,.412)
            erratic(o,q(x0,y0,.571+.198*(1-abs(y0)*1.83-abs(x0)*.916)),R(.094,.229),
                    R(.14,.225),R(.093,.59),.865,pick(('gneiss','schist','musco','hornfels')),k,True)
    o.cyl((x-.907,.387,.884),.028,.466,'bracket',Z,9)
    o.cyl((x-.907,.387,1.12),.036,.293,'deepoxide',Y,8)

def spur():
    random.seed(3118)
    o=Part("OreTram")
    railway(o,13.181)
    for i,angle in enumerate((0,44,-3)):
        tip_skip(o,-2.943+i*2.717,angle,['oxideplate','rustiron','oldgreen'][i],i==2)
    for s in sides():
        x=s*5.967
        o.box((x,0,.479),(.256,1.36,.293),'wetspar')
        for side in sides():
            timbers(o,(x-.19*s,.372*side,.241),(x+.31*s,.372*side,.92),.093,'deepoxide')
            o.cyl((x,.478*side,.492),.045,.361,'bracket',X,6)
spur()

def closed_portal():
    """Foxfire. A collapsed investigation drift meets a pale cut face.
    The last timbers are lagged and barred. There is no walkable tunnel."""
    random.seed(2519)
    o=Part("SealedDrift")
    for j in range(6):
        y=2.041-1.073*j
        for side in sides():
            timbers(o,(side*1.74,y,-.633),(side*1.414,y,2.914),.314,pick(spar),.318)
            timbers(o,(side*1.479,y,2.041),(side*.794,y,2.836),.163,'wetspar')
            shackle(o,(side*1.473,y+.171,2.671))
        o.box((0,y,2.918),(4.133,.389,.359),pick(spar))
    for s in sides():
        for k in range(13):
            z=.181+.21*k
            x=s*(1.936-z*.11)
            o.box((x,-.693,z),(.073,5.972,.206),pick(spar))
        # Lagged wings carry the loose shoulder of the failed bank.
        a=V((s*1.913,1.898,0))
        b=V((s*3.599,.767,.064))
        for k in range(11):
            v=V((0,0,.039+k*.246))
            timbers(o,a+v,b+v*.601,.22,pick(spar),.263)
        for k in range(3):
            v=a.lerp(b,k*.5)+V((0,.113,0))
            timbers(o,v-V((0,0,.25)),v+V((0,0,2.852-.51*k)),.207,'wetsill')
            shackle(o,v+V((0,.109,1.987-.497*k)))
        for j in range(6):
            y=.189-j*.32
            fault(o,(s*(2.573+.235*j),y,1.077+R(-.61,.4)),(1.887,2.692,R(2.73,4.42)),
                  (R(5,24),-s*R(11,23),s*R(-11,14)),pick(('hornfels','washout','lime')))
        for j in range(18):
            x=s*R(1.831,3.799)
            erratic(o,(x,R(2.012,2.843),.021),R(.147,.397),R(.185,.421),R(-.6,.43),1,'band',j,True)
    for k in range(18):
        o.box((-1.843+.217*k,-.738,3.149),(.213,6.207,.109),pick(spar))
    for j in range(6):
        x=-2.338+.931*j
        fault(o,(x,-.639,3.331+R(.081,.663)),(1.977,3.812,1.793),
              (R(-27,-17),R(-21,19),R(-19,13)),pick(('washout','calcite','lime','pitface')))
    for j in range(33):
        x=R(-2.28,2.14);y=R(.796,1.881)
        erratic(o,(x,y,3.244+R(-.014,.318)),R(.091,.343),R(.137,.506),
                R(-.166,.314),1.029,pick(('washout','calcite','lime')),j,True)
    o.box((.002,-1.776,1.233),(3.261,.31,3.207),'charred')
    for j in range(13):o.box((-1.391+j*.231,-1.589,1.489),(.221,.144,3.055),pick(('wetsill','charred','fumed')))
    for i in range(17):
        x=-1.44+.18*i
        o.cyl((x,1.46,1.356),.023,2.873,'deepoxide',Z,7)
    for z in (.141,.727,1.33,1.967,2.576):o.box((0,1.414,z),(2.97,.078,.083),'rustiron')
    for s in sides():
        timbers(o,(s*1.467,1.573,.223),(-s*1.427,1.573,2.519),.113,'wetspar')
        o.box((s*1.361,1.462,1.38),(.148,.176,2.874),'rustiron')
    o.box((0,1.677,1.442),(1.341,.092,.58),'cinderred')
    stencil(o,(0,1.731,1.469),(-1,0,0),Z,'KEEP OUT',.163,'gaugewhite')
    o.box((0,2.267,2.938),(1.814,.066,.38),'firrib')
    stencil(o,(0,2.306,2.945),(-1,0,0),Z,'FOXFIRE   3',.152,'chalkpaint')
    for j in range(9):
        o.box((0,2.056-.45*j,.039),(1.687,.221,.127),pick(spar))
    for s in sides():
        o.box((.421*s,.186,.149),(.093,4.543,.087),'rustiron')
    plated_tube(o,[(-1.71,-1.667,2.016),(-1.543,.74,2.061),(-1.443,2.45,2.071),
                    (-1.371,2.792,1.824),(-1.369,2.874,.691),(-1.362,3.144,.393),
                    (-1.371,3.693,.364)],.125,'rustiron',11)
closed_portal()

def floating_works():
    """Delta Nine. The spuds pin this retired machine to the pond floor.
    The long axis follows the abandoned distributary. The hoisting rope
    and the return buckets are visible beyond the foredeck."""
    random.seed(99764)
    o=Part("PondDredge")
    def rectangle(z,w,d,clip):
        a=w*.5;b=d*.5
        return [(-a+clip,-b,z),(a-clip,-b,z),(a,-b+clip,z),(a,b-clip,z),
                (a-clip,b,z),(-a+clip,b,z),(-a,b-clip,z),(-a,-b+clip,z)]
    o.loops([rectangle(*shape) for shape in [(-1.117,11.567,4.611,.681),(-.202,12.281,5.406,.73),
        (.561,12.381,5.422,.681),(.639,12.6,5.66,.664),(.781,12.587,5.64,.664)]],
        ['wetsill','barge','rustiron','wetspar'])
    for s in sides():
        for z in (.166,.597):o.box((0,s*2.726,z),(11.156,.079,.104),'wetsill')
        for j in range(36):
            x=-5.306+.31*j
            o.cyl((x,2.728*s,.459),.025,.08,'firebrick',Y,7)
        for j in range(5):o.box((0,s*(1.884+j*.211),.809),(11.284,.201,.068),pick(spar))
        handrail(o,(-5.353,s*2.688,.842),(5.29,s*2.688,.842),.94,.067,8)
        for x in (-5.401,5.401):
            o.cyl((x,s*2.112,.998),.119,.386,'deepoxide',Z,11)
            o.cyl((x,s*2.111,1.203),.154,.058,'bracket',Z,12)
    # Lap siding on the screen room and hipped winch house.
    for x,z,w,d,h in [(-.226,.848,7.834,3.441,3.147),(1.957,3.937,2.939,3.271,2.418)]:
        o.box((x,0,z+.5*h),(w-.089,d-.069,h),'oldgreen')
        for s in sides():
            for j in range(math.ceil(h/.218)):
                y=z+.112+.218*j
                panel=pick(('delam','weathered','zincgrey','patchtin','enamel','timbergrey'))
                o.box((x,d*.5*s,y),(w,.065,.22),panel,0,(s*5,0,0))
                o.box((x+s*w*.5,0,y),(.067,d,.22),panel,0,(0,-s*5,0))
            for t in sides():
                o.box((x+w*.5*s,t*d*.5,z+h*.5),(.153,.153,h+.044),'oldgreen')
            for j in range(4 if w>4 else 2):
                u=x+((j+.5)/(4 if w>4 else 2)-.5)*w
                sash(o,(u,s*(d*.5+.033),z+h*.594),1.224 if w>4 else .862,.923,
                     0 if s>0 else 2,'timbergrey',2,True)
            sash(o,(x+s*(w*.5+.043),-.31,z+h*.594),1.41,.895,1 if s>0 else -1,'oldgreen',3,True)
        o.box((x,0,z+h+.094),(w+.443,d+.434,.159),'rustiron')
        for side in sides():o.box((x,side*(d*.5+.209),z+h+.166),(w+.482,.093,.165),'verdigris')
    for s in sides():
        y=s*1.917
        o.box((-.423,y,3.587),(4.768,.123,.543),'oldgreen')
        stencil(o,(-.423,y+s*.073,3.58),(-s,0,0),Z,'GANNET   09',.314,'chalkpaint')
        # Shear legs, sheave and the open end of the digging ladder.
        timbers(o,(4.446,s*1.613,.789),(6.518,s*.292,7.61),.216,'rustiron',.233)
        timbers(o,(5.834,s*1.387,.794),(6.406,s*.292,7.398),.172,'bracket')
        timbers(o,(4.422,s*1.568,1.298),(5.906,s*.766,4.791),.094,'drill')
        slack(o,(6.411,s*.39,7.491),(-4.946,s*1.643,.923),.532,.028)
        timbers(o,(4.526,s*.742,2.678),(9.824,s*.746,-.231),.193,'rustiron',.201)
        timbers(o,(4.446,s*.742,1.774),(8.673,s*.746,-.532),.174,'bracket')
        for j in range(6):
            a=V((4.59+.814*j,s*.747,2.628-j*.445))
            if j<5:timbers(o,a,a+V((.41,0,-1.068)),.09,'deepoxide')
        timbers(o,(-5.519,s*1.344,1.006),(-6.572,s*.921,7.622),.198,'wetspar')
        o.cyl((-5.738,s*1.628,3.237),.18,8.313,'bracket',Z,12)
        for y in (2.26,5.633):timbers(o,(-5.746,s*1.617,y),(-6.25,s*.97,y-.236),.213,'rustiron')
        timbers(o,(-3.16,s*.713,2.702),(-9.129,s*.713,4.863),.121,'rustiron')
        timbers(o,(-3.44,s*.711,2.074),(-9.383,s*.713,4.344),.128,'bracket')
        for j in range(7):
            a=V((-3.817-.802*j,s*.71,2.221+.301*j))
            timbers(o,a,a+V((-.455,0,.842)),.069,'oldflue')
        slack(o,(-6.531,s*.923,7.522),(-9.177,s*.698,4.868),.158,.023)
    o.cyl((6.447,0,7.493),.099,.969,'bracket',Y,12)
    wheel_spokes(o,(6.439,0,7.494),.361,.164,'y')
    o.cyl((-9.232,0,4.668),.266,1.639,'deepoxide',Y,15)
    for j in range(7):
        x=4.706+j*.812
        z=2.602-.446*j
        o.cyl((x,0,z),.091,1.78,'drill',Y,11)
        o.box((x,0,z+.284),(.581,1.247,.454),'oldflue',.062,(0,29,0))
        o.box((x+.011,0,z+.43),(.61,1.279,.119),'bracket',.018,(0,29,0))
        o.cyl((x,-.839,z),.113,.154,'bracket',Y,8)
        o.cyl((-4.24-.813*j,0,2.742+.307*j),.093,1.56,'wetspar',Y,9)
    slack(o,(6.342,.087,7.687),(9.207,.269,.687),.058,.027)
    slack(o,(6.581,.083,7.676),(6.067,.067,1.578),.067,.024)
    # Roof vents and the short engine exhaust.
    o.cyl((-2.211,0,5.361),.263,2.788,'oldflue',Z,19)
    o.cyl((-2.211,0,6.67),.296,.079,'bracket',Z,18)
    o.cyl((-2.211,0,6.754),.234,.011,'soot',Z,18)
    for y in (-.867,.867):
        o.cyl((-.762,y,4.366),.223,.441,'zincgrey',Z,13)
        o.cyl((-.762,y,4.586),.325,.151,'oldgreen',Z,13,0,.086)
    steps_up(o,-4.459,1.584,.84,4.231,.488,11)
floating_works()

def ditch():
    """Raven Stair. Four cribbed bents support a gravity flume. Its lower
    race stops in midair where the next span washed out."""
    random.seed(4310)
    o=Part("BoxFlume")
    def h(x):return 5.796-.095*x
    for j in range(4):
        x=-6.417+j*4.278
        z=h(x)
        for s in sides():
            start=(x,s*1.436,-.467)
            end=(x,s*.831,z-.116)
            o.box((x,s*1.391,.166),(.646,.598,.942),'gneiss')
            timbers(o,start,end,.216)
            timbers(o,(x+.11,s*1.271,1.263),(x+.11,-s*.871,z-.602),.131,'firrib')
            for height in (.798,2.864,z-.431):
                y=1.436-.605*(height+.467)/(z+.361)
                shackle(o,(x+.122,s*y,height),X)
            if j<3:
                dx=4.278
                timbers(o,(x,s*1.25,1.141),(x+dx,s*.87,h(x+dx)-.337),.141)
                if j!=2:timbers(o,(x,s*.954,z-.563),(x+dx,s*1.124,1.168),.127)
                timbers(o,(x,s*1.148,2.944),(x+dx,s*1.181,2.911),.143)
        o.box((x,0,z-.345),(.319,3.291,.274),'heartpine')
        o.box((x,0,.793),(.169,3.34,.149),'trun')
    for k in range(6):
        y=-.529+k*.212
        a,b=-8.532+R(-.112,.091),8.277+R(-.774,.211)
        timbers(o,(a,y,h(a)),(b,y,h(b)),.193,'wetspar',.079)
    for s in sides():
        for k in range(5):
            a=-8.492+R(-.131,.197)
            b=7.926+R(-.97,1.211)
            p=.124+.193*k
            for j in range(3):
                x=a+(b-a)*j/3
                y=x+(b-a)/3
                if s==1 and k==4 and j==2:continue
                timbers(o,(x,s*.593,h(x)+p),(y,s*.593,h(y)+p),.077,pick(spar),.193)
        for j in range(2):
            x=-8.329+8.51*j
            b=x+8.46
            timbers(o,(x,s*.684,h(x)-.15),(b,s*.684,h(b)-.15),.226,'firrib',.238)
        for j in range(20):
            x=-8.142+j*.811
            a=h(x)
            timbers(o,(x,s*.681,a-.139),(x,s*.684,a+.991),.127)
            shackle(o,(x,s*.754,a-.118),(0,s,0),.049)
            if s<0:
                o.box((x,0,a-.04),(.116,1.883,.124),pick(spar))
                if j%2==0:o.box((x,0,a+.992),(.129,1.593,.102),'wetspar')
            if j<18 and j%2==0:
                timbers(o,(x,s*1.538,a-.26),(x,s*.863,a+.437),.096)
    for k in range(3):
        y=.894+.214*k
        timbers(o,(-7.273,y,h(-7.273)),(5.91,y,h(5.91)),.206,'ashpole',.086)
    handrail(o,(-6.721,1.461,h(-6.721)),(5.595,1.461,h(5.595)),.991,.063,7)
    steps_up(o,-6.728,1.616,.447,6.557,.554,21)

ditch()

def synoptic():
    """Juniper Pass. Wind cups, a separate vane and a shielded thermometer
    on an instrument mast. The cabinet is fed from the tilted panel."""
    random.seed(8437)
    o=Part("WeatherStation")
    for j in range(3):
        x=1.663+j*.099
        o.box((x,-.319,.092),(.099,1.891,.308),'wetspar')
    o.box((0,0,.096),(1.277,1.239,.487),'gneiss')
    for j in range(5):
        a=.246+1.241*j
        o.cyl((0,0,a+.628),.117-j*.011,1.287,'gaugewhite' if j%2==0 else 'cinderred',Z,14)
        flange(o,(0,0,a+.128),Z,.181-j*.014,.061,6,'drill')
    o.cyl((0,0,6.712),.049,.927,'drill',Z,10)
    for j in range(3):
        angle=2*pi*j/3
        foot=V((2.515*cos(angle),2.515*sin(angle),.38))
        o.cyl(foot-V((0,0,.351)),.082,.773,'rustiron',Z,7)
        slack(o,(0,0,5.713),foot,.031,.011,'wire')
        o.cyl(foot,.101,.071,'boundary',Z,11)
    for h,w in ((2.374,.989),(5.412,1.873),(6.305,2.792)):
        o.cyl((0,0,h),.037,w,'galv',X,9)
        o.cyl((0,0,h),.148,.114,'bracket',Z,11)
    for j in range(9):
        o.cyl((-.419,0,2.029+.048*j),.167,.028,'gaugewhite',Z,12)
    o.cyl((-.419,0,2.136),.078,.391,'alloy',Z,12)
    for x in (-1.318,1.318):
        o.cyl((x,0,6.464),.034,.424,'bracket',Z,10)
        o.cyl((x,0,6.591),.076,.19,'chalk',Z,12)
    cups=o.child('Cups',(-1.318,0,6.776))
    cups.cyl((0,0,0),.051,.281,'oldgreen',Z,8)
    for k in range(3):
        a=k*2*pi/3
        far=V((.36*cos(a),.36*sin(a),0))
        cups.rod((0,0,0),far,.017,'alloy',7)
        axis=(sin(a),-cos(a),0)
        cups.lathe(far,[(-.093,.022),(-.083,.051),(-.057,.078),(-.027,.094),(.008,.099),
                   (.017,.096),(.015,.082),(-.027,.079),(-.069,.036),(-.072,.013)],
                   ['coalblack']*6+['bracket','bracket','bracket'],axis,11,False)
    vane=o.child('Vane',(1.318,0,6.814))
    vane.cyl((0,0,-.041),.042,.259,'drill',Z,9)
    vane.rod((0,-.516,0),(0,.449,0),.022,'galv',9)
    vane.side(0,.023,[(-.551,-.149),(-.219,-.117),(-.167,.054),(-.583,.143)],'cinderred')
    vane.cyl((0,.387,0),.047,.119,'bracket',Y,11)
    # Flat-plate, hand-built cabinet and winter antenna.
    rot=Euler((rad(-47),0,0)).to_matrix()
    pos=V((1.647,.02,1.401))
    o.cyl((1.647,.02,.648),.112,1.464,'galv',Z,11)
    def solar(d,w,c):o.box(pos+rot@V(d),w,c,0,rot)
    solar((0,0,0),(1.246,.893,.093),'alloy')
    solar((0,0,.041),(1.173,.823,.044),'windowpan')
    for i in range(10):solar((-.567+i*.126,0,.067),(.008,.817,.007),'galv')
    for i in range(7):solar((0,-.393+i*.131,.068),(1.141,.007,.007),'galv')
    o.box((0,.342,1.494),(.765,.443,.931),'zincgrey',.036)
    o.box((0,.576,1.49),(.731,.059,.875),'chalk',.019)
    o.box((0,.612,1.73),(.571,.019,.179),'cinderred')
    stencil(o,(0,.626,1.735),(-1,0,0),Z,'WX 13',.09,'chalkpaint')
    o.box((.294,.621,1.344),(.038,.059,.163),'bracket')
    o.cyl((0,0,7.416),.021,1.212,'galv',Z,8)
    o.cyl((0,0,8.022),.051,.093,'cinderred',Z,9)
    plated_tube(o,[(.211,.371,1.034),(.198,.395,.711),(.776,.219,.293),
                  (1.233,.018,.164),(1.596,.04,.167),(1.594,.061,.669),(1.712,.036,1.32)],.017,'rubber',6)
synoptic()

def aerial():
    """Two fixed bents cross the Narrows. The carry ropes droop toward a
    loaded carrier on one side. A smaller return carrier hangs clear."""
    random.seed(4139)
    o=Part("SkyTram")
    span=14.092
    height=10.638
    for s in sides():
        def node(u,v,z):
            return V((s*span+u*(1.437-.089*z),v*(1.722-.064*z),z))
        for side in sides():
            for end in sides():
                p=node(side,end,.106)
                o.box(p,(.611,.642,1.321),'gneiss')
                a,b=node(side,end,.304),node(side,end,height-.077)
                o.bar(a,b,.229,'rustiron')
                o.bar(a,b,.301,'bracket',.074)
            for z in (.776,3.169,5.615,8.068):
                timbers(o,node(side,-1,z),node(side,1,z),.113,'deepoxide')
                timbers(o,node(-1,side,z),node(1,side,z),.113,'deepoxide')
                for end in sides():
                    timbers(o,node(side,end,z+.064),node(side,-end,z+2.431),.082,'bracket')
                    timbers(o,node(end,side,z+.04),node(-end,side,z+2.424),.079,'rustiron')
                    shackle(o,node(end,side,z)+V((0,side*.116,0)),(0,side,0),.059)
            x=s*span
            o.box((x+side*.624,0,height-.223),(.216,5.398,.316),'rustiron')
            o.box((x+side*.641,0,height-.078),(.342,5.398,.081),'bracket')
            timbers(o,node(1,side,height-1.664),(x+.623,side*2.46,height-.251),.113,'rustiron')
            timbers(o,node(-1,side,height-1.664),(x-.624,side*2.46,height-.251),.113,'rustiron')
            for t in sides():
                wheel_spokes(o,(x+.621*t,side*2.19,height+.101),.28,.134,'y','deepoxide')
            o.cyl((x,side*2.203,height+.013),.084,1.987,'bracket',X,9)
        for x in (-.19,.19):
            timbers(o,node(x,-1,.118),node(x,-1,height-.68),.036,'drill')
        for j in range(33):
            h=.78+j*.296
            o.rod(node(-.201,-1,h),node(.201,-1,h),.021,'drill',8)
        for y in (-2.19,2.19):
            timbers(o,(s*span,y,height+.378),(s*(span+3.899),y,1.01),.041,'wire')
            timbers(o,(s*(span+3.899),y,-.632),(s*(span+3.899),y,1.093),.27,'bracket')
            o.box((s*(span+3.899),y,.287),(.597,.66,.694),'gneiss')
    for s in sides():
        y=s*2.19
        x=-2.273 if s>0 else 7.735
        sag=1.836 if s>0 else 1.397
        def lift(a):return height+.381-sag*(1-(a/span)**2)
        z=lift(x)
        for d in (0,.27):
            plated_tube(o,[(-span+2*span*k/69,y,lift(-span+2*span*k/69)-d)
                for k in range(70)],.046 if d==0 else .021,'wire',7)
        for side in sides():
            a=x+side*.333
            o.cyl((a,y,lift(a)+.116),.157,.181,'rustiron',Y,13)
            timbers(o,(a,y+.117,lift(a)+.132),(x,y+.118,z-.441),.126,'deepoxide',.049)
            timbers(o,(a,y-.117,lift(a)+.132),(x,y-.118,z-.441),.126,'bracket',.049)
            timbers(o,(x,y,z-.391),(x,y+side*.579,z-1.889),.074,'deepoxide',.126)
        o.cyl((x,y,z-.444),.151,.428,'drill',Y,10)
        o.cyl((x,y,z-1.832),.091,1.46,'bracket',Y,10)
        def rim(drop,a,b):
            return [(x+a*i,y+b*j,z+drop) for i,j in ((-1,-1),(1,-1),(1,1),(-1,1))]
        o.loops([rim(-2.407,.379,.289),rim(-2.183,.619,.447),rim(-1.547,.714,.512),
                 rim(-1.466,.757,.552),rim(-1.417,.724,.506),rim(-1.453,.689,.469),rim(-2.321,.321,.241)],
                ['deepoxide','oxideplate','rustiron','deepoxide','bracket','oldflue'])
        for t in sides():
            o.cyl((x,y+t*.559,z-1.837),.176,.126,'bracket',Y,11)
            for q in sides():
                timbers(o,(x+q*.348,y+t*.291,z-2.397),(x+q*.623,y+t*.523,z-1.486),.064,'deepoxide')
        if s>0:
            for j in range(17):
                erratic(o,(x+R(-.548,.513),y+R(-.274,.271),z-1.49),R(.15,.273),.224,
                        R(-.287,.367),.817,pick(('amphibole','gneiss','band')),j,True)
aerial()

def headframe():
    """Crown No. 2. The old hoist floor and twin head sheaves are intact.
    One wall has been stripped, exposing the cage guides and brace rods."""
    random.seed(61932)
    o=Part('CrownHead')
    def joint(i,j,h):
        return V((i*(2.431-.063*h),-.565+j*(2.209-.064*h),h))
    landings=(.573,3.714,6.921,9.964,12.643)
    for i in sides():
        for j in sides():
            p=joint(i,j,.031)
            o.box(p,(.849,.729,1.208),'hornfels')
            o.box(p+V((0,0,.488)),(.697,.659,.283),'gneiss')
            timbers(o,p,joint(i,j,12.62),.364,'heartpine')
            for h in landings:
                q=joint(i,j,h)
                o.box(q,(.413,.412,.172),'deepoxide')
                shackle(o,q+V((0,j*.213,0)),(0,j,0),.094)
                shackle(o,q+V((i*.211,0,0)),(i,0,0),.094)
        for k,h in enumerate(landings):
            a,b=joint(i,1,h),joint(i,-1,h)
            timbers(o,a+V((0,.342,0)),b-V((0,.351,0)),.288,'wetspar',.267)
            a,b=joint(1,i,h),joint(-1,i,h)
            timbers(o,a+V((.332,0,0)),b-V((.315,0,0)),.267,'sapbrown',.299)
            if k==4:continue
            top=landings[k+1]
            for j in sides():
                q=V((i*j*.09,0,0))
                timbers(o,joint(i,j,h+.11)+q,joint(i,-j,top-.11)+q,.159,'trun',.181)
                if k==0 and i>0:continue
                q=V((0,i*j*.084,0))
                timbers(o,joint(j,i,h+.119)+q,joint(-j,i,top-.111)+q,.146,'ashpole',.162)
        timbers(o,(i*1.074,-.078,.22),(i*1.074,-.078,12.6),.165,'firrib')
        timbers(o,(i*1.11,-.146,.22),(i*1.11,-.146,12.6),.08,'bracket')
        for h in landings:
            timbers(o,(i*1.047,-.072,h),joint(i,1,h),.14,'firrib')
        for h in (2.26,9.361,12.602):
            timbers(o,(-1.139,-.14,h),(1.13,-.14,h),.183,'wetspar')
    # The deck includes a steel-capped collar and two iron-bound hatches.
    for j in range(14):
        y=-2.758+j*.34
        o.box((0,y,.668),(5.392,.331,.152),pick(spar))
    for x in sides():
        o.box((x*.593,-.91,.811),(1.166,2.116,.151),'bracket')
        for y in (-1.792,-.179):
            o.box((x*.594,y,.92),(1.331,.145,.065),'deepoxide')
            for k in (.156,.986):shackle(o,(x*k,y,.952),Z,.063)
        for h in (.573,3.748):
            timbers(o,(x*2.441,2.719,h),(x*2.441,1.02,h),.184,'trun')
        timbers(o,(x*2.441,2.674,-.51),(x*2.441,2.674,3.883),.179)
        timbers(o,(x*2.441,2.667,1.08),(x*2.173,1.419,3.675),.168)
    for j in range(9):
        o.box((0,1.172+j*.203,3.889),(5.152,.197,.119),pick(spar))
    handrail(o,(-2.42,2.83,3.93),(1.411,2.83,3.93),1.114,.098,4)
    handrail(o,(-2.42,1.191,3.93),(-2.42,2.83,3.93),1.11,.098,2)
    # Access stairs along the east edge, inclined supports below each stringer.
    for x in (2.314,3.161):
        timbers(o,(x,-2.217,-.353),(x,1.929,3.798),.171,'ashpole')
        handrail(o,(x,-2.117,.026),(x,1.817,3.967),.997,.077,4)
        timbers(o,(x,1.979,-.442),(x,1.979,3.911),.183,'wetspar')
    for j in range(19):o.box((2.739,-1.967+j*.207,.159+j*.207),(.979,.244,.113),pick(spar))
    for j in range(5):o.box((2.767,2.016+j*.188,3.889),(.879,.186,.12),pick(spar))
    handrail(o,(3.167,1.79,3.955),(3.167,2.83,3.955),.979,.077,1)
    handrail(o,(3.167,2.83,3.955),(2.111,2.83,3.955),.981,.077,1)
    # Discharge lip hanging out over the apron. Riveted ore door, guides and chains.
    def mouth(z,hw,a,b):
        return [(-hw,a,z),(hw,a,z),(hw,b,z),(-hw,b,z)]
    o.loops([mouth(4.252,.559,1.62,2.543),mouth(5.672,1.354,-.391,1.764),
             mouth(6.432,1.414,-.514,1.842),mouth(6.47,1.363,-.442,1.813),
             mouth(5.707,1.28,-.32,1.687),mouth(4.669,.737,1.272,2.274)],
             ['rustiron','oldflue','bracket','deepoxide','coalblack'])
    for s in sides():
        for y in (-.397,1.827):
            timbers(o,(s*.564,2.531 if y>0 else 1.62,4.244),(s*1.365,y,5.71),.091,'bracket')
        timbers(o,(s*.386,2.434,4.283),(s*1.958,1.216,6.893),.044,'wire')
        timbers(o,(s*.579,2.522,4.278),(s*.579,2.929,4.033),.139,'deepoxide',.229)
    o.bar((0,2.431,4.276),(0,3.071,4.014),1.174,'rustiron',.079)
    o.box((0,2.512,4.522),(1.19,.097,.586),'oxideplate')
    for j in range(-3,4):shackle(o,(.167*j,2.566,4.334),Y,.062)
    o.box((0,2.895,4.499),(3.172,.061,.651),'firebrick')
    stencil(o,(0,2.929,4.467),(-1,0,0),Z,'CROWN  02',.36,'gaugewhite')
    for s in sides():shackle(o,(1.479*s,2.929,4.497),Y,.071)
    for k in range(3):
        h=landings[k+1]
        steps_up(o,-1.247,-1.744,h,landings[k+2],.467,9)
    for x in (-1.441,1.443):
        timbers(o,(x,-2.331,12.743),(x,1.217,12.743),.33,'firrib',.37)
        timbers(o,(x,-2.161,12.867),(x,1.064,12.867),.456,'bracket',.077)
        for y in (-2.173,1.084):
            timbers(o,(x,y,12.751),(x,y,15.137),.178)
            timbers(o,(x,y,14.883),(x,-.519,15.561),.16,'sapbrown')
            timbers(o,(x,y,14.275),(x,-.585,13.034),.1,'wetspar')
        o.box((x,-.586,13.01),(.65,.731,.211),'deepoxide')
        o.cyl((x,-.584,13.54),.431,.552,'rustiron',X,12)
        o.cyl((x,-.584,13.54),.274,.624,'deepoxide',X,12)
    o.cyl((0,-.584,13.54),.196,3.828,'drill',X,14)
    for x in (-.518,.518):
        wheel_spokes(o,(x,-.584,13.54),1.083,.269,'x','rustiron')
        for i in sides():
            o.lathe((x,-.584,13.54),[(.119*i,1.027),(.133*i,1.113),(.169*i,1.116),(.171*i,1.02)],
                    ['deepoxide','bracket','rustiron'],X,39,False)
        plated_tube(o,[(x,.499,1.107)]+[(x,-.584+cos(pi*i/31)*1.091,13.54+sin(pi*i/31)*1.091)
            for i in range(32)]+[(x,-2.088,.884)],.04,'wire',8)
    # Roof surviving on one slope. Missing sheets let the light reach the sheaves.
    for k in (-1,0,1):
        h=15.532 if not k else 14.773
        timbers(o,(-1.907,-.541+1.731*k,h),(1.917,-.541+1.731*k,h),.167,'firrib')
    for s in sides():
        for j in range(5):
            if s>0 and j==3:continue
            x=(j-2)*.831
            sheet(o,(x,-.553,15.684),(x,-.531+s*1.968,14.835),X,.861,pick(tin),.112,9)
        for j in range(8):
            x=1.681*s
            y=-2.147+j*.412
            if s>0 and 1<j<6:continue
            h=15.448-.433*abs(y+.515)
            timbers(o,(x,y,12.458+R(-.093,.371)),(x,y,h),.086,pick(spar),.406)
    for t in (-2.2,1.167):
        for h in (12.421,14.685):
            timbers(o,(-1.963,t,h),(1.963,t,h),.146,'trun')
        for j in range(13):
            x=-1.842+j*.305
            if t>0 and 1<j<11:continue
            o.box((x,t,13.419),(.294,.095,2.535+R(-.027,.334)),pick(spar))
    timbers(o,(-1.776,1.241,12.619),(1.786,1.241,12.619),.153,'rustiron')
    for j in (-1,0,1):
        o.box((j*.961,1.254,12.145),(.961,.11,.726),'wetspar')
    stencil(o,(0,1.322,12.162),(-1,0,0),Z,'02',.479,'chalkpaint')
headframe()

def negative_case():
    """Weatherproof field station for the photographic survey.
    A lapped lid, hasp and two exposed hinges read at arm's length."""
    o=Part('PlateBox')
    timbers(o,(0,0,-.448),(0,0,1.463),.126,'ashpole')
    for z in (.036,.224):
        o.box((0,0,z),(.138,.139,.097),'rustiron',.009)
        shackle(o,(0,.072,z),Y,.039)
    o.box((0,0,1.157),(.539,.148,.673),'oldgreen',.018)
    o.box((0,.082,1.157),(.522,.065,.657),'coalblack',.014)
    o.box((0,.121,1.157),(.506,.041,.639),'verdigris',.009)
    o.box((0,.15,1.158),(.444,.022,.481),'gaugewhite',.015)
    o.box((0,.168,1.157),(.413,.014,.446),'oldgreen',.009)
    # A brass and enamel field-camera emblem shared with the album.
    o.box((0,.185,1.237),(.297,.013,.19),'chalkpaint',.008)
    o.box((.029,.184,1.333),(.127,.014,.055),'chalkpaint',.006)
    for r,mat,y in ((.083,'oldgreen',.194),(.062,'chalkpaint',.199),(.045,'oldgreen',.211)):
        o.cyl((.016,y,1.233),r,.015,mat,Y,18)
    o.cyl((-.106,.194,1.284),.014,.011,'oldgreen',Y,9)
    stencil(o,(0,.179,1.035),(-1,0,0),Z,'PLATES',.063,'chalkpaint')
    o.box((0,.055,1.515),(.643,.331,.054),'deepoxide',.009,(-.116,0,0))
    o.box((0,.101,1.531),(.667,.388,.045),'oxideplate',.008,(-.116,0,0))
    o.box((0,.277,1.482),(.665,.03,.059),'deepoxide',.009)
    o.box((.246,.135,1.178),(.089,.037,.172),'bracket',.011)
    o.box((.244,.154,1.157),(.046,.031,.144),'drill',.004)
    o.cyl((.246,.174,1.136),.014,.077,'rustiron',X,9)
    for z in (.911,1.41):
        o.cyl((-.249,.129,z),.021,.138,'bracket',Z,11)
        o.box((-.222,.153,z),(.067,.021,.078),'rustiron',.006)
        shackle(o,(-.199,.163,z),Y,.019)
    o.box((0,0,.65),(.134,.139,.135),'boundary',.004)
negative_case()
