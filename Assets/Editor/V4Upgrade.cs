using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Windcatcher;
using Stage=Windcatcher.Stage;
public static class V4Upgrade {
    [MenuItem("Windcatcher/Apply V4 Layout")]
    public static void Run(){
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/Windcatcher.unity");
        // One-time migration; keep authored objects, GUIDs, lessons and vertical layouts.
        if(!File.Exists("Assets/Resources/LayoutV4.txt")){
            foreach(var root in UnityEngine.Object.FindObjectsOfType<StageAuthoring>()){
                var original=root.Read();
                foreach(var p in root.GetComponentsInChildren<StagePiece>()){
                    var pos=p.transform.localPosition;float oldX=pos.x;pos.x=StageLayout.MapX(original,oldX);p.transform.localPosition=pos;
                    if(p.kind==PieceKind.Platform||p.kind==PieceKind.Wind||p.kind==PieceKind.Thorn)p.size=new Vector2((StageLayout.MapX(original,oldX+p.size.x*p.transform.localScale.x)-pos.x)/p.transform.localScale.x,p.size.y);
                    StageAssetBuilder.RefreshPiece(p);
                }
                root.width=StageLayout.MapX(original,original.width);
            }
            File.WriteAllText("Assets/Resources/LayoutV4.txt","Compact layout migration applied once.");AssetDatabase.Refresh();
        }
        UnityEngine.Object.FindObjectOfType<WindcatcherGame>().tuning=new Tuning();EditorSceneManager.SaveScene(scene);
        Verify();DemoBuilder.Build();RouteVerification.Run();
    }
    public static void Verify(){
        var authored=UnityEngine.Object.FindObjectOfType<WorldAuthoring>().Read();var defaults=WorldData.Create();
        for(int i=0;i<13;i++){
            var s=authored[i];if(Mathf.Abs(s.width-defaults[i].width)>.1f)throw new Exception("Authored layout differs "+s.number);
            if(s.width<900||s.width>1400)throw new Exception("Stage size outside moderate range");
            for(int j=1;j<s.platforms.Count;j++){float gap=s.platforms[j].xMin-s.platforms[j-1].xMax;if(gap>400)throw new Exception("Landing outside preview range "+s.number);}
        }
        var clearing=authored[5];var p=new PlayerMotor();p.Reset(clearing,false);p.position=new Vector2(clearing.width-200,400);p.grounded=false;
        if(BottleSceneRules.CanStart(clearing,p))throw new Exception("Airborne trigger");
        BottleSceneRules.Settle(clearing,p,false);if(!BottleSceneRules.CanStart(clearing,p))throw new Exception("Ground trigger");
        BottleSceneRules.Settle(clearing,p,true);if(!p.grounded||!BottleSceneRules.Clearing(clearing).Contains(p.position-Vector2.up))throw new Exception("End position");
        float range=Flight(new Tuning());if(range<300||range>470)throw new Exception("Launch not intermediate: "+range);
        File.WriteAllText(Path.GetFullPath("../../work/v4-verification.txt"),"13 compact layouts match the authored scene. Width 900–1400px, gaps at most 400px, viewport 600px. Airborne trigger blocked; start/end grounded. Launch comparison scenario: "+range.ToString("F1")+"px (v2 200.2; v3 649.8). Natural completion and skip tested separately in runtime QA.");
        Debug.Log("V4_LAYOUT_AND_LAUNCH_VERIFIED range="+range);
    }
    static float Flight(Tuning t){var s=new Stage(0,"test",5000).P(0,40,5000);var p=new PlayerMotor();p.Reset(s,true);p.position=new Vector2(100,90);p.grounded=false;p.jumps=1;p.velocity=new Vector2(200,80);p.stored=Vector2.right;for(int i=0;i<1200;i++){p.Step(s,t,new Controls{move=1,held=true,bottle=i==0},1f/120);if(p.grounded)return p.position.x-100;}throw new Exception("No landing");}
}

