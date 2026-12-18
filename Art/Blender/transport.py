"""Trail quads and the Gannet fleet. Cross sections are measured down the frame,
not a pile of scaled copies. The wheels, knuckles and axles retain independent pivots.
"""

def fairing(o,profiles,c,facets=18,exponent=.64):
    def pow0(v):return math.copysign(abs(v)**exponent,v)
    bands=[]
    for y,w,z,depth in profiles:
        bands.append([(w*pow0(cos(2*pi*j/facets)),y,z-depth*pow0(sin(2*pi*j/facets))) for j in range(facets)])
    o.loops(bands,c)

def utility(name):
    rich=name=="Backtrail"
    o=Part(name)
    bars=o.child("Bars",(0,.352,1.04))
    paint='forestpaint' if rich else 'fadedred'
    cover='sprucepaint' if rich else 'vermilion'
    # Steel lower cradle, twin frame rails and engine mounts.
    fairing(o,[(-.942,.147,.407,.042),(-.84,.231,.391,.097),(-.57,.221,.341,.099),
          (.523,.213,.337,.098),(.844,.237,.398,.143),(.997,.158,.438,.046)],'char',12,.48)
    o.box((0,.017,.247),(.42,1.104,.028),'web',.01)
    o.cyl((0,-.151,.503),.151,.427,'gunmetal',X,24,.02)
    for j in range(8):
        o.box((0,.041-j*.004,.425+.03*j),(.285,.228,.017),'web',.007,(8,0,0))
    o.box((0,.02,.664),(.32,.232,.061),'plate',.021,(9,0,0))
    for s in sides():
        plated_tube(o,[(s*.14,-.968,.455),(s*.173,-.689,.429),(s*.187,-.354,.318),
            (s*.175,.314,.318),(s*.145,.689,.431),(s*.163,.951,.614)],.021,'plate')
        plated_tube(o,[(s*.17,-.837,.484),(s*.153,-.459,.753),(s*.16,-.196,.782),(s*.14,.397,.775),
            (s*.135,.642,.533),(s*.15,.862,.463)],.025,'blacksteel')
        o.cyl((s*.216,-.176,.511),.129,.043,'forge',X,18,.012)
        o.cyl((s*.243,-.176,.511),.093,.017,'plate',X,16,.007)
        ringbolts(o,(s*.242,-.175,.51),.109,7,X,.0067)
        for t in sides():
            x=s*.474;y=t*.65;rear=t<0
            z=.329
            corner=('F' if not rear else 'B')+('R' if s>0 else 'L')
            part=o.child('Wheel'+corner,(x,y,z))
            wheel(part,(0,0,0),.329,.257 if rear else .214,'rim' if not rich else 'blacksteel',21,s,'atv')
            # Double wishbones and the outboard coil-over, hub and boot.
            for offset in (-.042,.067):
                v=(s*.379,y,z+offset)
                for end in (-1,1):
                    o.rod((s*.115,y+end*.131,z+offset+.035),v,.015,'forge',8)
            o.rod((0,y,z+.016),(x,y,z),.023,'gunmetal',9)
            o.cyl((x*.69,y,z),.049,.129,'rubber',X,10)
            for k in range(5):o.cyl((s*(.284+k*.018),y,z),.055,.009,'tread',X,10)
            strut(o,(s*.366,y-.029,z-.019),(s*.178,y+.032,.709),.027,'rust')
            # Formed fender. The overhanging lip follows a separate section from the skirt.
            def strip(inner,crown,outer):
                layers=[]
                for j,(py,xz,depth) in enumerate([
                        (-.363,.451,.133),(-.341,.61,.154),(-.306,.684,.145),(-.233,.741,.129),
                        (-.143,.781,.109),(.04,.792,.108),(.172,.783,.107),(.286,.731,.095),(.352,.677,.096)]):
                    a=y+t*py
                    sh=(.026 if rear else 0)
                    top=xz+sh
                    band=[(s*inner,a,top+.018),(s*crown,a,top+.032),(s*outer,a,top-.012),
                        (s*(outer+.007),a,top-depth*.63),(s*(outer-.016),a,top-depth*.64),
                        (s*(crown-.01),a,top-.012),(s*inner,a,top-.029)]
                    if t*s<0:band.reverse()
                    layers.append(band)
                o.loops(layers,[cover,cover,paint,paint,paint,paint,cover,cover])
            strip(.207,.486,.599)
            o.side(s*.48,.229,[(y-t*.35,.36),(y-t*.269,.663),(y-t*.294,.678),(y-t*.398,.4)],'char')
            # A rolled black lip and end reflector in the overfender.
            plated_tube(o,[(s*.603,y+t*a,b+(.026 if rear else 0)) for a,b in
                [(-.353,.43),(-.311,.641),(-.232,.697),(-.143,.739),(.04,.752),(.17,.737),(.287,.689),(.353,.637)]],.011,'rubber')
            o.box((s*.603,y+t*.233,.713),(.012,.067,.026),'amber' if not rear else 'reflector',.005,(-t*17,0,0))
        o.box((s*.358,-.008,.322),(.301,.641,.042),'rubber',.017)
        for j in range(9):o.box((s*.36,-.256+j*.064,.35),(.267,.02,.015),'plate',.002)
        for j in range(4):o.box((s*(.231+j*.075),-.008,.343),(.013,.542,.011),'tread')
        plated_tube(o,[(s*.36,-.444,.581),(s*.504,-.281,.351),(s*.517,-.148,.336),
                  (s*.517,.185,.336),(s*.422,.388,.48)],.018,'blacksteel')
        o.side(s*.224,.05,[(-.43,.553),(-.297,.676),(.213,.671),(.356,.849),(.446,.821),
            (.293,.562),(.132,.462),(-.132,.516)],paint)
        o.side(s*.248,.012,[(-.337,.57),(-.049,.665),(.243,.731),(.145,.586),(-.049,.54)],'char')
        for j in range(4):o.box((s*.255,.044+j*.035,.637+j*.007),(.009,.015,.082),'web',0,(-32,0,0))
        # Contour-formed luggage rails with bolted cross tubes.
        for end in sides():
            y0=.716*end;z0=.912 if end<0 else .877
            plated_tube(o,[(0,y0-end*.158,z0),(s*.407,y0-end*.158,z0),(s*.512,y0-end*.11,z0),
                (s*.53,y0+end*.173,z0),(s*.478,y0+end*.251,z0),(0,y0+end*.251,z0)],.014,'char')
            for k in range(3):
                x=s*(.101+.144*k)
                o.rod((x,y0-end*.15,z0),(x,y0+end*.244,z0),.0106,'forge',8)
                if k==1:
                    for t in sides():o.rod((x,y0+t*.103,z0),(x,y0+t*.103,z0-.104),.012,'forge')
            if rich or end==1:
                plated_tube(o,[(s*.49,y0+end*.108,z0),(s*.449,y0+end*.23,z0+.07),(0,y0+end*.23,z0+.07)],.012,'forge')
    # Saddle with stitched bolsters and a continuous tank fairing.
    fairing(o,[(-.84,.197,.696,.056),(-.65,.245,.727,.11),(-.34,.206,.724,.123),
        (-.048,.184,.728,.149),(.203,.195,.776,.16),(.371,.233,.806,.181),
        (.56,.283,.773,.113),(.846,.207,.723,.086)],paint,18,.632)
    fairing(o,[(-.648,.129,.875,.04),(-.561,.216,.857,.09),(-.453,.201,.854,.081),
        (-.28,.162,.844,.061),(-.178,.142,.829,.066),(.0,.119,.852,.069),(.218,.115,.925,.042),
        (.266,.102,.934,.022)],'leatherette',18,.695)
    for s in sides():
        plated_tube(o,[(s*.107,.203,.934),(s*.119,.014,.872),(s*.141,-.188,.845),
            (s*.169,-.322,.861),(s*.197,-.49,.877),(s*.163,-.599,.876)],.003,'sidewall',6)
        o.box((s*.281,.986,.682),(.256,.077,.149),'rubber',.023,(13,0,s*-9))
        for j in range(2):
            a=s*(.226+j*.106)
            o.cyl((a,1.028-j*.011,.688),.052,.044,'rim',Y,16,.004)
            o.cyl((a,1.048-j*.011,.69),.044,.012,'cold',Y,16,.003)
            o.cyl((a,1.055-j*.011,.69),.027,.009,'light',Y,12,.002)
        o.box((s*.366,-1.003,.697),(.175,.049,.087),'black',.013)
        o.box((s*.366,-1.028,.698),(.158,.021,.068),'tailglass',.009)
        for j in range(5):o.box((s*(.297+j*.034),-1.043,.693),(.021,.008,.041),'stop',.004)
        # Brush guard, steering column, brake levers, throttle box and mirror.
        plated_tube(o,[(s*.094,.932,.313),(s*.176,1.043,.366),(s*.213,1.102,.563),
            (s*.277,1.096,.735),(s*.459,1.003,.737)],.02,'forge')
        plated_tube(bars,[(0,.4,.968),(s*.133,.361,1.03),(s*.21,.321,1.113),
            (s*.419,.304,1.121),(s*.492,.292,1.122)],.0127,'steel')
        bars.rod((s*.378,.308,1.121),(s*.499,.292,1.121),.022,'rubber',13)
        for j in range(7):bars.cyl((s*(.389+j*.016),.305-j*.002,1.121),.0233,.004,'sidewall',X,10)
        bars.box((s*.333,.316,1.119),(.075,.076,.062),'forge',.008,(0,0,s*9))
        bars.box((s*.336,.283,1.134),(.032,.016,.025),'red',.003)
        bars.rod((s*.317,.338,1.156),(s*.493,.37,1.136),.006,'rim',7)
        plated_tube(bars,[(s*.32,.345,1.12),(s*.367,.384,1.223),(s*.434,.396,1.285)],.008,'forge')
        bars.box((s*.448,.402,1.292),(.135,.032,.082),'black',.015,(2,-s*11,s*16))
        bars.box((s*.448,.385,1.292),(.114,.012,.063),'shine',.009,(2,-s*11,s*16))
        bars.pipe([(s*.29,.356,1.086),(s*.139,.422,1.032),(s*.09,.388,.931)],.006,'tire',6)
    bars.rod((0,.412,.846),(0,.339,1.056),.039,'blacksteel',12)
    bars.box((0,.383,1.075),(.212,.152,.135),'char',.029,(17,0,0))
    bars.box((0,.318,1.113),(.153,.017,.07),'liquid',.006,(-33,0,0))
    bars.box((0,.424,1.125),(.125,.079,.089),'rubber',.016)
    bars.box((0,.467,1.124),(.107,.021,.061),'ice',.007)
    bars.verts=[v-bars.pivot for v in bars.verts]
    o.cyl((0,.229,.989),.055,.028,'rubber',Z,15,.004)
    o.box((0,.897,.605),(.464,.15,.389),'blacksteel',.044)
    o.box((0,.979,.625),(.309,.093,.273),'tyre',.018,(3,0,0))
    for j in range(8):o.box((0,1.029,.512+j*.031),(.289,.009,.009),'web')
    for x in [-.104,0,.104]:o.box((x,1.034,.625),(.011,.017,.224),'forge')
    o.box((0,1.056,.648),(.205,.019,.057),'char',.006)
    stencil(o,(0,1.067,.648),(-1,0,0),Z,'TRAIL',.03,'foil')
    o.box((0,1.034,.422),(.271,.094,.091),'forge',.018)
    o.cyl((0,1.086,.42),.022,.186,'steel',X,12)
    plated_tube(o,[(-.004,1.10,.409),(-.009,1.136,.352),(.017,1.149,.346),(.027,1.137,.356)],.009,'tow')
    o.rod((-.444,1.074,.55),(.444,1.074,.55),.017,'plate')
    o.cyl((.227,-.855,.55),.078,.351,'gunmetal',Y,16,.013)
    o.cyl((.227,-1.041,.55),.052,.051,'black',Y,12,.01)
    o.box((0,-.902,.669),(.471,.193,.26),'rubber',.019)
    o.box((0,-1.016,.701),(.296,.013,.091),'plate',.003)
    stencil(o,(0,-1.023,.701),X,Z,'GB 50' if rich else 'GB 25',.046,'foil')
    o.bar((0,-.743,.294),(0,-1.079,.325),.052,'blacksteel')
    o.cyl((0,-1.063,.362),.023,.064,'steel',Z,12)
    if rich:
        # Weatherproof box tied down over the rack.
        o.box((0,-.802,1.009),(.851,.361,.177),'web',.023)
        o.box((0,-.802,1.12),(.866,.373,.066),'forge',.015)
        for s in sides():
            o.box((s*.262,-.801,1.043),(.038,.39,.245),'tyre',.009)
            o.box((s*.268,-1.004,1.072),(.051,.016,.071),'zinc',.006)
    else:
        # Rolled tarp, tie straps and a small toolbox.
        o.box((-.153,-.809,.993),(.42,.268,.133),'truss',.017)
        o.box((-.153,-.809,1.07),(.424,.274,.035),'forge',.007)
        for k in (-1,1):o.box((-.153+k*.134,-.948,1.031),(.029,.017,.063),'brass',.005)
        o.cyl((.209,-.779,1.012),.087,.34,'canvas',Y,16,.015)
        for k in (-1,1):o.cyl((.209,-.779+k*.098,1.012),.091,.031,'rubber',Y,14)
    return o

utility("Quad")
utility("Backtrail")
