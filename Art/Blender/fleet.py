"""Attachment schedules for the Gannet fleet.

The shared frame and its moving joints are authored once. Each FitNN mesh is
a bolt-on part for a single order. The plate photographer and runtime read the
same dimensions, enamel codes and stamps, including bucket / collider widths.
"""
import json
orders=json.loads((ROOT/'Game/Assets/Resources/Art/Liveries.json').read_text())
coats=orders['primers']
PALETTE.update(fleetstripe='c79438',fleetcoat='a8712b',sandblast='897c62',
               motorlead='353736',cautionpanel='ce8b2b',pvcblack='20221e',stainless='a3a398')
def schedule(model):
    return [q for q in orders['orders'] if q['model']==model]
def fitting(parent,tier,name):
    return parent.child('Fit%02d'%tier+name,(0,0,0))
def component(root,name):
    if root.name==name:return root
    for child in root.parts:
        entry=component(child,name)
        if entry is not None:return entry

def aperture(model,parent,at):
    # Do not stretch the pivot, tooth gauge or attachment ears when the mouth
    # changes width. All of the cutting edges stay in one kinematic frame.
    bucket=parent.child("Bucket",at)
    mobile=model=='Loader'
    for kit in schedule(model):
        tier=kit['tier']
        width=kit['width']
        b=fitting(bucket,tier,"Bowl")
        scoop(b,width,mobile)
        hw=width*.5
        if mobile:
            for s in sides():
                for off in (.713,.869):
                    b.side(s*off,.071,[(-.198,-.128),(-.134,.078),(.005,.151),(.212,.042),(.504,-.181),
                        (.593,-.401),(.411,-.701),(.296,-.345)],'plate')
                b.cyl((s*.724,0,0),.116,.478,'plate',X,16)
                b.rod((s*(hw-.026),.043,.057),(s*(hw-.21),.071,.242),.032,'worn')
                for k in range(7):
                    x=s*(.33+k*(hw-.53)/6)
                    b.bar((x,.054,.056),(x,.092,.229),.037,'jaw')
            b.box((0,.084,.241),(width-.34,.107,.078),'worn',.023)
        # Hardfaced side cutters, four replaceable heel guards on quarry sets.
        if tier in (4,6,8,9,11,12,13,14,15,16):
            for s in sides():
                b.side(s*(hw+.077),.038,[(-1.282,-.989),(-1.212,-.864),(-.742,-.674),
                    (-.486,-.623),(-.593,-.734),(-1.051,-.957)],'sandblast')
                for q in range(3):
                    b.cyl((s*(hw+.104),-.673-q*.154,-.71-q*.063),.026,.027,'plate',X,6)
                for k in range(2 if tier>10 else 1):
                    x=s*hw*(.384+.357*k)
                    b.bar((x,.572,-.422),(x,.434,-.803),.144,'shoe',.065,.011)
                    b.bar((x,.434,-.803),(x,.159,-.967),.141,'worn',.049)
        if tier in (9,13,15,16):
            for s in sides():
                for j in range(3):
                    b.bar((s*(hw+.075),.126-j*.165,-.699),(s*(hw+.076),.331-j*.109,-.537),.037,'sandblast')

def visor(o,tier):
    # A roof screen with its own mounts and a replaceable front stop. Does
    # not put an opaque guard through the in-cab viewpoint or roof glass.
    if tier not in (4,6,8,9,11,12,13,14,15,16):return
    station=fitting(o,tier,"Roof")
    z=2.016 if tier>=12 else 1.977
    for s in sides():
        x=.506*s
        station.box((x,-.106,z),(.054,1.556,.051),'pvcblack',.005)
        for y in (-.746,.554):
            station.box((x,y,(z+1.797)*.5),(.064,.069,z-1.795),'plate',.007)
            station.cyl((x+s*.034,y,z-.041),.018,.021,'zinc',X,6)
    count=7 if tier<11 else 12
    for i in range(count):
        station.box((0,-.812+i*1.41/(count-1),z),(.973,.049,.028),'plate',0,(-17,0,0))
    station.box((0,.659,z), (1.128,.066,.083),'pvcblack',.009)
    station.box((0,.698,z),(.913,.014,.052),'fleetstripe')
    for x in (-.389,.389):
        station.box((x,.051,z-.013),(.018,1.168,.026),'gunmetal')
    if tier in (9,13,15,16):
        for s in sides():
            # Falling object guard with knee braces along the cab jambs.
            a=(s*.577,.782,.291);b=(s*.577,.668,z+.031)
            station.bar(a,b,.062,'blacksteel',.052,.006)
            station.bar((s*.562,.288,z),(s*.581,.689,z-.384),.038,'gunmetal')
            station.box((s*.576,.747,.572),(.068,.069,.137),'fleetstripe')
        station.box((0,.791,.474),(1.166,.057,.039),'blacksteel')
        for i in (-2,-1,0,1,2):
            station.bar((i*.188,.805,.256),(i*.188,.792,.469),.019,'gunmetal')

def dozer(o,tier):
    # Levelling blade of a compact crawler. The blade stays planted during
    # digging, supported by its pivots and the chrome centre ram.
    w=1.471 if tier==3 else 1.566
    blade=fitting(o,tier,'Blade')
    board=[(2.43,.467),(2.407,.311),(2.509,.064),(2.582,.047),(2.49,.311),(2.521,.547)]
    blade.side(0,2*w,board,'fleetcoat')
    blade.box((0,2.558,.055),(2*w+.053,.108,.109),'worn',.011,(24,0,0))
    blade.box((0,2.463,.506),(2*w,.114,.077),'fleetstripe',.011)
    for s in sides():
        blade.bar((.412*s,.866,.643),(.852*s,2.451,.183),.104,'plate',.143,.01)
        blade.cyl((s*.785,2.365,.233),.088,.302,'gunmetal',X,14)
        blade.cyl((s*.931,2.365,.235),.048,.091,'zinc',X,12)
        blade.side(s*w,.036,[(2.386,.527),(2.369,.139),(2.572,.021),(2.548,.246),(2.479,.506)],'plate')
        for k in range(5):
            blade.cyl((s*(.105+k*w*.196),2.612,.073),.021,.016,'jaw',Y,6)
    blade.rod((0,1.379,.912),(0,2.447,.374),.052,'chrome',12)
    blade.rod((0,1.367,.913),(0,1.865,.663),.091,'plate',12)
    blade.cyl((0,2.432,.382),.079,.211,'gunmetal',X,10)

def excavator_kit(base,kit):
    tier=kit['tier'];model=kit['model']
    house=component(base,'House');station=component(base,'Station')
    visor(station,tier)
    o=fitting(house,tier,"Bonnet")
    badge=kit['badge']
    if model=='Mini':
        dozer(base,tier)
        compact_drive(o,kit)
        return
    if model=='Shovel': mining_drive(o,kit)
    else: quarry_drive(o,kit)
    for s in sides() if model=='Excavator' else ():
        stencil(o,(s*1.543,-1.328,.327),(0,s,0),Z,badge,
                min(.131,1.324/len(badge)),'etched',.773)
        o.box((s*1.502,-1.418,.126),(.013,1.459,.069),'fleetstripe')
        o.box((s*1.508,-1.529,.064),(.013,1.216,.026),'fleetstripe')
        o.box((s*1.529,-.783,.322),(.013,.061,.183),'fleetstripe',0,(-17,0,0))
        o.cyl((s*1.506,-2.022,.14),.016,.012,'zinc',X,6)
    if tier in (8,10,11):
        # Removable raised air intake with a rain hat and fine screen.
        o.cyl((-.979,-1.319,1.049),.107,.381,'plate',Z,14,.009)
        o.cyl((-.979,-1.319,1.279),.172,.241,'seal',Z,16,.009)
        for i in range(4):o.cyl((-.979,-1.319,1.192+i*.047),.177,.019,'gunmetal',Z,16)
        o.cyl((-.979,-1.319,1.418),.192,.062,'plate',Z,16,.013,.116)
        # Contrasting, vented field tool case on the service deck.
        o.box((.765,.241,1.041),(.541,.468,.321),'fleetcoat',.021)
        o.box((.766,.241,1.193),(.552,.486,.062),'fleetstripe',.011)
        for i in range(6):o.box((1.044,.067+i*.059,1.029),(.012,.025,.142),'blacksteel')
        o.box((.765,.479,1.094),(.131,.047,.083),'plate',.004)
    if tier in (10,11):
        # Rear walkway and fall rail around the counterweight.
        y=-2.275
        for x in (-1.192,0,1.192):
            o.rod((x,y,.818),(x,y,1.451),.019,'blacksteel')
            o.box((x,y,.898),(.098,.111,.061),'plate')
        for h in (1.12,1.464):
            plated_tube(o,[(-1.213,-1.853,.78),(-1.213,-1.86,h-.073),(-1.213,-1.94,h),
                (-1.213,-2.193,h),(-1.138,y,h),(1.138,y,h),(1.213,-2.193,h),(1.213,-1.948,h),
                (1.213,-1.892,h-.073),(1.213,-1.873,.787)],.021,'blacksteel',7)
        for i in range(2):
            o.box((0,y-.017,1.164+.208*i),(.814,.039,.078),'fleetstripe')
    if tier>=8:
        boom=fitting(component(base,'Boom'),tier,'Fishplate')
        for s in sides():
            boom.side(s*.234,.029,[(.808,.118),(1.896,.426),(2.173,.726),(2.617,.753),
                     (2.316,.914),(2.083,.938),(1.739,.804),(.981,.438)],'fleetstripe')
            for j in range(4):
                boom.cyl((s*.257,1.186+.205*j,.421+.073*j),.021,.019,'zinc',X,6)
            if tier>11:
                boom.side(s*.232,.026,[(3.716,.026),(4.471,-.106),(4.571,.111),(4.206,.266)],
                    'plate' if tier<15 else 'fleetstripe')
        if tier in (11,13,15,16):
            # The breaker service lines are routed down both sides of the dipper.
            arm=fitting(component(base,'Stick'),tier,'Aux')
            for s in sides():
                x=.217*s
                plated_tube(arm,[(x,.127,.227),(x,.241,.209),(x,.318,.114),
                    (x,1.818,.085),(x,2.783,.036),(x,2.931,.02),(x,3.009,-.151)],.022,'motorlead')
                for y in (.496,1.324,1.742,2.076):
                    arm.box((s*.199,y,.128-.025*y),(.081,.046,.143),'zinc',.004)
                arm.cyl((x,3.018,-.147),.041,.101,'gunmetal',Z,10)
                arm.cyl((x,3.018,-.186),.033,.036,'bronzecoupling',Z,8)
    if tier>=12:
        sills=fitting(base,tier,'RockGuards')
        for s in sides():
            # Side impact protection leaves the track shoes and rollers exposed.
            n=3 if tier<14 else 5
            for i in range(n):
                x=s*1.51;y=(i-(n-1)*.5)*.639
                sills.side(x,.039,[(y-.31,.263),(y-.247,.146),(y+.258,.146),
                    (y+.302,.283),(y+.302,.547),(y-.301,.54)],'jaw')
                sills.box((s*1.542,y,.371),(.036,.559,.076),'plate')
                for k in sides():sills.cyl((s*1.571,y+k*.191,.442),.023,.027,'worn',X,6)

def loader_kit(base,kit):
    tier=kit['tier']
    visor(component(base,'Station'),tier)
    o=fitting(component(base,'Rear'),tier,'RearDeck')
    lift=fitting(component(base,'Lift'),tier,'Carrier')
    loader_service(o,kit)
    name,number=kit['badge'].split()
    for s in sides():
        stencil(o,(s*1.068,-1.523,2.444),(0,s,0),Z,number,.168 if tier!=9 else .143,'etched',.774)
        o.box((s*1.011,-2.114,2.037),(.019,2.011,.117),'fleetstripe')
        o.box((s*1.013,-2.121,1.924),(.022,1.989,.038),'fleetstripe')
        stencil(lift,(s*.939,1.529,.216),(0,s,s*.113),(0,-.113,1),name,.129)
        lift.side(s*.916,.044,[(2.182,.151),(2.531,.286),(3.293,.205),(3.396,.086),
                           (2.634,.111),(2.527,.041)],'fleetstripe')
        if tier>=6:
            # Additional carry stops and service pins at the cross member.
            lift.side(s*.952,.037,[(.543,.059),(.778,.051),(.981,.282),(.587,.323)],'plate')
            lift.cyl((s*.984,.712,.197),.074,.074,'gunmetal',X,12)
            lift.cyl((s*1.032,.712,.197),.039,.037,'galv',X,7)
            # Raised access steps behind the rear tyres.
            for j in range(3):
                z=1.668+.269*j
                o.box((s*1.148,-3.069,z),(.391,.089,.051),'sandblast',.006)
                for v in (-1,0,1):o.box((s*(1.14+.098*v),-3.071,z+.033),(.027,.092,.014),'zinc')
            plated_tube(o,[(s*1.243,-3.075,1.372),(s*1.283,-3.074,2.158),
                (s*1.223,-2.989,2.483),(s*1.152,-2.894,2.539),(s*.927,-2.911,2.532)],.021,'plate')
    if tier==9:
        # Bison dust guards fold down over the radiator. Two cheek plates
        # protect the rear lights from oversize in the loading lane.
        for s in sides():
            o.box((s*1.159,-3.462,1.852),(.659,.119,.099),'fleetcoat',.013)
            o.bar((s*1.359,-3.429,1.499),(s*1.359,-3.429,2.222),.051,'plate')
            o.bar((s*.788,-3.531,1.503),(s*.788,-3.531,2.199),.052,'plate')
            o.bar((s*.794,-3.535,1.927),(s*.639,-3.452,2.356),.057,'fleetstripe')
            for j in range(4):o.box((s*1.062,-3.46,1.601+.138*j),(.519,.038,.028),'gunmetal')
            o.box((s*1.083,-2.614,2.722),(.162,.18,.221),'dock',.018)
            o.box((s*1.09,-2.703,2.751),(.117,.033,.091),'ice',.007)
        guard(o,-.817,.817,-2.466,2.797,.021,'plate')
        o.box((0,-2.451,3.427),(.631,.09,.374),'blacksteel',.022)
        o.box((0,-2.508,3.436),(.481,.029,.257),'twine',.009)
        o.cyl((0,-2.557,3.46),.074,.117,'seal',Y,14)
        o.cyl((0,-2.619,3.46),.048,.012,'glass',Y,14)
        for y in (-2.786,-2.896):
            plated_tube(o,[(-.809,y,2.754),(-.814,y,3.057),(-.761,y,3.139),
                (.758,y,3.139),(.816,y,3.051),(.803,y,2.747)],.022,'oldsteel',7)

def banker_kit(base,kit):
    tier=kit['tier']
    o=fitting(base,tier,'Intake')
    for s in sides():
        stencil(o,(s*.56,.435,.98),(0,s,s*.197),(0,-.197,1),kit['badge'],.056,'etched',.751)
        o.box((s*.534,.633,1.229),(.018,.976,.05),'fleetstripe',0,(11,0,0))
    if tier==2:return
    # Auxiliary spray line across the full width and greater freeboard.
    manifold(o,(-.491,.686,1.541),(.489,.686,1.541),.028,6,False)
    for s in sides():
        x=s*.541
        o.cyl((x,.686,1.527),.041,.151,'dock',X,14)
        o.box((x,.69,1.328),(.067,.057,.412),'steel',.008)
        o.side(x,.029,[(.786,1.292),(1.286,1.292),(1.301,1.552),(.904,1.509)],'fleetcoat')
    for j in range(8):
        x=-.374+j*.107
        o.cyl((x,.686,1.506),.021,.035,'bronzecoupling',Z,6)
    plated_tube(o,[(.534,.941,1.479),(.691,.91,1.474),(.702,.719,1.51),(.559,.685,1.529)],.031,'motorlead')

def plant_kit(base,kit):
    tier=kit['tier']
    o=fitting(base,tier,'Gantry')
    twin=kit['model']=='Twin'
    w=2.386 if twin else 1.481
    classifier(o,kit,w)
    for s in sides():
        stencil(o,(0,-4.875+s*.082,4.841),(-s,0,0),Z,kit['badge'],.257,'etched',.839)
        # Enamel side sheets carry the plant number under the catwalk.
        x=s*(w+.192)
        o.box((x,-3.383,1.451),(.037,1.403,.341),'seal',.008)
        stencil(o,(x+s*.023,-3.391,1.481),(0,s,0),Z,kit['badge'],.141,'etched',.783)
        o.box((x+s*.021,-3.385,1.334),(.017,1.241,.033),'fleetstripe')
    if tier in (4,5,11):return
    if tier in (6,7,9,12,13,15,16):
        # Handles and latches on removable, folded splash panels.
        for s in sides():
            for j in range(2 if tier in (6,9,13,16) else 1):
                x=s*(w+(.24 if kit['model']=='Shaker' else .134))
                y=-3.826-j*1.437
                o.box((x,y,2.602),(.046,1.342,1.268),'fleetcoat',.018)
                for t in sides():
                    o.box((x+s*.026,y+t*.619,2.604),(.041,.049,1.268),'plate')
                    o.box((x+s*.029,y,2.604+t*.579),(.037,1.219,.042),'dock')
                    o.box((x+s*.034,y+t*.461,2.024),(.036,.106,.137),'zinc',.004)
                    o.cyl((x+s*.058,y+t*.461,2.054),.024,.019,'blacksteel',X,6)
                o.box((x+s*.033,y,3.014),(.025,1.209,.098),'fleetstripe')
                plated_tube(o,[(x,y-.163,2.765),(x+s*.102,y-.14,2.765),
                    (x+s*.102,y+.141,2.765),(x,y+.167,2.765)],.018,'gunmetal',7)
                for k in range(5):
                    o.box((x+s*.032,y,2.253+.074*k),(.042,.807,.036),'plate',0,(0,s*24,0))
    if tier in (8,9,10,13,14,15,16):
        # Exposed distribution header with a pressure gauge, service valves
        # and short vertical risers behind the two circuits.
        h=4.417
        # The shaker eccentrics and the twin drum flanges need clear space
        # all the way through a revolution, including their end fasteners.
        offset=w+(.246 if kit['model']=='Shaker' else -.05 if twin else -.247)
        for s in sides():
            x=s*offset
            o.rod((x,-5.576,1.54),(x,-5.576,h),.055,'oldzinc',11)
            for z in (2.304,3.653):
                o.cyl((x,-5.576,z),.096,.043,'fleetstripe',Z,12)
            o.box((x,-5.576,4.17),(.162,.143,.173),'galv',.018)
        o.cyl((0,-5.569,h),.117,2*offset+.246,'fleetcoat',X,16,.009)
        for s in sides():
            x=s*offset
            flange(o,(x,-5.569,h),.108,X,'dock')
            o.cyl((x,-5.569,h+.184),.047,.334,'plate',Z,10)
            line_loop(o,(x,-5.57,h+.361),.145,.016,'safetyred',Z,16)
            for k in range(3):
                a=k*2*pi/3
                o.rod((x,-5.569,h+.361),(x+.138*cos(a),-5.569+.138*sin(a),h+.361),.009,'safetyred',6)
        for j in range(4 if twin else 2):
            x=(j-(1.5 if twin else .5))*1.006
            o.cyl((x,-5.343,h),.063,.491,'fleetstripe',Y,10)
            plated_tube(o,[(x,-5.199,h),(x,-5.069,h),(x,-4.976,h-.054),
                           (x,-4.777,h-.269),(x,-4.509,h-.312)],.047,'plate')
    if tier in (10,12,14,15,16):
        # Weather caps shelter bearings and retain two open flanks so the crew
        # can still inspect the rotating path and the end of each barrel.
        cap=.583 if tier==10 else .84 if tier!=16 else 1.39
        for y in (-3.689,-2.06):
            for s in sides():
                x=s*(w-.506)
                o.rod((x,y,3.749),(x,y,4.164),.027,'gunmetal')
            o.box((0,y,4.199),(2*w,.113,.093),'plate',.008)
        for j in range(2 if tier==16 else 1):
            y=-2.351-j*1.399
            for s in sides():
                x=s*w*.497
                tilt=(0,s*9,0)
                o.box((x,y,4.318+s*x*-.017),(w*1.02,cap,.047),'fleetcoat',.009,tilt)
                for k in range(5):
                    o.box((x,y-cap*.427+cap*.207*k,4.346+s*x*-.017),(w*1.016,.048,.022),'dock',0,tilt)
                o.box((s*w,y,4.147),(.047,cap+.07,.127),'fleetstripe',.007)
    if tier in (13,16):
        # Additional bypass valves and drop pipes along the outside deck.
        s=-1;x=s*(w+.753)
        for j in range(3):
            y=-5.941+j*.836
            o.box((x,y,2.22),(.27,.31,.36),'fleetcoat',.018)
            o.cyl((x-.132,y,2.254),.096,.19,'dock',X,13)
            o.cyl((x-.232,y,2.254),.087,.028,'palezinc',X,13)
            o.bar((x-.256,y-.063,2.282),(x-.256,y+.01,2.242),.016,'blacksteel')
            o.cyl((x,y,1.369),.061,1.371,'gunmetal',Z,12)
            o.cyl((x,y,.589),.072,.321,'fleetstripe',Z,12)
            o.rod((x,y,.434),(s*1.082,y,.765),.059,'fleetcoat',10)

def outfit():
    for kit in orders['orders']:
        rig=kit['model'];part=models[rig]
        if rig=='Banker': banker_kit(part,kit)
        elif rig=='Loader':loader_kit(part,kit)
        elif kit.get('width'):excavator_kit(part,kit)
        else:plant_kit(part,kit)
