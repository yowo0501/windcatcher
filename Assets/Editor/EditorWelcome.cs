using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Windcatcher;
public static class EditorWelcome {
    public static void Open(){
        EditorSceneManager.OpenScene("Assets/Scenes/Windcatcher.unity");
        EditorApplication.delayCall+=()=>{
            WindcatcherStageWindow.Open();
            var stages=Object.FindObjectsOfType<StageAuthoring>();foreach(var s in stages)if(s.number==1){Selection.activeGameObject=s.gameObject;var view=SceneView.lastActiveSceneView;if(view!=null){view.in2DMode=true;view.Frame(new Bounds(s.transform.position+new Vector3(270,100,0),new Vector3(620,340,1)),false);}break;}
        };
    }
}
