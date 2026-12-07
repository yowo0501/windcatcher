using UnityEditor;
using UnityEngine;
using Windcatcher;
[CustomEditor(typeof(StagePiece))]
public class StagePieceEditor : Editor {
    public override void OnInspectorGUI(){EditorGUI.BeginChangeCheck();DrawDefaultInspector();if(EditorGUI.EndChangeCheck())StageAssetBuilder.RefreshPiece((StagePiece)target);EditorGUILayout.HelpBox("Move with W. Resize with the top-right scene handle or Size. Changes are read when Play begins. Save the scene to keep changes.",MessageType.Info);}
    void OnSceneGUI(){var p=(StagePiece)target;if(p.kind==PieceKind.Sign||p.kind==PieceKind.Spawn)return;
        Vector3 corner=p.transform.TransformPoint(p.size);EditorGUI.BeginChangeCheck();Vector3 updated=Handles.FreeMoveHandle(corner,HandleUtility.GetHandleSize(corner)*.08f,Vector3.one,Handles.RectangleHandleCap);
        if(EditorGUI.EndChangeCheck()){Undo.RecordObject(p,"Resize stage piece");Vector3 local=p.transform.InverseTransformPoint(updated);p.size=new Vector2(Mathf.Max(1,Mathf.Round(local.x)),Mathf.Max(1,Mathf.Round(local.y)));EditorUtility.SetDirty(p);StageAssetBuilder.RefreshPiece(p);}
        Handles.Label(corner+Vector3.up*5,p.kind+" "+p.size.x+" × "+p.size.y);
    }
}
