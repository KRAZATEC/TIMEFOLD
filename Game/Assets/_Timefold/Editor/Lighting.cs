using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using Timefold;
public static partial class StationBuilder {
    // The direct sun stays dynamic. Bake a separate diffuse sky, local bounce and contact occlusion term.
    static readonly Vector3[] SkyRays={
        new Vector3(.48f,.88f,.07f),new Vector3(-.74f,.57f,.38f),new Vector3(.36f,.54f,-.76f),
        new Vector3(-.28f,.85f,-.46f),new Vector3(.64f,.36f,.67f),new Vector3(-.86f,.33f,-.39f),
        new Vector3(.06f,.64f,.77f),new Vector3(.76f,.27f,-.59f)
    };
    static void BakeLight(StationRoom room,int r,int k,string folder){
        var w=room.wings[k];
        for(int i=0;i<2;i++)room.wings[i].shell.SetActive(i==k);
        bool warm=k==1;
        string key=folder+"/R0"+(r+1)+(warm?"Sun":"Tide");
        var stable=w.shell.GetComponentsInChildren<MeshRenderer>()
            .Where(m=>m.transform.parent==w.shell.transform && m.GetComponent<MeshFilter>().sharedMesh==meshes["Panel"] &&
            m.bounds.size.sqrMagnitude>4 && m.sharedMaterial!=finishes["Water"] && m.sharedMaterial!=finishes["Pane"] && m.sharedMaterial!=finishes["Shaft"] && m.bounds.size.y>.2f).ToArray();
        var casters=w.shell.GetComponentsInChildren<MeshRenderer>()
            .Where(m=>m.bounds.size.sqrMagnitude>1.12f && m.bounds.size.y>.18f && m.bounds.min.y>-.62f &&
                m.bounds.size.x<14 && !m.transform.IsChildOf(w.door) && (!w.carrier || !m.transform.IsChildOf(w.carrier)) &&
                (!w.roots || !m.transform.IsChildOf(w.roots)) && m.bounds.size.z<22)
            .Select(m=>m.bounds).ToArray();
        int grid=Mathf.CeilToInt(Mathf.Sqrt(stable.Length)), tile=512/grid;
        const int side=512;
        if(stable.Length<20||tile<24)throw new System.Exception("Structural lightmap budget invalid");
        var map=new Color[side*side];var panel=meshes["Panel"];var uv=panel.uv2;
        var tris=panel.triangles;var v=panel.vertices;var ns=panel.normals;
        if(uv.Length!=v.Length)throw new System.Exception("Panel UV2 absent");
        w.structure=stable;w.placements=new Vector4[stable.Length];
        // Project nearby occluders to the floor once. This also feeds light under moving actors.
        const int N=84;
        float[] exposure=new float[N*N];
        for(int y=0;y<N;y++)for(int x=0;x<N;x++){
            var o=new Vector3(x*14f/N-7,.05f,y*26f/N-11);
            float visible=0;
            foreach(var ray in SkyRays){
                var line=new Ray(o,ray);float distance=12;
                for(int j=0;j<casters.Length;j++){
                    if(casters[j].IntersectRay(line,out float d) && d<distance)distance=d;
                }
                visible+=Mathf.Lerp(.12f,1,Mathf.Clamp01(distance*.148f));
            }
            exposure[y*N+x]=visible/8;
        }
        Color Field(Vector3 point,Vector3 normal){
            int x=Mathf.Clamp((int)((point.x+7)*N/14),0,N-1),y=Mathf.Clamp((int)((point.z+11)*N/26),0,N-1);
            float e=Mathf.Lerp(exposure[y*N+x],.94f,Mathf.Clamp01(point.y*.27f));
            var baseColor=warm?new Color(.84f,.71f,.51f):new Color(.37f,.57f,.81f);
            var bounce=warm?new Color(.26f,.17f,.092f):new Color(.11f,.164f,.23f);
            float atRing=(point-new Vector3(0,.35f,-2.29f)).sqrMagnitude;
            float atGate=(point-new Vector3(0,2,7.38f)).sqrMagnitude;
            float local=1/(1+atRing*1.7f);
            var c=bounce*.58f+baseColor*e*(.44f+.26f*normal.y)+new Color(.06f,.56f,.55f)*local;
            c+=(warm?new Color(.12f,.41f,.38f):new Color(.58f,.28f,.09f))*(1/(1+.19f*atGate));
            if(r==3)c+=new Color(.23f,.39f,.43f)/(1+.15f*(point-new Vector3(0,3,5)).sqrMagnitude);
            c.a=1;return c;
        }
        for(int index=0;index<stable.Length;index++){
            int left=index%grid*tile,bottom=index/grid*tile;
            float scale=(tile-4f)/side;
            w.placements[index]=new Vector4(scale,scale,(left+2f)/side,(bottom+2f)/side);
            var t=stable[index].transform;
            Color fill=Field(t.position,Vector3.up);
            for(int y=bottom;y<bottom+tile;y++)for(int x=left;x<left+tile;x++)map[y*side+x]=fill;
            for(int i=0;i<tris.Length;i+=3){
                int ia=tris[i],ib=tris[i+1],ic=tris[i+2];
                Vector2 p=uv[ia]*(tile-4),ab=(uv[ib]-uv[ia])*(tile-4),ac=(uv[ic]-uv[ia])*(tile-4);
                float det=ab.x*ac.y-ab.y*ac.x;if(Mathf.Abs(det)<.00001f)continue;
                Vector2 low=Vector2.Min(Vector2.Min(p,p+ab),p+ac),high=Vector2.Max(Vector2.Max(p,p+ab),p+ac);
                Vector3 nn=t.TransformDirection(ns[ia]);
                for(int y=(int)low.y;y<=high.y;y++)for(int x=(int)low.x;x<=high.x;x++){
                    Vector2 q=new Vector2(x+.5f,y+.5f)-p;
                    float b=(q.x*ac.y-q.y*ac.x)/det,c=(q.y*ab.x-q.x*ab.y)/det;
                    if(b<0||c<0||b+c>1)continue;
                    map[(bottom+y+2)*side+left+x+2]=Field(t.TransformPoint((1-b-c)*v[ia]+b*v[ib]+c*v[ic]),nn);
                }
            }
        }
        string file=key+".asset";
        var tex=AssetDatabase.LoadAssetAtPath<Texture2D>(file);
        if(!tex){tex=new Texture2D(side,side,TextureFormat.RGBAHalf,true,true);AssetDatabase.CreateAsset(tex,file);}
        tex.name=Path.GetFileName(key);tex.wrapMode=TextureWrapMode.Clamp;tex.SetPixels(map);tex.Apply();
        EditorUtility.SetDirty(tex);w.diffuse=tex;
        w.probes=new Color[15];
        for(int z=0;z<5;z++)for(int x=0;x<3;x++)w.probes[z*3+x]=Field(new Vector3(x*4-4,1.2f,z*4-6),Vector3.up);
        // Capture static coast, glazing and structure at the anchor. No actors or transient mechanisms.
        var anchor=Node(w.shell.transform,"Bay reflection",0,2.05f,-2.2f);
        var camera=anchor.gameObject.AddComponent<Camera>();
        camera.enabled=false;camera.nearClipPlane=.15f;camera.farClipPlane=145;camera.allowHDR=true;
        camera.backgroundColor=warm?new Color(.78f,.66f,.46f):new Color(.43f,.61f,.78f);
        camera.clearFlags=CameraClearFlags.SolidColor;
        var sun=room.key.GetComponent<Light>();sun.intensity=warm?2.1f:1.8f;
        sun.color=warm?new Color(1,.8f,.61f):new Color(.72f,.85f,1);
        room.key.rotation=Quaternion.Euler(warm?43:54,warm?128:-130,0);
        RenderSettings.ambientMode=AmbientMode.Flat;
        RenderSettings.ambientLight=warm?new Color(.63f,.54f,.47f):new Color(.37f,.5f,.62f);
        Shader.SetGlobalFloat("_AsterSun",warm?1:0);
        file=key+"Reflection.asset";
        var cube=AssetDatabase.LoadAssetAtPath<Cubemap>(file);
        if(!cube){cube=new Cubemap(64,TextureFormat.RGBA32,true);AssetDatabase.CreateAsset(cube,file);}
        foreach(var item in w.controls)item.focus.gameObject.SetActive(false);
        if(w.roots)w.roots.gameObject.SetActive(false);
        if(w.flow)w.flow.gameObject.SetActive(false);
        w.lightStrip.gameObject.SetActive(false);
        if(!camera.RenderToCubemap(cube))throw new System.Exception("Reflection capture requires graphics");
        var pixels=cube.GetPixels(CubemapFace.PositiveZ);
        float spread=pixels.Max(c=>c.grayscale)-pixels.Min(c=>c.grayscale);
        if(spread<.01f)throw new System.Exception("Empty reflection "+key);
        cube.Apply(true);EditorUtility.SetDirty(cube);
        Object.DestroyImmediate(camera);
        w.reflection=anchor.gameObject.AddComponent<ReflectionProbe>();
        // The custom cube is bound globally for this single-room layout.
        // Exclude the authoring probe from URP's transient local atlas at scene unload.
        w.reflection.enabled=false;
        w.reflection.mode=ReflectionProbeMode.Custom;
        w.reflection.customBakedTexture=cube;w.reflection.boxProjection=true;
        w.reflection.size=new Vector3(14,9,30);w.reflection.center=new Vector3(0,1,4);
        w.reflection.intensity=.64f;
        Debug.Log("TF_LIGHT "+key+" structural charts="+stable.Length+" probes="+w.probes.Length+" atlas="+side+" reflection="+cube.width);
    }
}
