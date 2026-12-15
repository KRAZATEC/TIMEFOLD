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
