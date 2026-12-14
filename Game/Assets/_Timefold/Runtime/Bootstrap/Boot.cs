using UnityEngine;
using UnityEngine.SceneManagement;
namespace Timefold {
public sealed class Boot:MonoBehaviour {
    void Start(){
        if(!SceneManager.GetSceneByName("Persistent").isLoaded)
            SceneManager.LoadSceneAsync("Persistent");
    }
}
}
