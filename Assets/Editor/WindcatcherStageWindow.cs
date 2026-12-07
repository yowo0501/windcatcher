using UnityEditor;
using UnityEngine;
using Windcatcher;
public class WindcatcherStageWindow : EditorWindow {
    int chosen;
    [MenuItem("Windcatcher/Stage Editor")]
    public static void Open(){GetWindow<WindcatcherStageWindow>("Windcatcher Stages").Show();}
    void OnGUI(){
        GUILayout.Label("바람잡이 스테이지 편집",EditorStyles.boldLabel);
        var stages=FindObjectsOfType<StageAuthoring>();System.Array.Sort(stages,(a,b)=>a.number.CompareTo(b.number));
        if(stages.Length==0){EditorGUILayout.HelpBox("Open Assets/Scenes/Windcatcher.unity",MessageType.Info);return;}
        string[] names=new string[stages.Length];for(int i=0;i<names.Length;i++)names[i]=(stages[i].storyRoom==0?Campaign.Label(stages[i].number-1):"이야기 공간")+"  "+stages[i].stageTitle;
        chosen=EditorGUILayout.Popup("Stage",Mathf.Clamp(chosen,0,stages.Length-1),names);
        if(GUILayout.Button("Scene 창에서 보기")){Selection.activeGameObject=stages[chosen].gameObject;if(SceneView.lastActiveSceneView!=null){SceneView.lastActiveSceneView.in2DMode=true;SceneView.lastActiveSceneView.Frame(new Bounds(stages[chosen].transform.position+new Vector3(300,130,0),new Vector3(650,370,1)),false);}}
        EditorGUILayout.HelpBox("Hierarchy에서 Platform / Wind / Picture sign을 선택하세요. W로 위치를 이동하고 Size로 크기를 수정합니다. Play 시작 시 변경 사항이 반영됩니다. Ctrl+S로 장면을 저장하세요.",MessageType.Info);
        if(GUILayout.Button("선택한 스테이지 플레이")){var game=FindObjectOfType<WindcatcherGame>();game.editorStoryRoom=stages[chosen].storyRoom;game.editorStartStage=stages[chosen].number-1;EditorUtility.SetDirty(game);EditorApplication.isPlaying=true;}
        if(GUILayout.Button("처음부터 플레이")){var game=FindObjectOfType<WindcatcherGame>();game.editorStartStage=-1;game.editorStoryRoom=0;EditorUtility.SetDirty(game);EditorApplication.isPlaying=true;}
    }
}
