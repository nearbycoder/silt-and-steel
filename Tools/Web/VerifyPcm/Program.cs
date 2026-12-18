using Silt;

long checkedSamples=0;
foreach (string file in Directory.EnumerateFiles(args[0],"*.wav"))
{
    byte[] wave=File.ReadAllBytes(file);
    byte[] packed=File.ReadAllBytes(file+".bytes");
    float[] samples=BlockAudio.Read(packed,out int channels,out int rate);
    if (channels!=BitConverter.ToInt16(wave,22) || rate!=BitConverter.ToInt32(wave,24) ||
        samples.Length*2+44!=wave.Length) throw new InvalidDataException(file);
    for (int i=0;i<samples.Length;i++)
        if(samples[i]*32768!=BitConverter.ToInt16(wave,44+2*i))
            throw new InvalidDataException($"{file} sample {i}");
    checkedSamples+=samples.Length;
    try
    {
        BlockAudio.Read(packed[..^1],out _,out _);
        throw new Exception("Accepted a truncated sound");
    }
    catch (InvalidDataException) { }
}
if(checkedSamples==0)throw new Exception("No samples");
Console.WriteLine($"All {checkedSamples:N0} PCM samples match.");
