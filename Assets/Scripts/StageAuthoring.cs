using UnityEngine;
namespace Windcatcher {
    public class StageAuthoring : MonoBehaviour {
        [Range(0,65)] public int number=1;
        public int storyRoom; // 0 numbered stage, 1 prologue, 2 bottle clearing
        public string stageTitle;
        public float width=1400;
        public Stage Read(){
            var s=new Stage(number,stageTitle,width);
            foreach(var p in GetComponentsInChildren<StagePiece>()){
                Vector2 xy=transform.InverseTransformPoint(p.transform.position);Vector2 wh=Vector2.Scale(p.size,p.transform.localScale);
                switch(p.kind){
                    case PieceKind.Platform:s.platforms.Add(new Rect(xy,wh));break;
                    case PieceKind.Wind:s.winds.Add(new WindArea(xy.x,xy.y,wh.x,wh.y,p.windDirection.normalized){strength=p.windStrength});break;
                    case PieceKind.Sign:s.signs.Add(new Sign(xy.x,xy.y,""){lesson=p.lesson,customLesson=true});break;
                    case PieceKind.Thorn:s.thorns.Add(new Rect(xy,wh));break;
                    case PieceKind.Patrol:s.Patrol(xy.x,xy.y,wh.x);break;
                    case PieceKind.Spawn:s.spawn=xy;break;
                }
            }return s;
        }
    }
}
