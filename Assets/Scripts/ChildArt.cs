using UnityEngine;
namespace Windcatcher {
    public enum ChildMotion { Idle, Walk, Run, Rise, Fall, Land, Dash, Capture, Release, Sleep, Stretch, Surprise, Pickup }
    public static class ChildArt {
        public const int Frames=12, Size=48;
        public static Texture2D[] right,left;
        static Texture2D t;
        static Color C(string h){Color c;ColorUtility.TryParseHtmlString("#"+h,out c);return c;}
        static void P(int x,int y,string h){if(x>=0&&y>=0&&x<48&&y<48)t.SetPixel(x,y,C(h));}
        static void R(int x,int y,int w,int h,string c){for(int j=y;j<y+h;j++)for(int i=x;i<x+w;i++)P(i,j,c);}
        static void E(int x,int y,int rx,int ry,string c){for(int j=-ry;j<=ry;j++)for(int i=-rx;i<=rx;i++)if(i*i/(float)(rx*rx)+j*j/(float)(ry*ry)<=1)P(x+i,y+j,c);}
        static void L(int x,int y,int xx,int yy,int w,string c){int steps=Mathf.Max(Mathf.Abs(xx-x),Mathf.Abs(yy-y));for(int n=0;n<=steps;n++){float a=steps==0?0:(float)n/steps;R(Mathf.RoundToInt(Mathf.Lerp(x,xx,a)),Mathf.RoundToInt(Mathf.Lerp(y,yy,a)),w,w,c);}}
        public static int Frame(ChildMotion m,float seconds,float fps=12){return (int)m*Frames+(int)(Mathf.Max(seconds,0)*fps)%Frames;}
        public static void Init(bool generatedOnly=false){
            right=new Texture2D[13*Frames];left=new Texture2D[right.Length];
            for(int motion=0;motion<13;motion++)for(int f=0;f<Frames;f++){
                int k=motion*Frames+f;t=new Texture2D(48,48,TextureFormat.RGBA32,false);t.filterMode=FilterMode.Point;t.wrapMode=TextureWrapMode.Clamp;t.SetPixels(new Color[48*48]);Draw((ChildMotion)motion,f);t.Apply();
                var imported=generatedOnly?null:Resources.Load<Texture2D>("Art/Child/"+((ChildMotion)motion)+"_"+f.ToString("00"));right[k]=imported!=null?imported:t;
                var flip=new Texture2D(48,48,TextureFormat.RGBA32,false);flip.filterMode=FilterMode.Point;flip.wrapMode=TextureWrapMode.Clamp;
                for(int y=0;y<48;y++)for(int x=0;x<48;x++)flip.SetPixel(x,y,right[k].GetPixel(47-x,y));flip.Apply();left[k]=flip;
            }
        }
        static void Draw(ChildMotion m,int f){
            float phase=f/12f*Mathf.PI*2,s=Mathf.Sin(phase);int bob=0,lean=0;
            bool moving=m==ChildMotion.Walk||m==ChildMotion.Run;
            if(moving)bob=Mathf.RoundToInt(Mathf.Abs(s)*(m==ChildMotion.Run?2:1));
            if(m==ChildMotion.Idle)bob=f<6?0:1;
            if(m==ChildMotion.Dash)lean=4;
            if(m==ChildMotion.Capture)lean=(int)(f/4);
            if(m==ChildMotion.Release)lean=-Mathf.RoundToInt(Mathf.Sin(f/11f*Mathf.PI)*3);
            if(m==ChildMotion.Land)bob=-Mathf.RoundToInt(Mathf.Sin(f/11f*Mathf.PI)*3);
            if(m==ChildMotion.Pickup)bob=-Mathf.RoundToInt(Mathf.Sin(f/11f*Mathf.PI)*4);
            string outline="684c53",hair="ffe3a4",hairShade="e9b979",shine="fff3c9",skin="ffdfbf";
            if(m==ChildMotion.Sleep){
                // Curled silhouette, closed eyes and a softly rising blanket-like sweater.
                int breathe=f<6?0:1;E(25,10,16,8,outline);E(26,11,14,7,"fff1cf");E(12,13+breathe,10,9,outline);E(12,14+breathe,9,8,hair);E(15,12+breathe,7,6,skin);E(8,18+breathe,7,5,shine);L(13,13+breathe,17,12+breathe,1,outline);R(18,10,3,1,"e8a69b");E(36,8,5,3,"d49057");R(25,14,9,3,"e78944");return;
            }
            int stride=moving?Mathf.RoundToInt(s*(m==ChildMotion.Run?5:3)):0;
            int legY=m==ChildMotion.Rise?3:m==ChildMotion.Fall?1:0;
            // Arms and boots are independently posed, not a rigid translated sprite.
            L(20,11+bob,18+stride,5+legY,4,outline);L(27,11+bob,28-stride,5+legY,4,outline);
            L(21,10+bob,19+stride,6+legY,2,skin);L(28,10+bob,29-stride,6+legY,2,skin);
            E(20+stride,4+legY,5,3,outline);E(20+stride,5+legY,4,2,"cf9658");R(18+stride,6+legY,4,1,"f8ce84");
            E(29-stride,4+legY,5,3,outline);E(29-stride,5+legY,4,2,"cf9658");R(27-stride,6+legY,4,1,"f8ce84");
            E(24+lean,16+bob,11,10,outline);E(24+lean,17+bob,10,9,"fff0cc");E(23+lean,19+bob,8,7,"fff6db");R(17+lean,8+bob,15,3,"d9bb91");R(19+lean,8+bob,4,2,"a48a77");R(27+lean,8+bob,4,2,"a48a77");
            // Orange scarf with a delayed waving tail.
            int tail=Mathf.RoundToInt(Mathf.Sin(phase+.8f)*2);
            L(19+lean,23+bob,8,23+bob+tail,3,outline);L(18+lean,24+bob,8,24+bob+tail,2,"eb9b48");R(6,23+bob+tail,4,3,"ffd17c");
            E(24+lean,25+bob,10,4,outline);E(25+lean,26+bob,9,3,"ed9446");R(20+lean,27+bob,10,1,"ffca78");
            int armSwing=moving?Mathf.RoundToInt(s*4):0;
            int handX=34+lean,handY=16+bob+armSwing;
            if(m==ChildMotion.Rise||m==ChildMotion.Fall)handY=24+bob;
            if(m==ChildMotion.Stretch)handY=25+Mathf.RoundToInt(Mathf.Sin(f/11f*Mathf.PI)*13);
            if(m==ChildMotion.Surprise)handY=28;
            if(m==ChildMotion.Capture||m==ChildMotion.Release){handX=37;handY=22+f/4;}
            if(m==ChildMotion.Pickup){handX=35;handY=10+bob;}
            L(31+lean,22+bob,handX,handY,5,outline);L(32+lean,23+bob,handX,handY+1,3,"fff0cd");E(handX+1,handY,3,3,outline);E(handX+1,handY+1,2,2,skin);
            int otherY=m==ChildMotion.Stretch?handY:17+bob-armSwing;
            L(16+lean,22+bob,12+lean,otherY,4,outline);L(16+lean,23+bob,12+lean,otherY+1,2,"fff0cd");E(13+lean,otherY,3,3,outline);E(13+lean,otherY+1,2,2,skin);
            // Large head and fluffy asymmetrical pale hair, based on the supplied child reference.
            int hx=24+lean,hy=33+bob;
            E(hx,hy,14,12,outline);E(hx,hy+1,13,11,hairShade);
            E(hx+2,hy-2,10,8,skin);E(hx+4,hy-1,8,7,"ffe9ca");
            E(hx-8,hy+5,9,7,outline);E(hx-8,hy+6,8,6,hair);E(hx-1,hy+9,10,5,outline);E(hx-1,hy+10,9,4,hair);
            E(hx-11,hy,6,7,outline);E(hx-11,hy+1,5,6,hair);E(hx+9,hy+6,5,5,hair);
            E(hx-6,hy+5,9,5,shine);E(hx-8,hy+1,6,4,hair);E(hx+1,hy+8,6,3,shine);
            L(hx+3,hy+7,hx+5,hy+2,2,hairShade);L(hx+3,hy+8,hx+4,hy+3,1,shine);
            // Cowlick bends with the run cycle.
            L(hx-2,hy+11,hx+1+(moving?Mathf.RoundToInt(s):0),hy+14,1,outline);R(hx,hy+13,3,1,hair);
            bool blink=m==ChildMotion.Idle&&(f==9||f==10)||m==ChildMotion.Stretch&&f>3&&f<9;
            if(blink){L(hx+1,hy-1,hx+4,hy-2,1,outline);L(hx+8,hy-1,hx+10,hy-2,1,outline);}
            else{E(hx+2,hy-1,2,3,outline);E(hx+9,hy-1,2,3,outline);R(hx+2,hy-2,2,3,"b97c38");R(hx+9,hy-2,2,3,"b97c38");P(hx+2,hy,"fffdf1");P(hx+9,hy,"fffdf1");}
            R(hx-2,hy-5,3,2,"efb6a5");R(hx+10,hy-5,3,2,"efb6a5");
            if(m==ChildMotion.Surprise)E(hx+6,hy-6,1,2,outline);else{R(hx+5,hy-6,3,1,"b97a70");if(f%4<2)P(hx+7,hy-5,"b97a70");}
            if(m==ChildMotion.Capture||m==ChildMotion.Release||m==ChildMotion.Pickup){R(39,handY,6,9,outline);R(40,handY+1,4,7,"b1e6d3");R(40,handY+8,4,3,"dab277");R(40,handY+3,1,4,"f4ffeb");}
        }
    }
}
