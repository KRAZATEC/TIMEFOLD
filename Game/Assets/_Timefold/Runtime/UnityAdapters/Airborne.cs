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
    Mesh chip;
    void OnDestroy(){if(chip)Destroy(chip);}
    public void Bind(StationRoom room,Transform ring,int quality){
        var random=new System.Random((int)room.wings.Length*773);
        float Value()=> (float)random.NextDouble();
        var skin=ring.GetComponent<MeshRenderer>().sharedMaterial;
        chip=new Mesh{name="Drifting salt"};
        chip.vertices=new[]{Vector3.up*.6f,Vector3.down*.6f,Vector3.left*.3f,Vector3.right*.3f,Vector3.forward*.3f,Vector3.back*.3f};
        chip.triangles=new[]{0,2,4,0,4,3,0,3,5,0,5,2,1,4,2,1,3,4,1,5,3,1,2,5};
        chip.RecalculateNormals();chip.RecalculateBounds();
        for(int i=0;i<flakes.Length;i++){
            var p=new GameObject("Air "+i).transform;p.SetParent(transform,false);
            var filter=p.gameObject.AddComponent<MeshFilter>();
            var mr=p.gameObject.AddComponent<MeshRenderer>();mr.sharedMaterial=skin;
            mr.shadowCastingMode=ShadowCastingMode.Off;mr.receiveShadows=false;
            filter.sharedMesh=chip;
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
        Shader.SetGlobalFloat("_Release",reduce?0:Mathf.Clamp01(1-pulse*1.6f));
        for(int i=0;i<flakes.Length;i++){
            var p=flakes[i];if(!p.gameObject.activeSelf)break;
            if(!reduce && i<10 && pulse<.68f){
                float a=i*2.4f, speed=small?.55f:1.45f;
                p.position=source+new Vector3(Mathf.Cos(a)*speed*pulse,(1.95f-2.8f*pulse)*pulse,Mathf.Sin(a)*speed*pulse);
            }else if(!reduce)p.position=rest[i]+new Vector3(.26f*Mathf.Sin(t*.55f+i),.36f*Mathf.Cos(t*.48f+i*.8f),.2f*Mathf.Sin(t*.91f+i));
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
