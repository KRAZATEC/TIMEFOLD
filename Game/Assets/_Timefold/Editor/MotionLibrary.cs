using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using System.IO;
using Timefold;
public static class MotionLibrary {
    const string PathRoot="Assets/_Timefold/Animations/Resources/";
    public static void Create(){
        Directory.CreateDirectory(PathRoot);AssetDatabase.Refresh();
        var path=PathRoot+"FieldSuit.controller";
        if(AssetDatabase.LoadAssetAtPath<AnimatorController>(path))return;
        var ac=AnimatorController.CreateAnimatorControllerAtPath(path);
        ac.AddParameter("Pace",AnimatorControllerParameterType.Float);
        var treeState=ac.CreateBlendTreeInController("Stride",out var tree);
        ac.layers[0].stateMachine.defaultState=treeState;
        tree.blendParameter="Pace";tree.useAutomaticThresholds=false;
        tree.AddChild(Make("Breathing",3.2f,0),0);
        tree.AddChild(Make("Walk",.81f,1),2);
        tree.AddChild(Make("Run",.614f,1.55f),4);
        foreach(var a in new[]{"Inspect","Lever","SelectDock","Brake","Divert","Flow","Power","Coolant","Phase","Stabilize","Fold","Listen","Relief","Launch","BrakeStep","TurnLeft","TurnRight","Discovery","RunStart","RunStop","PivotLeft","PivotRight","OverSill","UpDeck","DownDeck","Observe","Recover","ReadDevice"}){
            var state=ac.layers[0].stateMachine.AddState(a);
            float seconds=a.StartsWith("Run")?.31f:a.StartsWith("Pivot")?.48f:a=="OverSill"||a.EndsWith("Deck")?.42f:a=="Fold"?.95f:a=="Relief"?1.66f:a=="Launch"||a=="BrakeStep"?.25f:a.StartsWith("Turn")?.32f:.88f;
            state.motion=Make(a,seconds,0);
            var back=state.AddTransition(treeState);back.hasExitTime=true;back.exitTime=.86f;back.hasFixedDuration=true;back.duration=.135f;
        }
        AssetDatabase.SaveAssets();
    }
    static AnimationClip Make(string name,float duration,float stride){
        bool idle=name=="Breathing",walk=stride>0,turn=name.StartsWith("Turn")||name.StartsWith("Pivot");
        bool step=name.EndsWith("Deck")||name=="OverSill";
        var clip=AssetDatabase.LoadAssetAtPath<AnimationClip>(PathRoot+name+".anim");
        if(!clip){clip=new AnimationClip{name=name,frameRate=30};AssetDatabase.CreateAsset(clip,PathRoot+name+".anim");}
        clip.ClearCurves();
        void Curve(string path,string prop,System.Func<float,float> value){
            var c=new AnimationCurve();for(int i=0;i<=24;i++)c.AddKey(new Keyframe(duration*i/24,value(i/24f)));
            for(int i=0;i<c.length;i++)c.SmoothTangents(i,0);
            clip.SetCurve(path,typeof(Transform),prop,c);
        }
        float Wave(float t)=>Mathf.Sin(t*Mathf.PI*2);
        float Act(float t)=>Mathf.SmoothStep(0,1,Mathf.Min(t/.43f,(1-t)/.28f));
        float dir=name.EndsWith("Left")?-1:1;
        bool panel=System.Enum.TryParse<Command>(name,out var command);
        float bend=name=="RunStart"?16:name=="RunStop"?-9:name=="UpDeck"?10:name=="DownDeck"?-5:name=="ReadDevice"?7:name=="Lever"?17:name=="Inspect"?9:name=="Fold"?5:name=="BrakeStep"?-4:name=="Launch"?11:panel?13:0;
        Curve("Spine","m_LocalPosition.y",t=>.92f+(idle?.012f*Wave(t):walk?-.036f*Mathf.Abs(Wave(t)):(step?(name=="DownDeck"?-.06f:.062f):panel?-.066f:-.03f)*Act(t)));
        Curve("Spine","localEulerAnglesRaw.x",t=>walk?stride*6:bend*Act(t));
        Curve("Spine","localEulerAnglesRaw.y",t=>walk?Wave(t)*6:turn?dir*(name.StartsWith("Pivot")?32:18)*Act(t):name=="Listen"?-27*Act(t):panel?7*Wave(t):0);
        Curve("Spine/Helmet","localEulerAnglesRaw.x",t=>(name=="Relief"||name=="Discovery"?-26:name=="ReadDevice"?34:name=="Recover"?-12:name=="Observe"?-19:name=="Fold"?30:panel?15:3)*Act(t));
        Curve("Spine/Helmet","localEulerAnglesRaw.y",t=>idle?8*Wave(t):name=="Observe"?29*Wave(t):name=="Listen"?33*Act(t):turn?dir*17*Act(t):0);
        for(int side=-1;side<=1;side+=2){
            int s=side;string hip="Spine/Hip"+s,arm="Spine/Shoulder"+s;
            float Knee(float t)=>step?Mathf.Max(0,Mathf.Sin(t*Mathf.PI*1.55f+(s<0?0:-1.65f)))*(name=="OverSill"?57:39):walk?Mathf.Max(0,s*Mathf.Cos(t*Mathf.PI*2))*stride*38:turn?Mathf.Max(0,s*Wave(t))*25:panel?Act(t)*19:0;
            Curve(hip,"localEulerAnglesRaw.x",t=>(walk?stride*29*Wave(t)*s:turn?dir*s*Wave(t)*18:step?-s*22*Wave(t):name.StartsWith("Run")?s*23*Act(t):0)-Knee(t)*.57f);
            Curve(hip+"/Knee","localEulerAnglesRaw.x",Knee);
            float raised=name switch{"ReadDevice"=>s==1?73:22,"Observe"=>s==1?34:9,"RunStart"=>s==1?58:-33,"RunStop"=>s==1?-25:47,"UpDeck"=>s*24,"DownDeck"=>-s*32,"OverSill"=>s*28,"Recover"=>s==1?41:27,"Fold"=>s==1?65:44,"Relief"=>29,"Discovery"=>s==1?87:14,"Listen"=>s==1?39:10,"Lever"=>92,"Brake"=>77,"Power"=>84,"Coolant"=>81,"Phase"=>78,"Flow"=>86,"Divert"=>74,"Stabilize"=>93,"SelectDock"=>69,"Inspect"=>s==1?65:8,_=>9};
            Curve(arm,"localEulerAnglesRaw.x",t=>walk?-s*stride*26*Wave(t):-raised*Act(t)+(name=="Lever"?20*Wave(t):0));
            Curve(arm,"localEulerAnglesRaw.z",t=>s*(7+(name=="Relief"?29:name=="Stabilize"?18:panel?7:1)*Act(t)));
            Curve(arm+"/Elbow","localEulerAnglesRaw.x",t=>-12-(walk?stride*16:(name=="Fold"||name=="ReadDevice"?84:name=="Listen"?92:34)*Act(t)));
        }

        var settings=AnimationUtility.GetAnimationClipSettings(clip);settings.loopTime=idle||walk;
        AnimationUtility.SetAnimationClipSettings(clip,settings);
        EditorUtility.SetDirty(clip);
        return clip;
    }
}
