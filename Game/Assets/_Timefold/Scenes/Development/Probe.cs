using UnityEngine;
namespace Timefold.Development {
public sealed class Probe : MonoBehaviour {
    void Start(){
        var ok = GetComponent<Collider>() && GetComponent<Renderer>().sharedMaterial && GetComponentInChildren<Light>();
        Debug.Log("TF_PROBE started frame "+Time.frameCount+" components="+ok);
        if(!ok) Debug.LogError("Probe incomplete");
    }
}
}
