#if UNITY_EDITOR
using System.Collections;
using System.Reflection;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using Timefold;
using UnityEditor.SceneManagement;
public class StationTests {
    Session s;
    const BindingFlags Hidden=BindingFlags.Instance|BindingFlags.NonPublic;
    IEnumerator WaitFor(System.Func<bool> when){
        float until=Time.realtimeSinceStartup+40;
        while(!when()){Assert.Less(Time.realtimeSinceStartup,until);yield return null;}
    }
    IEnumerator Fold(){
        yield return s.StartCoroutine((IEnumerator)typeof(Session).GetMethod("Shift",Hidden).Invoke(s,null));
    }
    [UnityTest] public IEnumerator InputMapsAndHandedness(){
        var original=InputSystem.settings;
        var temporary=Object.Instantiate(original);
        temporary.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        temporary.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
        InputSystem.settings=temporary;
        var gamepad=InputSystem.AddDevice<Gamepad>();
        var screen=InputSystem.AddDevice<Touchscreen>();InputSystem.EnableDevice(screen);
        using(var control=new Controls()){
            try{
                control.Gameplay(true);
                InputSystem.QueueStateEvent(gamepad,new GamepadState().WithButton(GamepadButton.South));
                yield return null;Assert.True(control.Use);
                InputSystem.QueueStateEvent(gamepad,new GamepadState());yield return null;
                control.Gameplay(false);
                InputSystem.QueueStateEvent(gamepad,new GamepadState().WithButton(GamepadButton.South));
                yield return null;Assert.False(control.Use);
                InputSystem.QueueStateEvent(gamepad,new GamepadState());yield return null;
                control.Layout(true);control.Gameplay(true);
                InputSystem.QueueStateEvent(gamepad,new GamepadState().WithButton(GamepadButton.South));
                yield return null;Assert.True(control.Shift);Assert.False(control.Use);
                InputSystem.QueueStateEvent(gamepad,new GamepadState().WithButton(GamepadButton.East));
                yield return null;Assert.True(control.Jump);
                control.Gameplay(false);Assert.False(control.Jump);
                control.Gameplay(true);control.tapJump=true;Assert.True(control.Jump);
                control.Clear();
                for(int hand=0;hand<2;hand++){
                    var size=hand==0?new Vector2(2400,1080):new Vector2(1440,1080);
                    var start=new Vector2(size.x*(hand==1?.82f:.18f),size.y*.22f);
                    void Touch(UnityEngine.InputSystem.TouchPhase phase,Vector2 pos){InputSystem.QueueStateEvent(screen,new TouchState{
                        touchId=hand+1,phase=phase,position=pos,pressure=1});InputSystem.Update();}
                    Touch(UnityEngine.InputSystem.TouchPhase.Began,start);control.ReadTouch(hand==1,size);
                    Touch(UnityEngine.InputSystem.TouchPhase.Moved,start+Vector2.up*size.y*.2f);control.ReadTouch(hand==1,size);
                    Assert.Greater(control.Motion.y,.95f,$"hand={hand} current={Touchscreen.current==screen} pressed={screen.primaryTouch.press.isPressed} start={screen.primaryTouch.startPosition.ReadValue()} pos={screen.primaryTouch.position.ReadValue()}");
                    Touch(UnityEngine.InputSystem.TouchPhase.Ended,start);control.ReadTouch(hand==1,size);
                    Assert.AreEqual(Vector2.zero,control.Motion);
                }
            }finally{
                InputSystem.RemoveDevice(gamepad);InputSystem.RemoveDevice(screen);
                InputSystem.settings=original;Object.Destroy(temporary);
            }
        }
    }
    [Test] public void JumpHeightCeilingAndRepeatedLandings(){
        // Isolate collisions from the currently loaded scene without modifying it.
        var pad=new GameObject("Jump pad",typeof(BoxCollider));
        pad.transform.position=new Vector3(90,-.5f,0);
        pad.GetComponent<BoxCollider>().size=new Vector3(15,1,15);
        var actor=new GameObject("Test mover",typeof(CharacterController));
        var controller=actor.GetComponent<CharacterController>();
        controller.height=1.81f;controller.center=Vector3.up*.91f;controller.radius=.3f;controller.skinWidth=.025f;
        var ceiling=new GameObject("Ceiling",typeof(BoxCollider));
        ceiling.SetActive(false);
        try{
            var mover=actor.AddComponent<Explorer>();
            mover.Place(new Vector3(90,.06f,0));
            Physics.SyncTransforms();
            const float step=1/60f;
            for(int i=0;i<20;i++)mover.Move(Vector2.zero,false,step);
            Assert.True(mover.Grounded);
            float start=actor.transform.position.y;
            for(int attempt=0;attempt<3;attempt++){
                float high=start;int launches=0,landings=0;
                if(attempt==2){
                    ceiling.transform.position=new Vector3(90,2.6f,0);
                    ceiling.GetComponent<BoxCollider>().size=new Vector3(8,1,8);
                    ceiling.SetActive(true);Physics.SyncTransforms();
                }
                for(int i=0;i<60;i++){
                    mover.Move(Vector2.zero,false,step,i==0 || (attempt==1 && i==10));
                    high=Mathf.Max(high,actor.transform.position.y);
                    if(mover.Launched)launches++;
                    if(mover.Landed)landings++;
                }
                Assert.AreEqual(1,launches);Assert.AreEqual(1,landings);
                Assert.True(mover.Grounded);
                Assert.That(high-start,attempt==2?Is.InRange(.08f,.35f):Is.InRange(.76f,.88f));
            }
        }finally{Object.DestroyImmediate(actor);Object.DestroyImmediate(ceiling);Object.DestroyImmediate(pad);}
    }
    [Test] public void FullOrbitAndRecenter(){
        var actor=new GameObject("Orbit subject",typeof(CharacterController));
        var view=new GameObject("Orbit view",typeof(Camera));
        try{
            var mover=actor.AddComponent<Explorer>();
            mover.Place(new Vector3(100,0,0));
            var cam=view.GetComponent<Camera>();
            for(int i=1;i<=8;i++){
                mover.CameraStep(cam,new Vector2(90,0),.033f,false);
                Assert.Less(Mathf.Abs(Mathf.DeltaAngle(90*i,mover.yaw)),.01f);
                var expected=Quaternion.Euler(16,90*i,0);
                Assert.Less(Quaternion.Angle(expected,cam.transform.rotation),.1f);
            }
            mover.CameraStep(cam,new Vector2(-72,400),.033f,false);
            Assert.AreEqual(288,mover.yaw);Assert.AreEqual(-14,mover.pitch);
            for(int i=0;i<90;i++)mover.CameraStep(cam,Vector2.zero,.03f,true);
            Assert.Less(Mathf.Abs(Mathf.DeltaAngle(0,mover.yaw)),.1f);Assert.AreEqual(16,mover.pitch,.1f);
        }finally{Object.DestroyImmediate(actor);Object.DestroyImmediate(view);}
    }
    void Lighting(Era era){
        var w=s.Room.wings[(int)era];
        Assert.True(s.Room.LightingReady);
        Assert.AreSame(w.diffuse,LightmapSettings.lightmaps[0].lightmapColor);
        Assert.AreSame(w.reflection.customBakedTexture,RenderSettings.customReflectionTexture);
        Assert.AreEqual(15,w.probes.Length);
        foreach(var r in w.structure)Assert.AreEqual(0,r.lightmapIndex);
        Assert.AreNotEqual(LightShadows.None,s.Room.key.GetComponent<Light>().shadows);
        Assert.AreNotSame(s.Room.wings[0].diffuse,s.Room.wings[1].diffuse);
    }
    [UnityTest] public IEnumerator SessionAndRollback(){
        yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/_Timefold/Scenes/Boot.unity",new LoadSceneParameters(LoadSceneMode.Single));
        yield return WaitFor(()=> (s=Object.FindFirstObjectByType<Session>()) && s.Mode==Session.ScreenMode.Title);
        Assert.AreEqual(1,Object.FindObjectsByType<Session>(FindObjectsSortMode.None).Length);
        string dir=Path.Combine(Application.temporaryCachePath,System.Guid.NewGuid().ToString());
        var disk=new Checkpoints(dir);
        typeof(Session).GetField("disk",Hidden).SetValue(s,disk);
        GameObject.Find("Choose New game").GetComponent<Button>().onClick.Invoke();
        yield return WaitFor(()=>s.Mode==Session.ScreenMode.Play);
        Assert.AreEqual(2,SceneManager.sceneCount);
        Assert.AreEqual(RoomId.ArchiveLobby,s.S.room);Lighting(Era.Later);
        int loops=0;
        foreach(var a in s.GetComponents<AudioSource>()){
            Assert.IsNotNull(a.outputAudioMixerGroup);
            if(a.loop)loops++;
        }
        Assert.AreEqual(3,loops);
        s.mira.Place(new Vector3(0,.06f,-2.29f));yield return null;yield return null;
        var obstacle=new GameObject("Invalid arrival",typeof(BoxCollider));
        obstacle.layer=9;obstacle.transform.position=new Vector3(0,1,-2.29f);
        yield return Fold();Assert.AreEqual(0,s.S.revision);Assert.AreEqual(Era.Later,s.S.era);
        Object.Destroy(obstacle);yield return null;
        var controller=(GameStateStore)typeof(Session).GetField("store",Hidden).GetValue(s);
        int count=0;controller.EraChanged+=_=>count++;
        var routine=s.StartCoroutine(Fold());
        yield return WaitFor(()=>s.Step==Timefold.Stage.Verify || s.Step==Timefold.Stage.Resume);
        Assert.AreEqual(Timefold.Stage.Verify,s.Step);
        Assert.AreEqual(Era.Later,s.S.era);
        typeof(Session).GetField("interrupted",Hidden).SetValue(s,true);
        yield return routine;
        Lighting(Era.Later);Assert.AreEqual(0,count);Assert.AreEqual(0,s.S.revision);Assert.AreEqual(Session.ScreenMode.Pause,s.Mode);
        GameObject.Find("Choose Resume").GetComponent<Button>().onClick.Invoke();yield return null;
        yield return Fold();Lighting(Era.Earlier);Assert.AreEqual(1,count);Assert.AreEqual(Era.Earlier,s.S.era);
        Assert.True(disk.Read("run",out var restored));Assert.AreEqual(1,restored.revision);
        yield return Fold();Lighting(Era.Later);Assert.AreEqual(2,count);Assert.AreEqual(Era.Later,s.S.era);
        Assert.True(s.Room.wings[0].shell.activeSelf);Assert.False(s.Room.wings[1].shell.activeSelf);
        Assert.AreEqual(1,Object.FindObjectsByType<Explorer>(FindObjectsSortMode.None).Length);
    }
}
#endif
