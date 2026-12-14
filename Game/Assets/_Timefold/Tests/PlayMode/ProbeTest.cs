using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif
public class ProbeTest {
#if UNITY_EDITOR
    [UnityTest] public IEnumerator SpecimenRuns(){
        yield return EditorSceneManager.LoadSceneAsyncInPlayMode("Assets/_Timefold/Scenes/Development/Probe.unity",new UnityEngine.SceneManagement.LoadSceneParameters(UnityEngine.SceneManagement.LoadSceneMode.Single));
        int f=Time.frameCount;
        yield return null; yield return null;
        Assert.Greater(Time.frameCount,f);
        Assert.IsTrue(GameObject.Find("Audit specimen").GetComponent<Collider>().enabled);
    }
#endif
}
