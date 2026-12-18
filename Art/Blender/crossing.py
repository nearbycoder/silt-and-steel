"""A single lane resource road crossing. The riding surface is local Z=0,
and the bridge runs along +Y. Each abutment lands just outside the bank.
"""
PALETTE.update(tie='70543c',joint='4e463d',pitched='867058',creosote='533f2e',
               spanred='764132',rustplate='6e4837',markers='dcad47',block='888378')
def trestle():
    o=Part('Trestle')
    # Rolled girders, splice plates, web stiffeners and alternating cross frames.
    for x in (-2.134,-.711,.711,2.134):
        front(o,x,0,-.647,.061,43.925,.727,'rustplate')
        for v in (-.981,-.311):front(o,x,0,v,.364,43.972,.064,'spanred')
        for j in range(17):
            y=j*2.693-21.544
            front(o,x,y,-.64,.344,.043,.67,'spanred')
            if j%4==0:
                for s in sides():
                    front(o,x+s*.061,y,-.641,.094,.486,.47,'rustplate')
                    for a in (-.161,.163):
                        for h in (-.822,-.663,-.48):o.cyl((x+s*.12,y+a,h),.032,.036,'steel',X,6)
    for y in range(-20,21,5):
        front(o,0,y,-.394,4.565,.153,.163,'spanred')
        for s in sides():
            for x in (0,1.423):
                o.bar((s*x,y,-.923),(s*(x+1.361),y,-.391),.079,'plate')
                o.bar((s*x,y+.084,-.396),(s*(x+1.361),y+.084,-.923),.067,'steel')
    # The planks span transversely. Replaceable longitudinal runners cover
    # the wheel paths, with butt joints offset on successive planks.
    n=181
    for j in range(n):
        step=44/n
        y=-22+(j+.5)*step
        shade=random.choice(('tie','joint','larch','pitched','hemlock','weatherboard'))
        front(o,0,y,-.164,5.291+R(-.043,.043),step-.009,.216,shade)
        if j%4==1:
            for x in (-2.128,2.128):o.cyl((x,y,-.057),.024,.017,'plate',Z,7)
    for s in sides():
        for j in range(5):
            x=s*(.566+j*.226)
            start=-21.982
            while start<21.9:
                end=min(21.984,start+R(3.147,5.827))
                if 21.983-end<1.458:end=21.984
                col=random.choice(('weatherboard','pitchwood','larch')) if j in (0,4) else random.choice(('joint','tie','creosote'))
                front(o,x,(start+end)/2,-.027,.22,end-start-.008,.053,col)
                for y in (start+.092,end-.121):o.cyl((x,y,.001),.013,.013,'plate',Z,6)
                start=end
        # Sill beam and steel rail. Bolt heads and reflectors face traffic.
        front(o,s*2.447,0,.122,.257,43.873,.312,'creosote',.012)
        front(o,s*2.487,0,.966,.146,43.889,.146,'alloy',.009)
        front(o,s*2.461,0,.636,.086,43.911,.106,'steel')
        for j in range(23):
            y=-21.669+1.97*j
            front(o,s*2.504,y,.478,.144,.151,1.109,'rustplate')
            front(o,s*2.501,y,.138,.157,.305,.26,'plate')
            for v in (-.108,.108):o.cyl((s*2.409,y+v,.145),.024,.045,'zinc',X,6)
            for z in (.636,.967):o.cyl((s*2.401,y,z),.022,.059,'plate',X,6)
            if j%3==0:
                front(o,s*2.434,y,.812,.113,.143,.147,'seal')
                for t in sides():
                    front(o,s*2.434,y+t*.079,.812,.102,.029,.123,'markers')
        for y in (-21.49,21.49):
            front(o,s*2.504,y,1.13,.133,.093,1.96,'alloy')
            front(o,s*2.504,y,1.606,.341,.102,.971,'blacksteel',.012)
            for t in sides():
                for j in range(4):
                    o.box((s*2.504,y+t*.061,1.255+j*.224),(.363,.032,.107),'markers',0,(0,s*31,0))
                for h in (1.178,2.04):
                    o.cyl((s*2.504,y+t*.082,h),.023,.015,'zinc',Y,6)
    # Concrete abutments, return wings and paired timber bents in the channel.
    for s in sides():
        y=s*21.653
        front(o,0,y,-2.593,5.727,.796,3.215,'block',.031)
        front(o,0,y,-1.097,5.856,.946,.225,'ballast',.019)
        for t in sides():
            front(o,t*2.704,s*22.59,-1.469,.338,2.792,2.841,'block',.018)
            for k in range(4):
                front(o,t*2.82,s*(22.12+k*.594),.248,.162,.174,1.621,'stud')
            front(o,t*2.79,s*23,.791,.159,2.714,.281,'alloy')
        y=s*8.783
        for x in (-2.12,-.71,.71,2.12):
            o.cyl((x,y,-3.001),.233,4.117,'creosote',Z,12,tip=.188)
            for z in (-1.781,-1.439):o.cyl((x,y,z),.223,.136,'plate',Z,12)
        front(o,0,y,-1.214,5.294,.614,.431,'tie')
        for t in sides():
            o.bar((-2.134,y+t*.259,-3.729),(2.134,y+t*.259,-1.33),.178,'pitchwood')
            o.bar((2.134,y+t*.349,-3.729),(-2.134,y+t*.349,-1.33),.145,'creosote')
    for s in sides():
        front(o,0,s*21.841,-.021,4.658,.298,.037,'worn')
        for x in range(-10,11):o.cyl((x*.221,s*21.839,.003),.015,.014,'zinc',Z,6)
        for x in (-1.818,1.818):
            front(o,x,s*21.841,-.002,.123,.301,.025,'markers')
trestle()
