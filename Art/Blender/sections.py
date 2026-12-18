"""Joints, bedding planes and talus for the cut walls, in metres.

Viewed from +Y. The lower foot extends below the surveyed slope so the
spalled face stays buried, even when the rock is set across a sharp bench.
Each macro block has a bedding normal, two sets of extension joints and a
separate strike for the oxidised fissures.
"""
PALETTE.update(
    slatecut='535253',musco='655f58',umber='746456',dike='524e47',pitface='827360',
    hornfels='565954',calcite='9b9282',gneisscut='656565',lime='8e8678',
    schist='424646',riverstone='827b72',rustscale='765640',froststone='858983',
    washout='5c574f',wedge='504b46',freshrock='737578',contact='554f4a')
random.seed(231084)

def fault(o,at,dims,lean,col,amount=1):
    # Consecutive rings share a system of oblique parting lines. A stratum
    # is cut by both joint families and only then displaced by weathering.
    origin=V(at)
    half=V(dims)*.5
    basis=Euler(tuple(rad(v) for v in lean)).to_matrix()
    seed=V((R(0,12),R(0,12),R(0,12)))
    drift=R(.183,.414)
    leanx,leany=R(-.24,.24),R(-.21,.23)
    t=R(-.48,.41)
    dip=R(-.35,.31)
    bias=R(-.26,.24)
    n=23
    chamfer=R(.174,.51)
    jointTilt=R(-.576,.419)
    shoulder=R(.169,.322)
    beams=[]
    for j in range(n):
        a=2*pi*(j+.27+R(-.12,.12))/n
        x,y=cos(a),sin(a)
        # Intersection with an uneven hexagonal column and its chamfers.
        p=max(abs(x),abs(y)*1.014,abs(.811*x+.521*y)*1.176,abs(.694*x-.772*y)*1.092)
        beams.append((x/p,y/p))
    r=[]
    levels=[-1,-.841,-.673,-.438,-.226,-.17,.086,.308,.411,.591,.789,.914,1]
    for layer,z in enumerate(levels):
        ring=[]
        for j,(x,y) in enumerate(beams):
            u=z if layer in (0,len(levels)-1) else z+.035*sin(j*1.41+3.974*z)
            local=V((x+.09*leany*u,y,u))
            h=geology.noise_vector(local*1.29+seed,noise_basis='PERLIN_ORIGINAL')
            tiny=geology.noise_vector(local*5.089+seed,noise_basis='PERLIN_ORIGINAL')
            joint=abs(u+dip*x+bias*y+.094*h.x-t)
            split=abs(x+drift*u+.093*h.y-.31)
            fracture=.167*max(0,1-4.56*joint)**2+.113*max(0,1-5.616*split)**1.5
            # A missing corner on one side and an off-axis undercut make
            # separate fracture surfaces rather than parallel flutes.
            broken=max(0,x*.472+y*.373+u*.621+jointTilt*.34-.671)
            crack=max(0,1-abs((x-t)*.73+(u-.08)*.26+y*.119+tiny.x*.071)*3.17)
            cap=max(0,u-.622+jointTilt*x*.139)*(1+.65*h.y)
            edge=abs(x+leanx*u+sin(y+seed.x)*.139)
            k=1-amount*(.33*max(0,edge-.7)+.59*cap+.627*max(0,-u-.8)+fracture+
                        chamfer*broken+crack**2*shoulder)
            a=x*k+leanx*u+.149*h.x+.061*tiny.z
            b=y*k+leany*u+.173*h.y+.081*tiny.x
            c=u+.163*h.z+.079*tiny.y+.15*x+.314*jointTilt*y-.234*broken
            ring.append(origin+basis@V((half.x*a,half.y*b,half.z*c)))
        r.append(ring)
    o.loops(r,col,False)
    o.poly(r[0][::-1],col,origin)
    # The top is cut into two irregular planes with a chipped edge.
    center=origin+basis@V((half.x*leanx,half.y*leany,half.z*1.067))
    for j in range(n):
        a,b=r[-1][j],r[-1][(j+1)%n]
        o.poly((a,b,center),col,origin)

def debris(o,colour,count,spread,base):
    for k in range(count):
        size=R(.061,.354) if k%3 else R(.283,.641)
        erratic(o,(R(-spread,spread),R(-.59,.734),base+R(-.108,.104)),
                size,R(.36,.973)*size,R(-.78,-.16),R(.524,1.06),random.choice(colour),k,True)

# A bench has a resistant ledge and a recessed seam below it. Successive
# pieces overlap in the hill, opening small shadow gaps on the broken face.
for order in range(8):
    bluff=Part('Bluff'+str(order))
    if order in (0,1,2):
        tones=[['hornfels','musco','contact','slatecut'],['pitface','umber','wedge','rustscale'],
               ['calcite','lime','riverstone','washout']][order]
        roll=[-7,12,4][order]
        z=-2.64
        for j in range(6):
            height=R(.453,1.216) if j!=4 else .33
            parts=random.choice([1,2,3]) if j>0 else 1
            x0=-2.38+R(-.122,.19)
            for k in range(parts):
                x1=-2.38+4.76*(k+1)/parts+R(-.253,.31)
                mx=.5*(x0+x1)
                fault(bluff,(mx,R(-.25,.23)-.136*z,z+.48*height-mx*math.tan(rad(roll))),
                      (x1-x0+.234,R(1.55,2.431),height*1.194),
                      (R(-6,6),roll+R(-2.6,3.1),R(-12,10)),random.choice(tones))
                x0=x1
            z+=height
        debris(bluff,tones,6,2.2,-.85)
    elif order in (3,4,5):
        tones=[['schist','slatecut','hornfels','freshrock'],['gneisscut','freshrock','froststone','hornfels'],
               ['umber','dike','wedge','pitface']][order-3]
        dip=[-14,7,23][order-3]
        count=5 if order!=4 else 4
        for j in range(count):
            x=-2.18+(j+R(.271,.758))*4.37/count
            length=R(3.37,6.83)
            fault(bluff,(x,R(-.541,.334),-.63+R(-.432,.61)),(R(5.74,10.41)/count,R(1.907,3.17),length),
                  (R(4,24),dip+R(-15.33,14.17),R(-31,24)),random.choice(tones))
            if j%2==1 or order==3:
                fault(bluff,(x-.243,.956,R(-1.36,-.39)),(R(.896,1.63),1.46,R(1.195,3.617)),
                      (R(7,41),dip+R(-36,26),R(-32,27)),random.choice(tones))
        for j in range(7):
            erratic(bluff,(R(-1.89,1.89),R(.449,1.16),R(-.926,.388)),
                    R(.263,.863),R(.292,.784),R(-.46,.49),R(.636,1.29),random.choice(tones),0,True)
        debris(bluff,tones,7,2.39,-1.25)
    else:
        tones=['washout','dike','freshrock','musco'] if order==6 else ['hornfels','lime','wedge','pitface']
        # A solitary weathered tor and an exfoliation stack.
        for j in range(6):
            x=R(-1.33,1.276)
            fault(bluff,(x,R(-.59,.31),R(-1.471,.613)),
                  (R(1.349,2.431),R(1.37,2.61),R(2.21,3.96)),
                  (R(-22,21),R(-37,19),R(-28,21)),random.choice(tones))
        debris(bluff,tones,13,2.08,-.66)
for order in range(6):
    scree=Part('Talus'+str(order))
    tones=[['wedge','contact','slatecut','gneisscut'],
           ['pitface','umber','dike','rustscale'],['hornfels','lime','calcite','riverstone'],
           ['musco','hornfels','schist','dike'],['froststone','gneisscut','freshrock','slatecut'],
           ['washout','riverstone','umber','musco']][order]
    for k in range(12):
        r=R(.064,.243) if k%3 else R(.141,.328)
        erratic(scree,(R(-1.7,1.7),R(-.571,.683),-.048+r*.151),
                r,R(.5,.906)*r,R(-.644,.36),R(.643,1.043),random.choice(tones),k,True)
