using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using Windcatcher;
using ChildMotion = Windcatcher.ChildMotion;
public static class StageAssetBuilder {
    static string Root="Assets/Resources/Art/";
    static void PNG(Texture2D t,string name){string p=Root+name+".png";Directory.CreateDirectory(Path.GetDirectoryName(p));if(!File.Exists(p))File.WriteAllBytes(p,t.EncodeToPNG());}
    public static void EnsureArt(){
        PixelArt.Init();MeadowArt.Init(true);ChildArt.Init(true);
        PNG(PixelArt.sky,"Environment/Sky");PNG(PixelArt.cloud,"Environment/Cloud");PNG(PixelArt.tree,"Environment/Tree");PNG(PixelArt.dirt,"Environment/Stone");PNG(PixelArt.grass,"Environment/Moss");PNG(PixelArt.flower,"Environment/Flower");PNG(MeadowArt.vine,"Environment/Vine");PNG(MeadowArt.board,"Environment/Board");PNG(MeadowArt.moon,"Environment/Moon");PNG(MeadowArt.bush,"Environment/Bush");PNG(PixelArt.bottle,"Environment/Bottle");
        for(int m=0;m<13;m++)for(int f=0;f<12;f++)PNG(ChildArt.right[m*12+f],"Child/"+((ChildMotion)m)+"_"+f.ToString("00"));
        AssetDatabase.Refresh();
        foreach(var file in Directory.GetFiles(Root,"*.png",SearchOption.AllDirectories)){
            var path=file.Replace('\\','/');var importer=AssetImporter.GetAtPath(path) as TextureImporter;
            if(importer.textureType!=TextureImporterType.Sprite||!importer.isReadable){importer.textureType=TextureImporterType.Sprite;importer.spritePixelsPerUnit=1;importer.filterMode=FilterMode.Point;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.isReadable=true;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;importer.SaveAndReimport();}
        }
        Directory.CreateDirectory("Assets/Animations");
        for(int m=0;m<13;m++){
            string name=((ChildMotion)m).ToString(),path="Assets/Animations/"+name+".anim";
            var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>(path);bool fresh=clip==null;if(fresh)clip=new AnimationClip();clip.frameRate=m==2?18:m==7?60:m==8?36:12;var frames=new ObjectReferenceKeyframe[12];
            for(int f=0;f<12;f++)frames[f]=new ObjectReferenceKeyframe{time=f/clip.frameRate,value=AssetDatabase.LoadAssetAtPath<Sprite>(Root+"Child/"+name+"_"+f.ToString("00")+".png")};
            AnimationUtility.SetObjectReferenceCurve(clip,new EditorCurveBinding{path="",type=typeof(SpriteRenderer),propertyName="m_Sprite"},frames);
            var settings=AnimationUtility.GetAnimationClipSettings(clip);settings.loopTime=m==0||m==1||m==2||m==9;AnimationUtility.SetAnimationClipSettings(clip,settings);if(fresh)AssetDatabase.CreateAsset(clip,path);else EditorUtility.SetDirty(clip);
        }
        string controllerPath="Assets/Animations/Child.controller";
        if(!File.Exists(controllerPath)){var controller=AnimatorController.CreateAnimatorControllerAtPath(controllerPath);for(int m=0;m<13;m++){string name=((ChildMotion)m).ToString();var state=controller.layers[0].stateMachine.AddState(name);state.motion=AssetDatabase.LoadAssetAtPath<AnimationClip>("Assets/Animations/"+name+".anim");}}
        AssetDatabase.SaveAssets();
        ChildArt.Init();
        // Contact sheet for inspection and handoff, 13 motion rows × 12 frames.
        var sheet=new Texture2D(12*48,13*48,TextureFormat.RGBA32,false);sheet.SetPixels(new Color[12*48*13*48]);
        for(int m=0;m<13;m++)for(int f=0;f<12;f++)sheet.SetPixels(f*48,(12-m)*48,48,48,ChildArt.right[m*12+f].GetPixels());sheet.Apply();File.WriteAllBytes(Path.GetFullPath("../캐릭터_애니메이션_156프레임.png"),sheet.EncodeToPNG());
    }
    static StagePiece Piece(Transform parent,string name,PieceKind kind,Vector2 position,Vector2 size){var go=new GameObject(name);go.transform.SetParent(parent,false);go.transform.localPosition=position;var p=go.AddComponent<StagePiece>();p.kind=kind;p.size=size;return p;}
    public static void EnsureWorld(){
        var existing=UnityEngine.Object.FindObjectOfType<WorldAuthoring>();
        if(existing!=null){
            var child=existing.transform.Find("Child • Animation Preview");
            if(child!=null){var animator=child.GetComponent<Animator>();if(animator==null)animator=child.gameObject.AddComponent<Animator>();animator.runtimeAnimatorController=AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animations/Child.controller");child.localScale=Vector3.one*(38f/48);}
            return;
        }
        var world=new GameObject("World • EDIT STAGES HERE").AddComponent<WorldAuthoring>();
        AddSections(world);
        var preview=new GameObject("Child • Animation Preview");preview.transform.SetParent(world.transform,false);preview.transform.position=new Vector3(48,56,0);preview.transform.localScale=Vector3.one*(32f/48);preview.AddComponent<SpriteRenderer>().sprite=AssetDatabase.LoadAssetAtPath<Sprite>(Root+"Child/Idle_00.png");preview.AddComponent<Animator>().runtimeAnimatorController=AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animations/Child.controller");
    }
    public static void AddSections(WorldAuthoring world){
        foreach(var s in WorldData.Create())AddSection(world,s);
    }
    public static void AddSection(WorldAuthoring world,Stage s){
            var go=new GameObject(s.number.ToString("00")+" • "+s.title);go.transform.SetParent(world.transform,false);go.transform.localPosition=new Vector3((s.number-1)%3*2600,-((s.number-1)/3)*800,0);var root=go.AddComponent<StageAuthoring>();root.number=s.number;root.stageTitle=s.title;root.width=s.width;
            int n=0;foreach(var r in s.platforms)RefreshPiece(Piece(go.transform,"Platform "+(++n),PieceKind.Platform,r.position,r.size));
            n=0;foreach(var w in s.winds){var p=Piece(go.transform,"Wind "+(++n),PieceKind.Wind,w.rect.position,w.rect.size);p.windDirection=w.direction;p.windStrength=w.strength;RefreshPiece(p);}
            for(int i=0;i<s.signs.Count;i++){var p=Piece(go.transform,"Picture sign "+(i+1),PieceKind.Sign,s.signs[i].position,new Vector2(120,72));p.lesson=PictorialGuide.For(s.number,i);RefreshPiece(p);}
            foreach(var route in s.patrols)RefreshPiece(Piece(go.transform,"Patrol",PieceKind.Patrol,route.position,new Vector2(route.width,12)));
            n=0;foreach(var r in s.thorns)RefreshPiece(Piece(go.transform,"Thorn "+(++n),PieceKind.Thorn,r.position,r.size));
            var spawn=Piece(go.transform,"Spawn",PieceKind.Spawn,s.spawn,Vector2.one);RefreshPiece(spawn);
    }
    public static void RefreshPiece(StagePiece p){
        var child=p.transform.Find("Visual");if(child==null){var go=new GameObject("Visual");go.transform.SetParent(p.transform,false);child=go.transform;}
        var r=child.GetComponent<SpriteRenderer>();if(r==null)r=child.gameObject.AddComponent<SpriteRenderer>();
        string asset=p.kind==PieceKind.Sign?"Board":p.kind==PieceKind.Spawn?"Flower":p.kind==PieceKind.Wind?"Cloud":"Stone";
        r.sprite=AssetDatabase.LoadAssetAtPath<Sprite>(Root+"Environment/"+asset+".png");
        if(p.kind==PieceKind.Sign){child.localPosition=new Vector3(0,88,0);child.localScale=new Vector3(.5f,.5f,1);}
        else if(p.kind==PieceKind.Spawn){child.localPosition=Vector3.zero;child.localScale=Vector3.one*.4f;}
        else{child.localPosition=p.size/2;child.localScale=new Vector3(p.size.x/r.sprite.rect.width,p.size.y/r.sprite.rect.height,1);}
        r.color=p.kind==PieceKind.Wind?new Color(.6f,.95f,1,.28f):p.kind==PieceKind.Thorn?new Color(1,.5f,.5f):Color.white;
    }
}


