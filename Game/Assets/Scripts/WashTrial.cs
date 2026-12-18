#if SILT_QA
using System;
using UnityEngine;
using static UnityEngine.Mathf;
namespace Silt
{
    public partial class ClaimGame
    {
        // Also sample between the Baku knots. A perfect contact on the DCC
        // timeline can still slip halfway through a two-axis interpolation.
        void GripTest()
        {
            var palm=new[]{miner["GripL"],miner["GripR"]};
            var wrist=new[]{miner["ForeL"],miner["ForeR"]};
            var pan=miner["Pan"];int tests=0;
            var origin=miner.root.position;miner.root.position=Vector3.zero;
            float error=0,angle=0,hinge=0;
            for(int n=0;n<palm.Length;n++){
                var glove=palm[n].GetComponent<SkinnedMeshRenderer>();
                Expect(glove&&glove.bones.Length==15&&glove.sharedMesh.bindposeCount==15,"articulated glove");
            }
            void Sample()
            {
                for(int n=0;n<2;n++){
                    int side=n==0?-1:1;
                    var point=pan.InverseTransformPoint(palm[n].position);
                    var aim=new Vector3(side*.219f,.026f,-.012f);
                    var pose=Quaternion.AngleAxis(-side*24,Vector3.forward)*Quaternion.AngleAxis(-23,Vector3.right);
                    angle=Max(angle,Quaternion.Angle(pan.rotation*pose,palm[n].rotation));
                    error=Max(error,(point-aim).magnitude);
                    var cuff=wrist[n].TransformPoint(0,-.256f,.006f);
                    hinge=Max(hinge,(palm[n].TransformPoint(0,.07f,0)-cuff).magnitude);
                    tests++;
                }
            }
            for(int p=0;p<=384;p++){miner.Play("pan",p/384f);Sample();}
            for(int y=-16;y<=16;y++)for(int x=-16;x<=16;x++){
                miner.HoldPan(new Vector2(x/16f,y/16f));Sample();
            }
            miner.root.position=origin;miner.Play("rest",0);
            Debug.Log($"[Grip] {tests} samples. Worst contact {error*1000:F3} mm, wrist {hinge*1000:F3} mm, tilt {angle:F3} degrees.");
            Expect(error<.002&&hinge<.0015&&angle<1,"grip follows pan");
        }
        void WashTest()
        {
            // Assisted, alternating keyboard strokes, drag across the bowl
            // and deliberately excessive tilt use the same fixed time step.
            GripTest();
            HandTest();
            var old=miner.root.rotation;
            float careful=0,loss=0;
            for(int kind=0;kind<4;kind++)for(int cycle=0;cycle<6;cycle++)
            {
                miner.root.rotation=Quaternion.Euler(0,cycle*61,0);
                var op=new Operation{AutoWork=true,TotalCycles=cycle};
                var controller=new HandWash(panCharge,op);
                int stage=-1;
                for(int i=0;i<660;i++)
                {
                    float t=i*Step;
                    int s=controller.Stage;
                    if(s==2&&(kind!=3||t>=2.65f+cycle*.51f))break;
                    Vector2 wrist=Vector2.zero;
                    if(kind==0)
                    {
                        if(s!=stage){controller.Act();stage=s;}
                    }
                    else if(s==0)
                    {
                        wrist=kind==1?new Vector2(Sign(Sin(5.77f*t)),0):new Vector2(.88f*Sin(6*t),.089f*Cos(7.5f*t));
                    }
                    else wrist=kind==1?new Vector2(0,.718f):new Vector2(.22f*Cos(6.16f*t),kind==3?.818f+cycle*.035f:.662f);
                    op.Advance(Step,true,1,true);
                    controller.Step(wrist,Step);
                }
                Debug.Log($"[Sieve] mode {kind} run {cycle} time {controller.Seconds:F2} stirred {controller.Stirred:P1} cleared {controller.Washed:P1} kept {controller.Kept:P1}");
                Expect(controller.Stage==2,"manual rinse did not clear");
                if(kind!=3)
                {
                    Expect(controller.Kept>.82f,"normal wash too harsh");
                    careful+=controller.Kept;
                }
                else loss+=1-controller.Kept;
                Expect(controller.Act()&&op.Cycles==1&&op.Money==0&&op.Daily[0]==op.Gold,"wash accounting");
                Expect(!controller.Act()&&op.Cycles==1&&op.Settle()==null,"duplicate manual wash");
                if(kind!=3)Expect(op.Gold>0,"empty wash");
                for(int f=0;f<64;f++)controller.Step(Vector2.zero,Step);
                Expect(controller.Stage==0&&controller.Kept==1&&controller.Washed==0,"fresh charge");
            }
            miner.root.rotation=old;
            Debug.Log($"[Sieve] Careful recovery {careful/18:P2}, overpour loss {loss/6:P2}");
            Expect(loss/6>.19f&&careful/18>.9f,"no consequence for tipping past lip");
            Debug.Log("[Trial] PASS 24 hand washes including automatic assistance and spills");
        }
    }
}
#endif
