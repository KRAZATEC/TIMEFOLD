using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.IO;
using System.Collections;
namespace Timefold {
public sealed partial class Session:MonoBehaviour {
    public Explorer mira;
    public Transform ori;
    DroneMotion drone;
    public Camera view;
    readonly RoomLoader loader=new RoomLoader();
    readonly InteractionCoordinator pending=new InteractionCoordinator();
    Airborne air;RenderBudget budget;
    GameStateStore store=new GameStateStore(default);
    Checkpoints disk;Options options;Controls input;Overlay ui;Soundscape sound;
    public StationRoom Room {get;private set;}
    public Snapshot S=>store.Current;
    public Stage Step {get;private set;}
    public Control Focus {get;private set;}
    bool lost,interrupted;float beat,clock,lastUse;int near=-1;
    bool lastPad;
    string lastVerb;int lastRev=-1;Control lastControl;
    static readonly string[] Names={"R01_ArchiveLobby","R02_MaintenanceGallery","R03_BotanicalLab","R04_ChronalCore"};
    static readonly string[] Lines={"Mira? Twenty years. I kept the archive light on.","The carrier was here before the deck fell.","These leaves remember the old water lines.","The core lost its settings. We need the original instructions."};
    static readonly string[] Payoffs={"The latch held. Power II is in your journal.","Carrier secured. I found Phase I on the plate.","The trellis has water. Our last record is Coolant III.","You did it. I can hear the sea."};
    static Vector3 Entry=>new Vector3(0,.075f,-2.29f);
    static Vector3 Landing=>new Vector3(0,.075f,7.46f);
    void Start(){
        drone=ori.GetComponent<DroneMotion>();
        options=Options.Load();options.Apply();budget=gameObject.AddComponent<RenderBudget>();budget.Select(options.quality,view);input=new Controls();input.Layout(options.swap);
#if TF_ROUTE
        options.swap=false;options.sensitivity=1;input.Layout(false);
#endif
        #if TF_ROUTE
        disk=new Checkpoints(Path.Combine(Application.temporaryCachePath,"Route-"+Guid.NewGuid()));
#else
        disk=new Checkpoints(Path.Combine(Application.persistentDataPath,"Aster1"));
#endif
        sound=gameObject.AddComponent<Soundscape>();sound.Init();
        ui=new GameObject("Aster interface",typeof(RectTransform)).AddComponent<Overlay>();
        ui.Init();ui.Reduced=options.reduced;ui.Large=options.large;ui.Click=()=>sound.Cue(0);
        StartCoroutine(Load(false));
    }
    IEnumerator Load(bool playing){
        Enter(ScreenMode.Loading);pending.Cancel();inRun=playing;
        string name=playing?Names[(int)S.room]:"Frontend";
        ui.Panel("TIMEFOLD","Restoring   /   "+(playing?Locations[(int)S.room]:"Aster Research Station"));
        mira.gameObject.SetActive(false);ori.gameObject.SetActive(false);
        if(!UnityEngine.Application.CanStreamedLevelBeLoaded(name)){
            inRun=false;Dialog("Room unavailable","The scene is missing from this build.","Retry",()=>StartCoroutine(Load(playing)),Title);yield break;
        }
        // Release all old room references before collecting its embedded art.
        Room=null;Focus=null;lastControl=null;air=null;
        yield return loader.Open(name);
        var scene=SceneManager.GetSceneByName(name);
        foreach(var root in scene.GetRootGameObjects())if(root.TryGetComponent(out StationRoom rr)){Room=rr;break;}
        Room.Apply(playing?S:new Snapshot{room=RoomId.ChronalCore},true);
        Focus=lastControl=null;lastRev=-1;near=-1;beat=0;
        air=Room.gameObject.AddComponent<Airborne>();
        air.Bind(Room,Room.Active.controls[0].focus,options.quality);
        if(!playing){
            view.transform.SetPositionAndRotation(new Vector3(-3.25f,3.44f,-3.21f),Quaternion.Euler(-6,2,0));
            Title();yield break;
        }
        mira.gameObject.SetActive(true);ori.gameObject.SetActive(true);
        mira.Place(S.anchor==AnchorId.Landing?Landing:S.revision==0?new Vector3(0,.06f,-5.86f):Entry);
        ori.position=mira.transform.position+new Vector3(1,1.6f,0);
        mira.CameraStep(view,Vector2.zero,0,false);
        Resume();Save();
        if(!options.mutedSpeech)ui.Say(S.CoreStabilized?"The gate is open. Come see the water.":Lines[(int)S.room]);
    }
    bool Save(){
        if(Step!=Stage.Available)return false;
        lost=!disk.Write("run",S);ui.Notice(lost?disk.Error:"");return !lost;
    }
    void OnApplicationPause(bool paused){if(paused)Suspend();}
    void OnApplicationFocus(bool focus){
        if(!focus && !Application.isBatchMode)Suspend();
        SetPointer(focus && Mode==ScreenMode.Play);
    }
    void Suspend(){
        if(!inRun || Mode!=ScreenMode.Play)return;
        pending.Cancel();
        if(Step!=Stage.Available){interrupted=true;return;}
        Save();Pause();
    }
    void OnDestroy(){SetPointer(false);input?.Dispose();}
    // Keep touch clicks queued if the EventSystem updates after this component.
    void Update(){try{Tick();}finally{input?.Clear();}}
    void Tick(){
        if(input==null||Mode==ScreenMode.Loading||!Room)return;
        float dt=Mathf.Min(.05f,Time.deltaTime);
        sound.Mix(options.master,options.score,options.ambient,options.effects,S.era==Era.Earlier,S.room==RoomId.BotanicalLab,S.room==RoomId.MaintenanceGallery,S.CoreStabilized);
        if(Mode!=ScreenMode.Play){
            if(Mode==ScreenMode.Ending){Room.Animate(dt,options.reduced);air.Advance(dt,options.reduced);if(input.Use||input.Pause)Finish();return;}
            if(!inRun){Room.Animate(dt,options.reduced);air.Advance(dt,options.reduced);}
            if(input.Pause){if(Mode==ScreenMode.Log||Mode==ScreenMode.Pause)Resume();else if(Mode==ScreenMode.Dialog)Back();else if(Mode==ScreenMode.Credits){if(inRun)Finish();else Title();}}
            return;
        }
        if(Step!=Stage.Available){mira.Pose(dt,false,true,false);return;}
        if(input.Pause){Pause();return;}
        if(input.Journal){pending.Cancel();Journal();return;}
        input.ReadTouch(options.left);
        Room.Animate(dt,options.reduced);air.Advance(dt,options.reduced);
        if(!pending.Busy){
            mira.Move(input.Motion,input.Run,dt,input.Jump);
            if(mira.Launched)sound.Cue(13);
            if(mira.Landed)sound.Cue(14);
            Room.SampleProbe(mira.transform.position);
            if(Room.Gap && S.Complete){
                float z=mira.transform.position.z;
                mira.Crossing(Mathf.Abs(z-1.75f)<.25f,Mathf.Abs(z-6.8f)<.22f);
            }
            if(mira.transform.position.y<-.24f){mira.Place(Entry);ui.Say("Back on solid ground. Stay on the marked crossing.");}
            var look=input.Look*options.sensitivity;if(options.invert)look.y=-look.y;
            mira.CameraStep(view,look,dt,input.Center);
            Search();
            if(!mira.Grounded){
                if(input.Use||input.Shift)ui.Say("Land first to use a control or fold time.",1.4f);
            }else if(input.Hint)Hint();
            else if(input.Shift){
                if(near<0)ui.Say("Stand inside the cyan rings to fold time.");
                else if(S.CoreStabilized)ui.Say("Both eras are stable. The coast is ahead.");
                else if(Room.moving>0)ui.Say("Wait for the mechanism to settle.");
                else StartCoroutine(Shift());
            }else if(input.Use && Time.time-lastUse>.21f){
                if(Focus==null)ui.Say("Move closer to the round controls.");
                else if(Room.moving>0)ui.Say("The mechanism is still moving.",1.3f);
                else if(pending.Reserve(new ObjectId(S.room,Focus.command),S)){lastUse=Time.time;clock=0;mira.Act(Focus.command.ToString(),Focus.handle);}
            }
            if(mira.Grounded && mira.transform.position.z>9.48f && Mathf.Abs(mira.transform.position.x)<2.3f){
                if(S.CoreStabilized){
                    if(Save())StartCoroutine(Close());
                    else mira.Place(Entry);
                    return;
                }
                if(store.Execute(Command.Exit,S.revision)==null){StartCoroutine(Load(true));return;}
                if(S.era==Era.Earlier){mira.Place(Entry);ui.Say("Shift back to your own time to leave.");}
            }
        }else{
            if(input.Shift)ui.Say("Finish this action first.");
            mira.Aim(Focus.pivot,dt);
            clock+=dt;
            if(clock>=.44f)Operate();
        }
        mira.Pose(dt,pending.Busy,false,S.CoreStabilized);
        if(mira.Footstep)sound.Cue(1);
        Drone(dt);Refresh();
    }
    void Search(){
        if(!mira.Grounded){
            near=-1;
            if(Focus!=null)Focus.focus.gameObject.SetActive(false);
            Focus=null;
            return;
        }
        var pos=mira.transform.position;
        near=Vector3.ProjectOnPlane(pos-Entry,Vector3.up).sqrMagnitude<1.68f?0:
            Room.Gap&&S.Complete && Vector3.ProjectOnPlane(pos-Landing,Vector3.up).sqrMagnitude<.29f?1:-1;
        Control best=null;float distance=1.85f;
        foreach(var c in Room.Active.controls){
            if(!c.Accessible(S))continue;
            Vector3 delta=c.pivot.position-pos;delta.y=0;
            if(delta.magnitude>=distance || !Clear(c))continue;
            best=c;distance=delta.magnitude;
        }
        if(best!=Focus){
            if(Focus!=null)Focus.focus.gameObject.SetActive(false);
            Focus=best;if(Focus!=null)Focus.focus.gameObject.SetActive(true);
        }
    }
    bool Clear(Control c){
        var a=mira.transform.position+Vector3.up;
        var end=c.handle.position;
        if(Vector3.Distance(a,end)>2.07f)return false;
        return !Physics.Linecast(a,end,out var hit,StationRoom.Solid,QueryTriggerInteraction.Ignore)||hit.transform.IsChildOf(c.pivot);
    }
    void Operate(){
        if(Focus==null||!Clear(Focus)){pending.Cancel();return;}
        if(Focus.command==Command.Inspect && (S.room!=RoomId.ChronalCore || S.era!=Era.Earlier)){
            pending.Cancel();ui.Say(Inspect[(int)S.room],7);sound.Cue(4);return;
        }
        if(Focus.command==Command.Stabilize && S.Calibrated && S.InstructionsRead && !disk.Write("pre-final",S)){
            pending.Cancel();ui.Notice("Cannot protect replay. Free some storage and retry.");return;
        }
        string error=pending.Commit(store);
        if(error!=null){ui.Say(error);sound.Cue(7);return;}
        Room.Apply(S,false);Save();
        air.Burst(Focus.handle.position,true);sound.Cue(2);
#if UNITY_ANDROID || UNITY_IOS
        if(options.haptic)Handheld.Vibrate();
#endif
        if(S.Complete){
            mira.Act(S.CoreStabilized?"Relief":"Discovery");beat=1;ui.Say(Payoffs[(int)S.room]);sound.Cue(6);sound.Cue(5);
        }else if(Focus.command==Command.Inspect)ui.Say(Inspect[3],7);
        else if(S.room==RoomId.MaintenanceGallery && S.BrakeLocked)ui.Say("That brake holds, but the span still misses the gate.");
        else if(S.room==RoomId.BotanicalLab && S.FlowEnabled)ui.Say("Water is flowing away from the trellis.");
        else sound.Cue(5);
        Focus=null;Search();
    }
    void Refresh(){
        if(lastPad==input.Pad && lastRev==S.revision && lastControl==Focus && lastVerb==(near<0?"far":"near"))return;
        lastPad=input.Pad;lastRev=S.revision;lastControl=Focus;lastVerb=near<0?"far":"near";
        bool earlier=S.era==Era.Earlier;int r=(int)S.room;
        string goal=S.CoreStabilized?"Walk through the coast gate.":S.Complete?(earlier?"Return to the rings and shift back.":"Cross the threshold ahead."):
            r==3 && S.InstructionsRead?(earlier?"Return to the later core.":"Set the three indices and sync."):earlier?EarlyGoals[r]:LateGoals[r];
        string use=options.swap?(lastPad?"[RB]   ":"[Q]   "):(lastPad?"[A]   ":"[E]   ");
        string fold=options.swap?(lastPad?"[A]   ":"[E]   "):(lastPad?"[RB]   ":"[Q]   ");
        string verb=Focus==null?"":(input.Touch?"Use    ":use)+Verb(Focus.command);
        if(near>=0&&!S.CoreStabilized)verb+=(verb==""?"":"     /     ")+(input.Touch?"Shift":fold+"Shift");
        if(verb=="" && S.revision==0)verb=input.Touch?(options.left?"Drag the right pad to walk":"Drag the left pad to walk"):input.Pad?"Left stick   /   Walk to the rings":"WASD   /   Walk to the rings";
        ui.Shortcuts(lastPad);
        ui.Guide("0"+(r+1)+"    /    "+Locations[r]+"      +      "+(earlier?"EARLIER":"LATER"),goal,verb);
    }
    string Verb(Command c)=>c switch{
        Command.Inspect=>"Read log",Command.Lever=>"Pull lever",Command.Brake=>S.BrakeLocked?"Release brake":"Lock brake",
        Command.Divert=>"Route   /   "+S.IrrigationRoute,Command.SelectDock=>"Dock   /   "+S.LiftDock,Command.Flow=>S.FlowEnabled?"Close valve":"Open valve",
        Command.Stabilize=>"Stabilize",_=>c+"   /   "+StationRoom.Describe(c,S)
    };
    void Drone(float dt){
        drone.Advance(dt,options.reduced,beat,Focus!=null);
        beat=Mathf.Max(0,beat-dt);
        var p=mira.transform.position+Vector3.up*1.55f;
        Vector3 offset=Quaternion.Euler(0,mira.yaw,0)*new Vector3(S.room==RoomId.ChronalCore?1.46f:1.09f,(S.room==RoomId.ChronalCore?.49f:.14f)+(options.reduced?0:Mathf.Sin(Time.time*2.7f)*.123f+beat*.33f),.4f);
        // Preserve line of sight to the selected console even when the camera turns.
        if(Focus!=null){
            var label=view.WorldToViewportPoint(Focus.text.transform.position);
            var projected=view.WorldToViewportPoint(p+offset);
            if(label.z>0 && Mathf.Abs(projected.x-label.x)<.127f && Mathf.Abs(projected.y-label.y)<.13f)
                offset+=Vector3.up*.44f;
        }
        if(Physics.SphereCast(p,.22f,offset.normalized,out var hit,offset.magnitude,StationRoom.Solid))offset=offset.normalized*Mathf.Max(.37f,hit.distance-.05f);
        ori.position=Vector3.Lerp(ori.position,p+offset,1-Mathf.Exp(-dt*6));
        Vector3 aim=(Focus==null||beat>0?p:Focus.handle.position)-ori.position;
        if(aim.sqrMagnitude>.01f)ori.rotation=Quaternion.Slerp(ori.rotation,Quaternion.LookRotation(aim),dt*5);
    }
    IEnumerator Close(){
        Enter(ScreenMode.Ending);ui.Finale(input.Touch,input.Pad,options.swap,Finish);ui.Say("Final log recovered. The coast is clear.",6);
        var start=view.transform.position;var rot=view.transform.rotation;
        for(float t=0;t<16 && Mode==ScreenMode.Ending;t+=Time.deltaTime){
            float u=Mathf.SmoothStep(0,1,t/16);
            if(!options.reduced){
                var p=Vector3.Lerp(start,new Vector3(-3.1f,3.4f,13.7f),u);
                view.transform.SetPositionAndRotation(p,Quaternion.Slerp(rot,Quaternion.LookRotation(new Vector3(7,4,41)-p),u));
            }
            Drone(Time.deltaTime);yield return null;
        }
        if(Mode==ScreenMode.Ending)Finish();
    }
}
}
