using System;
using System.IO;
using UnityEngine;
using Windcatcher;
public static class LaunchVerification {
    static float Flight(Tuning t){
        var s=new Stage(0,"launch test",5000).P(0,40,5000);
        var p=new PlayerMotor();p.Reset(s,true);p.position=new Vector2(100,90);p.grounded=false;p.jumps=1;p.velocity=new Vector2(200,80);p.stored=Vector2.right;
        for(int n=0;n<1200;n++){p.Step(s,t,new Controls{move=1,held=true,bottle=n==0},1f/120);if(p.grounded)return p.position.x-100;}
        throw new Exception("Launch failed to land");
    }
    public static void Run(){
        var previous=new Tuning{releaseHorizontal=310,releaseVertical=350,releaseLift=-999,launchHangTime=0,maxLaunchHorizontal=420,maxLaunchVertical=390};
        float oldRange=Flight(previous),newRange=Flight(new Tuning());
        if(newRange<oldRange*1.6f)throw new Exception("Launch range increase is insufficient");
        string result=String.Format("Same starting state (vx=200, vy=80, height=50), no extra jump: previous {0:F1}px; v3 {1:F1}px; ratio {2:F2}x. High-speed landing verified.",oldRange,newRange,newRange/oldRange);
        File.WriteAllText(Path.GetFullPath("../../work/launch-verification.txt"),result);Debug.Log("LAUNCH_VERIFIED "+result);
    }
}
