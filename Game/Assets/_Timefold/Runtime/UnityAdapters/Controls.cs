using UnityEngine;
using UnityEngine.InputSystem;
using System;
namespace Timefold {
public sealed class Controls:IControls,IDisposable {
    readonly InputActionMap game=new InputActionMap("Gameplay"),ui=new InputActionMap("UI");
    readonly InputAction walk,look,use,shift,journal,hint,run,home,pause,back;
    public bool tapUse,tapShift,tapHint,tapJournal,tapPause;
    public Vector2 stick,drag;
    int stickId=-1,dragId=-1; Vector2 origin;
    public bool Touch=>Application.isMobilePlatform || Touchscreen.current!=null;
    public bool Pad=>Gamepad.current!=null && (Keyboard.current==null||Gamepad.current.lastUpdateTime>Keyboard.current.lastUpdateTime);
    public bool Use=>use.WasPressedThisFrame()||tapUse;
    public bool Shift=>shift.WasPressedThisFrame()||tapShift;
    public bool Pause=>pause.WasPressedThisFrame()||back.WasPressedThisFrame()||tapPause;
    public bool Journal=>journal.WasPressedThisFrame()||tapJournal;
    public bool Hint=>hint.WasPressedThisFrame()||tapHint;
    public bool Run=>run.IsPressed()||stick.magnitude>.86f||walk.ReadValue<Vector2>().magnitude>.9f&&Pad;
    public bool Center=>home.IsPressed();
    public Vector2 Motion=>Vector2.ClampMagnitude(walk.ReadValue<Vector2>()+stick,1);
    public Vector2 Look {
        get{
            Vector2 v=look.ReadValue<Vector2>()*(115*Time.deltaTime)+drag*.13f;
            if(Mouse.current!=null && Mouse.current.rightButton.isPressed)v+=Mouse.current.delta.ReadValue()*.135f;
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
        run=Key("Run","leftShift","leftStickPress");home=Key("Center","r","rightStickPress");back=Key("Close","escape","buttonEast",ui);
        back.AddBinding("<Gamepad>/start");back.AddBinding("<Keyboard>/j");
        Gameplay(false);
    }
    public void ReadTouch(bool left){
        drag=Vector2.zero;
        if(Touchscreen.current==null)return;
        foreach(var t in Touchscreen.current.touches){
            int id=t.touchId.ReadValue();
            var pos=t.position.ReadValue();
            if(!t.press.isPressed){
                if(id==stickId){stickId=-1;stick=Vector2.zero;}
                if(id==dragId)dragId=-1;
                continue;
            }
            if(t.press.wasPressedThisFrame){
                float x=pos.x/Screen.width,y=pos.y/Screen.height;if(left)x=1-x;
                if(x<.44f && y<.6f && stickId<0){stickId=id;origin=pos;}
                if(x>.44f && y>.35f && y<.8f && dragId<0)dragId=id;
            }
            if(id==stickId)stick=Vector2.ClampMagnitude((pos-origin)/(Screen.height*.118f),1);
            if(id==dragId)drag=t.delta.ReadValue();
        }
    }
    public void Clear(){tapUse=tapShift=tapPause=tapJournal=tapHint=false;}
    public void Gameplay(bool value){
        game.Disable();ui.Disable(); (value?game:ui).Enable(); Clear();
        stickId=dragId=-1;stick=drag=Vector2.zero;
    }
    public void Dispose(){game.Dispose();ui.Dispose();}
}
}
