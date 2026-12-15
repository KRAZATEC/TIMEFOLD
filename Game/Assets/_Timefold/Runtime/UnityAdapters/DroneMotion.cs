using UnityEngine;
namespace Timefold {
public sealed class DroneMotion:MonoBehaviour {
    public Transform eye;
    public Transform[] rotors=new Transform[2];
    float tick;
    public void Advance(float dt,bool still,float response,bool observing){
        if(still)return;
        tick+=dt;
        float spin=dt*(observing?128:380)*(1+response);
        rotors[0].Rotate(spin,0,0);rotors[1].Rotate(-spin,0,0);
        var e=eye.localScale;e.y=.065f*Mathf.Clamp01(12*Mathf.Abs(tick%4.55f-2.2f)+.095f);
        eye.localScale=e;eye.localPosition=new Vector3(observing?.025f*Mathf.Sin(tick*4):0,.01f+.024f*response,.28f);
    }
}
}
