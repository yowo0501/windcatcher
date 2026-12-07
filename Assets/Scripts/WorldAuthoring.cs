using System.Collections.Generic;
using UnityEngine;
namespace Windcatcher {
    public class WorldAuthoring : MonoBehaviour {
        public List<Stage> Read(){var result=new List<Stage>();foreach(var s in GetComponentsInChildren<StageAuthoring>())if(s.storyRoom==0)result.Add(s.Read());result.Sort((a,b)=>a.number.CompareTo(b.number));return result;}
        public Stage ReadStory(int room){foreach(var s in GetComponentsInChildren<StageAuthoring>())if(s.storyRoom==room)return s.Read();return room==1?StoryWorld.Prologue():StoryWorld.Clearing();}
        public void HidePreviews(){foreach(var r in GetComponentsInChildren<SpriteRenderer>())r.enabled=false;}
    }
}
