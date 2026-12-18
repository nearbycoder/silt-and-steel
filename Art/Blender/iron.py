"""Gannet series excavation equipment. Pins and link lengths match the Baku linkage.
Boom foot and bucket pivot are kept in the same coordinate frame as the collision rig.
"""
PALETTE.update(plate='414240',shoe='45413c',jaw='605647',seal='262624',zinc='9b9a8e',
    oilcoat='303737',blacksteel='252925',redoxide='663825',control='a6b998',worn='6e6454',
    etched='d2d1c6', ochrepaint='c08c21', heavy='ac5824', sprucepaint='3d615d')

def ringbolts(o,origin,r,k=8,axis=X,size=.016,colour='zinc'):
    x,y,z=origin
    for j in range(k):
        a=j*2*pi/k
        off=(0,r*cos(a),r*sin(a)) if axis==X else (r*cos(a),0,r*sin(a)) if axis==Y else (r*cos(a),r*sin(a),0)
        o.cyl(V(origin)+V(off),size,.018,colour,axis,6)

# A condensed stencil built from short paint strokes. Coordinates run on a 4x6 grid.

stencils={
    'G':['403000010500061646434223'],'A':['060110304146','0343'],
    'N':['06004640'],'E':['40000646','0333'],'T':['0040','2026'],'S':['40100102134344453606'],
    '0':['103041453616050110'],'1':['012026','162636'],'2':['001030414223040646'],
    '3':['00304142334344453606','1333'],'4':['103004443040','3436'],
    '5':['4000033344453606'],'6':['40010333444536160503'],'7':['004016'],
    '8':['103041423313020110','133344453616050413'],'9':['4601304145360636','403013020110'],
    'L':['000646'],'C':['401001051646'],'H':['0006','4046','0343'],'V':['0015263540'],
    'R':['06003041423313','2346'],'D':['06003041453606'],'X':['0046','4006'],
    'W':['00061623364640'],'F':['060040','0333'],' ':[]}
stencils.update(G=['4010010516464323'],S=['401001021334453606'],**{'1':['012026','1636'],'4':['300444','3036'],'9':['4636411001021343']})
stencils.update(I=["0040","2026","0646"],B=["060030414233031334453606"],P=["06003041423303"],O=["103041453616050110"],U=["000516364540"],K=["0006","400346"],M=["0600234046"])
def stencil(o,at,axis,up,text,height,c='etched',width=.82):
    origin=V(at)
    u=V(axis).normalized()*height*width/6
    v=V(up).normalized()*height/6
    normal=u.cross(v).normalized()
    for j,ch in enumerate(text):
        for trace in stencils[ch]:
            path=[origin+u*(float(trace[k])+6*j-3*len(text)+1)+v*(3-float(trace[k+1])) for k in range(0,len(trace),2)]
            for a,b in zip(path,path[1:]):
                if (b-a).length<1e-6:continue
                r=(b-a).normalized()*height*.072; w=normal.cross(r)*1.12
                o.poly([a-r-w,b+r-w,b+r+w,a-r+w],c)
def tracks(o,light=False):
    # 600 mm shoes, 2380 mm gauge, eight lower rollers and twin return rollers.
    for s in sides():
        x=s*1.19; sx=lambda a:x+s*a
        o.side(x,.298,[(-1.825,.389),(-1.552,.229),(1.691,.239),(1.92,.59),(1.49,.664),(-1.613,.667)],'blacksteel')
        o.side(sx(.169),.048,[(-1.827,.364),(-1.213,.247),(1.488,.253),(1.808,.513),(1.331,.597),(-1.439,.591)],'plate')
        o.side(sx(.17),.087,[(-1.661,.315),(1.598,.319),(1.69,.447),(-1.55,.496)],'shoe')
        for j in range(8):
            y=-1.4+j*.396
            o.cyl((x,y,.222),.144,.297,'seal',X,14)
            o.cyl((sx(.186),y,.222),.102,.089,'shoe',X,14,.011)
            o.cyl((sx(.227),y,.222),.067,.027,'plate',X,12)
            o.bolt((sx(.246),y,.222),X,.027)
        for y in (-.899,.774):
            o.box((x,y,.686),(.199,.178,.185),'plate',.008)
            o.cyl((x,y,.774),.108,.347,'blacksteel',X,14)
            o.cyl((sx(.178),y,.774),.086,.064,'plate',X,12)
        for t in sides():
            y=t*1.789
            o.lathe((x,y,.47),[(-.23,.304),(-.197,.388),(-.162,.398),(-.149,.361),
                    (.152,.361),(.163,.398),(.198,.389),(.237,.306)],'plate',X,24)
            o.cyl((sx(.233),y,.47),.289,.023,'blacksteel',X,24)
            o.cyl((sx(.243),y,.47),.232,.048,'shoe',X,22,.015)
            o.cyl((sx(.262),y,.47),.172,.055,'plate',X,18,.011)
            o.cyl((sx(.297),y,.47),.109,.026,'blacksteel',X,16,.009)
            ringbolts(o,(sx(.273),y,.47),.203,14,X,.015,'worn')
            ringbolts(o,(sx(.315),y,.47),.082,8,X,.012,'worn')
            for j in range(20):
                a=j*pi/10
                o.box((sx(.142),y+.386*sin(a),.47+.386*cos(a)),(.099,.057,.07),'shoe',0,(-math.degrees(a),0,0))
        def shoe(y,z,theta,i):
            # The cross pin, shoe, grousers and two links are separate pieces.
            def place(a,b,c,width,length,depth,paint):
                yp=y+b*cos(theta)+c*sin(theta);zp=z-b*sin(theta)+c*cos(theta)
                o.box((sx(a),yp,zp),(width,length,depth),paint,0,(-math.degrees(theta),0,0))
            c='shoe' if i%4 else 'plate'
            place(0,0,0,.612,.163,.034,c)
            for b in (-.059,.049):place(0,b,.029,.607,.028,.033,'worn' if i%3 else 'jaw')
            place(.122,0,-.036,.054,.134,.062,'blacksteel')
            place(-.122,0,-.036,.054,.134,.062,'plate')
            o.cyl((x,y+.057*cos(theta)-.044*sin(theta),z-.057*sin(theta)-.044*cos(theta)),.025,.367,'plate',X,7)
        for t in sides():
            for j in range(21):shoe((-10+j)*.1703,.47+t*.428,0 if t>0 else pi,j)
            for j in range(8):
                a=t*pi*(j+.5)/8
                shoe(t*1.789+.428*sin(a),.47+.428*cos(a),a,j)
    o.box((0,0,.612),(2.22,1.783,.401),'plate',.055)
    for s in sides():
        o.side(s*.719,.682,[(-1.329,.79),(-.993,.472),(.984,.472),(1.345,.803)],'blacksteel')
    o.lathe((0,0,.88),[(-.19,.851),(-.164,.94),(-.063,.94),(-.057,.885),(.029,.888),(.032,.947),(.11,.947),(.119,.929)],['plate','plate','seal','seal','shoe','plate','plate'],Z,34)
    ringbolts(o,(0,0,.991),.899,36,Z,.031)

def worklight(o,at,size=.123):
    x,y,z=at
    o.box(at,(size*1.23,.091,size),'oilcoat',.015)
    o.box((x,y+.046,z),(size*1.02,.008,size*.806),'zinc',.003)
    for i in (-1,0,1):
        for j in (-1,1):
            o.cyl((x+i*size*.289,y+.052,z+j*size*.179),size*.123,.009,'lamp',Y,8)
def cab(o,x,y,z,paint,heavy=False):
    def P(a,b,c):return (x+a,y+b,z+c)
    # Single-sided laminated panels. From the operator's seat the real wiper,
    # grab handles and mullions remain between the camera and the working area.
    windows=o.child("Laminated",(0,0,0))
    def pane(p):windows.poly([P(*q) for q in p],"glass",P(0,0,1.103))
    w=.514
    o.box(P(0,0,.093),(1.088,1.71,.177),'oilcoat',.036)
    o.box(P(0,-.689,.424),(1.045,.323,.675),'blacksteel',.036)
    o.box(P(0,-.117,1.774),(1.117,1.531,.122),'seal',.054)
    o.box(P(0,-.126,1.835),(1.073,1.467,.048),paint,.018)
    o.box(P(0,-.202,1.871),(.778,.751,.034),'rubber',.013)
    o.box(P(0,-.178,1.888),(.702,.688,.018),'glass',.008)
    o.box(P(0,.826,.209),(1.046,.099,.199),'oilcoat',.025)
    for s in sides():
        o.side(x+s*w,.053,[(y+j,z+k) for j,k in
            [(-.818,.134),(.809,.14),(.82,.291),(.664,.425),(.112,.451),(-.282,.698),(-.826,.747)]],'oilcoat')
        o.box(P(s*w,-.799,.904),(.088,.108,1.691),'blacksteel',.017)
        o.box(P(s*w,-.235,1.009),(.049,.071,1.377),'seal',.008)
        o.box(P(s*w,.817,.446),(.058,.058,.636),'seal',.009)
        o.bar(P(s*w,.817,.749),P(s*w,.568,1.752),.068,'seal',.066,.011)
        o.bar(P(s*w,.672,.419),P(s*w,.8,.296),.047,'seal')
        o.box(P(s*w,-.007,.983),(.031,1.539,.027),'blacksteel')
        o.box(P(s*w,.007,1.663),(.054,1.509,.049),'blacksteel')
        pane([(s*w,-.755,.671),(s*w,-.24,.661),(s*w,-.24,1.688),(s*w,-.753,1.688)])
        pane([(s*w,-.239,.651),(s*w,.082,.424),(s*w,.661,.394),(s*w,.82,.282),(s*w,.821,.804),(s*w,.558,1.7),(s*w,-.24,1.7)])
        o.box(P(s*.542,-.438,.559),(.026,.192,.067),'seal',.009)
        o.rod(P(s*.564,-.497,.569),P(s*.564,-.366,.569),.013,'zinc',8)
        for zz in (.724,1.494):
            o.cyl(P(s*.535,-.783,zz),.022,.104,'shoe')
        # Cab rail, mirror bracket, convex mirror, strobe and roof LEDs.
        o.pipe([P(s*.453,.571,1.813),P(s*.587,.638,1.798),P(s*.798,.702,1.735),
                P(s*.813,.724,1.651),P(s*.821,.724,1.358)],.012,'blacksteel')
        o.box(P(s*.82,.721,1.425),(.136,.056,.264),'rubber',.021,(0,0,s*12))
        o.box(P(s*.823,.69,1.425),(.121,.012,.239),'glass',.005,(0,0,s*12))
        worklight(o,P(s*.395,.68,1.789))
        o.rod(P(s*.5,-.616,1.856),P(s*.513,-.663,2.204),.005,'blacksteel',6)
    o.box(P(0,.817,.736),(1.048,.054,.057),'rubber',.009)
    o.box(P(0,.547,1.711),(1.048,.094,.071),'seal',.009)
    pane([(-w,.815,.275),(w,.815,.275),(w,.815,.733),(-w,.815,.733)])
    pane([(-w,.815,.731),(w,.815,.731),(w,.574,1.711),(-w,.574,1.711)])
    pane([(-w,-.795,.664),(w,-.795,.664),(w,-.795,1.746),(-w,-.795,1.746)])
    o.box(P(0,-.796,1.622),(1.054,.101,.169),'seal',.013)
    # Parallel-link wiper. Two equal arms carry the blade vertically across
    # the tall front pane, independent of turntable slew and boom movement.
    N=V((0,.98,.241)).normalized()
    U=V((0,-.241,.98)).normalized()
    base=V(P(0,.815,.731))+N*.063+U*.027
    length=.494
    reach=V((-sin(rad(63))*length,0,0))+U*(cos(rad(63))*length)
    for side,offset in [('L',-.024),('R',.024)]:
        mount=base+V((offset,0,0))
        o.cyl(mount-N*.026,.019,.069,'blacksteel',N,11,.003)
        arm=o.child('Pantograph'+side,mount)
        arm.bar(V((0,0,0)),reach,.012,'blacksteel',.016,.003)
        for end in [V((0,0,0)),reach]:
            arm.cyl(end,.013,.022,'rubber',N,10,.002)
            arm.cyl(end+N*.014,.006,.009,'oilcoat',N,6)
    leaf=o.child('Upright',base+reach)
    leaf.bar((-.035,0,0),(.035,0,0),.013,'blacksteel',.021)
    leaf.rod((0,0,0),U*.095-N*.023,.01,'blacksteel')
    leaf.bar(-U*.184-N*.046,U*.443-N*.046,.012,'rubber',.015,.002)
    leaf.bar(-U*.157-N*.036,U*.409-N*.036,.009,'blacksteel',.011)
    for h in (-.103,.361):
        leaf.rod(U*h-N*.034,U*.109-N*.021,.006,'blacksteel',7)
    o.cyl(P(.373,-.678,1.901),.079,.075,'seal',Z,16,.009)
    o.cyl(P(.373,-.678,1.995),.067,.132,'signal',Z,16,.015)
    if heavy:
        for j in (-.45,-.335,-.23,.23,.335,.45):
            o.rod(P(j,.913,.353),P(j,.67,1.707),.009,'plate')
        for j in (0,1,4,5):o.rod(P(-.5,.911-.046*j,.373+j*.253),P(.5,.911-.046*j,.373+j*.253),.007,'blacksteel')
    # Operator station, pedals, isolating seat bellows, instruments.
    o.box(P(0,-.27,.347),(.448,.477,.38),'blacksteel',.045)
    for i in range(4):o.box(P(0,-.273,.327+i*.047),(.51,.529,.029),'rubber',.013)
    o.box(P(0,-.254,.577),(.539,.555,.164),'plate',.053)
    o.box(P(0,-.513,.905),(.497,.159,.738),'shoe',.058,(9,0,0))
    o.box(P(0,-.576,1.323),(.329,.155,.149),'shoe',.041,(6,0,0))
    for s in sides():
        o.box(P(s*.352,-.088,.539),(.158,.618,.593),'blacksteel',.033)
        o.box(P(s*.347,.093,.845),(.153,.193,.053),'rubber',.021)
        o.cyl(P(s*.348,.103,.895),.057,.083,"rubber",Z,12,.009,.031)
        o.rod(P(s*.348,.099,.929),P(s*.336,.131,1.05),.017,'steel')
        o.box(P(s*.33,.129,1.103),(.056,.067,.144),'rubber',.024,(-7,s*8,0))
        o.box(P(s*.329,.096,1.143),(.026,.009,.022),'red',.003)
        o.bar(P(s*.119,.454,.177),P(s*.119,.509,.588),.013,'blacksteel')
        o.box(P(s*.119,.478,.277),(.142,.258,.05),'rubber',.012,(43,0,0))
    o.bar(P(.411,.604,.181),P(.411,.518,.813),.033,'seal')
    # Gannet load computer. A canted faceplate is normal to the seated operator.
    tilt=Euler((rad(-17),0,rad(-19)),'XYZ').to_matrix()
    screen=V(P(.38,.488,.976))
    def shift(a,b,c):return screen+tilt@V((a,b,c))
    o.box(shift(0,.041,-.017),(.209,.068,.313),'seal',.018,tilt)
    o.box(shift(0,.006,0),(.184,.009,.222),'steel',.004,tilt)
    o.box(shift(0,.004,-.14),(.178,.016,.043),'blacksteel',.005,tilt)
    for j in range(5):
        xx=(j-2)*.033
        o.box(shift(xx,-.007,-.14),(.026,.009,.028),'signal' if j==4 else 'edge',.003,tilt)
        o.box(shift(xx,-.013,-.14),(.011 if j!=4 else .006,.002,.003 if j!=4 else .012),'etched',0,tilt)
    for s in sides():
        for zed in (-.104,.103):
            o.cyl(shift(s*.087,.001,zed),.0027,.004,'plate',tilt@V(Y),6)
    stencil(o,shift(.002,.0055,.122),tilt@V(X),tilt@V(Z),'GS 40',.009,'zinc')
    glass=o.child("Monitor",screen)
    glass.poly([tilt@V((a,0,b)) for a,b in [(-.081,-.10125),(.081,-.10125),(.081,.10125),(-.081,.10125)]],"control")
    o.pipe([P(-.576,.249,.281),P(-.626,.296,.314),P(-.643,.318,1.241),
            P(-.629,.314,1.297),P(-.586,.309,1.329),P(-.542,.304,1.329)],.016,paint,8)

def clevis(o,at,r,w,c):
    o.cyl(at,r,w,c,X,16,.008)
    for s in sides():
        tip=V(at)+V((s*(w*.5+.006),0,0))
        o.cyl(tip,r*.714,.018,'seal',X,14)
        o.cyl(tip+V((s*.016,0,0)),r*.593,.027,'zinc',X,14,.007)
        o.cyl(tip+V((s*.033,0,0)),r*.218,.017,'shoe',X,6)
def hydraulic(start,end,name,p1,p2,long,reach,r,c):
    # Both parts of the ram point along +Y, each aiming at the other pin.
    barrel=start.child(name+"Barrel",p1)
    shaft=end.child(name+"Rod",p2)
    barrel.lathe((0,0,0),[(.04,r*.685),(.144,r*.895),(.199,r),(.226,r*1.04),(.258,r),
       (long-.123,r),(long-.108,r*1.081),(long-.026,r*1.081),(long-.009,r*.908),(long,r*.817)],
       ['plate',c,'shoe',c,c,c,'plate','edge','rubber'],Y,18)
    clevis(barrel,(0,0,0),r*1.013,r*1.72,c)
    clevis(shaft,(0,0,0),r*1.083,r*1.717,c)
    shaft.lathe((0,0,0),[(.036,r*.56),(.109,r*.752),(.161,r*.552),(reach,r*.552)],['plate','steel','chrome'],Y,16)
    for off in (.32,long-.267):
        barrel.cyl((0,off,0),r*1.056,.031,'seal',Y,18)
        barrel.box((r*.87,off,r*.688),(.043,.06,.043),'steel',.004)
    barrel.pipe([(r*.73,.108,r*.407),(r*.96,.204,r*.667),(r*.96,long-.183,r*.667),
                 (r*.884,long-.126,r*.35)],r*.095,'shoe',7)
    barrel.box((0,long*.59,r),(.095,.246,.006),'redoxide')
    barrel.box((0,long*.59,r+.004),(.084,.197,.004),'cream')
    for z in range(4):barrel.box((0,long*.528+z*.031,r+.008),(.069,.009,.002),'rubber')
def scoop(b,width,loader):
    profile=[(-1.17,-.966),(-.042,-.966),(.189,-.901),(.366,-.777),(.472,-.621),
             (.538,-.452),(.549,-.213),(.533,-.123),(.346,.037),(.068,.069),(-.132,.061),
             (-.214,-.11),(-.276,-.417),(-.484,-.621),(-.853,-.788)]
    for s in sides():
        x=s*width*.5
        b.side(x,.055,profile,'jaw')
        b.side(x+s*.034,.029,[(-1.11,-.893),(-.363,-.704),(.198,-.339),(.471,-.282),
                              (.397,-.606),(.214,-.824),(-.059,-.914)],'shoe')
        b.side(x+s*.055,.014,[(-1.083,-.946),(-.416,-.69),(-.179,-.572),(-.427,-.8),(-.84,-.931)],'worn')
        for j in range(3):
            b.bolt((x+s*.064,-.522+.107*j,-.799+.04*j),X,.024)
        b.side(s*.203,.068,[(-.211,-.16),(-.121,.114),(.216,.347),(.353,.325),(.402,.196),(.407,-.206)],'plate')
        b.cyl((s*.231,0,0),.117,.16,'shoe',X,17,.008)
        b.cyl((s*.231,.286,.229),.087,.144,'shoe',X,16,.004)
        b.cyl((s*.279,.286,.229),.047,.052,'zinc',X,12)
        b.rod((x,-1.187,-.973),(x,-.309,-.495),.04,'worn')
    clevis(b,(0,0,0),.084,.654,'plate')
    clevis(b,(0,.286,.229),.06,.61,'plate')
    for (a,z),(a2,z2) in zip(profile[:9],profile[1:9]):
        b.box((0,(a+a2)*.5,(z+z2)*.5),(width,math.hypot(z2-z,a2-a)+.016,.072),'plate',.005,(math.degrees(math.atan2(z2-z,a2-a)),0,0))
    b.box((0,-1.081,-.96),(width+.09,.23,.138),'worn',.016)
    n=5 if width<1.45 else 6 if width<1.72 else 7 if not loader else 9
    for i in range(n):
        x=(i/(n-1)-.5)*width*.927
        b.side(x,.117,[(-1.416,-1.021),(-1.4,-1.044),(-1.013,-1.012),(-.94,-.921),(-1.176,-.848)],'jaw')
        b.side(x,.126,[(-1.457,-1.042),(-1.286,-1.038),(-1.229,-.91),(-1.453,-1.018)],'zinc')
        b.cyl((x,-1.088,-.86),.026,.043,'shoe',Z,6)
        b.cyl((x,-1.174,-.927),.026,.129,'plate',X,8)
    for i in range(5):
        b.pipe([((i-2)*width*.177,y,z) for y,z in
                [(-.952,-1.015),(-.011,-1.015),(.216,-.943),(.406,-.813),(.512,-.631),(.602,-.41),(.603,-.231)]],.021,'worn',7)
    return b

def engine(o,paint,mini,heavy):
    if mini or heavy:
        # The compact, general purpose and high-wall machines have a common
        # boom foot, cab and ram mounts, each on its own revolving frame.
        swing_deck(o,mini)
        return
    w=1.472
    o.box((0,-.474,-.209),(w*2,4.36,.311),'plate',.064)
    o.box((0,-.444,-.049),(w*2,4.312,.144),paint,.042)
    # Rounded cast counterweight at the rear, fine seams between service doors.
    outline=[(-1.465,-1.932),(-1.437,-2.243),(-1.287,-2.493),(-.97,-2.695),(-.54,-2.786),
             (0,-2.821),(.54,-2.786),(.97,-2.695),(1.287,-2.493),(1.437,-2.243),(1.465,-1.932)]
    def rim(v,z):
        return [(x*v,-1.92+(y+1.92)*v,z) for x,y in outline]
    o.loops([rim(.944,-.204),rim(1,-.161),rim(1,.742),rim(.979,.819),rim(.911,.913)],
          ['blacksteel',paint,paint,'plate'])
    o.box((0,-2.793,.479),(1.395,.063,.371),'oilcoat',.023)
    stencil(o,(0,-2.828,.472),X,Z,'GANNET',.213)
    o.box((0,-1.31,.384),(2.852,1.692,.852),paint,.069)
    o.box((0,-1.339,.837),(2.807,1.686,.085),'seal',.022)
    o.box((0,-1.371,.938),(1.919,1.413,.177),paint,.044)
    o.box((0,-1.478,1.018),(1.692,.898,.053),'oilcoat',.019)
    for i in range(26):o.box((-.789+i*.063,-1.497,1.046),(.029,.785,.015),'plate',0,(0,23,0))
    o.box((.941,.559,.384),(1.057,2.143,.789),paint,.039)
    o.box((.948,.469,.806),(1.034,2.139,.087),'oilcoat',.025)
    o.box((.974,.862,.865),(.927,1.257,.064),paint,.018)
    for s in sides():
        x=s*1.46
        o.box((x,-1.39,.374),(.058,1.62,.724),paint,.022)
        o.box((x+s*.031,-1.225,.452),(.028,1.281,.489),'seal',.01)
        for j in range(23):
            o.box((x+s*.05,-1.734+j*.0481,.457),(.018,.017,.482),'plate',0,(-12,0,0))
        o.box((x+s*.067,-1.35,.327),(.016,1.221,.249),'blacksteel',.007)
        o.box((x+s*.082,-1.946,.312),(.008,.067,.202),paint,0,(-15,0,0))
        o.rod((x+s*.02,-.541,.062),(x+s*.02,-.541,.741),.009,'seal',6)
        o.box((x+s*.072,-.708,.359),(.03,.05,.116),'seal',.004)
        for y in (-2.24,-.65,.647,1.467):
            o.cyl((x,y,-.069),.027,.075,'shoe',X,8)
        o.box((s*1.061,-2.654,.544),(.381,.079,.167),'rubber',.018,(0,0,s*17))
        for i in (-1,1):
            o.box((s*(1.069+i*.079),-2.694+i*.026,.544),(.128,.024,.077),'stop' if i==1 else 'signal',.005,(0,0,s*17))
        o.box((s*1.086,-2.636,.09),(.461,.04,.184),'blacksteel',.008,(0,0,s*17))
        for j in (-1,0,1):
            o.box((s*(1.084+j*.113),-2.658+j*.037,.09),(.065,.009,.142),'yellow',0,(0,s*-33,s*17))
    for i in range(3):
        o.box((1.465,-.132+i*.644,.379),(.036,.624,.731),paint,.011)
        o.box((1.486,.023+i*.644,.582),(.018,.139,.053),'oilcoat',.007)
        o.box((1.499,.018+i*.644,.58),(.012,.099,.014),'nickel')
        for y in (-.274,.216):
            o.cyl((1.484,y+i*.644,.107),.022,.072,'plate',Y,8)
    for i in range(15):o.box((1.491,.101+i*.038,.312),(.017,.022,.263),'blacksteel',.004,(-13,0,0))
    for j in range(2 if heavy else 1):
        x=1.127-j*.292
        o.cyl((x,-1.351,1.075),.128,.517,'plate',Z,18,.017)
        o.cyl((x,-1.351,1.377),.063,.526,'blacksteel',Z,16)
        o.pipe([(x,-1.351,1.608),(x,-1.374,1.667),(x,-1.524,1.741)],.067,'blacksteel',14)
        o.cyl((x,-1.544,1.75),.049,.032,'black',(.0,-.928,.448),12)
        for k in range(3):o.cyl((x,-1.351,1.135+k*.094),.138,.027,'steel',Z,14)
    post=1.422
    for y in (-1.813,-.697,.474,1.427):
        o.rod((post,y,.843),(post,y,1.698),.018,'blacksteel',9)
        o.box((post,y,.863),(.064,.082,.061),'shoe',.008)
    for z in (1.261,1.69):
        o.pipe([(post,-1.941,.902),(post,-1.941,z-.088),(post,-1.913,z-.026),
                (post,-1.852,z),(post,1.42,z),(post,1.5,z-.028),(post,1.545,z-.101),(post,1.545,.867)],.018,'blacksteel')
    for y in (-.109,.69):
        o.cyl((1.038,y,.932),.11,.089,'seal',Z,14,.011)
        o.cyl((1.038,y,.986),.083,.022,'plate',Z,12)
    # Three serrated access steps.
    for j in range(3):
        y=.394
        o.box((-1.536,y,-.454+j*.198),(.203,.905,.045),'plate',.009)
        for i in range(15):o.box((-1.538,y-.404+i*.058,-.424+j*.198),(.188,.012,.018),'worn')
    o.pipe([(-1.492,-.135,.013),(-1.579,-.135,.138),(-1.579,-.135,1.287),
            (-1.564,-.135,1.376),(-1.528,-.135,1.401),(-1.473,-.135,1.401)],.018,paint)
    o.box((.877,1.641,.572),(.734,.052,.198),'oilcoat',.015)
    for j in (-1,1):worklight(o,(.866+j*.223,1.689,.584),.134)

def digger(name):
    mini=name=="Mini";heavy=name=="Shovel"
    c="sprucepaint" if mini else "heavy" if heavy else "ochrepaint"
    base=Part(name); tracks(base,mini)
    o=base.child("House",(0,0,1.374))
    engine(o,c,mini,heavy)
    cab(o.child('Station',(-.949,.543,-.119)),0,0,0,c,heavy)
    for s in sides():
        o.side(s*.292,.086,[(.115,-.017),(1.591,-.017),(1.201,.755),(.964,.941),(.816,.936),(.575,.817)],c)
        o.cyl((s*.344,.896,.792),.141,.126,'plate',X,16)
        o.cyl((s*.42,.896,.792),.074,.063,'shoe',X,12)
        o.side(s*.411,.059,[(1.151,.027),(1.397,.338),(1.515,.322),(1.671,.036)],'plate')
    boom=o.child("Boom",(0,.896,.792))
    profile=[(-.158,.136),(-.204,-.063),(-.142,-.163),(.264,-.142),(.649,-.079),(1.632,.204),
        (2.019,.266),(2.314,.253),(2.609,.199),(4.432,-.106),(4.772,-.155),(4.878,-.148),(4.979,-.022),
        (4.93,.113),(4.619,.219),(2.631,.945),(2.38,1.01),(2.089,1.009),(1.909,.974),(.48,.503),(.056,.236)]
    boom.side(0,.434,profile,c)
    for s,tag in [(-1,"L"),(1,"R")]:
        x=s*.22
        boom.side(x,.018,[(.031,.031),(.295,-.125),(1.89,.284),(2.305,.267),(2.387,.381),(.254,-.049)],c)
        boom.pipe([(x,y,z) for y,z in profile]+[(x,*profile[0])],.008,'steel',6)
        boom.side(s*.238,.036,[(2.086,.441),(2.152,.252),(2.395,.203),(2.621,.484),(2.424,.655),(2.166,.633)],c)
        boom.cyl((s*.269,2.341,.437),.134,.143,'plate',X,16)
        boom.cyl((s*.279,4.8,0),.152,.157,'plate',X,16,.011)
        boom.cyl((s*.369,4.8,0),.089,.062,'zinc',X,12,.008)
        ringbolts(boom,(s*.403,4.8,0),.062,5,X,.008)
        hydraulic(o,boom,"Main"+tag,(s*.391,1.48,.201),(s*.391,2.341,.437),1.73,1.642,.098,c)
        for j in range(3):
            xx=s*(.08+j*.062)
            points=[(-.14,.18),(-.187,.42),(-.133,.563),(-.024,.663),(.315,.696),
                  (.651,.726),(1.992,1.106+j*.034),(2.348,1.121+j*.034),(2.693,1.014+j*.021),
                  (4.406,.429+j*.031),(4.577,.414+j*.027),(4.817,.336+j*.032),(5.017,.169+j*.025)]
            boom.pipe([(xx,y,z) for y,z in points],.015 if j<2 else .019,'blacksteel',8)
            for y,z in (points[5],points[8],points[9]):
                boom.cyl((xx,y,z),.021,.067,'zinc',Y,8)
        for y,z in ((.676,.721),(1.922,1.108),(2.576,1.08),(3.419,.801),(4.417,.446)):
            boom.box((s*.143,y,z),(.181,.059,.054),'shoe',.006)
        u=(0,s*.949,-s*.314)
        up=(0,.314,.949)
        stencil(boom,(s*.221,3.339,.391),u,up,'GANNET',.208,'blacksteel')
        for k in range(2):
            boom.box((s*.224,1.131+k*.071,.413+k*.021),(.013,.053,.216),'rubber' if k==0 else 'etched',0,(17,0,0))
        if not mini:worklight(boom,(s*.27,2.226,.894),.113)
    stick=boom.child("Stick",(0,4.8,0))
    stick.side(0,.331,[(-.79,-.04),(-.747,.124),(-.64,.19),(.434,.266),(1.387,.211),
              (3.331,.126),(3.447,.069),(3.489,-.007),(3.401,-.116),(.063,-.233),(-.633,-.075)],c)
    hydraulic(boom,stick,"Crowd",(0,2.406,1.09),(0,-.675,.083),1.837,1.68,.114,c)
    clevis(stick,(0,.289,.312),.108,.444,c)
    rocker=stick.child("Rocker",(0,2.681,.018))
    link=rocker.child("Dogbone",(0,.591,0))
    for s in sides():
        stick.pipe([(s*.145,y,z) for y,z in [(-.669,.183),(-.341,.312),(.024,.35),(.43,.353),(2.233,.227),(2.598,.264)]],.018,'blacksteel')
        stick.pipe([(s*.17,y,z) for y,z in [(-.329,.164),(.122,.227),(.419,.211),(2.196,.175),(2.64,.189)]],.014,'steel')
        stick.side(s*.175,.036,[(-.522,.134),(-.341,-.062),(.158,-.184),(.506,.032),(.219,.216),(-.087,.192)],c)
        rocker.side(s*.201,.081,[(-.102,-.026),(-.069,-.092),(.593,-.081),(.68,-.021),(.635,.088),(-.011,.099)],c)
        link.side(s*.139,.058,[(-.07,-.072),(.637,-.061),(.678,.053),(-.028,.098)],'plate')
    clevis(rocker,(0,0,0),.082,.508,'plate')
    clevis(rocker,(0,.591,0),.091,.568,'plate')
    hydraulic(stick,rocker,"Curl",(0,.289,.312),(0,.591,0),1.472,1.617,.099,c)
    aperture(name,stick,(0,3.35,0))
