using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using static Silt.Basin;

namespace Silt
{
    public partial class ClaimGame
    {
        readonly Dictionary<string,AudioClip> sounds=new Dictionary<string,AudioClip>();
        static readonly string[] setList={"firstLight","scree","willows"};
        AudioSource music, effects, water, breeze, rain, motor, diesel;
        AudioSource pump,screen,trackbed;
        int voiceCount;
        float betweenTracks, footBeat, birds=9, lastPhase, ambientGain;
        int songIndex=-1;
        readonly System.Random soundRandom=new System.Random(157);
        bool audioStarted,songQueued;

        AudioClip Clip(string key)
        {
            if(!sounds.TryGetValue(key,out var c))sounds[key]=c=ReadSample(key);
            return c;
        }
        static AudioClip ReadSample(string name)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            // Our score generator writes interleaved signed 16-bit RIFF PCM.
            // Upload the complete waveform once, without an AAC loop boundary.
            var raw=Resources.Load<TextAsset>("Audio/"+name+".wav");
            if(!raw)return Resources.Load<AudioClip>("Audio/"+name);
            byte[] bytes=raw.bytes;
            Resources.UnloadAsset(raw);
            var samples=BlockAudio.Read(bytes,out int channels,out int rate);
            var sample=AudioClip.Create(name,samples.Length/channels,channels,rate,false);
            if(!sample.SetData(samples,0))Debug.LogWarning("Could not prepare the "+name+" sound.");
            return sample;
#else
            var sample=Resources.Load<AudioClip>("Audio/"+name);
            if(sample&&sample.loadState==AudioDataLoadState.Unloaded)sample.LoadAudioData();
            return sample;
#endif
        }
        AudioSource Channel(string name,bool loop=false)
        {
            var node=ModelBank.Empty(name,transform);
            var source=node.gameObject.AddComponent<AudioSource>();
            source.playOnAwake=false;source.loop=loop;
            source.spatialBlend=0;source.volume=0;
            if(loop)source.clip=Clip(name);
            return source;
        }
        void SetupSound()
        {
            if(Application.isBatchMode||Flag("-still")!=null||Flag("-film")!=null||Flag("-testPath")!=null)return;
            musicLevel=Clamp01(PlayerPrefs.GetFloat("score",musicLevel));
            effectLevel=Clamp01(PlayerPrefs.GetFloat("sounds",effectLevel));
            music=Channel("Score");
            effects=Channel("Effects");
            water=Channel("current",true);
            breeze=Channel("breeze",true);
            rain=Channel("rain",true);
            motor=Channel("motor",true);
            diesel=Channel("diesel",true);
            pump=Channel("pump",true);
            screen=Channel("screen",true);
            trackbed=Channel("traverse",true);
            effects.volume=effectLevel;
            foreach(string key in new[]{"ui","start","engine","gold","miss","tick","load","grit","scrape",
                "wash","bell","buy","paid","weigh","chirp","folio","unfold","clip","latch","stamp",
                "binder","ratchet","heel","relief","shingle"})Clip(key);
            Clip(setList[0]);
            if(Application.platform!=RuntimePlatform.WebGLPlayer)StartAudio();
        }
        void StartAudio()
        {
            if(audioStarted||!effects)return;
            audioStarted=true;
            PlayNextSong();
        }
        void PlayNextSong()
        {
            songIndex=(songIndex+1)%setList.Length;
            music.clip=Clip(setList[songIndex]);
            songQueued=true;
            betweenTracks=soundRandom.Next(105,237);
        }
        void Effect(string key,float scale=1)
        {
            if(!effects)return;
            voiceCount++;
            StartAudio();
            if(effectLevel<.001f)return;
            float volume=key switch {
                "ui"=>.45f, "wash"=>.34f, "grit"=>.25f, "chirp"=>.24f, "load"=>.57f,
                "folio"=>.33f, "unfold"=>.38f, "clip"=>.29f, "latch"=>.30f, "binder"=>.33f,
                "ratchet"=>.296f,"stamp"=>.411f, "relief"=>.317f, "heel"=>.472f, "shingle"=>.478f,
                "miss"=>.42f, "scrape"=>.45f, "bell"=>.36f, "engine"=>.5f, _=>.68f
            };
            var clip=Clip(key);
            if(clip&&clip.loadState==AudioDataLoadState.Loaded)effects.PlayOneShot(clip,volume*scale);
        }
        // Use the material of the screen being handled. A button with a
        // dedicated action such as banking the receipt supplies its own cue.
        void TouchDesk(System.Action action)
        {
            int mark=voiceCount;
            var before=page;
            action();
            if(mark!=voiceCount)return;
            if(before!=page){Effect("clip",.71f);return;}
            switch(page)
            {
                case Page.Guide:case Page.Slots: Effect("folio");break;
                case Page.Market:Effect(inspection!=null?"latch":tab==1?"clip":"folio",.77f);break;
                case Page.Map:Effect(album||coreLog?"folio":"clip",.82f);break;
                case Page.Crew:Effect("clip");break;
                case Page.Journal:Effect(ledgerTab==2?"clip":"folio");break;
                case Page.Options:Effect("clip",.74f);break;
                default:Effect("ui");break;
            }
        }
        void OpenDesk(Page target)
        {
            switch(target){
                case Page.Map:Effect("unfold");break;
                case Page.Crew:Effect("clip");break;
                case Page.Guide:case Page.Journal:case Page.Slots:Effect("binder");break;
                case Page.Market:case Page.Options:Effect("latch");break;
            }
        }
        void Bed(AudioSource loop,float level,float pitch,float dt)
        {
            if(!loop.clip||loop.clip.loadState!=AudioDataLoadState.Loaded)return;
            float v=level*effectLevel*ambientGain;
            loop.volume=MoveTowards(loop.volume,v,dt*.34f);
            if(loop.volume>.002f&&!loop.isPlaying)loop.Play();
            else if(loop.volume<=.001f&&loop.isPlaying)loop.Stop();
            loop.pitch=MoveTowards(loop.pitch,pitch,dt*1.5f);
        }
        Pit listeningTo;
        float lastHoist;
        int heardSpill,heardBucket;
        bool spilled;
        void AtPlant(float range,bool working,bool field,bool operating,float rev,float dt)
        {
            var tipper=pit.haul;
            var bucket=pit.gravel;
            int gravel=bucket?.Caught??0;
            int stones=tipper?.Touchdowns??0;
            float haul=tipper?.Time??0;
            if(listeningTo!=pit){
                listeningTo=pit;
                lastHoist=haul;heardSpill=stones;heardBucket=gravel;spilled=false;
            }
            float work=working?range:0;
            float drive=game.Riding?rev:0;
            float charge=game.IsDigging&&!game.TakingStock?
                (rams==null?.22f+.78f*Abs(Sin((float)game.Phase*PI*2)):rams.Guiding?1:Clamp01(motion.magnitude+bucketStick.magnitude)):0;
            float pressure=work*charge;
            if(haul>24&&haul<33.35f)pressure=Max(pressure,work*.603f);
            Bed(pump,pressure*.102f,.763f+.398f*charge,dt);
            Bed(screen,game.Plant>=3?work*(.071f+.025f*(float)game.Water):0,
                game.Feed==Feed.Careful?.86f:game.Feed==Feed.Push?1.112f:1,dt);
            Bed(trackbed,drive*(game.Ride<3?.237f:.171f),.61f+drive*.734f,dt);
            if(haul<lastHoist)spilled=false;
            if(working&&field&&range>.005f){
                // A swing wide of the grate produces no steel-on-stone rattle.
                // The first actual crossing of the inlet starts the cascade.
                if(gravel>0&&heardBucket==0){
                    float energy=.64f+.36f*Clamp01(bucket.Payload/1337f);
                    Effect("load",energy*(operating?1:range*.71f));
                }
                if(tipper!=null){
                    float scale=Clamp01(1-Valley.Flat(pos,tipper.Carrier.position)/62);
                    if(stones>heardSpill&&!spilled){Effect("shingle",scale);spilled=true;}
                    if(lastHoist<28.31f&&haul>=28.31f)Effect("relief",scale);
                    if(lastHoist<33.19f&&haul>=33.19f)Effect("heel",scale);
                }
            }
            heardBucket=gravel;heardSpill=stones;lastHoist=haul;
        }
        void Soundscape(float dt)
        {
            if(!audioStarted||!effects)return;
            effects.volume=effectLevel;
            bool field=page==Page.Field&&!title;
            ambientGain=MoveTowards(ambientGain,field?1:title?.66f:.19f,dt*2);
            music.volume=MoveTowards(music.volume,musicLevel*(page==Page.Report?.195f:page==Page.Complete?.639f:title?.47f:.343f),dt*.32f);
            // Web Audio finishes decoding after the gesture that unlocks playback.
            if(songQueued){
                if(music.clip&&music.clip.loadState==AudioDataLoadState.Loaded){
                    music.Play();
                    songQueued=false;
                }
                else if(!music.clip||music.clip.loadState==AudioDataLoadState.Failed)songQueued=false;
            }
            else if(!music.isPlaying && musicLevel>0){
                betweenTracks-=dt;
                if(betweenTracks<=0)PlayNextSong();
            }
            bool operating=title||Operating;
            bool working=(game.AutoWork||game.Hands>0)&&game.Service<=0;
            float rev=Clamp01(Abs(speed)/(float)game.TravelSpeed);
            float near=Clamp01(1-Valley.Flat(pos,pit.center)/75);
            float river=Clamp01(1-Valley.Bank(pos.x,pos.z)/36);
            float hydraulic=working?(rams==null?Sin((float)game.Phase*PI*2)*.087f:rams.Guiding?.11f:0):-.13f;
            float spray=working&&game.HasValve?near*(.054f+.054f*(float)game.Water):0;
            Bed(water,.173f*river+spray,1+spray*.55f,dt);
            Bed(breeze,game.Weather==Sky.Wind?.29f:.129f,1,dt);
            Bed(rain,game.Weather==Sky.Rain?.237f:0,1,dt);
            Bed(motor,game.Riding?.098f+rev*.194f:0,(game.Ride<3?.81f:.55f)+rev*.73f,dt);
            Bed(diesel,game.IsDigging&&working?(game.TakingStock?.106f:operating?.197f:.124f*near):0,
                game.TakingStock?.79f:.96f+hydraulic,dt);
            AtPlant(near,working,field,operating,rev,dt);
            if(field)
            {
                birds-=dt;
                if(birds<=0){
                    if(game.Weather!=Sky.Rain&&!operating)Effect("chirp");
                    birds=soundRandom.Next(17,48);
                }
                float beat=Repeat(gait-.123f,.5f);
                if(moved&&!game.Riding&&!operating&&speed>.34f&&beat<footBeat)
                    Effect(Valley.Bank(pos.x,pos.z)<.8f?"wash":"grit");
                footBeat=beat;
                if(operating&&rams==null&&lastPhase<.147f&&game.Phase>=.147f)Effect("scrape");
                if(OnSite&&game.AutoWork&&working&&game.Tool>0&&!game.IsDigging){
                    if(lastPhase<.17f&&game.Phase>=.17f)Effect("scrape",.362f);
                    if(lastPhase<.716f&&game.Phase>=.716f)Effect("grit",.738f);
                }
                lastPhase=(float)game.Phase;
            }
        }
    }
}
