using Silt;
using System.Text;
using System.Security.Cryptography;

// Materialize the canonical interleaved model stream for an exact byte-level
// comparison across versions. The optional second file is the expected stream.
using var file=File.OpenRead(args.Length>0 ? args[0] : "Game/Assets/Resources/Art/Foundry.bytes");
using var input=new BinaryReader(file);
using var raw=new MemoryStream();
using var canonical=new BinaryWriter(raw);
int nodes=0, vertices=0, triangles=0;
string Tag(int count) => Encoding.ASCII.GetString(input.ReadBytes(count));
if(Tag(4)!="SS04") throw new Exception("Expected SS04");
canonical.Write("SS03"u8);
int models=input.ReadInt32();
canonical.Write(models);
void Visit()
{
    string name=Tag(input.ReadByte());
    canonical.Write(name);
    canonical.Write(input.ReadBytes(12));
    int n=input.ReadInt32(),k=input.ReadInt32();
    canonical.Write(n); canonical.Write(k);
    if(n!=0 || k!=0)
    {
        MeshRecord.Read(input,n,k,out byte[] planes,out int[] indices);
        for(int i=0; i<n; ++i)
        {
            for(int component=0;component<3;component++)
            {
                float value=MeshRecord.Coordinate(planes,i+4*n*component,n);
                if(!float.IsFinite(value)) throw new Exception(name+" has a nonfinite position");
                canonical.Write(value);
            }
            for(int p=12; p<20; p++) canonical.Write(planes[i+p*n]);
        }
        foreach(int index in indices) canonical.Write(index);
    }
    vertices+=n; triangles+=k/3; nodes++;
    byte children=input.ReadByte();
    canonical.Write(children);
    for(int i=0;i<children;++i) Visit();
}
for(int model=0; model<models; ++model) Visit();
if(file.Position!=file.Length || models==0 || triangles==0) throw new Exception("Invalid model library");
Console.WriteLine($"{models} models, {nodes} nodes, {vertices} vertices and {triangles} triangles.");
raw.Position=0;
var digest=SHA256.HashData(raw);
Console.WriteLine(Convert.ToHexString(digest));
if(args.Length>1)
{
    using var expected=File.OpenRead(args[1]);
    if(!digest.SequenceEqual(SHA256.HashData(expected))) throw new Exception("Model stream differs");
    Console.WriteLine("All positions, normals, finishes, visibility and topology match.");
}
