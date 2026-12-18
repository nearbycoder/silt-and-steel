using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using Random = System.Random;

namespace Silt
{
    // The coarse fraction is a bounded set of angular rigid bodies. The bucket is an
    // open compound collider, driven from the exact same Baku pivot as the render mesh.
    // A stone is only credited once it is actually inside the receiving bin.
    public sealed class Gravel
    {
        sealed class Piece
        {
            public Rigidbody body;
            public MeshCollider shape;
            public bool packed;
            public float age, diameter, mass;
            public int batch;
            public bool credited;
        }
        readonly Random rng = new Random(41289);
        readonly ModelBank bank;
        readonly Transform root, hinge, bin;
        readonly Rigidbody bucket;
        readonly Vector3 seam;
        readonly Quaternion slope;
        readonly PhysicsMaterial stone, steel;
        readonly Piece[] pool;
        readonly Fines fines;
        readonly float width, scale;
        readonly int across, rows, depth;
        int next, batch;
        float received, loaded, previous;
        bool filled;
        public int Caught {get; private set;}
        public int Count {get; private set;}
        public float Payload => loaded>0?loaded+fines.Payload:0;
        public float Coarse=>loaded>0?Clamp01(received/loaded):0;
        public float Sand=>fines.Yield;
        public float Yield => loaded>0?Clamp01((received+fines.Payload*fines.Yield)/Payload):0;
        public int CurrentInBucket
        {
            get
            {
                int inside = 0;
                foreach(var p in pool)
                {
                    if (p.batch != batch || !p.body.gameObject.activeSelf) continue;
                    var local=hinge.InverseTransformPoint(p.body.position);
                    if (Abs(local.x)<width*.52f && local.z> -1.3f && local.z<.67f && local.y> -1.1f && local.y<.25f) inside++;
                }
                return inside;
            }
        }

        public Gravel(ModelBank bank, Transform parent, Transform pivot, Transform hopper, float width,
                      bool mobile, float rigScale, Vector3 contact, Quaternion attack)
        {
            this.bank=bank;seam=contact;slope=attack;
            root=ModelBank.Empty("Gravity circuit",parent);
            hinge=pivot; bin=hopper; this.width=width; scale=rigScale;
            stone=new PhysicsMaterial("River quartz") { bounciness=.11f, dynamicFriction=.54f, staticFriction=.68f };
            steel=new PhysicsMaterial("Wear steel") { bounciness=.035f, dynamicFriction=.34f, staticFriction=.47f };
            bucket=ModelBank.Empty("Dipper",root).gameObject.AddComponent<Rigidbody>();
            bucket.isKinematic=true;
            bucket.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;
            bucket.transform.SetPositionAndRotation(hinge.position,hinge.rotation);
            bucket.transform.localScale=Vector3.one*scale;
            Wall(bucket.transform,new Vector3(0,-.956f,-.515f),new Vector3(width+.05f,.11f,1.268f));
            Wall(bucket.transform,new Vector3(0,-.81f,.268f),new Vector3(width,.114f,.556f),-36);
            Wall(bucket.transform,new Vector3(0,-.374f,.489f),new Vector3(width,.806f,.136f),-8);
            for(int side=-1;side<=1;side+=2)
            {
                Wall(bucket.transform,new Vector3(side*width*.5f,-.55f,-.039f),new Vector3(.085f,.815f,1.115f));
                Wall(bucket.transform,new Vector3(side*width*.5f,-.762f,-.763f),new Vector3(.088f,.383f,.625f));
                Wall(bin,new Vector3(side*1.373f,1.595f,0),new Vector3(.164f,1.786f,2.949f));
                Wall(bin,new Vector3(0,1.661f,side*1.363f),new Vector3(2.85f,1.71f,.161f));
            }
            Wall(bin,new Vector3(0,1.73f,0),new Vector3(2.78f,.1f,2.76f));
            Wall(root,new Vector3(0,-.39f,0),new Vector3(43,.624f,43));
            across=mobile?4:width>1.85f?6:5; rows=mobile?3:4; depth=2;
            pool=new Piece[across*rows*depth*2];
            fines=new Fines(bank,root,hinge,bin,width,scale,mobile);
            for(int i=0;i<pool.Length;i++)pool[i]=Stone(i);
            Prepare(false);
        }
        void Wall(Transform parent,Vector3 at,Vector3 extent,float pitch=0)
        {
            var t=ModelBank.Empty("Wear plate",parent);
            t.localPosition=at; t.localRotation=Quaternion.Euler(pitch,0,0);
            var box=t.gameObject.AddComponent<BoxCollider>();
            box.size=extent;box.sharedMaterial=steel;
        }
        Piece Stone(int index)
        {
            var rock=bank.Place("Stone"+index%7,root,Vector3.zero,0,1,index%2==0);
            var col=rock.gameObject.AddComponent<MeshCollider>();
            col.sharedMesh=bank.MeshOf(rock.name);
            col.convex=true; col.sharedMaterial=stone;
            var body=rock.gameObject.AddComponent<Rigidbody>();
            body.interpolation=RigidbodyInterpolation.None;
            body.collisionDetectionMode=CollisionDetectionMode.ContinuousSpeculative;
            body.solverIterations=9;
            body.solverVelocityIterations=3;
            body.maxDepenetrationVelocity=2.7f;
            body.angularDamping=.31f;
            rock.gameObject.SetActive(false);
            return new Piece{body=body,shape=col,batch=-1};
        }

        // The next slice of gravel is visible in the bank before the cutting edge arrives.
        // Loosening the slice changes only its constraints. It neither snaps into the bucket
        // nor inherits the speed of the dipper. After release every piece is simulated.
        void Prepare(bool direct)
        {
            Vector3 start=direct?hinge.position:seam;
            Quaternion rotation=direct?hinge.rotation:slope;
            fines.Pack(start,rotation);
            float step=Min(.268f,(width-.105f)/across);
            float length=1.028f/rows;
            for(int layer=0;layer<depth;layer++)
                for(int row=0;row<rows;row++)
                    for(int col=0;col<across;col++)
                    {
                        Piece p=pool[next++%pool.Length];
                        p.batch=batch+1; p.credited=false; p.age=0; p.packed=true;
                        p.diameter=Min(step,length)*(.531f+.409f*(float)rng.NextDouble())*scale;
                        p.mass=2650*.41f*Pow(p.diameter,3);
                        Rigidbody body=p.body;
                        body.gameObject.SetActive(false);
                        p.shape.enabled=false;body.isKinematic=true;
                        body.transform.localScale=Vector3.one*p.diameter;
                        float x=(col-(across-1)*.5f)*step+.019f*layer+.061f*((float)rng.NextDouble()-.5f);
                        float y=-.677f+layer*.264f+.081f*((float)rng.NextDouble()-.5f);
                        float z=-.92f+length*row+.09f*layer+.075f*((float)rng.NextDouble()-.5f);
                        var at=start+rotation*(new Vector3(x,y,z)*scale);
                        body.transform.SetPositionAndRotation(at,rotation*Quaternion.Euler(rng.Next(90),rng.Next(180),rng.Next(180)));
                        body.mass=p.mass;
                        body.gameObject.SetActive(true);
                    }
        }
        void Load()
        {
            batch++;
            received=loaded=Count=Caught=0;
            foreach(var p in pool)
            {
                if(!p.packed || p.batch!=batch)continue;
                p.packed=false;p.shape.enabled=true;
                p.body.isKinematic=false;
                p.body.linearVelocity=Vector3.zero;
                p.body.angularVelocity=new Vector3(.1f,0,.14f);
                p.body.WakeUp();
                loaded+=p.mass;Count++;
            }
            fines.Loosen();filled=true;
        }
        public void ResetControls(bool direct=false)
        {
            foreach(var p in pool){p.body.gameObject.SetActive(false);p.packed=false;}
            loaded=received=0; Count=Caught=0;filled=false;previous=0;
            bucket.position=hinge.position;bucket.rotation=hinge.rotation;
            Prepare(direct);
        }
        public void Gather(){if(!filled)Load();}
        public void Tick(float phase,float dt,bool manual=false)
        {
            if(!manual && phase+.001f<previous && filled){filled=false;loaded=received=Count=Caught=0;Prepare(false);}
            if(!manual && phase>=.164f && phase<.32f && !filled) Load();
            previous=phase;
            bucket.MovePosition(hinge.position);
            bucket.MoveRotation(hinge.rotation);
            fines.Step(dt);
            foreach(var p in pool)
            {
                if(p.packed||!p.body.gameObject.activeSelf) continue;
                p.age+=dt;
                var local=bin.InverseTransformPoint(p.body.position);
                if(!p.credited && p.batch==batch && Abs(local.x)<1.31f && Abs(local.z)<1.31f && local.y<2.39f && local.y>1.57f)
                {
                    p.credited=true; received+=p.mass; Caught++;
                }
                if((!manual&&p.age>8) || p.credited&&phase>.902f || p.body.position.y<root.position.y-1.5f)
                     p.body.gameObject.SetActive(false);
            }
        }
        public void Render()=>fines.Render();
#if SILT_QA
        public string Readout()
        {
            var mean=Vector3.zero;
            int n=0;
            foreach(var p in pool)if(p.batch==batch&&p.body.gameObject.activeSelf){n++;mean+=bin.InverseTransformPoint(p.body.position);}
            return $"pivot={bin.InverseTransformPoint(hinge.position)} in={CurrentInBucket} centroid={mean/Max(1,n)} hit={Caught} {fines.Readout()}";
        }
#endif
        public void Clear()
        {
            fines.Clear();
            UnityEngine.Object.Destroy(stone);
            UnityEngine.Object.Destroy(steel);
            UnityEngine.Object.Destroy(root.gameObject);
        }
    }
}
