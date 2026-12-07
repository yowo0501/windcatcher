using UnityEngine;

namespace Windcatcher {
    // Row order matches the 56px pose cells in Art/CliffSequence.
    public static class CliffSequence {
        public enum Pose { Look, Startle, Sweat, Tiptoe, Sprint, Skid, Sit, Think, Reach, Uncork, Inhale, Seal, Shake, Open, Flight, Sprawl, Recover, Wonder, Stow }
        static readonly float[] starts={0,5,7,8.6f,10.5f,11.35f,12.05f,12.9f,14.1f,15.3f,16.2f,20.2f,21,22.5f,23.4f,24.85f,26.85f,28.15f,31.15f};
        public const float Duration=32.15f;
        public const float PixelSize=38f/48f; // Same world-space pixel size as the playable child.
        public static Rect FrameBounds(Vector2 feet){
            const int cell=56, pivotX=28, pivotY=50; // Pivot measured from upper left.
            return new Rect(feet.x-pivotX*PixelSize,feet.y-(cell-pivotY)*PixelSize,cell*PixelSize,cell*PixelSize);
        }
        static Texture2D sheet;
        public static float Start(Pose pose)=>starts[(int)pose];
        public static Pose At(float time){
            for(int i=starts.Length-1;i>=0;i--)if(time>=starts[i])return (Pose)i;
            return Pose.Look;
        }
        public static float Progress(Pose pose,float time){
            int i=(int)pose;
            return Mathf.InverseLerp(starts[i],i+1<starts.Length?starts[i+1]:Duration,time);
        }
        public static float Overview(float t){
            return Mathf.SmoothStep(0,1,Mathf.InverseLerp(.35f,1.65f,t))*(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(3.35f,5,t)));
        }
        public static void Draw(Rect rect,float time){
            if(sheet==null)sheet=Resources.Load<Texture2D>("Art/CliffSequence");
            Pose pose=At(time);
            float q=Progress(pose,time);
            int cycles=pose==Pose.Sprint||pose==Pose.Inhale?3:pose==Pose.Tiptoe||pose==Pose.Sweat||pose==Pose.Shake||pose==Pose.Wonder?2:1;
            int col=Mathf.Min((int)(q*8*cycles),8*cycles-1)%8;
            float rowHeight=1f/starts.Length;
            GUI.DrawTextureWithTexCoords(rect,sheet,new Rect(col/8f,1-((int)pose+1)*rowHeight,.125f,rowHeight));
        }
    }
}
