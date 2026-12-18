using UnityEngine;
using System.Collections.Generic;
using static UnityEngine.Mathf;

namespace Silt
{
    // Fabric follows the neighbouring bones at the seam. Gloves combine the
    // glove maker's individual Baku joints in one draw. The bind matrices
    // come from the authored rest offsets, so large map positions cannot add
    // error when a new crew member is fitted at a distant camp.
    internal static class Workwear
    {
        static float Ease(float a,float b,float v)=>SmoothStep(0,1,InverseLerp(a,b,v));
        public static void Tailor(ModelBank.Node part)
        {
            if(part.name=="GripL"||part.name=="GripR"){Glove(part);return;}
            foreach(var child in part.children)Tailor(child);
            var mesh=part.mesh;
            if(!mesh)return;
            string next;
            float start,stop,share,bend;
            switch(part.name)
            {
                case "ArmL":case "ArmR":next="Fore"+part.name[3];start=-.122f;stop=.026f;share=.96f;bend=.314f;break;
                case "ForeL":case "ForeR":next=null;start=-.094f;stop=.047f;share=.82f;bend=0;break;
                case "ThighL":case "ThighR":next="Shin"+part.name[5];start=-.123f;stop=.062f;share=.66f;bend=.397f;break;
                case "ShinL":case "ShinR":next="Foot"+part.name[4];start=-.101f;stop=.053f;share=.744f;bend=.404f;break;
                default:return;
            }
            bool boot=part.name=="ShinL" || part.name=="ShinR";
            var pose=new Matrix4x4[next==null?2:3];
            pose[0]=Matrix4x4.identity;
            pose[1]=Matrix4x4.Translate(part.pivot);
            if(next!=null){
                var child=System.Array.Find(part.children,p=>p.name==next);
                pose[2]=Matrix4x4.Translate(-child.pivot);
                part.bend=next;
            }
            var p=mesh.vertices;
            var weights=new BoneWeight[p.Length];
            for(int i=0;i<p.Length;i++)
            {
                float w=Ease(start,stop,p[i].y)*share;
                if(bend!=0&&p[i].y < -bend+(boot?.167f:.096f)){
                    w=boot ? Ease(.167f,.044f,p[i].y+bend)*.93f : Ease(.096f,-.05f,p[i].y+bend)*.69f;
                    weights[i].boneIndex1=2;
                }else weights[i].boneIndex1=1;
                weights[i].weight0=1-w;
                weights[i].weight1=w;
            }
            mesh.bindposes=pose;
            mesh.boneWeights=weights;
            part.cloth=true;
        }

        // All finger links have translation-only bind transforms. Keep the
        // actual joint tree so prop attachment and inspection see the same
        // pivots as they do in the motion file. Order is depth-first below.
        static void Glove(ModelBank.Node palm)
        {
            var pieces=new List<CombineInstance>(15);
            var inverse=new List<Matrix4x4>(15);
            int count=0;
            void Add(ModelBank.Node section,Vector3 at)
            {
                pieces.Add(new CombineInstance{mesh=section.mesh,transform=Matrix4x4.Translate(at)});
                inverse.Add(Matrix4x4.Translate(-at));
                count+=section.mesh.vertexCount;
                section.mesh=null;
                foreach(var child in section.children)Add(child,at+child.pivot);
            }
            Add(palm,Vector3.zero);
            var skin=new Mesh{name=palm.name};
            skin.CombineMeshes(pieces.ToArray(),true,true);
            if(skin.vertexCount!=count)throw new System.InvalidOperationException("Glove assembly order changed");
            var weights=new BoneWeight[count];
            int index=0;
            for(int j=0;j<pieces.Count;j++){
                int end=index+pieces[j].mesh.vertexCount;
                var rigid=new BoneWeight{boneIndex0=j,weight0=1};
                while(index<end)weights[index++]=rigid;
                Object.Destroy(pieces[j].mesh);
            }
            skin.bindposes=inverse.ToArray();
            skin.boneWeights=weights;
            palm.cloth=true;palm.bend="Glove";palm.mesh=skin;
        }
        static Transform[] Fingers(Transform joint)
        {
            var bones=new List<Transform>(15);
            void Add(Transform t){
                bones.Add(t);
                for(int i=0;i<t.childCount;i++)Add(t.GetChild(i));
            }
            Add(joint);
            return bones.ToArray();
        }
        public static void Wear(ModelBank.Node part,Transform joint,Material surface)
        {
            var body=joint.gameObject.AddComponent<SkinnedMeshRenderer>();
            body.sharedMesh=part.mesh;
            body.bones=part.bend=="Glove"?Fingers(joint):part.bend==null?new[]{joint,joint.parent}:
                    new[]{joint,joint.parent,joint.Find(part.bend)};
            body.rootBone=joint;
            body.sharedMaterial=surface;
            body.quality=part.bend=="Glove"?SkinQuality.Bone1:SkinQuality.Bone2;
            var bounds=part.mesh.bounds;
            bounds.Expand(.252f);
            body.localBounds=bounds;
        }
    }
}
