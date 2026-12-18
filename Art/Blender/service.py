"""Service sides of the three crawler families and two articulated loaders.

Deck coordinates are local to the swing bearing. Interchangeable modules stay
on the revolving frame, behind the boom cylinders, and above the track shoes.
"""
def cooler(o,x,y,z,w,h,s,slats=10):
    # Fixed stone screen with an overlapping louvre bank behind the jambs.
    o.box((x,y,z),(.053,w,h),'blacksteel',.016)
    for i in range(slats):
        o.box((x+s*.03,y,z+h*((i+.5)/slats-.5)),(.044,w-.061,h/slats*.268),
             'gunmetal' if i%3 else 'plate',0,(0,s*-28,0))
    for j in sides():
        o.box((x+s*.043,y+j*w*.452,z),(.027,.028,h),'shoe')
        for t in sides():o.cyl((x+s*.064,y+j*w*.452,z+t*h*.421),.013,.019,'zinc',X,6)

def precleaner(o,x,y,z,r=.166,h=.284):
    # Intake barrel with an inertial rain hood, contraction and strap bands.
    o.lathe((x,y,z),[(0,.55*r),(.19*h,.55*r),(.24*h,.94*r),(.38*h,r),
        (.86*h,r),(.94*h,.81*r),(.98*h,.52*r),(h,.52*r)],'blacksteel',Z,16)
    for a in (.425,.542,.662,.798):
        o.cyl((x,y,z+a*h),r*1.052,.036*h,'gunmetal',Z,16)
    o.lathe((x,y,z+h),[(-.036,r*1.111),(-.012,r*1.125),(.023,r*.627),(.033,.12*r)],'plate',Z,16)
    o.cyl((x,y,z+h+.036),.019,.021,'zinc',Z,6)

def stack(o,x,y,z,h,r=.087):
    # Thermal jacket, bands and the dark mouth on a rearward swept elbow.
    o.cyl((x,y,z),r*1.81,.046,'blacksteel',Z,14,.006)
    o.cyl((x,y,z+h*.27),r*1.4,h*.53,'gunmetal',Z,16,.015)
    for a in (.058,.133,.432,.507):
        o.cyl((x,y,z+h*a),r*1.465,.022,'web',Z,16)
    plated_tube(o,[(x,y,z+h*.52),(x,y,z+h*.85),(x,y-.032,z+h*.917),
        (x,y-.094,z+h*.964),(x,y-.218,z+h*1.016)],r,'blacksteel',14)
    v=(0,-.124,.052*h)
    o.cyl((x,y-.225,z+h*1.019),r*.796,.01,'char',v,14)

def rail(o,a,b,h=.861,c='blacksteel',diam=.04):
    # Returns are bent, with kick plates below. Works along either deck edge.
    a=V(a);b=V(b);d=b-a;u=d.normalized();t=V(Z)
    half=diam*.5;up=t*h;ch=min(.081,d.length*.148)
    plated_tube(o,[a,a+up-t*ch,a+up+t*(-ch*.27)+u*ch*.27,a+up+u*ch,
        b+up-u*ch,b+up-t*ch*.27-u*ch*.27,b+up-t*ch,b],half,c)
    o.rod(a+up*.492,b+up*.492,half*.89,c)
    n=math.ceil(d.length/1.066)
    for j in range(n+1):
        p=a+d*(j/n)
        if j>0 and j<n:o.rod(p,p+up,half,c)
        o.box(p+t*.039,(.073,.073,.118),'plate',.006)

def swing_deck(o,small):
    # A cut-back tail casting on the compact, a square rear sill on the shovel.
    w=1.468 if small else 1.557
    front=1.647
    if small:
        back=[(-w,-1.031),(-1.346,-1.351),(-1.101,-1.645),(-.682,-1.838),
             (-.317,-1.926),(.317,-1.926),(.682,-1.838),(1.101,-1.645),(1.346,-1.351),(w,-1.031)]
    else:
        back=[(-w,-2.447),(-1.284,-2.834),(-.99,-2.952),(.99,-2.952),(1.284,-2.834),(w,-2.447)]
    outline=back+[(w,front-.093),(w-.091,front),(-w+.091,front),(-w,front-.093)]
    def rim(v,z):return [(x*v,y*v,z) for x,y in outline]
    o.loops([rim(.976,-.358),rim(.998,-.293),rim(1,-.112),rim(.997,-.09),rim(.999,-.015),rim(.99,.024)],
            ['jaw','blacksteel','plate','fleetcoat','fleetcoat'])
    # Forward service tank and lamp shelf on the starboard side.
    hi=.523 if small else .974
    surface=[(-.466,.014),(-.466,hi-.042),(-.398,hi),(1.259,hi),
             (1.509,hi-.087),(1.579,hi-.184),(1.579,.015)]
    o.side(.936,1.04,surface,'fleetcoat')
    for j in range(2 if small else 3):
        y=-.108+(j+.036)*(.887 if small else .608)
        w=.829 if small else .571
        o.box((1.461,y,hi*.459),(.024,w,hi*.799),'seal',.012)
        o.box((1.478,y,hi*.459),(.022,w-.034,hi*.753),'fleetcoat',.012)
        o.box((1.491,y+w*.227,hi*.674),(.014,.126,.058),'blacksteel',.005)
        o.box((1.502,y+w*.228,hi*.688),(.012,.114,.016),'zinc')
        for a in (-.212,.223):o.cyl((1.487,y+w*a,hi*.132),.021,.112,'plate',Y,8)
    o.box((.962,.379,hi+.016),(.897,1.566,.048),'plate',.012)
    for j in range(2):
        o.cyl((1.059,-.134+j*.865,hi+.058),.111,.067,'seal',Z,14)
        o.cyl((1.059,-.134+j*.865,hi+.099),.094,.028,'worn',Z,12)
    o.box((.994,1.589,hi-.228),(.807,.061,.202),'blacksteel',.017)
    for s in sides():worklight(o,(.989+s*.224,1.649,hi-.236),.139)
    if not small:
        o.box((1.513,.042,-.066),(.291,2.996,.179),'plate',.015)
        for j in range(5):
            y=-.892+.544*j
            o.box((1.669,y,-.064),(.023,.388,.059),'fleetstripe')
        rail(o,(1.413,-.357,.987),(1.413,1.286,.987),.81)
    # Treads are inside the diameter of the slew envelope. The recessed
    # bottom step clears the two top track runs at every swing angle.
    for j in range(2):
        x=-1.564-.057*(1-j)
        z=-.288+j*.231
        o.box((x,.418,z),(.269,.848,.061),'plate',.009)
        for i in range(11):o.box((x,.064+i*.072,z+.039),(.236,.017,.02),'worn')
    plated_tube(o,[(-1.483,-.127,-.104),(-1.604,-.127,-.051),(-1.604,-.127,1.312),
        (-1.582,-.127,1.381),(-1.537,-.127,1.413),(-1.468,-.127,1.413)],.019,'fleetcoat')

def compact_drive(o,kit):
    plus=kit['tier']==4
    h=.681 if plus else .52
    # Cast short-radius tail follows the slewing frame instead of projecting
    # backward like a conventional counterweight. Broad lower impact strip.
    shape=[(-1.451,-1.014),(-1.325,-1.323),(-1.058,-1.602),(-.699,-1.793),
           (-.327,-1.886),(.327,-1.886),(.699,-1.793),(1.058,-1.602),
           (1.325,-1.323),(1.451,-1.014),(1.451,-.431),(-1.451,-.431)]
    def band(k,z):return [(x*k,(y+.435)*k-.435,z) for x,y in shape]
    o.loops([band(.995,0),band(1,.082),band(1,.158),band(.996,h-.162),
        band(.978,h-.053),band(.928,h)],['plate','fleetstripe','fleetcoat','fleetcoat','fleetcoat'])
    o.box((0,-1.879,.286),(.571,.041,.172),'blacksteel',.016)
    stencil(o,(0,-1.903,.282),X,Z,'GANNET',.098)
    for s in sides():
        o.box((s*1.462,-.749,.3),(.034,.558,.212),'blacksteel',.009)
        stencil(o,(s*1.484,-.749,.3),(0,s,0),Z,kit['badge'],.084,'etched',.792)
        o.box((s*.77,-1.755,.282),(.255,.063,.131),'seal',.012,(0,0,s*25))
        for t in sides():
            o.box((s*(.781+t*.053),-1.781+t*.026,.282),(.093,.026,.079),
                'stop' if t<0 else 'amber',.01,(0,0,s*25))
    hat=.389 if plus else .124
    o.box((0,-.989,h+.011),(2.109,.937,.061),'seal',.026)
    o.side(0,2.043,[(-1.446,h+.019),(-1.392,h+hat*.634),(-1.162,h+hat),
              (-.628,h+hat),(-.549,h+.031)],'fleetcoat')
    o.box((.172,-.914,h+hat+.004),(1.185,.419,.027),'char',.008)
    for i in range(15):o.box((-.362+i*.076,-.91,h+hat+.024),(.024,.398,.02),'gunmetal')
    stack(o,1.139,-.899,h,.647 if plus else .515,.056)
    if plus:
        for s in sides():cooler(o,s*1.028,-.903,h+.19,.53,.291,s,6)
        precleaner(o,-.743,-.953,h+hat,.141,.29)
        rail(o,(1.369,-.326,.536),(1.369,1.278,.536),.785)
        o.box((.808,.321,.729),(.593,.742,.36),'fleetcoat',.026)
        o.box((.808,.321,.904),(.62,.784,.071),'fleetstripe',.017)
        o.box((1.121,.312,.804),(.036,.119,.096),'plate')
    else:
        plated_tube(o,[(1.313,.428,.55),(1.313,.428,.771),(1.313,.382,.842),
            (1.313,-.198,.842),(1.313,-.263,.771),(1.313,-.263,.55)],.019,'blacksteel')

def quarry_drive(o,kit):
    tier=kit['tier']
    # The short Wapiti cowling stays low. The larger series gets a wedge
    # bonnet that opens from behind the cab, and a separate filter bank.
    if tier in (7,8):
        for s in sides():
            o.side(s*1.512,.032,[(-2.173,.571),(-1.907,.751),(-.572,.714),
                (-.58,.641),(-1.888,.657),(-2.132,.432)],'fleetstripe')
        if tier==7:return
        o.side(-1.279,.362,[(-1.937,.665),(-1.844,1.056),(-1.576,1.121),
               (-.587,1.121),(-.478,1.033),(-.478,.664)],'fleetcoat')
        cooler(o,-1.478,-1.114,.885,1.047,.324,-1,6)
        o.box((-.962,-2.208,.873),(.529,.285,.039),'blacksteel',.012)
        rail(o,(-1.164,-2.177,.876),(.164,-2.177,.876),.536)
        return
    height=1.41 if tier==10 else 1.633
    o.side(-.021,1.427,[(-2.071,.961),(-2.071,1.113),(-1.666,height),
           (-.81,height),(-.599,height-.219),(-.599,.959)],'fleetcoat')
    o.box((-.021,-1.242,height+.002),(1.209,.695,.038),'blacksteel',.009)
    for i in range(11):
        o.box((-.566+i*.109,-1.242,height+.031),(.042,.649,.028),'plate',0,(0,24,0))
    for s in sides():
        # Latches and louvers sit on the outboard face, clear of the intake.
        o.side(s*1.255,.44,[(-1.881,.629),(-1.794,.931),(-1.603,1.049),
            (-.699,1.049),(-.492,.881),(-.492,.631)],'fleetcoat')
        cooler(o,s*1.481,-1.135,.85,1.002,.261,s,5)
        o.box((s*1.511,-.784,.541),(.018,.269,.074),'fleetstripe',.006)
        o.box((s*1.521,-.775,.566),(.015,.186,.017),'steel')
        if tier==11:
            # Lower rock deflector with a replaceable debris rail.
            o.side(s*1.552,.144,[(-2.166,-.197),(-2.083,.032),(-.692,.027),(-.486,-.204)],'plate')
            for j in range(4):o.box((s*1.631,-.864-.299*j,-.091),(.026,.209,.051),'fleetstripe')
    if tier==11:
        # Oil cooler on the hood back with its own perforated grille.
        o.box((-.012,-1.802,1.396),(1.322,.238,.471),'blacksteel',.019,(-14,0,0))
        for j in range(12):o.box((-.594+j*.108,-1.939,1.42),(.023,.034,.431),'web',0,(-14,0,0))
        for s in sides():o.box((s*.65,-1.808,1.398),(.056,.3,.491),'fleetstripe',.009,(-14,0,0))

def radiator(o,at,r):
    # Horizontal reversible-fan brush guard. The grille is static.
    x,y,z=at
    o.cyl(at,r,.086,'plate',Z,24,.014)
    o.cyl((x,y,z+.052),.928*r,.026,'char',Z,24)
    for n in range(-6,7):
        t=n*r*.131
        span=2*math.sqrt((r*.931)**2-t*t)
        o.box((x+t,y,z+.081),(.013,span,.019),'web')
    for n in (-1,1):o.box((x,y+n*r*.314,z+.102),(r*1.81,.025,.019),'gunmetal')

def mining_drive(o,kit):
    tier=kit['tier'];summit=tier>=14;large=tier>=15
    continental=tier==16
    h={12:.964,13:1.146,14:1.276,15:1.41,16:1.534}[tier]
    # Square recoil casting with an angled rear bulkhead and a real step
    # between the ballast blocks and the forward power unit.
    tail=-3.031 if continental else -2.914
    width=1.533 if summit else 1.475
    back=.738 if tier==12 else h-.093
    corners=[(-width,-2.39),(-width+.238,tail+.161),(-.974,tail),(.974,tail),
             (width-.238,tail+.161),(width,-2.39),(width,-1.778),(-width,-1.778)]
    def ring(z,k):
        return [(x*k,-1.781+(y+1.781)*k,z) for x,y in corners]
    o.loops([ring(-.091,.984),ring(.049,1),ring(back-.144,1),ring(back,.969)],
        ['jaw','fleetcoat','fleetcoat'])
    o.box((0,tail-.02,back*.58),(1.753,.071,.407),'blacksteel',.024)
    stencil(o,(0,tail-.06,back*.58),X,Z,'GANNET',.228)
    o.box((0,tail-.018,.123),(1.787,.05,.073),'fleetstripe')
    for s in sides():
        # Recessed lights and wraparound cheek straps.
        o.box((s*1.117,tail+.069,back*.648),(.287,.096,.291),'plate',.018,(0,0,s*26))
        for j in range(2):o.box((s*1.143,tail+.022,back*.648-.052+j*.105),(.214,.032,.076),
            'stop' if j==0 else 'amber',.009,(0,0,s*26))
        o.side(s*(width+.006),.038,[(-2.381,.026),(-2.394,back-.147),
                 (-2.107,back-.142),(-2.021,.029)],'gunmetal')
        for j in range(3):o.box((s*(width+.032),-2.252,.213+j*(back-.364)/2),(.016,.233,.074),
            'fleetstripe',0,(-17,0,0))
    o.box((0,-1.238,h*.49),(width*1.993,1.686,h*.997),'fleetcoat',.064)
    o.box((0,-1.256,h-.008),(width*2,1.717,.092),'plate',.018)
    for s in sides():
        x=width*s
        o.box((x,-1.253,.464*h),(.038,1.559,.89*h),'seal',.014)
        o.box((x+s*.021,-1.242,.469*h),(.029,1.496,.84*h),'fleetcoat',.009)
        # The serial plate sits between twin cooling banks, visible at distance.
        o.box((x+s*.058,-1.253,.273*h),(.049,1.424,.267*h),'blacksteel',.011)
        stencil(o,(x+s*.086,-1.253,.273*h),(0,s,0),Z,kit['badge'],
            .142 if tier==12 else .165,'etched',.756)
        o.box((x+s*.048,-1.255,.098*h),(.019,1.464,.069),'fleetstripe')
        if summit:
            for n in (-1,1):cooler(o,x+s*.061,-1.257+n*.366,.676*h,.693,.351*h,s,9)
        else:cooler(o,x+s*.061,-1.253,.676*h,1.408,.341*h,s,7)
    # Engine roofs have their own service lids, not a stretched counterweight.
    k=.191 if tier==12 else .318 if tier==13 else .421 if tier==14 else .543 if tier==15 else .679
    w=1.104 if large else .846
    roof=h+k
    o.side(0,2*w,[(-2.139,h+.017),(-2.131,h+k*.674),(-1.913,roof),(-.711,roof),
                        (-.553,roof-.112),(-.553,h+.013)],'fleetcoat')
    for s in sides():
        if tier>=13:cooler(o,s*(w+.017),-1.405,h+k*.551,.992,k*.65,s,4 if tier<15 else 7)
        o.box((s*(w-.034),-1.287,roof+.013),(.047,1.235,.043),'gunmetal')
    for j in range(2 if summit else 1):
        x=(j-.5)*.81 if summit else 0
        radiator(o,(x,-1.445,roof+.021),.376 if summit else .416)
    if tier<15:
        stack(o,1.123,-.976,h+.032,.719 if tier==12 else .972)
        if tier>12:stack(o,1.123,-1.482,h+.032,.951)
        precleaner(o,-1.152,-1.167,h+.031,.187,.342 if tier==12 else .474)
        if tier==14:precleaner(o,-1.152,-1.706,h+.032,.186,.468)
    else:
        for s in sides():
            stack(o,s*.921,-.854,roof+.011,.762 if continental else .612,.091)
            precleaner(o,s*1.281,-1.541,h+.03,.133,k+.234)
    if tier>=13:
        # Checkered service landing across the counterweight and fold-down
        # access ladder over the outside cheek. No ladder through the badge.
        deck=back+.065
        o.box((0,-2.389,deck-.029),(2.559,.639,.077),'gunmetal',.017)
        for j in range(9):o.box((0,-2.664+.068*j,deck+.017),(2.51,.024,.023),'web')
        c='fleetcoat' if summit else 'blacksteel'
        rail(o,(-1.211,-2.661,deck),(1.211,-2.661,deck),.837,c,.045)
        rail(o,(1.225,-2.588,deck),(1.225,-2.04,deck),.837,c,.045)
        # Mount the ladder clear of the lights and the projecting fittings.
        for j in (-1,1):
            y=-2.267+j*.27
            plated_tube(o,[(-width+.101,y,.007),(-width-.173,y,.007),(-width-.204,y,.091),
                (-width-.204,y,deck+.594),(-width-.153,y,deck+.714),(-1.325,y,deck+.71),
                (-1.205,y,deck+.631),(-1.205,y,deck-.04)],.024,c)
            o.rod((-width-.194,y,deck-.213),(-width+.092,y,deck-.213),.027,'plate')
        count=round(deck/.279)
        for j in range(count):
            z=.065+(deck-.104)*j/(count-1)
            o.box((-width-.206,-2.267,z),(.095,.575,.047),'plate',.006)
            o.box((-width-.235,-2.267,z+.023),(.055,.523,.011),'worn')
    if not summit:return
    # Walkway cantilevered outside the cooling intakes. The left side stops
    # behind the cab door and has an open gap above the service ladder.
    for s in sides():
        x=s*(width+.211);stop=-.442
        if s>0:stop=.139
        a=-1.943;b=stop
        for y in (a+.057,(a+b)*.5,b-.057):
            o.bar((s*(width-.049),y,h-.231),(x+s*.054,y,h+.006),.059,'plate')
        o.box((x,(a+b)*.5,h+.016),(.488,b-a+.063,.073),'gunmetal',.008)
        o.box((x+s*.22,(a+b)*.5,h+.065),(.048,b-a+.084,.144),'fleetcoat',.009)
        for j in range(6):o.box((x+s*(j-2.5)*.065,(a+b)*.5,h+.062),(.023,b-a,.018),'web')
        rail(o,(x+s*.209,a,h+.09),(x+s*.209,b,h+.09),.857,c,.044)
        o.box((x+s*.237,(a+b)*.5,h+.103),(.013,(b-a)*.714,.045),'fleetstripe')
    if not continental:return
    # A separate low right-side cooling house with its own service steps.
    o.box((.939,.563,1.243),(.86,1.336,.434),'fleetcoat',.016)
    cooler(o,1.396,.607,1.266,1.008,.281,1,6)
    o.box((.946,.584,1.467),(.86,1.039,.067),'blacksteel',.01)
    for j in range(7):o.box((.949,.162+j*.137,1.507),(.769,.064,.035),'web',0,(16,0,0))
    rail(o,(1.401,.167,1.398),(1.401,1.259,1.398),.736,'fleetcoat')
    for s in sides():
        x=s*1.235
        o.box((x,-2.584,2.279),(.317,.166,.149),'plate',.011)
        for j in (-1,1):worklight(o,(x+j*.084,-2.501,2.284),.119)

def loader_service(o,kit):
    tier=kit['tier']
    if tier==5:return
    # Grouse 90 gets a hinged debris screen and grab rail. The Bison has a
    # reversible fan pack and an outside rollover frame for the high face.
    bison=tier==9
    z=3.377 if bison else 3.079
    width=1.033 if bison else .833
    o.side(0,width*2,[(-3.167,2.517),(-3.014,z-.171),(-2.761,z),
                       (-1.948,z),(-1.761,z-.114),(-1.761,2.689)],'fleetcoat')
    for s in sides():
        x=width*s
        cooler(o,x+s*.018,-2.397,.5*(2.784+z),.982,z-2.831,s,8 if bison else 4)
        if bison:
            plated_tube(o,[(s*1.084,-.841,1.906),(s*1.084,-.841,3.321),
                (s*.953,-.841,3.81),(s*.811,-.841,3.963),(s*.741,-.841,3.971),
                (s*.674,-.841,3.837)],.057,'blacksteel',9)
            o.bar((s*1.077,-.857,2.955),(s*.939,-1.404,2.682),.081,'fleetstripe')
        rail(o,(x,-2.936,z-.128),(x,-1.894,z-.128),
            .651 if bison else .434,'fleetcoat' if bison else 'blacksteel')
    if bison:
        for s in sides():radiator(o,(s*.437,-2.36,z+.01),.368)
        o.box((0,-.843,3.991),(1.602,.102,.083),'blacksteel',.012)
        o.box((0,-3.039,2.945),(1.743,.106,.392),'plate',.009,(-11,0,0))
        for k in range(17):o.box(((k-8)*.097,-3.105,2.956),(.043,.042,.378),'blacksteel',0,(-11,0,0))
    else:
        o.box((0,-2.346,z+.007),(1.423,.653,.042),'blacksteel',.011)
        for j in range(11):o.box((.117*(j-5),-2.345,z+.031),(.044,.621,.041),'gunmetal',0,(0,25,0))
