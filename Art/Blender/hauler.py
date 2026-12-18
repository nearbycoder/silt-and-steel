"""Gannet R38 rigid haul truck. Dimensions in metres, +Y to the radiator."""
PALETTE.update(wearpad='67594e',rustspot='6c4230',limonite='895838',slag='473d33',
    rivetsteel='786f63',scuff='a59d88',grill='171b19',soiledrim='5a4c3d',
    oilmark='282522',patina='75634d',beltblack='282923',sandcoat='645748',
    tirelock='333130',haulpaint='bb8023',haulskin='cc922d',foilamber='cc9c55',
    signalwhite='cbbfa6',discharge='af602d',ochreband='e5aa43',oilfilter='393e36')

def truck_cabin(o):
    """Bent pillars and six panes around a narrow left-side driving cell.
    The wheel, independent operator and Baku grip share a centre line."""
    cx,cy,cz=-.711,1.81,1.723
    x0,x1=-1.338,-.082
    def C(a,b,c):return (cx+a,cy+b,cz+c)
    rear=[(1.307,2.118),(1.26,2.314),(1.34,3.661),(1.378,3.743),(2.627,3.743),(2.771,3.649),
          (2.958,2.586),(2.941,2.189),(2.831,2.103)]
    # Door sills, headliner and protective steel bulkheads.
    o.side(cx,1.278,[(1.27,2.11),(1.276,2.378),(2.102,2.416),(2.954,2.596),(2.94,2.122)],'haulpaint')
    o.side(cx,1.274,[(1.27,2.137),(1.297,2.655),(1.416,2.675),(1.423,2.124)],'ironblack')
    o.side(cx,1.308,[(1.277,2.126),(1.299,2.266),(2.976,2.268),(2.99,2.128)],'blacksteel')
    o.box((cx,1.989,3.688),(1.413,1.599,.115),'ironblack',.026)
    o.box((cx,2.073,3.763),(1.427,1.694,.067),'haulskin',.018)
    o.box((cx,2.887,3.74),(1.445,.144,.04),'ochreband',.011)
    for sx in [x0,x1]:
        o.bar((sx,1.286,2.344),(sx,1.347,3.704),.091,'ironblack',.126,.009)
        o.bar((sx,2.941,2.476),(sx,2.735,3.689),.081,'ironblack',.116,.009)
        o.bar((sx,1.946,2.257),(sx,1.959,3.676),.061,'blacksteel',.053)
        o.bar((sx,1.297,2.622),(sx,1.938,2.619),.084,'ironblack')
        o.bar((sx,1.934,2.408),(sx,2.969,2.585),.083,'ironblack')
        o.bar((sx,1.331,3.633),(sx,2.77,3.639),.071,'blacksteel')
        o.bar((sx,1.927,3.513),(sx,2.251,3.629),.032,'seal')
        for y in (1.356,2.693):
            o.box((sx,y,3.364),(.118,.098,.276),'plate',.011)
    # Real transparent laminated glass. The darker rubber surrounds project
    # slightly outside the panes at each edge.
    windows=o.child("HaulGlass",(0,0,0))
    centre=(cx,2.046,3.049)
    def glass(points):
        windows.poly(points,'glass',centre)
        for a,b in zip(points,points[1:]+points[:1]):o.bar(a,b,.031,'seal')
    for x in (x0,x1):
        glass([(x,1.343,2.672),(x,1.918,2.677),(x,1.934,3.574),(x,1.409,3.576)])
        glass([(x,1.993,2.483),(x,2.874,2.629),(x,2.691,3.581),(x,2.007,3.574)])
        o.bar((x,1.982,2.871),(x,2.855,2.873),.016,'blacksteel')
    glass([(x0+.039,2.903,2.625),(x1-.041,2.903,2.625),(x1-.044,2.725,3.585),(x0+.047,2.725,3.585)])
    glass([(x0+.06,1.298,2.68),(x1-.08,1.298,2.68),(x1-.077,1.351,3.565),(x0+.06,1.351,3.565)])
    for z in (2.602,3.582):
        y=2.926 if z<3 else 2.739
        o.box((cx,y,z),(1.284,.061,.059),'blacksteel')
    o.box((cx,2.787,3.627),(1.351,.135,.121),'ironblack',.015)
    # Seat on a bellows pedestal. Sealed instrument hood, brake levers and fan.
    o.box(C(0,.097,.497),(.393,.348,.371),'beltblack',.023)
    for i in range(5):o.box(C(0,.097,.431+i*.048),(.452,.422,.021),'rubber',.006)
    o.box(C(0,.138,.705),(.599,.584,.169),'seat',.054)
    o.box(C(0,-.174,1.038),(.539,.142,.676),'leatherette',.045,(-11,0,0))
    o.box(C(0,-.247,1.466),(.346,.141,.271),'seat',.049)
    for s in sides():
        o.box(C(s*.306,.064,.887),(.081,.332,.071),'beltblack',.028)
        o.rod(C(s*.317,.196,.619),C(s*.373,.302,.98),.024,'blacksteel')
        o.cyl(C(s*.375,.311,1.036),.037,.112,'char',Z,8,.01)
    o.box(C(.02,.933,.927),(1.188,.324,.295),'rubber',.051)
    o.box(C(0,.677,1.115),(.548,.307,.22),'beltblack',.05)
    o.rod(C(0,.917,.768),C(0,.338,1.074),.047,'blacksteel',14)
    for j in range(3):
        o.cyl(C((j-1)*.15,.508,1.116),.067,.024,'zinc',Y,16)
        o.cyl(C((j-1)*.15,.491,1.116),.056,.026,'char',Y,16)
        o.bar(C((j-1)*.15,.472,1.116),C((j-1)*.15-.029,.472,1.149),.006,'dial')
    wheelCenter=V(C(0,.318,1.083))
    def turn(a):return V((.186*cos(a),.041*sin(a),.181*sin(a)))
    plated_tube(o,[wheelCenter+turn(j*pi/18) for j in range(37)],.0167,'blacksteel',9)
    for j in (-1,0,1):o.bar(wheelCenter,wheelCenter+turn(-pi*.5+2*j*pi/3),.037,'seal',.022,.005)
    o.cyl(wheelCenter,.068,.073,'seal',(0,.974,-.221),12,.01)
    o.box(C(.446,.669,1.331),(.244,.054,.159),'ironblack',.009)
    o.box(C(.446,.638,1.331),(.213,.013,.125),'control')
    # Driver door, steel guard ribs and side-mounted handle.
    o.side(x0-.015,.03,[(1.35,2.268),(1.961,2.269),(1.971,2.607),(1.349,2.586)],'blacksteel')
    o.side(x0-.041,.021,[(1.406,2.298),(1.917,2.299),(1.925,2.568),(1.406,2.554)],'haulskin')
    o.box((x0-.078,1.768,2.534),(.052,.204,.06),'seal',.008)
    for y in (1.37,1.938):
        for h in (2.314,2.591):o.bolt((x0-.067,y,h),X,.024)
    stencil(o,(x0-.062,1.642,2.415),(0,-1,0),Z,'38',.125)
    # Paired wiper linkage set low on the windscreen, and shielded flood lamps.
    o.cyl((cx-.439,2.98,2.603),.047,.053,'plate',Y,14)
    for dx in (0,.045):o.rod((cx-.436+dx,2.976,2.617),(cx+.016+dx,2.907,2.952),.013,'blacksteel')
    o.rod((cx-.141,2.955,2.742),(cx+.282,2.833,3.29),.014,'blacksteel')
    for i in (-1,1):
        o.box((cx+i*.506,2.877,3.645),(.258,.105,.097),'blacksteel',.016)
        for k in range(3):o.box((cx+i*.506+(k-1)*.067,2.935,3.644),(.05,.025,.061),'cold',.006)
    # Aerial kept below the raise envelope and a hinged, caged mirror
    # on each side of the platform, with its reflective face toward the seat.
    for s in sides():
        mx=s*1.953
        # Welded socket on the side rail. Both arms land on this mast.
        o.rod((s*1.623,2.917,2.154),(s*1.623,2.917,3.245),.032,'blacksteel')
        for z in (2.686,3.019,3.22):
            o.cyl((s*1.623,2.917,z),.043,.059,'rivetsteel',Z,10,.005)
        for z in (2.83,3.363):
            plated_tube(o,[(s*1.606,2.917,z-.142),(s*1.694,3.128,z-.047),(mx,3.131,z)],.026,'blacksteel',8)
        o.rod((mx,3.131,2.752),(mx,3.132,3.455),.024,'plate')
        for z,h in ((2.847,.173),(3.181,.395)):
            o.box((mx,3.13,z),(.253,.14,h),'ironblack',.029,(0,0,-s*24))
            o.box((mx-s*.032,3.063,z),(.223,.039,h-.037),'shine',.014,(0,0,-s*24))
            o.box((mx+s*.042,3.191,z),(.178,.023,.039),'amber',.007,(0,0,-s*24))
    o.rod((x0+.086,1.387,3.673),(x0+.148,1.495,3.817),.011,'blacksteel')


def extension_pair(o,bed,s):
    tag='L' if s<0 else 'R'
    x=.342*s
    hydraulic(o,bed,'Hoist'+tag,(x,-1.494,.971),(x,2.68,.083),1.385,1.115,.178,'haulpaint')
    # The intermediate sleeve is a separate member. Baku derives its travel
    # from the separation of the two trunnions as the rear pivot lifts.
    barrel=next(p for p in o.parts if p.name=='Hoist'+tag+'Barrel')
    ram=barrel.child('Stage'+tag,(0,0,0))
    ram.lathe((0,0,0),[(.234,.134),(.256,.142),(1.368,.142),(1.389,.151),
                      (1.441,.151),(1.458,.137),(1.466,.116),(1.463,.102)],
              ['jaw','chromeplate','worn','gunmetal','zinc','seal','tirelock'],Y,24,False)
    for a in (.527,1.221):
        barrel.rod((s*.082,a,.141),(s*.227,a,.141),.023,'zinc',8)
        barrel.cyl((s*.237,a,.144),.041,.062,'jaw',X,6)
    plated_tube(barrel,[(s*.237,.53,.14),(s*.231,.492,.189),(s*.229,.335,.193),
                (s*.232,.291,.16),(s*.228,.265,.071),(s*.195,.179,.064)],.026,'beltblack')
    for a in (.312,.384):
        barrel.lathe((0,0,0),[(a,.181),(a+.022,.181)],'blacksteel',Y,17,False)

def truck_treads(o):
    # Hand rails and a clear front stairway with open grating on each side.
    for s in sides():
        for j in range(4):
            x=s*1.378
            y=3.776-j*.057
            z=.619+j*.349
            o.box((x,y,z),(.512,.216,.039),'blacksteel',.008)
            for k in range(-4,5):o.box((x+k*.051,y,z+.022),(.021,.192,.019),'rivetsteel')
            for t in sides():
                o.box((x+t*.219,y,z+.015),(.067,.243,.058),'wearpad',.007)
                o.bolt((x+t*.219,y+.127,z+.016),Y,.022)
        for dx in (-.222,.222):
            x=s*1.379+dx
            o.bar((x,3.796,.527),(x,3.551,1.947),.064,'blacksteel',.038,.004)
            plated_tube(o,[(x,3.556,1.061),(x,3.834,1.229),(x,3.879,1.337),
                (x,3.797,2.368),(x,3.692,2.521),(x,3.642,2.636),
                (s*(1.163 if dx*s<0 else 1.614),3.598,2.701)],.022,'haulskin')
        # Chassis cooling slots, front recovery eye and upper service platform.
        o.box((s*1.597,3.419,1.624),(.223,.21,.717),'haulpaint',.034)
        o.box((s*1.599,3.532,1.615),(.177,.04,.553),'grill',.013)
        for j in range(5):o.box((s*1.599,3.567,1.423+.081*j),(.169,.028,.037),'plate')
        o.box((s*.931,3.744,.781),(.226,.16,.226),'wearpad',.029)
        o.cyl((s*.931,3.848,.837),.061,.256,'zinc',X,12,.007)
        o.cyl((s*.931,3.859,.854),.032,.148,'slag',Y,14)
        o.box((s*.992,3.686,1.226),(.116,.102,.61),'ironblack',.012)
        o.box((s*1.654,1.914,2.134),(.056,1.621,.188),'haulpaint',.008)
        # Anti-slip plates on the catwalk.
        o.box((s*1.527,2.229,2.093),(.291,2.253,.027),'patina')
        for j in range(22):
            o.box((s*1.524,1.166+j*.1,2.114),(.266,.039,.011),'grill')
        for y in (1.132,2.274,3.312):
            o.box((s*1.649,y,2.224),(.096,.116,.209),'ironblack',.015)
            for z in (2.162,2.281):o.bolt((s*1.706,y,z),X,.019)
        o.box((s*1.698,2.026,2.003),(.033,.558,.058),'signalwhite')
        for j in range(3):o.box((s*1.716,1.863+j*.162,2.003),(.016,.087,.049),'reflector')
    o.box((0,3.768,.701),(1.713,.129,.241),'blacksteel',.034)
    for x in [-.722,-.51,-.324,.324,.51,.722]:
        o.bolt((x,3.831,.712),Y,.032)
    # Twin black radiators have vertically mounted guards ahead of the fins.
    for x in (-.91,.91):
        o.box((x,3.581,1.441),(.154,.113,1.171),'haulskin',.016)
        for j in range(4):o.bolt((x,3.649,.973+j*.29),Y,.016)
    for s in sides():
        for j in range(8):
            x=s*(.091+j*.084)
            o.rod((x,3.609,.982),(x,3.609,1.906),.009,'grill',5)
    o.box((0,3.637,1.974),(1.668,.097,.108),'haulpaint',.012)
    for j in range(3):o.box((0,3.016+j*.192,2.107),(1.864,.077,.023),'grill')
    for x in [-.934,.02,.994]:
        for z in [2.483,2.969]:
            o.cyl((x,3.607,z),.041,.102,'plate',Z,9)
    # Exterior fuel gauge, drain plug, guard behind the wheel, fasteners and
    # a hose run returning into the frame.
    for s in sides():
        o.box((s*1.429,-.049,.821),(.04,.648,.142),'patina',.011)
        for k in range(3):o.box((s*1.459,-.048,.793+k*.027),(.022,.574,.012),'grill')
        for y in (-.47,.502):
            o.box((s*1.45,y,1.071),(.046,.108,.874),'worn',.009)
            for z in (.733,1.348):o.bolt((s*1.476,y,z),X,.022)
        o.box((s*1.432,-.601,1.048),(.051,.086,.491),'ironblack',.007)
        o.box((s*1.468,-.601,1.046),(.028,.041,.34),'scuff')
        o.box((s*1.482,-.601,.986),(.009,.031,.155),'oilmark')
        o.cyl((s*.999,.731,1.189),.148,.106,'oilfilter',Y,18,.012)
        o.cyl((s*.984,-.181,.558),.061,.09,'grill',Z,8)
        plated_tube(o,[(s*1.319,.337,1.516),(s*1.358,.302,1.624),
                       (s*1.295,-.534,1.664),(s*1.23,-.693,1.547),(s*1.1,-.813,1.224),
                       (s*.773,-.914,1.104),(s*.597,-.908,1.101)],.027,'blacksteel')
        # Folded rubber guillotine guard under the body. The weighted hems can
        # be seen between the two rear pairs when the tailboard opens.
        x=s*1.012
        o.box((x,-2.868,1.067),(.962,.064,.874),'tirelock',.014,(-7,0,0))
        o.box((x,-2.936,.66),(.932,.028,.068),'soiledrim')
        o.box((x,-2.914,1.421),(.962,.083,.141),'wearpad')
        for j in range(4):o.bolt((x-.413+j*.269,-2.963,1.41),Y,.029)
        o.box((x,-2.939,.837),(.658,.023,.116),'grill')
        stencil(o,(x,-2.959,.841),X,Z,'GANNET',.074,'worn')
        o.box((s*.769,-3.008,.898),(.121,.144,.182),'ironblack',.024)
        o.cyl((s*.769,-3.011,.927),.05,.163,'scuff',X,8)
    o.box((0,-3.094,1.674),(1.62,.164,.203),'plate',.029)
    for s in sides():
        o.box((s*.442,-3.192,1.661),(.625,.071,.151),'seal',.011)
        for j in range(6):
            o.box((s*(.172+j*.104),-3.241,1.662),(.072,.021,.092),'reflector' if j%2 else 'tape',.005)
    o.box((0,-3.139,1.009),(.286,.256,.326),'blacksteel',.033)
    o.cyl((0,-3.311,.973),.117,.227,'rivetsteel',X,14,.012)
    o.cyl((0,-3.318,.973),.054,.232,'tirelock',X,12)


def haul_chassis(o):
    # Short, rigid off-highway truck with dual rear tires and a left-hand cab.
    for s in sides():
        o.side(s*.495,.198,[(-2.969,1.44),(-2.881,1.687),(1.061,1.765),(1.653,1.617),
            (3.516,1.61),(3.466,1.04),(2.492,.939),(1.196,.658),(-1.369,.719),(-2.193,1.039)],'plate')
        for t in sides():
            y=2.107 if t>0 else -1.786
            strut(o,(s*.691,y-.048,.816),(s*.643,y-.24,1.965),.116,'haulpaint',False)
            o.rod((s*.519,y-t*1.23,1.226),(s*.681,y,.824),.106,'forge',12)
            w=o.child('Hub'+('F' if t>0 else 'R')+str(s+2),(s*1.337,y,.846))
            wheel(w,(0,0,0),.844,.533,'haulskin',22,s,'quarry')
            if t<0:wheel(w,(-s*.56,0,0),.844,.509,'jaw',22,-s,'quarry')
        quarter(o,s,2.107,.842,.881,1.697,1.117,1.056,84,'web',22)
        o.box((s*1.378,1.013,.784),(.584,.037,.721),'mudflap',.011,(-8,0,0))
        o.box((s*1.375,.928,.506),(.567,.026,.043),'plate')
        # Fuel tank, inspection steps, air tank and battery isolator.
        o.box((s*1.016,.018,1.026),(.799,1.442,.898),'ochre' if s<0 else 'gunmetal',.078)
        for j in (-1,1):o.box((s*1.023,.019+.485*j,1.037),(.835,.067,.927),'plate',.024)
        o.cyl((s*1.228,.419,1.507),.102,.21,'blacksteel',Z,14,.022)
        o.box((s*1.431,.084,1.208),(.053,.646,.232),'tyre',.012)
        stencil(o,(s*1.46,.084,1.208),(0,s,0),Z,'R 38',.154)
        o.cyl((s*.943,-.038,1.556),.093,1.386,'gunmetal',Y,16)
        # Fixed anchors and telescopic lugs are animated with the tipping cylinder.
        o.cyl((s*.414,-1.494,.971),.17,.391,'blacksteel',X,14)
        o.cyl((s*.623,-1.494,.971),.106,.069,'zinc',X,12)
        o.cyl((s*.643,-2.531,1.721),.197,.581,'jaw',X,20)
        o.cyl((s*.946,-2.531,1.721),.121,.047,'zinc',X,16)
        ringbolts(o,(s*.972,-2.531,1.721),.084,5,X,.014)
    for t in sides():
        y=2.107 if t>0 else -1.786
        o.cyl((0,y,.849),.181,2.669,'plate',X,16,.019)
        o.lathe((0,y,.848),[(-.589,.167),(-.344,.251),(-.229,.336),(.232,.336),(.453,.185)],'gunmetal',X,20)
    o.cyl((0,-.018,.929),.117,4.056,'blacksteel',Y,16)
    o.box((0,-3.027,1.281),(1.431,.294,.287),'haulskin',.045)
    for s in sides():
        o.box((s*.522,-3.177,1.269),(.323,.061,.16),'blacksteel',.022)
        for j in range(2):
            o.cyl((s*(.446+j*.144),-3.212,1.27),.056,.036,'amber' if j==1 else 'stop',Y,14)
    # Face and guarded engine deck.
    o.box((0,2.298,1.464),(1.902,2.39,1.229),'haulskin',.118)
    o.box((0,3.498,1.409),(1.765,.085,1.049),'forge',.034)
    o.box((0,3.543,1.418),(1.61,.057,.89),'char',.022)
    for j in range(14):o.box((0,3.576,1.023+j*.061),(1.54,.055,.033),'plate',.007)
    for x in [-.734,0,.734]:o.box((x,3.596,1.399),(.042,.056,.844),'gunmetal',.013)
    o.box((0,3.625,1.561),(.979,.061,.241),'blacksteel',.016)
    stencil(o,(0,3.659,1.561),(-1,0,0),Z,'GANNET',.144)
    o.box((0,3.489,.789),(2.242,.39,.324),'haulskin',.044)
    o.box((0,3.266,2.024),(3.443,.871,.141),'ochreband',.024)
    o.box((0,1.932,2.011),(3.341,1.926,.149),'haulskin',.033)
    for s in sides():
        o.box((s*1.267,3.608,1.927),(.616,.188,.276),'blacksteel',.041)
        for k in [-1,1]:
            o.box((s*1.263+k*.139,3.714,1.937),(.224,.052,.153),'foglamp',.021)
        for r in (0,.32):
            plated_tube(o,[(s*1.623,1.031,2.096),(s*1.623,1.252,2.699+r),(s*1.623,3.457,2.699+r),
                (s*1.581,3.62,2.699+r),(s*1.168,3.62,2.699+r),(s*1.154,3.62,2.093)],.024,'blacksteel',8)
        for y in (1.61,2.463,3.319):
            o.rod((s*1.63,y,2.057),(s*1.63,y,3.019),.024,'blacksteel')
    for x in (-.988,.082,.971):o.rod((x,3.613,2.062),(x,3.613,2.964),.025,'blacksteel')
    for z in (2.523,2.977):o.rod((-.988,3.611,z),(.971,3.611,z),.025,'blacksteel')
    # Split deck, large filter housing, doghouse and stack.
    o.box((.657,2.109,2.336),(1.086,1.741,.568),'haulskin',.052)
    o.box((.666,2.967,2.343),(.867,.047,.392),'char',.017)
    for j in range(6):o.box((.667,2.994,2.193+.06*j),(.811,.041,.029),'gunmetal')
    o.cyl((.538,1.537,2.943),.20,.942,'gunmetal',Z,18,.02)
    o.cyl((.544,1.534,3.423),.228,.145,'blacksteel',Z,18,.019)
    plated_tube(o,[(1.113,1.291,2.414),(1.113,1.291,3.341),(1.106,1.416,3.501),(1.107,1.758,3.586)],.098,'plate',14)
    o.cyl((1.112,1.292,2.853),.126,.668,'steel',Z,18,.032)
    for j in range(9):o.cyl((1.11,1.292,2.611+j*.057),.13,.018,'plate',Z,16)
    truck_cabin(o)
    truck_treads(o)

def haul_ribs(bed,gate,G,ax):
    # The hollow side posts are boxed in below the rim. The top lip and
    # replaceable liner take the blows when waste rock clears the belt.
    import random
    rng=random.Random(781)
    def cap(y):return 1.412+(y+.452)*.0873
    for s in sides():
        def slab(x,outline,colour):
            bed.poly([(s*x,y,z) for y,z in outline],colour,(0,1,.81))
        # Lap joint and small weld shadow down each inclined side post.
        for j,k in enumerate([-.61,.075,.785,1.489,2.162,2.874,3.327]):
            t=1.354+(k+.508)*.093
            bed.side(s*1.727,.128,[(k-.096,.235),(k+.068,.235),(k+.135,.457),(k-.056,.451)],'haulpaint')
            for u in [-.099,.064]:
                slab(1.685,[(k+u,.247),(k+u+.019,.247),(k+u+.293,t-.023),(k+u+.267,t)],'limonite')
            # Exposed metal, irregular streaks concentrated on the leading edge.
            for n in range(7):
                z=rng.uniform(.471,t-.064)
                y=k-.084+.27*(z-.234)/(t-.223)+rng.uniform(.025,.14)
                d=rng.uniform(.009,.093)
                slab(1.7842,[(y,z),(y+.009,z-.018),(y+.024+.23*d,z+d),(y+.25*d,z+.8*d)],
                     rng.choice(['wearpad','rustspot','limonite','ochreband','patina']))
            bed.bolt((s*1.795,k+.023,.36),X,.025)
        for a,b in [(-.429,2.971),(2.975,3.737)]:
            head=a>2
            z0,z1= (1.711,2.145) if head else (cap(a),1.711)
            bed.bar((s*1.677,a,z0+.071),(s*1.677,b,z1+.071),.151,'wearpad',.038,.009)
            bed.bar((s*1.655,a,z0+.095),(s*1.655,b,z1+.095),.098,'patina',.018)
        # Numbered boards. An enamel safety stripe breaks at the posts,
        # allowing service plates to be individually removed in the shop.
        def band(a,b):
            slab(1.682,[(a,.636),(b,.636),(b+.060,.89),(a+.059,.89)],'grill')
            slab(1.683,[(a+.019,.919),(b+.064,.919),(b+.069,.943),(a+.025,.943)],'signalwhite')
        for a,b in [(-.527,.082),(.13,.814),(.879,1.517),(1.577,2.179),(2.217,2.912),(2.948,3.389)]:band(a,b)
        # A painted designation centered between the second and fifth ribs.
        bed.box((s*1.79,1.471,.815),(.041,1.835,.338),'grill',.014)
        stencil(bed,(s*1.814,1.491,.841),(0,s,0),Z,'GANNET',.188,'signalwhite',1.11)
        for h in (-1,1):
            bed.box((s*1.821,1.471+h*.776,.807),(.015,.196,.175),'haulpaint',.006)
            for l in sides():
                bed.bolt((s*1.815,1.471+h*.847,.811+l*.112),X,.014)
        # The machine number plate sits higher on the sloped front wall.
        bed.box((s*1.791,2.72,1.261),(.032,.626,.273),'blacksteel',.01)
        stencil(bed,(s*1.811,2.724,1.266),(0,s,0),Z,'R38',.164,'ochreband')
        for j in range(8):
            y=-.175+j*.436
            bed.box((s*1.764,y,cap(y)-.003),(.011,.342,.055),'signalwhite' if j%2 else 'reflector',.004,(5,0,0))
            # Rust has followed the bent top flange down the outside skin.
            for q in range(10):
                u=y+rng.uniform(-.171,.171)
                h=cap(u)-.061
                d=rng.uniform(.009,.153)**1.14
                a=rng.uniform(.002,.015)
                slab(1.6831,[(u-a,h),(u+a,h),(u+.23*a,h-d),(u-1.34*a,h-.72*d)],
                     rng.choice(['discharge','limonite','haulpaint','patina']))
        # Ribbed lower floor and longitudinal box beams visible during lift.
        bed.box((s*.822,1.451,.017),(.16,2.906,.146),'soiledrim',.022)
        bed.box((s*.821,1.474,-.049),(.236,2.904,.043),'wearpad',.011)
        for k in range(5):
            y=.247+k*.613
            bed.box((s*1.224,y,.038),(.846,.097,.102),'wearpad',.014)
            bed.box((s*1.221,y,-.022),(.866,.171,.031),'patina',.008)
            for u in (.937,1.54):bed.bolt((s*u,y,-.042),Z,.026)
        bed.box((s*1.181,-.628,.206),(.216,1.07,.082),'wearpad',.006,(-10.5,0,0))
        bed.side(s*.51,.061,[(2.357,.137),(2.49,-.049),(2.702,-.093),(2.952,.114)],'wearpad')
        bed.cyl((s*.523,2.68,.083),.119,.062,'plate',X,20,.008)
        ringbolts(bed,(s*.552,2.68,.083),.088,5,X,.017)
        # Deflector over cab and visible folds in the side plate.
        bed.side(s*1.682,.039,[(3.471,1.72),(3.768,2.242),(4.129,2.241),(4.428,2.143),(3.99,2.019)],'haulpaint')
        bed.box((s*1.678,4.978,2.264),(.177,1.428,.057),'grill',.014,(4.24,0,0))
    for j in range(6):
        x=-1.292+j*.512
        bed.box((x,1.69,.315),(.505,3.024,.031),'patina' if j%3 else 'wearpad',.006,(1.1,0,0))
        for y in (.38,1.45,2.61):
            for t in sides():bed.bolt((x+.194*t,y,.33+.019*(y-1.69)),Z,.018)
        for k in range(34):
            y=rng.uniform(.216,3.089)
            u=x+rng.uniform(-.24,.24)
            d=rng.uniform(.034,.38)
            a=rng.uniform(.003,.027)
            def P(v,h):return (v,h,.332+.0192*(h-1.69))
            bed.poly([P(u-a,y),P(u+.32*a,y-.014),P(u+.72*a,y+d*.32),P(u-.37*a,y+d)],
                     rng.choice(['slag','limonite','scuff','rivetsteel','soiledrim','wearpad']),(0,0,-2))
    # A thick, changeable heel and paired marker strips on the tailgate.
    for s in sides():
        for x in (.758,1.056,1.347):
            gate.box(G(s*x,.832,.196),(.294,.033,.226),'grill',.008,ax)
            for j in (0,1):
                a=x-.144+j*.147
                gate.poly([G(s*u,z,.216) for u,z in [(a,.928),(a+.094,.928),(a+.173,.734),(a+.086,.734)]],
                          'ochreband',G(0,0,-.51))
        for z in (.173,.913):
            gate.box(G(s*.459,z,.162),(.174,.069,.204),'wearpad',.008,ax)
            gate.cyl(G(s*.455,z,.217),.041,.061,'zinc',ax@V(Y),6)
        gate.box(G(s*.766,.064,.184),(1.482,.037,.079),'tape',.006,ax)
        for j in range(5):gate.box(G(s*(.115+j*.29),.064,.208),(.138,.023,.071),'reflector',.004,ax)
    for j in range(7):
        x=(j-3)*.461
        gate.box(G(x,1.066,.181),(.456,.067,.119),'wearpad' if j%3 else 'slag',.009,ax)
        for h in (-1,1):gate.cyl(G(x+.142*h,1.064,.226),.022,.026,'scuff',ax@V(Y),6)
    for j in range(7):
        x=(j-3)*.452
        bed.box((x,5.744,2.278),(.432,.051,.094),'grill',.014,(4,0,0))
        bed.box((x,5.782,2.28),(.336,.024,.064),'signalwhite' if j%2 else 'reflector',.004,(4,0,0))

def hauler():
    o=Part('Hauler').child('Carrier',(0,0,0))
    haul_chassis(o)
    # The tip hinge is at local 0,0,0 of the body. A shallow kick-up at the lip
    # retains gravel when travelling. A canopy projects over the cab.
    bed=o.child("Bed",(0,-2.531,1.721))
    tray=[(-1.194,.412),(-.95,.201),(-.12,.046),(2.513,.05),(3.498,.126),(3.634,.35),
           (3.216,.335),(.087,.275),(-.783,.379),(-1.127,.526)]
    bed.side(0,3.368,tray,'worn')
    bed.side(0,3.319,[(3.223,.253),(3.448,.174),(3.838,2.173),(3.63,2.093)],'haulskin')
    bed.side(0,3.341,[(3.621,2.009),(3.642,2.201),(5.711,2.359),(5.751,2.206)],'haulskin')
    for x in (-1.027,-.451,.451,1.027):
        bed.bar((x,3.753,2.046),(x,5.688,2.208),.115,'haulpaint',.156)
    for s in sides():
        outline=[(-1.145,.499),(-.909,.273),(-.146,.147),(3.426,.179),(3.797,2.174),
                (2.973,1.711),(-.452,1.412)]
        bed.side(s*1.623,.115,outline,'haulskin')
        bed.side(s*1.565,.023,[(-1.083,.503),(-.369,1.362),(2.963,1.644),(3.735,2.1),(3.33,.31),(-.154,.294)],'jaw')
        for j,k in enumerate([-.61,.075,.785,1.489,2.162,2.874,3.327]):
            t=1.354+(k+.508)*.093
            bed.side(s*1.727,.112,[(k-.087,.223),(k+.051,.231),(k+.335,t),(k+.159,t)],'haulpaint')
        for a,b in zip(outline,outline[1:]+outline[:1]):
            bed.bar((s*1.691,a[0],a[1]),(s*1.691,b[0],b[1]),.142,'ochreband',.128,.014)
        bed.bar((s*1.685,3.805,2.175),(s*1.685,5.702,2.311),.11,'ochreband',.128)
        bed.side(s*.677,.173,[(-.357,.088),(-.226,-.119),(.096,-.148),(1.136,.099)],'plate')
        for z in (.772,1.011):bed.box((s*1.765,-.743,z),(.042,.139,.064),'reflector')
        bed.cyl((s*.342,2.68,.083),.149,.292,'plate',X,16)
        extension_pair(o,bed,s)
    # Hinged tailboard with sacrificial lower edge and external locking dogs.
    gate=bed.child("Gate",(0,-.452,1.413))
    ang=-37.43
    ax=Euler((rad(ang),0,0)).to_matrix()
    def G(x,z,y=0):return ax@V((x,-y,-z))
    gate.box(G(0,.556),(3.121,.075,1.102),'worn',.014,ax)
    gate.box(G(0,.551,.056),(3.173,.051,1.061),'haulpaint',.016,ax)
    for j in range(7):gate.box(G((j-3)*.494,.548,.121),(.093,.126,.96),'haulskin',.014,ax)
    for v in (.031,1.064):
        gate.box(G(0,v,.085),(3.213,.184,.112),'ochreband',.016,ax)
    gate.box(G(0,.598,.196),(1.362,.029,.306),'blacksteel',.01,ax)
    stencil(gate,G(0,.595,.214),X,ax@V(Z),'GANNET',.194)
    for side in sides():
        x=side*1.667
        bed.cyl((x,-.452,1.413),.15,.388,'plate',X,16,.014)
        gate.cyl((x,0,0),.111,.426,'haulskin',X,12,.009)
        gate.cyl((side*1.89,0,0),.067,.046,'zinc',X,8)
        gate.box(G(side*1.372,.559,.191),(.303,.029,.236),'seal',.011,ax)
        for j in (-1,1): gate.box(G(side*1.372+.074*j,.559,.213),(.111,.021,.193),'stop' if j<0 else 'tape',.006,ax)
        gate.cyl(G(side*1.584,.976,.118),.07,.219,'plate',X,10)
        gate.box(G(side*1.708,.977,.121),(.095,.178,.174),'jaw',.027,ax)
    haul_ribs(bed,gate,G,ax)
    return o

hauler()
