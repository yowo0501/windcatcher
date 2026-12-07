using UnityEngine;
namespace Windcatcher {
    // These quiet spaces are separate from the thirteen numbered challenge stages.
    public static class StoryWorld {
        public static Stage Prologue(){var s=new Stage(0,"잠에서 깨어나는 길",780).P(0,65,780,95);s.spawn=new Vector2(150,65);return s;}
        public static Stage Clearing(){var s=new Stage(65,"큰 나무 아래 공터",780).P(0,65,780,95);s.spawn=new Vector2(65,65);return s;}
        public static Vector2 Pickup(Stage s){return new Vector2(330,s.spawn.y);}
        public static void Settle(Stage s,PlayerMotor p,bool finished){p.Reset(s,finished);p.position=finished?Pickup(s):s.spawn;}
        public static Stage HeadwindRoute(){
            var s=new Stage(5,"맞바람 위의 샛길",1120)
                .P(0,40,1120)
                .P(110,95,100,18).P(235,155,100,18)
                .P(360,200,115,18).P(520,220,110,18).P(680,210,110,18).P(840,190,115,18).P(985,110,100,18)
                .W(345,40,610,105,Vector2.left).S(55,40,"");
            s.winds[0].strength=2.4f;return s;
        }
    }
}
