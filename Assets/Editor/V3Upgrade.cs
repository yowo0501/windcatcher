using System;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using Windcatcher;
public static class V3Upgrade {
    const string Root="Assets/Resources/ArtV3/";
    static Texture2D Load(string path){var t=new Texture2D(2,2,TextureFormat.RGBA32,false);t.LoadImage(File.ReadAllBytes(path));return t;}
    static Texture2D New(int w,int h){var t=new Texture2D(w,h,TextureFormat.RGBA32,false);t.SetPixels(new Color[w*h]);return t;}
    static RectInt Bounds(Texture2D t,int col,int row,int cols,int rows){
        int x0=col*t.width/cols,x1=(col+1)*t.width/cols,y0=(rows-1-row)*t.height/rows,y1=(rows-row)*t.height/rows;
        int l=x1,r=x0,b=y1,u=y0;
        for(int y=y0;y<y1;y++)for(int x=x0;x<x1;x++)if(t.GetPixel(x,y).a>.6f){l=Math.Min(l,x);r=Math.Max(r,x);b=Math.Min(b,y);u=Math.Max(u,y);}
        return new RectInt(l,b,Math.Max(1,r-l+1),Math.Max(1,u-b+1));
    }
    static Color Cut(Color c){if(c.a<=.6f)return Color.clear;c.a=1;return c;}
    static Texture2D Crop(Texture2D t,RectInt b,int w,int h){var o=New(w,h);for(int y=0;y<h;y++)for(int x=0;x<w;x++)o.SetPixel(x,y,Cut(t.GetPixel(b.x+Math.Min(b.width-1,(int)((x+.5f)*b.width/w)),b.y+Math.Min(b.height-1,(int)((y+.5f)*b.height/h)))));o.Apply();return o;}
    static void Save(Texture2D t,string path){Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllBytes(path,t.EncodeToPNG());}
    static Texture2D[] Frames(Texture2D sheet){
        var bounds=new RectInt[16];float scale=1;
        for(int i=0;i<16;i++){bounds[i]=Bounds(sheet,i%4,i/4,4,4);scale=Math.Min(scale,Math.Min(44f/bounds[i].height,46f/bounds[i].width));}
        var result=new Texture2D[16];
        for(int i=0;i<16;i++){var b=bounds[i];int w=Math.Max(1,Mathf.RoundToInt(b.width*scale)),h=Math.Max(1,Mathf.RoundToInt(b.height*scale));var crop=Crop(sheet,b,w,h);var t=New(48,48);t.SetPixels((48-w)/2,2,w,h,crop.GetPixels());t.Apply();result[i]=t;}
        return result;
    }
    static void Import(){AssetDatabase.Refresh();foreach(var root in new[]{Root,"Assets/Resources/Art/Child/","Assets/Resources/Art/Environment/"})foreach(string p in Directory.GetFiles(root,"*.png")){
        var i=(TextureImporter)AssetImporter.GetAtPath(p);i.textureType=TextureImporterType.Sprite;i.spritePixelsPerUnit=1;i.filterMode=FilterMode.Point;i.textureCompression=TextureImporterCompression.Uncompressed;i.isReadable=true;i.mipmapEnabled=false;i.alphaIsTransparency=true;i.maxTextureSize=2048;i.SaveAndReimport();
    }}
    [MenuItem("Windcatcher/Apply V3 Art and Stage Migration")]
    public static void Run(){
        var movement=Frames(Load(Root+"MovementSheet.png"));var action=Frames(Load(Root+"ActionSheet.png"));
        var preview=New(8*192,4*192);var background=new Color(.82f,.88f,.85f,1);var pixels=preview.GetPixels();for(int i=0;i<pixels.Length;i++)pixels[i]=background;preview.SetPixels(pixels);
        for(int i=0;i<32;i++){var frame=i<16?movement[i]:action[i-16];for(int y=0;y<48;y++)for(int x=0;x<48;x++){var c=frame.GetPixel(x,y);if(c.a<.5f)continue;for(int sy=0;sy<4;sy++)for(int sx=0;sx<4;sx++)preview.SetPixel((i%8)*192+x*4+sx,(3-i/8)*192+y*4+sy,c);}}
        preview.Apply();Save(preview,Path.GetFullPath("../Art_v3/게임용_주인공_32포즈.png"));
        int[][] map={new[]{0,1,2,3},new[]{4,5,6,7,8,9,10,11},new[]{4,5,6,7,8,9,10,11},new[]{13},new[]{14},new[]{15,15,0},new[]{6,7,8},new[]{0,1,2,3},new[]{4,5,6,7},new[]{8},new[]{9,10,11},new[]{12,14,15},new[]{13,13,14}};
        for(int m=0;m<13;m++)for(int f=0;f<12;f++){var source=m>=7?action:movement;Save(source[map[m][f*map[m].Length/12]],"Assets/Resources/Art/Child/"+((ChildMotion)m)+"_"+f.ToString("00")+".png");}
        var env=Load(Root+"EnvironmentSheet.png");string[] names={"Tree","LeaningTree","Windmill","Flowers","Platform","Board"};
        var props=Load(Root+"PropsSheet.png");for(int i=0;i<8;i++){var b=Bounds(props,i%4,i/4,4,2);Save(Crop(props,b,i<4?24:64,i<4?32:64),Root+"Prop"+i+".png");}
        Texture2D platform=null;
        for(int i=0;i<6;i++){var b=Bounds(env,i%3,i/3,3,2);int w=i==5?240:192,h=Mathf.RoundToInt(w*b.height/(float)b.width);var asset=Crop(env,b,w,h);Save(asset,Root+names[i]+".png");if(i==4)platform=asset;}
        Save(Crop(platform,new RectInt(10,4,platform.width-20,platform.height/2),64,64),Root+"Earth.png");
        Save(Crop(platform,new RectInt(0,platform.height*2/3,platform.width,platform.height/3),64,24),Root+"Grass.png");
        foreach(var pair in new[]{new[]{"Tree","Tree"},new[]{"Earth","Stone"},new[]{"Grass","Moss"},new[]{"Board","Board"},new[]{"Flowers","Flower"},new[]{"Flowers","Bush"}})File.Copy(Root+pair[0]+".png","Assets/Resources/Art/Environment/"+pair[1]+".png",true);
        Import();StageAssetBuilder.EnsureArt();
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/Windcatcher.unity");var world=UnityEngine.Object.FindObjectOfType<WorldAuthoring>();if(world!=null)UnityEngine.Object.DestroyImmediate(world.gameObject);
        StageAssetBuilder.EnsureWorld();var game=UnityEngine.Object.FindObjectOfType<WindcatcherGame>();game.tuning=new Tuning();game.editorStartStage=-1;
        EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
        Debug.Log("V3_ART_AND_13_STAGES_READY");
        DemoBuilder.Build();RouteVerification.Run();V2Verification.Run();LaunchVerification.Run();
    }
}

