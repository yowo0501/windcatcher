using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Windcatcher;
using Stage=Windcatcher.Stage;
public static class V5Upgrade {
    [MenuItem("Windcatcher/Apply V5 Story Rooms")]
    public static void Run(){
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/Windcatcher.unity");
        var world=UnityEngine.Object.FindObjectOfType<WorldAuthoring>();
        if(!File.Exists("Assets/Resources/LayoutV5.txt")){
            foreach(var existing in world.GetComponentsInChildren<StageAuthoring>())if(existing.number==5){
                // Replace only this requested level; retain all other authored stages.
                var pos=existing.transform.localPosition;UnityEngine.Object.DestroyImmediate(existing.gameObject);
                Add(world,StoryWorld.HeadwindRoute(),0,pos);break;
            }
            Add(world,StoryWorld.Prologue(),1,new Vector3(0,800,0));
            Add(world,StoryWorld.Clearing(),2,new Vector3(2600,800,0));
            File.WriteAllText("Assets/Resources/LayoutV5.txt","Stage 5 rebuilt; separate editable prologue and bottle clearing added.");
        }
        EditorSceneManager.SaveScene(scene);AssetDatabase.Refresh();Verify();DemoBuilder.Build();RouteVerification.Run();
    }
    static void Add(WorldAuthoring world,Stage s,int room,Vector3 position){
        var go=new GameObject(room==1?"Story 0 • Prologue":room==2?"Story 6.5 • Bottle Clearing":"05 • 맞바람 위의 샛길");
        go.transform.SetParent(world.transform,false);go.transform.localPosition=position;
        var a=go.AddComponent<StageAuthoring>();a.number=s.number;a.stageTitle=s.title;a.width=s.width;a.storyRoom=room;
        int i=0;foreach(var r in s.platforms)Piece(go,"Platform "+(++i),PieceKind.Platform,r.position,r.size);
        foreach(var w in s.winds){var p=Piece(go,"Headwind • lower road",PieceKind.Wind,w.rect.position,w.rect.size);p.windDirection=w.direction;p.windStrength=w.strength;}
        foreach(var sign in s.signs){var p=Piece(go,"Picture sign • upper detour",PieceKind.Sign,sign.position,new Vector2(120,72));p.lesson=Lesson.AvoidLeft;}
        Piece(go,"Spawn",PieceKind.Spawn,s.spawn,Vector2.one);
    }
    static StagePiece Piece(GameObject parent,string name,PieceKind kind,Vector2 pos,Vector2 size){var o=new GameObject(name);o.transform.SetParent(parent.transform,false);o.transform.localPosition=pos;var p=o.AddComponent<StagePiece>();p.kind=kind;p.size=size;StageAssetBuilder.RefreshPiece(p);return p;}
    static void Check(bool value,string message){if(!value)throw new Exception(message);Debug.Log("V5 PASS "+message);}
    public static void Verify(){
        var world=UnityEngine.Object.FindObjectOfType<WorldAuthoring>();var levels=world.Read();Check(levels.Count==13,"Thirteen numbered stages preserved");
        foreach(int room in new[]{1,2}){var s=world.ReadStory(room);Check(s.platforms.Count==1&&s.signs.Count==0&&s.winds.Count==0,"Quiet room "+room+" is a clear, continuous floor");}
        var level=levels[4];Check(level.platforms[0].width==level.width,"Stage five has a visible continuous lower road");
        for(int i=3;i<7;i++)Check(level.platforms[i].yMin>level.winds[0].rect.yMax,"Upper platform "+i+" is entirely above wind");
        var p=new PlayerMotor();p.Reset(level,false);float furthest=0;
        for(int i=0;i<3600;i++){p.Step(level,new Tuning(),new Controls{move=1,dash=i%60==0},1f/120);furthest=Mathf.Max(furthest,p.position.x);}
        Check(furthest<level.winds[0].rect.xMax-100,"Running and repeated dash cannot force the lower road: "+furthest);
        Debug.Log("V5_LAYOUT_VERIFIED");
    }
}
