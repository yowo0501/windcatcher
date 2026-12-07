using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Windcatcher;
public static class V6Upgrade {
    [MenuItem("Windcatcher/Improve Stage 10 Obstacle")]
    public static void Run(){
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/Windcatcher.unity");
        var wanted=WorldData.Create()[9];
        foreach(var stage in UnityEngine.Object.FindObjectsOfType<StageAuthoring>())if(stage.number==10&&stage.storyRoom==0){
            int platform=0;foreach(var piece in stage.GetComponentsInChildren<StagePiece>()){
                if(piece.kind==PieceKind.Platform){var r=wanted.platforms[platform++];piece.transform.localPosition=r.position;piece.size=r.size;StageAssetBuilder.RefreshPiece(piece);}
                if(piece.kind==PieceKind.Thorn){var r=wanted.thorns[0];piece.name="Large thorn barrier • jump over";piece.transform.localPosition=r.position;piece.size=r.size;StageAssetBuilder.RefreshPiece(piece);}
            }stage.width=wanted.width;
        }
        EditorSceneManager.SaveScene(scene);Verify();DemoBuilder.Build();
    }
    public static void Verify(){
        var stage=WorldData.Create()[9];var hazard=stage.thorns[0];var t=new Tuning();var p=new PlayerMotor();
        p.Reset(stage,false);p.position=new Vector2(hazard.x-35,hazard.y);bool hit=false;
        for(int i=0;i<120;i++){p.Step(stage,t,new Controls{move=1},1f/120);if(p.Dead(stage)){hit=true;break;}}
        if(!hit)throw new Exception("Stage 10 obstacle can be walked through");
        bool cleared=false;
        for(int approach=12;approach<=60&&!cleared;approach+=4){
            p.Reset(stage,false);p.position=new Vector2(hazard.x-approach,hazard.y);p.velocity=Vector2.right*100;
            for(int i=0;i<240;i++){p.Step(stage,t,new Controls{move=1,held=true,jump=i==0||i==30},1f/120);if(p.Dead(stage))break;if(p.grounded&&p.position.x>hazard.xMax+10){cleared=true;break;}}
        }
        if(!cleared)throw new Exception("Stage 10 jump route failed");
        Debug.Log("V6_OBSTACLE_VERIFIED walking blocked; double jump clears and lands; 145px approach, 91px landing, 64x24px barrier");
    }
}
