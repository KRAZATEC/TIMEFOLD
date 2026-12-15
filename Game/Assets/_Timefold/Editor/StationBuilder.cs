using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using System.IO;
using System.Linq;
using Timefold;
public static partial class StationBuilder {
    const string Root="Assets/_Timefold/";
    public static readonly string[] Names={"Boot","Persistent","Frontend","Rooms/R01_ArchiveLobby","Rooms/R02_MaintenanceGallery","Rooms/R03_BotanicalLab","Rooms/R04_ChronalCore"};
    public static void Bake(){
        PlayerSettings.companyName="Aster Works";
        PlayerSettings.productName="TIMEFOLD";
        PlayerSettings.bundleVersion="1.0.0";
        PlayerSettings.defaultInterfaceOrientation=UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortrait=PlayerSettings.allowedAutorotateToPortraitUpsideDown=false;
        PlayerSettings.allowedAutorotateToLandscapeLeft=PlayerSettings.allowedAutorotateToLandscapeRight=true;
        PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.runInBackground=true;
        PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneWindows64,false);
        PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneWindows64,new[]{GraphicsDeviceType.Direct3D11});
        EditorSettings.serializationMode=SerializationMode.ForceText;
        Directory.CreateDirectory(Root+"Scenes/Rooms");
        var graphics=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset")[0]);
        graphics.FindProperty("m_LightmapStripping").intValue=1;
        graphics.FindProperty("m_LightmapKeepPlain").boolValue=true;
        foreach(var mode in new[]{"DirCombined","DynamicPlain","DynamicDirCombined","ShadowMask","Subtractive"})
            graphics.FindProperty("m_LightmapKeep"+mode).boolValue=false;
        graphics.ApplyModifiedPropertiesWithoutUndo();
        Prepare();
        BuildMixer();Badge();
        const string obsolete=Root+"Animations/Resources/Mira.controller";
        if(File.Exists(obsolete))AssetDatabase.MoveAsset(obsolete,Root+"Animations/Mira.controller");
        for(int i=0;i<Names.Length;i++){
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
            if(i==0)new GameObject("Start station",typeof(Boot));
            Populate(i);
            if(!EditorSceneManager.SaveScene(scene,Root+"Scenes/"+Names[i]+".unity")) throw new IOException(Names[i]);
        }
        EditorBuildSettings.scenes=Names.Select(n=>new EditorBuildSettingsScene(Root+"Scenes/"+n+".unity",true)).ToArray();
        EditorSceneManager.OpenScene(EditorBuildSettings.scenes[0].path);
        AssetDatabase.SaveAssets();
        Debug.Log("TF_BAKED "+EditorBuildSettings.scenes.Length);
    }
    static partial void Prepare();
    static partial void Populate(int index);
    public static void Traverse()=>Pack(BuildTarget.StandaloneWindows64,"Traversal/Route.exe");
    public static void Windows()=>Pack(BuildTarget.StandaloneWindows64,"Windows/TIMEFOLD.exe");
    public static void Android(){
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Android,"com.asterworks.timefold");
        PlayerSettings.SetScriptingBackend(UnityEditor.Build.NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.bundleVersionCode=3;
        PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
        Pack(BuildTarget.Android,"Android/TIMEFOLD.apk");
    }
    static void Pack(BuildTarget target,string location) {
        PlayerSettings.bundleVersion="1.0.0";
        var list=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray();
        if(list.Length!=7)throw new System.Exception("Run Bake first");
        string path=Path.GetFullPath("../Builds/1.0.0/"+location);
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions{scenes=list,locationPathName=path,target=target,options=target==BuildTarget.Android?BuildOptions.Development:BuildOptions.None,extraScriptingDefines=location.StartsWith("Traversal")?new[]{"TF_ROUTE"}:new string[0]});
        Debug.Log("TF_BUILD "+report.summary.result+" "+report.summary.totalSize);
        if(report.summary.result!=BuildResult.Succeeded)throw new System.Exception("Build failed");
    }
}
