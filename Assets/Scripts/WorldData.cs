using System;
using System.Collections.Generic;
using UnityEngine;

namespace Windcatcher {
    [Serializable] public class Tuning {
        public float runSpeed=100, groundAcceleration=850, airAcceleration=300;
        public float groundDrag=650, airDrag=24, gravity=650, fallGravity=850;
        public float jumpSpeed=230, doubleJumpSpeed=215, doubleJumpBoost=45;
        public float dashAcceleration=900, dashDuration=.22f, dashCooldown=.45f;
        public float maxHorizontal=420, maxVertical=390, windRight=330, windLeft=530, windUp=900;
        public float releaseHorizontal=400, releaseVertical=400, captureDelay=.18f, releaseDelay=.22f;
        public float launchHangTime=.14f, launchGravityScale=.55f, releaseLift=110, maxLaunchHorizontal=560, maxLaunchVertical=480;
        public float coyoteTime=.10f, jumpBuffer=.12f, tapWindow=.24f;
    }
    [Serializable] public class WindArea {
        public Rect rect; public Vector2 direction; public bool consumed; public float strength=1;
        public WindArea(float x,float y,float w,float h,Vector2 d){rect=new Rect(x,y,w,h);direction=d;}
    }
    [Serializable] public class Sign {
        public Vector2 position; public string text;
        public Lesson lesson; public bool customLesson;
        public Sign(float x,float y,string t){position=new Vector2(x,y);text=t;}
    }
    [Serializable] public class Stage {
        public int number; public string title; public float width; public Vector2 spawn;
        public List<Rect> platforms=new List<Rect>();
        public List<Rect> thorns=new List<Rect>();
        public List<WindArea> winds=new List<WindArea>();
        public List<Sign> signs=new List<Sign>();
        public Stage(int n,string t,float w=1280){number=n;title=t;width=w;spawn=new Vector2(48,40);}
        public Stage P(float x,float top,float w,float h=70){platforms.Add(new Rect(x,top-h,w,h));return this;}
        public Stage W(float x,float y,float w,float h,Vector2 d){winds.Add(new WindArea(x,y,w,h,d));return this;}
        public Stage S(float x,float y,string text){signs.Add(new Sign(x,y,text));return this;}
        public Stage H(float x,float y,float w){thorns.Add(new Rect(x,y,w,9));return this;}
        public void Reset(){foreach(var w in winds) w.consumed=false;}
    }
    public static class WorldData {
        public static List<Stage> Create(){
            Vector2 R=Vector2.right,U=Vector2.up,L=Vector2.left;
            var stages=new List<Stage>{
                new Stage(1,"잠에서 깬 언덕",1380)
                    .P(0,40,260).P(310,40,150).P(535,55,150).P(785,55,150).P(1050,40,330)
                    .S(145,40,"← →  이동\n↑  점프\n누르는 시간을 조절해 높이를 바꿔 봐!")
                    .S(570,55,"공중에서 ↑ 한 번 더\n더블 점프로 멀리 건너가자.")
                    .S(1130,40,"실패해도 괜찮아. 목숨 제한은 없어.\nR  이 스테이지 다시 시작"),
                new Stage(2,"달려오는 순풍",1500)
                    .P(0,40,260).P(400,40,220).P(850,50,190).P(1260,40,240)
                    .W(480,40,155,100,R).W(895,50,150,110,R)
                    .S(110,40,"같은 방향키를 빠르게 두 번!\n대시 중 점프하면 속도가 이어져.\nSHIFT로도 대시할 수 있어.")
                    .S(465,40,"오른쪽 바람 속에서 속도를 쌓자.\n바람을 타고 긴 구덩이를 건너봐."),
                new Stage(3,"바람 위의 두 걸음",1510)
                    .P(0,40,220).P(460,40,150).P(870,65,140).P(1280,40,230)
                    .W(85,40,145,115,R).W(470,40,150,120,R).W(875,65,145,100,R)
                    .S(60,40,"순풍 속에서 대시하고 점프!\n떨어지기 시작할 때 더블 점프하면\n더 멀리 날아갈 수 있어."),
                new Stage(4,"하늘로 난 길",1390)
                    .P(0,40,240).P(350,170,170,24).P(650,260,170,24).P(930,160,140,24).P(1160,40,230)
                    .W(195,25,110,230,U).W(495,145,115,225,U).W(805,130,115,160,R)
                    .S(85,40,"위로 부는 바람은 몸을 들어 올려.\n상승 기류에서 방향키로 빠져나오자."),
                new Stage(5,"맞바람의 샛길",1420)
                    .P(0,40,280).P(310,105,110,24).P(450,175,130,24).P(630,215,160,24)
                    .P(850,150,130,24).P(1030,80,130,24).P(1200,40,220)
                    .W(270,25,590,90,L)
                    .S(110,40,"맞바람은 힘으로 뚫기 어려워.\n바람 위의 발판을 따라 우회하자."),
                new Stage(6,"풍차 숲의 공터",1740)
                    .P(0,40,220).P(340,160,130,24).P(680,160,150,24).P(980,280,140,24).P(1300,40,440)
                    .W(165,25,105,230,U).W(350,160,130,95,R).W(800,125,110,240,U).W(1000,280,135,90,R)
                    .S(70,40,"올라가고, 옆으로 흐르고.\n바람의 방향을 잇는 길을 찾아보자."),
                new Stage(7,"작은 병의 큰 바람",1800)
                    .P(0,40,300).P(850,45,300).P(1420,40,380)
                    .W(72,40,100,85,R).W(1000,45,155,100,R)
                    .S(190,40,"병에 바람이 들어왔어!\n공중에서 SPACE로 바람 발사.\n담은 방향으로 몸이 날아가!")
                    .S(1020,45,"바람 속 대시와 더블 점프도\n여전히 사용할 수 있어."),
                new Stage(8,"바람 한 모금",1940)
                    .P(0,40,280).P(880,50,260).P(1700,40,240)
                    .W(125,40,110,85,R).W(990,50,125,95,R)
                    .S(70,40,"빈 병으로 바람 안에서 SPACE\n흡수하면 그 바람 칸은 사라져.\n공중에서 다시 SPACE로 발사!")
                    .S(920,50,"발사 후 병은 다시 비어.\n다음 바람을 담아 이어 가자."),
                new Stage(9,"순풍 배달부",2160)
                    .P(0,40,270).P(750,65,280).P(1530,80,300).P(1980,40,180)
                    .W(115,40,110,100,R).W(850,65,120,100,R).W(1610,80,180,90,R)
                    .S(60,40,"오른쪽 바람을 챙겨 출발!\n점프 → 더블 점프 → 발사\n높이를 확보하면 더 멀리 가."),
                new Stage(10,"긴 숨의 다리",2240)
                    .P(0,40,280).P(900,45,280).P(1760,50,260).P(2140,40,100)
                    .W(110,40,115,100,R).W(1000,45,150,100,R)
                    .S(55,40,"대시 속도에 병의 추진력을 더하자.\n가장 긴 도약은 준비에서 시작돼.")
                    .H(1920,50,25),
                new Stage(11,"하늘을 담는 법",1900)
                    .P(0,40,250).P(330,210,240,24).P(900,330,260,24).P(1390,190,160,24).P(1640,40,260)
                    .W(130,40,105,100,U).W(430,210,110,90,R).W(755,185,120,240,U)
                    .S(60,40,"위쪽 바람을 병에 담아 봐.\n공중 발사는 위로 솟아올라!\n발사 방향은 담은 바람으로 결정돼."),
                new Stage(12,"찰나의 바람",2200)
                    .P(0,40,280).P(1040,60,260,24).P(2010,40,190)
                    .W(120,40,105,95,R).W(600,85,170,160,R).W(1150,60,125,90,R).W(1600,95,170,160,R)
                    .S(55,40,"공중에서 빈 병으로 바람을 잡자.\n발사 → 흡수 → 발사!\n흡수 중에는 잠깐 공중에 머물러."),
                new Stage(13,"바람잡이",2210)
                    .P(0,40,240).P(480,220,270,24).P(1400,250,430,24).P(1960,130,130,24).P(2120,40,90)
                    .W(120,40,105,95,U).W(330,135,120,110,U).W(345,20,130,85,L)
                    .W(570,220,130,95,R).W(1040,250,200,240,R).W(1140,65,140,100,L)
                    .W(1520,250,160,90,R)
                    .S(55,40,"모든 바람이 정답은 아니야.\n높은 곳의 바람을 이어 가자.\n병 속 화살표를 꼭 확인해!")
                    .S(1440,250,"잘했어, 바람잡이!\n마지막 언덕으로 돌아가자.")
            };
            var compact=StageLayout.Compact(stages);compact[4]=StoryWorld.HeadwindRoute();StageTenLayout.Apply(compact[9]);return compact;
        }
    }
}


