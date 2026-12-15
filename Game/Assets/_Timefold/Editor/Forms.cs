using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using TMPro;
using Timefold;

public static partial class StationBuilder {
    [Serializable] class Kit {public Form[] forms=null;}
    [Serializable] class Form { public string name=null;public float[] vertices=null,normals=null,uv=null;}
    static readonly Dictionary<string,Mesh> meshes=new Dictionary<string,Mesh>();
    static readonly Dictionary<string,Material> finishes=new Dictionary<string,Material>();
    static Material Make(string name,string hex,float metal=.1f,float shine=.4f,float emission=0){
        string path=Root+"Art/Materials/"+name+".mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!mat){mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));AssetDatabase.CreateAsset(mat,path);}
        ColorUtility.TryParseHtmlString("#"+hex,out Color c);
        mat.shader=Shader.Find("Universal Render Pipeline/Lit");
        mat.color=c; mat.enableInstancing=true;
        mat.SetFloat("_Smoothness",shine); mat.SetFloat("_Metallic",metal);
        if(emission>0){mat.EnableKeyword("_EMISSION");mat.SetColor("_EmissionColor",c.linear*emission);}
        EditorUtility.SetDirty(mat);
        finishes[name]=mat;return mat;
    }
    static GameObject mira,ori;
    static partial void Prepare(){
        foreach(var d in new[]{"Prefabs","Art/Materials","Art/Forms","Lighting","Animations"}) Directory.CreateDirectory(Root+d);
        AssetDatabase.Refresh();
        var kit=JsonUtility.FromJson<Kit>(File.ReadAllText("../SourceAssets/Environment/Kit.json"));
        foreach(var f in kit.forms){
            string path=Root+"Art/Forms/"+f.name+".asset";
            var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(path);
            if(!mesh){mesh=new Mesh();AssetDatabase.CreateAsset(mesh,path);}
            mesh.Clear();mesh.name=f.name;
            var v=new Vector3[f.vertices.Length/3];var n=new Vector3[v.Length];var uv=new Vector2[v.Length];
            for(int i=0;i<v.Length;i++){
                v[i]=new Vector3(f.vertices[i*3],f.vertices[i*3+1],f.vertices[i*3+2]);
                n[i]=new Vector3(f.normals[i*3],f.normals[i*3+1],f.normals[i*3+2]);
                uv[i]=new Vector2(f.uv[2*i],f.uv[2*i+1]);
            }
            mesh.vertices=v;mesh.normals=n;mesh.uv=uv;mesh.triangles=Enumerable.Range(0,v.Length).ToArray();
            mesh.RecalculateTangents();
            if(f.name=="Panel")Unwrapping.GenerateSecondaryUVSet(mesh);mesh.RecalculateBounds();EditorUtility.SetDirty(mesh);meshes[f.name]=mesh;
        }
        Make("Ink","162636",.45f);Make("Black","0D1520",.1f,.22f);
        Make("Ivory","F0E4CB");Make("Hull","809CAB",.4f);Make("Floor","486377",.3f);
        Make("Salt","506876",.16f,.22f);Make("Deck","9E9B89",.24f);
        Make("Copper","C47C48",.65f);Make("Rust","8B5539",.38f);
        Make("Orange","F45A24",.1f,.34f);Make("Visor","103449",.68f,.92f);
        Make("Moss","48704D",0,.16f);Make("Fern","88AC53",0,.22f);
        Make("Ice","15E6D4",.1f,.43f,2.7f);Make("Sun","FF931C",.1f,.45f,2.5f);
        Make("Snow","D3FCFF",0,.5f,2);Make("Sea","398998",.32f,.88f);
        Make("Root","785034",.03f,.16f);Make("Sky","A5E1E4",0,.25f,.55f);
        Surfaces();
        MotionLibrary.Create();
        MakeActors();
    }
    static Transform Node(Transform p,string name,float x=0,float y=0,float z=0){
        var t=new GameObject(name).transform;t.SetParent(p,false);t.localPosition=new Vector3(x,y,z);return t;
    }
    static Transform Part(Transform p,string mesh,string mat,float x,float y,float z,float w,float h,float d,float a=0,float b=0,float c=0){
        var t=Node(p,mesh+" "+mat,x,y,z);
        t.localRotation=Quaternion.Euler(a,b,c);t.localScale=new Vector3(w,h,d);
        t.gameObject.AddComponent<MeshFilter>().sharedMesh=meshes[mesh];
        var mr=t.gameObject.AddComponent<MeshRenderer>();mr.sharedMaterial=finishes[mat];
        if(mat=="Sun"||mat=="Ice"||mat=="Snow")mr.shadowCastingMode=ShadowCastingMode.Off;
        return t;
    }
    static Transform Box(Transform p,string m,float x,float y,float z,float w,float h,float d,float roll=0)=>Part(p,"Panel",m,x,y,z,w,h,d,0,0,roll);
    static Transform Loop(Transform p,string mat,float x,float y,float z,float size,bool flat=false,string mesh="Band")=>Part(p,mesh,mat,x,y,z,size,size,size,flat?0:90);
    static BoxCollider Block(Transform p,float x,float y,float z,float w,float h,float d,int layer=0){
        var t=Node(p,"Structure",x,y,z);t.gameObject.layer=layer;
        var box=t.gameObject.AddComponent<BoxCollider>();box.size=new Vector3(w,h,d);return box;
    }
    static TMP_Text Label(Transform p,string text,float x,float y,float z,float height,float width=5){
        var t=Node(p,"Marking",x,y,z);
        var tx=t.gameObject.AddComponent<TextMeshPro>(); tx.font=TMP_Settings.defaultFontAsset;
        tx.rectTransform.sizeDelta=new Vector2(width,height*2.7f);
        tx.fontSize=height*10;tx.alignment=TextAlignmentOptions.Center;
        tx.fontStyle=FontStyles.Bold;tx.characterSpacing=6;tx.textWrappingMode=TextWrappingModes.NoWrap;
        tx.color=new Color(.86f,1,.96f);tx.text=text;return tx;
    }
    static void MakeActors(){
        var root=Node(null,"Mira Sen");var actor=root.gameObject.AddComponent<Explorer>();
        var body=actor.body=Node(root,"Spine",0,.92f,0);
        Part(body,"Suit","Orange",0,.25f,0,.47f,.57f,.32f);
        Part(body,"Suit","Ink",0,.024f,0,.45f,.21f,.345f);
        Part(body,"Suit","Ivory",0,.42f,.006f,.5f,.16f,.34f);
        Part(body,"Hub","Black",0,.544f,0,.34f,.12f,.33f);
        var head=actor.head=Node(body,"Helmet",0,.56f,0);
        Part(head,"Cowl","Ivory",0,.15f,0,.41f,.43f,.42f);
        Part(head,"Suit","Visor",0,.155f,.085f,.41f,.24f,.34f);
        Part(head,"Suit","Orange",0,.19f,-.18f,.092f,.17f,.06f);
        Part(body,"Boot","Black",0,.27f,-.228f,.39f,.5f,.211f);
        Part(body,"Boot","Ivory",0,.27f,-.271f,.36f,.46f,.19f);
        Loop(body,"Ink",0,.295f,-.373f,.298f,false,"Gasket");
        Loop(body,"Charge",0,.295f,-.389f,.213f);
        Box(body,"Ice",0,.295f,-.392f,.028f,.108f,.02f,28);
        for(int i=0;i<2;i++){
            int s=i*2-1;
            Part(head,"Hub","Copper",s*.2f,.135f,0,.155f,.054f,.155f,0,0,90);
            var arm=actor.arms[i]=Node(body,"Shoulder"+s,s*.298f,.427f,0);
            Part(arm,"Suit","Orange",0,-.115f,0,.165f,.325f,.188f);
            Part(arm,"Suit","Ivory",0,-.014f,0,.18f,.156f,.2f);
            var elbow=actor.elbows[i]=Node(arm,"Elbow",0,-.27f,0);
            Part(elbow,"Suit","Ink",0,-.111f,0,.147f,.327f,.162f);
            Part(elbow,"Hub","Copper",0,-.156f,0,.17f,.1f,.177f);
            Part(elbow,"Hub","Ice",0,-.187f,0,.175f,.023f,.181f);
            Part(elbow,"Suit","Black",0,-.302f,.013f,.143f,.18f,.157f);
            var leg=actor.thighs[i]=Node(body,"Hip"+s,s*.126f,0,0);
            Part(leg,"Suit","Ink",0,-.177f,0,.209f,.435f,.24f);
            Part(leg,"Boot","Orange",s*.075f,-.24f,.01f,.102f,.209f,.21f);
            var knee=actor.knees[i]=Node(leg,"Knee",0,-.404f,0);
            Part(knee,"Suit","Black",0,-.178f,0,.183f,.428f,.215f);
            Part(knee,"Suit","Hull",0,-.045f,.083f,.182f,.155f,.137f);
            Part(knee,"Hub","Orange",0,-.28f,0,.2f,.065f,.22f);
            Part(knee,"Boot","Ink",0,-.426f,.05f,.217f,.17f,.337f);
            Part(knee,"Boot","Black",0,-.484f,.05f,.22f,.063f,.34f);
        }
        var cc=root.gameObject.AddComponent<CharacterController>();
        cc.height=1.81f;cc.center=Vector3.up*.91f;cc.radius=.3f;cc.slopeLimit=46;cc.stepOffset=.26f;cc.skinWidth=.025f;
        root.gameObject.layer=2;
        SuitDetail(body,head,actor);
        mira=PrefabUtility.SaveAsPrefabAsset(root.gameObject,Root+"Prefabs/Mira.prefab");
        UnityEngine.Object.DestroyImmediate(root.gameObject);
        root=Node(null,"ORI");
        Part(root,"Cowl","Ivory",0,0,0,.52f,.43f,.44f);
        Part(root,"Suit","Visor",0,0,.126f,.452f,.264f,.267f);
        Part(root,"Lens","Ice",0,0,.243f,.163f,.146f,.074f);
        for(int side=-1;side<=1;side+=2){
            Part(root,"Hub","Copper",side*.277f,0,0,.23f,.079f,.23f,0,0,90);
            Part(root,"Suit","Orange",side*.31f,.148f,0,.07f,.218f,.12f,0,0,-24*side);
        }
        Loop(root,"Ice",0,-.18f,0,.21f,true);
        DroneDetail(root);
        ori=PrefabUtility.SaveAsPrefabAsset(root.gameObject,Root+"Prefabs/ORI.prefab");
        UnityEngine.Object.DestroyImmediate(root.gameObject);
    }
}
