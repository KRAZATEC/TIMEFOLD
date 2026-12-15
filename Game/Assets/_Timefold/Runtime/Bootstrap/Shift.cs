using UnityEngine;
using System.Collections;
namespace Timefold {
public sealed partial class Session {
    bool Supported(Vector3 at,Era era){
        int mask=StationRoom.Mask(era);
        Vector3 bottom=at+Vector3.up*.36f,top=at+Vector3.up*1.52f;
        if(Physics.CheckCapsule(bottom,top,.3f,mask,QueryTriggerInteraction.Ignore))return false;
        if(Physics.CheckCapsule(bottom,top,.31f,1<<10,QueryTriggerInteraction.Collide))return false;
        if(Physics.CapsuleCast(bottom+Vector3.up*.11f,top+Vector3.up*.11f,.3f,Vector3.down,.11f,mask,QueryTriggerInteraction.Ignore))return false;
        if(!Physics.Raycast(at+Vector3.up*.18f,Vector3.down,out var hit,.44f,mask,QueryTriggerInteraction.Ignore))return false;
        return Vector3.Angle(Vector3.up,hit.normal)<45;
    }
    IEnumerator Shift(){
        Step=Stage.Preparing;
        var source=S;var target=source;target.era=S.era==Era.Earlier?Era.Later:Era.Earlier;
        var pos=mira.transform.position;var rotation=mira.transform.rotation;
        target.anchor=near==0?AnchorId.Entry:AnchorId.Landing;
        var candidate=Room.wings[(int)target.era];
        candidate.collision.SetActive(true);Physics.SyncTransforms();
        interrupted=false;
        Step=Stage.Preflight;
        bool good=Supported(pos,target.era);
        if(good){
            Step=Stage.Transitioning;mira.Act("Fold");sound.Cue(3);
            yield return Fade(true);
            Step=Stage.ApplyCandidate;
            if(!interrupted){
                Room.Apply(target,true);
                Step=Stage.Verify;
                yield return null;
            }
            good=!interrupted && S.revision==source.revision && target.Valid && Room.LightingReady && Supported(pos,target.era);
        }
        if(good){
            Step=Stage.Finalize;
            good=store.FinalizeShift(source.revision,target.anchor);
        }
        if(!good){
            Step=Stage.Rollback;Room.Apply(source,true);mira.transform.SetPositionAndRotation(pos,rotation);
            Physics.SyncTransforms();ui.Say("Arrival blocked. The original era is intact.");sound.Cue(7);
        }
        Focus=null;Step=Stage.Resume;
        yield return Fade(false);
        Step=Stage.Available;ui.Mask(0);Search();Refresh();if(good)Save();
        if(interrupted)Pause();
    }
    IEnumerator Fade(bool cover){
        float duration=options.reduced?.19f:.44f;
        for(float t=0;t<duration;t+=Time.unscaledDeltaTime){
            float u=Mathf.SmoothStep(0,1,t/duration);ui.Mask(cover?u:1-u,!options.reduced);yield return null;
        }
        ui.Mask(cover?1:0,!options.reduced);
    }
    void OnShift(Snapshot state){
        mira.Act("Recover");air.Burst(mira.transform.position+Vector3.up*.08f,false);beat=1;
        if(!options.mutedSpeech)ui.Say(state.Complete?"The path held. Let's go.":state.era==Era.Earlier?"We're twenty years back. Everything still works.":"We're back in the ruins.");
    }
}
}
