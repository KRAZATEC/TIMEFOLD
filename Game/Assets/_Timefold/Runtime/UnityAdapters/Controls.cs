using UnityEngine;
using UnityEngine.InputSystem;
using System;
namespace Timefold {
public sealed class Controls:IControls,IDisposable {
    readonly InputActionMap game=new InputActionMap("Gameplay"),ui=new InputActionMap("UI");
    readonly InputAction walk,look,use,shift,journal,hint,run,home,pause,back,jump;
    public bool tapUse,tapShift,tapHint,tapJournal,tapPause,tapJump;
    public Vector2 stick,drag;
    int stickId=-1,dragId=-1;
    public bool Touch=>Application.isMobilePlatform || Touchscreen.current!=null;
    public bool Pad=>Gamepad.current!=null && (Keyboard.current==null||Gamepad.current.lastUpdateTime>Keyboard.current.lastUpdateTime);
    public bool Use=>game.enabled && (use.WasPressedThisFrame()||tapUse);
    public bool Shift=>game.enabled && (shift.WasPressedThisFrame()||tapShift);
    public bool Pause=>pause.WasPressedThisFrame()||back.WasPressedThisFrame()||tapPause;
    public bool Journal=>game.enabled && (journal.WasPressedThisFrame()||tapJournal);
    public bool Hint=>game.enabled && (hint.WasPressedThisFrame()||tapHint);
    public bool Run=>run.IsPressed()||stick.magnitude>.86f||walk.ReadValue<Vector2>().magnitude>.9f&&Pad;
    public bool Jump=>game.enabled && (jump.WasPressedThisFrame()||tapJump);
    public bool Center=>home.IsPressed();
    public Vector2 Motion=>Vector2.ClampMagnitude(walk.ReadValue<Vector2>()+stick,1);
    public Vector2 Look {
        get{
            Vector2 v=look.ReadValue<Vector2>()*(115*Time.deltaTime)+drag*.13f;
            if(game.enabled && Mouse.current!=null && !Application.isMobilePlatform)
                v+=Mouse.current.delta.ReadValue()*.135f;
            return v;
        }
    }
    InputAction Key(string name,string kb,string pad,InputActionMap map=null){
        var a=(map??game).AddAction(name,InputActionType.Button,"<Keyboard>/"+kb);a.AddBinding("<Gamepad>/"+pad);return a;
    }
    public Controls(){
        walk=game.AddAction("Move",InputActionType.Value,"<Gamepad>/leftStick");
        walk.AddCompositeBinding("2DVector").With("Up","<Keyboard>/w").With("Down","<Keyboard>/s").With("Left","<Keyboard>/a").With("Right","<Keyboard>/d");
        look=game.AddAction("Orbit",InputActionType.Value,"<Gamepad>/rightStick");
        use=Key("Operate","e","buttonSouth");shift=Key("Fold","q","rightShoulder");hint=Key("Hint","h","buttonWest");
        journal=Key("Records","j","buttonNorth");pause=Key("Pause","escape","start");
        jump=Key("Jump","space","buttonEast");
        run=Key("Run","leftShift","leftStickPress");home=Key("Center","r","rightStickPress");back=Key("Close","escape","buttonEast",ui);
        back.AddBinding("<Gamepad>/start");back.AddBinding("<Keyboard>/j");
        Gameplay(false);
    }
    public void Layout(bool swap){
        use.ApplyBindingOverride(0,swap?"<Keyboard>/q":"<Keyboard>/e");
        shift.ApplyBindingOverride(0,swap?"<Keyboard>/e":"<Keyboard>/q");
        use.ApplyBindingOverride(1,swap?"<Gamepad>/rightShoulder":"<Gamepad>/buttonSouth");
        shift.ApplyBindingOverride(1,swap?"<Gamepad>/buttonSouth":"<Gamepad>/rightShoulder");
    }
    public void ReadTouch(bool left)=>ReadTouch(left,new Vector2(Mathf.Max(1,Screen.width),Mathf.Max(1,Screen.height)));
    public void ReadTouch(bool left,Vector2 size){
        drag=stick=Vector2.zero;
        var screen=Touchscreen.current;
        bool held=false,looking=false;
        if(screen!=null)foreach(var t in screen.touches){
            if(!t.press.isPressed)continue;
            int id=t.touchId.ReadValue();
            var start=t.startPosition.ReadValue();
            float x=start.x/size.x,y=start.y/size.y;
            if(left)x=1-x;
            if(x<.44f && y<.6f && (stickId<0||stickId==id)){
                stickId=id;held=true;
                stick=Vector2.ClampMagnitude((t.position.ReadValue()-start)/(size.y*.118f),1);
            }else if(x>.44f && y>.35f && y<.8f && (dragId<0||dragId==id)){
                dragId=id;looking=true;drag=t.delta.ReadValue();
            }
        }
        if(!held)stickId=-1;
        if(!looking)dragId=-1;
    }
    public void Clear(){tapUse=tapShift=tapPause=tapJournal=tapHint=tapJump=false;}
    public void Gameplay(bool value){
        game.Disable();ui.Disable(); (value?game:ui).Enable(); Clear();
        stickId=dragId=-1;stick=drag=Vector2.zero;
    }
    public void Dispose(){game.Dispose();ui.Dispose();}
}
}
