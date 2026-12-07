using UnityEngine;
namespace Windcatcher {
    public enum PieceKind { Platform, Wind, Sign, Thorn, Spawn, Patrol }
    [ExecuteAlways] public class StagePiece : MonoBehaviour {
        public PieceKind kind;
        public Vector2 size=new Vector2(100,30);
        public Vector2 windDirection=Vector2.right; public float windStrength=1;
        public Lesson lesson;
        void OnDrawGizmos(){
            Gizmos.color=kind==PieceKind.Platform?new Color(.5f,.8f,.7f,.5f):kind==PieceKind.Wind?new Color(.5f,.85f,1,.5f):new Color(1,.8f,.4f,.7f);
            if(kind==PieceKind.Platform||kind==PieceKind.Wind||kind==PieceKind.Thorn){Gizmos.matrix=transform.localToWorldMatrix;Gizmos.DrawWireCube(new Vector3(size.x/2,size.y/2,0),new Vector3(size.x,size.y,0));Gizmos.matrix=Matrix4x4.identity;}
            else Gizmos.DrawWireSphere(transform.position,5);
        }
    }
}
