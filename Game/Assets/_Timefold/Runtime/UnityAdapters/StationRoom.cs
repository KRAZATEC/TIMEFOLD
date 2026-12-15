using UnityEngine;
using TMPro;
namespace Timefold {
[System.Serializable] public class Control {
    public Transform pivot,focus,handle;
    public TMP_Text text;
    public Command command;
    public bool Accessible(Snapshot s)=>command==Command.Inspect || (!s.Complete && (s.room==RoomId.ChronalCore?s.era==Era.Later:s.era==Era.Earlier));
}
[System.Serializable] public class Wing {
    public GameObject shell,collision;
    public Transform door,weight,fan,carrier,roots,flow,lightStrip;
    public Control[] controls;
    public Transform[] rings, leaves;
    public Light lamp;
    public MeshRenderer[] structure;
    public Vector4[] placements;
    public Color[] probes;
    public Texture2D diffuse;
    public ReflectionProbe reflection;
}
public class StationRoom:MonoBehaviour {
    void Awake(){
#if !UNITY_EDITOR
        // No CPU collision or subsequent deformation uses the combined visual meshes.
        foreach(var filter in GetComponentsInChildren<MeshFilter>(true)){
            var mesh=filter.sharedMesh;
            if(mesh && mesh.isReadable && mesh.name.EndsWith(" sections",System.StringComparison.Ordinal))mesh.UploadMeshData(true);
        }
#endif
    }
    public Wing[] wings=new Wing[2];
    public Wing Active {get;private set;}
    public bool Gap {get;private set;}
    public float moving;
    public Transform key;
    Snapshot state;
    float time,slide,angle;
    Vector3 departure;
    public const int Solid=1<<0|1<<8|1<<9;
    public static int Mask(Era era)=>1|(1<<(8+(int)era));
    Vector3 sampled;
    public bool LightingReady=>Active!=null && Active.diffuse && Active.reflection && Active.reflection.customBakedTexture &&
        Active.probes.Length==15 && Active.placements.Length==Active.structure.Length &&
        LightmapSettings.lightmaps.Length==1 && LightmapSettings.lightmaps[0].lightmapColor==Active.diffuse &&
        RenderSettings.customReflectionTexture==Active.reflection.customBakedTexture;
    void BindLighting(){
        LightmapSettings.lightmapsMode=LightmapsMode.NonDirectional;
        LightmapSettings.lightmaps=new[]{new LightmapData{lightmapColor=Active.diffuse}};
        for(int i=0;i<Active.structure.Length;i++){
            var piece=Active.structure[i];
            piece.lightmapIndex=0;piece.lightmapScaleOffset=Active.placements[i];
        }
        RenderSettings.defaultReflectionMode=UnityEngine.Rendering.DefaultReflectionMode.Custom;
        RenderSettings.customReflectionTexture=Active.reflection.customBakedTexture;
        RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Custom;
        sampled=Vector3.positiveInfinity;
        SampleProbe(new Vector3(0,1,-2));
    }
    void OnDisable(){
        if(Active!=null && LightmapSettings.lightmaps.Length==1 && LightmapSettings.lightmaps[0].lightmapColor==Active.diffuse){
            LightmapSettings.lightmaps=System.Array.Empty<LightmapData>();
            RenderSettings.customReflectionTexture=null;
        }
    }
    public void SampleProbe(Vector3 pos){
        if((pos-sampled).sqrMagnitude<.018f)return;
        sampled=pos;
        float x=Mathf.Clamp(pos.x*.25f+1,0,2),z=Mathf.Clamp(pos.z*.25f+1.5f,0,4);
        int col=Mathf.Min((int)x,1),row=Mathf.Min((int)z,3),i=row*3+col;
        var p=Active.probes;
        Color c=Color.Lerp(Color.Lerp(p[i],p[i+1],x-col),Color.Lerp(p[i+3],p[i+4],x-col),z-row);
        if(state.CoreStabilized)c=Color.Lerp(c,new Color(.69f,.59f,.51f),.66f);
        var fill=new UnityEngine.Rendering.SphericalHarmonicsL2();
        fill.AddAmbientLight(c*1.42f+new Color(.12f,.13f,.16f));
        RenderSettings.ambientProbe=fill;
    }
    public void Apply(Snapshot s,bool snap){
        state=s;
        int k=(int)s.era; bool early=k==1;
        Active=wings[k];Gap=s.room==RoomId.MaintenanceGallery || s.room==RoomId.BotanicalLab;
        for(int i=0;i<2;i++){
            var w=wings[i];w.shell.SetActive(i==k);w.collision.SetActive(i==k);
            if(w.carrier){
                w.carrier.gameObject.SetActive(i==1 || s.Parked);
                if(snap)w.carrier.localPosition=Carrier(s);
                if(i==k)departure=w.carrier.localPosition;
            }
            if(w.roots)w.roots.gameObject.SetActive(i==0 && s.Grown);
            if(w.flow)w.flow.gameObject.SetActive(s.FlowEnabled && s.IrrigationRoute==Route.Trellis);
            w.lightStrip.gameObject.SetActive(s.Complete);
            foreach(var c in w.controls){
                c.focus.gameObject.SetActive(false);
                c.text.text=Describe(c.command,s);
                if(snap)c.handle.localRotation=Quaternion.Euler(0,0,Turn(c.command,s));
            }
        }
        if(snap){slide=Open?1:0;moving=0;}
        else moving=1.18f;
        Door();
        bool warm=early||s.CoreStabilized;
        Shader.SetGlobalFloat("_AsterSun",warm?1:0);
        BindLighting();
        RenderSettings.fog=true;RenderSettings.fogMode=FogMode.Exponential;
        RenderSettings.fogDensity=warm?.012f:.022f;
        RenderSettings.fogColor=warm?new Color(.95f,.77f,.58f):new Color(.41f,.67f,.79f);
        var light=key.GetComponent<Light>();
        light.color=warm?new Color(1,.81f,.61f):new Color(.7f,.87f,1);
        light.intensity=warm?2.06f:1.69f;
        light.shadowStrength=.63f;

        Active.lamp.transform.localPosition=new Vector3(1.3f,3.65f,-3.74f);
        Active.lamp.range=12;Active.lamp.intensity=7;
        Active.lamp.color=warm?new Color(1,.86f,.7f):new Color(.67f,.88f,1);
        key.rotation=Quaternion.Euler(warm?43:54,warm?128:-130,0);
        Physics.SyncTransforms();
    }
    public static string Roman(int n)=>n==0?"-":n==1?"I":n==2?"II":"III";
    public static string Describe(Command c,Snapshot s)=>c switch {
        Command.Lever=>s.Complete?"LATCHED":"RELEASE",
        Command.Brake=>s.BrakeLocked?"LOCKED":"BRAKE",
        Command.SelectDock=>s.LiftDock==Dock.ServiceBridge?"SERVICE":s.LiftDock==Dock.Cargo?"CARGO":"INSPECT",
        Command.Divert=>s.IrrigationRoute.ToString().ToUpperInvariant(),
        Command.Flow=>s.FlowEnabled?"OPEN":"SHUT",
        Command.Power=>"PWR  "+Roman(s.PowerIndex),
        Command.Coolant=>"H2O  "+Roman(s.CoolantIndex),
        Command.Phase=>"PHS  "+Roman(s.PhaseIndex),
        Command.Stabilize=>s.CoreStabilized?"STABLE":"SYNC",
        _=>"LOG  /  0"+((int)s.room+1)
    };
    static float Turn(Command c,Snapshot s)=>c switch {
        Command.Lever=>s.Complete?120:0, Command.Brake=>s.BrakeLocked?90:0,
        Command.SelectDock=>(int)s.LiftDock*120, Command.Divert=>(int)s.IrrigationRoute*120,
        Command.Flow=>s.FlowEnabled?135:0,Command.Power=>s.PowerIndex*90,
        Command.Coolant=>s.CoolantIndex*90,Command.Phase=>s.PhaseIndex*90,_=>0
    };
    bool Open => state.Complete && (state.era==Era.Later || state.room==RoomId.ArchiveLobby);
    static Vector3 Carrier(Snapshot s)=>new Vector3(((int)s.LiftDock-1)*3.7f,0,4.5f);
    void Door(){
        float u=Mathf.SmoothStep(0,1,slide);
        Active.door.localPosition=Vector3.up*(2.16f+u*4.5f);
        Active.weight.localPosition=Vector3.up*(3.77f-u*3);
    }
    public void Animate(float dt,bool reduced){
        time+=dt; moving=Mathf.Max(0,moving-dt);
        slide=Mathf.MoveTowards(slide,Open?1:0,dt*.84f); Door();
        if(Active.carrier)Active.carrier.localPosition=Vector3.Lerp(departure,Carrier(state),Mathf.SmoothStep(0,1,1-moving/1.18f));
        foreach(var c in Active.controls)c.handle.localRotation=Quaternion.RotateTowards(c.handle.localRotation,Quaternion.Euler(0,0,Turn(c.command,state)),dt*190);
        if(Active.flow)Active.flow.localScale=new Vector3(1,1,.94f+.06f*Mathf.Sin(time*8));
        if(reduced){if(state.CoreStabilized)foreach(var ring in Active.rings)ring.localRotation=Quaternion.identity;return;}
        Shader.SetGlobalFloat("_AsterWind",time);
        Active.fan.Rotate(0,0,dt*(state.era==Era.Earlier?65:9));
        for(int i=0;i<Active.leaves.Length;i++)Active.leaves[i].localRotation=Quaternion.Euler(0,0,Mathf.Sin(time+i)*4);
        angle+=dt*30;
        for(int i=0;i<Active.rings.Length;i++){
            var t=Active.rings[i];
            t.localRotation=state.CoreStabilized?Quaternion.Slerp(t.localRotation,Quaternion.identity,dt*2):
                Quaternion.Euler(Mathf.Sin(time+i*2)*37,angle*(i%2==0?1:-1)+i*60,0);
        }
    }
}
}
