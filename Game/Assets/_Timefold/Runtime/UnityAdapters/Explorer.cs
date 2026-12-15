using UnityEngine;
namespace Timefold {
public sealed class Explorer:MonoBehaviour {
    public Transform body,head;
    public Transform[] arms=new Transform[2],elbows=new Transform[2],thighs=new Transform[2],knees=new Transform[2];
    CharacterController cc;
    Animator rig;
    float actual,cooldown,contactTime,stillTime,peak;
    float nextSill;
    bool sprint;
    const float Gravity=21f, JumpHeight=.83f;
    const float Grace=.075f, Buffer=.1f;
    float grace,queued,landing;
    bool rising;
    public bool Grounded=>cc && cc.isGrounded && !rising;
    public bool Launched{get;private set;}
    public bool Landed{get;private set;}
    public void Crossing(bool approach,bool leaving){
        if(!Grounded || Time.time<nextSill || Speed<.45f)return;
        if(!approach && !leaving)return;
        Act(leaving?"UpDeck":transform.forward.z<0?"DownDeck":"OverSill");
        cooldown=.42f;nextSill=Time.time+.85f;
    }
    Transform contact;
    static readonly int Pace=Animator.StringToHash("Pace");
    void Awake(){
        var controller=Resources.Load<RuntimeAnimatorController>("FieldSuit");
        if(controller){
            rig=gameObject.AddComponent<Animator>();
            rig.runtimeAnimatorController=controller;
            rig.applyRootMotion=false;
        }
    }
    public void Act(string motion,Transform handle=null){
        if(rig)rig.CrossFadeInFixedTime(motion,.085f);
        cooldown=.77f;contact=handle;contactTime=0;
    }
    void LateUpdate(){
        if(!rig || rig.speed==0)return;
        if(rising || landing>0){
            // Blend against the evaluated stride. The capsule owns the full vertical trajectory.
            float tuck=rising?.5f+.5f*(1-Mathf.Clamp01(Mathf.Abs(vertical)/6f)):landing;
            for(int i=0;i<2;i++){
                float spread=i==0?-1:1;
                float knee=rising?68+spread*14:39;
                thighs[i].localRotation=Quaternion.Slerp(thighs[i].localRotation,Quaternion.Euler(-knee*.72f,0,6*spread),tuck);
                knees[i].localRotation=Quaternion.Slerp(knees[i].localRotation,Quaternion.Euler(knee,0,0),tuck);
                arms[i].localRotation=Quaternion.Slerp(arms[i].localRotation,Quaternion.Euler(spread*37-8,0,27*spread),tuck);
                elbows[i].localRotation=Quaternion.Slerp(elbows[i].localRotation,Quaternion.Euler(-38,0,0),tuck);
            }
            if(rising)return;
        }
        for(int i=0;i<2;i++){
            var hip=thighs[i];
            if(Physics.Raycast(hip.position+Vector3.up*.1f,Vector3.down,out var hit,1.22f,StationRoom.Solid,QueryTriggerInteraction.Ignore)){
                float bend=Mathf.Clamp(hit.point.y-transform.position.y,0,.14f)*170;
                hip.localRotation*=Quaternion.Euler(-bend*.5f,0,0);
                knees[i].localRotation*=Quaternion.Euler(bend,0,0);
            }
        }
        if(contact && contactTime<.78f){
            contactTime+=Time.deltaTime;
            float w=Mathf.SmoothStep(0,1,Mathf.Clamp01(Mathf.Min((contactTime-.1f)/.26f,(.74f-contactTime)/.2f)));
            for(int i=0;i<2;i++){
                Transform arm=arms[i],elbow=elbows[i];
                bool lever=contact.parent.name=="Lever"||contact.parent.name=="Brake";
                Vector3 target=contact.TransformPoint(new Vector3((i*2-1)*(lever?.191f:.151f),lever?.295f:.05f,lever?-.19f:-.145f));
                Vector3 v=target-arm.position;
                if(v.sqrMagnitude<.0001f)continue;
                float d=Mathf.Clamp(v.magnitude,.09f,.567f);
                float along=(.27f*.27f-.30f*.30f+d*d)/(2*d);
                var bend=Vector3.ProjectOnPlane(-transform.up+transform.right*(i*2-1)*.45f,v).normalized;
                var joint=arm.position+v.normalized*along+bend*Mathf.Sqrt(Mathf.Max(0,.27f*.27f-along*along));
                arm.rotation=Quaternion.Slerp(arm.rotation,Quaternion.FromToRotation(-arm.up,joint-arm.position)*arm.rotation,w);
                elbow.rotation=Quaternion.Slerp(elbow.rotation,Quaternion.FromToRotation(-elbow.up,target-elbow.position)*elbow.rotation,w);
            }
        }
    }
    public void Freeze(bool paused){if(rig)rig.speed=paused?0:1;}

    Vector3 velocity;
    public float yaw,pitch=16;
    float phase,vertical,reach,pace;
    public float Speed=>velocity.magnitude;
    public bool Footstep {get;private set;}
    public void Place(Vector3 position){
        if(!cc)cc=GetComponent<CharacterController>();
        cc.enabled=false;transform.position=position;transform.rotation=Quaternion.identity;cc.enabled=true;
        velocity=Vector3.zero;vertical=yaw=0;pitch=16;
        grace=queued=landing=0;Launched=Landed=rising=Footstep=false;
        boom=4.15f; contact=null;actual=cooldown=stillTime=peak=0;
        if(rig)rig.Play("Stride",0,0);
    }
    public void Aim(Transform t,float dt){
        Vector3 delta=t.position-transform.position;delta.y=0;
        if(delta.sqrMagnitude>.001f)transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(delta),dt*690);
        float approach=Mathf.Min(.08f,Mathf.Max(0,delta.magnitude-1.015f));
        cc.Move(delta.normalized*Mathf.Min(approach,dt*1.45f));
        velocity=Vector3.zero;queued=0;
    }
    public void Move(Vector2 input,bool run,float dt,bool jump=false){
        Launched=Landed=false;
        if(dt<=0)return;
        landing=Mathf.Max(0,landing-dt*6.5f);
        bool floor=cc.isGrounded && !rising;
        grace=floor?Grace:Mathf.Max(0,grace-dt);
        queued=jump?Buffer:Mathf.Max(0,queued-dt);
        if(queued>0 && grace>0 && !rising){
            vertical=Mathf.Sqrt(2*Gravity*JumpHeight);
            Launched=rising=true;grace=queued=landing=0;
            contact=null;cooldown=.22f;
        }
        sprint=run;
        Vector3 goal=Quaternion.Euler(0,yaw,0)*new Vector3(input.x,0,input.y)*(run?4:2);
        if(floor && !rising && rig && cooldown<=0 && velocity.magnitude<.1f && goal.sqrMagnitude>.15f){
            float turn=Vector3.SignedAngle(transform.forward,goal,Vector3.up);
            if(Mathf.Abs(turn)>65){Act((Mathf.Abs(turn)>128?"Pivot":"Turn")+(turn>0?"Right":"Left"));cooldown=.33f;}
        }
        velocity=Vector3.MoveTowards(velocity,goal,dt*(floor?(goal.sqrMagnitude>0?10:14):6));
        if(floor && !rising)vertical=-1.2f;
        float next=Mathf.Max(-14,vertical-Gravity*dt);
        float average=(vertical+next)*.5f;
        vertical=next;
        if(velocity.sqrMagnitude>.015f)transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(velocity),dt*590);
        var hit=cc.Move((velocity+Vector3.up*average)*dt);
        if((hit & CollisionFlags.Above)!=0 && vertical>0)vertical=0;
        if((hit & CollisionFlags.Below)!=0 && vertical<=0){
            Landed=rising || vertical<-4;
            if(Landed){landing=1;cooldown=.17f;}
            rising=false;vertical=-1.2f;
        }
    }
    public void Pose(float dt,bool use,bool shift,bool finished){
        float speed=Vector3.ProjectOnPlane(cc.velocity,Vector3.up).magnitude;
        pace=Mathf.MoveTowards(pace,Mathf.Clamp01(speed*.54f),dt*7);
        float old=phase;phase+=dt*Mathf.Lerp(8,11,Mathf.InverseLerp(2,4,speed))*pace;
        Footstep=Grounded && !Landed && pace>.4f && Mathf.FloorToInt(old/Mathf.PI)!=Mathf.FloorToInt(phase/Mathf.PI);
        if(rig){
            cooldown-=dt;
            rig.SetFloat(Pace,speed,.08f,dt);
            peak=Mathf.Max(speed,peak);
            stillTime=use||shift||speed>.09f?0:stillTime+dt;
            if(Grounded && !use && !shift && cooldown<=0){
                if(stillTime>6){Act(((int)Time.time/6)%2==0?"ReadDevice":"Observe");stillTime=0;}
                if(actual<.09f && speed>.09f){Act(sprint?"RunStart":"Launch");cooldown=.24f;}
                else if(actual>.09f && speed<.09f){Act(peak>2.6f?"RunStop":"BrakeStep");peak=0;cooldown=.23f;}
            }
            actual=speed;
            return;
        }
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
    float boom=4.15f;
    public void CameraStep(Camera cam,Vector2 look,float dt,bool recenter){
        yaw=Mathf.Repeat(yaw+look.x,360f);
        pitch=Mathf.Clamp(pitch-look.y,-14,65);
        if(recenter){
            float k=1-Mathf.Exp(-dt*8);
            yaw=Mathf.LerpAngle(yaw,0,k);pitch=Mathf.Lerp(pitch,16,k);
        }
        var q=Quaternion.Euler(pitch,yaw,0);
        var pivot=transform.position+Vector3.up*1.32f;
        var back=q*Vector3.back;
        float distance=4.15f;
        if(Physics.SphereCast(pivot,.19f,back,out var hit,distance,StationRoom.Solid,QueryTriggerInteraction.Ignore))distance=Mathf.Max(.24f,hit.distance-.08f);
        // Retract immediately. Ease out after obstructions so the camera cannot jump past Mira.
        boom=distance<=boom || dt<=0?distance:Mathf.Lerp(boom,distance,1-Mathf.Exp(-dt*8));
        cam.transform.SetPositionAndRotation(pivot+back*boom,q);
    }
}
}
