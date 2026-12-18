"""Gannet assay office. Bench, recovery sample, balance and mechanical calibration kit.
Small dimensions here are physical metres. The close camera enlarges the entire set as one.
"""
random.seed(12379)
PALETTE.update(enamel='2e4e4a', keymat='485250', truss='3f4038', parchment='d2c6a4',
    milk='eee2c2', ochreink='9d4d2d', bakelite='1c2525', scratch='857663',
    liquid='15221c', readout='c7e7bf', anodized='767869', electrum='efbb47', gilt='af7d19',
    brass='af8a49', shim='72716c', tyre='211f1c', hardwood='645040', pinewood='998066',
    aurum='ffda72', ochre='bd8427', honey='efb33c', sedge='905614',
    spun='c0c4c0', machined='b0b4b3', burnished='878a83', drawsteel='abaeaa',
    elm1='756255',elm2='634b3d',elm3='96816a',elm4='7c6956')
stencils.update({'I':['0040','2026','0646'],'M':['0600234046'],'O':['103041453616050110'],
    'P':['06003041423303'],'B':['060030414233031334453606'],'U':['000516364540'],'K':['0006','400346'],
    'Y':['0013234041','2326'],'J':['004045360605'],'Z':['00400646'],'Q':['103041453616050110','2346'],
    '-':['0333'],'/':['4006'],'.':['2526']})

def bench(o):
    table=o.child('Bench',(0,0,0))
    # Scuffed worktop with a waxed edge, recessed screws and printed lot bags.
    for j in range(-7,8):
        y=j*.153
        table.box((0,y,-.022),(3.8,.152,.044),random.choice(['elm1','elm2','elm3','elm4']),.0025)
        for k in range(9):
            x=R(-.97,.97);a=R(-.056,.056)
            table.box((x,y+a,.00022),(.06+R(.04,.21),R(.00012,.00071),.00009),random.choice(['pinewood','bark','scratch','hardwood']),0,(0,0,R(-.85,.85)))
        for x in (-.623,.188,.776):
            table.cyl((x,y-.056,.00034),.0045,.0004,'plate',Z,10)
            table.bar((x-.002,y-.0567,.00066),(x+.002,y-.0553,.00066),.0008,'zinc')
    for i in range(2):
        x=-.314-i*.092;y=.036-i*.056
        slot=table.child("Ledger"+str(i),(x,y,.0032+i*.002))
        slot.box((0,0,0),(.221,.326,.003),'parchment' if i==0 else 'milk',.0007)
        slot.box((0,-.113,.0018),(.187,.024,.00028),'enamel')
        stencil(slot,(0,-.112,.00219),(-1,0,0),(0,-1,0),'GANNET ASSAY',.011,'milk')
        for k in range(18):
            slot.box((0,-.087+k*.012,.0019),(.192,.00041,.0002),'anodized')
        for k in [-.092,-.044,.054,.086]:slot.box((k,.015,.0019),(.00044,.204,.00022),'anodized')
        for k in range(11):
            for j in range(8):
                slot.rod((.027-j*.006,-.084+k*.012,.0024),(.023-j*.006,-.081+R(-.002,.002)+k*.012,.0024),.00066,'enamel',4)
    # A graphite pencil, folded sample envelopes and heavy kraft tags.
    for i in range(2):
        p=V((-.238-i*.028,.201+i*.045,.006))
        v=V((.057+i*.039,-.139,.0005));n=v.normalized()
        table.rod(p,p+v,.0048,'sun' if i==0 else 'red',6)
        table.rod(p+v-n*.009,p+v,.0053,'zinc',9)
        table.rod(p+v,p+v+n*.008,.0045,'brick',9)
        table.cyl(p-n*.006,.0006,.012,'plank',n,6,tip=.0048)
        table.rod(p-n*.014,p-n*.011,.00083,'soot',5)
    for j in range(2):
        x=.263+j*.019;y=.215+j*.041
        table.box((x,y,.004+j*.007),(.111,.155,.007),'parchment' if j else 'plank',.0025,(0,0,19))
        table.box((x-.014,y+.042,.009+j*.007),(.112,.043,.003),'plank',.00064,(0,0,19))
    table.box((.315,.251,.016),(.092,.067,.003),'milk',.001)
    stencil(table,(.316,.242,.0182),(-1,0,0),(0,-1,0),'LOT 27',.011,'ochreink')
    # A shallow enamel finishing pan and a pair of brass forceps.
    pan=(.325,-.177,.057)
    table.lathe(pan,[(-.056,.097),(-.054,.111),(.006,.171),(.013,.173),(.013,.168),(-.051,.107)],'hunter',Z,44,False)
    table.cyl((pan[0],pan[1],.008),.108,.006,'enamel',Z,40)
    for j in range(84):
        theta=R(0,2*pi);r=R(.057,.105)
        table.blob((pan[0]+r*cos(theta),pan[1]+r*sin(theta),.013),(.004,.003,.0015),random.choice(['silt','slate','gold','iron']),4,.27)
    for i in (-1,1):
        table.bar((.193,.019,.004),(.144+i*.009,.129,.004),.0031,'brass',.004)
        table.bar((.144+i*.009,.129,.004),(.141+i*.004,.149,.002),.0025,'chrome',.0021)
    for j in range(3):
        x=.219+j*.028;y=.116-j*.025
        table.lathe((x,y,0),[(.001,.013),(.003,.014),(.021,.014),(.022,.01),(.024,.007),(.028,.007),
              (.029,.011),(.034,.011),(.035,.009)],'brass',Z,14)
    table.pipe([(-.01,-.15,.025),(-.034,-.233,.012),(-.151,-.267,.008),(-.229,-.207,.008),(-.439,-.338,.008)],.004,'tyre',9)

def balance(o):
    # Rubber feet, powder-coated casting and stainless load platter.
    for sx in sides():
        for sy in sides():
            o.cyl((sx*.104,sy*.127,.0092),.014,.018,'rubber',Z,14,.0012)
            o.cyl((sx*.104,sy*.127,.016),.011,.008,'zinc',Z,12)
    o.box((0,.015,.029),(.266,.332,.039),'bakelite',.013)
    o.box((0,.013,.039),(.276,.332,.023),'enamel',.011)
    o.box((0,-.018,.055),(.273,.265,.031),'enamel',.011)
    o.box((0,-.018,.07),(.261,.261,.013),'keymat',.006)
    for s in sides():
        for j in range(11):
            o.box((s*.1373,-.084+j*.011,.05),(.001,.0052,.014),'liquid',.0004)
        for t in sides():
            o.cyl((s*.116,t*.114-.017,.077),.004,.001,'zinc',Z,9)
            o.box((s*.116,t*.114-.017,.0778),(.005,.001,.00061),'plate')
    o.cyl((0,-.022,.081),.075,.016,'steel',Z,36)
    o.lathe((0,-.022,.09),[(-.008,.097),(-.0075,.106),(-.006,.110),(-.003,.113),(.0,.114),(.002,.1138),
        (.004,.112),(.005,.111),(.0057,.099)],'machined',Z,86)
    o.lathe((0,-.022,.096),[(0,.072),(.001,.079),(.002,.082),(.005,.086),(.011,.091),(.018,.094),
        (.022,.095),(.023,.096),(.025,.0965),(.026,.096),(.0266,.095),(.026,.0935),
        (.025,.093),(.019,.092),(.012,.089),(.007,.085),(.004,.081),(.0036,.078)],'spun',Z,96,False)
    o.cyl((0,-.022,.0984),.081,.0027,'burnished',Z,96)
    for j in range(3):
        o.lathe((0,-.022,.09974),[(0,.068+j*.004),(.00022,.0683+j*.004),(.00023,.0685+j*.004),
            (0,.0688+j*.004)],'spun',Z,96,False)
    # Raised display at 31°. Each digit is its own seven-segment module.
    phi=rad(-31); Rm=Euler((phi,0,0)).to_matrix()
    origin=V((0,.143,.061));ux=V((-1,0,0));up=Rm@V((0,-1,0));normal=Rm@V(Z)
    def loc(x,y,z):return origin+ux*x+up*y+normal*z
    def panel(x,y,z,l,b,h,c,v=0):o.box(loc(x,y,z),(l,b,h),c,v,Rm)
    panel(0,0,-.009,.275,.083,.028,'enamel',.006)
    panel(0,0,.005,.251,.061,.006,'bakelite',.002)
    panel(-.025,0,.009,.139,.039,.0035,'zinc',.0014)
    panel(-.025,0,.011,.132,.034,.0028,'liquid',.00052)
    stencil(o,loc(-.025,-.024,.0094),ux,up,'GANNET    GB-60    PRECISION',.0041,'zinc')
    stencil(o,loc(-.111,.001,.0097),ux,up,'GS',.009,'sun')
    stencil(o,loc(.030,-.006,.0138),ux,up,'G',.006,'readout')
    stencil(o.child("Kilo",(0,0,0)),loc(.024,-.006,.0138),ux,up,"K",.006,"readout")
    for i in range(2):
        for j in range(3):
            x=.061+j*.023;y=.011-i*.022
            panel(x,y,.009,.018,.015,.004,'red' if (not i and not j) else 'keymat',.001)
            stencil(o,loc(x,y,.0116),ux,up,('ON','T','Z','CAL','M','OFF')[i*3+j],.005,'white')
    for i in range(6):
        cx=-.077+i*.0165+(.0031 if i>=3 else 0)+(.0031 if i>=4 else 0)
        for j,(dx,dy,length,depth) in enumerate([(0,.01,.0102,.00176),(.0054,.005,.00175,.0084),(.0054,-.005,.00175,.0084),
            (0,-.01,.0102,.00176),(-.0054,-.005,.00175,.0084),(-.0054,.005,.00175,.0084),(0,0,.0102,.00176)]):
            l=o.child("LED%d%d"%(i,j),loc(cx+dx,dy,.0132))
            l.box((0,0,0),(length,depth,.00051),'readout',.00015,Rm)
    for ix,x in enumerate((-.01456,-.03416)):
        dot=o.child(('Decimal','Milli')[ix],loc(x,-.009,.0131))
        dot.box((0,0,0),(.0022,.0024,.00055),'readout',0,Rm)

def flake(o,rng,p,size):
    """A worn, irregular platelet. The low rim carries a rolled bevel."""
    r=rng.uniform
    mat=Euler((r(-.42,.42),r(-.47,.47),r(0,2*pi))).to_matrix()
    col=rng.choice(['gilt','electrum','hot','gold','gold','aurum','honey','ochre','electrum'])
    squash=r(.44,.96)
    deep=r(.21,.56)
    def local(x,y,z):return V(p)+mat@V((x*size,y*size*squash,z*size*deep))
    rim=[]
    for i in range(5):
        a=i*2*pi/5+r(-.21,.21)
        f=r(.61,1.14)
        rim.append(local(f*cos(a),f*sin(a),r(-.4,.31)))
    cap=local(r(-.33,.33),r(-.33,.33),r(.67,1.1));foot=local(0,0,-.64)
    for i in range(5):
        o.poly([rim[i-1],rim[i],cap],col)
        o.poly([rim[i],rim[i-1],foot],col)

def cleanout(o):
    # The contact patch is an asymmetric granular mound. Ragged bands of
    # concentrate carry a layer of hammered nuggets, coarse flakes and fines.
    ore=o.child("Cleanout",(0,-.022,.100))
    rng=random.Random(291);U=rng.uniform
    def bed(t,r):
        x=r*cos(t);y=r*sin(t)
        f=1+.081*sin(t*4+2)+.05*sin(t*5+.41)+.054*cos(t*7)
        h=.0251*max(0,1-r/.057)**1.28
        z=h*(.974+.079*sin(x*210+y*64)+.039*cos(212*y-51*x))
        return x*f-.003,y*f+.002,z
    rings=[]
    for j in range(25):
        ring=[]
        for k in range(59):
            x,y,z=bed((k+.21*(j%2))*2*pi/59,.00013+j*.00222)
            ring.append((x,y,max(-.00049,z+U(-.0024,.0011)-.0012)))
        rings.append(ring)
    for group,outer in zip(rings,rings[1:]):
        for i in range(len(group)):
            ore.poly([group[i-1],outer[i-1],outer[i]],rng.choice(['gilt','sedge','gilt','honey','sedge','ochre']))
            ore.poly([outer[i],group[i],group[i-1]],rng.choice(['gilt','honey','sedge','ochre']))
    for j in range(2200):
        t=U(0,2*pi)
        r=.05*U(.01,1)**.61 if j<1940 else U(.044,.07)
        if j>=1940 and j%3:t=.87*round(t/.87)+U(-.22,.22)
        x,y,z=bed(t,r)
        radius=U(.00136,.00289) if j<1940 else U(.00058,.00184)
        if j%37==0:radius*=1.7
        flake(ore,rng,(x,y,max(0,z+U(-.00068,.00082))+.17*radius),radius)
    # A lid beside the weekly jar and the folded brass screen.
    o=o.child("Jars",(0,0,0))
    for x,y,r,h in [(.135,-.21,.031,.098),(.055,-.221,.027,.011),(-.136,-.209,.014,.069)]:
        o.lathe((x,y,.001),[(0,r*.81),(.006,r),(.66*h,r),(.81*h,r*.82),(.84*h,r*.8),(.96*h,r*.8),(h,r*.79)],
                ['edge','glass','shine','chrome','black','edge'],Z,28)
        for j in range(3):
            o.cyl((x,y,.87*h+.04*h*j),r*.86,.0015,'zinc',Z,25)
        if h>.05:
            o.cyl((x,y,.452*h),r*1.013,h*.35,'milk',Z,30)
            stencil(o,(x,y+r*1.023,h*.457),(-1,0,0),Z,'AU',r*.37,'lead' if 'lead' in PALETTE else 'ink')

def assay_scoop(o):
    # Tinned sample scoop. The flared sides meet in a narrow pouring lip.
    # Its origin is the release point, not the centre of the handle.
    scoop=o.child("Scoop",(.022,-.022,.223))
    flare=[(0,.011,.004),(.013,.015,.008),(.039,.033,.027),(.066,.042,.041),
           (.102,.048,.046),(.136,.046,.047),(.151,.039,.046),(.158,.029,.046)]
    def folded(x,w,rise):
        return [(x,-w,rise),(x,-w*.892,rise*.31),(x,-w*.764,rise*.088),
            (x,-w*.574,0),(x,w*.574,0),(x,w*.764,rise*.088),(x,w*.892,rise*.31),(x,w,rise)]
    pan=[folded(*p) for p in flare]
    outer=[[V((x,y,z-.0012)) for x,y,z in ring] for ring in pan]
    scoop.loops([ring[::-1] for ring in pan],'drawsteel',False,False)
    scoop.loops(outer,'steel',False,False)
    for k in (0,-1):
        edge=[V(ring[k]) for ring in pan]
        plated_tube(scoop,edge,.00139,'chrome',8)
        for a,b in zip(edge,edge[1:]):
            if a.x>.048:
                scoop.bar(a-V((0,0,.006)),b-V((0,0,.006)),.003,'oldsteel',.0023)
    for k in (0,-1):plated_tube(scoop,pan[k],.00115,'chrome',8)
    scoop.poly(pan[-1],'nickel')
    scoop.poly(pan[-1][::-1],'steel')
    plated_tube(scoop,[pan[-1][0],pan[-1][-1]],.001726,'chrome',7)
    # The gooseneck joins a turned hickory handle and a peened ferrule.
    scoop.box((.157,0,.019),(.008,.047,.028),'zinc',.003)
    for j in (-1,1):
        scoop.cyl((.153,j*.018,.023),.004,.015,'oldsteel',X,8,.0009)
    scoop.lathe((.161,0,.024),[(0,.011),(.013,.009),(.023,.009),(.025,.014),
        (.032,.015),(.035,.0156),(.167,.016),(.18,.013),(.183,.007)],
        ['plate','nickel','steel','brass','oldsteel','oldcedar','hardwood','brass'],X,14)
    for a in range(3):
        scoop.cyl((.187+.003*a,0,.024),.0156,.0011,'oldzinc',X,14)
    for k in range(7):
        scoop.cyl((.213+k*.014,0,.024),.0161,.0017,'hardwood',X,16)
    for side in (-1,1):
        for j in range(4):
            x=.076+j*.016
            scoop.bar((x,side*.044,.032),(x,side*.046,.038),.0015,'plate',.0011)
    # A small charge lying in the throat of the scoop. The solid core
    # recedes into the scoop as the free grains leave the edge.
    ore=scoop.child('Packet',(0,0,0))
    rng=random.Random(791);U=rng.uniform
    def stock(x,t):
        d=max(0,sin((x/.15)**1.64*pi))**.57
        w=min(.009+x*.272,.031)*(.74+.26*d)
        return x,t*w,(.002+.022*d*max(0,1-t*t))*(1-.144*cos(377*x+t*15))
    strips=[[stock(.001+j*.0038,(i-9)/9) for i in range(19)] for j in range(40)]
    for a,b in zip(strips,strips[1:]):
        for i in range(1,len(a)):
            ore.poly([a[i-1],b[i-1],b[i],a[i]],rng.choice(['gilt','sedge','honey','ochre']))
    for i in range(1274):
        x,y,z=stock(U(.001,.149),U(-1,1))
        flake(ore,rng,(x,y,z),U(.00092,.00263))
    # The left glove is wrapped round the handle. Bake the curled glove and
    # sleeve in the handle frame with one pivot for Baku's wrist compensation.
    arm=scoop.child('Assayer',(.255,0,.024))
    cuff=arm.child('Tailor',(0,0,0))
    hand(cuff,-1,0)
    fabric(cuff,[(0,0,-.251,.047,.047),(.009,0,-.237,.051,.058),(.006,0,-.215,.048,.052),
        (.002,.001,-.203,.066,.064),(-.003,-.004,-.19,.067,.065),(.001,0,-.178,.062,.063),
        (.005,0,-.129,.068,.071),(.011,0,-.111,.071,.076),(.011,.001,-.093,.07,.074),
        (.015,-.002,-.073,.073,.075),(.009,.001,-.062,.071,.073),(.011,.003,-.05,.078,.079),
        (.006,.001,.044,.08,.08),(-.011,.016,.106,.09,.082),(-.023,.016,.214,.09,.084)],
        ['boot','stormblue','stormblue','marine','stormblue','stormblue','stormblue','flame',
         'tape','flame','stormblue','stormblue','stormblue','stormblue'],18,.867,.066)
    spin=rad(21)
    mat=Matrix(((0,1,0),(-sin(spin),0,-cos(spin)),(-cos(spin),0,sin(spin))))
    def sew(m,center):
        p=center+m.pivot
        start=len(arm.verts)
        arm.verts.extend(mat@(v+p) for v in m.verts)
        arm.faces.extend(tuple(start+j for j in f) for f in m.faces)
        arm.colors.extend(m.colors)
        for child in m.parts:sew(child,p)
    sew(cuff,V((0,-.006,.326)))
    arm.parts.clear()

def assay_shed(o):
    # Low window, milled tongue-and-groove lining and rolled sill. In the
    # stopped macro lens the window edge provides a frame for the forest.
    s=o.child('AssayOffice',(0,0,0))
    rng=random.Random(9283);U=rng.uniform
    for i in range(-15,16):
        x=.126*i
        left=abs(x)>.776
        top=1.67 if left else .089
        s.box((x,-.729,(top-.052)*.5),(.125,.034,top+.052),rng.choice(boards),.0026)
        if not left:s.box((x,-.729,1.41),(.125,.034,.52),rng.choice(boards),.0026)
        s.cyl((x+.028,-.709,.063),.0028,.005,'oldsteel',Y,6)
    s.box((0,-.701,.116),(1.76,.127,.067),'larch',.008)
    for i in (-1,0,1):
        x=i*.81
        s.box((x,-.688,.674),(.061 if i else .028,.061,1.09),'stud',.004)
        for edge in sides():
            s.box((x+edge*(.029 if i else .013),-.697,.674),(.012,.024,1.09),'pitchwood',.003)
        s.cyl((x,-.655,.193),.004,.007,'zinc',Y,7)
    for i in range(3):
        s.box((0,-.696,.166+i*.476),(1.61,.041,.029),'hemlock',.003)
    s.box((0,-.676,.141),(1.658,.089,.015),'kiln',.005)
    # A stack of ribbed core boxes with galvanized corners.
    for side in (-1,1):
        for i in range(2 if side>0 else 3):
            x=side*(.68+.0513*i)
            y=-.548+.029*i
            z=.061+i*.123
            s.box((x,y,z),(.587,.294,.122),'pitchwood',.006)
            for j in range(5):
                s.box((x,y+.151,z-.048+j*.024),(.589,.013,.0238),rng.choice(boards),.00075)
            for end in (-1,1):
                s.box((x+end*.257,y+.16,z),(.033,.009,.124),'oldsteel',.001)
                for b in (-1,1):
                    s.cyl((x+end*.257,y+.166,z+b*.041),.0039,.004,'zinc',Y,8)
            for j in range(4):
                s.box((x,y+.071*(j-1.5),z+.06),(.594,.0698,.009),rng.choice(boards),.002)
            s.box((x,y+.161,z),(.226,.006,.067),'card',.00093)
            s.box((x,y+.1645,z+.024),(.227,.001,.009),'oxblood')
            stencil(s,(x,y+.166,z-.0027),(-1,0,0),Z,'G B   /   01'+str(6-i+side),.023,'fieldink')
    # Lidded glass specimen vials in a bored cedar rack.
    s.box((.028,-.477,.029),(.342,.124,.058),'cedar',.004)
    for i in range(7):
        x=i*.046-.109
        s.cyl((x,-.472,.058),.021,.002,'black',Z,16)
        if i in (1,5):continue
        h=U(.062,.083)
        s.lathe((x,-.472,.056),[(0,.018),(h-.017,.018),(h-.009,.014),(h,.014)],['glass','shine','glass'],Z,16)
        s.cyl((x,-.472,.056+h),.017,.012,'oldzinc',Z,14,.001)
        s.cyl((x,-.472,.077),.0185,.027,'card',Z,17)
        stencil(s,(x,-.452,.078),(-1,0,0),Z,'0'+str(i+1),.009,'fieldink')
        for j in range(2):
            s.cyl((x,-.472,.054+h+j*.0038),.0178,.00077,'zinc',Z,16)
    # Lamp at the end of the scale. Folded arms and exposed springs carry
    # the shade, keeping the neck clear of the pouring path.
    x,y=-.411,-.325
    s.lathe((x,y,0),[(.001,.073),(.007,.077),(.009,.076),(.018,.068),(.019,.025),(.04,.021)],'greeniron',Z,32)
    hinge=V((x,y,.033))
    arm=V((x-.161,y-.088,.264))
    head=V((x+.051,y-.044,.428))
    for a,b in ((hinge,arm),(arm,head)):
        for side in (-1,1):
            offset=V((0,.008*side,0))
            s.bar(a+offset,b+offset,.012,'enamel',.009,.002)
        t=(b-a).normalized()
        s.cyl(b,.017,.023,'zinc',Y,16,.001)
        s.cyl(b,.009,.029,'plate',Y,7,.001)
        s.cyl(a+t*.111+V((0,.015,0)),.0032,.183,'oldsteel',t,8)
        for j in range(16):s.cyl(a+t*(.083+j*.0048)+V((0,.015,0)),.0052,.00165,'zinc',t,9)
    n=V((.39,.47,-.84)).normalized()
    s.lathe(head,[(0,.023),(.012,.025),(.038,.025),(.052,.046),(.099,.074),(.114,.081),(.119,.082),
        (.12,.079),(.11,.077),(.061,.039),(.05,.021)],['black','greeniron','greeniron','greeniron','enamel',
        'greeniron','worn','cream','cream','milk'],n,32,False)
    s.cyl(head+n*.095,.041,.006,'glimmer',n,26,.0015)

def scales():
    o=Part("Scale")
    bench(o);balance(o);cleanout(o);assay_scoop(o);assay_shed(o)
scales()
