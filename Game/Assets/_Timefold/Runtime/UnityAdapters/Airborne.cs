using UnityEngine;
using UnityEngine.Rendering;
namespace Timefold {
public sealed class Airborne:MonoBehaviour {
    readonly Transform[] flakes=new Transform[48];
    readonly Vector3[] rest=new Vector3[48];
    readonly Transform[] waves=new Transform[3];
    float t,pulse=2;
    Vector3 source;
    bool small;
    public void Bind(StationRoom room,Transform ring,int quality){
        var random=new System.Random((int)room.wings.Length*773);
        float Value()=> (float)random.NextDouble();
        var skin=ring.GetComponent<MeshRenderer>().sharedMaterial;
        var mesh=ring.GetComponent<MeshFilter>().sharedMesh;
        for(int i=0;i<flakes.Length;i++){
            var p=new GameObject("Air "+i).transform;p.SetParent(transform,false);
            var filter=p.gameObject.AddComponent<MeshFilter>();
            var mr=p.gameObject.AddComponent<MeshRenderer>();mr.sharedMaterial=skin;
            mr.shadowCastingMode=ShadowCastingMode.Off;mr.receiveShadows=false;
            filter.sharedMesh=mesh;
            p.localScale=Vector3.one*(.012f+Value()*.022f);
            rest[i]=new Vector3(Value()*11-5.5f,Value()*4.6f+.42f,Value()*15-7);
            p.position=rest[i];
            flakes[i]=p;
        }
        for(int i=0;i<3;i++){
            var w=waves[i]=Instantiate(ring,transform);
            w.name="Echo "+i;w.gameObject.SetActive(false);
        }
        Limit(quality);
    }
    public void Limit(int quality){
        for(int i=0;i<flakes.Length;i++)flakes[i].gameObject.SetActive(i<quality*20);
    }
    public void Burst(Vector3 center,bool action){
        source=center;pulse=0;small=action;
    }
    public void Advance(float dt,bool reduce){
        t+=dt;pulse+=dt;
        for(int i=0;i<flakes.Length;i++){
            var p=flakes[i];if(!p.gameObject.activeSelf)break;
            if(!reduce)p.position=rest[i]+new Vector3(.26f*Mathf.Sin(t*.55f+i),.36f*Mathf.Cos(t*.48f+i*.8f),.2f*Mathf.Sin(t*.91f+i));
        }
        for(int i=0;i<waves.Length;i++){
            float age=pulse*1.43f-i*.155f;
            var wave=waves[i];
            bool active=!reduce && age>=0 && age<1;
            if(wave.gameObject.activeSelf!=active)wave.gameObject.SetActive(active);
            if(!active)continue;
            wave.position=source+Vector3.up*(small?0:age*.69f);
            wave.rotation=small?Quaternion.Euler(90,0,0):Quaternion.identity;
            wave.localScale=Vector3.one*((small?.54f:1.34f)*(1+age*.66f));
        }
    }
}
}
