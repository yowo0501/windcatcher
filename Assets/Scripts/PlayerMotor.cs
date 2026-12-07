using UnityEngine;
namespace Windcatcher {
    public struct Controls { public float move; public bool jump,held,dash,bottle; }
    // Deterministic, fixed-step AABB controller; shared by gameplay and edit-mode checks.
    public class PlayerMotor {
        public Vector2 position,velocity,stored;
        public bool grounded,hasBottle,dashAvailable=true;
        public int jumps,facing=1;
        public float coyote,buffer,dashTime,cooldown,actionTime;
        public float launchTime; public bool launchMomentum;
        public int action; // 1 capture, 2 release
        public string signal;
        WindArea pending;
        public PlayerMotor Copy(Stage from,Stage to){var p=(PlayerMotor)MemberwiseClone();if(pending!=null){int i=from.winds.IndexOf(pending);p.pending=i>=0?to.winds[i]:null;}return p;}
        public Rect Bounds {get{return new Rect(position.x-5,position.y,10,18);}}
        public void Reset(Stage s,bool bottleUnlocked){
            position=s.spawn;velocity=Vector2.zero;stored=Vector2.zero;grounded=true;
            hasBottle=bottleUnlocked;jumps=0;dashAvailable=true;coyote=buffer=dashTime=cooldown=actionTime=launchTime=0;launchMomentum=false;action=0;pending=null;facing=1;
        }
        public WindArea TouchingWind(Stage s){foreach(var w in s.winds)if(!w.consumed&&w.rect.Overlaps(Bounds))return w;return null;}
        public void Step(Stage s,Tuning t,Controls c,float dt){
            signal=null;cooldown-=dt;buffer-=dt;coyote-=dt;launchTime=Mathf.Max(0,launchTime-dt);
            if(c.move!=0)facing=c.move>0?1:-1;
            if(actionTime>0){
                actionTime-=dt;
                if(actionTime<=0){
                    if(action==1&&pending!=null){stored=pending.direction;pending.consumed=true;pending=null;signal="capture";}
                    if(action==2){velocity+=new Vector2(stored.x*t.releaseHorizontal,stored.y*t.releaseVertical);if(stored.x!=0)velocity.y=Mathf.Max(velocity.y,t.releaseLift);launchTime=t.launchHangTime;launchMomentum=true;stored=Vector2.zero;signal="release";}
                    action=0;
                }
                return;
            }
            if(c.bottle&&hasBottle){
                if(stored==Vector2.zero){pending=TouchingWind(s);if(pending!=null){action=1;actionTime=t.captureDelay;signal="inhale";return;}}
                else if(!grounded){action=2;actionTime=t.releaseDelay;signal="charge";return;}
                else signal="airOnly";
            }
            if(c.jump)buffer=t.jumpBuffer;
            if(grounded){coyote=t.coyoteTime;jumps=0;dashAvailable=true;}
            if(buffer>0&&(coyote>0||jumps<2)){
                bool first=coyote>0;
                velocity.y=first?t.jumpSpeed:t.doubleJumpSpeed;
                if(!first)velocity.x+=facing*t.doubleJumpBoost;
                jumps=first?1:2;coyote=0;buffer=0;grounded=false;signal="jump";
            }
            if(c.dash&&cooldown<=0&&dashAvailable){dashTime=t.dashDuration;cooldown=t.dashCooldown;dashAvailable=false;signal="dash";}
            float accel=grounded?t.groundAcceleration:t.airAcceleration;
            if(c.move!=0){
                if(Mathf.Sign(velocity.x)!=Mathf.Sign(c.move)||Mathf.Abs(velocity.x)<t.runSpeed)
                    velocity.x=Mathf.MoveTowards(velocity.x,c.move*t.runSpeed,accel*dt);
                else velocity.x=Mathf.MoveTowards(velocity.x,c.move*t.runSpeed,t.airDrag*dt);
            }else velocity.x=Mathf.MoveTowards(velocity.x,0,(grounded?t.groundDrag:t.airDrag)*dt);
            if(dashTime>0){velocity.x+=facing*t.dashAcceleration*dt;dashTime-=dt;}
            Vector2 wind=Vector2.zero;
            foreach(var w in s.winds)if(!w.consumed&&w.rect.Overlaps(Bounds)){
                wind+=new Vector2(w.direction.x*(w.direction.x<0?t.windLeft:t.windRight),w.direction.y*t.windUp)*w.strength;
            }
            velocity+=wind*dt;
            float grav=velocity.y>0?t.gravity:t.fallGravity;
            if(!c.held&&velocity.y>0&&action==0)grav*=1.7f;
            if(launchTime>0)grav*=t.launchGravityScale;
            velocity.y-=grav*dt;
            float capX=launchMomentum?t.maxLaunchHorizontal:t.maxHorizontal,capY=launchMomentum?t.maxLaunchVertical:t.maxVertical;
            velocity.x=Mathf.Clamp(velocity.x,-capX,capX);
            velocity.y=Mathf.Clamp(velocity.y,-capY,capY);
            // Substeps prevent thin ledges from being crossed at maximum launch speed.
            int steps=Mathf.Max(1,Mathf.CeilToInt(velocity.magnitude*dt/4));
            grounded=false;
            for(int n=0;n<steps;n++)Move(s,velocity*(dt/steps));
            if(grounded){jumps=0;dashAvailable=true;launchTime=0;launchMomentum=false;}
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
        public bool Dead(Stage s){if(position.y< -100)return true;foreach(var h in s.thorns)if(Bounds.Overlaps(h))return true;return false;}
    }
}
