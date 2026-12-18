"""Hand tools. The origin is the centre of the D grip. The second hand
lies 400 mm down the shaft. The blade can accept a small eccentric drive.
"""
def spade(o,powered=False):
    axis=unit((0,.804,-.595))
    def S(d):return axis*d
    profile=[(.092,.021),(.128,.026),(.147,.024),(.169,.018),(.792,.0185),(.889,.021)]
    o.lathe((0,0,0),profile,['rubber','seal','rubber','drift','plate'],axis,14)
    for s in sides():
        o.bar((s*.079,0,0),S(.108)+V((s*.022,0,0)),.017,'steel',.024,.004)
        o.cyl((s*.079,0,0),.02,.019,'worn',X,12,.004)
        o.cyl((s*.091,0,0),.009,.017,'nickel',X,6)
    o.cyl((0,0,0),.018,.158,'rubber',X,14,.004)
    for i in range(11):o.cyl((-.061+.012*i,0,0),.019,.006,'plate',X,11)
    o.cyl(S(.395),.022,.227,'hide',axis,12,.004)
    for d in (.289,.502,.745,.784):o.cyl(S(d),.024,.013,'rubber',axis,10,.002)
    o.cyl(S(.877),.025,.204,'oldzinc',axis,10,.003)
    o.cyl(S(.892),.006,.064,'zinc',X,7)
    # Stamped high-carbon pan, deep shoulders, replaceable cutting edge and steps.
    bands=[(.687,.068,-.517,.054),(.718,.111,-.553,.087),(.776,.122,-.589,.093),
           (.905,.128,-.616,.087),(1.003,.122,-.64,.05),(1.081,.117,-.655,.024)]
    def curve(y,w,h,b,depth):
        return [(w*u,y,h+abs(u)**3*b+depth) for u in [-1,-.93,-.818,-.621,-.317,0,.317,.621,.818,.93,1]]
    for depth in (0,-.007):
        rows=[curve(y,w,h,b,depth) for y,w,h,b in bands]
        for j,(a,b) in enumerate(zip(rows,rows[1:])):
            for k in range(len(a)-1):
                o.poly([a[k],a[k+1],b[k+1],b[k]][::-1 if depth<0 else 1],
                       'palezinc' if j==len(rows)-2 else 'worn' if k in (0,9) else 'oldzinc')
    for side in sides():
        plated_tube(o,[(side*w,y,h+b) for y,w,h,b in bands],.005,'plate',7)
        o.bar((side*.033,.72,-.531),(side*.111,.738,-.476),.029,'plate',.021,.003)
        o.rod((side*.045,.723,-.536),(side*.063,.994,-.628),.005,'steel',6)
    o.bar((-.117,1.083,-.649),(.117,1.083,-.649),.016,'nickel',.009,.002)
    if powered:
        a=Euler((rad(-36.503),0,0)).to_matrix()
        def P(x,d,z):return a@V((x,d,z))
        o.cyl(S(.658),.054,.249,'seal',axis,16,.011)
        for j in range(9):
            o.cyl(S(.696+.012*j),.059,.004,'zinc',axis,14)
        o.box(P(0,.627,.021),(.127,.18,.113),'rent',.018,a)
        o.box(P(0,.593,.095),(.129,.135,.054),'plate',.009,a)
        o.box(P(0,.604,.137),(.119,.16,.061),'blacksteel',.01,a)
        for s in sides():
            o.box(P(s*.062,.599,.142),(.005,.119,.023),'railgold',.001,a)
            o.cyl(P(s*.064,.644,.034),.041,.017,'rubber',X,12,.004)
            o.cyl(P(s*.073,.644,.034),.027,.016,'zinc',X,10,.003)
            o.cyl(P(s*.083,.644,.034),.014,.015,'blacksteel',X,6)
        o.box(P(.009,.071,.031),(.064,.037,.038),'signal',.005,a)
        plated_tube(o,[P(.032,.071,.028),P(.048,.096,.031),P(.036,.174,.027),P(.03,.37,.021),
                       P(.029,.521,.021),P(.019,.564,.052)],.006,'rubber',7)
        for d in (.177,.243,.516):o.cyl(S(d),.035,.014,'rubber',axis,11,.003)

def handplants():
    spade(Part('Boost'),True)
    spade(Part('Spade'))
    o=Part('Classifier')
    # Fold-out tripod, sieve, nested concentrate pan and bucket.
    for j in range(3):
        a=j*pi*2/3
        top=V((.253*cos(a),.253*sin(a),.662))
        foot=V((.409*cos(a),.409*sin(a),.028))
        o.rod(foot,top,.018,'steel',10)
        o.cyl(foot,.039,.051,'rubber',Z,8)
        o.cyl(top,.036,.047,'nickel',Z,8)
        o.bar(foot.lerp(top,.377),(0,0,.321),.019,'galv',.015)
    o.lathe((0,0,0),[(.572,.247),(.658,.264),(.694,.286),(.718,.283),(.72,.265),(.593,.239)],
            ['dock','firblue','galv','zinc','jaw'],Z,32,False)
    for j in range(-9,10):
        v=j*.026
        w=math.sqrt(.241**2-v*v)
        o.rod((v,-w,.599),(v,w,.599),.003,'oldzinc',5)
        o.rod((-w,v,.601),(w,v,.601),.003,'steel',5)
    for k in range(53):
        t=k*2.396; d=.211*math.sqrt(R(.01,1));r=R(.009,.058)
        o.blob((d*sin(t),d*cos(t),.606),(.91*r,r,.64*r),random.choice(['slate','granite','gravel','shale','pebble']),4,.18)
    pail(o,(0,0,.007),'firblue')
    o.lathe((0,0,.342),[(-.014,.109),(.025,.176),(.033,.181),(.039,.164),(.002,.119)],'panbody',Z,30,False)
    o.cyl((0,0,.345),.126,.01,'pay',Z,24)
    o=Part('ShovelPay')
    n=22
    rings=[]
    for j in range(8):
        f=1-j/8
        rings.append([(f*.504*cos(i*pi*2/n),f*.447*sin(i*pi*2/n),.247-f*.261+R(-.031,.019)) for i in range(n)])
    o.loops(rings,'till')
    for j in range(121):
        a=j*2.31;f=R(.078,1.1);k=R(.024,.093)
        cobble(o,(f*.496*cos(a),f*.442*sin(a),.244-f*.243),(k,k*.811,k*.642),random.choice(stones),6,3)
