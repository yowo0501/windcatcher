using System.Collections.Generic;
using UnityEngine;

namespace Windcatcher {
    public static class Campaign {
        public const int ChapterTwo = 6;
        public const int ChapterThree = 8;
        public static string Label(int section) => section < ChapterTwo ? "1-" + (section + 1) : section >= ChapterThree ? "3-" + (section-ChapterThree+1) : "2-" + (section - ChapterTwo + 1);

        public static List<Stage> Sections() {
            var r = Vector2.right;
            var l = Vector2.left;
            var u = Vector2.up;
            var sections = new List<Stage> {
                new Stage(1,"두 번의 도약",720).P(0,40,185).P(235,44,165).P(512,48,208).S(92,40,"").S(300,44,""),
                new Stage(2,"바람 징검다리",1130).P(0,48,690).P(714,48,60).P(798,48,60).P(882,48,60).P(966,48,164).W(75,22,950,72,r),
                new Stage(3,"순풍 도약",990).P(0,48,165).P(335,52,165).P(800,56,190).W(105,48,60,76,r).W(447,52,53,76,r),
                new Stage(4,"맞바람 위의 샛길",690).P(0,56,690).P(115,89,65,12).P(204,122,70,12).P(304,145,72,12).P(410,133,76,12).P(510,105,65,12).W(181,56,306,53,l),
                new Stage(5,"상승 기류",700).P(0,56,175).P(211,136,110,16).P(373,216,110,16).P(523,40,177).W(130,45,100,140,u).W(277,122,110,155,u),
                new Stage(6,"언덕의 마지막 바람",1560).P(0,40,145).P(169,40,80).P(273,40,95).P(545,42,95)
                    .W(88,18,280,92,r).P(692,72,90,18).P(810,107,85,16).P(918,121,80,16)
                    .P(640,40,435).W(784,40,218,51,l).W(1032,32,94,163,u)
                    .P(1122,150,105,18).P(1400,40,160).W(1178,150,53,74,r),
                new Stage(7,"가시밭 첫걸음",850).P(0,40,245).H(247,3,53).P(302,42,156).P(493,112,120,16)
                    .W(399,35,103,145,u).P(654,40,196).H(615,0,38),
                new Stage(8,"절벽으로 가는 길",2168).P(0,40,224).H(232,3,145).P(386,44,174).W(168,40,58,70,r)
                    .P(608,82,125,16).P(752,40,120).W(518,38,90,104,u).H(565,3,41)
                    .P(872,40,100).W(922,40,50,55,r).P(1720,-104,448),
                new Stage(9,"바람 병의 첫 비행",1288)
                    .P(0,40,420).P(988,40,300)
                    .W(338,40,82,54,r).S(263,40,""),
                new Stage(10,"바람을 푸는 순간",1000)
                    .P(0,40,170).P(318,40,224).P(765,40,235)
                    .P(175,179,135,101).P(557,171,198,66).P(640,70,115,68)
                    .W(115,40,55,50,r).W(486,40,56,54,r).S(65,40,"").S(421,40,"")
            };
            sections[8].winds[0].strength=1.65f;
            foreach(var section in sections) section.spawn=new Vector2(42,section.platforms[0].yMax);
            return sections;
        }

        // Each section keeps local authoring coordinates. Gameplay uses one coordinate space per chapter.
        public static Stage Join(List<Stage> sections,int start,int end,float[] offsets) {
            var map=new Stage(0,"",0);
            for(int i=start;i<end;i++) {
                var s=sections[i]; float x=map.width; offsets[i]=x;
                foreach(var p in s.platforms) map.P(x+p.x,p.yMax,p.width,p.height);
                foreach(var h in s.thorns) map.thorns.Add(new Rect(h.position+Vector2.right*x,h.size));
                foreach(var w in s.winds) map.winds.Add(new WindArea(x+w.rect.x,w.rect.y,w.rect.width,w.rect.height,w.direction){strength=w.strength});
                foreach(var sign in s.signs) map.signs.Add(new Sign(x+sign.position.x,sign.position.y,sign.text){customLesson=true,lesson=sign.customLesson?sign.lesson:PictorialGuide.For(s.number,s.signs.IndexOf(sign))});
                foreach(var route in s.patrols) map.patrols.Add(new Rect(route.position+Vector2.right*x,route.size));
                map.width+=s.width;
            }
            return map;
        }
    }
}
