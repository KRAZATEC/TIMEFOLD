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
    Key key=Key.None;
    float deadline;
    string root;
    readonly List<float> times=new List<float>();
    bool sampling;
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
        root=Path.GetFullPath(Path.Combine(Application.dataPath,"..","..","..","Docs","QA"));
        Directory.CreateDirectory(root);deadline=Time.realtimeSinceStartup+700;
        keyboard=InputSystem.AddDevice<Keyboard>();InputSystem.onBeforeUpdate+=Press;
        while(!(game=FindFirstObjectByType<Session>())||game.Mode!=Session.ScreenMode.Title)yield return null;
        filmDir=Path.GetFullPath(Path.Combine(Application.dataPath,"..","..","..","Scratch","Frames"));
        Directory.CreateDirectory(filmDir);
        Time.captureFramerate=30;
        var view=game.view;
        overlay=FindFirstObjectByType<Overlay>().GetComponent<Canvas>();
        live=new RenderTexture(1280,720,24,RenderTextureFormat.ARGB32);
        view.targetTexture=live;
        overlay.renderMode=RenderMode.ScreenSpaceCamera;overlay.worldCamera=view;overlay.planeDistance=.3f;
        film=new Texture2D(768,432,TextureFormat.RGB24,false);
        yield return Shot("00-Title");
        yield return Choose("New game");
        yield return Arrival(0);
        yield return Shot("01-Archive");
        yield return Move(0,-2.35f);
        yield return Tap(Key.Q);
        yield return Shot("02-Earlier");
        yield return Move(-1.44f,-1.04f);
        yield return Tap(Key.E);
        yield return Shot("03-Shutter");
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
        yield return new WaitForSeconds(16.3f);yield return Shot("12-End");
        yield return Choose("Replay calibration");yield return Arrival(3);
        if(!game.S.Calibrated||game.S.CoreStabilized){Fail("Replay invalid");yield break;}
        Debug.Log("TF_ROUTE PASS movie="+frames+" device="+SystemInfo.graphicsDeviceName);
        Application.Quit(0);
    }
    void Press(){if(keyboard!=null)InputSystem.QueueStateEvent(keyboard,key==Key.None?new KeyboardState():new KeyboardState(key));}
    void OnDestroy(){InputSystem.onBeforeUpdate-=Press;}
    void Update(){
        if(sampling)times.Add(Time.unscaledDeltaTime*1000);
        if(Time.realtimeSinceStartup>deadline)Fail("Timeout");
    }
    void LateUpdate(){
        if(!live || !game || !game.view || Time.frameCount%3!=0)return;
        Canvas.ForceUpdateCanvases();
        game.view.Render();
        var old=RenderTexture.active;
        var thumb=RenderTexture.GetTemporary(768,432,0,RenderTextureFormat.ARGB32);
        Graphics.Blit(live,thumb);
        RenderTexture.active=thumb;
        film.ReadPixels(new Rect(0,0,768,432),0,0);film.Apply();
        File.WriteAllBytes(Path.Combine(filmDir,(frames++).ToString("D5")+".jpg"),film.EncodeToJPG(84));
        RenderTexture.active=old;RenderTexture.ReleaseTemporary(thumb);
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
    IEnumerator Shot(string file){
        yield return new WaitForSeconds(.42f);
        Debug.Log("TF_ROUTE "+file+" "+game.Mode+" "+game.S.room+" "+game.S.era+" rev "+game.S.revision);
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
        Debug.Log("TF_KEY "+k+" "+game.mira.transform.position+" "+game.Focus?.command);
        key=k;yield return null;yield return null;key=Key.None;
        yield return new WaitForSeconds(k==Key.E?1.98f:k==Key.Q?1.36f:.4f);
    }
    IEnumerator Move(float x,float z,bool exit=false){
        float end=Time.realtimeSinceStartup+180;
        while(game.Mode==Session.ScreenMode.Play){
            var p=game.mira.transform.position;
            float dx=x-p.x,dz=z-p.z;
            if(Mathf.Abs(dx)>.23f)key=dx>0?Key.D:Key.A;
            else if(Mathf.Abs(dz)>.23f)key=dz>0?Key.W:Key.S;
            else break;
            if(Time.realtimeSinceStartup>end){Fail("Blocked moving to "+x+","+z);yield break;}
            yield return null;
        }
        key=Key.None;yield return new WaitForSeconds(.33f);
    }
}
}
#endif
