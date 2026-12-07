using Pose = Windcatcher.CliffSequence.Pose;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Windcatcher {
    public class WindcatcherGame : MonoBehaviour {
        public Tuning tuning=new Tuning();
        public int editorStartStage=-1;
        public int editorStoryRoom;
        float landingTime,releaseAnimation;
        float worldScale=2;
        float cinematicZoom;
        float ViewWidth => cutscene==3?Mathf.Lerp(335,Mathf.Max(1020,CliffLanding.x-CliffEdge.x+430),CliffSequence.Overview(cutTime)):Mathf.Lerp(StageLayout.ViewWidth,360,cinematicZoom);
        public List<Stage> stages;
        public PlayerMotor player=new PlayerMotor();
        enum ScreenMode { Title, Play, Pause, Select, Ending }
        ScreenMode mode=ScreenMode.Title;
        int index,unlocked=1,deaths,cutscene;
        float clock,cutTime,transition,deathFade,shake,flash,toastTime;
        bool bottleFound,bottleSceneSeen,captureSceneSeen,muted,qa,qaFreeze;
        Vector2 cameraPosition,oldCamera,oldPlayer;
        Stage oldStage, chapterOne, chapterTwo, chapterThree;
        float[] sectionX;
        float clearingX;
        bool respawning;
        Vector2 CliffEdge => new Vector2(sectionX[7]+stages[7].platforms[stages[7].platforms.Count-2].xMax,40);
        WindArea CliffWind => chapterTwo.winds.Find(w=>w.rect.Contains(CliffEdge+new Vector2(-8,8)));
        Rect LandingPlatform => stages[7].platforms[stages[7].platforms.Count-1];
        Vector2 CliffLanding => new Vector2(sectionX[7]+LandingPlatform.xMin+32,LandingPlatform.yMax);
        Vector2 ClearingPickup => StoryWorld.Pickup(clearing)+Vector2.right*(storyRoom==0?clearingX:0);
        Stage prologue,clearing;
        int storyRoom;
        float accumulator;
        Controls queued;
        Font font;
        AudioSource music,sfx;
        Dictionary<string,AudioClip> sounds=new Dictionary<string,AudioClip>();
        List<Mote> motes=new List<Mote>();
        struct Mote {public Vector2 p,v;public float life,max;public Color color;}
        Stage Current {get{return storyRoom==1?prologue:storyRoom==2?clearing:index<6?chapterOne:index<Campaign.ChapterThree?chapterTwo:chapterThree;}}
        static Color Col(string hex,float alpha=1){Color c;ColorUtility.TryParseHtmlString("#"+hex,out c);c.a=alpha;return c;}
        void Awake(){
            Application.targetFrameRate=60;QualitySettings.vSyncCount=1;
            PixelArt.Init();MeadowArt.Init();HillArt.Init();ChildArt.Init();CinematicArt.Init();font=Resources.Load<Font>("Korean");
            var authored=FindObjectOfType<WorldAuthoring>();stages=authored!=null?authored.Read():WorldData.Create();if(authored!=null)authored.HidePreviews();
            prologue=authored!=null?authored.ReadStory(1):StoryWorld.Prologue();clearing=authored!=null?authored.ReadStory(2):StoryWorld.Clearing();
            sectionX=new float[stages.Count];
            var first=new List<Stage>{prologue};first.AddRange(stages.GetRange(0,6));first.Add(clearing);
            var firstX=new float[first.Count];
            chapterOne=Campaign.Join(first,0,first.Count,firstX);
            for(int i=0;i<6;i++)sectionX[i]=firstX[i+1];
            clearingX=firstX[first.Count-1];
            chapterTwo=Campaign.Join(stages,6,Campaign.ChapterThree,sectionX);
            chapterThree=Campaign.Join(stages,Campaign.ChapterThree,stages.Count,sectionX);
            var config=Resources.Load<TextAsset>("MovementTuning");if(config!=null)tuning=JsonUtility.FromJson<Tuning>(config.text);
            unlocked=Mathf.Clamp(PlayerPrefs.GetInt("unlocked_campaign",1),1,stages.Count);
            music=gameObject.AddComponent<AudioSource>();music.clip=Resources.Load<AudioClip>("Windmill");music.loop=true;music.volume=PlayerPrefs.GetFloat("music",.45f);music.Play();
            sfx=gameObject.AddComponent<AudioSource>();sfx.volume=.35f;
            MakeSound("jump",320,650,.12f);MakeSound("inhale",130,700,.18f);
            MakeSound("capture",780,470,.11f);MakeSound("charge",150,360,.22f);MakeSound("release",90,40,.25f);MakeSound("death",220,70,.28f);MakeSound("laugh",180,95,.16f);MakeSound("fall",95,45,.12f);
            player.Reset(Current,false);cameraPosition=Vector2.zero;
            bool qaV7=Array.IndexOf(Environment.GetCommandLineArgs(),"-qaV7")>=0||Array.IndexOf(Environment.GetCommandLineArgs(),"-qaV7Still")>=0;
            if(qaV7){qa=true;StartCoroutine(CaptureV7QA());return;}
            bool qaV6=Array.IndexOf(Environment.GetCommandLineArgs(),"-qaV6")>=0;
            if(qaV6){qa=true;StartCoroutine(CaptureV6QA());return;}
            bool qaV5=Array.IndexOf(Environment.GetCommandLineArgs(),"-qaV5")>=0;
            bool qaV4=Array.IndexOf(Environment.GetCommandLineArgs(),"-qaV4")>=0;qa=qaV5||qaV4||Array.IndexOf(Environment.GetCommandLineArgs(),"-qaCapture")>=0;if(qaV5)StartCoroutine(CaptureV5QA());else if(qaV4)StartCoroutine(CaptureV4QA());else if(qa)StartCoroutine(CaptureQA());
#if UNITY_EDITOR
            if(editorStoryRoom>0){LoadStoryRoom(editorStoryRoom);StartCutscene(editorStoryRoom==1?1:2);}
            else if(editorStartStage>=0)LoadStage(editorStartStage);
#endif
        }
        void MakeSound(string name,float f0,float f1,float duration){
            int count=(int)(22050*duration);float[] samples=new float[count];float phase=0;
            for(int i=0;i<count;i++){float p=(float)i/count;phase+=Mathf.Lerp(f0,f1,p)*2*Mathf.PI/22050;float wave=Mathf.Sin(phase);if(name=="release"||name=="inhale")wave=wave*.4f+Mathf.Sin(i*24.43f)*.6f;samples[i]=wave*.32f*(1-p)*Mathf.Min(p*30,1);}
            var clip=AudioClip.Create(name,count,1,22050,false);clip.SetData(samples,0);sounds[name]=clip;
        }
        void Sound(string name){if(!muted&&sounds.ContainsKey(name))sfx.PlayOneShot(sounds[name]);}
        void StartGame(){deaths=0;bottleSceneSeen=captureSceneSeen=bottleFound=false;LoadStage(0);player.position=prologue.spawn;cameraPosition=Vector2.zero;StartCutscene(1);}
        void LoadStage(int n){
            storyRoom=0;index=Mathf.Clamp(n,0,stages.Count-1);bottleFound=index>=6;captureSceneSeen=index>=Campaign.ChapterThree;bottleSceneSeen=index>=6;
            player.Reset(Current,captureSceneSeen);player.position=stages[index].spawn+Vector2.right*sectionX[index];
            cameraPosition=new Vector2(Mathf.Clamp(player.position.x-150,0,Current.width-StageLayout.ViewWidth),0);mode=ScreenMode.Play;cutscene=0;cutTime=0;queued=new Controls();accumulator=0;motes.Clear();
            SaveSection();
        }
        void SaveSection(){
            unlocked=Mathf.Max(unlocked,index+1);if(!qa){PlayerPrefs.SetInt("unlocked_campaign",unlocked);PlayerPrefs.SetInt("lastSection_campaign",index);PlayerPrefs.Save();}
        }
        void LoadStoryRoom(int room){
            storyRoom=room;player.Reset(Current,room==2&&bottleSceneSeen);cameraPosition=Vector2.zero;
            mode=ScreenMode.Play;cutscene=0;cutTime=0;queued=new Controls();accumulator=0;motes.Clear();
        }
        void AdvanceRoom(){
            oldStage=Current;oldCamera=cameraPosition;oldPlayer=player.position;
            if(storyRoom==0 && index==5)LoadStage(6);
            else if(storyRoom==1)LoadStage(0);
            else if(storyRoom==2)LoadStage(6);
            
            else if(index==stages.Count-1){mode=ScreenMode.Ending;return;}
            else LoadStage(index+1);
            transition=.85f;
        }
        void Restart(){deathFade=.48f;respawning=true;mode=ScreenMode.Play;}
        void Respawn(){if(storyRoom!=0){int room=storyRoom;LoadStoryRoom(room);if(room==1)StartCutscene(1);else if(!bottleSceneSeen)StartCutscene(2);}else LoadStage(index);}
        void StartCutscene(int n){cutscene=n;cutTime=0;player.velocity=Vector2.zero;queued=new Controls();accumulator=0;if(n==2){player.position=ClearingPickup-Vector2.right*200;music.Pause();}}
        void EndCutscene(){
            if(cutscene==1){player.position=storyRoom==1?Current.spawn:prologue.spawn;}
            if(cutscene==2){player.position=ClearingPickup;music.UnPause();bottleFound=true;bottleSceneSeen=true;player.hasBottle=false;}
            if(cutscene==3){captureSceneSeen=true;player.Reset(Current,true);player.position=CliffLanding;cameraPosition=new Vector2(Mathf.Clamp(player.position.x-150,0,Current.width-StageLayout.ViewWidth),Current.FloorOffset(player.position.x));}
            cutscene=0;queued=new Controls();
        }
        void Update(){
            float dt=Mathf.Min(Time.unscaledDeltaTime,.05f);clock+=dt;shake=Mathf.Max(0,shake-dt);flash=Mathf.Max(0,flash-dt);toastTime-=dt;landingTime=Mathf.Max(0,landingTime-dt);releaseAnimation=Mathf.Max(0,releaseAnimation-dt);
            if(qaFreeze)return;
            if(Input.GetKeyDown(KeyCode.F11))Screen.fullScreen=!Screen.fullScreen;
            if(Input.GetKeyDown(KeyCode.M)){muted=!muted;music.mute=muted;}
            if(Input.GetKeyDown(KeyCode.F12))ScreenCapture.CaptureScreenshot(Path.Combine(Application.persistentDataPath,"Windcatcher.png"));
            if(mode==ScreenMode.Title){if(Input.GetKeyDown(KeyCode.Return))StartGame();return;}
            if(mode==ScreenMode.Select){if(Input.GetKeyDown(KeyCode.Escape))mode=ScreenMode.Title;return;}
            if(mode==ScreenMode.Ending){if(Input.GetKeyDown(KeyCode.Return))mode=ScreenMode.Title;return;}
            if(Input.GetKeyDown(KeyCode.Escape)){mode=mode==ScreenMode.Pause?ScreenMode.Play:ScreenMode.Pause;queued=new Controls();return;}
            if(mode==ScreenMode.Pause)return;
            if(transition>0){transition-=dt;if(transition<=0){if(storyRoom==2&&!bottleSceneSeen)StartCutscene(2);}return;}
            if(deathFade>0){deathFade-=dt;if(respawning&&deathFade<=.24f){Respawn();respawning=false;}return;}
            if(cutscene!=0){
                cutTime+=dt;
                if(cutscene==1)player.position=prologue.spawn;
                UpdateStory(dt);
                if(Input.GetKeyDown(GameBindings.Skip)||cutTime>StoryDuration)EndCutscene();
                UpdateCamera(dt);UpdateMotes(dt);return;
            }
            if(Input.GetKeyDown(KeyCode.R)){Restart();return;}
            float move=(Input.GetKey(KeyCode.RightArrow)||Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.LeftArrow)||Input.GetKey(KeyCode.A)?1:0);
            var input=GameBindings.Read(move);queued.move=input.move;queued.held=input.held;queued.jump|=input.jump;queued.bottle|=input.bottle;
            bool wasGrounded=player.grounded;accumulator+=dt;
            while(accumulator>=1f/120){

                player.Step(Current,tuning,queued,1f/120);
                if(storyRoom==0){
                    int next=index;
                    while(next+1<stages.Count && next!=5 && next!=7 && player.position.x>=sectionX[next+1])next++;
                    while(next>0 && next!=6 && next!=8 && player.position.x<sectionX[next])next--;
                    if(next!=index){index=next;SaveSection();}
                }
                bool dead=player.Dead(Current);

                if(dead){Sound("death");deaths++;Restart();return;}
                queued.jump=queued.bottle=false;accumulator-=1f/120;
                if(player.signal!=null){Sound(player.signal);if(player.signal=="jump"||player.signal=="release"||player.signal=="capture")Burst(player.position,player.signal=="release"?30:10,Col("e7f0b7"));if(player.signal=="release"){shake=.12f;flash=.04f;releaseAnimation=.28f;}if(player.signal=="airOnly"){toastTime=2;}}
            }
            if(player.windRunning)landingTime=0;else if(!wasGrounded&&player.grounded)landingTime=.25f;
            if(storyRoom==0&&index==5&&!bottleSceneSeen&&player.position.x>=clearingX+90){StartCutscene(2);return;}
            if(storyRoom==0&&index==7&&!captureSceneSeen&&player.position.x>=CliffEdge.x-100){StartCutscene(3);return;}
            if(player.position.x>Current.width-20){
                AdvanceRoom();
            }
            UpdateCamera(dt);UpdateMotes(dt);
        }
        void UpdateCamera(float dt){
            cinematicZoom=Mathf.MoveTowards(cinematicZoom,cutscene==2||cutscene==3?1:0,dt*2.5f);
            var goal=new Vector2(Mathf.Clamp(player.position.x-150,0,Mathf.Max(0,Current.width-StageLayout.ViewWidth)),Mathf.Max(Current.FloorOffset(player.position.x),player.position.y-160));
            if(cutscene==2)goal=Vector2.Lerp(goal,new Vector2(ClearingPickup.x-190,35),cinematicZoom);
            if(cutscene==3){
                float wide=CliffSequence.Overview(cutTime);
                float center=Mathf.Lerp(player.position.x+24,(CliffEdge.x+CliffLanding.x)*.5f,wide);
                goal=new Vector2(center-ViewWidth*.5f,Mathf.Lerp(player.position.y,(CliffEdge.y+CliffLanding.y)*.5f,wide)-ViewWidth*9/16*.32f);
            }
            cameraPosition=Vector2.Lerp(cameraPosition,goal,1-Mathf.Exp(-12*dt));
        }
        void Burst(Vector2 p,int count,Color c){for(int i=0;i<count;i++){float a=i*2.399f;float life=.3f+(i%5)*.09f;motes.Add(new Mote{p=p+Vector2.up*10,v=new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(25+i*3),life=life,max=life,color=c});}}
        void UpdateMotes(float dt){for(int i=motes.Count-1;i>=0;i--){var m=motes[i];m.life-=dt;m.p+=m.v*dt;m.v*=.95f;if(m.life<=0)motes.RemoveAt(i);else motes[i]=m;}}
        void Box(float x,float y,float w,float h,Color c){GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;}
        void Tex(Texture2D t,float x,float y,float w,float h,Color? tint=null){GUI.color=tint??Color.white;GUI.DrawTexture(new Rect(Mathf.Round(x),Mathf.Round(y),w,h),t);GUI.color=Color.white;}
        void Text(string value,float x,float y,float w,float h,int size,Color color,TextAnchor anchor=TextAnchor.UpperLeft){var style=new GUIStyle{font=font,fontSize=size,alignment=anchor,wordWrap=true};style.normal.textColor=color;GUI.Label(new Rect(x,y,w,h),value,style);}
        bool Button(string value,float x,float y,float w,float h,bool active=true){
            Rect r=new Rect(x,y,w,h);bool hover=r.Contains(Event.current.mousePosition);
            Box(x,y,w,h,Col(active?(hover?"d5dfa7":"263e4a"):"50626a",.95f));Box(x,y,w,2,Col(active?"e0d39b":"71837e"));
            Text(value,x,y,w,h,19,Col(active?"f7efd0":"8fa19b"),TextAnchor.MiddleCenter);
            return active&&GUI.Button(r,GUIContent.none,GUIStyle.none);
        }
        void OnGUI(){
            if(stages==null)return;
            GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-Screen.height*16f/9)/2,0,0),Quaternion.identity,Vector3.one*(Screen.height/540f));
            GUI.BeginGroup(new Rect(0,0,960,540));
            if(mode==ScreenMode.Title||mode==ScreenMode.Select){DrawTitle();if(mode==ScreenMode.Select)DrawSelection();}
            else {
                if(transition>0){float a=Mathf.SmoothStep(0,1,1-transition/.85f);GUI.BeginGroup(new Rect(-a*960,0,960,540));DrawWorld(oldStage,oldCamera,oldPlayer,false);GUI.EndGroup();GUI.BeginGroup(new Rect((1-a)*960,0,960,540));DrawWorld(Current,cameraPosition,player.position,true);GUI.EndGroup();}
                else DrawWorld(Current,cameraPosition,player.position,true);
                if(cutscene==0){DrawHUD();if(mode==ScreenMode.Play&&transition<=0)DrawSign();}
                else DrawCinematic();
                if(mode==ScreenMode.Pause)DrawPause();
                if(mode==ScreenMode.Ending)DrawEnding();
                if(deathFade>0)Box(0,0,960,540,new Color(0,0,0,Mathf.Clamp01(1-Mathf.Abs(deathFade-.24f)/.20f)));
                if(cutscene==3&&cutTime<.7f)Box(0,0,960,540,new Color(0,0,0,1-Mathf.Abs(cutTime-.35f)/.35f));
                if(flash>0)Box(0,0,960,540,Col("f5eac2",flash*3));
            }
            GUI.EndGroup();GUI.matrix=Matrix4x4.identity;
            // True letterboxing for non-16:9 windows.
            float margin=(Screen.width-Screen.height*16f/9)/2;if(margin>0){Box(0,0,margin,Screen.height,Color.black);Box(Screen.width-margin,0,margin,Screen.height,Color.black);}
        }
        void Background(Vector2 cam){
            if(HillArt.panorama!=null){float shift=Mathf.Repeat(cam.x*.12f,480);Tex(HillArt.panorama,-shift,0,1440,540);}
            else Tex(PixelArt.sky,0,0,960,540);
            for(int i=0;i<12;i++){float x=Mathf.Repeat(i*89+clock*16-cam.x*.2f,980)-10,y=60+Mathf.Repeat(i*63+Mathf.Sin(clock+i)*5,350);Box(x,y,5,2,Col("f1e6ae",.35f));}
        }
        Rect WorldRect(Rect r,Vector2 cam){return new Rect(Mathf.Round((r.x-cam.x)*worldScale),Mathf.Round((540/worldScale-r.yMax+cam.y)*worldScale),r.width*worldScale,r.height*worldScale);}
        void SpriteWorld(Texture2D tex,float x,float y,float w,float h,Vector2 cam,Color? color=null){Rect r=WorldRect(new Rect(x,y,w,h),cam);Tex(tex,r.x,r.y,r.width,r.height,color);}
        void DrawWorld(Stage stage,Vector2 cam,Vector2 pos,bool current){
            worldScale=960/ViewWidth;
            if(shake>0&&current)cam+=new Vector2(Mathf.Sin(clock*120),Mathf.Cos(clock*100))*shake*7;
            Background(cam);
            bool quiet=stage==prologue||stage==clearing;
            foreach(var p in stage.platforms){
                Rect r=WorldRect(p,cam);if(r.xMax<0||r.xMin>960||r.yMin>540||r.yMax<0)continue;
                for(float x=p.x;x<p.xMax;x+=32)for(float y=p.y;y<p.yMax;y+=32){float w=Mathf.Min(32,p.xMax-x),h=Mathf.Min(32,p.yMax-y);SpriteWorld(PixelArt.dirt,x,y,w,h,cam);}
                for(float x=p.x;x<p.xMax;x+=32)SpriteWorld(PixelArt.grass,x,p.yMax-5,Mathf.Min(32,p.xMax-x),12,cam);
                if(!quiet)for(float x=p.x+23;x<p.xMax-10;x+=57){SpriteWorld(PixelArt.flower,x,p.yMax,16,24,cam);SpriteWorld(MeadowArt.bush,x+20,p.yMax,24,12,cam);}
                
                if(!quiet&&p.width>=200){SpriteWorld(PixelArt.tree,p.x+15,p.yMax,96,104,cam);if(p.width>=300)SpriteWorld(PixelArt.tree,p.xMax-115,p.yMax,112,122,cam);}
                // Hanging roots emphasize floating cliffs.
                if(p.height<30)for(float x=p.x+12;x<p.xMax-8;x+=27){Rect root=WorldRect(new Rect(x,p.y-8-x%11,3,15),cam);Box(root.x,root.y,root.width,root.height,Col("527662"));}
            }
            if(!quiet)foreach(var p in stage.platforms)if(p.width>210&&p.x>0){SpriteWorld(HillArt.windmill,p.x+p.width-95,p.yMax,85,105,cam);}
            if(stage==chapterOne)SpriteWorld(PixelArt.tree,prologue.spawn.x-72,prologue.spawn.y,150,175,cam);
            if(stage==clearing||stage==chapterOne){float origin=stage==chapterOne?clearingX:0;SpriteWorld(PixelArt.tree,origin+245,65,240,260,cam);
                for(int i=0;i<8;i++)SpriteWorld(PixelArt.flower,origin+270+i*24,65,12,18,cam);
                if(!current||cutscene==0&&!bottleSceneSeen)SpriteWorld(PixelArt.bottle,origin+StoryWorld.Pickup(clearing).x+17,65,12,19,cam);}
            if(current&&player.launchTime>0){
                Vector2 jet=-player.velocity.normalized;
                for(int i=1;i<=5;i++){Vector2 point=pos+Vector2.up*11+jet*(9+i*4);Rect streak=WorldRect(new Rect(point.x,point.y,6-i,2),cam);Box(streak.x,streak.y,streak.width,streak.height,Col("ddf7ed",(6-i)*.13f));}
                for(int i=1;i<=3;i++){Color tint=new Color(.92f,.97f,.82f,(6-i)*.07f);SpriteWorld(ChildArt.right[HeroFrame()],pos.x-19-player.velocity.x*.012f*i,pos.y-2-player.velocity.y*.012f*i,38,38,cam,tint);}}
            foreach(var w in stage.winds){
                bool onGround=stage.platforms.Exists(p=>Mathf.Abs(p.yMax-w.rect.yMin)<2 && p.xMin<=w.rect.center.x && p.xMax>=w.rect.center.x);
                DrawWind(w,cam,onGround);
            }
            foreach(var h in stage.thorns){
                Rect baseRect=WorldRect(new Rect(h.x-3,h.y-3,h.width+6,8),cam);
                Box(baseRect.x,baseRect.y,baseRect.width,baseRect.height,Col("392c43"));
                for(float x=h.x;x<h.xMax;x+=20){
                    float width=Mathf.Min(20,h.xMax-x);
                    for(int y=0;y<h.height;y+=2){
                        float inset=y/h.height*(width/2-1);
                        Rect r=WorldRect(new Rect(x+inset,h.y+y,width-inset*2,2),cam);
                        Box(r.x,r.y,r.width,r.height,Col("432b42"));
                        if(r.width>4)Box(r.x+2,r.y,r.width-4,r.height,Col(y>h.height-8?"fff0be":"ee7866"));
                    }
                    Rect stripe=WorldRect(new Rect(x+3,h.y-2,6,3),cam);Box(stripe.x,stripe.y,stripe.width,stripe.height,Col("ffd58a"));
                }
            }
            if(cutscene!=3)for(int i=0;i<stage.signs.Count;i++){var sign=stage.signs[i];Rect post=WorldRect(new Rect(sign.position.x-2,sign.position.y,4,55),cam);Box(post.x,post.y,post.width,post.height,Col("8d9c99"));Rect board=WorldRect(new Rect(sign.position.x-60,sign.position.y+50,120,72),cam);if(board.xMax>0&&board.x<960){var matrix=GUI.matrix;GUI.matrix=matrix*Matrix4x4.TRS(new Vector3(board.x,board.y,0),Quaternion.identity,Vector3.one*(worldScale/2));PictorialGuide.Draw(0,0,sign.customLesson?sign.lesson:PictorialGuide.For(stage.number,i),clock);GUI.matrix=matrix;}}
            // Stage exit banner.
            if(!quiet){float exit=stage.width-55;Rect pole=WorldRect(new Rect(exit,40+stage.FloorOffset(exit),2,45),cam);Box(pole.x,pole.y,4,90,Col("d6bd84"));Box(pole.x+4,pole.y+4,36,19,Col("d78665"));Text("›",pole.x+8,pole.y-3,25,28,25,Col("f5ebcb"));}
            if(current)foreach(var m in motes){Rect r=WorldRect(new Rect(m.p.x,m.p.y,2,2),cam);Color c=m.color;c.a=m.life/m.max;Box(r.x,r.y,r.width,r.height,c);}
            int frame=current&&cutscene!=3?HeroFrame():0;bool reverse=current&&player.facing<0;
            if(current&&player.action==2)reverse=player.stored.x>=0;
            Rect hr=WorldRect(new Rect(pos.x-19,pos.y-2,38,38),cam);
            Texture2D storySprite=current?StorySprite():null;
            if(current&&cutscene==3){CliffSequence.Draw(WorldRect(CliffSequence.FrameBounds(pos),cam),cutTime);}
            else if(storySprite!=null){Rect sr=WorldRect(new Rect(pos.x-24,pos.y-4,48,48),cam);Tex(storySprite,sr.x,sr.y,sr.width,sr.height);}
            else Tex(reverse?ChildArt.left[frame]:ChildArt.right[frame],hr.x,hr.y,hr.width,hr.height);
            if(current&&cutscene==1&&cutTime<2.8f){float b=Mathf.Sin(clock*2)*2;Box(hr.x+45,hr.y-5+b,5,5,Col("effce9",.65f));Box(hr.x+54,hr.y-15+b,3,3,Col("effce9",.45f));}
            if(current&&(bottleFound||player.hasBottle)&&frame/12!=(int)ChildMotion.Capture&&frame/12!=(int)ChildMotion.Release&&frame/12!=(int)ChildMotion.Pickup&&cutscene!=2&&cutscene!=3)SpriteWorld(PixelArt.bottle,pos.x+(reverse?-7:2),pos.y+6,5,8,cam);
            if(current&&cutscene==2)DrawBottleScene(cam);
            if(current&&cutscene==3)DrawCaptureScene(cam);
            // Drifting seed pixels in the foreground.
            for(int i=0;i<23;i++){float x=Mathf.Repeat(i*59+clock*(7+i%4)-cam.x*.65f,500)-10;float y=35+Mathf.Repeat(i*37+Mathf.Sin(clock+i)*6,215);Box(x*2,y*2,4,2,Col("e9efba",.45f));}
        }
        int HeroFrame(){
            if(cutscene==1){if(cutTime<2.8f)return (int)ChildMotion.Sleep*12;if(cutTime<5.5f)return (int)ChildMotion.Stretch*12+Mathf.Clamp((int)((cutTime-2.8f)/2.7f*12),0,11);return ChildArt.Frame(ChildMotion.Idle,clock,8);}
            if(cutscene==2){
                if(cutTime<.6f)return ChildArt.Frame(ChildMotion.Surprise,cutTime,8);
                if(cutTime<3.6f||cutTime>=11&&cutTime<11.6f)return ChildArt.Frame(ChildMotion.Walk,cutTime,12);
                if(cutTime<4.6f)return (int)ChildMotion.Pickup*12+Mathf.Clamp((int)((cutTime-3.6f)*12),0,11);
                if(cutTime<5.2f)return (int)ChildMotion.Capture*12+Mathf.Clamp((int)((cutTime-4.6f)*20),0,11);
                return ChildArt.Frame(ChildMotion.Idle,clock,8);
            }
            
            if(player.action==1)return (int)ChildMotion.Capture*12+Mathf.Clamp((int)((1-player.actionTime/tuning.captureDelay)*12),0,11);
            if(player.action==2)return (int)ChildMotion.Release*12+2;
            if(releaseAnimation>0)return (int)ChildMotion.Release*12+Mathf.Clamp(3+(int)((1-releaseAnimation/.28f)*9),3,11);
            if(player.windRunning)return ChildArt.Frame(ChildMotion.Run,clock,18);
            if(landingTime>0)return (int)ChildMotion.Land*12+Mathf.Clamp((int)((1-landingTime/.25f)*12),0,11);
            
            if(!player.grounded)return ChildArt.Frame(player.velocity.y>0?ChildMotion.Rise:ChildMotion.Fall,clock,12);
            return ChildArt.Frame(Mathf.Abs(player.velocity.x)>140?ChildMotion.Run:Mathf.Abs(player.velocity.x)>15?ChildMotion.Walk:ChildMotion.Idle,clock,Mathf.Abs(player.velocity.x)>140?18:12);
        }
        void DrawWind(WindArea w,Vector2 cam,bool onGround){
            Rect area=w.rect;
            Rect r=WorldRect(area,cam);if(r.xMax<0||r.x>960||r.y>540||r.yMax<0)return;
            Color c=w.direction.x<0?Col("e6b57e"):w.direction.y>0?Col("d6ecaa"):Col("bcf1e0");
            Color fill=c;fill.a=.11f;Box(r.x,r.y,r.width,r.height,fill);Color border=c;border.a=.4f;
            Box(r.x,r.y,2,r.height,border);Box(r.xMax-2,r.y,2,r.height,border);
            for(int i=0;i<24;i++){
                float px=Mathf.Repeat(i*31+clock*85*w.direction.x,w.rect.width),py=Mathf.Repeat(i*19+clock*70*w.direction.y,w.rect.height);
                Rect line=WorldRect(new Rect(area.x+px*area.width/w.rect.width,area.y+py*area.height/w.rect.height,w.direction.y>0?1:8,w.direction.y>0?9:1),cam);Color lc=c;lc.a=.3f+(i%3)*.17f;Box(line.x,line.y,line.width,line.height,lc);
            }
            if(w.rect.width>250){
                for(float wx=w.rect.x+30;wx<w.rect.xMax-10;wx+=65){var arrow=WorldRect(new Rect(wx,w.rect.center.y,16,12),cam);PictorialGuide.Arrow(arrow.x,arrow.y,w.direction.x<0?-1:1,c,1.5f);}
            }else Text(w.direction.y>0?"↑":w.direction.x>0?"→":"←",r.x,r.y+r.height/2-20,r.width,42,30,c,TextAnchor.MiddleCenter);
            // Ground emitter stones.
            if(onGround){Box(r.x+6,r.yMax-8,r.width-12,8,Col("597f75"));for(float x=r.x+12;x<r.xMax-10;x+=14)Box(x,r.yMax-10,6,3,c);}
        }
        float StoryDuration {get{return cutscene==1?6.5f:cutscene==2?14.3f:CliffSequence.Duration;}}
        void UpdateStory(float dt){
            if(cutscene==2){
                Vector2 end=ClearingPickup;float t=cutTime;
                if(t<5.2f)player.position=Vector2.Lerp(end-Vector2.right*200,end,Mathf.SmoothStep(0,1,Mathf.Clamp01((t-.6f)/3)));
                else if(t<6)player.position=end+Vector2.left*(42*Mathf.SmoothStep(0,1,(t-5.2f)/.8f));
                else if(t<9.8f)player.position=end+Vector2.left*42+Vector2.right*(Mathf.Sin(t*65)*.8f);
                else if(t<11)player.position=end+Vector2.left*42;
                else player.position=Vector2.Lerp(end+Vector2.left*42,end,Mathf.Clamp01((t-11)/.6f));
                if(t>=5.2f&&t-dt<5.2f){Sound("release");shake=.28f;Burst(end+new Vector2(17,24),35,Col("c7e4c4"));}
                if(t>=5.9f&&t-dt<5.9f){Sound("fall");Burst(player.position,8,Col("d8cda4"));}
                foreach(float beat in new[]{6.5f,6.9f,7.3f,7.7f})if(t>=beat&&t-dt<beat)Sound("laugh");
            }
            if(cutscene==3){
                float t=cutTime;
                var pose=CliffSequence.At(t);float q=CliffSequence.Progress(pose,t);
                Vector2 edge=CliffEdge-Vector2.right*7;
                Vector2 watch=edge-Vector2.right*88,runStart=watch-Vector2.right*48;
                if(pose<Pose.Tiptoe)player.position=watch;
                else if(pose==Pose.Tiptoe)player.position=Vector2.Lerp(watch,runStart,q);
                else if(pose==Pose.Sprint)player.position=Vector2.Lerp(runStart,edge-Vector2.right*15,q*q);
                else if(pose==Pose.Skid)player.position=Vector2.Lerp(edge-Vector2.right*15,edge,1-(1-q)*(1-q));
                else if(pose<Pose.Flight)player.position=edge;
                else if(pose==Pose.Flight)player.position=Vector2.Lerp(edge,CliffLanding,q)+Vector2.up*(420*q*(1-q));
                else player.position=CliffLanding;
                if(t>=CliffSequence.Start(Pose.Inhale)&&t-dt<CliffSequence.Start(Pose.Inhale))Sound("inhale");
                if(t>=CliffSequence.Start(Pose.Seal)&&t-dt<CliffSequence.Start(Pose.Seal)){Sound("capture");}
                if(t>=CliffSequence.Start(Pose.Flight)&&t-dt<CliffSequence.Start(Pose.Flight)){Sound("release");shake=.18f;Burst(edge,30,Col("bff5e5"));}
                if(t>=CliffSequence.Start(Pose.Sprawl)&&t-dt<CliffSequence.Start(Pose.Sprawl))Sound("fall");
            }
        }
        Texture2D StorySprite(){
            float t=cutTime;
            if(cutscene==2){
                if(t>=5.2f&&t<6)return CinematicArt.Frame(StoryMotion.Knockback,(t-5.2f)/.8f);
                if(t>=6&&t<9.8f)return CinematicArt.Frame(StoryMotion.Tremble,(t-6)*2,true);
                if(t>=9.8f&&t<11)return CinematicArt.Frame(StoryMotion.Recover,(t-9.8f)/1.2f);
                if(t>=11.6f&&t<12.8f)return CinematicArt.Frame(StoryMotion.Retrieve,(t-11.6f)/1.2f);
                if(t>=12.8f)return CinematicArt.Frame(StoryMotion.Inspect,(t-12.8f)/1.5f);
            }
            return null;
        }
        void DrawBottleScene(Vector2 cam){
            Vector2 end=ClearingPickup;float floor=end.y,x=end.x+17,t=cutTime;
            // The dropped bottle stays behind when the child is knocked backwards.
            if(t<3.6f)SpriteWorld(PixelArt.bottle,x+Mathf.Sin(clock*18)*1.5f,floor,10,16,cam);
            else if(t>=5.2f&&t<11.6f){float drop=Mathf.Clamp01((t-5.2f)/.65f);SpriteWorld(PixelArt.bottle,x,floor+14*(1-drop),10,16,cam);}
            if(t>=5.2f&&t<9.8f){
                Box(0,0,960,540,Col("15263e",.4f));for(int i=0;i<80;i++){float rx=Mathf.Repeat(i*107-clock*220,960),ry=Mathf.Repeat(i*79+clock*520,540);Box(rx,ry,2,9,Col("bcdbea",.65f));}
                if(Mathf.Repeat(t-5.2f,1.65f)<.09f)Box(0,0,960,540,Col("efffff",.65f));
                float grow=Mathf.SmoothStep(0,1,Mathf.Clamp01((t-5.2f)/.7f)),fly=Mathf.Max(0,t-8.6f);
                float laugh=t>=6&&t<8.6f?Mathf.Sin((t-6)*16):0;
                float cx=x+fly*300,cy=floor+22+grow*42+fly*80+Mathf.Abs(laugh)*4;
                if(t<6.2f)for(int i=0;i<18;i++){float q=i/17f;float sx=x+Mathf.Sin(clock*18+q*11)*(8+q*28)*grow;
                    Rect r=WorldRect(new Rect(sx,floor+25+q*65*grow,5,2),cam);Box(r.x,r.y,r.width,r.height,Col("e1f2d7",(1-q)*.75f));}
                float size=16+grow*56;SpriteWorld(HillArt.storm[fly>0?3:t>6?1:2],cx-size/2,cy,size+Mathf.Abs(laugh)*3,size-Mathf.Abs(laugh)*3,cam);
                if(t>=6&&t<8.6f)for(int i=0;i<3;i++){Rect r=WorldRect(new Rect(cx+size*.5f+4+i*5,cy+30+i*6,2,6),cam);Box(r.x,r.y,r.width,r.height,Col("e9e3d0",.7f));}
            }
        }
        void DrawCaptureScene(Vector2 cam){
            Pose pose=CliffSequence.At(cutTime);
            if(pose==Pose.Think||pose==Pose.Reach&&CliffSequence.Progress(pose,cutTime)<.35f){
                Rect thought=WorldRect(new Rect(player.position.x+7,player.position.y+34,12,15),cam);
                Text("?",thought.x,thought.y,30,34,23,Col("fff3c8"));
            }
            if(pose==Pose.Inhale){
                // Bottle lip relative to the foot pivot in the approved inhale pose.
                Vector2 mouth=player.position+new Vector2(2,13)*CliffSequence.PixelSize;
                var area=CliffWind.rect;float progress=CliffSequence.Progress(pose,cutTime);
                for(int i=0;i<32;i++){float q=Mathf.Repeat(progress*2+i/32f,1);Vector2 from=new Vector2(area.x+(i*29)%area.width,area.y+(i*19)%area.height);
                    Vector2 p=Vector2.Lerp(from,mouth,q);p.y+=Mathf.Sin(q*Mathf.PI*3+i)*8*(1-q);Rect r=WorldRect(new Rect(p.x,p.y,5*(1-q)+1,1.5f),cam);Box(r.x,r.y,r.width,r.height,Col("e6fff0",.9f));}
            }
        }
        void DrawHUD(){
            if(storyRoom==0)Text(Campaign.Label(index),25,20,120,30,18,Col("fff8e1"));
            if(player.hasBottle){Tex(player.stored==Vector2.zero?PixelArt.bottle:HillArt.bottleFilled,885,20,28,44);if(player.stored!=Vector2.zero)PictorialGuide.Arrow(924,33,player.stored.y>0?2:player.stored.x<0?-1:1,Col("fff7d8"));PictorialGuide.Key(830,27,3,player.action!=0,.7f);}
            if(storyRoom==1||Current==chapterOne&&player.position.x<sectionX[0]){
                Box(345,22,270,64,Col("263e4a",.9f));
                PictorialGuide.Key(370,40,0,Mathf.Repeat(clock,2)<1);PictorialGuide.Key(412,40,1,Mathf.Repeat(clock,2)>=1);
                Tex(ChildArt.right[ChildArt.Frame(ChildMotion.Walk,clock,12)],480,30,48,48);
                PictorialGuide.Arrow(462,48,-1,Col("fff3ce"));PictorialGuide.Arrow(550,48,1,Col("fff3ce"));
            }
            if(storyRoom!=0)return;
            float progress=Mathf.Clamp01(player.position.x/Current.width);Box(785,514,150,3,Col("6e9daa",.5f));Box(785,514,150*progress,3,Col("fff0bf"));
            if(toastTime>0){PictorialGuide.Key(450,85,2,Mathf.Repeat(clock*2,1)<.5f);PictorialGuide.Arrow(510,91,2,Col("fff8e1"));}
        }
        void DrawSign(){ /* Pictorial lessons live on the field signs; no dialogue overlay. */ }
        void DrawCinematic(){
            float end=StoryDuration;float amount=Mathf.Min(Mathf.Clamp01(cutTime*2),Mathf.Clamp01((end-cutTime)*2));
            Box(0,0,960,62*amount,Col("18283b"));Box(0,540-62*amount,960,62*amount,Col("18283b"));
            PictorialGuide.Key(872,21,4,false,.6f);PictorialGuide.Arrow(911,25,1,Col("afc9cf"),.7f);PictorialGuide.Arrow(924,25,1,Col("afc9cf"),.7f);
        }
        void DrawTitle(){
            worldScale=2;
            var scene=new Stage(0,"",480).P(0,35,480,85);Background(Vector2.zero);
            // Scenic title backdrop with the sleeping hero beneath the tree.
            for(int i=0;i<16;i++){SpriteWorld(PixelArt.dirt,i*32,-35,32,70,Vector2.zero);SpriteWorld(PixelArt.grass,i*32,30,32,12,Vector2.zero);}
            SpriteWorld(PixelArt.tree,285,35,150,173,Vector2.zero);SpriteWorld(ChildArt.right[ChildArt.Frame(ChildMotion.Idle,clock,8)],330,34,40,40,Vector2.zero);
            for(int i=0;i<12;i++)SpriteWorld(PixelArt.flower,i*43+10,35,8,15,Vector2.zero);
            Box(58,80,380,331,Col("244a54",.72f));Box(84,110,45,3,Col("e2cf92"));
            Text("바람잡이",80,165,365,85,64,Col("1d3844"));Text("바람잡이",77,161,365,85,64,Col("f5e7b5"));
            
            if(Button("여행 시작   ↵",84,304,327,43))StartGame();
            if(Button("스테이지 선택",84,359,156,34))mode=ScreenMode.Select;
            if(Button("이어 하기",252,359,159,34)){LoadStage(PlayerPrefs.GetInt("lastSection_campaign",0));}
            Text("WINDCATCHER   /   PLAYABLE DEMO",32,507,440,24,12,Col("e2e9c7"));Text("M  음악     F11  전체 화면",678,507,250,24,12,Col("e2e9c7"),TextAnchor.UpperRight);
        }
        void DrawSelection(){
            Box(0,0,960,540,Col("142e3e",.95f));Text("바람의 여정",65,45,800,50,34,Col("f1e2b0"));
            for(int i=0;i<stages.Count;i++){int col=i%3,row=i/3;if(Button(Campaign.Label(i)+"   "+stages[i].title,65+col*280,150+row*59,266,45)){LoadStage(i);}}
            if(Button("돌아가기",65,465,150,36))mode=ScreenMode.Title;
        }
        void DrawPause(){
            Box(0,0,960,540,Col("142b39",.85f));Text("잠깐, 숨 고르기",280,80,400,60,34,Col("f0e4bd"),TextAnchor.MiddleCenter);
            if(Button("계속하기",330,166,300,43))mode=ScreenMode.Play;
            if(Button("스테이지 다시 시작",330,221,300,43))Restart();
            if(Button("스테이지 선택",330,276,300,43))mode=ScreenMode.Select;
            if(Button("타이틀로",330,331,300,43))mode=ScreenMode.Title;
            Text("음악",330,406,100,24,17,Col("e5dec0"));float vol=GUI.HorizontalSlider(new Rect(405,412,225,20),music.volume,0,1);if(Mathf.Abs(vol-music.volume)>.001f){music.volume=vol;PlayerPrefs.SetFloat("music",vol);}
            PictorialGuide.Key(330,470,0,false);PictorialGuide.Key(370,470,1,false);PictorialGuide.Key(430,470,2,false);PictorialGuide.Key(510,470,3,false);
        }
        void DrawEnding(){
            Box(0,0,960,540,Col("487b91",.7f));
            Tex(ChildArt.right[ChildArt.Frame(ChildMotion.Stretch,clock,8)],410,240,144,144);Tex(PixelArt.bottle,555,290,42,66);
            for(int i=0;i<12;i++){float a=i*Mathf.PI/6;float r=100+Mathf.Sin(clock+i)*12;Box(475+Mathf.Cos(a)*r,275+Mathf.Sin(a)*r,4,4,Col("fff0b9"));}
            if(Button("타이틀로",330,425,300,44))mode=ScreenMode.Title;
        }
        IEnumerator CaptureV7QA(){
            string dir=Path.GetFullPath(Path.Combine(Application.dataPath,"../../QA_v7"));Directory.CreateDirectory(dir);
            if(Array.IndexOf(Environment.GetCommandLineArgs(),"-qaV7Still")>=0){
                yield return new WaitForSecondsRealtime(1);qaFreeze=true;LoadStoryRoom(2);StartCutscene(2);cutTime=7;UpdateStory(0);UpdateCamera(1);
                yield return new WaitForSecondsRealtime(.3f);ScreenCapture.CaptureScreenshot(Path.Combine(dir,"02_tremble.png"));yield return new WaitForSecondsRealtime(.4f);
                LoadStage(6);StartCutscene(3);cutTime=5.8f;UpdateStory(0);UpdateCamera(1);
                yield return new WaitForSecondsRealtime(.3f);ScreenCapture.CaptureScreenshot(Path.Combine(dir,"05_inspect_bottle.png"));yield return new WaitForSecondsRealtime(.4f);
                Debug.Log("V7_FINAL_FRAMING_CAPTURED");Application.Quit();yield break;
            }
            yield return new WaitForSecondsRealtime(1);LoadStoryRoom(2);bottleSceneSeen=false;StartCutscene(2);
            yield return new WaitForSecondsRealtime(5.8f);ScreenCapture.CaptureScreenshot(Path.Combine(dir,"01_knockback.png"));
            yield return new WaitForSecondsRealtime(1.3f);ScreenCapture.CaptureScreenshot(Path.Combine(dir,"02_tremble.png"));
            AssertV5(player.position.x<StoryWorld.Pickup(Current).x-35,"Knockback moved child away from dropped bottle");
            yield return new WaitForSecondsRealtime(5);ScreenCapture.CaptureScreenshot(Path.Combine(dir,"03_retrieve.png"));
            yield return new WaitForSecondsRealtime(2.8f);qaFreeze=true;
            AssertV5(cutscene==0&&player.hasBottle&&player.grounded,"New clearing sequence completes with bottle and control");
            foreach(float t in new[]{0f,5.5f,7f,10.5f,12f,14f}){StartCutscene(2);cutTime=t;EndCutscene();AssertV5(player.hasBottle&&player.grounded&&player.position==StoryWorld.Pickup(Current),"Clearing skip "+t);}
            LoadStage(6);captureSceneSeen=false;StartCutscene(3);qaFreeze=false;
            yield return new WaitForSecondsRealtime(3.5f);ScreenCapture.CaptureScreenshot(Path.Combine(dir,"04_wind_startle.png"));
            yield return new WaitForSecondsRealtime(2.3f);ScreenCapture.CaptureScreenshot(Path.Combine(dir,"05_inspect_bottle.png"));
            AssertV5(player.stored==Vector2.right,"Wind enters bottle before wonder animation");
            yield return new WaitForSecondsRealtime(4.2f);qaFreeze=true;
            AssertV5(cutscene==0&&captureSceneSeen&&player.hasBottle&&player.grounded&&player.stored==Vector2.right,"First capture returns grounded control with stored wind");
            foreach(float t in new[]{0f,3.2f,5f,9f}){StartCutscene(3);cutTime=t;EndCutscene();AssertV5(player.hasBottle&&player.stored==Vector2.right,"Capture skip "+t);}
            LoadStage(0);player.position=new Vector2(110,40);cameraPosition=Vector2.zero;ScreenCapture.CaptureScreenshot(Path.Combine(dir,"06_up_arrow_sign.png"));yield return new WaitForSecondsRealtime(.4f);
            LoadStage(7);player.position=new Vector2(90,40);cameraPosition=Vector2.zero;ScreenCapture.CaptureScreenshot(Path.Combine(dir,"07_space_sign.png"));yield return new WaitForSecondsRealtime(.4f);
            Debug.Log("V7_RUNTIME_QA_PASSED");Application.Quit();
        }
        IEnumerator CaptureV6QA(){
            yield return new WaitForSecondsRealtime(1);qaFreeze=true;LoadStage(9);
            var h=Current.thorns[0];player.position=new Vector2(h.x-65,h.y);cameraPosition=new Vector2(Current.width-StageLayout.ViewWidth,0);
            yield return new WaitForSecondsRealtime(.5f);
            string dir=Path.GetFullPath(Path.Combine(Application.dataPath,"../../QA_v6"));Directory.CreateDirectory(dir);
            ScreenCapture.CaptureScreenshot(Path.Combine(dir,"stage10_barrier.png"));yield return new WaitForSecondsRealtime(.6f);
            Debug.Log("V6_RUNTIME_CAPTURE_COMPLETE");Application.Quit();
        }
        void AssertV5(bool condition,string message){if(!condition)throw new Exception("V5 QA: "+message);Debug.Log("V5 PASS "+message);}
        IEnumerator CaptureV5QA(){
            string dir=Path.GetFullPath(Path.Combine(Application.dataPath,"../../QA_v5"));Directory.CreateDirectory(dir);
            yield return new WaitForSecondsRealtime(1);StartGame();
            yield return new WaitForSecondsRealtime(1);ScreenCapture.CaptureScreenshot(Path.Combine(dir,"prologue_sleep.png"));
            yield return new WaitForSecondsRealtime(6.5f);qaFreeze=true;
            AssertV5(storyRoom==1&&cutscene==0&&player.grounded&&!player.hasBottle,"Prologue ends in its own walkable room");
            ScreenCapture.CaptureScreenshot(Path.Combine(dir,"prologue_arrows.png"));yield return new WaitForSecondsRealtime(.4f);
            player.position.x=Current.width-15;qaFreeze=false;yield return new WaitForSecondsRealtime(1.1f);qaFreeze=true;
            AssertV5(storyRoom==0&&index==0&&cutscene==0,"Prologue exit transitions into stage one without replaying wake-up");
            LoadStage(4);player.position=new Vector2(270,155);cameraPosition=Vector2.zero;
            ScreenCapture.CaptureScreenshot(Path.Combine(dir,"stage05_detour.png"));yield return new WaitForSecondsRealtime(.4f);
            LoadStage(5);bottleSceneSeen=false;captureSceneSeen=false;player.position.x=Current.width-15;qaFreeze=false;
            yield return new WaitForSecondsRealtime(1.2f);
            AssertV5(storyRoom==2&&cutscene==2&&!player.hasBottle,"Stage six enters a separate unnumbered bottle clearing");
            yield return new WaitForSecondsRealtime(3.7f);ScreenCapture.CaptureScreenshot(Path.Combine(dir,"clearing_pickup.png"));
            yield return new WaitForSecondsRealtime(2.4f);ScreenCapture.CaptureScreenshot(Path.Combine(dir,"clearing_storm.png"));
            yield return new WaitForSecondsRealtime(5.2f);qaFreeze=true;
            AssertV5(storyRoom==2&&cutscene==0&&player.hasBottle&&bottleSceneSeen&&player.grounded,"Clearing sequence completes and grants bottle on the floor");
            float before=player.position.x;for(int i=0;i<60;i++)player.Step(Current,tuning,new Controls{move=1},1f/120);
            AssertV5(player.position.x>before+10,"Control restored after bottle scene");
            foreach(float skip in new[]{0f,3.8f,5.3f,8f,10f}){StartCutscene(2);cutTime=skip;EndCutscene();AssertV5(player.hasBottle&&player.grounded&&player.position==StoryWorld.Pickup(Current),"Skip safe at "+skip);}
            player.position.x=Current.width-15;qaFreeze=false;yield return new WaitForSecondsRealtime(1.2f);
            AssertV5(storyRoom==0&&index==6&&cutscene==3,"Clearing exits to stage seven with its first wind capture scene");
            yield return new WaitForSecondsRealtime(6);qaFreeze=true;
            AssertV5(cutscene==0&&player.stored==Vector2.right&&player.hasBottle,"First capture scene returns usable stored wind");
            ScreenCapture.CaptureScreenshot(Path.Combine(dir,"stage07_ready.png"));yield return new WaitForSecondsRealtime(.4f);
            Debug.Log("V5_RUNTIME_QA_PASSED");Application.Quit();
        }
        IEnumerator CaptureV4QA(){
            string dir=Path.GetFullPath(Path.Combine(Application.dataPath,"../../QA_v4"));Directory.CreateDirectory(dir);
            yield return new WaitForSecondsRealtime(1);qaFreeze=true;LoadStage(5);
            player.position=new Vector2(Current.width-200,400);player.grounded=false;
            if(BottleSceneRules.CanStart(Current,player))throw new Exception("Airborne bottle scene trigger regression");
            player.position=BottleSceneRules.Start(Current);player.grounded=true;
            if(!BottleSceneRules.CanStart(Current,player))throw new Exception("Clearing landing did not trigger");
            StartCutscene(2);qaFreeze=false;
            yield return new WaitForSecondsRealtime(2);ScreenCapture.CaptureScreenshot(Path.Combine(dir,"cutscene2_grounded.png"));
            yield return new WaitForSecondsRealtime(3.5f);ScreenCapture.CaptureScreenshot(Path.Combine(dir,"cutscene2_storm.png"));
            yield return new WaitForSecondsRealtime(4.5f);qaFreeze=true;
            if(cutscene!=0||!player.hasBottle||!bottleSceneSeen||!player.grounded)throw new Exception("Bottle scene did not return grounded control");
            float before=player.position.x;for(int i=0;i<30;i++)player.Step(Current,tuning,new Controls{move=1},1f/120);
            if(player.position.x<=before+1)throw new Exception("Movement did not resume");
            foreach(float skipTime in new[]{0f,2f,5f,8f}){StartCutscene(2);cutTime=skipTime;EndCutscene();if(!player.hasBottle||!player.grounded||Vector2.Distance(player.position,BottleSceneRules.End(Current))>.01f)throw new Exception("Cutscene skip regression");}
            ScreenCapture.CaptureScreenshot(Path.Combine(dir,"cutscene2_finished.png"));yield return new WaitForSecondsRealtime(.4f);
            LoadStage(7);var edge=Current.platforms[0];player.position=new Vector2(edge.xMax-25,edge.yMax);UpdateCamera(1);ScreenCapture.CaptureScreenshot(Path.Combine(dir,"next_landing.png"));yield return new WaitForSecondsRealtime(.4f);
            LoadStage(11);edge=Current.platforms[0];player.position=new Vector2(edge.xMax-25,edge.yMax);UpdateCamera(1);ScreenCapture.CaptureScreenshot(Path.Combine(dir,"air_chain_route.png"));yield return new WaitForSecondsRealtime(.4f);
            Debug.Log("V4_RUNTIME_QA_PASSED airborne trigger rejected, natural completion, four skip points, movement restored, music="+(music.clip!=null&&music.loop));Application.Quit();
        }
        IEnumerator CaptureQA(){
            string dir=Path.GetFullPath(Path.Combine(Application.dataPath,"../../QA"));Directory.CreateDirectory(dir);
            yield return new WaitForSecondsRealtime(2);ScreenCapture.CaptureScreenshot(Path.Combine(dir,"title.png"));yield return new WaitForSecondsRealtime(.5f);
            qaFreeze=true;LoadStage(0);StartCutscene(1);cutTime=1;ScreenCapture.CaptureScreenshot(Path.Combine(dir,"prologue.png"));yield return new WaitForSecondsRealtime(.5f);
            LoadStage(0);player.position=new Vector2(140,40);yield return new WaitForSecondsRealtime(.2f);ScreenCapture.CaptureScreenshot(Path.Combine(dir,"stage01.png"));yield return new WaitForSecondsRealtime(.5f);
            LoadStage(3);player.position=new Vector2(240,150);player.grounded=false;cameraPosition=new Vector2(80,50);ScreenCapture.CaptureScreenshot(Path.Combine(dir,"stage04.png"));yield return new WaitForSecondsRealtime(.5f);
            LoadStage(5);player.position=new Vector2(Current.width-225,40);cameraPosition=new Vector2(Current.width-480,0);StartCutscene(2);cutTime=5;ScreenCapture.CaptureScreenshot(Path.Combine(dir,"scene.png"));yield return new WaitForSecondsRealtime(.5f);
            LoadStage(11);player.position=new Vector2(430,100);player.grounded=false;player.stored=Vector2.right;cameraPosition=new Vector2(230,0);ScreenCapture.CaptureScreenshot(Path.Combine(dir,"stage12.png"));yield return new WaitForSecondsRealtime(.5f);
            LoadStage(7);player.position=new Vector2(500,130);player.grounded=false;player.velocity=new Vector2(650,180);player.launchTime=.28f;releaseAnimation=.32f;cameraPosition=new Vector2(300,0);ScreenCapture.CaptureScreenshot(Path.Combine(dir,"launch.png"));yield return new WaitForSecondsRealtime(.5f);
            LoadStage(12);player.position=new Vector2(600,220);cameraPosition=new Vector2(430,110);ScreenCapture.CaptureScreenshot(Path.Combine(dir,"stage13.png"));yield return new WaitForSecondsRealtime(.5f);
            Debug.Log("QA_CAPTURE_COMPLETE music="+(music.clip!=null)+" loop="+music.loop+" stages="+stages.Count);Application.Quit();
        }
    }
}





