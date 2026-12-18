"""Replaceable scrubber, desliming and slurry-distribution packages.

+Y is upstream. The grizzly, belt, roads and digging targets are referenced by
their existing surveyed locations. All elevated equipment is on the rear skid.
Wash recovery and throughput are computed for the whole order in the game.
"""

def trestle(o,x,y,height,brace=1):
    # Posts land on the fixed longitudinal side beams, clear of the moving
    # shaker housing, the eccentric nuts and the maximum trommel diameter.
    s=1 if x>0 else -1
    bottom=1.782
    o.box((x,y,(height+bottom)*.5),(.103,.119,height-bottom),'fleetcoat')
    for z in (bottom+.056,height-.073):
        o.box((x,y,z),(.178,.216,.063),'dock',.007)
        for j in sides():o.cyl((x,y+j*.093,z+.032),.019,.026,'galv',Z,6)
    o.bar((x,y,height-.611),(x-s*.587,y,height-.021),.072,'dock',.097)
    o.bar((x,y,height-.775),(x,y+brace*.702,height-.049),.058,'fleetcoat',.076)

def splash_house(o,w,tier):
    # The deck slopes under two stationary folded sheets. A raised slot
    # between the two roof halves lets the crew follow the spray pattern.
    half=tier==7
    rise=.145 if half else .26
    a=-4.49; b=-2.766 if half else -1.808
    r=w+.204
    top=4.491 if half else 4.73
    for s in sides():
        x=s*r
        for j,y in enumerate((a,b)):
            h=top+.107*(y-b)
            trestle(o,x,y,h,1-2*j)
            o.bar((x,y,h),(s*.218,y,h+rise),.068,'dock',.119)
        o.bar((x,a,top+.107*(a-b)),(x,b,top),.112,'fleetcoat')
        # Folded rain sheets with welded ribs and an edge gutter.
        panel=[(.219,top+rise+.018),(r,top+.018),(r,top+.061),(.219,top+rise+.061)]
        o.loops([[(s*u,y,z+.107*(y-b)) for u,z in panel][::s] for y in (b,a)],
                ['galv','fleetstripe','fleetcoat','oldzinc'])
        for j in range(7 if half else 10):
            y=a+.067+j*(b-a-.134)/(6 if half else 9)
            h=top+.107*(y-b)
            o.bar((x,y,h+.07),(s*.231,y,h+rise+.07),.028,'dock')
        o.bar((x+s*.019,a,top+.107*(a-b)-.071),(x+s*.019,b,top-.071),.122,'fleetstripe')
        if not half:
            # Short sampling bin below a cross-feed header.
            o.side(x,.084,[(-3.763,3.917),(-2.089,4.063),(-1.917,4.678),(-3.781,4.476)],'fleetcoat')
            cooler(o,x+s*.054,-2.874,4.276,1.325,.248,s,4)
    if half:return
    for y in (-2.236,-3.925):
        h=top+.107*(y-b)+rise
        o.box((0,y,h+.086),(.694,.056,.078),'plate')
        o.cyl((0,y,h+.189),.119,.847,'fleetcoat',X,16)
        for s in sides():
            plated_tube(o,[(s*.413,y,h+.187),(s*.819,y,h+.187),(s*1.357,y,h+.146),
                            (s*1.616,y,h-.019),(s*1.696,y,h-.465)],.068,'galv',10)
    o.cyl((0,-3.079,top+rise+.052),.093,1.83,'dock',Y,12)
    for s in sides():o.box((s*.414,-2.197,top+rise+.247),(.128,.205,.17),'fleetstripe',.009)

def drive_cover(o,w,tier):
    # The belt inspection slots run along the portion above the top ring.
    high=tier==12
    y1=-4.296
    y2=-2.958 if high else -2.124
    height=4.613 if high else 4.303
    depth=.479 if high else .316
    for s in sides():
        x=s*(w+.049)
        for i,y in enumerate((y1,y2)):
            trestle(o,x,y,height,1-2*i)
            o.bar((x,y,height),(x-s*.423,y,height+depth),.093,'fleetcoat')
            if s<0:o.box((0,y,height+depth),(2*w-.626,.079,.069),'dock')
        o.box((x,(y1+y2)*.5,height),(.112,y2-y1+.113,.144),'fleetstripe')
        o.side(x-s*.021,.068,[(y1,height+.026),(y2,height+.026),(y2-.246,height+depth),
                               (y1+.247,height+depth)],'fleetcoat')
        cooler(o,x+s*.029,(y1+y2)*.5,height+depth*.531,(y2-y1)*.58,depth*.521,s,4)
    n=3 if high else 2
    for j in range(n):
        size=(2*w-.585)/n
        x=(j-(n-1)*.5)*size
        y=(y1+y2)*.5
        o.box((x,y,height+depth+.031),(size-.021,y2-y1+.134,.069),'fleetcoat',.011)
        o.box((x,y,height+depth+.074),(size*.732,(y2-y1)*.752,.031),'dock')
        for k in range(8):o.box((x+(k-3.5)*size*.085,y,height+depth+.094),
            (size*.043,(y2-y1)*.687,.023),'gunmetal')
    if not high:return
    for s in sides():
        rail(o,(s*w,y1,height+.051),(s*w,y2,height+.051),.855,'railgold')
        for j in range(2):
            x=s*(.316+j*.429)
            o.cyl((x,-3.443,height+.673),.139,.543,'dock',Z,14,.013)
            precleaner(o,x,-3.443,height+.917,.184,.296)

def cyclone(o,x,y,z,r,h):
    # Tangential inlet on the straight section. Coarse underflow feeds the
    # common launder, with a reduced overflow on the vertical centre line.
    def tube(level,radius,deep,c,facets=14):
        o.cyl((x,y,z+h*level),r*radius,h*deep,c,Z,facets)
    shape=[(.051,.197),(.14,.217),(.211,.355),(.477,.748),(.618,.993),
           (.636,1),(.905,1),(.924,.878),(.926,.454),(.98,.332)]
    o.lathe((x,y,z),[(v*h,k*r) for v,k in shape],
        ['jaw','fleetcoat','fleetcoat','fleetcoat','fleetstripe','fleetcoat',
        'fleetstripe','plate','fleetcoat'],Z,20)
    tube(.046,.251,.093,'gunmetal')
    tube(.101,.314,.041,'fleetstripe')
    tube(.265,.499,.034,'dock')
    tube(.49,.839,.035,'fleetstripe')
    for j in (.619,.893):
        tube(j,1.082,.034,'plate',20)
        tube(j+.02,1.055,.016,'fleetstripe',20)
    tube(.989,.389,.083,'oldzinc')
    for k in range(8):
        a=2*pi*k/8
        u=cos(a)*r;v=sin(a)*r
        o.cyl((x+u,y+v,z+h*.922),.016,.033,'galv',Z,6)
    # Split clamp and wear liner seam, with inspection patch on the front.
    for s in sides():
        o.box((x+r*s,y,z+h*.754),(.061,.079,h*.294),'dock')
        o.cyl((x+r*s,y-.044,z+h*.722),.017,.034,'galv',Y,6)
    o.box((x,y-r,z+h*.751),(r*.782,.025,h*.126),'blacksteel',.008)
    o.box((x,y-r-.013,z+h*.764),(r*.568,.011,h*.036),'palezinc')

def splitter(o,w,tier,count,rows,base,r,h):
    edge=w+.116
    # There must be space between the hood, the moving screens and these
    # welded supports. All three run independently of the adjoining gallery.
    a,b=-4.305,-2.087
    cy=(a+b)*.5
    deck=base-.202
    for j,y in enumerate((a,b)):
        for s in sides():trestle(o,edge*s,y,deck,1-2*j)
        o.box((0,y,deck),(edge*2+.178,.157,.169),'fleetcoat')
        o.box((0,y,deck-.092),(edge*2+.195,.184,.039),'dock')
    for s in sides():
        x=s*edge
        o.box((x,cy,deck),(.19,b-a,.184),'fleetcoat',.008)
        for j in range(8):o.box((x+s*.031*(j-3.5),cy,deck+.104),(.017,b-a,.026),'galv')
        rail(o,(x,a,deck+.117),(x,b,deck+.117),.925,'railgold')
        for y in (a,b):
            o.box((x,y,deck-.437),(.132,.211,.387),'dock',.009)
            for k in range(3):o.cyl((x+.074*s,y,deck-.542+.107*k),.018,.038,'zinc',X,6)
    if tier>=14:
        # Vertical access between the service level and the upper platform.
        y=-3.658;x=-edge-.296
        for v in sides():
            yy=y+v*.295
            plated_tube(o,[(x,yy,1.785),(x,yy,deck+.693),(x+.086,yy,deck+.919),
                    (x+.252,yy,deck+.941),(x+.294,yy,deck+.803)],.031,'galv')
            for f in (2.055,deck-.052):
                o.rod((x,yy,f),(x+.36,yy,f),.022,'dock')
        n=round((deck-1.782)/.302)
        for j in range(n):
            z=1.893+j*(deck-1.84)/(n-1)
            o.rod((x,y-.289,z),(x,y+.289,z),.019,'galv',8)
        rail(o,(-edge,a,deck+.099),(edge,a,deck+.099),.923,'railgold')
    # A row of cones in the centre or two on separate, parallel galleries.
    dx=min((edge*2-.411)/count,2*r+.4)
    xs=[(j-.5*(count-1))*dx for j in range(count)]
    ys=[cy] if rows==1 else [cy-.552,cy+.552]
    top=base+h+.184
    inlet=base+h*.774
    for row,y in enumerate(ys):
        sign=1 if row==0 else -1
        sy=cy+.583 if rows==1 else cy
        # Concentrate box and sloping weir, supported by both longitudinal rails.
        o.box((0,y,base-.116),(edge*2-.115,.413,.207),'fleetcoat',.018)
        o.box((0,y,base-.009),(edge*2-.125,.404,.039),'blacksteel')
        for s in sides():
            o.box((0,y+s*.197,base+.013),(edge*2-.115,.043,.098),'dock')
            o.box((s*edge,y,base-.053),(.242,.486,.176),'plate')
        for j,x in enumerate(xs):
            cyclone(o,x,y,base,r,h)
            plated_tube(o,[(x,y,base+h*.986),(x,y,top)],r*.259,'dock',10)
            # Each inlet tees off the distributor, offset to put a tangential
            # component into the slurried feed. Each has its own block valve.
            u=x+r*.624
            o.rod((u,sy,inlet),(u,y+sign*.353*r,inlet),r*.239,'fleetcoat',10)
            o.cyl((u,y+sign*1.009*r,inlet),r*.313,.082,'fleetstripe',Y,12)
            o.rod((u,y+sign*1.009*r,inlet),(u,y+sign*1.009*r,inlet+.194),.018,'galv',7)
            o.box((u-.054,y+sign*1.009*r,inlet+.197),(.184,.043,.034),'safetyred',.006)
            for s in sides():
                u=x+s*.87*r
                o.bar((u,y,base-.031),(u,y,base+.633*h),.056,'dock')
                o.box((u,y,base+.576*h),(.105,.143,.058),'fleetstripe')
        # Overflow header drains down the opposite end of the launder.
        o.rod((xs[0]-.137,y,top),(edge-.254,y,top),r*.271,'dock',14)
        o.rod((xs[0]-.086,y,top),(xs[0]-.13,y,top),r*.327,'fleetstripe',12)
        plated_tube(o,[(edge-.293,y,top),(edge-.181,y,top-.019),(edge-.117,y,top-.113),
            (edge-.109,y,base-.105)],r*.268,'dock',12)
        for t in (.208,.76):
            o.cyl((edge-.109,y,base+h*t),r*.347,.047,'oldzinc',Z,12)
    # Slurry riser, pressure header and a separate reject pipe to the sump.
    sx=-edge+.126
    plated_tube(o,[(edge-.068,cy,1.549),(edge-.068,cy,deck-.191),(edge-.189,cy,deck-.038),
                   (0,cy,deck-.038)],.108,'fleetcoat',12)
    o.rod((sx,sy,1.628),(sx,sy,inlet-.125),.109,'fleetcoat',12)
    for z in (2.166,3.67,base+.309):flange(o,(sx,sy,z),.109,Z,'fleetstripe',6)
    plated_tube(o,[(sx,sy,inlet-.166),(sx,sy,inlet-.086),(sx+.061,sy,inlet-.017),
                (sx+.161,sy,inlet),(edge-.239,sy,inlet)],.124,'fleetcoat',14)
    flange(o,(.171,sy,inlet),.121,X,'dock',6)
    o.cyl((edge-.173,sy,inlet),.147,.136,'fleetstripe',X,14)
    # A double-return safety line on the taller plants.
    if tier in (15,16):
        for s in sides():
            y=cy-.719 if rows==1 else cy-.223
            x=s*(edge-.447)
            o.cyl((x,y,base+.61),.053,1.71,'fleetstripe',Z,10)
            o.rod((x,y,base+1.448),(x,y+.399,base+1.448),.053,'fleetstripe',10)
            o.cyl((x,y,base+.571),.099,.187,'gunmetal',Z,12)
            line_loop(o,(x,y-.127,base+.576),.114,.013,'safetyred',Y,14)
            o.cyl((x,y-.065,base+.576),.018,.161,'steel',Y,8)
            for angle in (0,pi/3,pi*2/3):
                u=.11*cos(angle);v=.11*sin(angle)
                o.rod((x-u,y-.127,base+.576-v),(x+u,y-.127,base+.576+v),.008,'safetyred',6)

def classifier(o,kit,w):
    tier=kit['tier']
    if tier in (7,8):splash_house(o,w,tier)
    if tier in (6,12):drive_cover(o,w,tier)
    # Quantity, parallel galleries, launder, barrel radius, casing height.
    options={
        9:(1,1,4.639,.498,1.471),
        10:(2,1,4.947,.405,1.558),
        13:(3,1,4.661,.418,1.372),
        14:(2,1,4.966,.532,2.178),
        15:(3,2,5.013,.381,1.594),
        16:(4,2,5.381,.387,2.106)
    }
    if tier in options:splitter(o,w,tier,*options[tier])
