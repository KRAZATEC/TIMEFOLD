using UnityEngine;
namespace Timefold {
public sealed class Explorer:MonoBehaviour {
    public Transform body,head;
    public Transform[] arms=new Transform[2],elbows=new Transform[2],thighs=new Transform[2],knees=new Transform[2];
    CharacterController cc;
    Vector3 velocity;
    public float yaw,pitch=16;
    float phase,vertical,reach,pace;
    public float Speed=>velocity.magnitude;
    public bool Footstep {get;private set;}
    public void Place(Vector3 position){
        if(!cc)cc=GetComponent<CharacterController>();
        cc.enabled=false;transform.position=position;transform.rotation=Quaternion.identity;cc.enabled=true;
        velocity=Vector3.zero;vertical=yaw=0;pitch=16;
    }
    public void Aim(Transform t,float dt){
        Vector3 delta=t.position-transform.position;delta.y=0;
        if(delta.sqrMagnitude>.001f)transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(delta),dt*690);
        velocity=Vector3.zero;
    }
    public void Move(Vector2 input,bool run,float dt){
        Vector3 goal=Quaternion.Euler(0,yaw,0)*new Vector3(input.x,0,input.y)*(run?4:2);
        velocity=Vector3.MoveTowards(velocity,goal,dt*(goal.sqrMagnitude>0?10:14));
        vertical=cc.isGrounded?-1.2f:Mathf.Max(-14,vertical-21*dt);
        if(velocity.sqrMagnitude>.015f)transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(velocity),dt*590);
        cc.Move((velocity+Vector3.up*vertical)*dt);
    }
    public void Pose(float dt,bool use,bool shift,bool finished){
        float speed=Vector3.ProjectOnPlane(cc.velocity,Vector3.up).magnitude;
        pace=Mathf.MoveTowards(pace,Mathf.Clamp01(speed*.54f),dt*7);
        float old=phase;phase+=dt*Mathf.Lerp(8,11,Mathf.InverseLerp(2,4,speed))*pace;
        Footstep=pace>.4f && Mathf.FloorToInt(old/Mathf.PI)!=Mathf.FloorToInt(phase/Mathf.PI);
        reach=Mathf.MoveTowards(reach,use||shift?1:0,dt*4.5f);
        body.localPosition=new Vector3(.024f*pace*Mathf.Sin(phase),.92f+.009f*Mathf.Sin(Time.time*2)-.049f*pace*Mathf.Pow(Mathf.Sin(phase),2)-.08f*reach,0);
        body.localRotation=Quaternion.Euler(5*pace+12*reach,6*pace*Mathf.Sin(phase),-3*pace*Mathf.Sin(phase));
        head.localRotation=Quaternion.Euler(shift?24:finished?-18:reach*9,Mathf.Sin(Time.time*1.6f)*4,0);
        for(int i=0;i<2;i++){
            int s=2*i-1;float wave=s*Mathf.Sin(phase)*pace;
            float swing=wave*Mathf.Lerp(29,49,Mathf.InverseLerp(2,4,speed));
            float bend=Mathf.Max(0,s*Mathf.Cos(phase))*pace*(speed>2.6f?61:37);
            var hip=thighs[i];
            hip.localRotation=Quaternion.Euler(swing-bend*.5f-5*reach,0,s*3);
            float ground=0;
            if(Physics.Raycast(hip.position+Vector3.up*.1f,Vector3.down,out var hit,1.17f,StationRoom.Solid,QueryTriggerInteraction.Ignore))
                ground=Mathf.Clamp(hit.point.y-transform.position.y,0,.13f)*175;
            knees[i].localRotation=Quaternion.Euler(bend+ground+reach*17,0,0);
            arms[i].localRotation=Quaternion.Euler(Mathf.Lerp(-wave*32,-95,reach),s*-9,s*(7+reach*4));
            elbows[i].localRotation=Quaternion.Euler(-14-pace*17-(shift?61:6)*reach,0,0);
        }
    }
    public void CameraStep(Camera cam,Vector2 look,float dt,bool recenter){
        yaw+=look.x; pitch=Mathf.Clamp(pitch-look.y,4,43);
        if(recenter)yaw=Mathf.LerpAngle(yaw,0,1-Mathf.Exp(-dt*7));
        var q=Quaternion.Euler(pitch,yaw,0);
        var pivot=transform.position+Vector3.up*1.32f;
        var back=q*Vector3.back;
        float distance=4.15f;
        if(Physics.SphereCast(pivot,.19f,back,out var hit,distance,StationRoom.Solid,QueryTriggerInteraction.Ignore))distance=Mathf.Max(.24f,hit.distance-.08f);
        cam.transform.SetPositionAndRotation(pivot+back*distance,q);
    }
}
}
