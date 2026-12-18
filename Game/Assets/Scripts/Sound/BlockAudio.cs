using System;
using System.IO;

namespace Silt
{
    // Inverse of Tools/Web/pcm.mjs. Decode directly into AudioClip's
    // interleaved layout. Each sample stays exact down to the low bit.
    internal static class BlockAudio
    {
        public static float[] Read(byte[] data, out int channels, out int rate)
        {
            int Number(int i) => data[i] | data[i+1]<<8 | data[i+2]<<16 | data[i+3]<<24;
            if(data.Length<16 || Number(0)!=0x42363153) throw new InvalidDataException("Audio header");
            channels=Number(4);
            rate=Number(8);
            int count=Number(12);
            if(channels<1 || channels>2 || count<1 || count%channels!=0 || count>128L*(data.Length-16) ||
                rate<8000 || rate>192000) throw new InvalidDataException("Audio dimensions");
            int cursor=16;
            var samples=new float[count];
            for(int channel=0; channel<channels; channel++)
            {
                int a=0,b=0,c=0;
                for(int start=channel; start<count; start+=128*channels)
                {
                    if(cursor>=data.Length) throw new InvalidDataException("Missing audio block");
                    int block=data[cursor++], order=block>>5, bits=block&31;
                    int frames=Math.Min(128,(count-start+channel)/channels);
                    if(order>3 || bits>16 || (frames*bits+7)/8>data.Length-cursor)
                        throw new InvalidDataException("Audio block size");
                    int mask=(1<<bits)-1, buffered=0, reservoir=0;
                    for(int j=0,i=start; j<frames; j++,i+=channels)
                    {
                        while(buffered<bits)
                        {
                            reservoir|=data[cursor++]<<buffered;
                            buffered+=8;
                        }
                        int value=reservoir&mask;
                        reservoir>>=bits;
                        buffered-=bits;
                        int estimate=order==0?0:order==1?a:order==2?2*a-b:3*a-3*b+c;
                        int diff=(value>>1)^-(value&1);
                        c=b;
                        b=a;
                        a=unchecked((short)(estimate+diff));
                        samples[i]=a*(1/32768f);
                    }
                }
            }
            if(cursor!=data.Length) throw new InvalidDataException("Unexpected audio data");
            return samples;
        }
    }
}
