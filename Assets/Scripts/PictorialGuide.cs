using UnityEngine;
namespace Windcatcher {
    public enum Lesson { MoveJump, DoubleJump, Dash, RightWind, UpWind, AvoidLeft, WindRoute, Release, Capture, AirChain, ChooseWind, BottleChasm }
    public static class PictorialGuide {
        static Color Ink=new Color(.96f,.98f,.95f),Dark=new Color(.30f,.40f,.51f);
        public static Lesson For(int stage,int sign){if(stage==10)return Lesson.Release;if(stage==9)return Lesson.BottleChasm;if(stage>=7)stage+=2;if(stage==1)return sign==0?Lesson.MoveJump:Lesson.DoubleJump;if(stage==2)return Lesson.RightWind;if(stage==3)return Lesson.RightWind;if(stage==4)return Lesson.AvoidLeft;if(stage==5)return Lesson.UpWind;if(stage<9)return Lesson.WindRoute;if(stage==9)return Lesson.Release;if(stage==10)return Lesson.Capture;if(stage<13)return Lesson.Release;if(stage==13)return Lesson.UpWind;if(stage==14)return Lesson.AirChain;return Lesson.ChooseWind;}
        static void B(float x,float y,float w,float h,Color c){GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;}
        static void T(Texture2D t,float x,float y,float w,float h){GUI.DrawTexture(new Rect(x,y,w,h),t);}
        public static void Arrow(float x,float y,int direction,Color color,float size=1){
            if(direction==2){B(x+5*size,y+3*size,3*size,10*size,color);for(int i=0;i<5;i++)B(x+(6-i)*size,y+i*size,(1+i*2)*size,size,color);}
            else{bool left=direction<0;B(x+(left?4:0)*size,y+5*size,9*size,3*size,color);for(int i=0;i<6;i++)B(x+(left?i:12-i)*size,y+(6-i)*size,size,(1+i*2)*size,color);}
        }
        // Keyboard silhouettes: arrows, space bar and return symbol. No written labels.
        public static void Key(float x,float y,int kind,bool down,float scale=1){
            Color bg=down?Ink:Dark,fg=down?Dark:Ink;float w=kind==3?48:28;
            B(x+2*scale,y,w*scale-4*scale,28*scale,Ink);B(x,y+2*scale,w*scale,24*scale,Ink);B(x+2*scale,y+2*scale,(w-4)*scale,24*scale,bg);
            if(kind==3){B(x+9*scale,y+17*scale,30*scale,3*scale,fg);B(x+9*scale,y+14*scale,2*scale,4*scale,fg);B(x+37*scale,y+14*scale,2*scale,4*scale,fg);}
            else if(kind==4){B(x+18*scale,y+6*scale,3*scale,10*scale,fg);B(x+7*scale,y+13*scale,14*scale,3*scale,fg);Arrow(x+5*scale,y+8*scale,-1,fg,.65f*scale);}
            else Arrow(x+7*scale,y+7*scale,kind==0?-1:kind==2?2:1,fg,scale);
        }
        static GUIStyle signText;
        static void TextStyleLabel(string value,float x,float y){
            if(signText==null){signText=new GUIStyle(GUI.skin.label){font=Resources.Load<Font>("Korean"),fontSize=17};signText.normal.textColor=Ink;}
            GUI.Label(new Rect(x,y,205,27),value,signText);
        }
        static void Child(float x,float y,ChildMotion m,float clock){T(ChildArt.right[ChildArt.Frame(m,clock)],x,y,36,36);}
        static void Bottle(float x,float y,bool filled){GUI.color=filled?Color.white:new Color(.8f,.86f,.9f,.5f);T(PixelArt.bottle,x,y,15,23);GUI.color=Color.white;}
        public static void Draw(float x,float y,Lesson lesson,float clock){
            GUI.BeginGroup(new Rect(x,y,240,144));T(MeadowArt.board,0,0,240,144);
            float phase=Mathf.Repeat(clock*.55f,1),pulse=Mathf.Repeat(clock*1.8f,1);bool press=pulse<.4f;
            if(lesson==Lesson.MoveJump){Key(23,20,0,phase<.2f);Key(58,20,1,phase>.2f&&phase<.45f);Key(115,20,2,phase>.45f&&phase<.65f);}
            else if(lesson==Lesson.Dash){Key(40,20,1,press);Key(80,20,1,pulse>.5f&&pulse<.9f);Arrow(125,27,1,Ink);Arrow(143,27,1,Ink);}
            else if(lesson==Lesson.BottleChasm){
                TextStyleLabel("바람 속 Space로 담기",23,10);
                TextStyleLabel("↑ ↑ 점프 후 Space 발사",23,36);
            }
            else if(lesson==Lesson.Capture){
                TextStyleLabel("바람 속 Space → 흡수",23,10);
                TextStyleLabel("스페이스  →  발사",23,36);
            }
            else if(lesson==Lesson.Release||lesson==Lesson.AirChain||lesson==Lesson.ChooseWind){Key(32,20,3,press);Bottle(80,22,phase>.45f);Arrow(109,28,lesson==Lesson.Capture?-1:1,Ink);T(PixelArt.bottle,145,22,15,23);}
            else if(lesson==Lesson.DoubleJump){Key(55,20,2,phase<.20f);Key(86,20,2,phase>=.22f&&phase<.42f);}
            else{Key(28,20,2,press);Arrow(113,27,lesson==Lesson.UpWind?2:lesson==Lesson.AvoidLeft?-1:1,Ink);}
            B(20,119,67,4,new Color(.68f,.83f,.71f));B(147,119,57,4,new Color(.68f,.83f,.71f));
            if(lesson==Lesson.Capture){
                Child(112,80,ChildMotion.Capture,clock);Bottle(143,89,phase>.5f);
                for(int i=0;i<9;i++){float q=Mathf.Repeat(phase+i*.1f,1);B(Mathf.Lerp(35,146,q),85+Mathf.Sin(i*2)*14*(1-q),7,2,Ink);}Arrow(73,93,1,Ink);
            }else if(lesson==Lesson.AvoidLeft||lesson==Lesson.WindRoute||lesson==Lesson.ChooseWind){
                B(84,87,38,4,new Color(.68f,.83f,.71f));B(126,66,38,4,new Color(.68f,.83f,.71f));
                Child(25+phase*144,88-Mathf.Sin(phase*Mathf.PI)*51,ChildMotion.Rise,clock);
                Arrow(109,104,-1,new Color(.95f,.69f,.58f));Arrow(164,65,1,Ink);
                if(lesson==Lesson.ChooseWind){Bottle(115,49,true);B(109,104,19,2,new Color(.96f,.71f,.57f));}
            }else{
                float height=lesson==Lesson.UpWind?phase*53:Mathf.Sin(phase*Mathf.PI)*40;
                float px=lesson==Lesson.UpWind?95:25+phase*135;
                Child(px,88-height,lesson==Lesson.Dash?ChildMotion.Dash:phase<.15f?ChildMotion.Run:ChildMotion.Rise,clock);
                for(int i=0;i<12;i++){float a=i/11f;B(37+a*143,111-Mathf.Sin(a*Mathf.PI)*45,2,2,new Color(.83f,.91f,.91f,.55f));}
                if(lesson==Lesson.Release||lesson==Lesson.AirChain){Bottle(px+24,96-height,true);for(int i=0;i<3;i++)B(px-10-i*7,106-height+i*3,9,2,Ink);}
                if(lesson==Lesson.AirChain){Arrow(110,70,1,Ink);Bottle(100,78,phase>.5f);}
                if(lesson==Lesson.UpWind)Arrow(145,80,2,Ink);
                if(lesson==Lesson.RightWind)for(int i=0;i<3;i++)Arrow(60+i*40,102,1,Ink,.7f);
            }
            GUI.EndGroup();
        }
    }
}
