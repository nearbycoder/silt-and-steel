"""Patterned workwear for the Gannet field crews.

The shell and its binding use one surface, with biased folds around each
shoulder and at the elbow. Pivots are left at the Baku grip solve landmarks.
"""
PALETTE.update(frcloth='31393c',backing='404449',elastic='2b2d28',flannel='834333',webbing='35362f',
               stitch='928976',snaps='87816f',cover='43453d',fleece='535a5a',pinstripe='a68d62',
               rustshirt='69362a',vest='bd5728',rain='aba542',safety='c7752e',duskshirt='364141',
               sprucegray='444b43',twilights='383d43',burgundy='64382d',khaki='786241',
               mariner='303b4c',palm='574a39',loden='505037',raincoat='697055',ember='9b4529')
# Chest ease, sleeve ease, base and vest cut, collar, radio mounting.
GARMENTS=[
    (1.02,1.01,'stormblue','flame','open','hood',True),
    (.914,.86,'duskshirt','lemon','work','fold',False),
    (1.098,1.11,'loden','flame','brace','neck',True),
    (.939,.88,'rustshirt','flame','open','fold',False),
    (1.081,1.055,'twilights','lemon','band','hood',True),
    (.914,.912,'mariner','rain','work','neck',True),
    (1.0,.956,'duskshirt','vest','open','neck',False),
    (.933,.925,'burgundy','safety','brace','hood',False),
    (.954,.968,'raincoat','flame','work','fold',True),
    (1.072,1.04,'char','rain','band','neck',True),
    (1.046,1.09,'sprucegray','safety','open','hood',False),
    (.928,.922,'khaki','flame','brace','fold',False),
    (.951,.912,'frcloth','vest','band','fold',True)
]

def panel(o,corners,colours,flip):
    """Use the pattern's winding, even where a folded panel faces inwards."""
    pts=list(map(V,corners))
    shades=list(colours)
    if flip:
        pts.reverse();shades.reverse()
    start=len(o.verts)
    o.poly(pts,'duckcloth')
    for j,c in enumerate(shades):pigment(o,start+j,c)

def cloth(base,light):
    return satin(base)*min(1.25,max(.38,light))

def sleeve(chest,s,name,n):
    ease,pad,shirt,coat,style,collar,transmit=GARMENTS[n]
    arm=chest.child('Arm'+name,(s*.203,0,.447))
    elbow=arm.child("Fore"+name,(s*.012,0,-.314))
    # Slim the outline at the cap. Approaching the armpit the sleeve becomes
    # an angled cut through the torso, not a round ball on top of the joint.
    cap=[(.013,-.002,-.346,.042,.049),(.012,.001,-.321,.055,.059),(.01,.003,-.302,.055,.064),
         (.006,.007,-.291,.051,.065),(.005,.006,-.285,.057,.069),(.002,.004,-.271,.059,.068),
         (-.001,0,-.26,.054,.062),(.004,.005,-.249,.062,.071),(.005,.004,-.238,.061,.066),
         (.002,.002,-.214,.055,.063),(.001,.001,-.178,.058,.067),(-.001,.002,-.166,.061,.069),
         (0,.002,-.159,.061,.066),(0,.001,-.147,.061,.069),(-.002,.001,-.124,.061,.071),
         (-.005,.002,-.111,.063,.073),(-.007,.003,-.102,.062,.074),
         (-.006,.003,-.067,.064,.077),(-.009,.001,-.035,.067,.079),
         (-.015,-.002,-.006,.069,.075),(-.022,-.002,.011,.07,.071),
         (-.029,-.004,.019,.065,.064),(-.037,-.006,.024,.057,.055),
         (-.045,-.007,.028,.046,.043),(-.058,-.009,.029,.031,.033)]
    fore=[(.002,.001,-.266,.037,.04),(.003,.001,-.248,.04,.042),(.003,.001,-.224,.045,.049),
          (.003,0,-.217,.046,.052),(.003,.003,-.209,.052,.056),(.003,.005,-.199,.055,.059),
          (.003,.005,-.193,.046,.054),(.002,.003,-.185,.055,.058),(.003,.007,-.17,.053,.059),
          (.001,.004,-.155,.051,.059),(.001,.003,-.123,.057,.064),(.001,.003,-.107,.055,.061),
          (0,.005,-.087,.057,.065),(0,.003,-.072,.06,.068),(0,.002,-.068,.059,.069),
          (.002,.003,-.057,.061,.069),(.003,.003,-.046,.058,.067),(0,.002,-.036,.062,.063),
          (0,.003,-.014,.058,.063),(0,0,.014,.055,.058),(0,0,.038,.043,.045)]
    main=coat if n in (5,8) else shirt
    def fit(o,curve,upper):
        rings=[];light=[]
        for k,(x,y,z,r,b) in enumerate(curve):
            outline=[];shade=[]
            for j in range(18):
                a=2*pi*j/18
                seed=n*1.799+s*1.429
                hinge=falloff(z+(.28 if upper else .069),.061)+(.24 if upper else .59*falloff(z+.207,.061))
                p=5*a+z*62+seed
                d=.0024*sin(9*a+seed)+.0018*sin(3*a-.91*p)
                d+=.0059*hinge*(.4*sin(p)+.49*sin(a*2+p*.64)+.34*sin(3*a-z*141))
                xx=x-(1-pad)*.069+.003*cos(z*14.9+seed) if upper else x
                if upper:xx-=.009*falloff(z+.088,.144)
                zz=z+.0041*sin(a*3+z*27)*hinge+.005*hinge*sin(a+seed)
                if upper:zz-=(.014*cos(a)+.0035*sin(a))*ramp(-.075,.023,z)
                outline.append((s*(xx+cos(a)*(r*pad+d)),y+sin(a)*(b*pad+d),zz))
                shade.append(.94+.076*sin(5*a+z*63+seed)+.051*cos(3*a-z*141)*hinge+.028*sin(j+17*k))
            rings.append(outline);light.append(shade)
        for k in range(len(rings)-1):
            colour=main
            if upper:
                if 11<=k<=14:
                    if style in ('brace','band') or n in (0,5,8,10):colour=coat if k in (11,14) else 'tape'
                    elif k==13:colour='seam'
            else:
                if k<2:colour='elastic'
                if k==2:colour='seam'
                if k in (11,12) and style=='band':colour='tape'
            for j in range(18):
                idx=[(k,j),(k,(j+1)%18),(k+1,(j+1)%18),(k+1,j)]
                tones=[cloth(colour,light[a][t]) for a,t in idx]
                panel(o,[rings[a][t] for a,t in idx],tones,s<0)
        for j,d in ((0,-1),(-1,1)):
            o.poly(rings[j],shirt,(0,0,curve[j][2]-.11*d))
        if upper:
            for k in [16,20]:
                plated_tube(o,rings[k]+[rings[k][0]],.00136,shirt,5)
            if s>0:
                path=[V(r[1])+V((s*.001,0,0)) for r in rings[4:22]]
                plated_tube(o,path,.0017,'stitch',5)
        else:
            plated_tube(o,rings[3]+[rings[3][0]],.0016,'seam',5)
    fit(arm,cap,True)
    fit(elbow,fore,False)
    # Sewn shoulder patch, thumb-side snaps and cuff.
    if s>0:
        x=.203+(.059*pad-(1-pad)*.069)-.024
        arm.box((x-.203,-.001,-.069),(.005,.06,.044),'webbing',.002,(0,-3,1))
        arm.box((x-.199,.002,-.062),(.004,.047,.004),coat,0,(0,-3,1))
        for k in range(3):
            arm.box((x-.198,-.009+k*.01,-.077),(.002,.004,.013),'tape',0,(-22,0,0))
    elbow.cyl((s*.042*pad,.001,-.226),.006,.004,'snaps',X,8)
    hand(elbow,s,n)
def torso(chest,n):
    ease,pad,shirt,coat,style,collar,transmit=GARMENTS[n]
    # Quarter chest, back balance, hem allowance, the yoke and neckline.
    body=[(.024,.172,.113,0),(.043,.176,.119,.001),(.061,.18,.121,.003),
          (.096,.182,.124,.004),(.117,.179,.123,0),(.132,.172,.116,-.002),
          (.155,.174,.121,0),(.171,.168,.113,-.003),(.193,.172,.119,-.002),
          (.227,.165,.114,.002),(.252,.166,.115,.003),(.281,.174,.123,.003),
          (.3,.177,.127,.004),(.317,.181,.128,.004),(.329,.182,.128,.003),
          (.344,.183,.13,.003),(.376,.185,.129,.001),(.41,.181,.125,-.002),
          (.44,.196,.115,-.004),(.463,.197,.109,-.006),(.482,.188,.098,-.006),
          (.497,.166,.09,-.007),(.511,.134,.082,-.009),(.519,.093,.076,-.011),
          (.523,.077,.066,-.012),(.526,.061,.058,-.014)]
    m=28
    seed=n*3.819
    def cut(t,section,extra=0):
        z,w,b,cy=section
        side=sin(t);f=cos(t)
        u=abs(side)**.902
        # Folds fan from under each arm and collapse at the waist. A small
        # vertical displacement of the hem leaves the upper layer untucked.
        waist=falloff(z-.143,.103)
        gather=falloff(u-.76,.29)
        upper=ramp(.41,.49,z)
        billow=sin(12*t+3.51*side+z*5.72+seed)*sin(z*13.7-.25)
        ripple=cos(23*t-10*z+seed)*sin(z*8.3+.43)
        roll=sin(z*107+5.23*t+u*4.65-.7)
        tension=sin(56*(z-.13*u)+1.33+side)*gather
        d=.0039*billow+.0028*ripple+.0053*waist*roll+.0049*tension
        d*=1-.752*upper
        x=math.copysign((w*ease+extra+d)*u,side)
        y=cy+math.copysign((b*(1+(ease-1)*.58)+d+extra)*abs(f)**.87,f)
        if f>0:y+=.009*falloff(z-.377,.092)*falloff(u-.42,.28)*IDENTITY[n][0]
        z+=waist*(.0052*sin(5*t+.51*seed)+.0042*roll)+tension*.0034
        z-=upper*(.004+.0122*u+.0055*f)
        return V((x,y,z)),.9+(.076*billow+.048*ripple+.091*waist*roll+.075*tension)
    def fabric_at(t,z,extra=0):
        for a,b in zip(body,body[1:]):
            if z<=b[0]:
                f=(z-a[0])/(b[0]-a[0])
                return cut(t,[x+(v-x)*f for x,v in zip(a,b)],extra)[0]
        return cut(t,body[-1],extra)[0]
    def interior(j):
        z=body[j][0];front=.026+.035*ramp(.344,.485,z)
        if style=='open':front+=.085+.139*ramp(.113,.488,z)
        if style=='work':front+=.064*ramp(.316,.481,z)
        return front
    for s in sides():
        cloth_rows=[]
        for j,section in enumerate(body):
            row=[]
            for k in range(m+1):
                q=pi*k/m
                if k in (1,2,3,4):
                    q=interior(j)+(pi*5/m-interior(j))*(k-1)/4
                row.append(cut(s*q,section))
            cloth_rows.append(row)
        for j in range(len(body)-1):
            for k in range(m):
                colour=shirt
                # Side seams and armholes. Both the tape and the jacket are
                # sewn through contiguous edges so there is no z fighting.
                if j<23 and not (collar=='fold' and k<5 and j>=17):
                    trim=(4<=k<=8 or 19<=k<=23)
                    band=(j in (2,3,11,12,13))
                    if style in ('work','open') and k>0:
                        colour=coat if not (10<=k<=17 and j>16) else shirt
                        if (5<=k<=6 or 21<=k<=22) and j>2:colour='tape'
                        if band and j!=11:colour='tape'
                        if style=='work' and j in (1,4):colour='webbing'
                    if style in ('band','brace'):
                        if band:colour=coat
                        if trim and j>3:colour=coat
                        if ((5<=k<=6 or 21<=k<=22) and j>3) or j in (3,12,13):colour='tape'
                        if style=='band' and j>=16 and k>7 and k<21:colour=shirt
                indices=[(j,k),(j,k+1),(j+1,k+1),(j+1,k)]
                loc=[cloth_rows[r][l] for r,l in indices]
                paint=[cloth(colour,weight*(1 if not k or k>1 else .89)) for _,weight in loc]
                panel(chest,[v for v,_ in loc],paint,s>0)
        seam=[r[1][0]+V((0,.002,0)) for r in cloth_rows[1:24]]
        plated_tube(chest,seam,.0041,'webbing',6)
        edge=[r[1][0]+V((s*.004,.0051,0)) for r in cloth_rows[1:23]]
        plated_tube(chest,edge,.00129,'stitch',4)
        if style=='open':
            for k in (4,10,16):
                p=cloth_rows[k][1][0]
                chest.cyl(p+V((s*.007,.004,0)),.0041,.005,'snaps',Y,8)
        if style in ('work','open'):
            # Lower poacher pockets sit above the tool belt.
            for start,end,mat in ((.148,.232,coat),(.216,.241,shirt)):
                wedge=[]
                for z in [start,(start+end)*.5,end]:
                    row=[fabric_at(s*(.294+.167*j),z,.015 if end<.24 else .021) for j in range(5)]
                    wedge.append(row)
                for a,b in zip(wedge,wedge[1:]):
                    for k in range(4):chest.poly([a[k],a[k+1],b[k+1],b[k]],mat,(0,0,start))
                plated_tube(chest,wedge[0],.0017,'seam',4)
            chest.cyl(fabric_at(s*.636,.224,.022),.005,.008,'snaps',Y,8)
    # Bind the neckline. The folded lapel follows a different outline from the
    # heavy hood, and the zipped fleece uses a close ribbed standing collar.
    high=collar=='neck'
    c='elastic' if high else shirt
    fabric(chest,[(0,-.008,.431,.085,.077),(0,-.008,.463,.087,.081),
          (0,-.012,.486,.08,.074),(0,-.012,.514,.069,.065),
          (0,-.012,.522 if collar=='fold' else .544,.067,.062 if high else .059)],c,24,.94,.024)
    if high:
        fabric(chest,[(0,-.013,.495,.082,.075),(0,-.016,.506,.081,.072),
            (0,-.016,.518,.074,.072),(0,-.018,.525,.074,.068),(0,-.019,.55,.068,.065)],['webbing',c,shirt,shirt],24,.91,.012)
        plated_tube(chest,[(0,.07,.496),(0,.061,.514),(0,.049,.549)],.0031,'webbing',6)
        chest.box((0,.064,.516),(.009,.006,.023),'snaps',.001,(14,0,0))
    elif collar=='hood':
        hoodColour='frcloth' if n in (0,4) else shirt
        # An unzipped hood lying flat against the back and gathering under
        # each collar point. Front and centre-back use different patterns.
        for s in sides():
            rows=[]
            for j in range(29):
                f=j/28
                t=s*f*pi
                back=ramp(.471,.94,f)
                side=sin(f*pi)
                row=[]
                for i in range(11):
                    q=i/10
                    billow=sin(pi*q)
                    turn=.0043*sin(3*q*pi+2*t)+.0031*sin(9*q+11*t)
                    spread=.064+q*.062+.022*billow
                    x=sin(t)*(spread+.069*back+turn)
                    x+=s*(.019+.011*q)*max(0,cos(t))
                    y=-.024+cos(t)*(.094+.052*q+.011*billow+turn+.018*back)
                    z=.542-.069*max(0,cos(t))-.009*side
                    z+=.021*billow+.004*sin(4*t+q*8)+.007*cos(18*q+2*t)*side
                    z-=q*q*(.054+.083*back+.039*max(cos(t),0))
                    z-=.023*back*sin(6*t)*billow
                    if f<.25:
                        # Follow the open zipper down the breast.
                        y=max(y,(.067+.086*q)*(1-1.35*f))
                    row.append(V((x,y,z)))
                rows.append(row)
            for k in range(28):
                for j in range(10):
                    corners=[rows[k][j],rows[k+1][j],rows[k+1][j+1],rows[k][j+1]]
                    t=.9+.059*sin(j*1.87+k*.21)-.13*falloff(j-5,1)
                    col=cloth(hoodColour,t)
                    panel(chest,corners,[col]*4,s<0)
                    lining=V((0,0,.0021))
                    panel(chest,[p-lining for p in corners],[col*.77]*4,s>0)
                    if j in (0,9):
                        a,b=corners[:2] if not j else corners[2:]
                        panel(chest,[a,b,b-lining,a-lining],[col*.74]*4,s<0)
            for lane,c,r in [(0,'elastic',.0039),(1,shirt,.0023),(9,'elastic',.0024)]:
                plated_tube(chest,[row[lane] for row in rows],r,c,6)
            plated_tube(chest,rows[0],.0034,'webbing',6)
            eyelet=rows[1][7]+V((0,.005,.002))
            chest.cyl(eyelet,.0061,.007,'snaps',Y,10)
            path=[eyelet,eyelet+V((-.003,.014,-.016)),fabric_at(s*.251,.379,.022),fabric_at(s*.219,.345,.018)]
            plated_tube(chest,path,.00189,'linen',6)
            chest.cyl(path[-1],.00282,.013,'ink',Z,7)

    else:
        for s in sides():
            corners=[(s*.011,.114,.45),(s*.058,.132,.402),(s*.088,.121,.448),
                     (s*.109,.092,.483),(s*.088,.066,.511),(s*.071,.031,.52),
                     (s*.044,.036,.517),(s*.034,.079,.489)]
            center=V((s*.059,.12,.461))
            for j in range(len(corners)):
                chest.poly([corners[j],corners[(j+1)%len(corners)],center],shirt,(0,-.011,.449))
            plated_tube(chest,corners[:6],.0027,'webbing',5)
            chest.cyl((s*.058,.131,.415),.0034,.004,'snaps',Y,8)
        for j in range(3):chest.cyl(fabric_at(0,.395-.043*j,.008),.004,.005,'snaps',Y,9)
    rig_hardware(chest,n,transmit,fabric_at,coat,shirt)

def rig_hardware(chest,n,transmit,surface,coat,shirt):
    # Shoulder microphone, clips, waterproof ID wallet and the looped lead.
    for s in sides():
        if transmit and s<0:
            base=surface(-.46,.405,.009)
            r=Euler((rad(12),rad(-9),rad(19))).to_matrix()
            def fit(x,y,z):return base+r@V((x,y,z))
            chest.box(fit(0,.009,0),(.061,.025,.09),'elastic',.007,r)
            chest.box(fit(0,.018,.004),(.054,.023,.076),'radioset',.006,r)
            chest.box(fit(0,.029,.009),(.043,.003,.029),'soot',.001,r)
            for j in range(6):
                chest.box(fit(0,.031,-.003+j*.005),(.036,.003,.00127),'brim',0,r)
            chest.box(fit(-.007,.0315,-.019),(.024,.002,.005),'seal',0,r)
            chest.box(fit(.014,.0315,-.019),(.008,.002,.005),'signal',0,r)
            for i in (-1,1):
                chest.box(fit(.016*i,.012,.043),(.014,.013,.007),'ink',.001,r)
            chest.box(fit(-.029,.007,.006),(.01,.014,.025),'rubber',.003,r)
            path=[fit(.012,.008,.031),fit(.011,-.008,.044)]
            path.extend(surface(-.411-.064*j,.441+.051*sin(j*pi/31),.0038) for j in range(32))
            plated_tube(chest,path,.00249,'elastic',6)
            cord=[]
            for i in range(65):
                t=i/64
                cord.append(fit(-.016+.005*cos(t*pi*21),.016+.005*sin(t*pi*21),-.037-t*.094))
            plated_tube(chest,cord,.00179,'carbon',5)
        else:
            tag=surface(s*.56,.396,.007)
            r=Euler((rad(7),rad(2*s),rad(-s*19))).to_matrix()
            def f(x,y,z):return tag+r@V((x,y,z))
            chest.box(f(0,0,0),(.088,.008,.031),'webbing',.002,r)
            chest.box(f(0,.004,.003),(.08,.003,.016),'linen',0,r)
            stencil(chest,f(0,.0064,.003),r@V((-1,0,0)),r@V(Z),('GB %02d'%n if s>0 else 'GANNET'),.0093,'char',.99)
            chest.box(f(0,.006,-.01),(.071,.002,.0029),coat,0,r)
            if s<0 and n in (1,3,7,11):
                for k in range(2):
                    chest.rod(f(-.014+k*.015,.006,-.071),f(-.011+k*.015,.007,.04),.0042,'seal' if k else 'sun',7)
                    chest.rod(f(-.011+k*.015,.007,.027),f(-.011+k*.015,.007,.044),.0053,'ink',7)
    at=surface(pi,.387,.01)
    chest.box(at,(.197,.009,.059),'frcloth',.003,(-5,0,0))
    stencil(chest,at+V((0,-.0052,.002)),X,(0,.089,1),'GANNET',.026,'tape',.894)
    for j in (-1,1):
        chest.box(at+V((0,-.006,.021*j)),(.175,.002,.0027),coat)
