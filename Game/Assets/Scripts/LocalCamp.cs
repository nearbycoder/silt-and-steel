using UnityEngine;
using System;
using System.Text;

namespace Silt
{
    // Two alternating, versioned saves per career. Write a complete snapshot before retiring
    // the older one. PlayerPrefs uses IndexedDB in a Unity Web player.
    static class LocalCamp
    {
        [Serializable] sealed class Envelope { public long generation; public string data,check; }
        static string Key(int slot,int page) => "gannet.v3."+slot+"."+page;
        const string Prefix="SILT-3-";
        static Operation Unpack(string json)
        {
            var op=JsonUtility.FromJson<Operation>(json);
            op?.RestoreRegister();
            return op;
        }
        public static string Portable(Operation g)
        {
            string data=JsonUtility.ToJson(g);
            return Prefix+Check(data)+"-"+Convert.ToBase64String(Encoding.UTF8.GetBytes(data));
        }
        public static bool Decode(string text,out Operation game)
        {
            game=null;
            if(string.IsNullOrEmpty(text)||text.Length>131072)return false;
            string raw=text.Trim();
            if(!raw.StartsWith(Prefix,StringComparison.Ordinal)||raw.Length<23||raw[15]!='-')return false;
            try
            {
                var data=Encoding.UTF8.GetString(Convert.FromBase64String(raw.Substring(16)));
                if(Check(data)!=raw.Substring(7,8))return false;
                var op=Unpack(data);
                if(!Safety.Valid(op))return false;
                game=op;return true;
            }
            catch(Exception){return false;}
        }
        static string Check(string text)
        {
            uint c=2166136261;
            unchecked { foreach(byte b in Encoding.UTF8.GetBytes(text)) c=(c^b)*16777619; }
            return c.ToString("X8");
        }
        static Envelope Read(int slot,int page)
        {
            var raw=PlayerPrefs.GetString(Key(slot,page),"");
            if(String.IsNullOrEmpty(raw))return null;
            try
            {
                var e=JsonUtility.FromJson<Envelope>(raw);
                if(e==null || String.IsNullOrEmpty(e.data) || e.check!=Check(e.data))return null;
                if(!Safety.Valid(Unpack(e.data)))return null;
                return e;
            }
            catch(Exception e){Debug.LogWarning("Could not read local shift: "+e.Message);return null;}
        }
        static Envelope Latest(int slot)
        {
            var a=Read(slot,0);var b=Read(slot,1);
            return b==null || a!=null && a.generation>b.generation ? a:b;
        }
        public static Operation Load(int slot)
        {
            var e=Latest(slot);
            return e==null?null:Unpack(e.data);
        }
        public static bool Write(int slot,Operation g)
        {
            if(!Safety.Valid(g))return false;
            try
            {
                var e=new Envelope{generation=(Latest(slot)?.generation??0)+1,data=JsonUtility.ToJson(g)};
                e.check=Check(e.data);
                PlayerPrefs.SetString(Key(slot,(int)(e.generation%2)),JsonUtility.ToJson(e));
                if((uint)slot<3)PlayerPrefs.SetInt("activeCamp",slot);
                PlayerPrefs.Save();return true;
            }
            catch(Exception ex){Debug.LogWarning("Local save failed: "+ex.Message);return false;}
        }
        public static void Delete(int slot)
        {
            PlayerPrefs.DeleteKey(Key(slot,0));
            PlayerPrefs.DeleteKey(Key(slot,1));
            PlayerPrefs.Save();
        }
    }
}
