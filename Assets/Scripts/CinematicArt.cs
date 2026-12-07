using UnityEngine;
namespace Windcatcher {
    public enum StoryMotion { Knockback,Tremble,Recover,Retrieve,Startle,Inspect }
    public static class CinematicArt {
        public static Texture2D[] frames=new Texture2D[36];
        public static void Init(){for(int i=0;i<36;i++)frames[i]=Resources.Load<Texture2D>("ArtV7/Frames/"+i.ToString("00"));}
        public static Texture2D Frame(StoryMotion motion,float progress,bool loop=false){int f=loop?(int)(Mathf.Max(0,progress)*6)%6:Mathf.Clamp((int)(progress*6),0,5);return frames[(int)motion*6+f];}
    }
}
