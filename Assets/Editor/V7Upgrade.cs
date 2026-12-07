using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using Windcatcher;
public static class V7Upgrade {
    [MenuItem("Windcatcher/Build New Story Animations")]
    public static void Run(){
        string source="Assets/Resources/ArtV7/StorySheet.png",folder="Assets/Resources/ArtV7/Frames";
        AssetDatabase.Refresh();Import(source);var sheet=AssetDatabase.LoadAssetAtPath<Texture2D>(source);
        Directory.CreateDirectory(folder);float scale=34f/(sheet.height/6f*.87f);
        for(int row=0;row<6;row++)for(int col=0;col<6;col++){
            int x0=Mathf.RoundToInt(col*sheet.width/6f),x1=Mathf.RoundToInt((col+1)*sheet.width/6f);
            int y0=Mathf.RoundToInt((5-row)*sheet.height/6f),y1=Mathf.RoundToInt((6-row)*sheet.height/6f);
            int bottom=y1;
            for(int y=y0;y<y1;y++)for(int x=x0;x<x1;x++)if(Visible(sheet.GetPixel(x,y)))bottom=Mathf.Min(bottom,y);
            var frame=new Texture2D(48,48,TextureFormat.RGBA32,false);frame.SetPixels(new Color[48*48]);
            for(int y=0;y<48;y++)for(int x=0;x<48;x++){
                int sx=Mathf.RoundToInt((x-24)/scale+(x0+x1)/2f),sy=Mathf.RoundToInt((y-4)/scale+bottom);
                if(sx<x0||sx>=x1||sy<y0||sy>=y1)continue;
                var c=sheet.GetPixel(sx,sy);if(Visible(c)){c.a=1;frame.SetPixel(x,y,c);}
            }
            frame.Apply();File.WriteAllBytes(folder+"/"+(row*6+col).ToString("00")+".png",frame.EncodeToPNG());UnityEngine.Object.DestroyImmediate(frame);
        }
        AssetDatabase.Refresh();foreach(var f in Directory.GetFiles(folder,"*.png"))Import(f.Replace('\\','/'));
        Directory.CreateDirectory("Assets/Animations/Story");
        for(int row=0;row<6;row++){
            string path="Assets/Animations/Story/"+((StoryMotion)row)+".anim";
            var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>(path);bool fresh=clip==null;if(fresh)clip=new AnimationClip();clip.frameRate=row==1?12:row==5?2:6;
            var keys=new ObjectReferenceKeyframe[6];for(int f=0;f<6;f++)keys[f]=new ObjectReferenceKeyframe{time=f/clip.frameRate,value=AssetDatabase.LoadAssetAtPath<Sprite>(folder+"/"+(row*6+f).ToString("00")+".png")};
            AnimationUtility.SetObjectReferenceCurve(clip,new EditorCurveBinding{path="",type=typeof(SpriteRenderer),propertyName="m_Sprite"},keys);
            var settings=AnimationUtility.GetAnimationClipSettings(clip);settings.loopTime=row==1||row==5;AnimationUtility.SetAnimationClipSettings(clip,settings);
            if(fresh)AssetDatabase.CreateAsset(clip,path);else EditorUtility.SetDirty(clip);
        }
        AssetDatabase.SaveAssets();CinematicArt.Init();
        foreach(var f in CinematicArt.frames)if(f==null)throw new Exception("Missing story frame");
        if(GameBindings.Jump!=KeyCode.UpArrow||GameBindings.Bottle!=KeyCode.Space||GameBindings.Skip!=KeyCode.Return)throw new Exception("Input mapping regression");
        Debug.Log("V7_ART_BINDINGS_VERIFIED 36 frames, six animations; Up jump, Space bottle, Return skip");
        DemoBuilder.Build();
    }
    static bool Visible(Color c){return c.a>.5f&&!(c.r>.8f&&c.g<.2f&&c.b<.2f);}
    static void Import(string path){var i=AssetImporter.GetAtPath(path) as TextureImporter;i.textureType=TextureImporterType.Sprite;i.spritePixelsPerUnit=1;i.isReadable=true;i.mipmapEnabled=false;i.alphaIsTransparency=true;i.filterMode=FilterMode.Point;i.maxTextureSize=2048;i.textureCompression=TextureImporterCompression.Uncompressed;i.SaveAndReimport();}
}
