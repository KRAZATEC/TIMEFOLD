using System.Collections;
using UnityEngine.SceneManagement;
namespace Timefold {
public sealed class RoomLoader : IRoomLoader {
    public string Current {get;private set;}
    public IEnumerator Open(string room){
        if(Current!=null){
            SceneManager.SetActiveScene(SceneManager.GetSceneByName("Persistent"));
            // StationBatching embeds meshes in the build's scene. Normal unload only releases GameObjects.
            yield return SceneManager.UnloadSceneAsync(Current,UnloadSceneOptions.UnloadAllEmbeddedSceneObjects);
            yield return UnityEngine.Resources.UnloadUnusedAssets();
            Current=null;
        }
        yield return SceneManager.LoadSceneAsync(room,LoadSceneMode.Additive);
        Current=room;
        SceneManager.SetActiveScene(SceneManager.GetSceneByName(Current));
    }
}
}
