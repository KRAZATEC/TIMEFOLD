using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Timefold.Development;

public static class Audit {
    public static void Inspect() {
        Debug.Log("TF_READ "+Application.unityVersion+" "+GraphicsSettings.currentRenderPipeline+" "+string.Join(",",QualitySettings.names));
        var scene=EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects);
        var go=GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name="Audit specimen";
        var mat=new Material(Shader.Find("Universal Render Pipeline/Lit")) { color=Color.cyan };
        string path="Assets/_Timefold/Scenes/Development/";
        AssetDatabase.CreateAsset(mat,path+"Specimen.mat");
        go.GetComponent<Renderer>().sharedMaterial=mat;
        go.AddComponent<Probe>();
        new GameObject("Test lamp",typeof(Light)).transform.SetParent(go.transform);
        EditorSceneManager.SaveScene(scene,path+"Probe.unity");
        AssetDatabase.ImportPackage("Packages/com.unity.ugui/Package Resources/TMP Essential Resources.unitypackage",false);
        AssetDatabase.SaveAssets();
    }
}
