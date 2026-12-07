using UnityEngine;
namespace Windcatcher {
    public struct Controls { public float move; public bool jump,held,bottle; }
    // Deterministic, fixed-step AABB controller; shared by gameplay and edit-mode checks.
    public class PlayerMotor {
        public Vector2 position,velocity,stored;
        public bool grounded,hasBottle;
        public bool windRunning {get; private set;}
        public int jumps,facing=1;
        public float coyote,buffer,actionTime;
        public float launchTime; public bool launchMomentum;
        public int action; // 1 capture, 2 release
        public string signal;
        WindArea pending;
        System.Collections.Generic.HashSet<WindArea> contacts=new System.Collections.Generic.HashSet<WindArea>();
        public PlayerMotor Copy(Stage from,Stage to){var p=(PlayerMotor)MemberwiseClone();p.contacts=new System.Collections.Generic.HashSet<WindArea>();foreach(var w in contacts){int k=from.winds.IndexOf(w);if(k>=0)p.contacts.Add(to.winds[k]);}if(pending!=null){int i=from.winds.IndexOf(pending);p.pending=i>=0?to.winds[i]:null;}return p;}
        public Rect Bounds {get{return new Rect(position.x-5,position.y,10,18);}}
        public void Reset(Stage s,bool bottleUnlocked){
            contacts.Clear();windRunning=false;position=s.spawn;velocity=Vector2.zero;stored=Vector2.zero;grounded=true;
            hasBottle=bottleUnlocked;jumps=0;coyote=buffer=actionTime=launchTime=0;launchMomentum=false;action=0;pending=null;facing=1;
        }
        public WindArea Capturing => pending;
        public void Step(Stage s,Tuning t,Controls c,float dt){
            signal=null;buffer-=dt;coyote-=dt;launchTime=Mathf.Max(0,launchTime-dt);
            if(action==0&&c.move!=0)facing=c.move>0?1:-1;
            if(actionTime>0){
                actionTime-=dt;
                if(actionTime<=0){
                    if(action==1&&pending!=null){stored=pending.direction;pending=null;signal="capture";}
                    if(action==2){velocity=new Vector2(stored.x*t.releaseHorizontal,stored.y*t.releaseVertical);if(Mathf.Abs(stored.y)<.001f)velocity.y=t.releaseLift;grounded=false;coyote=0;launchTime=t.launchHangTime;launchMomentum=true;stored=Vector2.zero;signal="release";}
                    action=0;
                }
                return;
            }
            if(c.bottle && hasBottle && stored==Vector2.zero){
                var body=Bounds;
                pending=s.winds.Find(w=>w.rect.Overlaps(body));
                if(pending==null){
                    // Two world pixels of forgiveness at the edge of the character collider.
                    var reach=Rect.MinMaxRect(body.xMin-2,body.yMin-2,body.xMax+2,body.yMax+2);
                    pending=s.winds.Find(w=>w.rect.Overlaps(reach));
                }
                if(pending!=null){
                    action=1;actionTime=t.captureDelay;signal="inhale";return;
                }
            }
            if(c.bottle && hasBottle && stored!=Vector2.zero){
                action=2;actionTime=t.releaseDelay;signal="charge";return;
            }
            if(c.jump)buffer=t.jumpBuffer;
            if(grounded){coyote=t.coyoteTime;jumps=0;}
            if(buffer>0&&(coyote>0||jumps<2)){
                bool first=coyote>0;
                velocity.y=first?t.jumpSpeed:t.doubleJumpSpeed;
                jumps=first?1:2;coyote=0;buffer=0;grounded=false;signal="jump";
            }
            float accel=grounded?t.groundAcceleration:t.airAcceleration;
            if(c.move!=0){
                if(Mathf.Sign(velocity.x)!=Mathf.Sign(c.move)||Mathf.Abs(velocity.x)<t.runSpeed)
                    velocity.x=Mathf.MoveTowards(velocity.x,c.move*t.runSpeed,accel*dt);
                else velocity.x=Mathf.MoveTowards(velocity.x,c.move*t.runSpeed,t.airDrag*dt);
            }else velocity.x=Mathf.MoveTowards(velocity.x,0,(grounded?t.groundDrag:t.airDrag)*dt);
            bool crossingSmallGap=false;
            foreach(var w in s.winds){
                if(!w.rect.Overlaps(Bounds)){contacts.Remove(w);continue;}
                if(contacts.Add(w)) velocity+=w.direction*t.windEntrySpeed*w.strength;
                if(w.direction.y>0) velocity.y=Mathf.Max(velocity.y,t.updraftSpeed*w.strength);
                if(w.direction.x<0) velocity.x=Mathf.Min(velocity.x,-t.runSpeed*.6f);
                if(w.direction.x>0 && c.move>0 && velocity.x>t.runSpeed*1.5f) crossingSmallGap=true;
            }
            float grav=velocity.y>0?t.gravity:t.fallGravity;
            if(!c.held&&velocity.y>0&&!launchMomentum&&action==0)grav*=1.7f;
            if(launchTime>0)grav*=t.launchGravityScale;
            velocity.y-=grav*dt;
            bool supportedByWind=false;
            if(crossingSmallGap && velocity.y<=0){
                foreach(var ledge in s.platforms){
                    float distance=ledge.xMin-position.x;
                    if(distance>0 && distance<=27 && Mathf.Abs(ledge.yMax-position.y)<.1f){velocity.y=0;supportedByWind=true;break;}
                }
            }
            float capX=launchMomentum?t.maxLaunchHorizontal:t.maxHorizontal,capY=launchMomentum?t.maxLaunchVertical:t.maxVertical;
            velocity.x=Mathf.Clamp(velocity.x,-capX,capX);
            velocity.y=Mathf.Clamp(velocity.y,-capY,capY);
            // Substeps prevent thin ledges from being crossed at maximum launch speed.
            int steps=Mathf.Max(1,Mathf.CeilToInt(velocity.magnitude*dt/4));
            grounded=false;
            for(int n=0;n<steps;n++)Move(s,velocity*(dt/steps));
            grounded|=supportedByWind;
            windRunning=crossingSmallGap&&grounded;
            if(grounded){jumps=0;launchTime=0;launchMomentum=false;}
            // Walking off a ledge consumes the ground jump after the coyote window.
            if(!grounded&&coyote<=0&&jumps==0)jumps=1;
            position.x=Mathf.Max(5,position.x);
        }
        void Move(Stage s,Vector2 delta){
            position.x+=delta.x;
            foreach(var r in s.platforms)if(Bounds.Overlaps(r)){
                if(delta.x>0)position.x=r.xMin-5;else if(delta.x<0)position.x=r.xMax+5;
                velocity.x=0;
            }
            position.y+=delta.y;
            foreach(var r in s.platforms)if(Bounds.Overlaps(r)){
                if(delta.y<=0){position.y=r.yMax;grounded=true;}else position.y=r.yMin-18;
                velocity.y=0;
            }
        }
        public bool Dead(Stage s){if(position.y<s.FloorOffset(position.x)-100)return true;foreach(var h in s.thorns)if(Bounds.Overlaps(h))return true;return false;}
    }
}
