"""Survey and wash crew. All dimensions in metres, +Y faces up the excavator track.
Each section of the coveralls is sewn around the same articulated landmarks. The
cuffs, sleeves and padded knees overlap the joints as the operator crouches.
"""
def oval(x,y,z,rx,ry,n=16,squash=1,fold=0,angle=0):
    def sp(v):
        return math.copysign(abs(v)**squash,v)
    out=[]
    for i in range(n):
        t=(i/n)*2*pi
        d=1+fold*(.48*sin(5*t+angle)+.39*sin(9*t+angle*3)+.22*sin(3*t-1+angle))
        out.append((x+rx*sp(cos(t))*d,y+ry*sp(sin(t))*d,z+fold*.046*sin(3*t+angle*.6)))
    return out

def fabric(o,sections,c,n=16,squash=.94,fold=.038):
    rings=[oval(*p,n,squash,fold,j*.87) for j,p in enumerate(sections)]
    o.loops(rings,c)
    return rings

def capsule(o,at,size,c,n=12,rot=(0,0,0),steps=7):
    m=Euler(tuple(rad(a) for a in rot)).to_matrix()
    rings=[]
    for j in range(steps):
        angle=pi*((j+.06)/(steps-.88)-.5)
        v=cos(angle)
        rings.append([V(at)+m@V((v*size[0]*cos(i*2*pi/n),v*size[1]*sin(i*2*pi/n),sin(angle)*size[2])) for i in range(n)])
    o.loops(rings,c)

# A curved last for the safety boots. The lug tread follows the sole outline,
# tightens through the arch and lifts under the toe. Coordinates are relative
# to the ankle pivot. The load-bearing surface is 117 mm below that pivot.
PALETTE.update(lugsole='26251f',burnish='71503a',counter='463025',edgewelt='795f40',
               cordura='353b39',ducktrim='54513f',patella='373833',scuff='494942',
               grommet='957a50',bindtape='342f29',sock='3c3930',thread='afa083')
# The wash crew use tall pull-ons with a vulcanised toe. Grease and fitting
# work calls for the heavy strap-on guards. A double front is cut into the
# lighter field trousers, so the patella and its darts bend with the cloth.
PALETTE.update(gum='443e32',shore='343d37',fisher='414938',drysuit='4a533f',
               drag='33352f',piping='847149',malt='74603a',arnica='b4a867',
               wax='595443',graphite='2d3639',hemp='71654b',pumice='596165',
               tar='232927',dullgreen='35413d',lining='716a4c',rind='70543a',
               collartrim='70614b',nickeltape='b4b6a8',woodsmoke='594c3a')
WELLIES={1:('shore','fisher','malt'),5:('tar','graphite','arnica'),
         9:('dullgreen','drysuit','piping'),10:('drag','gum','collartrim')}
MOULDED={0,4,8}
DOUBLE_FRONT={2:'pumice',3:'hemp',6:'graphite',7:'wax',11:'pumice',12:'woodsmoke'}

def gaiter(o,s,n):
    skin,shell,edge=WELLIES[n]
    # Shape tapers through the ankle and bells out again over the calf.
    # The lower three rings follow the foot bone at the ankle break.
    shaft=[
        (0,-.007,-.392,.054,.059),(0,-.007,-.379,.06,.065),
        (0,-.008,-.367,.058,.065),(0,-.008,-.362,.062,.069),
        (0,-.008,-.357,.061,.068),(0,-.01,-.352,.058,.066),
        (0,-.011,-.344,.059,.067),(0,-.012,-.339,.06,.068),
        (0,-.013,-.334,.06,.069),(0,-.015,-.309,.065,.072),
        (0,-.019,-.261,.074,.079),(0,-.021,-.213,.081,.085),
        (0,-.021,-.19,.083,.086),(0,-.022,-.184,.084,.087),
        (0,-.022,-.179,.084,.087),(0,-.022,-.175,.083,.085),
        (0,-.022,-.171,.081,.083)]
    rings=[oval(*row,18,.923,.011,i*.7) for i,row in enumerate(shaft)]
    o.loops(rings,[skin,shell,skin,shell,shell,skin,shell,skin,shell,shell,
                   shell,shell,skin,edge,edge,skin],caps=False)
    # Outside pull loop, heel seam, pair of shallow moulded channels.
    for j in (3,7,11):
        row=[V(p)+V((.001*cos(i*pi/9),.001*sin(i*pi/9),0)) for i,p in enumerate(rings[j])]
        plated_tube(o,row+[row[0]],.0016,skin,5)
    for side in sides():
        p=0 if side>0 else 9
        plated_tube(o,[V(r[p])+V((side*.0008,0,0)) for r in rings[3:]],.002,skin,5)
    o.box((s*.083,-.019,-.17),(.005,.025,.042),skin,.002,(0,-s*8,0))
    o.box((s*.08,-.019,-.151),(.009,.022,.007),edge,.002)
    o.box((s*.083,-.02,-.183),(.007,.029,.013),skin,.002)
    for top,mat in [(-.249,'tar'),(-.242,skin),(-.208,skin)]:
        o.box((0,.061,top),(.056,.004,.004),mat,.001)
    for i,r in enumerate(rings[12:]):
        if i==4:
            o.loops([r,oval(0,-.022,-.171,.073,.075,18,.923)],'rubber',False)

def rubberfoot(o,s,n,base):
    skin,shell,edge=WELLIES[n]
    o.loops(base,['lugsole','sole',skin,edge,'rubber',skin,skin,skin,shell])
    rows=[(0,.058,-.053,.056,.142),(0,.049,-.04,.056,.136),
          (0,.03,-.026,.054,.11),(0,.017,-.011,.054,.093),
          (0,.001,.009,.054,.076),(0,-.005,.025,.055,.066),
          (0,-.006,.045,.056,.064),(0,-.009,.069,.051,.058)]
    rings=fabric(o,rows,[skin,shell,shell,shell,shell,shell,skin],22,.793,.013)
    for row in (rings[2],rings[4]):
        plated_tube(o,row[1:11],.0026,skin,5)
    # High toe shield and asymmetric anti-slip ribs.
    for j in range(3):
        y=.143+j*.014
        plated_tube(o,[(d*.047,y-.013,-.047-.008*abs(d)+.005*cos(d*pi/2)+.002*j)
                       for d in (-1,-.76,-.47,0,.47,.76,1)],.0033,'rubber',5)
    for side in sides():
        plated_tube(o,[(side*.055,.006,-.052),(side*.052,-.033,-.027),
                       (side*.049,-.046,-.011),(side*.041,-.052,.027)],.003,skin,5)
    o.box((0,-.085,-.069),(.067,.017,.018),'lugsole',.006)

def workboot(o,s,n=0):
    def last(t,scale=1):
        y=.063+.152*math.copysign(abs(sin(t))**.84,sin(t))
        width=.0615-.009*falloff(y-.033,.053)+.003*falloff(y-.128,.087)
        x=width*math.copysign(abs(cos(t))**.82,cos(t))-.0095*s*falloff(y-.203,.052)
        lift=.017*ramp(.148,.219,y)+.006*ramp(-.059,-.091,y)
        arch=.014*falloff(y-.036,.033)
        return x*scale,.063+(y-.063)*scale,lift,arch
    profile=[(-.11,.978),(-.106,1.012),(-.089,1.042),(-.084,1.039),(-.079,1.005),
             (-.075,1.003),(-.061,.981),(-.052,.95),(-.044,.847),(-.039,.773)]
    base=[]
    for j,(z,sz) in enumerate(profile):
        ring=[]
        for k in range(22):
            x,y,lift,arch=last(2*pi*k/22,sz)
            ring.append((x,y,z+lift*.82+arch*max(0,1-j*.19)))
        base.append(ring)
    if n in WELLIES:rubberfoot(o,s,n,base)
    else:o.loops(base,['lugsole','sole','welt','edgewelt','rubber','boot','boot','burnish','burnish'])
    # Independent heel and tread blocks. The centre groove clears packed clay.
    for edge in sides():
        for j,(y,extra) in enumerate([(-.054,0),(-.025,0),(-.001,.004),(.067,.002),
                                      (.094,0),(.123,0),(.151,.001),(.178,.006)]):
            width=.044 if j<4 or j==7 else .052
            o.box((edge*(width*.46+.007),y,-.111+extra),(width,.02,.012),'sole',.001,(0,0,edge*14))
    if n in WELLIES:return
    # Bellows tongue, eyestays, heel counter and double-stitched toe guard.
    fabric(o,[(0,.032,-.055,.057,.121),(0,.025,-.037,.055,.105),
              (0,.009,-.019,.055,.085),(0,-.004,.005,.054,.066),
              (0,-.012,.031,.054,.06),(0,-.01,.065,.05,.056),(0,-.009,.087,.045,.052)],
               ['boot','burnish','boot','boot','counter','sock'],16,.79,.009)
    for i in range(21):
        j=(i+1)%22
        if not .135<base[1][i][1]:continue
        for k in range(4,8):
            o.poly([V(base[a][b])+V((0,.0014,.0007)) for a,b in ((k,i),(k,j),(k+1,j),(k+1,i))],'rubber')
    for d in sides():
        plated_tube(o,[(d*.038,-.069,.043),(d*.049,-.052,.009),(d*.048,-.033,-.023),(d*.053,.002,-.055)],.0021,'counter',5)
        plated_tube(o,[(d*.038,.037,.048),(d*.037,.052,.016),(d*.034,.083,-.006),
                      (d*.036,.116,-.026),(d*.047,.139,-.043)],.004,'welt',5)
        plated_tube(o,[(d*.053,.137,-.068),(d*.053,.134,-.05),(d*.042,.139,-.038),
                       (d*.029,.145,-.035),(0,.148,-.033)],.0022,'edgewelt',5)
    for i,(y,z) in enumerate([(.128,-.025),(.108,-.014),(.089,-.005),(.073,.007),(.06,.022),(.055,.036)]):
        for d in sides():
            o.cyl((d*.031,y,z),.0052,.0065,'grommet',(0,.86,.52),7)
            o.rod((d*.032,y+.002,z+.001),(-d*.03,y-.01,z+.008),.0026,'twine',5)
    # Around the toe the light-coloured strip belongs to the welt.
    plated_tube(o,base[3]+[base[3][0]],.0013,'twine',4)

def workleg(o,s,n,c,rows,lower):
    # The same crease propagates across several cross sections of canvas.
    # Bias the folds down at the outer seam and bunch them above the boot.
    seed=n*2.337+s*3.08
    fit=.995+(GARMENTS[n][1]-1)*.48
    rings=[];shades=[]
    count=20
    tall=lower and n in WELLIES
    if tall:rows=[(0,-.021,-.219,.069,.071),(0,-.022,-.18,.071,.073),
                  (0,-.022,-.164,.076,.08),(0,-.021,-.158,.084,.087),
                  (0,-.02,-.151,.087,.09)]+rows[15:]
    for k,(x,y,z,r,w) in enumerate(rows):
        ring=[];tone=[]
        for j in range(count):
            a=2*pi*j/count
            bend=falloff(z+(.085 if lower else .329),.062)
            cuff=falloff(z+(.147 if tall else .311),.04 if tall else .056) if lower else .08
            wrinkled=.21+.66*bend+.73*cuff
            line=sin(a*6+z*24+seed)+.63*sin(a*3+z*11-seed)
            ripple=sin(4*a+z*118+seed)+.58*cos(z*176-2*a)
            radial=.0021*line+.0039*ripple*wrinkled
            v=z+wrinkled*(.0065*sin(a+seed)+.0075*sin(3*a+.3*seed+z*21))
            if lower:v+=.012*ramp(-.281,-.364,z)*sin(a)
            size=fit if not lower else min(1,fit+.022)
            ring.append((s*(x+cos(a)*(r*size+radial)),y+sin(a)*(w*size+radial),v))
            tone.append(.945+.041*line+.076*wrinkled*ripple+.016*cos(j*1.13+4*k))
        rings.append(ring);shades.append(tone)
    for k in range(len(rows)-1):
        material=c
        if lower and not tall:
            if k==0:material='bindtape'
            if n in (0,4,6,7,8,12) and k in (10,11,12):
                material='tape' if k==11 else 'ducktrim'
            if n in (4,7) and k==9:material='nickeltape'
        if not lower and n in (1,5,9) and k in (5,6,7,8):
            material='nickeltape' if k in (6,7) else ('rain' if n==5 else 'safety')
        for j in range(count):
            surface=material
            if n in DOUBLE_FRONT:
                inset=2 if (not lower and k<10 or lower and k>18) else 3
                if (lower and k>=15 or not lower and k<=10) and inset<=j<10-inset:
                    surface=DOUBLE_FRONT[n]
            if n in (3,11) and j in (0,19) and lower and k in (6,7,8,9):surface='cordura'
            idx=[(k,j),(k,(j+1)%count),(k+1,(j+1)%count),(k+1,j)]
            tones=[cloth(surface,shades[v][t]) for v,t in idx]
            panel(o,[rings[v][t] for v,t in idx],tones,s<0)
    for j,d in ((0,-1),(-1,1)):
        o.poly(rings[j],c,(0,0,rows[j][2]-.11*d))
    # Felled outseam and knee yoke.
    plated_tube(o,[V(r[0])+V((s*.0016,0,0)) for r in rings],.002,'ducktrim',5)
    border=[] if tall else [2,10] if lower else [8]
    for k in border:plated_tube(o,rings[k]+[rings[k][0]],.0015,'seam',4)
    if n in DOUBLE_FRONT:
        path=([row[2] for row in reversed(rings[19:])]+rings[19][3:4]+
              [row[3] for row in reversed(rings[16:19])]+rings[15][3:7]+
              [row[7] for row in rings[15:20]]+[row[8] for row in rings[19:]] if lower else
              [row[2] for row in rings[:11]]+rings[10][3:4]+rings[11][3:8]+
              [rings[10][7]]+[row[8] for row in reversed(rings[:11])])
        plated_tube(o,[V(p)+V((0,.0015,0)) for p in path],.0014,'ducktrim',4)

def kneepad(o):
    # A stitched wrap and an inset, moulded cap. Climb from the bottom,
    # with narrower rows at the two ends to round off the reinforcement.
    for inner in (False,True):
        widths=[.55,.83,.98,1,1,.96,.81,.6]
        if inner: widths=[.38,.77,.93,1,1,.94,.73,.36]
        rows=[]
        for j,z in enumerate([-.093,-.083,-.065,-.034,.004,.038,.061,.073]):
            ring=[];v=z*(.76 if inner else 1)
            for k in range(13):
                angle=(k-6)*(.149 if inner else .234)*widths[j]
                core=.008*(1-(v/.098)**2)
                x=-sin(angle)*(.085+core)
                y=cos(angle)*(.098+core)+.015*(v+.03)
                if inner:y+=.004+.006*(1-(abs(k-6)/6)**2)*sin(pi*j/7)
                ring.append((x,y,v))
            rows.append(ring)
        o.loops(rows,'patella' if inner else 'cordura',caps=False,close=False)
        edge=rows[0]+[row[-1] for row in rows[1:]]+rows[-1][-2::-1]+[row[0] for row in rows[-2::-1]]
        plated_tube(o,edge,.0024 if inner else .0022,'scuff' if inner else 'ducktrim',5)
        if inner:
            for j in (2,5):
                plated_tube(o,[V(p)+V((0,.001,0)) for p in rows[j][2:-2]],.0023,'scuff',5)

def cargo(o,s,c):
    # A gusseted tool pocket laid around the thigh, with a snapped flap.
    for flap in (False,True):
        rings=[]
        for z,span,relief in ([(-.157,.86,.024),(-.149,1,.027),(-.115,1,.022),(-.106,.93,.016)] if flap else
            [(-.268,.79,.011),(-.258,1,.019),(-.185,1,.023),(-.164,1,.016),(-.151,1,.02),(-.118,1,.014)]):
            ys=[-.074,-.068,-.038,-.007,.014,.036,.063,.069]
            outline=[]
            for j,y in enumerate(ys):
                t=y*span-.006
                radius=.096+.005*(z+.266)/.16-.46*t*t/.098
                x=radius+relief*(.74 if j in (0,7) else 1)
                outline.append((s*x,t,z-.014*falloff(t,.031) if flap and z<-.14 else z+.002*sin(j)))
            rings.append(outline if s>0 else outline[::-1])
        o.loops(rings,c,caps=False,close=False)
        for edge in [0,-1]:
            for lower,upper in zip(rings,rings[1:]):
                p,q=lower[edge],upper[edge]
                o.poly([p,(s*.048,p[1],p[2]),(s*.048,q[1],q[2]),q],c,(0,0,-.18))
        plated_tube(o,rings[0],.0019,'ducktrim',5)
        if not flap:
            plated_tube(o,[V(row[3])+V((s*.002,0,0)) for row in rings],.002,'ducktrim',4)
    o.cyl((s*.125,-.005,-.153),.0065,.006,'snaps',X,9)
    o.box((s*.122,-.049,-.139),(.005,.019,.024),'cordura',.001)

def trouser(hip,s,name,c,n):
    leg=hip.child('Thigh'+name,(s*.096,0,-.019))
    workleg(leg,s,n,c,[
        (.006,.016,-.434,.066,.069),(.006,.017,-.413,.079,.087),(.006,.018,-.389,.081,.09),
        (.005,.017,-.367,.079,.089),(.006,.016,-.356,.078,.087),(.006,.018,-.348,.082,.091),
        (.008,.017,-.329,.083,.089),(.008,.016,-.321,.08,.086),(.006,.015,-.31,.084,.089),
        (.006,.016,-.298,.085,.091),(.007,.01,-.284,.082,.088),(.01,.008,-.252,.087,.093),
        (.009,.008,-.208,.089,.1),(.005,.002,-.165,.094,.107),(.003,.001,-.088,.101,.11),
        (.001,-.005,-.023,.101,.113),(0,-.012,.051,.088,.106)],False)
    if n in (0,2,4,6,8,11) or s==(1 if n in (1,5,9) else -1):cargo(leg,s,c)
    shin=leg.child('Shin'+name,(s*.007,.018,-.397))
    workleg(shin,s,n,c,[
        (0,-.003,-.363,.07,.082),(0,-.003,-.358,.075,.086),(0,-.003,-.346,.076,.087),
        (0,-.003,-.337,.081,.086),(0,-.005,-.324,.082,.085),(0,-.006,-.315,.073,.081),
        (0,-.006,-.307,.077,.082),(0,-.009,-.3,.08,.082),(0,-.01,-.281,.077,.081),
        (0,-.012,-.271,.071,.078),(0,-.014,-.249,.071,.078),(0,-.015,-.243,.072,.079),
        (0,-.018,-.221,.073,.079),(0,-.018,-.215,.072,.078),(0,-.021,-.184,.074,.078),
        (0,-.023,-.146,.076,.082),(0,-.024,-.126,.073,.081),(0,-.023,-.116,.079,.082),
        (0,-.018,-.099,.079,.086),(0,-.011,-.084,.081,.088),(0,-.011,-.077,.076,.084),
        (0,-.009,-.066,.08,.089),(0,-.001,-.042,.079,.086),(0,.001,-.024,.078,.086),
        (0,.001,.01,.079,.088),(0,.002,.054,.072,.071)],True)
    if n in MOULDED:kneepad(shin)
    if n in WELLIES:gaiter(shin,s,n)
    workboot(shin.child('Foot'+name,(0,0,-.404)),s,n)

PALETTE.update(brasscold="a88c60",boot='604333',welt='483425',twine='aa885e',hide='9b6b41',buckskin='b88751',work='34403f',
               seam='75644b',tape='cacbbb',rubber='252826',knee='36382f',nickel='999991',lens='263738',
               bronze='54452e',stubble='543c2b',lamp='deded3',canvas='745532',storm='445856',iron='333c43',
               overalls='45515b',stormblue='354955',arctic='4b5043',oil='3e3730',flame='d05921',lemon='c2ac33',
               fluoro='a4aa39',oxblood='834532',brick='853e30',hunter='334840',fog='c7c6b2',marine='354c50',
               cap='b88323',washed='53606b',buff='ba9061',face='b77d5b',ink='24272c',grit='53463a')

PALETTE.update(riverpan='1a3d32',panbody='20483c',panwear='435d48',paystreak='41352a')
def steelpan(o):
    # Rolled lip, base ring, pressed ribs and two grades of riffle.
    o.lathe((0,0,0),[(-.061,.111),(-.06,.117),(-.056,.124),(.023,.205),
        (.028,.214),(.03,.216),(.035,.215),(.037,.212),(.037,.204),(.032,.202),
        (.027,.198),(-.049,.12),(-.052,.117)],
        ['rubber','panbody','riverpan','panbody','riverpan','riverpan','panwear',
         'panbody','riverpan','panbody','panbody','riverpan'],Z,64,False)
    o.cyl((0,0,-.055),.118,.007,'riverpan',Z,54)
    o.cyl((0,0,-.05),.117,.004,'paystreak',Z,44)
    for s in sides():
        for j in range(5 if s>0 else 11):
            e=.0098 if s>0 else .0049
            r=.138+e*j
            span=.968 if s>0 else .712
            verts=[]
            for n in range(24):
                t=span*(n/11.5-1)+(.101 if s>0 else -.024)
                rib=.0061 if s>0 else .0026
                verts.append([((r+w)*sin(t),s*(r+w)*cos(t),-.049+(r-.12)*.974+u) for w,u in
                              [(0,-.0007),(-rib*.82,rib*.655),(.003,rib),(.003,.0001)]])
            if s>0:verts.reverse()
            o.loops(verts,['riverpan','panwear','panbody','riverpan'])
    # Molded strap lug along the smooth wall.
    o.lathe((.111,-.182,.034),[(-.003,.009),(-.003,.016),(.003,.016),(.003,.009),(-.003,.009)],'panbody',Z,14,False)
    # The operator's gravel and gold both move. Only the display pan at
    # the depot has a fixed bed of concentrate.
    if o.parent:return
    state=random.getstate()
    for j in range(164):
        t=R(-pi,pi); rr=.115*math.sqrt(R(0,1)); r=R(.002,.012)
        o.blob((rr*cos(t),rr*sin(t),-.0474),(r,r*.786,r*.48),random.choice(['sand','bark','slate','rock','gravel','darkrock']),4,.245)
    for j in range(61):
        rr=.049*math.sqrt(R(0,1));t=R(0,2*pi)
        r=R(.0013,.0067) if j>4 else R(.007,.0118)
        o.blob((rr*cos(t),-.073+rr*sin(t)*.479,-.0447),(r,r*R(.56,.91),r*R(.157,.491)),random.choice(['gold','hot','electrum']),5,.366,(0,0,R(0,360)))
    random.setstate(state)

def washtub():
    o=Part("PanTub")
    # Low oval galvanized tank for cuts too far from the creek for hand work.
    mid=.681
    profile=[(.008,.289,.261),(.013,.311,.286),(.047,.316,.298),(.153,.33,.309),
             (.201,.339,.316),(.229,.341,.318),(.232,.347,.321),(.241,.348,.323),
             (.245,.344,.322),(.245,.334,.313),(.238,.333,.309),(.036,.31,.279)]
    o.loops([oval(0,mid,z,rx,ry,40,.788) for z,rx,ry in profile],
        ['worn','galv','oldzinc','galv','oldzinc','zinc','galv','palezinc','palezinc','zinc','galv'],False)
    for z in (.063,.152):
        o.loops([oval(0,mid,z+dz,.316+.09*z+k,.294+.104*z+k,40,.793)
           for dz,k in ((0,0),(.006,.007),(.014,.007),(.019,0))],'palezinc',False)
    o.poly(oval(0,mid,.031,.309,.279,40,.796),'till')
    for s in sides():
        o.box((s*.332,mid,.164),(.017,.058,.061),'plate',.006)
        plated_tube(o,[(s*.353,mid-.081,.192),(s*.357,mid-.086,.117),(s*.367,mid-.061,.087),
                       (s*.368,mid+.068,.089),(s*.357,mid+.087,.131),(s*.348,mid+.081,.195)],.006,'steel')
    pail(o,(.555,.718,0),'firblue')
    wet=o.child('TubWater',(0,0,0))
    wet.poly(oval(0,mid,.201,.331,.306,40,.796),'runoff')

def devices(chest):
    pan=chest.child('Pan', (0,.485,.294))
    steelpan(pan)
    # This marker drives head, slosh and agitation in the local grain solver.
    pan.child('Slurry',(0,0,0))
    sh=chest.child('Spade',(0,.318,.199))
    spade(sh.child('Ash',(0,0,0)))
    spade(sh.child('Electric',(0,0,0)),True)

PEOPLE=[
    # Shell, hat, skin, mid layer, hair, trousers.
    ('flame','cap','face','stormblue','493324','overalls'),
    ('lemon','brick','c88b65','hunter','31251f','work'),
    ('flame','cap','70432d','arctic','272423','overalls'),
    ('flame','fog','e3af87','marine','633f2c','canvas'),
    ('fluoro','brick','c0916b','oil','59524a','oil'),
    ('lemon','fog','986143','iron','211e1d','work'),
    ('flame','cap','a46643','stormblue','302825','overalls'),
    ('fluoro','hunter','ca875a','oxblood','7b472d','work'),
    ('flame','fog','d39a75','washed','2c231e','iron'),
    ('lemon','marine','613c2e','brick','29221e','work'),
    ('flame','fog','be8462','hunter','767372','oil'),
    ('fluoro','cap','e0af87','ink','935631','iron'),
    ('flame','brick','9e6448','storm','271e19','canvas')
]
PALETTE.update(silt='42392d')
def miner(name,n):
    shell,hat,skin,shirt,hair,c=PEOPLE[n]
    base=Part(name)
    hips=base.child('Hips',(0,0,.937))
    fabric(hips,[(0,0,-.106,.162,.091),(0,-.021,-.048,.191,.116),(0,-.02,.023,.196,.132),
            (0,-.003,.102,.183,.122),(0,0,.121,.161,.113)],c,16,.845,.034)
    fabric(hips,[(0,-.006,.064,.191,.135),(0,-.005,.111,.19,.132)],'boot',16,.857,.011)
    hips.box((0,.135,.086),(.077,.018,.041),'steel',.005)
    chest=hips.child('Chest',(0,0,.089))
    torso(chest,n)
    for s,letter in [(-1,'L'),(1,'R')]:
        trouser(hips,s,letter,c,n)
        sleeve(chest,s,letter,n)
        hips.box((s*.188,-.038,.046),(.048,.098,.122),'boot',.01)
        hips.box((s*.209,-.036,.064),(.018,.108,.044),'welt',.007)
    fabric(chest,[(0,-.013,.477,.057,.059),(0,-.012,.521,.055,.054),(0,-.019,.547,.048,.043),(0,-.022,.568,.044,.039)],skin,17,.94,.01)
    head=chest.child('Head',(0,.017,.542))
    face(head,n,skin,hair,hat)
    if n==0: devices(chest)
    else:field_tools(chest,n)
for n in range(13): miner('Miner' if not n else 'Crew%02d'%(n-1),n)
steelpan(Part('Pan'))

washtub()
