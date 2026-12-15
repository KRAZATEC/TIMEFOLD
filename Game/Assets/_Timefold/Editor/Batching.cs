using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using System.Collections.Generic;
using System.Linq;
using Timefold;

// Operate only on Unity's build copy. Preserve the authored scene, all gameplay transforms,
// independent moving parents, TMP labels, collision proxies and LOD groups.
public sealed class StationBatching:IProcessSceneWithReport {
    public int callbackOrder=>1;
    public void OnProcessScene(Scene scene,BuildReport report){
        if(report==null)return;
        foreach(var root in scene.GetRootGameObjects()){
            if(!root.TryGetComponent<StationRoom>(out var room))continue;
            foreach(var wing in room.wings)Batch(wing,scene.name);
        }
    }
    static void Batch(Wing w,string scene){
        var transforms=new HashSet<Transform>(w.controls.Select(c=>c.focus));
        var uv=new Dictionary<MeshRenderer,Vector4>();
        for(int i=0;i<w.structure.Length;i++)uv.Add(w.structure[i],w.placements[i]);
        var original=w.shell.GetComponentsInChildren<MeshRenderer>(true);
        var candidates=original.Where(m=>m.gameObject.activeSelf && !transforms.Contains(m.transform) &&
            m.transform.childCount==0 && m.sharedMaterial && m.GetComponent<MeshFilter>() &&
            m.name==m.GetComponent<MeshFilter>().sharedMesh?.name+" "+m.sharedMaterial.name &&
            !m.GetComponentInParent<LODGroup>(true));
        var clusters=candidates.GroupBy(m=>new{parent=m.transform.parent,material=m.sharedMaterial,
            baked=uv.ContainsKey(m),cast=m.shadowCastingMode,zone=m.transform.localPosition.z>6?1:0}).ToArray();
        foreach(var group in clusters){
            if(group.Count()<2)continue;
            var g=group.Key;
            var instances=group.Select(m=>new CombineInstance{
                mesh=m.GetComponent<MeshFilter>().sharedMesh,transform=g.parent.worldToLocalMatrix*m.transform.localToWorldMatrix,
                lightmapScaleOffset=g.baked?uv[m]:new Vector4(1,1,0,0)
            }).ToArray();
            var mesh=new Mesh{name=g.material.name+" sections"};
            if(instances.Sum(p=>p.mesh.vertexCount)>65530)mesh.indexFormat=IndexFormat.UInt32;
            mesh.CombineMeshes(instances,true,true,g.baked);
            var piece=new GameObject(mesh.name);
            piece.transform.SetParent(g.parent,false);
            piece.AddComponent<MeshFilter>().sharedMesh=mesh;
            var mr=piece.AddComponent<MeshRenderer>();
            mr.sharedMaterial=g.material;mr.shadowCastingMode=g.cast;
            if(g.baked)uv.Add(mr,new Vector4(1,1,0,0));
            foreach(var src in group){
                uv.Remove(src);
                Object.DestroyImmediate(src.gameObject);
            }
        }
        w.structure=uv.Keys.ToArray();
        w.placements=w.structure.Select(m=>uv[m]).ToArray();
        int after=w.shell.GetComponentsInChildren<MeshRenderer>(true).Length;
        Debug.Log("TF_BATCH "+scene+" "+w.shell.name+" renderers="+original.Length+" -> "+after+" baked="+w.structure.Length);
    }
}
