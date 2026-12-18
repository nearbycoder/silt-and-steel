"""Mobile and skid-mounted wash equipment. Chutes and launders slope away
from the intake on the -Y axis. The Unity grizzly, stockpile and Baku belt
tracks all use the same installed dimensions as this library.
"""
PALETTE.update(firblue='305452', recoat='356263', dock='505b54', primer='854634',
              rusted='6a4734', railgold='c0922d', drive='476377',galv='8a918c',
              palezinc='a8a99e',cleat='484641',spray='96aba3',runoff='65776f',mesh='474d4a',
              oldcedar='8b643c',rubbermat='25312c',stonegrey='66625a',rent='c06429',
              drain='202622',vinyl='383b38',magnet='604844',flood='ccd3c7')

def flange(o,p,r,axis,c='firblue',count=6):
    o.cyl(p,r*1.43,r*.374,'plate',axis,14)
    for s in sides():
        t=V(p)+V(axis)*(s*r*.232)
        o.cyl(t,r*1.58,.277*r,c,axis,16,.007)
        ringbolts(o,t+V(axis)*(s*.146*r),1.316*r,count,axis,r*.117)

def skid(o,x,mid,z,w,l,h,c='dock'):
    o.box((x,mid,z),(w*.235,l,h),c)
    for s in sides(): o.box((x,mid,z+s*h*.45),(w,l,h*.12),c,.006)

def angleiron(o,x,y,h,w,c):
    o.box((x,y,h/2),(w,.019,h),c)
    o.box((x-w/2+.01,y+w/2-.01,h/2),(.019,w,h),c)

def wetbox(o,off,length,width,fall,wood=False,bench=False):
    pos=V(off); mat=Euler((rad(fall),0,0)).to_matrix()
    P=lambda x,y,z:pos+mat@V((x,y,z))
    e=width*.5;half=length*.5
    # Steel channels protect the end grain. External draw latches tension the
    # expanded metal and interchangeable mats against the floor of the box.
    c='oldcedar' if wood else 'galv'
    t='cedar' if wood else 'steel'
    o.box(P(0,0,0),(width,length,.048),t,.006,mat)
    o.box(P(0,0,.041),(width-.059,length-.043,.034),'rubbermat',0,mat)
    for s in sides():
        o.box(P(s*e,0,.086),(.039,length,.229),c,.006,mat)
        o.box(P(s*e,0,.201),(.052,length+.004,.014),t,0,mat)
        o.box(P(s*(e-.03),0,.09),(.021,length-.053,.069),'plate',0,mat)
        for j in range(4 if bench else 7):
            y=length*((j+.2)/(3.4 if bench else 6.4)-.5)
            o.box(P(s*(e+.024),y,.085),(.017,.093,.222),'galv' if wood else 'firblue',.003,mat)
            for z in (.014,.164):o.cyl(P(s*(e+.037),y,z),.014,.012,'zinc',X,6)
            if j%2==1:
                o.box(P(s*(e+.047),y,.144),(.039,.06,.108),'shoe',.005,mat)
                o.bar(P(s*(e+.08),y,.186),P(s*(e+.09),y-.071,.087),.02,'nickel')
                o.cyl(P(s*(e+.081),y,.184),.012,.069,'plate',X,8)
    n=round(length/.139)
    for j in range(n):
        y=(j/n-.5)*length+.051
        o.box(P(0,y,.078),(width-.08,.012,.046),'jaw',0,mat)
        o.box(P(0,y-.01,.103),(width-.077,.032,.008),'galv',0,mat)
        if bench:
            for k in range(3):o.box(P(0,y+.035*k+.024,.06),(width-.088,.005,.008),'slate',0,mat)
    # A low water surface, with the flanges of the individual riffles visible.
    o.box(P(0,0,.062),(width-.08,length-.032,.007),'pay',0,mat)
    # Issue a separate water mesh, including the fall over the discharge lip.
    sheet=o.child('RunoffB' if off[0]>0 else 'Runoff',(0,0,0))
    u=width*.5-.039
    rows=[]
    for j in range(n):
        y=(j/n-.5)*length
        for offset,h in ((.0,.099),(.03,.11),(.062,.122),(.092,.109)):
            rows.append([P(v*u,y+offset,h+R(-.002,.002)) for v in (-1,-.63,-.35,-.08,.31,.57,1)])
    rows.append([P(v*u,half,.098) for v in (-1,-.63,-.35,-.08,.31,.57,1)])
    for a,b in zip(rows,rows[1:]):
        for i in range(6):sheet.poly([a[i],a[i+1],b[i+1],b[i]],'runoff')
    # The head end drains into the box, the low lip pours into the sump.
    for j in range(7):
        a=rows[0];t=(j+1)/7
        b=[P(v*u*(1+.046*t),-half-.271*t,.097-.351*t*t) for v in (-1,-.63,-.35,-.08,.31,.57,1)]
        for i in range(6):sheet.poly([b[i],b[i+1],a[i+1],a[i]],'spray')
        rows[0]=b
    if not bench:
        o.box(P(0,-half+.043,-.063),(width-.04,.331,.034),'worn',0,mat)
        sump=V((off[0],off[1]-half-.184,.086))
        o.box(sump,(width+.093,.845,.137),'firblue',.019)
        o.box(sump+V((0,0,.081)),(width-.041,.696,.057),'water')
        for side in sides():
            o.box(sump+V((side*.501*width,0,.047)),(.059,.815,.158),'galv',.005)
            o.box(sump+V((0,side*.383,.051)),(width,.069,.169),'galv',.006)
        s=-1 if off[0]<0 else 1
        o.cyl(sump+V((s*.611,0,.01)),.068,.287,'steel',X,10)
        plated_tube(o,[sump+V((s*.738,0,.01)),sump+V((s*.849,0,.008)),
            sump+V((s*.94,.043,.002)),sump+V((s*.986,.168,.003)),sump+V((s*1.019,1.66,.007))],.059,'hose',10)
    for i in range(53 if bench else 30):
        x=R(-1,1)*(e-.088);y=R(-half+.024,half-.08)
        if i%7==0:o.blob(P(x,y,.098),(.014,.017,.004),'gold',4,.16)
        o.blob(P(x,y,.077),(R(.008,.031),R(.02,.043),R(.007,.023)),random.choice(['grit','slate','sand','mud','gravel']),4,.26)
    for j in (-1,1):
        y=j*(half-.018)
        o.box(P(0,y,-.025),(width+.037,.044,.027),'galv',0,mat)
    if bench:
        for s in sides():
            for y in (-1.019,.921):
                u=P(s*(e+.041),y,.031)
                x=u.x;yy=u.y
                o.box((x,yy,u.z*.51),(.043,.046,u.z+.189),'plate',.005)
                o.box((x+s*.036,yy,u.z*.309),(.035,.033,u.z*.68),'zinc',.003)
                for k in range(4):o.cyl((x,yy,u.z-.046*k),.012,.058,'seal',X,6)
                o.cyl((x,yy,u.z-.047),.008,.146,'chrome',X,8)
                o.box((x,yy,.015),(.121,.113,.031),'worn',.005)
                o.bar((x,yy,.114),P(s*(e+.019),y-.314*(1 if y>0 else -1),-.014),.023,'galv')
                if s==1:o.bar((x,yy,u.z-.07),(-x,yy,u.z-.07),.038,'steel')
            y=-.247
            plated_tube(o,[P(s*(e+d),y+v,.117) for d,v in [(.023,-.115),(.073,-.116),(.094,-.1),(.095,.094),(.073,.116),(.023,.116)]],.012,'steel')

def washpump(o,x,y,z):
    P=lambda a,b,h:(x+a,y+b,z+h)
    for s in sides():
        plated_tube(o,[P(s*.292,-.349,.04),P(s*.292,-.391,.061),P(s*.292,-.398,.53),
                       P(s*.292,-.361,.582),P(s*.292,.323,.582),P(s*.292,.384,.551),
                       P(s*.292,.398,.08),P(s*.292,.35,.033),P(s*.292,-.351,.033)],.017,'seal',8)
        o.rod(P(-.293,s*.346,.041),P(.293,s*.346,.041),.017,'seal')
        o.rod(P(-.293,s*.256,.581),P(.293,s*.256,.581),.017,'seal')
        o.box(P(0,s*.163,.061),(.586,.094,.042),'blacksteel',.006)
        for j in sides():o.cyl(P(s*.236,j*.168,.03),.034,.044,'rubber',Z,8)
    # Four-stroke unit, pressed steel fuel tank, oil fill, recoil starter and volute.
    o.box(P(.059,-.097,.25),(.333,.46,.267),'plate',.03)
    for j in range(8):
        o.box(P(.024,-.123,.254+.013*j),(.363,.302,.006),'galv')
    o.box(P(.056,-.046,.443),(.412,.439,.131),'brick',.029)
    o.box(P(.056,-.046,.452),(.426,.454,.012),'primer',.005)
    o.cyl(P(.026,-.018,.521),.062,.036,'blacksteel',Z,14,.008)
    o.box(P(.026,-.018,.539),(.063,.017,.021),'plate',.006)
    o.box(P(.059,-.273,.454),(.324,.01,.047),'seal',.004)
    stencil(o,P(.057,-.28,.455),X,Z,'PIKE 80',.03)
    o.cyl(P(.065,-.306,.237),.154,.062,'brick',Y,24,.011)
    o.cyl(P(.065,-.342,.237),.124,.017,'seal',Y,18,.005)
    for j in range(18):
        a=j*pi/9
        o.box(P(.065+.081*cos(a),-.354,.237+.081*sin(a)),(.078,.009,.012),'plate',0,(0,-math.degrees(a),0))
    o.cyl(P(.065,-.358,.237),.041,.022,'zinc',Y,14,.005)
    o.box(P(.181,-.368,.361),(.079,.032,.027),'rubber',.005,(0,-19,0))
    o.cyl(P(0,.239,.263),.183,.124,'galv',Y,24,.028)
    o.cyl(P(0,.308,.263),.133,.063,'firblue',Y,20,.013)
    ringbolts(o,P(0,.343,.263),.107,8,Y,.011)
    o.cyl(P(0,.381,.263),.058,.131,'blacksteel',Y,12)
    o.cyl(P(-.147,.245,.393),.046,.236,'steel',Z,12)
    flange(o,P(-.147,.245,.493),.044,Z)
    flange(o,P(0,.425,.263),.05,Y)

def jet(o,a,b,spread):
    spray=next((p for p in o.parts if p.name=='Jets'),None)
    if spray is None:spray=o.child("Jets",(0,0,0))
    a,b=V(a),V(b)
    direction=unit(b-a)
    ax=direction.orthogonal().normalized()
    ay=direction.cross(ax).normalized()
    for v in (ax,ay):
        spray.poly([a-v*.009,b-v*spread,b+v*spread,a+v*.009],'spray')

def manifold(o,a,b,r,k,flow=True):
    a,b=V(a),V(b)
    o.rod(a,b,r,'dock',12)
    for j in range(k):
        p=a+(b-a)*(j+.5)/k
        o.cyl(p,.96*r,r*2.47,'zinc',Z,8)
        o.cyl(p-V((0,0,1.61*r)),r*.666,r*.939,'copper',Z,8,0,r*.505)
        if flow:
            tip=p-V((0,0,2.1*r))
            jet(o,tip,tip+V((R(-.021,.021),R(-.08,-.05),-.297 if r<.03 else -.829)),.039 if r<.03 else .082)

def compact(name):
    o=Part(name)
    simple=name=='Sluice'
    wetbox(o,(0,-.546,.458),2.817,.84,11.86,simple,True)
    if simple:
        # Flared apron and two boulder anchors hold the intake in the current.
        o.box((0,1.074,.815),(.879,.581,.038),'cedar',.009,(13,0,0))
        for s in sides():
            o.bar((s*.422,.781,.846),(s*.552,1.352,.974),.057,'oldcedar',.178,.008)
            o.bar((s*.446,.789,.85),(s*.566,1.351,.984),.013,'galv',.207)
            o.poly([(0,.795,.787),(s*.42,.795,.787),(s*.573,1.361,.921),(0,1.361,.921)],'steel',(0,1,.61))
            x=s*(.91 if s<0 else .629)
            plated_tube(o,[(s*.43,.81,.826),(s*.541,.941,.662),(x*.91,1.248,.243),(x,1.443,.059)],.009,'tow',6)
            o.cyl((x,1.441,.094),.018,.179,'steel',Z,8)
            for j in range(3):o.cyl((x,1.441,.081+.014*j),.029,.012,'tow',Z,7)
        return
    for s in sides():
        skid(o,s*.49,.552,.053,.154,1.779,.106)
        o.bar((s*.496,1.076,.078),(s*.496,1.032,1.17),.057,'dock',.068)
        o.bar((s*.501,.476,1.015),(s*.501,-.231,.089),.06,'dock')
        o.side(s*.509,.032,[(.037,.87),(.176,.762),(1.229,.882),(1.303,1.31),
              (1.135,1.392),(.09,1.169)],'rent')
        for j in (0,1,2):
            y=.211+.451*j
            o.bar((s*.535,y,.818+j*.033),(s*.535,y-.057,1.163+j*.091),.037,'ochre',.055)
            for z in (.873,1.101):o.cyl((s*.556,y-.019,z+j*.06),.015,.026,'zinc',X,6)
        o.bar((s*.508,.075,1.169),(s*.508,1.182,1.391),.044,'oldzinc')
        o.box((s*.547,.43,.979),(.016,.324,.102),'seal',.002,(10,0,0))
    o.box((0,.64,.818),(.991,1.178,.046),'rubber',0,(8,0,0))
    for i in range(16):
        x=-.458+.061*i
        o.rod((x,.064,.989),(x,1.249,1.229),.013,'worn',8)
    for y in (.081,.617,1.217):
        o.box((0,y,.949+y*.201),(1.046,.044,.037),'steel')
    o.box((0,1.23,1.037),(.997,.054,.382),'primer',.005)
    for y in (.308,.965):manifold(o,(-.547,y,1.292+y*.179),(.534,y,1.292+y*.179),.023,7)
    plated_tube(o,[(-.552,.299,1.346),(-.603,.34,1.353),(-.603,.926,1.453),(-.542,.966,1.463)],.029,'firblue')
    for y in (.307,.965): o.rod((.53,y,1.283+y*.186),(.53,y,.916),.014,'plate')
    # Keep the centrifugal pump, supply hose and strainer on the side
    # opposite the shovel feeder. The suction pipe runs back to the sump.
    washpump(o,-1.048,-.301,.02)
    plated_tube(o,[(-1.195,-.056,.51),(-1.195,-.056,.643),(-1.106,-.011,.742),(-.849,.179,.839),
                   (-.676,.385,1.293),(-.644,.604,1.366),(-.605,.679,1.412)],.043,'hose',12)
    for y in (.146,.209):o.cyl((-1.048,y,.282),.06,.046,'zinc',Y,12)
    plated_tube(o,[(-1.048,.161,.284),(-1.048,.337,.274),(-1.283,.605,.102),(-1.648,.551,.059),
                 (-1.779,.054,.055),(-1.744,-.484,.056),(-1.47,-.876,.07),(-1.237,-1.186,.04),(-.807,-1.686,.026)],.047,'rubber',12)
    for j in range(5):o.cyl((-.778,-1.719-.024*j,.04),.052,.012,'zinc',Y,9)

def pump_motor(o,x,y,z,c='drive'):
    P=lambda a,b,h:(x+a,y+b,z+h)
    # TEFC motor, horizontal output shaft, stamped end cover and terminal box.
    o.cyl(P(0,0,0),.149,.388,c,X,18,.011)
    for j in range(16):
        a=j*pi/8
        o.box(P(0,.154*cos(a),.154*sin(a)),(.316,.032,.011),c,0,(math.degrees(a),0,0))
    for s in sides():
        o.cyl(P(s*.204,0,0),.166,.038,'dock',X,16,.007)
        ringbolts(o,P(s*.231,0,0),.102,6,X,.012)
    o.cyl(P(.254,0,0),.14,.061,c,X,16,.011)
    o.cyl(P(.291,0,0),.116,.02,'drain',X,16,.005)
    for j in range(-3,4):
        l=(.116**2-(j*.028)**2)**.5
        o.box(P(.306,0,j*.028),(.009,l*2,.008),'galv')
    o.cyl(P(-.268,0,0),.059,.166,'nickel',X,12)
    o.box(P(.067,0,.191),(.114,.178,.081),'plate',.011)
    o.box(P(.067,0,.235),(.125,.192,.02),'galv',.004)
    o.box(P(0,0,-.175),(.421,.366,.033),'blacksteel',.007)

def hopper(o):
    # Reinforced sideboards. The loading opening is 2.62 metres square,
    # lined down to the grizzly at 1.8 metres in the collision section.
    for s in sides():
        x=1.186*s
        skid(o,x,0,.117,.348,3.063,.213)
        for yy in (-1.158,1.147):
            o.box((x,yy,.992),(.159,.157,1.721),'firblue',.014)
            o.box((x,yy,.263),(.272,.294,.121),'plate',.012)
            o.box((x,yy,.333),(.232,.203,.036),'galv')
            o.side(x+s*.086,.061,[(yy-.288,1.566),(yy-.074,1.241),(yy+.09,1.307),(yy+.252,1.566)],'firblue')
            o.bar((x,yy,.383),(x,yy*.056,1.391),.091,'dock',.112)
            for a in (-1,1):
                o.cyl((x+a*.104,yy,.335),.018,.087,'zinc',Z,6)
        skid(o,x,0,1.532,.235,2.864,.257,'firblue')
        board=[(.32,.736),(.39,.628),(1.23,1.482),(1.394,1.596),(1.406,2.473),
               (1.304,2.491),(1.255,1.82),(.257,.886)]
        o.loops([[(s*a,y,h) for a,h in board][::s] for y in (1.317,-1.317)],
                ['worn','dock','firblue','firblue','railgold','worn','jaw','jaw'])
        o.box((s*1.338,0,2.473),(.181,2.984,.115),'railgold',.017)
        o.box((s*1.435,0,1.673),(.121,2.948,.166),'recoat',.017)
        for j in range(5):
            y=(j-2)*.635
            o.bar((s*1.465,y,1.719),(s*1.416,y,2.447),.078,'recoat',.107,.005)
            o.bar((s*.471,y,.743),(s*1.47,y,1.66),.096,'dock',.107)
            for h in (1.826,2.296):o.cyl((s*1.494,y,h),.02,.023,'zinc',X,6)
        o.box((s*1.469,0,2.063),(.084,1.42,.336),'blacksteel',.009)
        stencil(o,(s*1.515,0,2.065),(0,s,0),Z,'GANNET',.174)
        for j in (-1,1):marked_plate(o,s*1.503,j*.957,2.065,.466,.238,s,'blacksteel','railgold')
        # A replaceable sloping wear panel above the apron feeder.
        o.box((0,s*1.343,1.915),(2.662,.104,1.033),'firblue',.026)
        o.box((0,s*1.281,2.076),(2.582,.021,.724),'worn',.002)
        o.box((0,s*1.37,2.463),(2.867,.177,.136),'railgold',.016)
        for j in (-1,0,1):o.box((j*1.137,s*1.42,1.937),(.131,.107,1.024),'recoat',.01)
        o.box((0,s*1.374,1.442),(2.74,.144,.184),'recoat',.013)
        o.box((0,s*1.328,.991),(1.796,.081,.795),'worn',.002)
    # The support comb sits below hardened round bars. A portion of the
    # material stays between them so an idle plant still has a working surface.
    for j in range(19):
        x=-1.228+j*.1365
        o.rod((x,-1.27,1.777),(x,1.274,1.955),.023,'oldzinc',8)
    for y in (-1.068,-.36,.36,1.061):
        o.box((0,y,1.825+y*.069),(2.701,.085,.071),'plate')
    for j in range(37):
        y=R(-1.081,1.115);r=R(.073,.284)
        o.blob((R(-1.058,1.051),y,1.899+y*.069),(r*1.33,r,r*.73),
               random.choice(['shale','pebble','grit','pebble2','quartz']),5,.28,(0,0,R(-45,45)))
    # Screen feed drum, splash hood and bearings.
    for y in (-1.291,1.279):
        o.cyl((0,y,.473),.223,1.551,'seal',X,18)
        o.cyl((0,y,.473),.091,1.856,'plate',X,14)
        for s in sides():
            o.cyl((s*.809,y,.473),.149,.126,'firblue',X,10,.017)
            o.cyl((s*.926,y,.473),.063,.044,'zinc',X,8)
    o.box((0,0,.652),(1.539,2.564,.116),'seal')
    o.box((0,0,.26),(1.539,2.566,.051),'tire')
    o.box((0,1.519,1.936),(1.922,.102,.364),'blacksteel',.013)
    stencil(o,(0,1.578,1.935),(-1,0,0),Z,'KEEP CLEAR',.134,'railgold')
    for s in sides():
        for j in (-1,1):
            o.box((s*1.189,1.508,1.95+.156*j),(.162,.045,.273),'railgold',0,(0,-s*33,0))
        o.cyl((s*.953,1.444,.594),.119,.17,'railgold',Y,14,.021)
        o.cyl((s*.953,1.543,.594),.068,.038,'blacksteel',Y,14)
    pump_motor(o,1.057,1.153,.571)
    o.box((1.157,1.13,.353),(.641,.513,.052),'dock')
    plated_tube(o,[(1.119,1.164,.779),(1.138,.981,.891),(1.35,.889,.918),(1.38,.742,.536),
                   (1.369,-.372,.336),(1.106,-1.42,.346)],.019,'rubber')

def conveyor(o,at,yaw,run,angle,wide=1.098):
    origin=V(at)
    m=Euler((rad(angle),0,rad(yaw))).to_matrix()
    def P(x,y,z):return origin+m@V((x,y,z))
    # Two chords of welded lattice, with a suspended return belt between.
    o.box(P(0,run*.5,.136),(wide*.903,run,.049),'tire',0,m)
    o.box(P(0,run*.5,-.174),(wide*.801,run,.046),'tread',0,m)
    for s in sides():
        x=s*wide*.537
        for z in (-.269,.081):o.box(P(x,run*.5,z),(.077,run+.307,.077),'railgold' if z>0 else 'dock',.007,m)
        n=round(run/.458)
        for j in range(n):
            a,b=run*j/n,run*(j+1)/n
            o.bar(P(x,a,.078 if j%2 else -.263),P(x,b,-.263 if j%2 else .078),.039,'worn',.049)
            if j%4==0:o.bar(P(x,a,.06),P(x,a,-.26),.043,'railgold')
        o.bar(P(x,0,.115),P(x,run,.115),.047,'firblue',.184)
        # Baffle boards and perforated toe guards keep rock on the belt at speed.
        o.box(P(x,run*.5,.185),(.028,run,.153),'dock',.004,m)
        if run>6:
            for j in range(1,8):
                o.bar(P(x,run*j/8,.135),P(x+s*.036,run*j/8,-.238),.04,'firblue')
    for j in range(round(run/.431)):
        y=.14+j*.431
        o.box(P(0,y,.18),(wide*.896,.025,.046),'cleat',0,m)
        o.cyl(P(0,y,.043),.067,wide+.105,'tread',m@V(X),8)
        if j%3==0:
            o.cyl(P(0,y,-.238),.062,wide+.111,'dock',m@V(X),8)
    for y in (0,run):
        o.cyl(P(0,y,0),.184,wide+.161,'seal',m@V(X),16)
        o.cyl(P(0,y,0),.048,wide+.419,'plate',m@V(X),12)
        for s in sides():
            x=s*(wide*.5+.111)
            o.box(P(x,y,0),(.094,.467,.42),'recoat',.018,m)
            o.cyl(P(x+s*.059,y,0),.146,.055,'galv',m@V(X),12,.012)
            o.cyl(P(x+s*.096,y,0),.078,.06,'blacksteel',m@V(X),12)
            o.cyl(P(x+s*.139,y,0),.037,.035,'zinc',m@V(X),6)
    for s in sides():
        pos=run*(.65 if run>6 else .767)
        top=P(s*wide*.521,pos,-.212)
        bottom=V((top.x,top.y,0))
        o.bar(bottom,top,.111,'firblue',.128,.009)
        o.bar(bottom+V((0,0,.12)),P(s*wide*.529,pos*.56,-.283),.07,'dock',.099)
        o.box(bottom+V((0,0,.049)),(.445,.428,.128),'worn',.014)
        o.bar(bottom+V((0,0,.085)),P(-s*wide*.519,pos,-.243),.062,'dock',.08)
        o.cyl(top,.106,.219,'worn',m@V(X),12)
        if run>6:
            top=P(s*wide*.497,1.045,-.281)
            o.bar((top.x,top.y,.01),top,.14,'firblue')
    if run>6:
        o.box(P(.818,run,-.066),(.271,.551,.423),'railgold',.03,m)
        o.cyl(P(.855,run,-.066),.181,.334,'drive',m@V(X),16,.019)
        o.cyl(P(1.06,run,-.066),.108,.114,'dock',m@V(X),12,.012)
        for j in range(4):o.cyl(P(.988+.028*j,run,-.066),.137,.015,'steel',m@V(X),14)
        plated_tube(o,[P(.91,run,.046),P(.929,run-.299,-.051),P(.828,run-.511,-.167),
                       P(.641,run-.821,-.177),P(.611,run-1.413,-.29),P(.624,1.106,-.27)],.018,'rubber',6)

def barrel(o,x,key='Drum'):
    # Open-rolled trommel on four trunnion rollers. The annular sections below
    # have no end caps. Look through the mesh to the spiral and moving charge.
    z=2.976; y=-3.863
    d=o.child(key,(x,y,z))
    for sign in sides():
        d.lathe((0,sign*2.09,0),[(-.116,.871),(-.095,.925),(-.065,.942),(.071,.942),
                (.106,.923),(.108,.85),(.091,.817),(-.103,.817),(-.116,.871)],
                ['dock','galv','steel','plate','dock','worn','jaw','worn'],Y,36,False)
    d.lathe((0,1.744,0),[(-.242,.848),(-.219,.905),(.228,.905),(.25,.842),(-.242,.848)],
            ['jaw','firblue','rusted','worn'],Y,36,False)
    for i in range(40):
        t=i*2*pi/40
        c='galv' if i%5==0 else 'steel'
        d.box((.892*cos(t),-.214,.892*sin(t)),(.028,3.55,.038 if i%5==0 else .018),
                c,0,(0,-math.degrees(t),0))
    # Wire cross-rings. Both faces are modeled so light comes through at the far side.
    for j in range(32):
        yy=-1.964+j*.111
        d.lathe((0,yy,0),[(-.006,.894),(.006,.894),(.006,.881),(-.006,.881)],'mesh',Y,36,False)
    for yy in (-1.743,-.747,.394,1.472):
        d.lathe((0,yy,0),[(-.065,.874),(-.065,.969),(-.044,.989),(.047,.989),(.067,.969),(.067,.874)],
              ['primer','railgold','ochrepaint','railgold','primer'],Y,36,False)
        for j in range(12):
            a=j*pi/6;at=V((.912*cos(a),yy,.912*sin(a)))
            d.cyl(at+V((0,-.069,0)),.021,.019,'zinc',Y,6)
            if j%3==0:d.box((.922*cos(a),yy,.922*sin(a)),(.102,.322,.153),'railgold',.013,(0,-math.degrees(a),0))
    # Raised inner helical lifter. Cross-section remains vertical to the shell.
    spiral=[]
    for k in range(91):
        t=k/90; a=2*pi*3.16*t
        spiral.append([(v*cos(a),1.897-t*3.841+u,v*sin(a)) for v,u in
                       [(.724,-.016),(.877,-.016),(.877,.016),(.724,.016)]])
    d.loops(spiral,'worn')
    for yy in (-1.311,1.036):
        # Ground tyre with sacrificial thrust ring, supported either side.
        d.lathe((0,yy,0),[(-.166,.873),(-.16,.984),(-.101,1.007),(.108,1.007),
                (.153,.985),(.155,.874)],['dock','plate','palezinc','plate','dock'],Y,36,False)
        for s in sides():
            x1=x+s*.68
            o.box((x1,y+yy,1.766),(.515,.629,.119),'dock',.01)
            o.cyl((x1,y+yy,1.952),.224,.348,'rubber',Y,16,.018)
            o.cyl((x1,y+yy,1.952),.172,.359,'recoat',Y,16,.014)
            for j in sides():
                o.box((x1, y+yy+j*.233,1.876),(.269,.096,.223),'dock',.027)
                o.cyl((x1,y+yy+j*.224,1.952),.117,.145,'recoat',Y,14,.017)
                o.cyl((x1,y+yy+j*.291,1.952),.059,.063,'zinc',Y,10)
    # Pressure pipe, flanged supply, nozzle rail along the centre line.
    o.rod((x,y-2.218,z+.24),(x,y+2.205,z+.24),.068,'dock',14)
    for j in range(12):
        yy=y-1.964+.358*j
        p=V((x,yy,z+.24))
        side=1 if j%2 else -1
        o.rod(p,p+V((side*.113,0,-.114)),.031,'zinc',8)
        jet(o,p+V((side*.113,0,-.114)),p+V((side*.313,-.102,-.834)),.097)
    flange(o,(x,y-2.26,z+.24),.067,Y)
    plated_tube(o,[(x,y+2.204,z+.24),(x,y+2.342,z+.269),(x,y+2.43,z+.42),
                   (x,y+2.43,z+.942),(x,y+2.351,z+1.088),(x,y+2.168,z+1.121)],.081,'firblue')
    for yy in (y-2.284,y+2.231):
        for s in sides():
            o.bar((x+s*.985,yy,1.82),(x+s*.985,yy,4.183),.079,'dock')
            o.bar((x+s*.978,yy,3.914),(x+s*.632,yy,4.171),.061,'dock')
        o.box((x,yy,4.177),(2.064,.098,.079),'dock',.007)
        o.cyl((x,yy,3.689),.02,.953,'galv',Z,7)
    o.cyl((x,y,4.098),.071,4.465,'firblue',Y,14)
    for j in range(3):
        yy=y-1.67+j*1.676
        flange(o,(x,yy,4.098),.07,Y)
    # Discharge apron and splash strips guide classified rock under the hub.
    for s in sides():
        o.side(x+s*.922,.068,[(y-2.956,2.125),(y-2.19,1.972),(y-2.19,2.693),(y-2.742,2.551)],'firblue')
    o.box((x,y-2.476,2.103),(1.852,.827,.058),'jaw',0,(17,0,0))

def screenbox(o):
    d=o.child('Screen',(0,-3.738,2.761))
    q=Euler((rad(9),0,0)).to_matrix()
    P=lambda x,y,z:q@V((x,y,z))
    for s in sides():
        x=s*1.237
        d.side(x,.073,[(-2.356,-.714),(-2.314,.014),(-1.884,.215),
            (1.191,.702),(2.074,.731),(2.153,.657),(2.169,-.056),(1.946,-.166),(-1.894,-.753)],'firblue')
        for z in (-.448,.481):
            d.box(P(x+s*.021,-.067,z),(.123,4.487,.117),'dock',.011,q)
        for yy in (-1.94,-1.176,-.401,.374,1.139,1.878):
            d.bar(P(x+s*.066,yy,-.402),P(x+s*.066,yy,.421),.08,'recoat',.105)
            for h in (-.293,.302):d.cyl(P(x+s*.115,yy,h),.025,.028,'zinc',X,6)
        # Outboard eccentric cases and a fabricated motor mount.
        for yy in (-.413,.383):
            d.cyl(P(x+s*.153,yy,.034),.333,.213,'railgold',X,22,.035)
            d.cyl(P(x+s*.267,yy,.034),.245,.041,'ochre',X,20,.008)
            d.cyl(P(x+s*.293,yy,.034),.128,.059,'plate',X,16,.011)
            d.cyl(P(x+s*.331,yy,.034),.068,.084,'galv',X,10)
            ringbolts(d,P(x+s*.293,yy,.034),.199,9,X,.02)
        for yy in (-1.757,1.471):
            p=V((x+.036*s,yy-3.738,2.191+yy*.151))
            o.box(p-V((0,0,.054)),(.512,.581,.08),'dock',.009)
            o.bar((p.x,p.y,1.642),p,.091,'firblue')
            for j in (-1,1):
                low=p+V((s*.122,.136*j,0))
                top=low+V((0,0,.342))
                o.cyl(low,.119,.044,'jaw',Z,12,.006)
                helix(o,low,top,.087,5,.021,'yellow')
                d.cyl(top-V((0,-3.738,2.761)),.116,.051,'blacksteel',Z,12)
            d.box((x+s*.11,yy,p.z-2.761+.369),(.427,.576,.043),'recoat',.008)
    # Two working mesh sizes over the launders. A little daylight between rods
    # remains visible below the cloud of wet feed.
    for level,pitch in ((-.31,.086),(.047,.146)):
        for j in range(round(2.36/pitch)):
            x=-1.136+j*pitch
            d.rod(P(x,-2.218,level),P(x,2.14,level),.017,'oldzinc',7)
        for j in range(31):
            d.box(P(0,-2.149+j*.141,level-.024),(2.442,.021,.032),'steel',0,q)
    for s in sides():
        plated_tube(o,[(s*1.054,-6.133,1.793),(s*1.054,-6.142,3.145),(s*1.054,-6.094,3.216),
                       (s*1.054,-5.954,3.244),(s*1.054,-1.764,3.91),(s*1.054,-1.543,3.917),
                       (s*1.054,-1.478,3.796),(s*1.053,-1.456,1.686)],.076,'firblue',10)
        for yy in (-5.587,-2.188):flange(o,(s*1.054,yy,3.242+(yy+5.956)*.159),.073,Y)
    for j in range(6):
        y=-5.774+.756*j
        z=3.244+(y+5.954)*.159
        manifold(o,(-1.097,y,z),(1.097,y,z),.046,9)
    for s in sides():
        o.side(s*1.043,.044,[(-6.892,2.221),(-6.104,2.064),(-5.966,2.371),(-5.994,2.579),(-6.69,2.325)],'drive')
    o.box((0,-6.386,2.193),(2.052,.816,.034),'jaw',0,(15,0,0))

def walkway(o,s,w):
    x=s*w
    skid(o,x,-3.933,.139,.294,5.251,.26,'dock')
    skid(o,x,-3.861,1.623,.32,5.132,.37,'firblue')
    for j in range(5):
        y=-1.65-j*1.132
        o.box((x,y,.88),(.154,.15,1.297),'firblue',.009)
        o.box((x,y,.267),(.249,.261,.082),'plate',.008)
        for z in (.378,1.358):
            o.box((x+s*.073,y,z),(.039,.266,.192),'dock',.006)
            for b in (-.079,.079):o.cyl((x+s*.102,y+b,z),.022,.022,'oldzinc',X,6)
        if j==4:continue
        o.bar((x,y,.317 if j%2 else 1.448),(x,y-1.132,1.448 if j%2 else .317),.067,'dock',.109)
        o.bar((x,y,.984),(x+s*.796,y,1.684),.079,'steel')
        o.box((x+s*.371,y,1.686),(.883,.087,.083),'dock')
    # Grated catwalk with a ladder break and a short swing gate.
    for j in range(10):
        o.box((x+s*(.112+.071*j),-3.91,1.754),(.041,4.865,.068),'steel')
    for j in range(25):
        o.box((x+s*.435,-1.577-j*.196,1.766),(.785,.03,.028),'galv')
    rail=x+s*.826
    for a,b in [(-6.322,-3.082),(-2.379,-1.437)]:
        plated_tube(o,[(rail,a,1.72),(rail,a,2.723),(rail,a+.034,2.789),(rail,a+.108,2.821),
                       (rail,b-.091,2.821),(rail,b-.032,2.793),(rail,b,2.725),(rail,b,1.722)],.024,'railgold')
        o.rod((rail,a,2.301),(rail,b,2.301),.021,'railgold')
        o.box((rail,(a+b)*.5,1.839),(.051,b-a,.131),'firblue')
    for i in (0,1):
        y=-4.163-i*1.092
        o.rod((rail,y,1.758),(rail,y,2.831),.023,'railgold')
    for y in (-6.309,-1.431):
        guard(o,min(x,rail),max(x,rail),y,1.793,.022,'railgold')
    for j in (-1,1):
        y=-2.732+j*.328
        plated_tube(o,[(rail+s*.175,y,.12),(rail+s*.175,y,2.772),(rail+s*.163,y,2.833),
                       (rail+s*.112,y,2.869),(rail+s*.061,y,2.855),(rail,y,2.726)],.03,'galv')
        for z in (.218,1.61):o.bar((rail,y,z),(rail+s*.171,y,z),.042,'dock')
    for j in range(6):
        z=.247+j*.278
        o.rod((rail+s*.174,-3.046,z),(rail+s*.174,-2.414,z),.023,'galv',9)
    o.box((rail,-2.733,2.508),(.059,.685,.106),'railgold',.01)
    o.box((rail+s*.038,-2.731,2.505),(.024,.449,.063),'blacksteel')
    marked_plate(o,rail+s*.049,-2.733,2.504,.351,.059,s,'blacksteel','railgold')
    for y in (-4.31,-5.412):marked_plate(o,x+s*.106,y,1.542,.784,.187,s,'blacksteel','railgold')

def powertrain(o,x):
    cy=-5.321
    P=lambda u,v,z:(x+u,cy+v,z)
    for s in sides():skid(o,x+s*.412,cy,.09,.143,2.186,.176)
    o.box(P(0,0,.232),(1.042,2.134,.133),'blacksteel',.021)
    o.box(P(0,.295,.652),(.839,1.294,.722),'dock',.032)
    # Removable radiator, wire rock guard and louvred engine doors.
    o.box(P(0,-.887,.846),(1.047,.275,1.174),'firblue',.03)
    o.box(P(0,-1.033,.842),(.894,.041,.998),'blacksteel',.015)
    for j in range(16):
        o.box(P(0,-1.068,.392+.06*j),(.849,.049,.013),'plate',0,(-32,0,0))
    for j in range(5):o.box(P(-.394+.197*j,-1.101,.844),(.011,.021,.933),'steel')
    for s in sides():
        o.box(P(s*.488,.072,.843),(.084,1.715,1.125),'ochrepaint',.015)
        for j in (-.35,.489):
            o.box(P(s*.538,j,.827),(.036,.794,.972),'railgold',.014)
            o.box(P(s*.561,j+.208,.724),(.016,.173,.072),'rubber',.006)
            for k in range(7):o.box(P(s*.565,j-.096,.84+.058*k),(.038,.451,.019),'worn',.004,(0,24*s,0))
            for k in (.501,1.089):o.cyl(P(s*.554,j-.371,k),.017,.161,'dock',Z,8)
        o.box(P(s*.396,.061,1.431),(.076,1.973,.061),'dock')
    o.box(P(0,-.026,1.398),(1.129,2.174,.068),'firblue',.015)
    o.cyl(P(.193,.318,1.62),.147,.415,'oldsteel',Z,16,.016)
    o.cyl(P(.193,.318,1.846),.161,.042,'dock',Z,16,.008)
    plated_tube(o,[P(.282,-.518,1.381),P(.282,-.518,2.193),P(.282,-.556,2.247),P(.282,-.78,2.296)],.045,'plate')
    o.cyl(P(.282,-.518,1.796),.097,.537,'steel',Z,14,.021)
    o.box(P(.347,.91,.904),(.379,.253,.629),'dock',.016)
    o.box(P(.345,1.047,.934),(.316,.026,.505),'galv',.007)
    for h in (.841,.951,1.064):o.cyl(P(.369,1.089,h),.031,.064,'stop' if h<.92 else 'seal',Y,12)
    plated_tube(o,[P(-.091,.932,.817),P(-.091,1.133,.709),P(-.142,1.311,.121),
                   P(-.491,1.519,.061),P(-1.481,1.526,.07),P(-2.307,1.437,.165)],.051,'rubber')
    pump_motor(o,x-.028,cy-1.441,.359,'drive')
    o.box(P(-.021,-1.311,.146),(.716,.701,.114),'plate',.006)
    o.cyl(P(-.476,-1.44,.459),.296,.187,'firblue',X,18,.036)
    o.cyl(P(-.588,-1.44,.458),.125,.229,'steel',X,16,.009)
    flange(o,P(-.706,-1.44,.458),.104,X)
    tip=x-.482
    plated_tube(o,[(tip,-6.776,.591),(tip,-6.776,1.253),(tip-.08,-6.82,1.39),(tip-.26,-6.526,1.443),
                   (1.19,-6.526,1.452),(1.081,-6.441,1.512),(1.034,-6.305,1.67),
                   (1.034,-6.22,3.171)],.092,'firblue',10)
    flange(o,(tip,-6.776,.996),.092,Z)
    flange(o,(1.034,-6.26,2.88),.092,Z)

def plant(name):
    o=Part(name)
    hopper(o.child("Throat",(0,0,0)))
    twin=name=='Twin'
    w=2.386 if twin else 1.481
    for s in sides():
        walkway(o,s,w)
        wetbox(o,(s*.597,-4.777,.727),5.123,1.05,8.82)
        # Splash aprons feed fines to the two recovery boxes below.
        a=1.178 if twin else .988
        o.box((s*a,-4.057,1.482),(a*1.798,4.701,.078),'worn',.009,(0,-s*21,0))
        for y in (-6.546,-4.887,-3.29):
            h=.727+(y+4.777)*.155
            o.box((s*.589,y,h-.081),(1.174,.067,.077),'plate')
            o.bar((s*1.06,y,h-.081),(s*1.06,y,.023),.076,'dock')
        if twin: barrel(o,s*1.132,'Drum' if s<0 else 'DrumB')
    for y in (-1.644,-6.067):
        for h in (.171,1.543):o.box((0,y,h),(w*2+.254,.198,.172),'firblue',.016)
    # Inclined charging chute between the hopper and the upper screen.
    o.box((0,-1.567,2.204),(1.98,1.683,.259),'plate',.013,(-47,0,0))
    for s in sides():
        o.bar((s*1.06,-.981,1.657),(s*1.06,-2.106,2.918),.108,'firblue',.271)
        o.bar((s*1.06,-.981,1.933),(s*1.06,-2.106,3.197),.044,'railgold',.193)
    if name=='Trommel':barrel(o,0)
    if name=='Shaker':screenbox(o)
    conveyor(o,(0,-6.613,1.959),104.202,3.865,0)
    conveyor(o,(-3.748,-7.562,1.705),49,9.6,22.83)
    # Transition bin bridges the two belt pulleys.
    for s in sides():
        o.box((-3.784+s*.636,-7.539,2.304),(.069,1.348,.711),'firblue',.01,(0,s*14,0))
        o.box((-3.783,-7.532+s*.675,2.24),(1.33,.058,.614),'firblue',.01,(0,0,0))
        o.box((-3.78,-7.551+s*.677,2.576),(1.605,.073,.089),'railgold')
    powertrain(o,w+1.462)
    # Nameplate and inspection flood lights on the upper gantry.
    for s in sides():
        o.box((s*(w-.16),-4.868,3.474),(.076,.073,3.401),'plate')
        o.bar((s*(w-.151),-4.873,4.19),(s*(w-1.127),-4.873,5.083),.057,'dock')
        worklight(o,(s*(w-.138),-4.819,5.188))
    o.box((0,-4.873,5.073),(w*2,.121,.115),'firblue',.007)
    o.box((0,-4.875,4.831),(2.417,.099,.485),'dock',.016)
    for s in sides():
        o.box((0,-4.875+s*.061,4.831),(2.33,.026,.403),'blacksteel',.011)

random.seed(556922)
for name in ('Sluice','Banker'):compact(name)
for name in ('Shaker','Trommel','Twin'):plant(name)
hopper(Part("Feeder").child("Throat",(0,0,0)))
