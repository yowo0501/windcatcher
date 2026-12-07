using System.Collections.Generic;
using UnityEngine;
namespace Windcatcher {
    public static class StageLayout {
        public const float ViewWidth=600, ViewHeight=337.5f;
        // Preserve platform order and all relative wind/sign placements, shorten empty travel.
        public static float MapX(Stage original,float x){
            float cursor=0,mapped=0;float gap=original.number<=6?.75f:.5f;
            foreach(var p in original.platforms){
                if(x<=p.xMin)return mapped+(x-cursor)*gap;
                mapped+=(p.xMin-cursor)*gap;cursor=p.xMin;
                if(x<=p.xMax)return mapped+(x-cursor)*.75f;
                mapped+=p.width*.75f;cursor=p.xMax;
            }return mapped+(x-cursor)*gap;
        }
        public static List<Stage> Compact(List<Stage> source){
            var result=new List<Stage>();foreach(var s in source){
                var n=new Stage(s.number,s.title,MapX(s,s.width));n.spawn=new Vector2(MapX(s,s.spawn.x),s.spawn.y);
                foreach(var r in s.platforms)n.platforms.Add(new Rect(MapX(s,r.x),r.y,MapX(s,r.xMax)-MapX(s,r.x),r.height));
                foreach(var w in s.winds)n.winds.Add(new WindArea(MapX(s,w.rect.x),w.rect.y,MapX(s,w.rect.xMax)-MapX(s,w.rect.x),w.rect.height,w.direction));
                foreach(var r in s.thorns)n.thorns.Add(new Rect(MapX(s,r.x),r.y,MapX(s,r.xMax)-MapX(s,r.x),r.height));
                foreach(var sign in s.signs)n.signs.Add(new Sign(MapX(s,sign.position.x),sign.position.y,sign.text){lesson=sign.lesson,customLesson=sign.customLesson});
                result.Add(n);
            }return result;
        }
    }
    public static class BottleSceneRules {
        public static Rect Clearing(Stage s){return s.platforms[s.platforms.Count-1];}
        public static Vector2 Start(Stage s){var r=Clearing(s);return new Vector2(r.x+Mathf.Min(65,r.width*.22f),r.yMax);}
        public static Vector2 End(Stage s){var r=Clearing(s);return new Vector2(Mathf.Min(Start(s).x+45,r.xMax-40),r.yMax);}
        public static bool CanStart(Stage s,PlayerMotor p){var r=Clearing(s);return p.grounded&&Mathf.Abs(p.position.y-r.yMax)<.5f&&p.position.x>=r.x+20&&p.position.x<=r.xMax-5;}
        public static void Settle(Stage s,PlayerMotor p,bool end){p.position=end?End(s):Start(s);p.velocity=Vector2.zero;p.grounded=true;p.jumps=0;p.action=0;p.actionTime=0;p.launchTime=0;p.launchMomentum=false;p.dashTime=0;p.buffer=0;p.facing=1;}
        public static Vector2 Camera(Stage s){var end=End(s);return new Vector2(Mathf.Clamp(end.x-280,0,Mathf.Max(0,s.width-StageLayout.ViewWidth)),end.y-75);}
    }
}
