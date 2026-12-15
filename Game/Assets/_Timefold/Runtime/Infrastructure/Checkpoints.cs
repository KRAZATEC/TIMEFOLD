using UnityEngine;
using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using UnityEngine.SceneManagement;
namespace Timefold {
[Serializable] public sealed class Options:ISettings {
    public float sensitivity=1,master=.75f,score=.5f,ambient=.48f,effects=.7f;
    public bool invert,large,left,reduced,mutedSpeech,haptic,swap;
    public int quality=2;
    public static Options Load(){
        try{
            if(PlayerPrefs.HasKey("display.1")){
                var o=new Options();
                JsonUtility.FromJsonOverwrite(PlayerPrefs.GetString("display.1"),o);
                o.quality=Mathf.Clamp(o.quality,0,2);
                o.sensitivity=Mathf.Clamp(o.sensitivity,.5f,2);
                o.master=Mathf.Clamp01(o.master);o.score=Mathf.Clamp01(o.score);
                o.ambient=Mathf.Clamp01(o.ambient);o.effects=Mathf.Clamp01(o.effects);
                return o;
            }
        }
        catch(Exception e){Debug.LogWarning(e.Message);}
        return new Options{quality=Application.isMobilePlatform?0:2};
    }
    public void Save(){PlayerPrefs.SetString("display.1",JsonUtility.ToJson(this));PlayerPrefs.Save();}
    public void Apply(){

        QualitySettings.vSyncCount=0;
        QualitySettings.shadowDistance=quality==0?18:36;
        Application.targetFrameRate=quality==2?60:30;
    }
}
public sealed class Checkpoints:ICheckpoint {
    [Serializable] class Envelope {public int schema,content;public string body,hash;}
    readonly string root;
    public string Error {get;private set;}
    public bool Recovered {get;private set;}
    public Checkpoints(string directory){root=directory;}
    string FileName(string name)=>Path.Combine(root,name+".json");
    public bool Exists(string name)=>File.Exists(FileName(name))||File.Exists(FileName(name)+".bak");
    static string Hash(string text){
        using(var h=SHA256.Create())return Convert.ToBase64String(h.ComputeHash(Encoding.UTF8.GetBytes(text)));
    }
    bool Decode(string path,out Snapshot state,out bool future){
        state=default;future=false;
        if(!File.Exists(path))return false;
        try{
            var env=JsonUtility.FromJson<Envelope>(File.ReadAllText(path));
            future=env.schema>2||env.content>1;
            if(future||env.schema<1||env.content!=1||string.IsNullOrEmpty(env.body))return false;
            // Schema 1 (0.1) signs only the payload. Schema 2 also authenticates the format and content IDs.
            if(Hash(env.schema==1?env.body:"2/1/"+env.body)!=env.hash)return false;
            state=JsonUtility.FromJson<Snapshot>(env.body);
            return state.Valid && JsonUtility.ToJson(state)==env.body;
        }catch(Exception){return false;}
    }
    public bool Read(string name,out Snapshot state){
        string p=FileName(name);
        Error=null;Recovered=false;
        if(Decode(p,out state,out bool newer))return true;
        if(!newer && Decode(p+".bak",out state,out newer)){Recovered=true;return true;}
        Error=newer?"A newer version created this save.":"No readable checkpoint.";
        return false;
    }
    public bool Write(string name,Snapshot s){
        string p=FileName(name);Error=null;
        try{
            if(!s.Valid)throw new InvalidDataException();
            Directory.CreateDirectory(root);
            bool good=Decode(p,out _,out bool future);
            Decode(p+".bak",out _,out bool futureBak);
            if(future || futureBak){Error="Newer save protected. Progress is in memory only.";return false;}
            string body=JsonUtility.ToJson(s);
            var env=new Envelope{schema=2,content=1,body=body,hash=Hash("2/1/"+body)};
            using(var disk=new FileStream(p+".tmp",FileMode.Create,FileAccess.Write,FileShare.None)){
                byte[] bytes=Encoding.UTF8.GetBytes(JsonUtility.ToJson(env));disk.Write(bytes,0,bytes.Length);disk.Flush(true);
            }
            if(!Decode(p+".tmp",out _,out _))throw new IOException();
            if(File.Exists(p))File.Replace(p+".tmp",p,good?p+".bak":p+".damaged");
            else File.Move(p+".tmp",p);
            return true;
        }catch(Exception e){Error="Save failed. Progress is in memory only.";Debug.LogWarning(e.GetType().Name);return false;}
    }
}
}
