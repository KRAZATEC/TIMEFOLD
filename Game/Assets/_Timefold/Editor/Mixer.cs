using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;
using System.Linq;
using System.Reflection;
using System.IO;

public static partial class StationBuilder {
    // Editor-only adapter for Unity 6000.2's mixer asset authoring API.
    static void BuildMixer(){
        const string path=Root+"Audio/Resources/Aster.mixer";
        Directory.CreateDirectory(Root+"Audio/Resources");AssetDatabase.Refresh();
        var t=System.AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("UnityEditor.Audio.AudioMixerController")).First(x=>x!=null);
        const BindingFlags flags=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
        var mix=AssetDatabase.LoadAssetAtPath<AudioMixer>(path);
        if(!mix)mix=(AudioMixer)t.GetMethod("CreateMixerControllerAtPath",flags).Invoke(null,new object[]{path});
        var master=t.GetProperty("masterGroup",flags).GetValue(mix);
        var add=t.GetMethod("AddChildToParent",flags);
        bool first=add.GetParameters()[0].Name.ToLowerInvariant().Contains("parent");
        foreach(var name in new[]{"Music","Ambience","Effects","Dialogue","UI"}){
            if(mix.FindMatchingGroups(name).Length!=0)continue;
            var child=t.GetMethod("CreateNewGroup",flags).Invoke(mix,new object[]{name,true});
            add.Invoke(mix,first?new[]{master,child}:new[]{child,master});
            EditorUtility.SetDirty((Object)child);
        }
        EditorUtility.SetDirty((Object)master);EditorUtility.SetDirty(mix);
        AssetDatabase.SaveAssets();
        Debug.Log("TF_AUDIO "+string.Join("/",mix.FindMatchingGroups("").Select(g=>g.name)));
    }
}
