using System.Collections;
using UnityEngine.SceneManagement;
namespace Timefold {
public sealed class RoomLoader : IRoomLoader {
    public string Current {get;private set;}
    public IEnumerator Open(string room){
        if(Current!=null){
            SceneManager.SetActiveScene(SceneManager.GetSceneByName("Persistent"));
            yield return SceneManager.UnloadSceneAsync(Current);
            Current=null;
        }
        yield return SceneManager.LoadSceneAsync(room,LoadSceneMode.Additive);
        Current=room;
        SceneManager.SetActiveScene(SceneManager.GetSceneByName(Current));
    }
}
}
