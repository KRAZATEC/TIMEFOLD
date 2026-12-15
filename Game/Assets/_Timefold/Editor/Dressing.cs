using UnityEngine;
using UnityEngine.Rendering;
using Timefold;
using System.Collections.Generic;
public static partial class StationBuilder {
    static void SceneDetail(Transform root,Wing wing,int r,bool early,List<Transform> leaves){
        var trim=early?"Copper":"Rust";
        var steel=early?"Ivory":"Salt";
        var led=early?"Ice":"Sun";
        var accent=new[]{"Clay","Saffron","Reed","Lagoon"}[r];
        var rng=new System.Random(1400+r*23);
        float R(float a,float b)=>a+(float)rng.NextDouble()*(b-a);
        var sky=Part(root,"Lens","Horizon",0,0,0,190,190,190);
        sky.GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.Off;
        var sea=Box(root,"Water",0,-2.9f,9,148,.03f,148);
        sea.GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.Off;
        for(int i=0;i<24;i++){
            float x=R(14,46)*(i%2==0?1:-1);
            Part(root,"Stone",i%3==1?"Mist":"Reef",x,-4,R(20,54),R(6,14),R(4,16),R(6,14));
        }
        var tower=Node(root,"Cape signal",-9,-2.88f,34);
        Part(tower,"Stone","Reef",0,0,0,8,4.8f,8);
        Part(tower,"Hub","Ivory",0,4.3f,0,1.58f,6,1.58f);
        Part(tower,"Hub","Clay",0,5,0,1.62f,1.3f,1.62f);
        Part(tower,"Hub","Ink",0,7.15f,0,2.27f,.32f,2.27f);
        Part(tower,"Hub","Pollen",0,7.84f,0,1.11f,1.1f,1.11f);
        Part(tower,"Cowl","Clay",0,8.42f,0,1.81f,.88f,1.81f);
        for(int i=-1;i<=1;i+=2){
            for(int j=0;j<4;j++){
                float z=1.45f+j*2.05f;
                Box(root,"Paint",i*2.26f,.011f,z,.041f,.022f,.97f).gameObject.SetActive(r!=1 && r!=2);
            }
            // Station wayfinding, pressure frames and landing rails.
            var standard=Node(root,"Station ensign",i*5.59f,3.92f,-.06f);
            Box(standard,accent,0,0,0,1.02f,2.24f,.09f);
            Box(standard,trim,0,1.16f,0,1.16f,.115f,.17f);
            Box(standard,"Paint",0,-.91f,-.053f,1,.052f,.02f);
            Label(standard,"0"+(r+1),0,.34f,-.062f,.47f);
            Label(standard,new[]{"VAULT","DOCK","FLORA","CORE"}[r],0,-.25f,-.061f,.181f);
            for(int z=-9;z<=9;z+=3){
                Box(root,"Rubber",i*6.22f,1.37f,z,.32f,.54f,.71f);
                Box(root,accent,i*6.22f,1.4f,z,.39f,.28f,.75f);
                Box(root,steel,i*6.47f,5.49f,z+1.5f,.39f,1.14f,3.11f);
                Box(root,"Rubber",i*6.46f,4.94f,z+1.5f,.51f,.1f,3.11f);
                Box(root,led,i*6.24f,4.78f,z+1.5f,.08f,.081f,1.44f);
                Box(root,"Ink",i*6.4f,3.04f,z+1.47f,.128f,3.7f,.085f);
                if(early || z%2!=0){
                    var pane=Box(root,"Pane",i*6.43f,3.03f,z+1.5f,.035f,3.73f,2.77f);
                    pane.GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.Off;
                }
                if(!early && z%2==0){
                    var t=Node(root,"Climbing ivy",i*5.8f,5.31f,z+.25f);leaves.Add(t);
                    float length=R(1.21f,2.49f);
                    Box(t,"Moss",0,-length*.5f,0,.035f,length,.035f);
                    for(int j=0;j<12;j++)Part(t,"Leaf",j%3==1?"Sage":"Reed",j%2==0?.082f:-.082f,-length*j/12,0,.24f,.389f,.135f,0,j*31,j%2==0?137:217);
                }
            }
            for(int j=0;j<4;j++){
                float z=9.55f+j*1.6f;
                Box(root,trim,i*5.97f,.5f,z,.11f,1.11f,.11f);
                Box(root,"Ink",i*5.97f,.9f,z,.193f,.17f,1.61f);
                Box(root,led,i*5.97f,1,z,.09f,.03f,1.4f);
            }
            var shaft=Part(root,"Panel","Shaft",i*4.43f,2.63f,1.69f,1.33f,6.25f,.02f,0,0,-i*34);
            shaft.GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.Off;
            if(r==0){
                var desk=Node(root,"Cartographer's workbench",i*4.32f,0,-2.54f);
                Block(desk,0,.48f,0,1.8f,.96f,1.06f);
                Box(desk,"Ink",0,.44f,0,1.59f,.85f,.92f);
                Box(desk,steel,0,.91f,0,1.83f,.137f,1.13f);
                Box(desk,accent,0,.58f,-.465f,1.43f,.22f,.055f);
                for(int j=0;j<6;j++)Part(desk,"Panel",j==5?"Clay":"Paint",.36f,.998f+j*.032f,-.18f,.47f,.03f,.345f,0,R(-17,17));
                Part(desk,"Boot","Ink",-.28f,1.29f,.12f,.858f,.59f,.153f,-11);
                for(int j=0;j<5;j++)Box(desk,j==0?led:"Lagoon",-.3f,1.47f-j*.08f,.014f,R(.31f,.65f),.022f,.022f);
                for(int z=1;z<7;z+=2)for(int j=0;j<6;j++){
                    var t=Node(root,"Reel",i*3.83f,.53f+j*.42f,z);
                    Part(t,"Hub",j%2==0?accent:"Ivory",0,0,0,.31f,.14f,.31f,0,0,90);
                    Part(t,"Hub","Ink",-i*.073f,0,0,.177f,.025f,.177f,0,0,90);
                }
            }
            if(r==1){
                Part(root,"Hub","Ink",i*4.95f,2.88f,3.16f,.34f,6.49f,.34f);
                for(int j=0;j<9;j++)Box(root,accent,i*4.95f,.54f+j*.64f,3.16f,.48f,.19f,.48f);
                if(i==1)Box(root,"Saffron",0,5.61f,3.16f,10.55f,.56f,.48f);
                var motor=Node(root,"Cable hoist",i*4.96f,4.72f,2.88f);
                Part(motor,"Hub","Ink",0,0,0,1.43f,.55f,1.43f,90);
                Loop(motor,"Copper",0,0,-.31f,1.22f);
                Part(motor,"Hub","Saffron",0,0,-.33f,.62f,.16f,.62f,90);
                var cables=Node(motor,"Suspension lines");leaves.Add(cables);
                for(int j=-1;j<=1;j+=2)Box(cables,"Rubber",j*.43f,-2.8f,0,.045f,5.7f,.046f);
                Box(wing.carrier,accent,i*1.59f,-.061f,0,.175f,.17f,5.01f);
                for(int j=0;j<11;j++)Box(wing.carrier,"Hull",i*.92f,.004f,-2.25f+j*.45f,.85f,.019f,.134f,0);
            }
            if(r==2){
                for(int j=0;j<4;j++){
                    var bed=Node(root,"Hydroponic bed",i*4.37f,0,-6+j*3);
                    Box(bed,"Ink",0,.29f,0,1.43f,.61f,2.65f);
                    Box(bed,"Reed",0,.54f,0,1.58f,.27f,2.78f);
                    Box(bed,"Porcelain",0,.704f,0,1.59f,.095f,2.79f);
                    if(j<3)Block(bed,0,.38f,0,1.52f,.77f,2.76f);
                    for(int q=0;q<7;q++){
                        float x=R(-.57f,.57f),z=R(-1.1f,1.1f),h=R(.81f,1.9f);
                        Part(bed,"Panel","Moss",x,h*.5f+.38f,z,.035f,h-.65f,.03f);
                        Part(bed,"Lens",q%2==0?"Clay":"Pollen",x,h,z,.17f,.16f,.17f);
                    }
                }
                for(int j=0;j<4;j++){
                    float z=2.54f+j*1.35f;
                    Box(root,"Copper",i*1.83f,1.47f,z,.081f,3.18f,.126f);
                    Box(root,"Reed",i*1.83f,2.94f,z,.2f,.17f,1.44f);
                    Part(wing.roots,"Hub","Root",i*1.48f,.57f,z,.195f,1.77f,.18f,70+i*8,0,0);
                }
            }
            if(r==3){
                Box(root,"Ink",i*4.41f,2.98f,4.87f,.71f,6.1f,1.12f);
                for(int j=0;j<6;j++){
                    Box(root,accent,i*4.41f,.55f+j*.94f,4.87f,.94f,.65f,1.34f);
                    Box(root,led,i*4.41f,.55f+j*.94f,4.16f,.58f,.064f,.081f);
                    Box(root,"Copper",i*4.41f,.68f+j*.94f,4.16f,.61f,.048f,.081f);
                }
                Block(root,i*4.41f,2.98f,4.87f,.94f,6.06f,1.34f);
                if(i==1)Loop(root,"Copper",0,4.31f,5.68f,6.22f);
                if(i==1)Loop(root,"Ice",0,4.31f,5.64f,6.5f,false,"Wire");
            }
        }
        foreach(var ctrl in wing.controls)Instrument(ctrl,accent,led);
    }
    static void Instrument(Control ctrl,string accent,string signal){
        var t=ctrl.pivot;var h=ctrl.handle;
        for(int i=-1;i<=1;i+=2){
            Box(t,accent,i*.524f,.963f,-.314f,.062f,.643f,.049f);
            Box(t,"Ink",i*.25f,.37f,0,.089f,.5f,.39f);
            Part(t,"Hub","Copper",i*.43f,.69f,-.308f,.055f,.035f,.055f,90);
        }
        if(ctrl.command==Command.Inspect){
            Part(h,"Boot","Ink",0,0,-.16f,.68f,.378f,.052f);
            for(int i=0;i<3;i++)Box(h,"Ice",-.058f,.079f-.079f*i,-.194f,.421f-.071f*i,.023f,.02f);
        }else if(ctrl.command==Command.Lever || ctrl.command==Command.Brake){
            Box(h,"Copper",0,.135f,-.121f,.088f,.37f,.072f);
            Box(h,"Orange",0,.295f,-.185f,.55f,.087f,.12f);
            for(int i=-1;i<=1;i+=2)Box(h,"Ink",i*.249f,.295f,-.185f,.06f,.11f,.13f);
        }else if(ctrl.command==Command.Flow||ctrl.command==Command.Divert){
            Loop(h,"Clay",0,0,-.18f,.49f,false,"Gasket");
            for(int j=0;j<3;j++)Box(h,"Copper",0,0,-.164f,.4f,.038f,.054f,j*60);
        }else{
            for(int j=0;j<12;j++){
                float a=j*Mathf.PI/6;
                Box(t,j%3==0?"Ink":"Copper",.266f*Mathf.Sin(a),.91f+.266f*Mathf.Cos(a),-.332f,.021f,j%3==0?.064f:.025f,.04f,-j*30);
            }
            Part(h,"Hub","Copper",0,0,-.11f,.23f,.13f,.23f,90);
            Box(h,"Sun",0,.071f,-.186f,.033f,.17f,.032f);
        }
    }
}
