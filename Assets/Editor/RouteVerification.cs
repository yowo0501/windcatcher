using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Windcatcher;

// Searches actual controller trajectories, not geometric jump approximations.
public static class RouteVerification {
    class Node {public PlayerMotor p;public Stage s;public float score;public Node previous;public Controls input;}
    static Stage Copy(Stage s){var n=new Stage(s.number,s.title,s.width);n.spawn=s.spawn;n.platforms=s.platforms;n.thorns=s.thorns;n.signs=s.signs;foreach(var w in s.winds)n.winds.Add(new WindArea(w.rect.x,w.rect.y,w.rect.width,w.rect.height,w.direction){consumed=w.consumed,strength=w.strength});return n;}
    static string Key(Node n){var p=n.p;int mask=0;for(int i=0;i<n.s.winds.Count;i++)if(n.s.winds[i].consumed)mask|=1<<i;return (int)(p.position.x/8)+","+(int)(p.position.y/8)+","+(int)(p.velocity.x/35)+","+(int)(p.velocity.y/40)+","+p.jumps+","+p.grounded+","+p.stored+","+p.action+","+(int)(p.actionTime*10)+","+mask+","+p.dashAvailable+","+p.launchMomentum+","+(int)(p.launchTime*20);}
    public static void Run(){
        var results=new List<string>();var t=new Tuning();int passed=0;
        foreach(var s in WorldData.Create()){
            // The lower road is continuous; verify the intended upper route, then its far exit.
            if(s.number==5)s.platforms.Add(new Rect(1010,-30,110,70));
            var start=new Node{s=s,p=new PlayerMotor()};start.p.Reset(s,s.number>=7);if(s.number==7){start.p.stored=Vector2.right;s.winds[0].consumed=true;}
            Node current=start;bool good=true;
            for(int goal=1;goal<s.platforms.Count;goal++){
                current=PrepareBottle(current,goal-1,t);
                Node found=Search(current,goal,t);
                if(found==null){good=false;results.Add("Stage "+s.number+": solver did not find route to platform "+goal);break;}current=found;
            }
            if(good){passed++;results.Add("Stage "+s.number+": route verified on actual 120 Hz controller");}
            Debug.Log(results[results.Count-1]);
        }
        results.Add("Verified: "+passed+" / 13. Search failure is not proof of impossibility.");
        File.WriteAllLines(Path.GetFullPath("../../work/routes.txt"),results);Debug.Log("ROUTE_VERIFICATION_DONE "+passed);
    }
    static Node PrepareBottle(Node n,int platform,Tuning t){
        if(!n.p.hasBottle||n.p.stored!=Vector2.zero)return n;
        var ground=n.s.platforms[platform];WindArea source=null;
        foreach(var w in n.s.winds)if(!w.consumed&&w.rect.xMin>=ground.xMin&&w.rect.xMax<=ground.xMax+15&&Mathf.Abs(w.rect.yMin-ground.yMax)<2){source=w;break;}
        if(source==null)return n;
        var s=Copy(n.s);var p=n.p.Copy(n.s,s);
        for(int tick=0;tick<600;tick++){
            bool touch=p.TouchingWind(s)!=null;
            p.Step(s,t,new Controls{move=touch?0:Mathf.Sign(source.rect.center.x-p.position.x),bottle=touch&&p.action==0,held=true},1f/120);
            if(p.stored!=Vector2.zero)return new Node{p=p,s=s,previous=n};
            if(p.Dead(s))return n;
        }return n;
    }
    static Node Search(Node start,int goal,Tuning tuning){
        if(start.p.stored==Vector2.up){var vertical=VerticalRoute(start,goal,tuning);if(vertical!=null)return vertical;}
        if(start.p.stored==Vector2.right){var arc=HorizontalRoute(start,goal,tuning);if(arc!=null)return arc;}
        var target=start.s.platforms[goal];var beam=new List<Node>{start};var seen=new HashSet<string>();
        for(int tick=0;tick<160;tick++){
            var next=new List<Node>();
            foreach(var n in beam)for(int move=0;move<3;move++)for(int bits=0;bits<8;bits++){
                // Left and neutral movement are useful for landing in vertical shafts.
                if(move!=0&&bits==7)continue;
                var s=Copy(n.s);var p=n.p.Copy(n.s,s);var c=new Controls{move=move==0?1:move==1?0:-1,held=true,jump=(bits&1)>0,dash=(bits&2)>0,bottle=(bits&4)>0};var input=c;
                for(int j=0;j<12;j++){p.Step(s,tuning,c,1f/120);c.jump=c.dash=c.bottle=false;}
                if(p.Dead(s)||p.position.x>target.xMax+90||p.position.x<start.p.position.x-80)continue;
                var child=new Node{p=p,s=s,previous=n,input=input};
                if(p.grounded&&p.position.x>target.x+8&&p.position.x<target.xMax-8&&Mathf.Abs(p.position.y-target.yMax)<1)return child;
                if(!seen.Add(Key(child)))continue;
                float dx=Mathf.Max(0,target.x+18-p.position.x);float dy=target.yMax-p.position.y;
                child.score=-dx-Mathf.Abs(dy)*.7f+Mathf.Min(p.velocity.x,180)*.12f;
                if(dy>0&&p.velocity.y<0&&p.jumps>=2&&p.stored==Vector2.zero)child.score-=dy*2;
                if(p.stored!=Vector2.zero)child.score+=110;
                next.Add(child);
            }
            next.Sort((a,b)=>b.score.CompareTo(a.score));if(next.Count>400)next.RemoveRange(400,next.Count-400);beam=next;if(beam.Count==0)return null;
        }return null;
    }
    static Node VerticalRoute(Node start,int goal,Tuning t){
        var target=start.s.platforms[goal];
        for(int dash=0;dash<=120;dash+=12)for(int release=12;release<=144;release+=12)for(int second=24;second<=168;second+=12){
            var s=Copy(start.s);var p=start.p.Copy(start.s,s);
            for(int tick=0;tick<540;tick++){
                p.Step(s,t,new Controls{move=1,held=true,jump=tick==0||tick==second,dash=tick==dash,bottle=tick==release},1f/120);
                if(p.Dead(s)||p.position.x>target.xMax+40)break;
                if(p.grounded&&p.position.x>target.x+8&&p.position.x<target.xMax-8&&Mathf.Abs(p.position.y-target.yMax)<1)return new Node{p=p,s=s,previous=start};
            }
        }return null;
    }
    static Node HorizontalRoute(Node start,int goal,Tuning t){
        var target=start.s.platforms[goal];
        for(int dash=0;dash<=120;dash+=12)for(int release=12;release<=144;release+=12)for(int second=24;second<=168;second+=12){
            var s=Copy(start.s);var p=start.p.Copy(start.s,s);bool fired=false;
            for(int tick=0;tick<720;tick++){
                var wind=p.TouchingWind(s);bool chain=fired&&p.action==0&&((p.stored==Vector2.zero&&wind!=null&&wind.direction==Vector2.right)||(p.stored==Vector2.right&&!p.grounded));
                p.Step(s,t,new Controls{move=1,held=true,jump=tick==0||tick==second,dash=tick==dash,bottle=tick==release||chain},1f/120);
                if(p.signal=="release")fired=true;
                if(p.Dead(s)||p.position.x>target.xMax+40)break;
                if(p.grounded&&p.position.x>target.x+8&&p.position.x<target.xMax-8&&Mathf.Abs(p.position.y-target.yMax)<1)return new Node{p=p,s=s,previous=start};
            }
        }return null;
    }
}


