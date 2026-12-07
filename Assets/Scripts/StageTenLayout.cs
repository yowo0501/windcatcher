using UnityEngine;
namespace Windcatcher {
    public static class StageTenLayout {
        public static void Apply(Stage s){
            var landing=s.platforms[2];float extra=105;
            landing.width+=extra;s.platforms[2]=landing;
            var exit=s.platforms[3];exit.x+=extra;s.platforms[3]=exit;s.width+=extra;
            s.thorns.Clear();s.thorns.Add(new Rect(landing.x+145,landing.yMax,64,24));
        }
    }
}
