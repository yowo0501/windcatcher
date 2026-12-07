using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using Windcatcher;
using Stage = Windcatcher.Stage;

public static class DemoBuilder {
    [MenuItem("Windcatcher/Build Windows Demo")]
    public static void Build(){
        Directory.CreateDirectory("Assets/Scenes");
        var scene=File.Exists("Assets/Scenes/Windcatcher.unity")?EditorSceneManager.OpenScene("Assets/Scenes/Windcatcher.unity"):EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        if(UnityEngine.Object.FindObjectOfType<Camera>()==null){var camera=new GameObject("Camera").AddComponent<Camera>();camera.backgroundColor=Color.black;camera.clearFlags=CameraClearFlags.SolidColor;camera.orthographic=true;camera.gameObject.AddComponent<AudioListener>();}
        var game=UnityEngine.Object.FindObjectOfType<WindcatcherGame>();if(game==null)game=new GameObject("Windcatcher - Game").AddComponent<WindcatcherGame>();
        StageAssetBuilder.EnsureArt();StageAssetBuilder.EnsureWorld();game.editorStartStage=-1;game.editorStoryRoom=0;
        string config="Assets/Resources/MovementTuning.json";if(!File.Exists(config))File.WriteAllText(config,JsonUtility.ToJson(new Tuning(),true));
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/Windcatcher.unity");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/Windcatcher.unity",true)};
        PlayerSettings.companyName="Windcatcher Demo";PlayerSettings.productName="바람잡이";
        PlayerSettings.defaultScreenWidth=1440;PlayerSettings.defaultScreenHeight=810;PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.resizableWindow=true;PlayerSettings.runInBackground=true;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Standalone,ScriptingImplementation.Mono2x);
        AssetDatabase.Refresh();
        var audio=AssetImporter.GetAtPath("Assets/Resources/Windmill.mp3") as AudioImporter;
        if(audio!=null){var a=audio.defaultSampleSettings;a.loadType=AudioClipLoadType.Streaming;audio.defaultSampleSettings=a;audio.SaveAndReimport();}
        Verify();
        string output=Path.GetFullPath("../Windows/Windcatcher.exe");Directory.CreateDirectory(Path.GetDirectoryName(output));
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=new[]{"Assets/Scenes/Windcatcher.unity"},locationPathName=output,target=BuildTarget.StandaloneWindows64,options=BuildOptions.None});
        if(report.summary.result!=BuildResult.Succeeded)throw new Exception("Build failed: "+report.summary.result);
        Debug.Log("WINDCATCHER_BUILD_SUCCESS "+output);
    }
    static void Check(bool condition,string message){if(!condition)throw new Exception("CHECK FAILED: "+message);Debug.Log("PASS: "+message);}
    static void Sim(PlayerMotor p,Stage s,Tuning t,Controls c,int steps){for(int i=0;i<steps;i++){p.Step(s,t,c,1f/120);c.jump=c.dash=c.bottle=false;}}
    [MenuItem("Windcatcher/Verify Core Systems")]
    public static void Verify(){
        var t=new Tuning();var flat=new Stage(0,"test").P(0,40,4000);var p=new PlayerMotor();p.Reset(flat,true);
        Sim(p,flat,t,new Controls{move=1},120);Check(Mathf.Abs(p.velocity.x-100)<1,"base running reaches 100 px/s");
        float baseline=p.position.x;p.Reset(flat,true);Sim(p,flat,t,new Controls{move=1,dash=true},120);Check(p.position.x>baseline+80,"dash preserves added momentum");
        p.Reset(flat,true);Sim(p,flat,t,new Controls{jump=true,held=true},30);Check(p.position.y>70,"first jump gains height");
        Sim(p,flat,t,new Controls{jump=true,held=true,move=1},1);Check(p.jumps==2&&p.velocity.y>200,"double jump works in air");
        Sim(p,flat,t,new Controls{jump=true,held=true},1);Check(p.jumps==2,"no third jump");
        p.Reset(flat,true);flat.W(0,40,500,200,Vector2.right);Sim(p,flat,t,new Controls{bottle=true},25);
        Check(flat.winds[0].consumed&&p.stored==Vector2.right,"capture fills bottle and removes wind");
        Sim(p,flat,t,new Controls{bottle=true},1);Check(p.stored!=Vector2.zero&&p.action==0,"release requires airborne state");
        Sim(p,flat,t,new Controls{jump=true,held=true},1);Sim(p,flat,t,new Controls{bottle=true,held=true},30);
        Check(p.stored==Vector2.zero&&p.velocity.x>290,"release adds directional impulse and empties bottle");
        flat.Reset();p.Reset(flat,true);Check(!flat.winds[0].consumed&&p.stored==Vector2.zero,"respawn restores wind and clears bottle");
        p.position=new Vector2(100,220);p.velocity=new Vector2(0,-390);Sim(p,flat,t,new Controls(),120);Check(p.grounded&&Mathf.Abs(p.position.y-40)<.01f,"high speed landing cannot tunnel through ground");
        var levels=WorldData.Create();Check(levels.Count==13,"13 stages defined");foreach(var s in levels){Check(s.width>=900&&s.signs.Count>0,"stage "+s.number+" scrolls and has a tutorial sign");}
        Check(Resources.Load<AudioClip>("Windmill")!=null,"user music imported");Check(Resources.Load<Font>("Korean")!=null,"Korean font imported");
        Debug.Log("WINDCATCHER_CORE_VERIFICATION_PASSED");
    }
}
