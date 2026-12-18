using System;
using System.IO;

namespace Silt
{
    // SS04 stores equal-significance bytes of adjacent vertices together.
    // Delta coding helps the player compressor find repeated edges without
    // quantizing positions or changing a single normal, colour or weld.
    internal static class MeshRecord
    {
        public static void Read(BinaryReader input, int n, int k, out byte[] planes, out int[] indices)
        {
            if(n<=0 || n>1000000 || k<=0 || k>6000000 || k%3!=0)
                throw new InvalidDataException("Invalid mesh size");
            planes=input.ReadBytes(n*20);
            if(planes.Length!=n*20) throw new EndOfStreamException();
            for(int start=0; start<planes.Length; start+=n)
            {
                byte last=0;
                for(int p=start,end=start+n; p<end; ++p)
                    planes[p]=last=unchecked((byte)(planes[p]+last));
            }
            indices=new int[k];
            int previous=0;
            for(int i=0; i<k; i++)
            {
                // A 21-bit signed change spans the whole allowed mesh.
                int value=input.ReadByte();
                if((value&128)!=0) value=(value&127)|(input.ReadByte()<<7);
                if((value&16384)!=0) value=(value&16383)|(input.ReadByte()<<14);
                previous+=(value>>1)^-(value&1);
                if((uint)previous>=(uint)n) throw new InvalidDataException("Invalid triangle");
                indices[i]=previous;
            }
        }
        public static float Coordinate(byte[] data,int p,int n) =>
            BitConverter.Int32BitsToSingle(data[p]|data[p+n]<<8|data[p+2*n]<<16|data[p+3*n]<<24);
    }
}
