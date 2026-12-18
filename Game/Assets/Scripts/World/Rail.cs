using UnityEngine;
using static UnityEngine.Mathf;

namespace Silt
{
    // Evaluated in Anomaly Baku. Positions are local to the subject in metres.
    [System.Serializable] public class Rail
    {
        public string name;
        public int start, frames;
        public float[] path,alpha;
        public void Pose(float f,out Vector3 eye,out Vector3 aim,out float field)
        {
            f=Clamp(f,0,frames);
            int n=FloorToInt(f);
            int a=n*7,b=Min(n+1,frames)*7;
            float Read(int i)=>LerpUnclamped(path[a+i],path[b+i],f-n);
            eye=new Vector3(Read(0),Read(1),Read(2));
            aim=new Vector3(Read(3),Read(4),Read(5));
            field=Read(6);
        }
    }
}
