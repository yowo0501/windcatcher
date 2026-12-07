using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Windcatcher;

public static class CampaignVerification {
    public static void VerifyScene(){
        EditorSceneManager.OpenScene("Assets/Scenes/Windcatcher.unity");
        DemoBuilder.Verify();
    }

    [MenuItem("Windcatcher/Verify Campaign")]
    public static void Verify(){
        var world=UnityEngine.Object.FindObjectOfType<WorldAuthoring>();
        var sections=world.Read();
        Require(sections.Count==10 && sections.TrueForAll(section=>section.patrols.Count==0),"ten editable sections without enemies");
        var t=JsonUtility.FromJson<Tuning>(Resources.Load<TextAsset>("MovementTuning").text);
        var flat=new Windcatcher.Stage(0,"").P(0,40,1000).W(80,40,700,80,Vector2.right);
        var p=new PlayerMotor();p.Reset(flat,true);
        var run=new Controls{move=1,held=true};
        float peak=0;
        for(int i=0;i<180;i++){p.Step(flat,t,run,1f/120);peak=Mathf.Max(peak,p.velocity.x);}
        Require(peak>285 && peak<305 && p.velocity.x<=peak,"single entry impulse");
        p.Reset(sections[1],false);
        for(int i=0;i<620;i++){
            p.Step(sections[1],t,run,1f/120);
            if(p.position.x>=680 && p.position.x<=980)RequireWindRun(p);
        }
        Require(p.position.x>980,"wind run crosses the small pits");
        var cliff=sections[7];p.Reset(cliff,true);
        var edge=cliff.platforms[cliff.platforms.Count-2].xMax;
        var landing=cliff.platforms[cliff.platforms.Count-1];
        Require(landing.yMax<cliff.spawn.y && landing.xMin>edge,"cliff landing is lower and to the right");
        var runway=new Windcatcher.Stage(0,"Launch check").P(0,40,1600);
        p.Reset(runway,true);float startX=p.position.x;p.stored=Vector2.right;
        p.Step(runway,t,new Controls{bottle=true},1f/120);
        bool airborne=false;
        for(int tick=0;tick<200;tick++){
            p.Step(runway,t,run,1f/120);airborne|=!p.grounded;
            if(airborne&&p.grounded)break;
        }
        float range=p.position.x-startX;
        Require(airborne && p.grounded && range>100 && range<210,"normal grounded release distance "+range+" px");
        p.Reset(cliff,true);p.position=new Vector2(landing.xMin+32,landing.yMax);
        p.Step(cliff,t,new Controls(),1f/120);Require(p.grounded&&!p.Dead(cliff),"control resumes safely on lower landing");
        // Try every double-jump tick at the normal speed cap, including late coyote jumps.
        for(int second=1;second<170;second++){
            p.Reset(cliff,false);p.position=new Vector2(edge+4,40);p.velocity=new Vector2(t.maxHorizontal,0);
            for(int tick=0;tick<200;tick++){
                p.Step(cliff,t,new Controls{move=1,held=true,jump=tick==0||tick==second},1f/120);
                RequireNoLanding(p,cliff.platforms[cliff.platforms.Count-1]);
                if(p.Dead(cliff))break;
            }
        }
        VerifyBottleChasm(sections[8],t);
        VerifyBottleRoute(sections[9],t);
        for(int i=0;i<8;i++){
            float goal=i==7?edge-100:sections[i].width-20;
            Require(CanReach(sections[i],t,goal),"route "+Campaign.Label(i));
        }
        Debug.Log("CAMPAIGN_VERIFIED");
    }
    static void VerifyBottleChasm(Windcatcher.Stage stage,Tuning t){
        const float dt=1f/120;
        var run=new Controls{move=1,held=true};
        Require(stage.platforms.Count==2 && stage.winds.Count==1,"3-1 single chasm");
        var bank=stage.platforms[0];var landing=stage.platforms[1];
        // Give the unassisted jumper the speed cap and the last supported position.
        for(int first=0;first<=Mathf.CeilToInt(t.coyoteTime/dt)+1;first++){
            for(int second=first+1;second<first+155;second++){
                var jumper=new PlayerMotor();jumper.Reset(stage,false);
                jumper.position=new Vector2(bank.xMax+4.9f,bank.yMax);
                jumper.velocity.x=t.maxHorizontal;
                for(int tick=0;tick<320 && !jumper.Dead(stage);tick++){
                    jumper.Step(stage,t,new Controls{move=1,held=true,jump=tick==first || tick==second},dt);
                    if(jumper.grounded && jumper.position.x>=landing.xMin-5)
                        throw new Exception("3-1 reachable without bottle at ticks "+first+", "+second);
                }
            }
        }
        Require(true,"3-1 momentum double jump alone falls short");
        foreach(int releaseTick in new[]{111,119,127}){
            var p=new PlayerMotor();p.Reset(stage,true);
            for(int tick=0;tick<600 && !stage.winds[0].rect.Overlaps(p.Bounds);tick++)p.Step(stage,t,run,dt);
            p.Step(stage,t,new Controls{bottle=true},dt);
            for(int tick=0;tick<Mathf.CeilToInt(t.captureDelay/dt);tick++)p.Step(stage,t,run,dt);
            Require(p.stored==Vector2.right,"3-1 bottle charged on runway");
            for(int tick=0;tick<240 && p.position.x<bank.xMax-4;tick++)p.Step(stage,t,run,dt);
            for(int tick=0;tick<360 && !p.Dead(stage);tick++){
                p.Step(stage,t,new Controls{move=1,held=true,jump=tick==0 || tick==60,bottle=tick==releaseTick},dt);
                if(p.grounded && p.position.x>=landing.xMin)break;
            }
            Require(p.grounded && p.position.x>=landing.xMin && p.position.x<=landing.xMax && p.stored==Vector2.zero,
                "3-1 double jump and air release land at "+p.position+" (release tick "+releaseTick+")");
        }
    }
    static void VerifyBottleRoute(Windcatcher.Stage stage,Tuning t){
        var p=new PlayerMotor();p.Reset(stage,true);
        var run=new Controls{move=1,held=true};
        Require(stage.winds.Count==2,"two takeoff winds");
        for(int gap=0;gap<2;gap++){
            var takeoff=stage.platforms[gap];var landing=stage.platforms[gap+1];var wind=stage.winds[gap];
            for(int tick=0;tick<600 && p.position.x<takeoff.xMax-4;tick++)p.Step(stage,t,run,1f/120);
            Require(p.grounded && wind.rect.Overlaps(p.Bounds),"contact at takeoff");
            p.Step(stage,t,new Controls{bottle=true},1f/120);
            Require(p.Capturing==wind,"absorbing the touched wind");
            for(int tick=0;tick<Mathf.CeilToInt(t.captureDelay*120);tick++)p.Step(stage,t,new Controls(),1f/120);
            if(gap==1){
                p.Step(stage,t,new Controls{move=1,jump=true,held=true},1f/120);
                for(int tick=0;tick<11;tick++)p.Step(stage,t,run,1f/120);
            }
            Require(p.stored==Vector2.right,"absorption completed");
            p.Step(stage,t,new Controls{bottle=true},1f/120);
            for(int tick=0;tick<240 && !(p.grounded && p.position.x>landing.xMin);tick++)p.Step(stage,t,run,1f/120);
            Require(p.grounded && landing.xMin<=p.position.x && p.position.x<landing.xMax,Campaign.Label(stage.number-1)+" gap "+(gap+1)+" release landing "+p.position);
        }
        p.Reset(stage,true);
        Require(p.Capturing==null && p.stored==Vector2.zero,"checkpoint clears bottle");
    }
    // Search short runs of real inputs with the same fixed timestep as the game.
    static bool CanReach(Windcatcher.Stage section,Tuning tuning,float goal){
        var start=new PlayerMotor();start.Reset(section,false);
        var frontier=new List<PlayerMotor>{start};
        const int ticks=14;
        for(int turn=0;turn<200;turn++){
            var next=new List<PlayerMotor>();var seen=new HashSet<string>();
            foreach(var current in frontier){
                for(int option=0;option<4;option++){
                    var p=current.Copy(section,section);
                    var c=new Controls{move=option<2?1:0,held=true,jump=option%2==1};
                    bool dead=false;
                    for(int j=0;j<ticks;j++){
                        p.Step(section,tuning,c,1f/120);c.jump=false;
                        dead=p.Dead(section);
                        foreach(var r in section.patrols){
                            float time=(turn*ticks+j+1)/120f;
                            dead|=new Rect(r.x+Mathf.PingPong(time*39,r.width-16),r.y,16,14).Overlaps(p.Bounds);
                        }
                        if(dead)break;
                        if(p.position.x>=goal && (section.number==8||p.grounded))return true;
                    }
                    if(dead)continue;
                    var key=(int)(p.position.x/5)+","+(int)(p.position.y/5)+","+(int)(p.velocity.x/20)+","+(int)(p.velocity.y/30)+","+p.jumps+","+p.grounded;
                    if(seen.Add(key))next.Add(p);
                }
            }
            next.Sort((a,b)=>b.position.x.CompareTo(a.position.x));
            if(next.Count>100)next.RemoveRange(100,next.Count-100);
            frontier=next;
        }
        return false;
    }
    static void RequireWindRun(PlayerMotor p){if(!p.windRunning||!p.grounded)throw new Exception("Wind run interrupted over a small pit");}
    static void RequireNoLanding(PlayerMotor p,Rect landing){
        if(p.position.x>=landing.xMin-5 && p.position.y>=landing.yMax)
            throw new Exception("Momentum jump can cross bottle cliff");
    }
    static void Require(bool ok,string check){if(!ok)throw new Exception(check);Debug.Log("PASS "+check);}
}
