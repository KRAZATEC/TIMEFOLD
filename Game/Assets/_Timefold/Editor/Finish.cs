using UnityEngine;
using UnityEditor;
using System.IO;
using UnityEngine.Rendering;
using Timefold;
public static partial class StationBuilder {
    static void Surfaces(){
        Make("Saffron","F6AC3C",.27f,.36f);
        Make("Porcelain","BCDAD3",.18f,.52f);
        Make("Reed","237664",.06f,.32f);
        Make("Clay","BF5135",.13f,.44f);
        Make("Lagoon","1B6772",.38f,.56f);
        Make("Rubber","253844",.09f,.33f);
        Make("Mist","91B1B7",0,.23f);
        Make("Sage","87BD79",0,.17f);
        Make("Pollen","FFE170",0,.32f,.81f);
        Make("Paint","F5DDAC",0,.26f,.22f);
        Make("Reef","406876",.08f,.33f);
        foreach(var s in new[]{"Water","Horizon"}){
            var m=Make(s,"FFFFFF");m.shader=Shader.Find("Aster/Tidal horizon");m.SetFloat("_Sea",s=="Water"?1:0);
        }
        foreach(var s in new[]{"Charge","Kernel"}){
            var m=Make(s,"FFFFFF");m.shader=Shader.Find("Aster/Instrument");m.SetFloat("_Core",s=="Kernel"?1:0);
        }
        foreach(var s in new[]{"Pane","Shaft"}){
            var m=Make(s,"FFFFFF");m.shader=Shader.Find("Aster/Glazing");m.SetFloat("_Beam",s=="Shaft"?1:0);
        }
        Directory.CreateDirectory(Root+"Art/Textures");
        foreach(var item in new[]{"Salt","Floor","Deck","Rust","Copper","Hull","Ivory","Moss","Reed","Fern","Root","Orange","Ink"}){
            int side=256;var data=new Color32[side*side];
            var tex=new Texture2D(side,side,TextureFormat.RGBA32,true);
            bool ruined=item=="Floor"||item=="Salt"||item=="Rust";
            bool leaf=item=="Fern"||item=="Moss"||item=="Reed";
            bool wood=item=="Root";
            float grain=ruined?.28f:wood?.33f:leaf?.27f:.065f;
            for(int y=0;y<side;y++)for(int x=0;x<side;x++){
                float u=x/255f,v=y/255f;
                float broad=Mathf.PerlinNoise(u*5,v*5);
                float ridges=Mathf.PerlinNoise(u*48,v*6);
                float grit=Mathf.PerlinNoise(u*118,v*115);
                float wear=.42f*broad+.34f*ridges+.24f*grit;
                float a=1-grain*(1.26f-wear);
                if(leaf)a+=.09f*Mathf.Cos((v+Mathf.Abs(u-.5f)*.64f)*98f);
                if(wood)a-=.16f*Mathf.Sin(u*120+broad*9);
                if(ruined && grit>.78f)a*=.77f;
                var c=new Color(a,a,a);
                if(ruined)c=Color.Lerp(c,new Color(.6f,.82f,.54f),Mathf.SmoothStep(0,1,Mathf.Clamp01((wear-.55f)*4.3f))*.79f);
                data[y*side+x]=c;
            }
            tex.SetPixels32(data);tex.Apply();
            string p=Root+"Art/Textures/"+item+".png";
            File.WriteAllBytes(p,tex.EncodeToPNG());Object.DestroyImmediate(tex);
        }
        AssetDatabase.Refresh();
        foreach(var entry in finishes){
            string p=Root+"Art/Textures/"+entry.Key+".png";
            if(!File.Exists(p))continue;
            var mat=entry.Value;mat.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(p));
            EditorUtility.SetDirty(mat);
        }
    }
    static void SuitDetail(Transform body,Transform head,Explorer a){
        for(int side=-1;side<=1;side+=2){
            int i=(side+1)/2;
            var shoulder=a.arms[i];
            Part(shoulder,"Boot","Copper",side*.075f,0,0,.055f,.104f,.144f);
            Box(shoulder,"Saffron",0,-.126f,-.094f,.126f,.022f,.015f);
            Part(a.elbows[i],"Boot","Ivory",0,-.058f,-.062f,.129f,.157f,.062f);
            Part(a.elbows[i],"Boot","Rubber",side*-.071f,-.273f,.058f,.062f,.101f,.085f);
            Box(body,"Rubber",side*.164f,.305f,.166f,.066f,.397f,.033f,side*-11);
            Box(body,"Saffron",side*.145f,.312f,.189f,.074f,.082f,.023f);
            Part(body,"Hub","Copper",side*.212f,.285f,-.255f,.1f,.336f,.1f);
            for(int j=-1;j<=1;j+=2)Part(body,"Hub","Rubber",side*.212f,.285f+j*.101f,-.255f,.11f,.042f,.11f);
            Part(body,"Boot","Orange",side*.232f,.06f,-.043f,.125f,.16f,.222f);
            Box(body,"Ink",side*.233f,.061f,-.162f,.075f,.049f,.018f);
            Part(head,"Hub","Ink",side*.219f,.135f,0,.12f,.037f,.12f,0,0,90);
            Part(head,"Hub","Ice",side*.24f,.135f,0,.065f,.012f,.065f,0,0,90);
            Box(head,"Rubber",side*.105f,.21f,-.16f,.03f,.115f,.052f,side*-12);
            for(int j=0;j<3;j++)Box(a.knees[i],"Hull",0,-.121f-j*.042f,-.105f,.16f,.017f,.019f);
            Box(a.knees[i],"Saffron",0,-.388f,-.118f,.142f,.037f,.029f);
            Part(a.thighs[i],"Boot","Hull",0,-.19f,-.102f,.178f,.171f,.069f);
        }
        Part(head,"Hub","Ink",0,.036f,0,.369f,.039f,.384f);
        Part(head,"Suit","Ice",0,.213f,.253f,.18f,.019f,.019f);
        Box(body,"Ink",0,.411f,-.366f,.21f,.026f,.013f);
        for(int i=-2;i<=2;i++)Box(body,i<1?"Ice":"Copper",i*.037f,.122f,-.365f,.023f,.047f,.018f);
        Box(body,"Ivory",0,.23f,.169f,.153f,.146f,.027f);
        Box(body,"Reed",0,.23f,.188f,.109f,.023f,.017f,48);
    }
    static void DroneDetail(Transform t){
        var drone=t.gameObject.AddComponent<DroneMotion>();
        drone.eye=Part(t,"Lens","Snow",0,.01f,.28f,.062f,.065f,.015f);
        for(int i=0;i<2;i++){
            int side=i==0?-1:1;
            var rotor=drone.rotors[i]=Node(t,"Turbine",side*.317f,0,0);
            Part(rotor,"Hub","Black",0,0,0,.186f,.018f,.186f,0,0,90);
            for(int j=0;j<3;j++)Part(rotor,"Boot","Ivory",side*.012f,0,0,.015f,.148f,.024f,60*j);
            Part(rotor,"Hub","Ice",side*.026f,0,0,.056f,.015f,.056f,0,0,90);
            Box(t,"Ink",side*.122f,.202f,0,.02f,.12f,.022f,-side*16);
            Part(t,"Lens","Sun",side*.141f,.264f,0,.042f,.042f,.042f);
        }
        Part(t,"Boot","Ink",0,.018f,-.211f,.197f,.091f,.03f);
        for(int i=-1;i<=1;i++)Box(t,"Ice",i*.045f,.02f,-.231f,.019f,.048f,.014f);
    }
}
