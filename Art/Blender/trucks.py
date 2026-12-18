"""Work trucks. The cab has two skins and individual exterior glass panes, leaving
an open view through the windscreen from the driver's seat. All dimensions in metres.
"""
PALETTE.update(ash='b9b4a2', maroon='773e32',maroonlip='874a3a',ivory='cbc6b7',
    oldgreen='2f4b45',feldspar='454a46',mudflap='34312e',crewbed='333733',
    safari='806548',linen='92816a', seat='393b38', ironblack='282e30',
    line='252824',dial='baccbb', foglamp='d2d3bb',chromeplate='aaa9a1')

def ladder(o,wheelbase,length,high=False):
    for s in sides():
        o.side(s*.431,.14,[(-length*.5+.17,.482),(-2.41,.507),(-2.11,.607),(-1.56,.607),(-.994,.454),
            (1.28,.454),(1.62,.582),(2.244,.618),(length*.5-.069,.614),(length*.5-.069,.416),(2.1,.423),
            (1.76,.41),(1.097,.286),(-1.123,.289),(-1.56,.412),(-1.973,.433),(-2.39,.343),(-length*.5+.17,.343)],'forge')
        for t in sides():
            y=t*wheelbase*.5
            o.rod((s*.394,y-.372,.373),(s*.799,y,.425),.035,'plate')
            o.rod((s*.394,y+.308,.397),(s*.786,y,.436),.035,'plate')
            strut(o,(s*.681,y-.118,.372),(s*.631,y-.172,.894),.047,'ochrepaint' if high else 'red',t>0 or high)
            if t<0:
                for j in range(4):
                    span=.688-.082*j
                    plated_tube(o,[(s*.503,y-span,.491),(s*.503,y-span*.5,.375-.01*j),(s*.503,y,.338-.01*j),
                        (s*.503,y+span*.5,.375-.01*j),(s*.503,y+span,.491)],.011,'web',6)
    for t in sides():
        y=t*wheelbase*.5
        o.cyl((0,y,.432),.063,1.719,'plate',X,12)
        o.lathe((0,y,.427),[(-.237,.061),(-.165,.103),(-.078,.156),(.057,.152),(.173,.097),(.231,.072)],'forge',X,16)
    o.rod((0,-1.864,.421),(0,1.775,.412),.048,'steel',10)
    for y in (-2.61,-1.151,-.197,.917,2.443):
        o.box((0,y,.431),(.86,.115,.144),'blacksteel',.01)
    o.box((.516,-.312,.432),(.343,1.653,.22),'gunmetal',.058)
    for y in (-.94,.301):o.box((.523,y,.421),(.361,.059,.256),'blacksteel',.014)
    plated_tube(o,[(-.348,1.627,.517),(-.352,.748,.329),(-.37,-.931,.328),(-.244,-1.52,.653),(-.231,-2.31,.676),(-.69,-2.622,.426)],.036,'steel',10)
    o.cyl((-.369,-.22,.338),.122,1.024,'gunmetal',Y,14,.024)
    o.cyl((-.692,-2.73,.399),.053,.42,'zinc',Y,18,.005)
    o.cyl((-.692,-2.943,.399),.043,.009,'tyre',Y,14)

def pickup_cab(o,back,paint,lip,expedition):
    # Taper the pillars inward above the belt line. The door glass shares the same
    # profile as the rubber seal, with a second stepped edge for the stainless trim.
    pane=o.child('Laminated',(0,0,0))
    mirror=o.child('Mirrors',(0,0,0))
    def xside(z):return .979-.219*(z-1.283)
    def point(s,y,z,d=0):return (s*(xside(z)+d),y,z)
    def edge(s,profile,d,c,thick):
        plated_tube(o,[point(s,y,z,d) for y,z in profile],thick,c,8)
    def glass(s,pts):
        pane.poly([point(s,y,z,-.014) for y,z in pts],'glass',(0,0,1.317))
        edge(s,pts+[pts[0]],-.002,'blacksteel',.018)
    fairing(o,[(back-.034,.797,2.018,.025),(back+.014,.828,2.035,.051),(.005,.839,2.05,.057),
           (.61,.838,2.044,.06),(.753,.807,2.025,.047),(.81,.781,2.008,.023)],lip,24,.391)
    o.box((0,back,1.037),(1.873,.059,.716),paint,.022)
    o.box((0,back+.063,1.963),(1.638,.057,.098),paint,.014,(-7,0,0))
    pane.poly([(-.854,back-.011,1.324),(.854,back-.011,1.324),(.784,back+.039,1.946),(-.784,back+.039,1.946)],'glass',(0,.27,1.58))
    o.box((0,back+.052,1.89),(1.596,.049,.02),'rubber')
    for k in (-1,1):
        o.bar((k*.235,back-.013,1.303),(k*.235,back+.039,1.949),.021,'rubber')
        o.box((k*.242,.025,2.099),(.037,1.041,.014),paint,.004)
    o.box((0,back-.021,2.012),(.308,.039,.066),'tailglass',.014)
    for k in range(7):o.box(((k-3)*.034,back-.044,2.012),(.026,.008,.031),'stop')
    # The panoramic windscreen has a shallow bow across its width.
    def windshield(u,v):
        return (u*(.914-.131*v),1.363-.603*v-.063*u*u,1.324+.686*v-.012*u*u)
    for i in range(12):
        a=i/6-1;b=a+1/6
        pane.poly([windshield(a,0),windshield(b,0),windshield(b,1),windshield(a,1)],'glass',(0,0,1.118))
    for f in [0,1]:plated_tube(o,[windshield(a/6-1,f) for a in range(13)],.017,'black',7)
    # Each beam blade follows the bow of the glass. Its own pivot lets it
    # pitch on the sprung arm as it moves up the narrower part of the screen.
    N=V((0,.686,.603)).normalized()
    U=V((0,-.603,.686)).normalized()
    def point_on_screen(x,h):
        # Project to the curved panel, using the same basis as the motion rig.
        u=x/.914
        for k in range(3):
            v=(h-.032593*u*u)/.913326
            u=x/(.914-.131*v)
        return V((x,1.363,1.324))+U*h-N*(.055222*u*u)
    for side,x in [('L',-.722),('R',.104)]:
        def contact(r):
            return point_on_screen(x+cos(.089)*r,.043+sin(.089)*r)
        socket=contact(0)+N*.033
        mid=contact(.388)+N*.015
        blade_axis=(contact(.712)-contact(.064)).normalized()
        o.cyl(socket-N*.013,.026,.059,'blacksteel',N,12,.002)
        arm=o.child('Wiper'+side,socket)
        arm.cyl((0,0,0),.019,.025,'rubber',N,9,.003)
        tip=mid+N*.039-socket
        elbow=tip*.435+N*.009
        arm.bar(tip*.023,elbow,.017,'blacksteel',.014,.003)
        arm.rod(elbow,tip,.006,'blacksteel',7)
        arm.cyl(tip,.012,.018,'rubber',U,9)
        leaf=o.child('Blade'+side,mid)
        leaf.bar(-blade_axis*.324,blade_axis*.324,.011,'rubber',.012,.002)
        leaf.bar(-blade_axis*.306+N*.008,blade_axis*.306+N*.008,.009,'blacksteel',.011)
        for branch in (-1,1):
            leaf.rod(blade_axis*.267*branch+N*.009,blade_axis*.116*branch+N*.021,.0045,'blacksteel',6)
            leaf.rod(blade_axis*.116*branch+N*.021,N*.028,.005,'blacksteel',6)
        leaf.rod(N*.021,N*.038,.009,'blacksteel')
    for s in sides():
        # A, B and C pillars and the full-length sill casting.
        edge(s,[(1.312,1.287),(.851,1.948),(.761,2.015)],-.005,paint,.051)
        edge(s,[(back,1.28),(back+.046,1.888),(back+.099,2.032)],0,paint,.065)
        edge(s,[(back+.058,1.998),(.747,1.998)],0,paint,.037)
        edge(s,[(back-.013,1.272),(1.29,1.284)],-.008,paint,.056)
        edge(s,[(.014,1.286),(.014,1.996)],-.014,'blacksteel',.054)
        glass(s,[(.067,1.307),(1.23,1.307),(.791,1.921),(.698,1.963),(.068,1.962)])
        glass(s,[(back+.084,1.307),(-.046,1.307),(-.056,1.963),(back+.17,1.963),(back+.112,1.902)])
        if back<-.64:edge(s,[(back+.283,1.31),(back+.31,1.95)],.002,'black',.014)
        edge(s,[(back+.042,1.287),(1.223,1.299)],.021,'blacksteel',.018)
        o.side(s*.913,.164,[(back,.493),(1.188,.498),(1.25,1.278),(back,1.278)],paint)
        # Character line, folded lower return, seam and rub strip on the door skin.
        for y0,y1 in [(back+.03,-.007),(.013,1.17)]:
            width=y1-y0;y=(y0+y1)*.5
            o.box((s*.999,y,.922),(.027,width,.633),paint,.013)
            o.box((s*1.008,y,1.173),(.019,width-.042,.015),lip,.004)
            o.box((s*1.012,y,.691),(.019,width-.044,.093),'forge' if expedition else 'crewbed',.008)
            o.box((s*1.023,y,.711),(.011,width-.048,.014),'web')
            o.box((s*1.006,y0,.916),(.009,.009,.689),'char')
            o.box((s*1.011,y0+.191,1.149),(.019,.187,.056),'char',.009)
            o.box((s*1.033,y0+.195,1.156),(.041,.171,.036),'rim' if not expedition else 'blacksteel',.009)
            o.cyl((s*1.037,y0+.117,1.115),.013,.018,'gunmetal',X,10)
        o.box((s*.954,.097,.505),(.116,2.12,.108),'forge',.022)
        o.box((s*1.023,.022,.388),(.268,2.361,.068),'blacksteel',.022)
        for k in range(3):
            o.box((s*(.96+k*.069),.021,.427),(.024,2.284,.009),'gunmetal',.002)
            o.bar((s*.734,-.736+k*.763,.54),(s*1.04,-.736+k*.763,.382),.053,'gunmetal')
        # Foldaway mirrors and signal repeater.
        o.side(s*.995,.062,[(.882,1.287),(1.257,1.286),(1.063,1.566)],'char')
        o.bar((s*1.019,1.117,1.34),(s*1.183,1.064,1.412),.062,'forge')
        o.box((s*1.149,1.092,1.461),(.22,.114,.155),'blacksteel',.033,(2,0,s*15))
        mirror.box((s*1.149,1.032,1.466),(.187,.016,.127),'shine',.007,(2,0,s*15))
        o.box((s*1.168,1.149,1.451),(.173,.022,.026),'amber',.006,(2,0,s*15))
        for y in (-.386,.483):
            if y<back+.2:continue
            o.box((s*.432,y,.818),(.596,.504,.189),'seat',.067)
            o.box((s*.437,y-.266,1.123),(.536,.141,.651),'leatherette',.051,(-11,0,0))
            o.box((s*.436,y-.339,1.578),(.342,.147,.235),'seat',.051)
    # Driver's view sits behind the instrument binnacle.
    o.box((0,.14,.51),(1.826,2.248,.107),'black')
    o.box((0,1.064,1.13),(1.829,.426,.322),'leatherette',.068)
    o.box((-.458,.873,1.212),(.58,.189,.237),'rubber',.079)
    for k in [-1,1]:
        x=-.458+k*.106
        o.cyl((x,.769,1.238),.09,.066,'rim',Y,24,.006)
        o.cyl((x,.733,1.238),.081,.007,'char',Y,24)
        for j in range(33):
            a=rad(-120+j*7.5)
            r=.065 if j%4==0 else .071
            o.rod((x+sin(a)*r,.727,1.238+cos(a)*r),(x+sin(a)*.076,.727,1.238+cos(a)*.076),
                  .0016 if j%4==0 else .00081,'dial' if k<0 or j<25 else 'amber',5)
            if j%4==0:stencil(o,(x+sin(a)*.051,.724,1.238+cos(a)*.051),X,Z,str(j*5 if k<0 else j//4),.008,'dial')
        o.box((x,.726,1.213),(.061,.011,.017),'liquid')
        stencil(o,(x,.719,1.213),X,Z,'KM H' if k<0 else 'RPM',.009,'dial')
        needle=o.child('Needle' if k<0 else 'Tach',(x,.714,1.238))
        needle.bar((0,0,-.014),(0,0,.064),.0047,'reflector')
        needle.cyl((0,-.003,0),.011,.011,'zinc',Y,12)
    o.box((0,.823,1.148),(.353,.118,.264),'plate',.022)
    o.box((0,.751,1.168),(.324,.044,.195),'char',.014)
    nav=o.child('NavPanel',(0,.727,1.168))
    nav.poly([(-.146,0,-.079),(.146,0,-.079),(.146,0,.079),(-.146,0,.079)],'liquid')
    for j in range(4):
        o.box((-.106+.071*j,.735,1.043),(.062,.013,.02),'rubber',.004)
        o.box((-.105+.071*j,.727,1.043),(.029,.006,.004),'dial')
    for x in (.33,.636,-.802):
        o.box((x,.847,1.201),(.166,.045,.108),'blacksteel',.02)
        for j in range(5):o.box((x,.818,1.167+j*.017),(.144,.023,.006),'gunmetal')
    for x in (-.144,.144):o.cyl((x,.744,1.044),.021,.067,'web',Y,14,.004)
    o.rod((-.455,1.021,1.062),(-.455,.634,1.181),.057,'tire')
    hub=o.child('Helm',(-.455,.623,1.189))
    plated_tube(hub,[(.186*cos(a*pi/22),.041*sin(a*pi/22),.181*sin(a*pi/22)) for a in range(45)],.016,'rubber',8)
    for a in (11,169,270):
        hub.bar((0,0,0),(.181*cos(rad(a)),.041*sin(rad(a)),.178*sin(rad(a))),.041,'plate')
    hub.cyl((0,0,0),.062,.052,'forge',Y,14)
    hub.cyl((0,-.031,0),.046,.012,'rim',Y,14)
    o.box((0,.72,1.886),(.275,.061,.073),'forge',.017)
    mirror.box((0,.686,1.885),(.252,.013,.057),'shine',.004)
    o.rod((0,.761,2.006),(0,.74,1.911),.012,'black')

def pickup_clip(o,paint,lip,expedition):
    # The engine cradle is narrow enough to leave the front wheels room to steer.
    fairing(o,[(1.105,.641,.843,.326),(2.35,.627,.844,.346),(2.637,.594,.879,.293)],'forge',16,.442)
    fairing(o,[(1.251,.918,1.264,.056),(1.351,.963,1.278,.074),(1.617,.963,1.282,.072),
        (2.282,.949,1.259,.071),(2.508,.923,1.236,.064),(2.655,.863,1.207,.051),
        (2.708,.783,1.195,.037)],paint,32,.44)
    # Narrow break between hood and fender and a pressed central power bulge.
    fairing(o,[(1.385,.509,1.329,.014),(1.472,.511,1.352,.018),(1.651,.514,1.356,.021),
        (2.329,.429,1.311,.031),(2.601,.376,1.275,.009)],lip,20,.491)
    o.box((0,2.519,.914),(1.893,.294,.614),paint,.094)
    o.box((0,2.677,.938),(1.289,.111,.533),'blacksteel',.043)
    o.box((0,2.73,.944),(1.206,.024,.446),'char',.011)
    for i in range(15):o.box(((i-7)*.079,2.747,.949),(.023,.023,.393),'forge')
    for i in range(5):
        o.box((0,2.776,.768+i*.087),(1.207,.051,.043),'gunmetal' if expedition else 'rim',.012)
        o.box((0,2.795,.759+i*.087),(1.19,.016,.008),'web')
    o.box((0,2.801,.942),(.423,.021,.138),'blacksteel',.009)
    stencil(o,(0,2.814,.942),(-1,0,0),Z,"GANNET",.074,'etched')
    for s in sides():
        # A pressed steel fender, following the curve of the wheel well.
        arc=[(1.83+.567*sin(rad(a)),.442+.567*cos(rad(a))) for a in range(84,-85,-7)]
        o.side(s*.862,.264,[(1.156,.502),(1.17,1.285),(1.383,1.291),(2.256,1.269),(2.527,1.227),
            (2.643,1.151),(2.622,.674),(2.489,.499)]+arc,paint)
        o.side(s*.978,.051,[(1.196,1.26),(1.698,1.249),(2.099,1.219),(2.533,1.141),
               (2.611,1.053),(2.641,1.19),(1.615,1.292),(1.22,1.307)],lip)
        plated_tube(o,[(s*.701,1.304,1.346),(s*.708,1.937,1.331),(s*.71,2.438,1.304),(s*.666,2.611,1.26)],.006,'ironblack',6)
        o.box((s*.995,1.342,1.127),(.028,.251,.086),'forge',.012)
        stencil(o,(s*1.013,1.342,1.127),(0,s,0),Z,'V8' if expedition else '4WD',.05)
        o.box((s*.816,2.609,.996),(.387,.187,.321),'blacksteel',.05,(0,0,-s*13))
        o.box((s*.808,2.679,.986),(.35,.111,.248),'web',.036,(0,0,-s*13))
        for j in range(2):
            x=s*(.73+j*.129); y=2.746-j*.027
            o.cyl((x,y,.999),.067,.026,'char',Y,20)
            o.cyl((x,y+.012,.999),.053,.035,'cold',Y,18,.007)
            o.cyl((x,y+.03,.999),.033,.006,'foglamp',Y,14)
        o.box((s*.958,2.584,1.034),(.127,.142,.122),'amber',.031,(0,0,-s*22))
        for z in (.899,1.104):o.box((s*.795,2.747,z),(.32,.017,.02),'ice',.007,(0,0,-s*13))
    # Three-part bumper, tie-downs, skids and recovery winch.
    o.box((0,2.664,.598),(1.987,.284,.217),'ironblack' if expedition else 'web',.062)
    o.box((0,2.605,.461),(1.763,.183,.132),'forge',.04,(21,0,0))
    o.box((0,2.787,.602),(1.126,.069,.151),'char',.017)
    for k in (-1,1):
        o.box((k*.714,2.794,.611),(.213,.032,.104),'ironblack',.014)
        o.box((k*.714,2.813,.617),(.155,.019,.066),'foglamp',.008)
        plated_tube(o,[(k*.34,2.806,.623),(k*.433,2.904,.623),(k*.471,2.908,.573),(k*.473,2.775,.53)],.02,'red')
    if expedition:
        o.cyl((0,2.803,.627),.085,.524,'blacksteel',X,16)
        o.cyl((0,2.811,.63),.096,.32,'roadsoil',X,18)
        for k in range(14):o.cyl(((k-6.5)*.02,2.815,.632),.099,.009,'tow',X,18)
        for s in sides():
            plated_tube(o,[(s*.548,2.684,.41),(s*.57,2.897,.67),(s*.563,2.923,.99),
                            (s*.487,2.917,1.126),(s*.405,2.904,1.14),(0,2.904,1.14)],.029,'plate',10)
            o.rod((s*.298,2.899,.688),(s*.298,2.903,.572),.023,'steel')
            o.rod((s*.59,2.924,.927),(s*.998,2.799,.927),.019,'plate')
            o.rod((s*.975,2.798,.934),(s*.971,2.693,.69),.02,'plate')
    else:
        o.box((0,2.838,.611),(.336,.027,.141),'black',.011)
        o.box((0,2.858,.611),(.316,.013,.123),'cream',.005)
        stencil(o,(0,2.866,.611),(-1,0,0),Z,'GS 486',.061,'blacksteel')

def pickup_bed(o,back,paint,lip,rally,cargo):
    length=back+2.911; mid=back-length*.5-.058
    o.box((0,mid,.758),(1.817,length,.126),'forge',.024)
    for i in range(19):
        o.box(((i-9)*.088,mid,.832),(.051,length-.066,.027),'crewbed',.007)
    o.box((0,back-.096,1.069),(1.838,.078,.516),paint,.023)
    o.box((0,back-.155,1.069),(1.673,.044,.481),'crewbed',.012)
    arc=[(-1.83+.564*sin(rad(a)),.442+.564*cos(rad(a))) for a in range(84,-85,-7)]
    for s in sides():
        o.side(s*.917,.167,[(back-.069,.504),(back-.069,1.318),(-2.846,1.315),(-2.942,1.26),(-2.933,.576),
            (-2.782,.502),(-2.438,.502)]+arc[::-1],paint)
        o.box((s*.929,mid,1.323),(.161,length,.053),'crewbed',.018)
        o.box((s*.829,mid,1.068),(.028,length-.057,.477),'crewbed',.009)
        o.box((s*1.001,mid,1.209),(.011,length-.092,.018),lip,.004)
        for y in (-2.774,back-.225):
            o.box((s*.914,y,1.351),(.067,.114,.01),'char')
        o.box((s*.754,-1.826,.937),(.22,1.057,.343),'crewbed',.088)
        o.box((s*.913,-2.913,.978),(.193,.123,.516),'tailglass',.04)
        for j in range(6):
            c='cream' if j==2 else 'stop' if j!=4 else 'amber'
            o.box((s*.915,-2.974,.808+j*.07),(.143,.027,.044),c,.011)
            o.box((s*1.004,-2.909,.808+j*.07),(.011,.077,.038),c,.004)
        for t in sides():
            xout=1.104 if rally else 1.077
            quarter(o,s,1.83*t,.442,.691,xout,.638 if rally else .609,.551,88,'crewbed' if cargo or rally else paint,24)
            quarter(o,s,1.83*t,.442,xout-.056,xout+.002,.56,.535,88,'rubber',24)
            o.box((s*.906,1.83*t-.59,.405),(.325,.032,.408),'mudflap',.012,(-6,0,0))
            o.box((s*.903,1.83*t-.628,.243),(.306,.013,.043),'plate',.004,(-6,0,0))
            if cargo or rally:
                for a in range(-74,76,26):
                    o.cyl((s*(xout+.003),1.83*t+.592*sin(rad(a)),.442+.592*cos(rad(a))),.011,.011,'zinc',X,8)
    o.box((0,-2.908,1.06),(1.625,.116,.506),paint,.026)
    o.box((0,-2.968,1.049),(1.52,.034,.208),lip,.015)
    o.box((0,-2.986,1.229),(.352,.036,.088),'crewbed',.015)
    o.box((0,-3.008,1.244),(.244,.021,.033),'rim',.007)
    o.box((0,-2.911,1.319),(1.662,.121,.051),'blacksteel',.013)
    stencil(o,(0,-2.988,1.048),X,Z,'GANNET',.13,'blacksteel' if cargo else 'rim',1.21)
    o.box((0,-2.955,.653),(2.003,.292,.215),'gunmetal' if rally else 'web',.049)
    o.box((0,-3.051,.743),(1.922,.169,.076),'blacksteel',.018)
    o.box((0,-3.107,.639),(.341,.021,.145),'blacksteel',.008)
    o.box((0,-3.123,.639),(.316,.013,.123),'cream',.005)
    stencil(o,(0,-3.131,.639),X,Z,'FR 330' if rally else 'LD 886' if cargo else 'GS 486',.062,'blacksteel')
    o.box((0,-2.967,.446),(.125,.383,.098),'plate',.011)
    o.cyl((0,-3.107,.516),.038,.079,'rim',Z,14,.015)
    # Welded rack. The rally truck carries a strapped spare and jerry cans.
    y=back-.296
    for s in sides():
        plated_tube(o,[(s*.874,y-.536,1.318),(s*.779,y,2.044),(s*.682,y,2.134),
            (0,y,2.134)],.036,'blacksteel' if rally else 'gunmetal',10)
        o.rod((s*.819,y+.051,1.287),(s*.772,y,2.057),.026,'plate')
    for z in [1.542,1.843,2.063]:o.bar((-.778,y,z),(.778,y,z),.025,'forge')
    if rally:
        for j in range(5):
            x=(j-2)*.284
            o.cyl((x,y,2.227),.113,.122,'blacksteel',Y,22,.014)
            o.cyl((x,y+.062,2.227),.095,.024,'ice',Y,22,.006)
            o.cyl((x,y+.074,2.227),.063,.009,'foglamp',Y,22)
        wheel(o,(-.275,-1.942,1.316),.461,.303,'rim',28,-1,'trail')
        for s in (-1,1):
            o.bar((-.478,-1.946,1.7),(-.646,-1.942+s*.65,.828),.028,'tow',.055)
        for j in range(2):
            yc=-1.472-j*.414
            o.box((.394,yc,1.098),(.234,.39,.5),'redoxide',.038)
            o.cyl((.394,yc+.137,1.353),.047,.046,'forge',Z,12,.009)
            plated_tube(o,[(.39,yc-.117,1.341),(.39,yc-.081,1.418),(.39,yc+.072,1.408),(.39,yc+.095,1.32)],.017,'redoxide')
            for k in [-1,1]:o.bar((.512,yc+k*.151,.921),(.512,yc-k*.151,1.283),.021,'fadedred')
    else:
        if cargo:
            for side in [-1,1]:
                for k in [-1,1]:
                    o.bar((side*.899,y-.908+k*.781,1.316),(side*.836,y-.908+k*.781,2.084),.052,'plate')
                o.bar((side*.838,y+.076,2.086),(side*.838,-2.868,2.086),.052,'plate')
            for yy in (-2.821,y-.084):o.bar((-.873,yy,2.102),(.872,yy,2.102),.056,'gunmetal')
            o.cyl((0,-2.682,2.192),.083,1.323,'blacksteel',X,12,.01)
            o.cyl((0,-2.689,2.238),.074,1.263,'amber',X,12)
        o.box((0,y-.175,1.092),(1.562,.582,.49),'web',.025)
        o.box((0,y-.175,1.36),(1.836,.648,.095),'rim',.027)
        for i in range(18):o.box(((i-8.5)*.096,y-.174,1.411),(.017,.531,.011),'web',.004)
        for s in sides():o.box((s*.657,y-.471,1.234),(.101,.024,.139),'blacksteel',.008)
        if cargo:
            for i in range(5):
                y0=-2.434; x=(i-2)*.193
                o.box((x,y0,.952),(.176,.845,.208),'wood',.015)
            for yy in (-2.645,-2.181):o.box((0,yy,1.064),(1.145,.06,.043),'tow')

def pickup(name):
    o=Part(name);rally=name=='Racer'; cargo=name=='Longbed'
    paint,lip=('oldgreen','forestpaint') if rally else ('ash','ivory') if cargo else ('maroon','maroonlip')
    back=-.998 if cargo or rally else -.527
    ladder(o,3.66,5.72,rally)
    pickup_cab(o,back,paint,lip,cargo or rally)
    pickup_clip(o,paint,lip,rally or cargo)
    pickup_bed(o,back,paint,lip,rally,cargo)
    for s in sides():
        for t in sides():
            r=.469 if rally else .432
            w=o.child('Wheel'+('F' if t>0 else 'B')+('R' if s>0 else 'L'),(s*.892,t*1.83,r))
            wheel(w,(0,0,0),r,.33 if rally else .295,'gunmetal' if rally else 'rim',28,s,'trail')
    return o

for name in ('Pickup','Longbed','Racer'):pickup(name)
