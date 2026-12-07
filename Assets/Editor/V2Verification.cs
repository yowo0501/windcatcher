using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Windcatcher;
public static class V2Verification {
    static void Check(bool ok,string message){if(!ok)throw new Exception(message);Debug.Log("V2 PASS: "+message);}
    public static void Run(){
        EditorSceneManager.OpenScene("Assets/Scenes/Windcatcher.unity");var world=UnityEngine.Object.FindObjectOfType<WorldAuthoring>();Check(world!=null,"editable world exists");
        var data=world.Read();var defaults=WorldData.Create();Check(data.Count==13,"13 authored stages load");
        for(int i=0;i<13;i++){Check(data[i].platforms.Count==defaults[i].platforms.Count&&data[i].winds.Count==defaults[i].winds.Count,"stage "+(i+1)+" geometry preserved");foreach(var sign in data[i].signs)Check(sign.customLesson,"pictorial sign serialized");}
        var first=world.GetComponentInChildren<StageAuthoring>();var piece=first.GetComponentInChildren<StagePiece>();var original=piece.transform.localPosition;var before=first.Read().platforms[0].x;piece.transform.localPosition+=Vector3.right*13;Check(Mathf.Abs(first.Read().platforms[0].x-before-13)<.01f,"moving a scene object changes gameplay geometry");piece.transform.localPosition=original;
        Check(Directory.GetFiles("Assets/Resources/Art/Child","*.png").Length==156,"156 editable character PNG frames");Check(Directory.GetFiles("Assets/Animations","*.anim").Length==13,"13 native animation clips");
        foreach(var file in Directory.GetFiles("Assets/Resources/Art/Child","*.png")){var ti=AssetImporter.GetAtPath(file.Replace('\\','/')) as TextureImporter;Check(ti.filterMode==FilterMode.Point&&ti.isReadable,"pixel import "+Path.GetFileName(file));}
        DemoBuilder.Verify();Debug.Log("V2_VERIFICATION_COMPLETE");
    }
}
