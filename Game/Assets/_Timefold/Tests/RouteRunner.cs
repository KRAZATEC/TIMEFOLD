#if TF_ROUTE
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UI;
namespace Timefold {
public sealed class RouteRunner:MonoBehaviour {
    Session game;
    Keyboard keyboard;
    Mouse simulatedMouse;
    Vector2 mouseMotion;
    Key key=Key.None;
    float deadline;
    string root;
    readonly List<float> times=new List<float>();
    bool sampling,profile;
    double lastFrame,started;
    int laps;
    long peakAllocated;
    readonly List<float> elapsed=new List<float>(40000);
    void Report(){
        if(times.Count==0)return;
        var sorted=times.ToArray();System.Array.Sort(sorted);
        float Rank(float p)=>sorted[(int)((sorted.Length-1)*p)];
        Debug.Log($"TF_PROFILE lap={laps} wall={Time.realtimeSinceStartupAsDouble-started:F1} n={sorted.Length} p50={Rank(.5f):F2} p95={Rank(.95f):F2} p99={Rank(.99f):F2} peakUnityMiB={peakAllocated/1048576} liveMiB={UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong()/1048576} camera={live.width}x{live.height} tier={QualitySettings.GetQualityLevel()}");
    }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create(){
        var runner=new GameObject("Traversal QA");
        DontDestroyOnLoad(runner);runner.AddComponent<RouteRunner>();
    }
    RenderTexture live;
    Texture2D film;
    Canvas overlay;
    int frames;
    string filmDir;
    IEnumerator Start(){
        root=Path.GetFullPath(Path.Combine(Application.dataPath,"..","..","..","..","Docs","QA","v110"));
        Directory.CreateDirectory(root);deadline=Time.realtimeSinceStartup+700;
        InputSystem.settings.backgroundBehavior=InputSettings.BackgroundBehavior.IgnoreFocus;
        simulatedMouse=InputSystem.AddDevice<Mouse>();
        keyboard=InputSystem.AddDevice<Keyboard>();InputSystem.onBeforeUpdate+=Press;
        while(!(game=FindFirstObjectByType<Session>())||game.Mode!=Session.ScreenMode.Title)yield return null;
        filmDir=Path.GetFullPath(Path.Combine(Application.dataPath,"..","..","..","..","Scratch","Frames110"));
        Directory.CreateDirectory(filmDir);
        profile=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-course")>=0;
        Time.captureFramerate=30;
        Debug.Log("TF_ROUTE "+SystemInfo.operatingSystem+" "+SystemInfo.graphicsDeviceName+" "+SystemInfo.graphicsDeviceType);
        var view=game.view;
        overlay=FindFirstObjectByType<Overlay>().GetComponent<Canvas>();
        live=new RenderTexture(1280,720,24,RenderTextureFormat.ARGB32);
        view.targetTexture=live;
        view.enabled=false;
        overlay.renderMode=RenderMode.ScreenSpaceCamera;overlay.worldCamera=view;overlay.planeDistance=.3f;
        film=new Texture2D(1280,720,TextureFormat.RGB24,false);
        started=lastFrame=Time.realtimeSinceStartupAsDouble;
        do{
        if(laps>0){
            yield return Tap(Key.Escape);yield return Choose("Return to title");
            while(game.Mode!=Session.ScreenMode.Title)yield return null;
        }
        yield return Shot("00-Title");
        yield return Choose("New game");
        if(laps>0)yield return Choose("Replace checkpoint");
        yield return Arrival(0);
        yield return Shot("01-Archive");
        if(!profile){
            yield return Orbit();
            yield return Jump();
        }
        yield return Move(0,-2.35f);
        if(!profile){
            key=Key.Space;yield return null;key=Key.Q;yield return null;key=Key.None;
            yield return new WaitForSeconds(.78f);
            if(game.S.revision!=0 || game.S.era!=Era.Later || !game.mira.Grounded){
                Fail("Airborne shift was admitted");yield break;
            }
        }
        yield return Tap(Key.Q);
        yield return Shot("02-Earlier");
        yield return Move(-1.44f,-1.04f);
        yield return Tap(Key.E);
        yield return Shot("03-Shutter");
        int revision=game.S.revision;
        yield return Tap(Key.Escape);yield return Choose("Return to title");
        while(game.Mode!=Session.ScreenMode.Title)yield return null;
        yield return Choose("Continue");yield return Arrival(0);
        if(game.S.revision!=revision || !game.S.Complete || game.S.era!=Era.Earlier){Fail("Checkpoint failed");yield break;}
        yield return Move(0,-2.3f);
        yield return Tap(Key.Q);
        yield return Move(0,10.1f,true);
        yield return Arrival(1);
        yield return Shot("04-Gallery");
        yield return Tap(Key.Q);
        yield return Move(-1.47f,-1.13f);yield return Tap(Key.E);
        yield return Move(1.47f,-1.13f);yield return Tap(Key.E);
        yield return Move(0,-2.29f);yield return Tap(Key.Q);
        yield return Shot("05-Carrier");
        yield return Move(0,10.1f,true);yield return Arrival(2);
        yield return Tap(Key.Q);
        yield return Shot("06-Trellis");
        yield return Move(-1.47f,-1.16f);yield return Tap(Key.E);
        yield return Move(1.47f,-1.16f);yield return Tap(Key.E);
        yield return Move(0,-2.29f);yield return Tap(Key.Q);
        yield return Shot("07-Roots");
        yield return Move(0,10.1f,true);yield return Arrival(3);
        yield return Tap(Key.Q);yield return Move(-1.47f,-1.12f);yield return Tap(Key.E);
        yield return Move(0,-2.29f);yield return Tap(Key.Q);
        yield return Shot("08-Core");yield return Tap(Key.J);yield return Shot("09-Journal");yield return Tap(Key.Escape);
        int[] steps={2,3,1,1};
        for(int i=0;i<4;i++){
            yield return Move((i-1.5f)*2.32f,-.23f);
            for(int j=0;j<steps[i];j++)yield return Tap(Key.E);
        }
        yield return Shot("10-Stable");yield return Move(0,-.26f);
        yield return Move(0,10.2f,true);
        while(game.Mode!=Session.ScreenMode.Ending)yield return null;
        yield return Shot("11-Coast");
        if(!profile)yield return Shot("11b-Horizon",12.8f);
        yield return new WaitForSeconds(profile?16.3f:3.6f);yield return Shot("12-End");
        yield return Choose("Replay calibration");yield return Arrival(3);
        if(!game.S.Calibrated||game.S.CoreStabilized){Fail("Replay invalid");yield break;}
        laps++;
        if(profile)Report();
        }while(profile && Time.realtimeSinceStartupAsDouble-started<600);
        if(profile)File.WriteAllLines(Path.Combine(root,"Course.csv"),elapsed.ConvertAll(v=>v.ToString("F3",System.Globalization.CultureInfo.InvariantCulture)));
        Debug.Log("TF_ROUTE PASS movie="+frames+" device="+SystemInfo.graphicsDeviceName);
        Application.Quit(0);
    }
    IEnumerator Orbit(){
        float start=game.mira.yaw,turn=0;
        Debug.Log("TF_ORBIT begin frame="+frames);
        mouseMotion=new Vector2(3f/.135f,0);
        for(int i=0;i<120;i++){
            float last=game.mira.yaw;
            yield return null;
            turn+=Mathf.DeltaAngle(last,game.mira.yaw);
        }
        mouseMotion=Vector2.zero;yield return null;
        if(Mathf.Abs(turn-360)>1 || Mathf.Abs(Mathf.DeltaAngle(start,game.mira.yaw))>1){Fail("Mouse orbit "+turn);yield break;}
        Debug.Log("TF_ORBIT PASS degrees="+turn+" end="+frames);
    }
    IEnumerator Jump(){
        float baseY=game.mira.transform.position.y;
        key=Key.Space;yield return null;key=Key.None;
        yield return new WaitForSeconds(.19f);
        var height=game.mira.transform.position.y-baseY;
        if(height<.55f || height>1 || game.mira.Grounded){Fail("Jump height "+height);yield break;}
        yield return Shot("01b-Jump",.035f);
        yield return new WaitForSeconds(.25f);
        if(!game.mira.Grounded || Mathf.Abs(game.mira.transform.position.y-baseY)>.08f){Fail("Jump landing");yield break;}
        Debug.Log("TF_JUMP PASS height="+height);
    }
    void Press(){
        if(keyboard!=null)InputSystem.QueueStateEvent(keyboard,key==Key.None?new KeyboardState():new KeyboardState(key));
        if(simulatedMouse!=null)InputSystem.QueueStateEvent(simulatedMouse,new MouseState{delta=mouseMotion});
    }
    void OnDestroy(){InputSystem.onBeforeUpdate-=Press;}
    void Update(){
        if(profile){
            double now=Time.realtimeSinceStartupAsDouble;
            if(sampling && game.Mode==Session.ScreenMode.Play){
                float ms=(float)((now-lastFrame)*1000);
                times.Add(ms);elapsed.Add(ms);
            }
            if(Time.frameCount%60==0)peakAllocated=System.Math.Max(peakAllocated,UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong());
            lastFrame=now;
        }
        if(Time.realtimeSinceStartup>deadline)Fail("Timeout");
    }
    void LateUpdate(){
        if(game && game.Mode==Session.ScreenMode.Loading)return;
        if(profile && live && game && game.view){game.view.Render();return;}
        if(!live || !game || !game.view || Time.frameCount%2!=0)return;
        Canvas.ForceUpdateCanvases();
        game.view.Render();
        var old=RenderTexture.active;
        RenderTexture.active=live;
        film.ReadPixels(new Rect(0,0,1280,720),0,0,false);
        File.WriteAllBytes(Path.Combine(filmDir,(frames++).ToString("D5")+".jpg"),film.EncodeToJPG(90));
        RenderTexture.active=old;
    }
    void Fail(string msg){Debug.LogError("TF_ROUTE "+msg+" "+(game?game.Mode+" "+game.S.room+" "+game.S.era+" "+game.mira.transform.position:"Boot"));Application.Quit(2);}
    IEnumerator Choose(string label){
        yield return null;
        foreach(var b in FindObjectsByType<Button>(FindObjectsSortMode.None))
            if(b.name=="Choose "+label){b.onClick.Invoke();yield break;}
        Fail("Missing "+label);
    }
    IEnumerator Arrival(int i){
        sampling=false;
        while(game.Mode!=Session.ScreenMode.Play || (int)game.S.room!=i)yield return null;
        deadline=Time.realtimeSinceStartup+700;
        yield return new WaitForSeconds(.48f);sampling=true;
    }
    IEnumerator Shot(string file,float delay=.42f){
        yield return new WaitForSeconds(delay);
        if(!game.Room.LightingReady){Fail("Missing illumination");yield break;}
        if(profile)yield break;
        Debug.Log("TF_ROUTE "+file+" "+game.Mode+" "+game.S.room+" "+game.S.era+" rev "+game.S.revision+" frame="+frames);
        Canvas.ForceUpdateCanvases();
        game.view.Render();
        var old=RenderTexture.active;
        RenderTexture.active=live;
        var pixels=new Texture2D(1280,720,TextureFormat.RGB24,false);
        pixels.ReadPixels(new Rect(0,0,1280,720),0,0);pixels.Apply();
        File.WriteAllBytes(Path.Combine(root,file+".png"),pixels.EncodeToPNG());Destroy(pixels);
        RenderTexture.active=old;
        yield return new WaitForSeconds(.34f);
    }
    IEnumerator Tap(Key k){
        Debug.Log("TF_KEY frame="+frames+" "+k+" "+game.mira.transform.position+" "+game.Focus?.command);
        key=k;yield return null;yield return null;key=Key.None;
        yield return new WaitForSeconds(k==Key.E?1.98f:k==Key.Q?1.36f:.4f);
    }
    IEnumerator Move(float x,float z,bool exit=false){
        float end=Time.realtimeSinceStartup+120;
        int ticks=0;
        while(game.Mode==Session.ScreenMode.Play){
            var p=game.mira.transform.position;
            float dx=x-p.x,dz=z-p.z;
            if(Mathf.Abs(dx)>.23f)key=dx>0?Key.D:Key.A;
            else if(Mathf.Abs(dz)>.23f)key=dz>0?Key.W:Key.S;
            else break;
            if(++ticks%120==0)Debug.Log("TF_ROUTE movement "+p+" speed="+game.mira.Speed+" key="+key+" pressed="+keyboard[key].isPressed+" enabled="+keyboard.enabled);
            if(Time.realtimeSinceStartup>end){Fail("Blocked moving to "+x+","+z);yield break;}
            yield return null;
        }
        key=Key.None;yield return new WaitForSeconds(.33f);
    }
}
}
#endif
