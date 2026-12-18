using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using FingerInput = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchBuffer = UnityEngine.InputSystem.EnhancedTouch.EnhancedTouchSupport;
using static UnityEngine.Mathf;
using static Silt.Basin;

namespace Silt
{
    public partial class ClaimGame
    {
        struct Hit
        {
            public Rect rect;
            public Action action;
        }
        readonly List<Hit> hits=new List<Hit>(80);
        Vector2 pointer, origin, previous, stick;
        bool down, blocked, drift, touch;
        Action pressed;
        float screenScale=1, W=1280,H=720, left, top;
        Vector2 stickBase;
        int hover=-1, primaryFinger=-1;
        float pinch;
        Vector2 pinchCenter;
        Page pressedPage;
        void OnEnable() => TouchBuffer.Enable();
        void OnDisable() => TouchBuffer.Disable();
        Vector2 UiPoint(Vector2 point) => new Vector2((point.x-left)/screenScale,(Screen.height-point.y-top)/screenScale);
        bool DriveStick(Vector2 from,Vector2 at)
        {
            if(page!=Page.Field)return false;
            if(hand!=null)
            {
                var v=(at-from)/Min(126,H*.19f);
                // A full sweep crosses the bowl. Leave room for the safe
                // pouring band before the user can reach the spill angle.
                motion=new Vector2(Clamp(v.x,-1,1),Clamp(-v.y*.75f,-1,1));
                return true;
            }
            if(from.x<228 && from.y>H-262 && from.y<H-67)
            {
                var v=Vector2.ClampMagnitude((at-stickBase)/56,1);
                stick=motion=new Vector2(v.x,-v.y);
                return true;
            }
            if(rams!=null&&from.x>W-218&&from.y>H-272&&from.y<H-74)
            {
                var v=Vector2.ClampMagnitude((at-new Vector2(W-99,H-188))/56,1);
                bucketStick=new Vector2(v.x,-v.y);
                return true;
            }
            return false;
        }
        void Layout()
        {
            var safe=Screen.safeArea;
            if(safe.width<10||safe.height<10)safe=new Rect(0,0,Screen.width,Screen.height);
            left=safe.xMin;top=Screen.height-safe.yMax;
            bool handheld=Application.isMobilePlatform||Screen.width<1060||Screen.height<630;
            screenScale=Max(.1f,Min(safe.width/(handheld?1090f:1280f),safe.height/(handheld?628f:720f)));
            W=safe.width/screenScale;H=safe.height/screenScale;
            stickBase=new Vector2(99,H-188);
        }
        void Controls(float dt)
        {
            Layout();
            motion=bucketStick=Vector2.zero;
            var keyboard=Keyboard.current;var mouse=Mouse.current;
            var fingers=FingerInput.activeTouches;
            bool touchNow=fingers.Count>0;
            bool began=false,ended=false,cancelled=false,found=false;
            stick=Vector2.zero;
            if(touchNow)
            {
                touch=true;
                for(int i=0;i<fingers.Count;i++)
                {
                    var finger=fingers[i];
                    if(primaryFinger<0 && finger.began)primaryFinger=finger.touchId;
                    if(finger.touchId!=primaryFinger)
                    {
                        if(finger.inProgress)DriveStick(UiPoint(finger.startScreenPosition),UiPoint(finger.screenPosition));
                        continue;
                    }
                    pointer=UiPoint(finger.screenPosition);
                    began=finger.began;
                    ended=finger.ended;
                    cancelled=finger.phase==UnityEngine.InputSystem.TouchPhase.Canceled;
                    found=true;
                }
            }
            if(inspection!=null&&touchNow&&fingers.Count==2&&inspectionWindow.Contains(UiPoint(fingers[0].startScreenPosition)))
            {
                var a=UiPoint(fingers[0].screenPosition);var b=UiPoint(fingers[1].screenPosition);
                float gap=Vector2.Distance(a,b);
                var middle=(a+b)*.5f;
                if(pinch>18&&gap>18){
                    inspection.Magnify(Clamp(gap/pinch,.84f,1.19f));
                    inspection.Move(middle-pinchCenter,inspectionWindow.height);
                }
                pinchCenter=middle;pinch=gap;pressed=null;down=began=false;
            }
            else if(page==Page.Field&&touchNow&&fingers.Count==2&&rams==null&&hand==null)
            {
                var f=fingers[0];var g=fingers[1];
                bool stickHeld=false;
                for(int k=0;k<2;k++){
                    var start=UiPoint(fingers[k].startScreenPosition);
                    if(start.x<228&&start.y>H-262&&start.y<H-67)stickHeld=true;
                }
                if(!stickHeld&&f.inProgress&&g.inProgress){
                    float span=Vector2.Distance(f.screenPosition,g.screenPosition)/screenScale;
                    if(pinch>18&&span>18){
                        float ratio=Clamp(pinch/span,.84f,1.19f);
                        if(Operating)boomZoom=Clamp(boomZoom*ratio,.61f,1.55f);
                        else distance=Clamp(distance*ratio,game.Tool==0&&!game.Riding?1.53f:2.81f,16);
                    }
                    pinch=span;pressed=null;down=false;began=false;
                }
            }
            else pinch=0;
            if(primaryFinger>=0 && !found){primaryFinger=-1;down=false;pressed=null;}
            if(!touchNow&&mouse!=null)
            {
                began=mouse.leftButton.wasPressedThisFrame;
                ended=mouse.leftButton.wasReleasedThisFrame;
                pointer=UiPoint(mouse.position.ReadValue());
                if(began&&!Application.isMobilePlatform)touch=pinnedSticks;
            }
            if(began||keyboard?.anyKey.wasPressedThisFrame==true)StartAudio();
            if(ended||cancelled)primaryFinger=-1;
            ConsoleInput(began,ended,cancelled);
            if(cancelled){down=false;pressed=null;}
            if(mouse!=null && !touchNow && mouse.rightButton.isPressed && page==Page.Field)
            {
                var delta=mouse.delta.ReadValue()/screenScale;
                Orbit(delta.x,-delta.y);
            }
            hover=-1;
            for(int i=hits.Count-1;i>=0;i--)if(hits[i].rect.Contains(pointer)){hover=i;break;}
            if(began)
            {
                origin=previous=pointer;down=true;drift=false;pressedPage=page;
                blocked=hover>=0; pressed=blocked?hits[hover].action:null;
            }
            if(down)
            {
                Vector2 drag=pointer-previous;
                if((pointer-origin).sqrMagnitude>85)drift=true;
                if(!blocked&&page==Page.Field)
                {
                    if(!DriveStick(origin,pointer)&&drift)Orbit(drag.x,drag.y);
                }
                if(!blocked&&drift&&inspection!=null&&inspectionWindow.Contains(origin))inspection.Orbit(drag);
                previous=pointer;
            }
            if(ended&&down)
            {
                down=false;stick=Vector2.zero;
                if(!drift&&blocked&&pressed!=null && hover>=0 && pressedPage==page)
                {
                    var action=pressed;pressed=null;
                    TouchDesk(action);
                    return;
                }
            }
            if(mouse!=null&&!touchNow&&page==Page.Field)
            {
                float scroll=mouse.scroll.ReadValue().y;
                if(Abs(scroll)>.01f)
                {
                    if(Operating)boomZoom=Clamp(boomZoom-Sign(scroll)*.088f,.61f,1.55f);
                    else distance=Clamp(distance-Sign(scroll)*.58f,game.Tool==0&&!game.Riding?1.53f:2.81f,16);
                }
            }
            if(mouse!=null&&!touchNow&&inspection!=null&&inspectionWindow.Contains(pointer)){
                float scroll=mouse.scroll.ReadValue().y;
                if(Abs(scroll)>.01f)inspection.Magnify(Pow(1.11f,Sign(scroll)));
                if(mouse.rightButton.isPressed){
                    var d=mouse.delta.ReadValue()/screenScale;
                    inspection.Move(new Vector2(d.x,-d.y),inspectionWindow.height);
                }
            }
            if(keyboard==null)return;
            if(keyboard.escapeKey.wasPressedThisFrame){ClosePanel();return;}
            if(inspection!=null)
            {
                if(keyboard.leftArrowKey.wasPressedThisFrame)BrowseInspection(-1);
                if(keyboard.rightArrowKey.wasPressedThisFrame)BrowseInspection(1);
                if(keyboard.spaceKey.wasPressedThisFrame)inspection.Toggle();
                if(keyboard.rKey.wasPressedThisFrame)inspection.Reset();
                if(keyboard.bKey.wasPressedThisFrame)ClosePanel();
                return;
            }
            if(page==Page.Map&&album){
                if(keyboard.leftArrowKey.wasPressedThisFrame)SelectMarker(-1);
                if(keyboard.rightArrowKey.wasPressedThisFrame)SelectMarker(1);
                if(keyboard.enterKey.wasPressedThisFrame){OpenPost(selected);return;}
            }
            if(page==Page.Title && (keyboard.enterKey.wasPressedThisFrame||keyboard.spaceKey.wasPressedThisFrame)){EnterField(slot);return;}
            if(page==Page.Report && Balanced && keyboard.enterKey.wasPressedThisFrame){Settle();return;}
            if(page==Page.Complete&&(keyboard.enterKey.wasPressedThisFrame||keyboard.spaceKey.wasPressedThisFrame)){ClosePanel();return;}
            if(page!=Page.Field)
            {
                if((page==Page.Map&&keyboard.mKey.wasPressedThisFrame)||(page==Page.Market&&keyboard.bKey.wasPressedThisFrame)||
                  (page==Page.Journal&&(keyboard.jKey.wasPressedThisFrame||keyboard.pKey.wasPressedThisFrame))||
                  (page==Page.Crew&&keyboard.cKey.wasPressedThisFrame))ClosePanel();
                return;
            }
            if(keyboard.mKey.wasPressedThisFrame){Open(Page.Map);return;}
            if(keyboard.bKey.wasPressedThisFrame){Open(Page.Market);return;}
            if(rams==null && keyboard.jKey.wasPressedThisFrame){Open(Page.Journal);return;}
            if(keyboard.pKey.wasPressedThisFrame){OpenPlant();return;}
            if(keyboard.cKey.wasPressedThisFrame){Open(Page.Crew);return;}
            if(keyboard.hKey.wasPressedThisFrame){Open(Page.Guide);return;}
            if(keyboard.vKey.wasPressedThisFrame){SwitchRide();return;}
            if(game.Riding&&keyboard.lKey.wasPressedThisFrame){CycleLamps();return;}
            if(keyboard.tabKey.wasPressedThisFrame&&hand==null){CycleView();return;}
            if(keyboard.gKey.wasPressedThisFrame){Mode();return;}
            if(keyboard.fKey.wasPressedThisFrame&&hand==null)SetFeed();
            if(keyboard.rKey.wasPressedThisFrame)game.Repair();
            if(keyboard.xKey.wasPressedThisFrame){StopWork();routing=markerVisible=false;}
            if(keyboard.spaceKey.wasPressedThisFrame||keyboard.eKey.wasPressedThisFrame){Act();return;}
            Vector2 keys=new Vector2((keyboard.dKey.isPressed||keyboard.rightArrowKey.isPressed?1:0)-
                                     (keyboard.aKey.isPressed||keyboard.leftArrowKey.isPressed?1:0),
                                     (keyboard.wKey.isPressed||keyboard.upArrowKey.isPressed?1:0)-
                                     (keyboard.sKey.isPressed||keyboard.downArrowKey.isPressed?1:0));
            if(hand!=null){
                if(keys.sqrMagnitude>.1f)motion=new Vector2(keys.x,keys.y*(keyboard.shiftKey.isPressed?1:.718f));
                return;
            }
            if(keys.sqrMagnitude>.1f)motion=keys.normalized;
            if(rams!=null)
            {
                var v=new Vector2((keyboard.lKey.isPressed?1:0)-(keyboard.jKey.isPressed?1:0),
                                 (keyboard.iKey.isPressed?1:0)-(keyboard.kKey.isPressed?1:0));
                if(v.sqrMagnitude>.1f)bucketStick=v;
            }
            if(keyboard.qKey.isPressed)Orbit(-420*dt,0);
        }
        void Orbit(float x,float y)
        {
            if(hand!=null)return;
            if(routing) steeringView+=x*.23f;
            else {yaw+=x*.23f;if(game.Riding)steeringView=1.7f;}
            pitch=Clamp(pitch-y*.157f,WalkingLens?-79:5,WalkingLens?76:69);
        }
        void SetFeed()
        {
            game.Feed=(Feed)(((int)game.Feed+1)%3);
            Notify(game.Feed+" feed   /   "+(game.Recovery*100).ToString("0")+"% recovery");
        }
    }
}
