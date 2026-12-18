"""Job-specific tools and benches. Coordinates are in the worker's stance.
The props in each Baku take are also the shared Unity meshes for a reassignment.
"""
PALETTE.update(oldsteel="666765",flake='856849',hose='344037',oldzinc='87877e',surveyor='dc5c25',liner='3f4c47',
               drift='957859',flake2='635743',manila='d4bb8a',graph='9b9b88',shine2='abab9d')

def field_tools(chest,number):
    if number==1:
        # Heel and teeth at z = .696, right hand at the rubber end of the ash shaft.
        r=chest.child('Rake',(0,.424,.23))
        a=(-.039,0,.096); b=(.218,-.44,.639)
        r.rod(a,b,.016,'wood',12)
        r.rod((.142,-.31,.477),(.224,-.451,.658),.02,'rubber',10)
        r.rod((-.042,.01,.077),(.017,-.097,.214),.024,'oldzinc',10)
        r.bar((-.205,.01,.081),(.205,.01,.081),.024,'steel',.038,.004)
        for j in range(-4,5):
            x=.047*j
            r.rod((x,.014,.082),(x,-.003,.014),.009,'shoe',6)
            r.rod((x,-.003,.014),(x,-.013,-.004),.007,'oldzinc',6)
        for s in sides():r.rod((s*.137,.013,.093),(.002,-.065,.167),.008,'oldzinc',7)
    elif number==2:
        # The marshal carries the high visibility torch on the forearm joint.
        right=next(p for p in chest.parts if p.name=='ArmR').parts[0]
        t=right.child("Signal",(0,.008,-.322))
        t.cyl((0,-.008,0),.021,.183,'rubber',Y,10,.005)
        t.cyl((0,-.085,0),.025,.033,'plate',Y,10,.003)
        t.cyl((0,.084,0),.031,.056,'seal',Y,12,.006)
        t.cyl((0,.239,0),.023,.267,'surveyor',Y,12,.003,.016)
        t.cyl((0,.37,0),.018,.015,'tape',Y,12,.004)
        for j in range(3):t.cyl((0,.111+j*.018,0),.025,.006,'tape',Y,12)
    elif number==3:
        pad=chest.child("Board",(0,.345,.218))
        pad.box((0,0,0),(.276,.341,.012),'boot',.005)
        pad.box((0,0,.009),(.244,.308,.007),'manila',.003)
        pad.box((0,-.006,.014),(.241,.29,.003),'etched',.001)
        pad.box((0,.148,.024),(.105,.038,.017),'zinc',.005)
        pad.cyl((0,.154,.034),.008,.004,'rubber',Z,8)
        pad.box((-.049,.094,.017),(.102,.013,.002),'teal')
        for j in range(11):pad.box((0,.067-.018*j,.017),(.208,.0014,.002),'graph')
        for j in range(5):pad.box((-.104+.052*j,-.024,.017),(.001,.182,.002),'graph')
        for j in range(6):
            for k in range(3):
                pad.box((-.084+.051*k,.056-.018*j,.019),(.027,.004,.001),'ink',0,(0,0,(k-j)*3))
        pen=chest.child("Pencil",(.062,.354,.253))
        pen.cyl((0,0,.084),.0053,.139,'sun',Z,6)
        pen.cyl((0,0,.007),.001,.015,'cream',Z,6,0,.0053)
        pen.cyl((0,0,.158),.0058,.019,'steel',Z,8)
        pen.cyl((0,0,.173),.0053,.013,'brick',Z,8)
    elif number==4:
        rat=chest.child("Socket",(0,.391,.193))
        rat.cyl((0,0,.037),.027,.061,'chrome',Z,16,.004)
        rat.cyl((0,0,.084),.018,.074,'steel',Z,12)
        rat.cyl((0,0,.119),.046,.035,'nickel',Z,18,.008)
        rat.cyl((0,0,.143),.021,.017,'plate',Z,12,.005)
        rat.cyl((0,0,.158),.013,.017,'chrome',Z,6)
        rat.bar((.031,0,.122),(.291,0,.122),.026,'nickel',.024,.004)
        rat.cyl((.24,0,.122),.022,.159,'rubber',X,12,.006)
        for j in range(4):
            rat.cyl((.181+.034*j,0,.122),.023,.009,'signal',X,10)
        # A short extension handle opposite the ratchet head.
        rat.cyl((-.081,0,.117),.021,.11,'plate',X,10,.004)

def frame(o,cy,w,d,h,tone):
    for s in sides():
        x=s*(w*.5-.047)
        for r in sides():
            y=cy+r*(d*.5-.052)
            o.bar((x,y,h),(x+s*.044,y+r*.062,-.02),.039,tone,.04,.004)
            o.box((x+s*.044,y+r*.062,.014),(.114,.122,.03),'seal',.008)
            o.box((x,y,h-.043),(.057,.069,.084),'steel',.007)
            o.cyl((x+s*.028,y,h-.036),.013,.014,'zinc',X,6)
        o.box((x,cy,h-.212),(.035,d-.033,.031),tone)
        o.box((0,cy+s*(d*.5-.055),h-.087),(w-.06,.042,.042),tone)
    for s in sides():o.bar((-w*.435,cy+d*.5-.046,.076 if s<0 else h-.1),(w*.435,cy+d*.5-.046,.076 if s>0 else h-.1),.019,tone,.034)

def test_tray():
    o=Part('TestTray')
    frame(o,.847,.758,.918,.594,'oldzinc')
    o.box((0,.847,.612),(.771,.949,.035),'steel',.009)
    o.box((0,.847,.637),(.733,.899,.024),'liner',.004)
    for j in range(14):o.box((0,.447+j*.061,.664),(.684,.016,.041),'plate')
    for s in sides():
        x=s*.364
        o.box((x,.847,.723),(.039,.951,.221),'teal',.012)
        o.box((x,.847,.835),(.053,.957,.022),'oldzinc',.006)
        for yy in (.43,.817,1.23):o.cyl((x+s*.021,yy,.774),.014,.016,'zinc',X,6)
        o.box((0,.847+s*.452,.71),(.691,.035,.184),'teal',.009)
        if s<0:
            o.box((.244,.367,.721),(.176,.006,.059),'blacksteel')
            stencil(o,(.248,.362,.723),X,Z,'FT 03',.033,'etched')
    o.box((0,.836,.679),(.701,.876,.035),'till',.01)
    for j in range(98):
        r=R(.018,.058)
        o.blob((R(-.32,.32),R(.445,1.244),R(.687,.706)),(r,r*.87,r*R(.35,.71)),random.choice(['shale','pebble','pebble2','gravel','pay','sand']),4,.23)
    o.pipe([(-.275,1.251,.758),(-.275,1.259,.894),(.249,1.259,.894),(.249,1.265,.749)],.016,'steel')
    o.pipe([(-.304,1.337,.599),(-.399,1.376,.521),(-.476,1.047,.19),(-.461,.772,.038),(-.34,.551,.04),(-.15,.547,.062)],.025,'hose')
    pail(o,(.594,1.092,.017),'red')

def pail(o,at,tone):
    o.lathe(at,[(0,.127),(.314,.147),(.323,.152),(.343,.153),(.347,.147),(.337,.142),(.023,.121)],
            [tone,'seal',tone,tone,tone,tone],Z,16,False)
    o.cyl(V(at)+V((0,0,.155)),.134,.014,'till',Z,16)
    for off in (.293,.316):o.cyl(V(at)+V((0,0,off)),.155,.008,tone,Z,16)
    o.pipe([V(at)+V((.154*cos(j*pi/12),-.03*sin(j*pi/12),.271-.186*sin(j*pi/12))) for j in range(13)],.004,'steel',5)
    o.cyl(V(at)+V((0,-.03,.087)),.011,.089,'blacksteel',X,8)

def test_motor():
    o=Part("Overhaul")
    frame(o,.63,1.19,.666,.703,'plate')
    o.box((0,.63,.716),(1.209,.68,.066),'steel',.013)
    o.box((0,.63,.756),(1.145,.622,.021),'seal')
    for s in sides():
        o.box((s*.146,.544,.785),(.089,.266,.049),'oldsteel',.012)
        for y in (.445,.633):
            o.cyl((s*.156,y,.818),.019,.045,'zinc',Z,6)
    # Pump casing with flange centre and ratchet socket at (-.063, .532, 1.036).
    o.cyl((.011,.605,.894),.121,.354,'heavy',X,20,.013)
    for j in range(9):o.cyl((.068+j*.016,.605,.894),.14,.006,'plate',X,16)
    for x in (-.159,.048):
        o.cyl((x,.605,.894),.147,.03,'worn',X,20,.006)
        ringbolts(o,(x-.019,.605,.894),.131,9,X,.009)
    o.cyl((-.194,.605,.894),.049,.096,'steel',X,12)
    o.cyl((-.247,.605,.894),.036,.058,'chrome',X,14,.003)
    o.cyl((-.066,.555,.972),.089,.126,'oldsteel',Z,20,.012)
    o.cyl((-.063,.532,1.035),.024,.027,'nickel',Z,6)
    for s in sides():o.cyl((-.062+s*.061,.555,1.036),.013,.021,'nickel',Z,6)
    o.box((.435,.661,.841),(.275,.444,.161),'brick',.012)
    o.box((.435,.656,.921),(.269,.441,.012),'blacksteel')
    for k in range(6):o.cyl((.408,.493+k*.061,.954),.021+k*.003,.061,'zinc',Z,8)
    o.box((.435,.886,1.057),(.277,.026,.265),'red',.011,(-16,0,0))
    o.box((.435,.872,1.055),(.239,.012,.228),'seal',.004,(-16,0,0))
    o.cyl((-.433,.768,.887),.05,.243,'orange',Z,14,.011)
    o.cyl((-.433,.768,1.018),.028,.042,'nickel',Z,10)
    o.box((-.433,.768,1.051),(.044,.039,.028),'red',.003)
    o.rod((-.433,.777,1.057),(-.285,.764,1.057),.003,'brick',6)

def cores():
    o=Part("Cores")
    frame(o,.757,1.121,.484,.74,'teal')
    o.box((0,.757,.759),(1.122,.499,.043),'drift',.004)
    for s in sides():o.box((s*.546,.757,.82),(.029,.498,.111),'cedar',.005)
    for j in range(7):
        y=.517+j*.08
        o.box((0,y,.819),(1.104,.012,.094),'plank',.003)
        if j==6:break
        for k in range(6):
            x=-.434+.17*k
            o.cyl((x,y+.04,.818),.032,.155,random.choice(['vein','slate','granite','pebble','quartz']),X,9,.004)
            o.cyl((x+.034,y+.04,.818),.0335,.018,'manila',X,10)
    o.box((0,.507,.822),(.299,.009,.059),'blacksteel')
    stencil(o,(0,.501,.824),X,Z,'CORE BOX',.034)
    pail(o,(-.794,.775,.01),'teal')

def cones():
    o=Part("Lane")
    for s in sides():
        x=.806*s
        o.box((x,.395,.028),(.34,.34,.051),'tread',.021,(0,0,s*12))
        o.lathe((x,.395,.048),[(0,.147),(.059,.118),(.215,.086),(.286,.07),(.335,.059),(.421,.041),(.508,.022),(.511,.013),(.486,.016)],
               ['surveyor','surveyor','tape','surveyor','tape','surveyor','surveyor','seal'],Z,14,False)
