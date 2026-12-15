using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Timefold;

public static partial class StationBuilder {
    static partial void Populate(int index){
        if(index==0)return;
        if(index==1){
            var run=Node(null,"Station session").gameObject.AddComponent<Session>();
            var cam=Node(null,"Explorer camera").gameObject.AddComponent<Camera>();
            cam.tag="MainCamera";cam.nearClipPlane=.055f;cam.farClipPlane=150;cam.fieldOfView=52;
            cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.43f,.66f,.77f);
            cam.allowHDR=true;cam.GetUniversalAdditionalCameraData().renderPostProcessing=true;
            cam.gameObject.AddComponent<AudioListener>();
            var volume=Node(null,"Optics").gameObject.AddComponent<Volume>();volume.isGlobal=true;
            const string file=Root+"Lighting/Optics.asset";
            var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(file);
            if(!profile){
                profile=ScriptableObject.CreateInstance<VolumeProfile>();AssetDatabase.CreateAsset(profile,file);
                var bloom=profile.Add<Bloom>();bloom.threshold.Override(1.13f);bloom.intensity.Override(.24f);
                AssetDatabase.AddObjectToAsset(bloom,profile);
                var tone=profile.Add<Tonemapping>();tone.mode.Override(TonemappingMode.ACES);AssetDatabase.AddObjectToAsset(tone,profile);
                var v=profile.Add<Vignette>();v.intensity.Override(.235f);AssetDatabase.AddObjectToAsset(v,profile);
                EditorUtility.SetDirty(profile);
            }
            volume.sharedProfile=profile; run.view=cam;
            run.mira=((GameObject)PrefabUtility.InstantiatePrefab(mira)).GetComponent<Explorer>();
            run.ori=((GameObject)PrefabUtility.InstantiatePrefab(ori)).transform;
            return;
        }
        var room=Node(null,"Aster  /  "+Names[index]).gameObject.AddComponent<StationRoom>();
        var sun=Node(room.transform,"Coast light").gameObject.AddComponent<Light>();
        sun.type=LightType.Directional;sun.shadows=LightShadows.Soft;sun.shadowStrength=.79f;
        sun.shadowBias=.025f;sun.shadowNormalBias=.27f;room.key=sun.transform;
        int r=index==2?3:index-3;
        for(int k=0;k<2;k++)room.wings[k]=BuildWing(room.transform,r,k);
        for(int k=0;k<2;k++) BakeLight(room,r,k,Root+"Lighting");
        room.wings[0].shell.SetActive(true);
        room.wings[1].shell.SetActive(false);
        room.wings[1].collision.SetActive(false);
    }
    static Wing BuildWing(Transform parent,int r,int k){
        var w=new Wing(); bool early=k==1;bool gap=r==1||r==2;
        var root=Node(parent,early?"Operating":"Reclaimed");
        var proxy=Node(parent,early?"Early support":"Late support");
        w.shell=root.gameObject;w.collision=proxy.gameObject;
        string wall=early?"Ivory":"Salt",metal=early?"Copper":"Rust",deck=early?"Deck":"Floor",signal=early?"Ice":"Sun";
        var rng=new System.Random(82+r);
        float Rand(float a,float b)=>Mathf.Lerp(a,b,(float)rng.NextDouble());
        int layer=8+k;
        Block(proxy,0,-.23f,-4.5f,13,.46f,13,layer);
        Block(proxy,0,-.23f,11,13,.46f,8,layer);
        if(!gap)Block(proxy,0,-.23f,4.5f,13,.46f,5.02f,layer);
        Block(proxy,0,3,-10.45f,14,6,.8f,layer);
        Block(proxy,0,2,14.9f,14,4,.3f,layer);
        foreach(int s in new[]{-1,1}){
            Block(proxy,s*6.47f,2,1,.64f,5,28,layer);
            Block(proxy,s*4.42f,2,8.6f,4.42f,5,.82f,layer);
        }
        var shutter=Node(root,"Threshold",0,0,8.6f);
        w.door=Node(shutter,"Latching shutter",0,2.16f,0);
        Block(w.door,0,0,0,4.52f,4.34f,.57f);
        Box(w.door,"Black",0,0,0,4.57f,4.34f,.55f);
        for(int i=0;i<9;i++)Box(w.door,wall,0,-1.92f+i*.48f,-.29f,4.38f,.45f,.15f);
        Box(w.door,metal,0,-1.99f,-.36f,4.5f,.22f,.15f);
        Loop(w.door,"Ink",0,0,-.44f,1.69f,false,"Gasket");Loop(w.door,signal,0,0,-.55f,1.39f);
        Part(w.door,"Hub","Ink",0,0,-.44f,1.29f,.2f,1.29f,90);
        Label(w.door,"0"+(r+1),0,0,-.57f,.66f);
        w.weight=Node(shutter,"Balance",0,3.77f);
        for(int s=-1;s<=1;s+=2){
            Box(shutter,wall,s*4.57f,3.3f,0,4.57f,6.6f,.75f);
            Box(shutter,"Ink",s*2.52f,2.35f,-.39f,.67f,5,.7f);
            Box(shutter,metal,s*2.76f,2.35f,-.74f,.1f,4.8f,.16f);
            Box(shutter,"Black",s*3.16f,2.5f,-.52f,.55f,5,.25f);
            Box(w.weight,"Copper",s*3.16f,0,-.73f,.43f,1.2f,.22f);
            Box(shutter,signal,s*2.33f,2.14f,-.77f,.075f,3.8f,.1f);
        }
        Box(shutter,"Ink",0,5.47f,-.14f,7.3f,2.16f,1.43f);
        Label(shutter,new[]{"ARCHIVE","SERVICE","TRELLIS","COAST"}[r],0,5.04f,-.91f,.49f);
        w.lightStrip=Node(shutter,"Clear route").transform;
        for(int i=-1;i<=1;i+=2)Box(w.lightStrip,"Ice",i*.31f,4.38f,-.98f,.76f,.12f,.11f,-i*27);
        for(int z=-10;z<15;z+=2){
            if(gap && z>=2&&z<7)continue;
            float length=gap&&z==8?2.98f:1.98f;
            for(int x=-2;x<=2;x++){
                float p=x*2.6f;
                Box(root,deck,p,-.164f,z+.99f,2.58f,.315f,length);
                if(Mathf.Abs(x)==1){
                    Box(root,"Ink",p,.002f,z+.99f,.28f,.008f,1.99f);
                    Box(root,metal,p,.011f,z+.99f,.105f,.01f,1.95f);
                    Box(root,signal,p,.023f,z+.5f,.08f,.018f,.39f);
                }
            }
        }
        if(gap){
            Box(root,"Ink",0,-.4f,7.47f,13,.78f,.96f);
            Box(root,deck,0,-.06f,7.5f,13,.11f,.99f);
            for(int s=-1;s<=1;s+=2){
                Box(root,metal,s*3.97f,.48f,1.92f,4.5f,.14f,.16f);
                Block(proxy,s*4,.47f,1.92f,4.45f,1,.2f,layer);
                for(int j=0;j<3;j++)Box(root,"Ink",s*(1.84f+j*2),.22f,1.92f,.09f,.74f,.09f);
            }
        }
        Box(root,wall,0,3,-10.7f,14,7,.9f);
        var greenery=new List<Transform>();
        void Plants(float x,float y,float z,float size){
            var bush=Node(root,"Salt fern",x,y,z);greenery.Add(bush);
            for(int j=0;j<8;j++){
                float a=j*Mathf.PI*.25f,l=size*Rand(.55f,1.22f);
                Part(bush,"Leaf",j%3==0?"Fern":"Moss",Mathf.Cos(a)*l*.27f,l*.31f,Mathf.Sin(a)*l*.27f,l*.34f,l,l*.47f,0,-j*45,-Rand(20,64));
            }
        }
        for(int s=-1;s<=1;s+=2){
            Box(root,"Ink",s*6.69f,.46f,0,.63f,1.16f,22);
            Box(root,metal,s*6.39f,1.08f,0,.44f,.13f,22);
            for(int z=-9;z<10;z+=3){
                Box(root,wall,s*6.47f,3.35f,z,.64f,6.92f,.5f);
                Box(root,"Ink",s*6.11f,2.56f,z,.15f,5.4f,.27f);
                Box(root,metal,s*5.47f,5.23f,z,.47f,3.21f,.41f,-s*39);
                Box(root,signal,s*5.38f,5.25f,z-.23f,.071f,2.4f,.058f,-s*39);
                if(s==1)Box(root,wall,0,6.48f,z,13.35f,.44f,.53f);
                if(s==1)Box(root,"Ink",0,6.21f,z,11.5f,.13f,.17f);
                if(!early){
                    Plants(s*5.7f,0,z,Rand(1,2.4f));
                    Part(root,"Stone","Salt",s*5.51f,.09f,z,.94f,.68f,1.3f);
                    for(int j=0;j<3;j++)Part(root,"Leaf","Moss",s*(5.4f+j*.24f),5.68f,z,.34f,Rand(1.1f,3.8f),.41f,0,j*76,176);
                }
                if(r==2)Plants(s*4.35f,.48f,z,early?1.46f:2.74f);
            }
            for(int j=0;j<3;j++)Part(root,"Hub",j==1?metal:"Ink",s*(3.52f+j*.39f),6.04f,0,.29f,20,.29f,90);
            for(int j=0;j<7;j++){
                Part(root,"Stone",j%2==0?"Floor":"Salt",s*Rand(15,30),-3,Rand(-24,23),10,Rand(5,17),9);
                Box(root,wall,s*6.58f,3.4f,-7.6f+j*3,.3f,.13f,3);
            }
        }
        w.fan=Node(root,"Impeller",-4.69f,3.48f,8.04f);
        Part(root,"Hub","Black",-4.69f,3.48f,8.14f,2.67f,.13f,2.67f,90);
        Loop(root,metal,-4.69f,3.48f,7.98f,2.71f);
        for(int i=0;i<4;i++)Box(w.fan,"Hull",0,0,0,2.32f,.14f,.08f,i*45);
        Part(w.fan,"Hub",signal,0,0,-.1f,.35f,.16f,.35f,90);
        for(int j=0;j<(gap?2:1);j++){
            float z=j==0?-2.29f:7.49f;
            float size=j==0?2.65f:1;
            Part(root,"Hub","Ink",0,.006f,z,size,.042f,size);
            Loop(root,"Ice",0,.046f,z,size*.95f,true);
            Loop(root,"Copper",0,.05f,z,size*.75f,true);
            Loop(root,"Ice",0,.056f,z,size*.54f,true,"Wire");
            for(int i=0;i<12;i++){
                float a=i*Mathf.PI/6;
                Part(root,"Panel",i%3==0?"Ice":"Ivory",Mathf.Sin(a)*size*.405f,.062f,z+Mathf.Cos(a)*size*.405f,.039f,.013f,size*.062f,0,30*i);
            }
        }
        w.lamp=Node(root,"Beacon",0,1.96f,-2.32f).gameObject.AddComponent<Light>();
        w.lamp.type=LightType.Point;w.lamp.range=4.8f;w.lamp.intensity=2.35f;w.lamp.color=new Color(.31f,.85f,1);
        if(r==0){
            for(int s=-1;s<=1;s+=2)for(int j=0;j<3;j++){
                float z=1+j*2.3f;
                Box(root,"Ink",s*4.73f,1.54f,z,1.68f,3.1f,1.48f);
                Block(proxy,s*4.73f,1.54f,z,1.75f,3.1f,1.52f,layer);
                for(int a=0;a<7;a++){
                    Box(root,wall,s*4.73f,.28f+a*.42f,z-.72f,1.52f,.37f,.21f);
                    Box(root,metal,s*4.73f,.28f+a*.42f,z-.86f,.49f,.064f,.1f);
                }
            }
        }
        if(r==1){
            w.carrier=Node(root,"Transfer deck",0,0,4.5f);
            Box(w.carrier,metal,0,-.32f,0,3.45f,.61f,5);
            Box(w.carrier,"Ink",0,-.062f,0,3.03f,.123f,5);
            Block(w.carrier,0,-.28f,0,3.44f,.56f,5);
            for(int i=-1;i<=1;i++){
                Box(root,"Ink",i*3.7f,-1.52f,4.5f,.3f,.51f,5);
                Box(root,"Ink",i*3.7f,.36f,6.78f,2.75f,.65f,.16f).gameObject.SetActive(early);
                if(early)Label(root,new[]{"CARGO","SERVICE","INSPECT"}[i+1],i*3.7f,.36f,6.66f,.32f);
            }
            for(int i=-1;i<=1;i+=2)Box(w.carrier,"Sun",i*1.48f,.01f,0,.08f,.037f,5);
        }
        if(r==2){
            w.roots=Node(root,"Twenty years of growth");
            Block(w.roots,0,-.25f,4.5f,3.25f,.5f,5.1f);
            for(int j=-4;j<=4;j++){
                float x=j*.37f;
                Part(w.roots,"Hub",j%2==0?"Moss":"Root",x,-.25f,4.5f,.59f,5.42f,.54f,90,2*j);
                for(int m=0;m<3;m++)Part(w.roots,"Leaf","Fern",x,-.01f,2.6f+m*1.76f,.33f,1.33f,.21f,90,j*7);
            }
            for(int j=0;j<6;j++)Plants(j%2==0?-1.65f:1.65f,-.28f,2.5f+j*.84f,1.28f);
            w.flow=Node(root,"Irrigation");
            Box(root,"Copper",2.78f,.26f,1.1f,3.3f,.27f,.29f);
            Box(w.flow,"Ice",2.78f,.26f,.94f,3.12f,.118f,.07f);
            Plants(3.62f,0,1.48f,1.6f);
        }
        var rings=new List<Transform>();
        if(r==3){
            var core=Node(root,"Chronal bearing",0,4.31f,4.9f);
            Part(core,"Lens","Kernel",0,0,0,1.43f,1.43f,1.43f);
            for(int i=0;i<4;i++){
                var tr=Node(core,"Gimbal "+i);rings.Add(tr);
                Loop(tr,i%2==0?metal:"Ivory",0,0,0,3+i*.63f);
                Loop(tr,i%2==0?"Sun":"Ice",0,0,0,2.64f+i*.63f,false,"Wire");
                for(int j=0;j<8;j++){
                    float a=j*Mathf.PI*.25f,d=1.5f+i*.315f;
                    Box(tr,"Ink",d*Mathf.Cos(a),d*Mathf.Sin(a),0,.29f,.34f,.33f,j*45);
                }
            }
        }
        w.rings=rings.ToArray();w.leaves=greenery.ToArray();
        Command[] cmds=r==3&&!early?new[]{Command.Power,Command.Coolant,Command.Phase,Command.Stabilize}:
            !early || r==3?new[]{Command.Inspect}:r==0?new[]{Command.Lever}:r==1?
            new[]{Command.SelectDock,Command.Brake}:new[]{Command.Divert,Command.Flow};
        w.controls=new Control[cmds.Length];
        for(int i=0;i<cmds.Length;i++){
            float x=cmds.Length==1?-1.47f:cmds.Length==2?i*2.94f-1.47f:(i-1.5f)*2.32f;
            float z=cmds.Length==4?.87f:0;
            var t=Node(root,cmds[i].ToString(),x,0,z);
            Block(t,0,.67f,0,1.05f,1.34f,.58f);
            Box(t,metal,0,.56f,0,.62f,1.1f,.42f);
            Box(t,"Ink",0,.13f,0,1.06f,.23f,.72f);
            Box(t,"Ink",0,1.03f,0,1.16f,.89f,.59f);
            Box(t,wall,0,1,0,1.05f,.81f,.61f);
            Box(t,"Black",0,1.36f,-.32f,1.12f,.28f,.08f);
            var ctrl=w.controls[i]=new Control{pivot=t,command=cmds[i]};
            ctrl.text=Label(t,cmds[i].ToString(),0,1.36f,-.38f,.168f,1.1f);
            ctrl.focus=Loop(t,"Charge",0,.91f,-.35f,.67f,false,"Wire");
            ctrl.handle=Node(t,"Contact",0,.91f,-.41f);
            Loop(ctrl.handle,i%2==0?"Sun":"Ice",0,0,0,.47f,false,"Gasket");
            Box(ctrl.handle,"Ink",0,0,0,.094f,.48f,.12f);
            Box(ctrl.handle,"Orange",0,.158f,-.06f,.23f,.079f,.16f);
        }
        if(r==3 && !early){
            float opening=w.controls[2].pivot.localPosition.x-w.controls[1].pivot.localPosition.x-1.16f;
            if(opening<1.1f)throw new System.Exception("Core aisle below 1.1 m");
            Debug.Log("TF_CORE_CLEARANCE "+opening);
        }
        SceneDetail(root,w,r,early,greenery);
        w.leaves=greenery.ToArray();
        foreach(var fern in w.leaves){
            var blades=fern.GetComponentsInChildren<MeshRenderer>();
            if(blades.Length<4)continue;
            var simple=new List<Renderer>();
            for(int i=0;i<blades.Length;i+=2)simple.Add(blades[i]);
            var levels=fern.gameObject.AddComponent<LODGroup>();
            levels.SetLODs(new[]{new LOD(.2f,blades),new LOD(.023f,simple.ToArray())});
            levels.RecalculateBounds();
        }
        return w;
    }
}
