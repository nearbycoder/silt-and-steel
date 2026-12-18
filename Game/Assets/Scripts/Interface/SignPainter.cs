using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using static UnityEngine.Mathf;
using static Silt.Basin;

namespace Silt
{
    public partial class ClaimGame
    {
        static Color Paint(int c,float a=1)=>new Color((c>>16)/255f,(c>>8&255)/255f,(c&255)/255f,a);
        static Color A(Color c,float alpha) => new Color(c.r,c.g,c.b,alpha);
        static readonly Color coal=Paint(0x121614),ink=Paint(0x1a1e1c,.96f), dark=Paint(0x232925),slate=Paint(0x343a34),
            cutline=Paint(0xa49d86,.26f),sand=Paint(0xf7eed9),gray=Paint(0xc3c3af),dim=Paint(0xabae9d), yellow=Paint(0xf5b43f),
            green=Paint(0xaacb95),orange=Paint(0xef9261),shade=Paint(0x161a18,.89f),clear=Color.clear;
        readonly Dictionary<string,Texture2D> signs=new Dictionary<string,Texture2D>();
        Font regular,bold,displayFont,compressed,compact;
        Texture2D fade,fadeDown,fadeTop,atlas;
        GUIStyle label;
        void SetupSigns()
        {
            LoadPress();
            displayFont=block;
            foreach(var t in Resources.LoadAll<Texture2D>("Signs"))signs[t.name]=t;
            fade=new Texture2D(256,1,TextureFormat.RGBA32,false);
            fadeDown=new Texture2D(1,256,TextureFormat.RGBA32,false);
            fadeTop=new Texture2D(1,256,TextureFormat.RGBA32,false);
            for(int i=0;i<256;i++)
            {
                float v=1-i/255f;
                fade.SetPixel(i,0,A(Color.white,SmoothStep(0,1,v)));
                fadeDown.SetPixel(0,i,A(Color.white,v*v));
                fadeTop.SetPixel(0,255-i,A(Color.white,v*v));
            }
            fade.Apply();fade.wrapMode=TextureWrapMode.Clamp;
            fadeDown.Apply();fadeDown.wrapMode=TextureWrapMode.Clamp;
            fadeTop.Apply();fadeTop.wrapMode=TextureWrapMode.Clamp;
            pinnedSticks=PlayerPrefs.GetInt("sticks",0)!=0;
            touch=pinnedSticks||Application.isMobilePlatform;Layout();
        }
        static string N(double value,string fmt="N0")=>value.ToString(fmt,CultureInfo.InvariantCulture);
        static string Cash(double n) => "$"+N(n,n<100?"N2":"N0");
        static string MoneyExact(double n) => "$"+N(n,"N2");
        static string Short(double n) => n>=1000000 ? N(n/1e6,"0.##")+"M" : n>=10000 ? N(n/1000,"0.#")+"k" : N(n);
        static string Volume(double n) => n < .9995 ? N(n*1000,"0.#")+" L" : N(n,"#,##0.##")+" m³";
        static string Mass(double n) => n>=1000 ? N(n/1000,"#,##0.00")+" kg" : N(n,"0.00")+" g";
        static string Percent(double n)=>N(100*n)+"%";
        static string Meters(float m)=>m>1000?(m/1000).ToString("0.00")+" km":CeilToInt(m)+" m";
        Rect R(float x,float y,float w,float h)=>new Rect(x,y,w,h);
        Rect Pixel(Rect r)=>new Rect(Round(left+r.x*screenScale),Round(top+r.y*screenScale),Round(r.width*screenScale),Round(r.height*screenScale));
        // On Vulkan, Android and WebGL the overlay is written to a linear target.
        // Feed the target linear ink values and let presentation encode them once.
        bool LinearHud => QualitySettings.activeColorSpace==ColorSpace.Linear &&
            (Application.platform==RuntimePlatform.Android||Application.platform==RuntimePlatform.WebGLPlayer||
            SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Vulkan);
        Color Tint(Color c) => LinearHud ? c.linear : c;
        float edgeX=>-left/screenScale;
        float edgeY=>-top/screenScale;
        float fullW=>Screen.width/screenScale;
        float fullH=>Screen.height/screenScale;
        void Dim(Color color)=>Fill(edgeX,edgeY,fullW,fullH,color);
        void Fill(float x,float y,float w,float h,Color c,float radius=0)
        {
            if(w<.01f||h<.01f)return;
            var target=Pixel(R(x,y,w,h));
            GUI.DrawTexture(target,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,Tint(c),0,radius*screenScale);
        }
        void Frame(float x,float y,float w,float h,Color color,float thickness=1,float radius=6)
        {
            GUI.DrawTexture(Pixel(R(x,y,w,h)),Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,Tint(color),
               Max(1,thickness*screenScale),radius*screenScale);
        }
        void Card(float x,float y,float w,float h,Color c,float radius=8)
        {
            Steel(x,y,w,h,false,true);
        }
        Material pressInk;
        bool VulkanInk => SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Vulkan;
        void BlitPrint(Rect area, Texture t, Rect uv, Color color)
        {
            if(pressInk==null)pressInk=new Material(Resources.Load<Shader>("Art/PressInk"));
            Graphics.DrawTexture(area,t,uv,0,0,0,0,Tint(color),pressInk);
        }
        void Image(Texture t,float x,float y,float w,float h,Color c)
        {
            if(VulkanInk)BlitPrint(Pixel(R(x,y,w,h)),t,new Rect(0,0,1,1),c);
            else GUI.DrawTexture(Pixel(R(x,y,w,h)),t,ScaleMode.StretchToFill,true,0,Tint(c),0,0);
        }
        void Icon(string name,float x,float y,float size,Color c)
        {
            if(signs.TryGetValue(name,out var t))Image(t,x,y,size,size,c);
        }
        void Txt(string text,float x,float y,float w,float h,float size,Color c,Font font=null,
                 TextAnchor anchor=TextAnchor.MiddleLeft,bool wrap=false)
        {
            if(string.IsNullOrEmpty(text))return;
            var rect=Pixel(R(x,y,w,h));
            label.font=font?font:regular;
            label.fontSize=Max(7,RoundToInt(size*screenScale));
            label.normal.textColor=QualitySettings.activeColorSpace==ColorSpace.Linear&&!LinearHud?c.gamma:c; label.alignment=anchor;label.wordWrap=wrap;
            var content=new GUIContent(text);
            if(!wrap)
            {
                float expected=label.CalcSize(content).x;
                if(expected>rect.width+1)
                    label.fontSize=Max(7,FloorToInt(label.fontSize*rect.width/Max(1,expected)));
            }
            GUI.Label(rect,content,label);
        }
        void Center(string s,float x,float y,float w,float h,float size,Color c,Font f=null)=>Txt(s,x,y,w,h,size,c,f,TextAnchor.MiddleCenter);
        void End(string s,float x,float y,float w,float h,float size,Color c,Font f=null)=>Txt(s,x,y,w,h,size,c,f,TextAnchor.MiddleRight);
        void Kicker(string s,float x,float y,float w,Color c)=>Txt(s,x,y,w,22,14,c,serial);
        void Paragraph(string s,float x,float y,float w,float h,float size=18)=>Txt(s,x,y,w,h,size,gray,regular,TextAnchor.UpperLeft,true);
        void HitBox(Rect r,Action a) { if(a!=null)hits.Add(new Hit{rect=r,action=a}); }
        void Button(float x,float y,float w,float h,string s,Action action,string icon=null,bool strong=false,bool active=false,bool enabledButton=true,float textSize=18)
        {
            var r=R(x,y,w,h); bool hot=!touch && enabledButton && r.Contains(pointer);
            Color fg=!enabledButton?dim:strong?coal:active?green:sand;
            MetalKey(x,y,w,h,strong&&enabledButton,hot,active,enabledButton);
            if(icon!=null)
            {
                float sz=Min(h*.52f,23);
                Icon(icon,x+(string.IsNullOrEmpty(s)?(w-sz)*.5f:13),y+(h-sz)*.5f,sz,fg);
                if(s.Length>0) Txt(s,x+sz+22,y-1,w-sz-32,h,textSize,fg,bold);
            }
            else Center(s,x+7,y-1,w-14,h,textSize,fg,bold);
            if(enabledButton) HitBox(r,action);
        }
        void Meter(float x,float y,float w,float h,float fraction,Color c)
        {
            Fill(x,y,w,h,A(sand,.136f),.75f);
            Fill(x,y,w*Clamp01(fraction),h,c,.75f);
        }
        void Row(string name,string value,float x,float y,float w,Color c,float size=17)
        {
            Txt(name,x,y,w*.55f,27,size,gray,compact);
            End(value,x+w*.46f,y,w*.54f,27,size,c,bold);
        }
        void OnGUI()
        {
            if(Event.current.type!=EventType.Repaint||art==null)return;
            Layout(); hits.Clear();
            if(label==null)label=new GUIStyle(GUI.skin.label) {
                clipping=TextClipping.Clip,richText=false,padding=new RectOffset(0,0,0,0),
                margin=new RectOffset(0,0,0,0),stretchHeight=false,stretchWidth=false
            };
            GUI.color=Color.white;
#if SILT_QA
            if(negative!=null&&showScene){FilmType();return;}
            if(negative!=null&&cineShot?.platen is { Length:>0 } anchors)
            {
                int i=frameCounter*3;
                float magnification=anchors[i+2];
                GUIUtility.ScaleAroundPivot(new Vector2(magnification,magnification),
                    new Vector2(Screen.width*anchors[i],Screen.height*anchors[i+1]));
            }
#endif
            if(HideHud)return;
            if(page==Page.Title)Title();
            else if(page==Page.Field)Field();
            else if(page==Page.Report)Weigh();
            else if(page==Page.Complete)Win();
            else Modal();
            if(toastAge>0 && !title && page!=Page.Report && page!=Page.Complete)
            {
                float cy=page==Page.Field?(markerVisible?157:89):by+bh-58;
                Card(W/2-203,cy,406,44,ink);
                Center(toast,W/2-188,cy,376,42,17,accent=="mint"?green:yellow,bold);
            }
            if(Screen.height>Screen.width && Screen.width<1100)
            {
                Dim(ink);
                Icon("turn",W*.5f-52,H*.5f-126,104,yellow);
                Center("Rotate to landscape",0,H*.5f+12,W,95,57,sand,compressed);
            }
        }
    }
}
