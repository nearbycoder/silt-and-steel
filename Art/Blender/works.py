"""The working parts of the wash circuit and field attachments."""
random.seed(21933)

# The distance between successive layers is prescribed by the Baku belt clips.
o=Part("Belt")
r=o.child("Ballast",(0,0,0))
for j in range(17):
    size=R(.087,.231)
    x=R(-.376,.375); y=R(-.19,.181)
    cobble(r,(x,y,.388*size-.089),(size*1.04,size*1.13,size*.94),
        random.choice(['pebble','shale','vein','gravel','slate','sand','granite']),5,3,.26)
o=Part("Rill")
r=o.child("Cascade",(0,0,0))
for j in range(14):
    x=R(-.291,.291);y=R(-.121,.121);r0=R(.008,.024)
    r.blob((x,y,y*.17),(.87*r0,r0,.648*r0),random.choice(['sand','pebble','pebble2','mud','darkrock']),4,.239)
# Rotating scrubber charge. Small stones carry damp fines into the mesh.
o=Part("Pulp")
r=o.child("Charge",(0,0,0))
for j in range(24):
    x=R(-.511,.511);y=R(-.161,.16)
    size=R(.071,.196)
    cobble(r,(x,y,x*x*.816+R(-.038,.066)),(size*1.16,size,size*.73),
           random.choice(stones),5,3,.25)


# Auxiliary machines are on their own skids and have their own surroundings.
PALETTE.update(lake='425d59',sandpaint='c3bdaa',drainpan='484946',fleetred='95402c',
    sagepaint='7e806c',safetyred='b53522',bronzecoupling='9a7852',leadwire='363633',
    tasklamp='e3ebdc',caution='d5a135',cabinet='5e6762',oilline='272624',olivehose='34463e')

def line_loop(o,p,r,sweep,c,ax=Y,steps=24):
    q=V(ax).to_track_quat('Z','Y')
    verts=[V(p)+q@V((r*cos(i*2*pi/steps),r*sin(i*2*pi/steps),0)) for i in range(steps+1)]
    plated_tube(o,verts,sweep,c,6)

def gauge(o,at,r,mark=.5):
    base=V(at)
    o.cyl(base,r,.041,'zinc',Y,20,.008)
    o.cyl(base+V((0,.021,0)),r*.914,.015,'seal',Y,24,.004)
    o.cyl(base+V((0,.031,0)),r*.832,.007,'etched',Y,20)
    for j in range(11):
        angle=(1.26-j*.151)*pi
        axis=V((cos(angle),0,sin(angle)))
        o.bar(base+axis*r*.597+V((0,.035,0)),base+axis*r*.792+V((0,.035,0)),r*.046,'seal')
    a=(1.26-mark*1.51)*pi
    needle=base+V((0,.037,0))
    o.bar(needle,needle+V((cos(a),0,sin(a)))*r*.754,.006,'safetyred')
    o.cyl(needle,r*.125,.009,'tread',Y,7)

def skid_tank():
    o=Part("Tank")
    h=1.208
    for s in sides():
        x=s*.776
        o.box((x,0,.113),(.193,3.819,.216),'dock',.014)
        o.box((x,0,.006),(.234,3.87,.023),'joint',.004)
        o.box((x,0,.21),(.236,3.89,.026),'oldsteel',.005)
        o.box((s*.956,0,.266),(.073,3.733,.191),'dock',.011)
        o.box((s*.95,0,.366),(.103,3.751,.019),'galv')
        for end in sides():
            o.box((x,end*1.91,.106),(.151,.027,.139),'drain')
            o.box((s*.901,end*1.561,.213),(.043,.394,.062),'chalk')
            o.box((s*.926,end*1.544,.214),(.012,.131,.061),'safetyred')
        o.box((0,s*1.827,.27),(1.922,.069,.173),'cabinet')
    for y in (-1.361,-.553,.542,1.369):
        o.box((0,y,.255),(1.921,.193,.13),'oldsteel',.011)
        for s in sides():
            o.bar((s*.849,y,.317),(s*.713,y,.815),.098,'cabinet',.163,.008)
            o.bar((s*.311,y,.29),(s*.84,y,.777),.079,'cabinet',.118)
    # Dished ends, rolled shell, inspection hatch, breather and transfer head.
    profile=[(-1.752,.061),(-1.747,.426),(-1.728,.69),(-1.67,.801),(-1.612,.854),(-1.513,.882),
             (1.513,.882),(1.622,.853),(1.681,.799),(1.736,.68),(1.757,.426),(1.765,.062)]
    o.lathe((0,0,h),profile,'sandpaint',Y,36)
    for y in (-1.516,-.044,1.516):
        o.cyl((0,y,h),.889,.023,'oldzinc',Y,36,.006)
    for y in (-1.361,-.553,.542,1.369):
        o.cyl((0,y,h),.892,.073,'cabinet',Y,36,.004)
        for s in sides():
            p=V((s*.847,y,.481));q=V((s*.889,y,1.277))
            o.bar(p,q,.062,'lake',.051,.006)
            o.box((s*.869,y,.37),(.134,.144,.056),'oldsteel',.007)
            o.cyl((s*.874,y,.437),.032,.107,'zinc',Z,6)
    for s in sides():
        o.box((s*.897,0,1.343),(.083,1.785,.405),'cabinet',.019)
        o.box((s*.943,0,1.343),(.013,1.718,.344),'lake')
        stencil(o,(s*.953,0,1.357),(0,s,0),Z,'DIESEL',.188,'chalk',.927)
        for j in (-1,1):
            for z in (1.204,1.471):o.cyl((s*.959,j*.818,z),.012,.007,'galv',X,6)
        for k in range(13):
            o.box((.304,s*1.767,.828+k*.059),(.126 if k%5==0 else .072,.017,.009),'fieldink')
    o.box((-.247,1.77,1.224),(.48,.032,.336),'fieldink',.011)
    stencil(o,(-.247,1.791,1.293),(-1,0,0),Z,'F-02',.093)
    stencil(o,(-.247,1.791,1.147),(-1,0,0),Z,'4800 L',.058,'caution')
    for z,r,hgt,c in [(2.123,.218,.104,'lake'),(2.181,.242,.033,'oldsteel'),(2.204,.231,.028,'zinc'),(2.226,.196,.026,'lake')]:
        o.cyl((0,-.672,z),r,hgt,c,Z,23,.005)
    ringbolts(o,(0,-.672,2.227),.213,10,Z,.012)
    for s in sides():
        plated_tube(o,[(s*.178,-.961,2.049),(s*.182,-.956,2.194),(s*.182,-.886,2.258),(s*.182,-.482,2.257),(s*.182,-.42,2.2),(s*.182,-.416,2.044)],.013,'steel')
    for y in (.824,1.316):
        o.cyl((0,y,2.172),.044,.231,'nickel',Z,12)
        o.cyl((0,y,2.287),.076,.085,'plate',Z,16,.009)
        o.cyl((0,y,2.349),.091,.066,'galv',Z,16,.007,.068)
    o.cyl((0,.251,2.149),.079,.188,'bronzecoupling',Z,11)
    o.box((.012,.254,2.344),(.293,.413,.294),'fleetred',.044)
    o.cyl((.013,.49,2.394),.128,.228,'fleetred',Y,16,.013)
    o.cyl((.013,.603,2.394),.108,.025,'blacksteel',Y,15)
    gauge(o,(.008,.619,2.398),.09,.71)
    o.box((.194,.217,2.388),(.106,.207,.179),'blacksteel',.013)
    plated_tube(o,[(.124,.302,2.301),(.381,.301,2.301),(.499,.337,2.244),(.836,.646,1.958),(.988,.96,1.613),(1.018,1.407,.951),(.688,1.819,.572),(.013,1.917,.497),(-.347,1.968,.727),(-.431,1.986,.938)],.029,'oilline',9)
    for j in range(4):
        line_loop(o,(-.413,1.832+j*.057,.898),.338+.012*sin(j),.026,'oilline')
    for x in (-.643,-.19):
        plated_tube(o,[(x,1.557,1.16),(x,2.059,1.16),(x,2.105,1.193),(x,2.105,1.278)],.022,'galv')
    o.box((-.617,2.071,1.11),(.112,.111,.326),'fleetred',.022,(0,-27,0))
    plated_tube(o,[(-.64,2.09,1.242),(-.743,2.087,1.398),(-.819,2.067,1.423),(-.854,1.964,1.428)],.019,'nickel')
    o.bar((-.538,2.082,.982),(-.435,2.014,.891),.057,'tread')

skid_tank()

# Four inch self-priming centrifugal pump with a guarded coupling. Suction and
# discharge have different fittings. The lifting eye clears the muffler.
def field_pump():
    o=Part("FieldPump")
    for s in sides():
        o.box((s*.552,0,.063),(.172,1.162,.131),'gunmetal',.012)
        o.box((s*.552,0,.128),(.196,1.186,.017),'plate')
        for t in sides():
            o.box((s*.552,t*.578,.066),(.129,.012,.088),'drain')
            o.cyl((s*.69,t*.447,.154),.061,.087,'rubberwall',Z,9)
            o.box((s*.711,t*.447,.215),(.172,.147,.044),'railgold',.009)
        o.box((0,s*.458,.168),(1.563,.17,.097),'dock',.013)
        plated_tube(o,[(s*.722,-.451,.217),(s*.722,-.451,.961),(s*.722,-.431,1.015),
                       (s*.722,-.378,1.049),(s*.722,.377,1.049),(s*.722,.431,1.017),
                       (s*.722,.453,.959),(s*.722,.453,.212)],.03,'railgold',10)
        o.rod((-.729,s*.453,.546),(.735,s*.453,.546),.021,'railgold')
        for h in (.21,1.049):o.rod((-.732,s*.361,h),(.739,s*.361,h),.028,'railgold')
    o.box((0,0,1.053),(.127,.805,.058),'railgold',.008)
    line_loop(o,(0,0,1.119),.067,.016,'worn')
    o.box((-.331,0,.249),(.724,.836,.1),'blacksteel',.015)
    o.box((-.296,0,.497),(.448,.538,.448),'web',.043)
    o.box((-.293,0,.723),(.468,.469,.118),'gunmetal',.016)
    o.box((-.288,.022,.814),(.449,.327,.094),'sagepaint',.018)
    for j in range(3):
        x=-.441+j*.143
        o.cyl((x,.278,.534),.055,.274,'oldsteel',Y,10)
        o.cyl((x,.357,.536),.059,.089,'etched',Y,10,.007)
        plated_tube(o,[(x,.337,.561),(x,.329,.693),(x,.256,.727),(x,.104,.73)],.011,'bronzecoupling',6)
    o.cyl((-.158,.049,.881),.045,.046,'blacksteel',Z,11)
    o.box((-.593,0,.606),(.159,.681,.651),'fleetred',.026)
    o.box((-.676,0,.604),(.024,.614,.568),'drain',.01)
    o.cyl((-.689,0,.593),.249,.016,'gunmetal',X,24)
    for j in range(17):o.box((-.702,.033*(j-8),.596),(.017,.011,.534),'cabinet')
    for j in range(4):o.box((-.715,0,.345+j*.17),(.009,.573,.013),'tread')
    o.box((-.427,.388,.764),(.419,.098,.266),'fleetred',.021)
    o.box((-.421,.442,.758),(.366,.018,.208),'oilcoat',.007)
    gauge(o,(-.495,.451,.765),.077,.583)
    for i,c in enumerate(['control','reflector']):
        o.cyl((-.306,.46,.803-i*.082),.029,.028,'seal',Y,10)
        o.cyl((-.306,.48,.803-i*.082),.02,.019,c,Y,9)
    o.box((-.157,.395,.394),(.24,.111,.151),'seal',.007)
    stencil(o,(-.16,.455,.401),(-1,0,0),Z,'P04',.068,'chalk')
    # Remote air cleaner and muffler, both inside the tubular handling cage.
    o.cyl((-.25,-.287,.799),.094,.418,'blacksteel',X,14,.012)
    for x in (-.402,-.126):o.cyl((x,-.287,.798),.099,.021,'zinc',X,14)
    plated_tube(o,[(-.402,-.285,.574),(-.253,-.373,.613),(.057,-.379,.631),
                   (.098,-.373,.691),(.098,-.383,1.137),(.121,-.418,1.155),(.194,-.533,1.144)],.026,'worn')
    o.cyl((.098,-.381,.876),.077,.306,'oldsteel',Z,12,.01)
    for j in range(6):o.cyl((.098,-.381,.767+j*.042),.079,.009,'plate',Z,12)
    for h in (.333,.523):o.cyl((.037,0,h),.056,.28,'plate',X,12)
    o.cyl((.068,0,.49),.141,.251,'caution',X,16,.011)
    for j in range(6):o.cyl((-.009+j*.032,0,.49),.144,.013,'rubberwall',X,17)
    for s in sides():
        o.bar((.338,s*.197,.228),(.365,s*.121,.456),.104,'lake',.147,.012)
        o.box((.373,s*.23,.221),(.377,.159,.048),'lake',.008)
        for x in (.242,.508):o.cyl((x,s*.233,.248),.026,.023,'zinc',Z,6)
    o.lathe((.366,0,.481),[(-.197,.09),(-.148,.201),(-.12,.249),(.119,.249),(.141,.223),
                            (.158,.193),(.182,.123),(.203,.109)],'recoat',X,23)
    o.cyl((.338,0,.481),.267,.049,'lake',X,22,.009)
    ringbolts(o,(.367,0,.481),.251,9,X,.013)
    for j in range(8):
        a=j*pi/4
        o.bar((.499,.201*cos(a),.481+.201*sin(a)),(.573,.081*cos(a),.481+.081*sin(a)),.021,'lake')
    o.cyl((.456,.188,.677),.112,.311,'lake',Z,15,.012)
    flange(o,(.456,.188,.826),.083,Z,'lake')
    o.cyl((.598,0,.481),.099,.176,'lake',X,16)
    flange(o,(.699,0,.481),.089,X,'recoat')
    for j,c in enumerate(('zinc','bronzecoupling','blacksteel','bronzecoupling','zinc')):
        o.cyl((.765+j*.039,0,.481),.093+(.013 if j in (1,3) else 0),.052,c,X,15,.006)
        o.cyl((.456,.188,.873+j*.029),.082+(.011 if j in (0,2) else 0),.029,c,Z,15,.004)
    plated_tube(o,[(.922,0,.481),(1.107,0,.48),(1.261,-.024,.44),(1.484,-.022,.224),
        (1.636,.011,.121),(1.778,.055,.084),(2.152,.182,.074),(2.548,.474,.074),(2.881,.631,.074),
        (3.283,.66,.073),(3.911,.613,.072)],.073,'olivehose',12)
    helix(o,(.935,0,.481),(1.093,0,.481),.073,5,.009,'cabinet')
    for j in range(3):o.cyl((3.789+j*.061,.615,.072),.082,.043,'zinc' if j!=1 else 'blacksteel',X,14)
    o.cyl((3.949,.615,.072),.076,.062,'bronzecoupling',X,12)
    o.cyl((3.986,.615,.072),.064,.018,'drain',X,12)
    plated_tube(o,[(.456,.188,1.006),(.461,.198,1.129),(.481,.256,1.217),(.522,.383,1.259),
                   (.573,.623,1.213),(.553,.882,.945),(.477,.984,.643),(.226,1.09,.23),
                   (.047,1.132,.104),(-.368,1.221,.06),(-.755,1.446,.06),(-.979,1.812,.058)],.056,'oilcoat',11)
    for j in range(3):line_loop(o,(-.617,1.969,.06+.11*j),.449,.057,'oilcoat',Z,25)
    o.cyl((-.206,1.674,.277),.067,.271,'bronzecoupling',Y,11)
    o.cyl((-.209,1.534,.278),.052,.02,'drain',Y,11)
field_pump()

def light_tower():
    o=Part("LightTower")
    # Drawbar and parking jack. Stabilizers are modelled deployed.
    o.box((0,-1.671,.353),(.126,1.563,.139),'gunmetal',.009)
    for s in sides():
        o.bar((s*.628,-.664,.356),(s*.089,-2.101,.351),.094,'dock',.133,.009)
        o.box((s*.559,0,.33),(.126,2.287,.179),'plate',.01)
        o.box((s*.651,0,.416),(.066,2.286,.053),'zinc')
        plated_tube(o,[(s*.106,-2.008,.341),(s*.173,-2.212,.182),(s*.148,-2.398,.211),(s*.077,-2.48,.32)],.009,'steel',5)
    o.lathe((0,-2.411,.356),[(-.203,.035),(-.171,.073),(-.093,.077),(.047,.069),(.118,.083)],'zinc',Y,12)
    o.box((0,-2.536,.409),(.038,.161,.041),'worn',.008,(25,0,0))
    o.rod((-.849,.169,.337),(.849,.169,.337),.053,'blacksteel',12)
    for s in sides():
        for end in sides():
            x=s*1.229;y=end*.955
            o.box((s*.894,y,.302),(.738,.128,.113),'dock',.007)
            o.box((s*.699,y,.302),(.39,.169,.151),'gunmetal',.009)
            o.cyl((s*.841,y,.41),.023,.061,'chrome',Z,6)
            o.cyl((x,y,.032),.124,.033,'web',Z,12,.006)
            o.cyl((x,y,.138),.033,.19,'zinc',Z,9)
            o.cyl((x,y,.398),.052,.454,'gunmetal',Z,10)
            o.cyl((x,y,.633),.039,.062,'zinc',Z,9)
            plated_tube(o,[(x,y,.651),(x,y,.716),(x+.128,y,.716),(x+.128,y,.799)],.012,'chrome',7)
            o.cyl((x+.129,y,.802),.021,.081,'seal',Z,8)
        x=s*.805
        wheel(o,(x,.169,.333),.342,.184,'galv',19,s)
        pts=[(x,-.286,.412),(x,-.162,.692),(x,-.116,.733),(x,.423,.733),(x,.507,.691),(x,.612,.418)]
        for a,b in zip(pts,pts[1:]):
            o.bar(a,b,.254,'oldzinc',.021)
            o.bar(V(a)+V((s*.127,0,-.031)),V(b)+V((s*.127,0,-.031)),.019,'palezinc',.071)
        o.box((x,.603,.298),(.223,.026,.31),'rubberwall')
        o.box((x,-.272,.466),(.137,.04,.061),'reflector',.008)
    # Sound enclosure breaks down into a radiator, service doors and terminal panel.
    o.box((0,0,.804),(1.258,2.112,.796),'railgold',.063)
    o.box((0,0,1.211),(1.277,2.117,.053),'ochrepaint',.018)
    o.box((0,0,.472),(1.312,2.193,.129),'gunmetal',.013)
    for s in sides():
        x=s*.634
        o.box((x,-.036,.848),(.036,1.899,.618),'seal',.014)
        o.box((s*.651,-.33,.848),(.04,1.275,.596),'railgold',.009)
        o.box((s*.669,-.609,.867),(.035,.612,.403),'tread',.003)
        for j in range(10):
            o.box((s*.694,-.607,.699+j*.039),(.044,.588,.019),'gunmetal',0,(0,s*24,0))
        o.box((s*.661,.621,.848),(.044,.584,.598),'ochrepaint',.016)
        o.box((s*.69,.623,.869),(.024,.503,.305),'gunmetal',.008)
        stencil(o,(s*.706,.622,.915),(0,s,0),Z,'LT 6',.101,'etched')
        o.box((s*.71,.625,.795),(.018,.339,.018),'railgold')
        for y in (.212,.831):
            o.box((s*.692,y,.637),(.047,.117,.066),'forge',.009)
            o.box((s*.719,y,.632),(.025,.084,.018),'nickel')
        for y in (-.935,.98):
            o.box((s*.681,y,.463),(.032,.186,.061),'chalk')
            o.box((s*.704,y,.463),(.026,.093,.06),'reflector')
        o.box((s*.526,-1.101,.476),(.152,.067,.122),'tread',.014)
        o.box((s*.526,-1.137,.48),(.125,.022,.085),'reflector',.008)
    o.box((0,-1.061,.873),(.976,.048,.558),'plate',.019)
    for j in range(14):
        o.box((-.19,-1.099,.646+j*.035),(.479,.031,.016),'seal')
    o.box((.252,-1.112,.889),(.289,.054,.36),'blacksteel',.011)
    for j,(x,z,c) in enumerate([(.183,.996,'lamp'),(.258,.996,'control'),(.327,.996,'reflector'),(.245,.822,'railgold')]):
        o.cyl((x,-1.148,z),.021 if j<3 else .055,.026,c,Y,10)
    for j in range(6):
        o.box((0,-.865+.214*j,1.244),(1.012,.048,.026),'railgold',.009)
    o.cyl((.371,.275,1.288),.066,.137,'plate',Z,13)
    o.cyl((.371,.275,1.359),.074,.029,'dock',Z,14,.004)
    o.box((0,.764,1.324),(.537,.417,.236),'gunmetal',.02)
    # Three extending sections, sheaves, hand winch, coiled supply lead.
    m=.763
    for j in range(3):
        z=1.326+j*1.422
        w=.203-.041*j
        o.box((0,m,z+.897),(w,w,1.794),['plate','galv','cabinet'][j],.009)
        o.box((0,m,z+1.721),(w+.039,w+.039,.123),'gunmetal',.007)
        for s in sides():o.cyl((s*(w*.5+.018),m,z+1.72),.023,.021,'zinc',X,6)
        o.cyl((0,m+.106,z+1.665),.071,.089,'rubberwall',X,13)
        o.rod((0,m+.134,z+.104),(0,m+.164,z+1.679),.006,'chrome',7)
    for s in sides():
        o.bar((s*.543,m,1.245),(s*.058,m,2.352),.059,'oldsteel')
    o.box((0,m-.137,1.716),(.223,.17,.283),'dock',.008)
    o.cyl((0,m-.224,1.754),.131,.277,'plate',X,15)
    o.cyl((0,m-.224,1.754),.101,.28,'oldsteel',X,15)
    o.bar((-.166,m-.225,1.753),(-.166,m-.326,1.54),.036,'worn')
    o.cyl((-.248,m-.33,1.544),.023,.216,'seal',X,10)
    helix(o,(.223,m-.024,1.491),(.223,m-.024,5.81),.07,26,.013,'seal')
    o.rod((.223,m,1.238),(.223,m,1.594),.022,'blacksteel')
    o.box((0,m,5.494),(.122,.132,1.236),'plate',.011)
    for j in range(2):
        z=5.238+j*.664
        o.box((0,m,z),(1.798,.11,.096),'dock',.007)
        for s in sides():
            u=s*.488
            origin=V((u,m+.224,z))
            mat=Euler((rad(-26-j*9),0,rad(-s*(21-j*13)))).to_matrix()
            P=lambda x,y,z:origin+mat@V((x,y,z))
            o.cyl((u,m+.071,z),.087,.218,'gunmetal',Y,12)
            for k in sides():
                p=P(k*.391,0,0)
                o.bar((u,m+.011,z),p,.048,'plate',.079)
                o.cyl(p,.042,.061,'oldsteel',mat@V(X),8)
            o.box(origin,(.764,.189,.487),'blacksteel',.029,mat)
            for k in range(9):
                o.box(P(k*.074-.298,-.099,0),(.025,.085,.426),'plate',0,mat)
            o.box(P(0,.098,0),(.706,.031,.431),'galv',.009,mat)
            for k in range(3):
                for l in sides():
                    o.box(P(-.229+k*.227,.117,l*.103),(.209,.013,.194),'light',.006,mat)
            for k in sides():
                for l in sides():o.cyl(P(k*.359,.102,l*.211),.011,.016,'chrome',mat@V(Y),6)
            plated_tube(o,[(.223,m-.091,z-.036),(u,m-.27,z-.144),(u+s*.177,m-.112,z-.173),P(s*.174,-.141,-.138)],.012,'seal',6)
light_tower()

# Split core stored in order. The three boxes record different bands of pay
# and overburden. The lower shelf holds the sealed half of the cores.
def assay_desk():
    o=Part("AssayDesk")
    for s in sides():
        for t in sides():
            x=s*1.112;y=t*.513
            o.box((x,y,.445),(.069,.077,.88),'cabinet',.006)
            o.box((x,y,.021),(.117,.111,.036),'rubberwall',.009)
            o.box((x,y,.46),(.08,.094,.241),'dock',.007)
            o.bolt((x+.041*s,y,.488),X,.015)
            o.bar((x,y,.501),(.784*s,y,.842),.037,'oldzinc')
        for z in (.218,.822):
            o.box((0,s*.513,z),(2.375,.05,.079),'dock',.007)
            o.box((s*1.112,0,z),(.051,1.046,.074),'gunmetal',.005)
        o.bar((s*1.112,-.496,.23),(s*1.111,.496,.823),.024,'oldzinc')
    for k in range(7):
        o.box((0,-.513+k*.17,.902),(2.519, .166,.078),'oldcedar' if k%3 else 'cedar',.006)
        o.box((0,-.449+k*.15,.272),(2.149,.144,.047),'drift',.005)
        for s in sides():o.cyl((s*1.144,-.513+k*.17,.942),.009,.006,'oldsteel',Z,6)
    for end in sides():
        o.box((end*1.256,0,.901),(.028,1.205,.086),'galv')
        o.box((0,end*.604,.898),(2.533,.022,.095),'joint')
    for k in range(2):
        for j in range(3):
            p=(-.68+j*.687,.101,.369+k*.16)
            o.box(p,(.663,.759,.151),'card',.013)
            o.box((p[0],.101,p[2]+.078),(.665,.76,.025),'oldcedar')
            for s in sides():
                o.box((p[0]+.217*s,.101,p[2]),(.028,.77,.173),'dock')
            o.box((p[0],-.285,p[2]),(.209,.017,.088),'paperstock')
            stencil(o,(p[0],-.297,p[2]),X,Z,'BH0'+str(k*3+j+1),.048,'fieldink')
    for j in range(3):
        x=-.894+j*.621
        o.box((x,.038,.973),(.584,.931,.054),'cabinet',.009)
        for s in sides():
            o.box((x,s*.461+.038,1.025),(.585,.018,.108),'chalk')
            o.box((x+s*.279,.038,1.026),(.024,.937,.112),'card')
            o.box((x+s*.166,-.443,1.029),(.052,.026,.052),'galv',.004)
        o.box((x,-.442,1.027),(.251,.019,.086),'paperstock')
        stencil(o,(x,-.454,1.028),X,Z,'BH0'+str(j+1),.055,'fieldink')
        for row in range(8):
            y=-.351+row*.112
            o.box((x,y-.056,1.024),(.538,.011,.071),'oldcedar')
            a=x-.252
            for i in range(4):
                length=min(R(.083,.238) if i<3 else 1,x+.25-a)
                if length<.005:break
                shades=(['shale','mud','sand'],['granite','slate','gravel'],['slate','vein','quartz','pebble2'])[j]
                colour=random.choice(shades)
                p=(a+length*.5,y,1.009)
                a+=length+.008
                # Half-rounds, with a thin oxidized edge on the split.
                ring=[(.042*cos(i*pi/7),.043*sin(i*pi/7)) for i in range(8)]
                o.loops([[(p[0]+t*(length*.5-.002),p[1]+q,p[2]+h) for q,h in ring] for t in sides()],colour)
                if i==0 or j==2:
                    o.bar((p[0]-.006,y-.033,1.037),(p[0]+.003,y+.037,1.034),.007,'mud' if j==1 else 'vein')
    # Wet field notebook, sprung binder, grease pencil and a lens.
    mat=Euler((0,0,rad(-8))).to_matrix()
    P=lambda x,y,z:V((.905,-.18,.956))+mat@V((x,y,z))
    o.box(P(0,0,0),(.374,.478,.024),'lake',.008,mat)
    o.box(P(0,0,.024),(.338,.44,.034),'paperstock',.005,mat)
    for i in range(15):
        o.box(P(0,.145-i*.022,.042),(.325,.0015,.002),'cabinet',0,mat)
        for j in range(3):
            o.box(P(-.136+j*.098,.152-i*.022,.043),(R(.012,.047),.002,.002),'fieldink',0,mat)
    for i in range(4):o.box(P(-.132+i*.091,-.021,.042),(.002,.361,.002),'cabinet',0,mat)
    o.box(P(0,.205,.056),(.18,.051,.024),'galv',.007,mat)
    for s in sides():o.cyl(P(s*.061,.203,.072),.009,.008,'gunmetal',Z,6)
    o.rod((.849,-.342,1.01),(.949,-.135,1.01),.006,'safetyred',7)
    o.rod((.949,-.135,1.01),(.958,-.117,1.01),.003,'fieldink',6)
    o.cyl((.764,.212,.98),.064,.075,'seal',Z,16,.008)
    o.cyl((.764,.212,1.018),.056,.007,'lens',Z,16)
    o.cyl((.746,.203,1.023),.02,.002,'glass',Z,10)
    # Geologist's hammer and sample lamp.
    o.rod((1.164,.049,.964),(.91,.442,.971),.019,'drift')
    o.rod((1.166,.049,.965),(1.062,.201,.966),.024,'tread')
    o.bar((.797,.373,.979),(1.039,.523,.981),.051,'worn',.042,.006)
    o.box((.833,.421,.979),(.068,.052,.071),'oldsteel',.011)
    o.cyl((1.163,.516,1.573),.027,1.281,'galv',Z,10)
    o.cyl((1.163,.516,1.171),.04,.441,'gunmetal',Z,9)
    o.box((1.163,.516,.984),(.143,.143,.086),'seal',.009)
    plated_tube(o,[(1.163,.516,2.172),(1.161,.516,2.251),(1.098,.516,2.318),
                   (1.036,.516,2.333),(-.276,.516,2.333)],.021,'galv')
    o.box((-.041,.512,2.304),(1.077,.149,.081),'cabinet',.018)
    o.box((-.041,.512,2.259),(1.037,.12,.034),'light',.012)
    o.bar((1.163,.516,1.944),(.824,.516,2.337),.019,'oldsteel')
    plated_tube(o,[(-.466,.517,2.318),(-.405,.541,2.429),(-.221,.528,2.448),
                   (.764,.534,2.354),(1.08,.51,2.371),(1.207,.51,2.229),(1.222,.503,.95),
                   (1.116,.578,.749),(1.111,.554,.256),(.918,.43,.361)],.009,'oilline',6)
assay_desk()

def reclaimed():
    o=Part("CoreFlag")
    for h,c,r,l in ((.214,'joint',.062,.47),(.926,'cedar',.055,1.218),(1.542,'larch',.06,.042)):
        o.box((0,0,h),(r*2,r*2,l),c,.006)
    for y in (-.054,.054):
        o.box((0,y,1.263),(.962,.048,.34),'greeniron',.011)
        d=1 if y<0 else -1
        for s in sides():
            o.box((0,y-d*.025,1.261+s*.142),(.921,.007,.008),'chalk')
            o.box((s*.457,y-d*.025,1.26),(.008,.007,.298),'chalk')
            for z in (1.144,1.381):o.bolt((s*.43,y-d*.031,z),Y,.009)
        stencil(o,(0,y-d*.031,1.29),(d,0,0),Z,'RECLAIMED',.105,'etched',.792)
        stencil(o,(0,y-d*.03,1.175),(d,0,0),Z,'GANNET',.037,'chalk',.9)
    for z in (.729,.954):o.box((0,0,z),(.119,.119,.027),'galv')
reclaimed()

def plot_markers():
    # A single sign at each grove. The returning surveyor hammers in a
    # short, individually stamped witness peg after each successive cut.
    for i,title in enumerate(['DISCOVERY','LOWER','DEEP RUN','BEDROCK']):
        o=Part('Peg'+str(i))
        o.box((0,0,.312),(.078,.056,.723),'kiln',.004)
        o.box((0,0,.604),(.082,.06,.104),['oxblood','hazard','greeniron','paleblue'][i],.003)
        o.box((0,0,.514),(.081,.059,.029),'chalk',.002)
        o.box((0,0,.687),(.084,.062,.04),'oldsteel',.0035)
        o.box((0,0,.713),(.078,.055,.016),'plankend',.002)
        for side in sides():
            y=-side*.035
            o.box((0,y,.583),(.199,.013,.102),'oldsteel',.003)
            o.box((0,y-side*.007,.583),(.182,.002,.091),'cabinet',.001)
            stencil(o,(0,y-side*.009,.601),(side,0,0),Z,'0'+str(i+1),.041,'etched')
            stencil(o,(0,y-side*.009,.558),(side,0,0),Z,title,.0165,'chalk')
            for k in sides():
                o.cyl((k*.083,y-side*.011,.601),.005,.007,'galv',Y,8)
plot_markers()

def timber_stack():
    # Packaged pit props act as a low riser for the end-of-season photo.
    s=Part('PhotoStack')
    rng=random.Random(208);U=rng.uniform
    for z in (.028,.168):
        for x in (-2.3,-1.24,0,1.24,2.3):
            s.box((x,0,z),(.144,.918,.055),'hemlock',.005)
    for j in range(2):
        z=.096+.144*j
        for i in range(6):
            x=U(-.009,.011); y=(i-2.5)*.147;
            c=rng.choice(['kiln','larch','weatherboard','stud','oldcedar'])
            s.box((x,y,z),(5.34,.142,.084),c,.003)
            for k in sides():
                s.box((x+k*2.671,y,z),(.004,.139,.081),'plankend',.002)
                for r in range(5):
                    a=U(-.052,.044);b=U(-.031,.028)
                    s.bar((x+k*2.674,y+a,z+b),(x+k*2.674,y+a+.013,z+b+.012),.0018,'beetle',.001)
    for x in (-2.391,-1.082,.87,2.337):
        for t in (-1,1):
            s.box((x,.441*t,.159),(.037,.006,.269),'greeniron')
            s.box((x,.448*t,.202),(.043,.012,.061),'oldzinc',.003)
        s.box((x,0,.284),(.037,.888,.005),'greeniron',.001)
timber_stack()

o=Part('ScreenPass')
o=o.child('RockBed',(0,0,0))
for j in range(28):
    r=R(.08,.189)
    o.blob((R(-.838,.838),R(-.184,.184),R(-.016,.056)),(1.3*r,1.19*r,r),
           random.choice(['darkrock','quartz','gravel','slate','mud','granite']),5,.21)

# A spare pair on the rack at the supply depot. Use the same stitched uppers
# and lug pattern as the operator. Empty collars get a padded liner.
def spare_boots():
    o=Part('Boots')
    for s in sides():
        shoe=o.child('BootL' if s<0 else 'BootR',(s*.091,s*.036,.117))
        workboot(shoe,s)
        fabric(shoe,[(0,-.01,.038,.055,.061),(0,-.008,.065,.055,.064),
                     (0,-.006,.082,.056,.063),(0,-.004,.105,.06,.064),
                     (0,-.004,.119,.058,.064),(0,-.004,.119,.049,.055),
                     (0,-.009,.063,.044,.051)],['boot','welt','boot','counter','counter','seal'],18,.88,.019)
        shoe.cyl((0,-.005,.087),.05,.005,'seal',Z,14)
        shoe.box((0,-.069,.112),(.028,.011,.058),'welt',.004,(9,0,0))
        shoe.box((0,-.072,.112),(.017,.016,.021),'twine',.003)
        shoe.box((0,.047,.092),(.062,.021,.074),'hide',.007,(11,0,0))
        shoe.box((0,.057,.093),(.046,.012,.023),'seal',.002,(11,0,0))
        stencil(shoe,(0,.064,.093),(-1,0,0),Z,'GB',.011,'chalk')
        for t in sides():
            loop=[(0,.065,.065),(.033,.082,.077),(.053,.073,.052),(.042,.059,.04),(.01,.063,.059)]
            plated_tube(shoe,[(x*t,y,z) for x,y,z in loop],.003,'twine',6)
            plated_tube(shoe,[(0,.065,.065),(t*.03,.075,.043),(t*.059,.069,.014),(t*.07,.063,-.019)],.0026,'twine',6)
spare_boots()
