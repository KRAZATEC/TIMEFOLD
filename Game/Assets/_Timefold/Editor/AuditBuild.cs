using UnityEditor;
using UnityEditor.Build.Reporting;
using System.IO;
public static class AuditBuild {
    public static void Smoke(){
        string dir=Path.GetFullPath("../Builds/Probe");
        Directory.CreateDirectory(dir);
        var r=BuildPipeline.BuildPlayer(new[]{"Assets/_Timefold/Scenes/Development/Probe.unity"},dir+"/Probe.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(r.summary.result!=BuildResult.Succeeded)throw new System.Exception("Probe build failed");
        UnityEngine.Debug.Log("TF_PROBE_BUILD "+r.summary.totalSize);
    }
}
