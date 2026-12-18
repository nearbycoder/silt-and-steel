"""Survey camp. +Y faces the yard. The office, garage and wall tent use
separate construction systems. All trim and weatherboards are real sections.
"""
PALETTE.update(larch='7a644c',weatherboard='887055',washedout='978369',pitchwood='71593f',
               stud='74563c',kiln='ab8c61',cambium='b99971',pulpwood='94754d',
               plankend='99764c',sapwood='b49b74',hemlock='735c47',beetle='5c4a39',
               chalk='bab6a6',greeniron='3b534c',greenflashing='526357',roofiron='515954',
               patina='75604c',ballast='605c53',oxblood='783f30',alloy='85877d',wire='292a26',
               windowpan='303b3c',windowlit='725740',glimmer='cbb994',flax='9a8b67',
               duck='877c60',canvas='766d53',drab='615d48',charcoal='363935',tarp='4d5543',
               paleblue='9bada9',paperstock='baae91',card='9e8a68',fieldink='253433',
               pooled='4f5848',firstaid='a54e31',parka='806448',sandbag='7f7356')
boards=('larch','weatherboard','washedout','pitchwood','larch','hemlock')
stencils.update(Y=['002340','2326'],J=['4000261605','2040'],Q=['103041453616050110','3446'])
def front(o,x,y,z,w,d,h,c,bevel=0):o.box((x,y,z),(w,d,h),c,bevel)
def ridge(o,bx,by,height,slope,eave,depth,top):
    angle=math.degrees(math.atan(slope))
    length=math.hypot(eave,slope*eave)
    high=height+eave*slope
    for s in sides():
        rot=(0,s*angle,0)
        x=bx+s*eave/2
        z=(height+high)/2
        front(o,bx+s*(eave-.066),by,height-.072,.122,depth,.163,'beetle')
        o.box((x,by,z),(length+.031,depth,.098),'beetle',0,rot)
        o.box((x,by,z+.063),(length+.078,depth+.035,.052),top,.006,rot)
        n=round(depth/.394)
        for j in range(n+1):
            y=by+depth*(j/n-.5)
            o.box((x,y,z+.098),(length+.067,.019,.043),'greenflashing' if top=='greeniron' else 'alloy',0,rot)
            if j%2==0:o.box((x,y,z-.106),(length-.055,.073,.148),'pitchwood',0,rot)
        for t in sides():
            y=by+t*(depth/2+.019)
            o.box((x,y,z-.033),(length+.065,.068,.224),'chalk',0,rot)
            o.box((x,y+t*.008,z+.079),(length+.095,.084,.044),'greenflashing',0,rot)
        o.box((bx+s*.112,by,high+.13),(.268,depth+.14,.043),'alloy',0,rot)
        # Open metal gutter. A downspout has two elbows and a turned-out foot.
        x=bx+s*(eave+.043)
        for k in [-1,1]:front(o,x+k*.064,by,height-.036,.016,depth+.015,.119,'alloy')
        front(o,x,by,height-.093,.143,depth+.015,.014,'alloy')
        y=by-depth/2+.578
        points=[(x,y,height-.043),(x,y,height-.294),(x-s*.328,y,height-.633),
                (x-s*.328,y,.411),(x-s*.49,y-.313,.212),(x-s*.55,y-.511,.186)]
        plated_tube(o,points,.059,'alloy',9)
        for h in (.44,1.982):o.cyl((x-s*.328,y,h),.069,.044,'plate',Z,10)

def lamp_at(o,p,rot=False):
    P=V(p);u=1 if not rot else -1
    o.box(P,(.087,.088,.214),'plate',.013)
    plated_tube(o,[P,P+V((0,u*.071,.031)),P+V((0,u*.265,.032)),P+V((0,u*.311,-.033))],.018,'blacksteel',8)
    c=P+V((0,u*.311,-.061))
    o.lathe(c,[(-.091,.181),(-.072,.179),(-.02,.072),(.029,.058),(.036,.031)],'greeniron',Z,20)
    o.cyl(c-V((0,0,.098)),.147,.024,'chalk',Z,18)
    o.cyl(c-V((0,0,.142)),.051,.111,'glimmer',Z,12,.024)
    for j in range(6):
        x,y=cos(j*pi/3)*.06,sin(j*pi/3)*.06
        o.rod(c+V((x,y,-.105)),c+V((x*.65,y*.65,-.217)),.004,'plate',5)
    o.cyl(c-V((0,0,.213)),.042,.012,'plate',Z,10)

def sash(o,at,w,h,right=0,trim='chalk',columns=3,open_blind=False):
    # Trim lies on the outside face. Deep mullions, caulk and varied blind
    # heights keep the cool panes from reading as glowing white panels.
    mat=Euler((0,0,-right*pi/2)).to_matrix()
    def B(x,y,z,a,b,c,k):o.box(V(at)+mat@V((x,y,z)),(a,b,c),k,0,mat)
    B(0,.011,0,w+.17,.089,h+.17,'beetle')
    B(0,.057,0,w,.048,h,'seal')
    for j in range(columns):
        x=w*((j+.5)/columns-.5)
        for s in sides():
            B(x,.088,s*h/4,w/columns-.039,.025,h*.47,'windowpan' if s==1 or open_blind else 'windowlit')
        if j>0:B(x-w/(2*columns),.109,0,.036,.048,h,'chalk')
    for s in sides():
        B(s*(w/2+.043),.086,0,.117,.078,h+.151,trim)
        B(0,.089,s*(h/2+.039),w+.225,.093,.091,trim)
    B(0,.121,0,w,.038,.041,trim)
    B(0,.13,-h/2-.095,w+.288,.219,.036,'alloy')
    B(0,.09,h/2+.116,w+.251,.183,.049,'greenflashing')
    for j in range(2 if open_blind else 5):
        B(0,.103,h/2-.029-j*.046,w-.075,.012,.011,'patina')
    for end in [-1,1]:
        B(end*(w/2-.027),.117,0,.015,.055,h,'plate')

def office_door(o,x,y,sill,paint='greeniron'):
    def P(a,b,h):return (x+a,y+b,sill+h)
    o.box(P(0,.045,1.058),(1.154,.145,2.177),'beetle')
    o.box(P(0,.124,1.014),(.936,.069,2.046),paint,.012)
    for s in sides():
        o.box(P(s*.536,.111,1.088),(.114,.11,2.217),'chalk')
        for z in (.303,1.709):o.cyl(P(s*.457,.158,z),.013,.124,'zinc',Z,7)
    o.box(P(0,.116,2.113),(1.221,.11,.139),'chalk')
    o.box(P(0,.121,2.206),(1.323,.194,.067),'alloy')
    o.box(P(0,.169,.176),(.879,.023,.287),'alloy')
    o.box(P(0,.174,1.427),(.629,.026,.844),'seal',.008)
    o.box(P(0,.191,1.427),(.568,.019,.778),'windowpan')
    for j in range(2):o.box(P(0,.204,1.289+j*.259),(.571,.021,.022),paint)
    o.box(P(0,.203,1.429),(.021,.025,.781),paint)
    o.box(P(.354,.17,.937),(.061,.02,.221),'zinc',.007)
    o.cyl(P(.354,.201,.961),.031,.063,'chrome',Y,11)
    o.rod(P(.354,.229,.961),P(.226,.228,.961),.013,'chrome',9)
    o.box(P(0,.225,.017),(1.147,.252,.037),'plate')
    o.box(P(-.215,.175,.808),(.277,.032,.106),'chalk')
    stencil(o,P(-.215,.194,.819),(-1,0,0),Z,'FIRST AID',.032,'oxblood')
    o.box(P(-.016,.177,.815),(.085,.035,.086),'firstaid')
    for a,b in ((.016,.066),(.066,.016)):o.box(P(-.016,.197,.815),(a,.009,b),'chalk')

def vented_flue(o,x,y,roof,top):
    o.box((x,y,roof),(.692,.603,.129),'greenflashing',.012,(0,23,0))
    o.cyl((x,y,roof+.18),.214,.395,'plate',Z,14,tip=.129)
    o.cyl((x,y,(roof+top)*.5),.118,top-roof,'alloy',Z,18)
    for z in (roof+.376,top-.532,top-.28):
        o.cyl((x,y,z),.128,.045,'plate',Z,16)
    o.cyl((x,y,top-.088),.152,.16,'soot',Z,16)
    for j in range(7):o.cyl((x,y,top-.161+j*.027),.157,.006,'zinc',Z,16)
    o.cyl((x,y,top+.054),.226,.108,'alloy',Z,18,tip=.078)
    for s in sides():
        o.rod((x,y,top-.291),(x-.155,y+s*.781,roof+.154),.012,'steel',7)

def office():
    o=Part('Lodge')
    # Sawn timber floor on cribbed piers, insulated frame and lap siding.
    for x in (-2.98,-1.42,0,1.42,2.98):
        front(o,x,.57,.304,.188,6.59,.213,'beetle')
        for y in (-2.632,.316,2.54,3.799):
            front(o,x,y,.071,.381,.342,.216,'ballast',.025)
            front(o,x,y,.196,.332,.287,.059,'greenflashing')
    front(o,0,0,1.731,6.37,5.452,2.667,'beetle')
    for s in sides():
        t=s*2.762
        o.poly([(-3.182,t,3.04),(3.182,t,3.04),(0,t,4.376)],'beetle',(0,0,3.05))
        for i in range(24):
            h=.473+i*.164
            width=min(6.426,(4.39-h)*4.72)
            if width<=0:continue
            o.box((0,t,h),(width,.061,.178),random.choice(boards),0,(-s*6,0,0))
            if i<16:o.box((s*3.2,0,h),(.06,5.519,.18),random.choice(boards),0,(0,s*6,0))
        for x in (-3.165,3.165):front(o,x,t,1.739,.167,.188,2.821,'chalk')
        for y in (-1.22,1.326):sash(o,(s*3.25,y,1.798),1.184,1.033,s,columns=2,open_blind=y<0)
        front(o,s*3.223,0,.421,.126,5.623,.173,'pitchwood')
    ridge(o,0,.038,2.924,.42,3.577,6.486,'greeniron')
    vented_flue(o,1.987,-1.625,3.619,5.148)
    for side in sides():sash(o,(side*1.915,2.79,1.803),1.591,1.084)
    office_door(o,-.123,2.791,.425)
    # Low roof over an independent porch and timber steps.
    for j in range(8):front(o,0,2.69+j*.164,.391,6.41,.157,.058,random.choice(boards))
    front(o,0,3.906,.281,6.514,.076,.266,'pitchwood')
    for j in range(3):
        for x in (-.772,.609):
            front(o,x,4.72-.309*j,.065+j*.062,.171,.326,.146+j*.125,'beetle')
        for t in sides():front(o,-.09,4.713-.308*j+t*.074,.111+.137*j,1.798,.144,.051,'washedout',.005)
        front(o,-.09,4.869-.308*j,.06+j*.137,1.791,.018,.091,'stud')
    for s in sides():
        for dx in (1.126,3.029):
            x=s*dx-.057
            front(o,x,3.754,1.559,.134,.133,2.431,'pitchwood',.006)
            for h in (2.508,.506):
                front(o,x,3.754,h,.155,.156,.164,'plate',.004)
                for v in (-.04,.04):o.cyl((x,3.838,h+v),.021,.018,'zinc',Y,6)
            o.bar((x,3.755,2.093),(x+(s if dx<2 else -s)*.475,3.755,2.584),.096,'hemlock',.087)
            if dx<2:
                o.rod((x,3.802,1.308),(x,4.798,.962),.023,'alloy',9)
                o.rod((x,4.798,.962),(x,4.798,.049),.023,'alloy',9)
                front(o,x,4.806,.05,.174,.137,.09,'ballast')
                front(o,x,4.797,.117,.089,.093,.056,'plate')
        for h in (.656,1.368):front(o,s*2.079-.057,3.756,h,1.883,.094,.095,'larch')
        for j in range(9):
            front(o,s*(1.277+j*.191)-.057,3.754,1.016,.044,.044,.719,'hemlock')
    front(o,0,3.759,2.639,6.576,.131,.174,'stud')
    for j in range(17):o.box((-3.18+j*.398,3.702,2.732),(.061,1.808,.114),'pitchwood',0,(-15,0,0))
    o.box((0,3.692,2.817),(6.729,1.798,.055),'greeniron',0,(-15,0,0))
    for j in range(18):o.box((-3.36+.3953*j,3.697,2.854),(.018,1.834,.041),'greenflashing',0,(-15,0,0))
    front(o,0,4.561,2.523,6.813,.081,.174,'chalk')
    # Paint on the hanging enamel sign and a wired bulletin board.
    for x in (-1.52,1.52):front(o,x,3.692,2.995,.052,.06,.661,'plate')
    front(o,0,3.748,3.19,3.518,.099,.673,'greeniron',.028)
    for h in (2.913,3.473):front(o,0,3.802,h,3.394,.013,.022,'kiln')
    for x in (-1.686,1.686):front(o,x,3.802,3.196,.025,.012,.559,'kiln')
    stencil(o,(0,3.81,3.268),(-1,0,0),Z,'GANNET BASIN',.201,'etched',.934)
    stencil(o,(0,3.812,3.035),(-1,0,0),Z,'FIELD OFFICE',.102,'kiln',1.025)
    for x in (-1.498,1.498):
        o.cyl((x,3.803,3.256),.051,.024,'greenflashing',Y,6)
        o.cyl((x,3.821,3.256),.031,.023,'zinc',Y,6)
    front(o,.741,2.883,1.812,.42,.046,.568,'stud',.007)
    front(o,.741,2.909,1.812,.359,.014,.498,'card')
    for i in range(3):
        x=.66+.091*i;h=1.931-.092*i
        o.box((x,2.922+i*.006,h),(.177,.011,.244),'paperstock' if i!=1 else 'chalk',0,(0,-9+13*i,0))
        o.cyl((x,2.951,h+.066),.012,.019,'oxblood',Y,7)
        for j in range(4):front(o,x,2.945,h+.029-.024*j,.103,.004,.009,'fieldink')
    lamp_at(o,(-.922,2.839,2.566))
    # Radio whip and a grounded service drop.
    x=-3.266
    o.cyl((x,-1.997,3.267),.029,4.372,'alloy',Z,10,tip=.016)
    for z in (.903,2.653):front(o,x,-1.997,z,.192,.10,.079,'plate')
    for j in range(6):
        o.cyl((x,-1.997,4.46+j*.172),.012,1.29-.13*j,'alloy',Y,7)
    front(o,-3.266,-1.961,1.479,.197,.465,.57,'alloy',.018)
    front(o,-3.368,-1.961,1.486,.022,.401,.483,'greenflashing')
    plated_tube(o,[(-3.359,-1.956,1.274),(-3.359,-1.937,.68),(-3.348,-1.71,.523),
                   (-3.32,-1.371,.308),(-3.311,-1.102,.023)],.014,'wire',6)
    front(o,-2.104,3.217,.637,1.238,.42,.084,'larch')
    for s in sides():front(o,-2.103+s*.49,3.215,.526,.082,.388,.24,'hemlock')

def bottle_set(o,x,y):
    # Oxy-fuel trolley, chained bottles, gauges and a looped twin hose.
    for s in sides():
        a=x+.127*s
        color='firblue' if s>0 else 'oxblood'
        o.lathe((a,y,0),[(.086,.096),(.137,.116),(1.173,.114),(1.226,.106),(1.266,.079),
            (1.295,.051),(1.338,.038)],color,Z,14)
        o.cyl((a,y,.787),.121,.106,'chalk',Z,14)
        o.cyl((a,y,1.372),.026,.087,'copper',Z,9)
        o.cyl((a,y,1.421),.044,.014,color,Z,10)
        o.cyl((a,y+.059,1.364),.057,.035,'brass' if 'brass' in PALETTE else 'copper',Y,10)
        o.cyl((a,y+.081,1.367),.047,.017,'chalk',Y,10)
        o.cyl((x+s*.304,y-.021,.132),.134,.075,'rubber',X,15,.013)
        o.cyl((x+s*.344,y-.021,.132),.074,.02,'alloy',X,12)
        o.rod((x+s*.24,y-.101,.134),(x+s*.24,y-.179,1.275),.019,'steel',9)
        o.rod((x+s*.24,y-.179,1.275),(x+s*.24,y-.273,1.315),.022,'seal',9)
    front(o,x,y,.069,.625,.38,.069,'plate')
    for z in (.504,1.084):o.box((x,y,z),(.557,.265,.034),'plate',.015)
    for k in range(3):
        points=[(x-.281-k*.024,y+.199*cos(i*pi/10),.914+.267*sin(i*pi/10)) for i in range(21)]
        plated_tube(o,points,.014,'hose' if k!=1 else 'redoxide',6)

def garage():
    o=Part('Shop')
    # Rolled wall cladding terminating at both sides of the bay opening.
    front(o,0,0,.014,7.863,6.453,.186,'ballast',.036)
    front(o,0,3.722,.031,4.67,1.193,.109,'ballast')
    front(o,0,-3.142,2.088,7.739,.162,4.189,'roofiron')
    for s in sides():
        x=s*3.823
        front(o,x,0,2.041,.143,6.371,4.083,'alloy')
        front(o,x,0,.49,.167,6.39,.912,'oxblood')
        for j in range(27):
            y=-3.109+j*.239
            front(o,x+s*.093,y,2.445,.042,.051,3.11,'roofiron')
            front(o,x+s*.099,y,.465,.044,.052,.91,'redoxide')
        for h in (.073,.956,3.934):front(o,x+s*.093,0,h,.086,6.465,.079,'plate')
        for y in (-3.102,-1.6,0,1.61,3.125):
            front(o,s*3.716,y,2.045,.21,.16,4.04,'plate')
            o.bar((s*3.714,y,3.114),(s*2.764,y,4.201),.101,'alloy')
        for y in (-3.194,3.185):front(o,x,y,2.06,.222,.207,4.106,'oxblood')
        for y in (-1.65,.521):sash(o,(s*3.932,y,2.181),1.512,.721,s,'roofiron',3,True)
        # The gable is solid on both elevations, under the flashing.
        y=s*3.148
        for k in sides():
            o.poly([(-3.812,y+k*.031,3.936),(3.812,y+k*.031,3.936),(0,y+k*.031,5.305)],'roofiron',(0,y,3.911))
        for j in range(31):
            x=-3.714+.2476*j
            height=1.31-.336*abs(x)
            front(o,x,y+s*.054,3.971+.5*height,.061,.045,height,'alloy')
    for x,w,z,h in ((-2.484,2.682,2.003,4),(3.423,.871,2.004,4),(.93,4.218,3.701,.616)):
        front(o,x,3.12,z,w,.172,h,'alloy')
        for j in range(int(w/.211)):
            front(o,x-w/2+.082+j*.211,3.223,z,.044,.064,h,'roofiron')
        if h>1:
            front(o,x,3.214,.477,w,.123,.916,'oxblood')
            front(o,x,3.26,.942,w,.07,.038,'redoxide')
    office_door(o,-2.825,3.206,.116,'oxblood')
    sash(o,(-1.765,3.216,1.622),.545,.781,0,'chalk',1)
    front(o,.915,3.215,3.495,4.569,.219,.157,'plate')
    for s in sides():
        x=.919+s*2.089
        front(o,x,3.23,1.731,.161,.21,3.387,'plate')
        front(o,x,3.352,1.709,.064,.087,3.412,'alloy')
        o.cyl((x,3.713,.488),.067,.981,'railgold',Z,10,.007)
        for j in range(2):o.cyl((x,3.713,.614+j*.216),.069,.102,'soot',Z,10)
        o.cyl((x,3.713,.042),.149,.079,'steel',Z,10)
        lamp_at(o,(x,3.361,3.431))
    # Door tracks disappear into an exposed horizontal barrel.
    for j in range(7):
        front(o,.926,3.063,2.742+j*.105,4.086,.067,.098,'chalk')
        front(o,.926,3.098,2.699+j*.105,4.059,.032,.021,'alloy')
    o.cyl((.928,2.864,3.507),.195,4.372,'steel',X,16,.014)
    front(o,.926,3.115,2.677,4.176,.113,.101,'seal')
    front(o,.012,3.255,3.909,3.86,.106,.619,'oxblood',.009)
    stencil(o,(0,3.316,3.916),(-1,0,0),Z,'FLEET SERVICE',.259,'chalk',.879)
    front(o,-2.804,3.282,2.477,1.227,.072,.297,'fieldink')
    stencil(o,(-2.809,3.324,2.482),(-1,0,0),Z,'PARTS',.133,'etched')
    o.cyl((-.193,3.177,4.665),.263,.211,'plate',Y,17)
    for j in range(-3,4):front(o,-.193,3.295,4.649+j*.061,.461-.039*abs(j),.074,.025,'alloy')
    ridge(o,0,0,3.914,.329,4.199,7.197,'roofiron')
    # Tool chest, service pit, parts rack and mobile torch cart.
    for y in (-1.773,.036,1.782):
        front(o,0,y,3.973,7.561,.152,.16,'plate')
        front(o,.653,y,3.871,2.272,.226,.132,'alloy')
        for s in sides():o.cyl((.644,y+s*.053,3.78),.026,2.113,'glimmer',X,9)
    front(o,.951,-.213,.109,1.012,3.344,.029,'plate')
    for j in range(29):front(o,.945,-1.716+j*.108,.122,.97,.066,.023,'steel')
    for x in (-2.95,.269,3.247):
        for s in sides():front(o,x+s*.413,-2.607,1.09,.053,.699,1.965,'plate')
        for j in range(5):
            h=.313+j*.421
            front(o,x,-2.608,h,.867,.725,.056,'alloy')
            for k in range(3):
                if random.random()<.29:continue
                front(o,x-.221+k*.222,-2.557,h+.176,.211,.438,.292,random.choice(['card','oxblood','firblue','stud']))
                front(o,x-.221+k*.222,-2.331,h+.195,.11,.018,.077,'chalk')
    front(o,1.749,-2.527,.621,1.693,.762,.993,'oxblood',.029)
    for i in range(6):
        front(o,1.751,-2.142,.226+i*.148,1.595,.047,.139,'redoxide',.009)
        front(o,1.748,-2.114,.258+i*.148,1.48,.033,.021,'alloy')
    front(o,1.741,-2.536,1.146,1.781,.817,.063,'pitchwood')
    bottle_set(o,2.641,2.217)
    for j in range(4):
        o.lathe((-1.481,1.738,.128+j*.319),[(0,.305),(.026,.431),(.065,.48),(.239,.48),(.301,.437),(.323,.277)],
                'rubberwall',Z,22,False)
        for k in range(4):o.cyl((-1.481,1.738,.2+j*.319+k*.051),.481,.022,'tread',Z,20)
    for x in (-3.288,-1.656):
        o.cyl((x,3.469,.419),.111,.636,'redoxide',Z,11,.045)
        o.cyl((x,3.469,.81),.044,.239,'plate',Z,9)
        o.cyl((x,3.469,.508),.113,.195,'chalk',Z,11)
        front(o,x,3.464,.893,.186,.046,.046,'signal')
def wall_tent():
    o=Part('Tent')
    # The fly sags between the external guys. A second layer is visible
    # under the eaves. The rolled flap leaves a view of the cot and duffle.
    width,depth=1.948,2.421
    for j in range(17):
        front(o,-1.848+j*.231,0,.043,.228,5.021,.056,random.choice(boards))
    def cloth(rings,face,lining):
        for a,b in zip(rings,rings[1:]):
            for j in range(len(a)-1):
                vertices=[a[j],a[j+1],b[j+1],b[j]]
                o.poly(vertices,face)
                o.poly(vertices[::-1],lining)
    peak=2.822
    def slope(s,t,y,z=0):
        dip=sin(pi*t)**1.5
        pull=sin((y+depth)*pi*4/(2*depth))**2
        return V((s*(2.243*t),y,peak-1.236*t-.089*dip-.041*pull+.012*cos(t*53+y*3)+z))
    def sidewall(s,t,y):
        hem=1.939+.044*sin(17*y)+.022*sin(30*y+3*t)
        dip=sin((y+depth)*pi*4/(2*depth))**2
        x=hem-.102*sin(pi*t)*dip
        return (s*x,y,.067+1.577*t)
    line=[depth*(i/2-1) for i in range(5)]
    for s in sides():
        rows=[];walls=[]
        for j in range(41):
            y=depth*(j/20-1)
            rows.append([slope(s,t/13,y) for t in range(14)])
            walls.append([sidewall(s,t/6,y) for t in range(7)])
        cloth(rows,'flax','duck');cloth(walls,'canvas','drab')
        front(o,s*width,0,.127,.068,4.964,.151,'drab')
        for y in line:
            for t in (-1,1):
                y1=y+t*.014
                if t>0:
                    hem=[slope(s,k/16,y1,.017) for k in range(17)]
                    plated_tube(o,hem,.012,'parka',5)
            o.rod((s*1.966,y,.071),(s*1.966,y,1.741),.027,'alloy',7)
            o.rod((s*1.943,y,1.711),(0,y,2.791),.022,'steel',7)
            a=slope(s,.985,y)
            foot=V((s*2.978,y*1.091,.104))
            o.cyl(foot,.016,.208,'steel',Z,7)
            o.rod(a,foot,.008,'sapwood',5)
            o.rod(a.lerp(foot,.619),foot+V((s*.027,0,.03)),.007,'pulpwood',5)
            o.cyl(a.lerp(foot,.624),.023,.061,'ochrepaint',Y,7)
            o.cyl(a,.036,.066,'alloy',Y,7)
        o.cyl((s*2.224,0,1.587),.027,4.926,'parka',Y,9)
        # End walls and above-door pentagon. The door opening is 910 mm.
        for sign in sides():
            y=sign*depth
            edge=0 if sign<0 else .466
            for i in range(11):
                x=edge+(width-edge)*i/11;u=edge+(width-edge)*(i+1)/11
                def F(v,h):return (s*v,y+.031*sin(v*32+s*h)*sin(h*1.391),h)
                cloth([[F(a,.067),F(a,1.726),F(a,2.764-a*.542)] for a in (x,u)],'duck','canvas')
        o.rod((s*.474,2.46,.079),(s*.474,2.46,2.153),.019,'beetle',9)
        o.cyl((s*.527,2.482,.991),.091,1.85,'flax',Z,14,.018)
        for z in (.416,1.55):o.cyl((s*.527,2.482,z),.095,.048,'parka',Z,12)
    cloth([[(-.467,depth,1.759),(-.467,depth,2.512)],[(0,depth,1.759),(0,depth,2.769)],
           [(.467,depth,1.759),(.467,depth,2.512)]],'flax','duck')
    o.cyl((0,0,2.836),.04,5.052,'drab',Y,9)
    o.cyl((0,2.496,1.831),.118,1.047,'canvas',X,14,.011)
    for s in sides():o.cyl((s*.281,2.497,1.831),.122,.06,'parka',X,11)
    o.cyl((1.188,-1.33,2.69),.101,1.96,'plate',Z,12)
    o.cyl((1.188,-1.33,2.269),.233,.095,'steel',Z,14,tip=.101)
    for z in (3.621,3.712):o.cyl((1.188,-1.33,z),.152,.058,'oldzinc',Z,14)
    o.cyl((1.188,-1.33,3.785),.211,.101,'steel',Z,14,tip=.062)
    front(o,1.188,-1.33,.512,.584,.826,.677,'plate',.039)
    for h in (.862,.922):front(o,1.188,-1.33,h,.702,.976,.067,'blacksteel',.016)
    front(o,-1.184,-.127,.447,1.158,2.249,.182,'tarp',.069)
    front(o,-1.218,-.946,.614,.877,.386,.193,'flax',.067)
    for s in sides():
        for t in sides():o.rod((-1.18+s*.406,.86*t,.439),(-1.189-s*.441,.86*t,.058),.028,'steel',7)
    o.cyl((-.788,1.754,.249),.181,.695,'tarp',X,14,.036)
    for s in sides():o.cyl((-.788+s*.209,1.754,.249),.184,.061,'seal',X,14)
    front(o,-.753,2.531,1.498,.347,.048,.196,'fieldink',.009)
    stencil(o,(-.753,2.558,1.513),(-1,0,0),Z,'BUNK',.061,'etched')
    # A small duckboard mat keeps the opening clear of mud.
    for i in range(5):front(o,.004,2.692+i*.129,.051,1.008,.114,.047,'larch')

def stores():
    o=Part("Crate")
    # Shipping case with battens, fork slots, strapping, bills and stencils.
    for i in range(3):front(o,.41*(i-1),0,.045,.128,.946,.097,'pitchwood')
    for j in range(5):front(o,0,-.4+j*.199,.116,1.18,.194,.053,'kiln')
    front(o,0,0,.537,1.102,.897,.804,'beetle')
    for j in range(5):
        for s in sides():
            front(o,s*.564,0,.21+j*.148,.047,.941,.143,random.choice(('kiln','sapwood','washedout')))
            front(o,0,s*.459,.21+j*.148,1.121,.041,.143,random.choice(('kiln','sapwood','washedout')))
        front(o,0,-.389+j*.196,.941,1.201,.19,.042,random.choice(('kiln','sapwood')))
    for s in sides():
        for t in sides():
            front(o,s*.486,t*.488,.536,.151,.047,.797,'larch')
            for z in (.241,.768):o.cyl((s*.51,t*.516,z),.011,.015,'plate',Y,6)
        for z in (.186,.872):front(o,s*.581,0,z,.052,.966,.099,'larch')
        front(o,s*.379,0,.532,.031,.978,.87,'plate')
        front(o,0,s*.316,.535,1.222,.032,.874,'plate')
        for x in (-.379,.379):front(o,x,s*.503,.746,.055,.018,.059,'alloy')
        stencil(o,(0,s*.488,.718),(-s,0,0),Z,'GANNET',.086,'fieldink')
        stencil(o,(0,s*.488,.611),(-s,0,0),Z,'PARTS    18',.048,'fieldink')
        front(o,-.127,s*.489,.394,.232,.016,.126,'paperstock')
        for j in range(13):front(o,-.224+j*.016,s*.5,.393,.004+(j%4)*.002,.008,.086,'fieldink')
        for u in (.135,.217):
            front(o,u,s*.484,.39,.013,.009,.117,'fieldink')
            for side in sides():o.bar((u,s*.485,.451),(u+side*.031,s*.485,.418),.012,'fieldink')
    o=Part("Diesel")
    # 205 L closed-head drum with rolled hoops, bungs and a flammable placard.
    o.lathe((0,0,0),[(0,.274),(.012,.297),(.027,.296),(.031,.288),(.847,.288),
        (.856,.297),(.877,.297),(.879,.28),(.864,.272)],['plate','oldzinc','plate','oxblood','redoxide','plate','oldzinc','oxblood'],Z,32)
    for z in (.289,.576):
        o.lathe((0,0,z),[(-.026,.288),(-.011,.301),(.011,.301),(.029,.288)],['primer','oxblood','primer'],Z,32,False)
    o.cyl((0,0,.649),.289,.081,'chalk',Z,32)
    for s in sides():
        o.cyl((s*.209,0,.876),.041 if s<0 else .026,.021,'plate',Z,13)
        o.cyl((s*.209,0,.889),.033 if s<0 else .023,.011,'oldzinc',Z,8)
        o.box((0,s*.289,.424),(.143,.019,.143),'chalk',.002,(0,45,0))
        o.box((0,s*.303,.424),(.121,.011,.121),'oxblood',.002,(0,45,0))
        stencil(o,(0,s*.312,.421),(-s,0,0),Z,'3',.083,'chalk')
        front(o,0,s*.29,.764,.213,.016,.073,'fieldink')
        stencil(o,(0,s*.302,.768),(-s,0,0),Z,'DIESEL',.041,'chalk')
    o=Part("Logs")
    # A cribbed stack with stacked rings and checks in each sawn end.
    for s in sides():
        front(o,0,s*1.314,.055,2.281,.224,.13,'hemlock')
        for t in sides():o.rod((s*1.027,t*1.21,.018),(s*1.095,t*1.21,.872),.068,'stud',8)
    for j in range(4):
        for k in range(5-j):
            x=(k-(4-j)*.5)*.392
            z=.301+j*.339;y=R(-.159,.173);r=R(.161,.207);L=R(1.613,1.877)
            o.cyl((x,y,z),r,L*2,random.choice(['beetle','bark','bark2','pitchwood']),Y,13,tip=r*.916)
            for t in sides():
                p=V((x,y+L*t,z))
                cells=V((R(-.021,.015),0,R(-.019,.017)))
                for m,c in enumerate(['cambium','sapwood','pulpwood','plankend','sapwood','kiln']):
                    f=(.92,.865,.737,.714,.543,.283)[m]*(.967 if t==1 else 1)
                    o.cyl(p+cells*(1-f)+V((0,t*(.0015+.0025*m),0)),r*f,.006,c,Y,13)
                a=R(.2,6.28)
                v=V((r*cos(a),0,r*sin(a)))
                p+=V((0,.016*t,0))
                o.poly([p+v*.814,p+v*.281,p+v*.744+V((.007,0,.013))],'beetle',(x,y,z))
            for i in range(4):
                a=R(0,2*pi);px=x+r*.939*cos(a);pz=z+r*.939*sin(a)
                o.rod((px,y-L+.107,pz),(px,y+L-.281,pz),.015,'beetle',5)
    o=Part("Fence")
    for s in sides():
        o.box((s*1.389,0,.576),(.145,.166,1.225),'larch',.007)
        front(o,s*1.389,0,1.185,.158,.179,.061,'oldzinc')
        front(o,s*1.389,0,.141,.154,.169,.311,'beetle')
        o.box((0,.117,.722+s*.225),(2.985,.062,.147),'weatherboard',.006,(0,s*.447,0))
        for z in (.506,.929):o.bolt((s*1.386,.148,z),Y,.024)
        o.box((s*1.388,.101,1.084),(.088,.021,.077),'railgold',.006)
def signs():
    o=Part("Stake")
    for s in sides():
        x=s*.679
        o.box((x,0,1.035),(.122,.119,2.179),'pitchwood',.007)
        o.box((x,0,2.124),(.131,.128,.066),'steel',.004)
        o.box((x,0,.294),(.137,.134,.598),'beetle')
        front(o,x,.061,1.913,.087,.015,.161,'railgold')
        for z in (.196,1.136,1.724):o.cyl((x,.212,z),.023,.024,'plate',Y,6)
    front(o,0,.123,1.392,1.755,.116,.739,'larch',.015)
    for s in sides():
        front(o,0,.126+s*.065,1.402,1.699,.025,.667,'greeniron',.008)
        for h in (1.098,1.69):front(o,0,.125+s*.081,h,1.638,.008,.019,'kiln')
        for x in (-.81,.81):front(o,x,.125+s*.081,1.393,.018,.008,.59,'kiln')
        stencil(o,(0,.125+s*.088,1.587),(-s,0,0),Z,'GANNET BASIN',.094,'kiln')
    front(o,0,.112,.741,1.463,.063,.231,'beetle')
    for s in sides():
        front(o,0,.112+s*.038,.742,1.302,.033,.196,'railgold')
        stencil(o,(0,.112+s*.061,.745),(-s,0,0),Z,'ACTIVE   CLAIM',.087,'fieldink')
    for s in sides():
        for h in (1.149,1.634):
            for x in (-.751,.751):o.cyl((x,.126+s*.091,h),.017,.022,'alloy',Y,6)
    sites=['Alder Bend','Split Timber','Heron Flats','Ox Bow','Copper Mill','Switchback','Larkspur','Cold Iron',
           'Warden Gate','West Spur','Foxfire','Delta Nine','Raven Stair','Juniper Pass','The Narrows','Crown Divide']
    for i,name in enumerate(sites):
        board=Part('Lot'+str(i).zfill(2))
        for s in sides():
            stencil(board,(0,.125+s*.093,1.305),(-s,0,0),Z,name.upper(),min(.177,1.68/len(name)),'etched')
            stencil(board,(.644*s,.125+s*.093,1.593),(-s,0,0),Z,str(i+1).zfill(2),.071,'kiln')
    o=Part('Flag')
    o.cyl((0,0,.925),.016,1.897,'oldzinc',Z,9)
    o.cyl((0,0,.382),.023,.806,'redoxide',Z,9)
    for h in (.702,1.701,1.793):o.cyl((0,0,h),.018,.064,'signal',Z,9)
    o.cyl((0,0,1.914),.023,.093,'railgold',Z,10,.009)
    o.cyl((0,0,.112),.037,.272,'plate',Z,8)
    for y in (-.02,.02):
        o.rod((0,y,1.877),(.009,y,1.589),.005,'chalk',5)
    tail=o
    for j in range(3):
        tail=tail.child('Tab'+str(j),(.185 if j else .014,0,0 if j else 1.864))
        def L(a,b):
            t=(j+a)/3
            return (a*.185,.016*sin(a*6.2831)*sin(b+1.3),-.038*t-b*.252*(1-.34*t)+.012*sin(3.14159*a))
        for i in range(5):
            f=i*.2
            t=[L(f,0),L(f+.2,0),L(f+.2,1),L(f,1)]
            col='chalk' if j==0 and i==1 else 'surveyor'
            tail.poly(t,col);tail.poly(t[::-1],col)
    front(o,0,.036,1.213,.279,.023,.15,'paperstock')
    stencil(o,(0,.053,1.232),(-1,0,0),Z,'CORE',.05,'fieldink')
    stencil(o,(0,.053,1.176),(-1,0,0),Z,'SAMPLE',.03,'fieldink')
    o=Part('Cache')
    # Weather-sealed sample case with a clamped lid and folding pull handles.
    for z,d,h,c in ((.291,.671,.538,'tarp'),(.608,.68,.169,'tarp')):
        o.box((0,0,z),(1.091,d,h),c,.046)
    for z in (.045,.491,.558):o.box((0,0,z),(1.123,.677,.045),'charcoal',.014)
    for s in sides():
        for x in (-.49,-.331,.331,.49):o.box((x,s*.339,.288),(.061,.044,.394),'drab',.008)
        for x in (-.409,.409):
            o.box((x,.365*s,.514),(.094,.038,.189),'plate',.009)
            o.box((x,.398*s,.552),(.064,.03,.107),'alloy',.005)
            for z in (.448,.578):o.cyl((x,s*.406,z),.016,.116,'zinc',X,7)
        for j in (-1,1):o.box((s*.538,j*.241,.299),(.063,.092,.512),'drab',.013)
        o.box((0,s*.352,.249),(.502,.022,.197),'fieldink',.008)
        stencil(o,(0,s*.369,.296),(-s,0,0),Z,'FIELD KIT',.059,'chalk')
        stencil(o,(0,s*.369,.207),(-s,0,0),Z,'GB  605',.043,'kiln')
        o.box((s*.477,0,.696),(.093,.518,.034),'seal',.011)
        o.box((s*.554,0,.364),(.046,.329,.169),'plate',.008)
        for j in sides():
            o.cyl((s*.583,j*.118,.398),.026,.038,'alloy',Y,9)
            o.rod((s*.585,j*.118,.398),(s*.624,j*.118,.277),.014,'zinc',7)
        o.cyl((s*.623,0,.277),.029,.265,'rubber',Y,12)
    for j in range(4):o.box((-.318+j*.212,0,.694),(.073,.592,.031),'drab',.008)
    o.box((0,0,.717),(.496,.285,.022),'railgold',.004)
    stencil(o,(0,0,.734),X,Y,'SUPPLY',.088,'fieldink')

def wilderness():
    o=Part('Snag')
    o.cyl((0,0,1.94),.219,4.076,'bark2',Z,7,tip=.071)
    for j in range(7):
        a=j*pi*.783
        o.rod((0,0,1.067+j*.438),(.833*cos(a),.772*sin(a),1.747+j*.432),.056,'bark',5)
    o=Part('Falcon')
    o.blob((0,0,0),(.208,.61,.184),'bark',6)
    o.cyl((0,.274,.012),.096,.173,'cream',Y,7,tip=.063)
    for s in sides():
        wing=o.child('Wing'+('R' if s>0 else 'L'),(s*.062,0,.04))
        wing.box((s*.356,-.057,0),(.739,.278,.064),'tire',.021,(0,s*-11,-s*11))
        wing.box((s*.819,-.193,.068),(.375,.205,.052),'bark2',.016,(0,s*5,-s*23))
