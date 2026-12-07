using System;
using System.Collections.Generic;
using UnityEngine;

namespace Windcatcher {
    [Serializable] public class Tuning {
        public float runSpeed=100, groundAcceleration=850, airAcceleration=300;
        public float groundDrag=650, airDrag=24, gravity=650, fallGravity=850;
        public float jumpSpeed=230, doubleJumpSpeed=215;
        public float windEntrySpeed=198, updraftSpeed=165;
        public float maxHorizontal=420, maxVertical=390;
        public float releaseHorizontal=400, releaseVertical=400, captureDelay=.18f, releaseDelay=.22f;
        public float launchHangTime=.14f, launchGravityScale=.55f, releaseLift=110, maxLaunchHorizontal=560, maxLaunchVertical=480;
        public float coyoteTime=.10f, jumpBuffer=.12f;
    }
    [Serializable] public class WindArea {
        public Rect rect; public Vector2 direction; public float strength=1;
        public WindArea(float x,float y,float w,float h,Vector2 d){rect=new Rect(x,y,w,h);direction=d;}
    }
    [Serializable] public class Sign {
        public Vector2 position; public string text;
        public Lesson lesson; public bool customLesson;
        public Sign(float x,float y,string t){position=new Vector2(x,y);text=t;}
    }
    [Serializable] public class Stage {
        public int number; public string title; public float width; public Vector2 spawn;
        public List<Rect> platforms=new List<Rect>();
        public List<Rect> patrols=new List<Rect>();
        public List<Rect> thorns=new List<Rect>();
        public List<WindArea> winds=new List<WindArea>();
        public List<Sign> signs=new List<Sign>();
        public Stage(int n,string t,float w=1280){number=n;title=t;width=w;spawn=new Vector2(48,40);}
        public Stage P(float x,float top,float w,float h=70){platforms.Add(new Rect(x,top-h,w,h));return this;}
        public Stage W(float x,float y,float w,float h,Vector2 d){winds.Add(new WindArea(x,y,w,h,d));return this;}
        public Stage S(float x,float y,string text){signs.Add(new Sign(x,y,text));return this;}
        public Stage Patrol(float x,float y,float range){patrols.Add(new Rect(x,y,range,0));return this;}
        // A lower landing has its own camera floor and fall limit.
        public float FloorOffset(float x){
            foreach(var platform in platforms)
                if(platform.yMax<0 && x>=platform.xMin-5 && x<=platform.xMax+5)return platform.yMax-40;
            return 0;
        }
        public Stage H(float x,float y,float w){thorns.Add(new Rect(x,y,w,29));return this;}
    }
    public static class WorldData {
        public static List<Stage> Create(){
            return Campaign.Sections();
        }
    }
}
