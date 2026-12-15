using UnityEngine;
using UnityEditor;
using System.IO;
public static partial class StationBuilder {
    static void Badge(){
        const string folder=Root+"Art/Resources";
        Directory.CreateDirectory(folder);
        string path=folder+"/Orbit.png";
        var icon=new Texture2D(512,512,TextureFormat.RGBA32,false);
        Color mint=new Color(.36f,1,.87f),amber=new Color(1,.69f,.29f),paper=new Color(.95f,.99f,.9f);
        Color Draw(float x,float y){
            float r=Mathf.Sqrt(x*x+y*y);
            var bg=Color.Lerp(new Color(.015f,.06f,.12f),new Color(.075f,.28f,.32f),Mathf.Clamp01(.88f-r*.61f+.21f*y));
            float a=Mathf.Atan2(y,x);
            bool upper=y>.12f;
            float arc=upper?.716f:.593f;
            if(Mathf.Abs(y)>.08f && Mathf.Abs(r-arc)<.054f)return upper?mint:amber;
            if(r>.838f && r<.876f && Mathf.Cos(a*24)>.23f)return mint;
            if(r<.236f)return paper;
            if(Mathf.Abs(y-.18f*x)<.03f && Mathf.Abs(x)<.92f)return mint;
            if((x+.48f)*(x+.48f)+(y-.49f)*(y-.49f)<.014f)return paper;
            return bg;
        }
        for(int i=0;i<512;i++)for(int j=0;j<512;j++)
            icon.SetPixel(i,j,Draw((i-255.5f)/256,(j-255.5f)/256));
        icon.Apply();
        File.WriteAllBytes(path,icon.EncodeToPNG());Object.DestroyImmediate(icon);
        AssetDatabase.ImportAsset(path);
        var asset=AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown,new[]{asset},IconKind.Any);
    }
}
