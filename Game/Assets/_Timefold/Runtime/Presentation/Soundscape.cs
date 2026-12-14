using UnityEngine;
using System;
namespace Timefold {
public sealed class Soundscape:MonoBehaviour,ISound {
    readonly AudioClip[] tones=new AudioClip[8];
    AudioSource fx,air,music;
    static AudioClip Compose(string name,float seconds,params double[] hz){
        const int sr=24000;int length=(int)(sr*seconds);
        float[] y=new float[length];var rng=new System.Random(85);
        for(int i=0;i<length;i++){
            double t=(double)i/sr,u=t/seconds;
            double a=seconds>2?Math.Sin(u*Math.PI):Math.Min(1,t*55)*Math.Pow(1-u,2);
            double sample=0;
            for(int j=0;j<hz.Length;j++){
                double env=seconds>2?.61+.39*Math.Sin(t*(j+1)*.84):1;
                sample+=env*(hz[j]==0?rng.NextDouble()-.5:Math.Sin(t*6.2831853*hz[j]+.45*Math.Sin(t*4+j)));
            }
            y[i]=(float)(sample*a*.46/hz.Length);
        }
        var clip=AudioClip.Create(name,length,1,sr,false);clip.SetData(y,0);return clip;
    }
    AudioSource Loop(AudioClip clip){
        var s=gameObject.AddComponent<AudioSource>();s.clip=clip;s.loop=true;s.Play();return s;
    }
    public void Init(){
        fx=gameObject.AddComponent<AudioSource>();
        tones[0]=Compose("Tap",.18f,621,932);
        tones[1]=Compose("Sole",.14f,75,0,0);
        tones[2]=Compose("Detent",.44f,84,170,0);
        tones[3]=Compose("Fracture",1.3f,82,124,165,247,330,498);
        tones[4]=Compose("ORI",.72f,554,831,1108);
        tones[5]=Compose("Bearing",1.6f,43,52,97,0);
        tones[6]=Compose("Aligned",2.3f,147,220,294,370,440,554);
        tones[7]=Compose("Denied",.35f,110,116);
        air=Loop(Compose("Surf",9,0,0,48,52,72));music=Loop(Compose("Over the bay",16,110,164.81,220,246.94,329.63,415.3));
    }
    public void Mix(float master,float score,float ambience,float effects,bool earlier,bool lab){
        AudioListener.volume=master;fx.volume=effects;
        air.volume=.24f*ambience;music.volume=.55f*score;
        music.pitch=Mathf.MoveTowards(music.pitch,lab?.75f:earlier?1.125f:1,Time.unscaledDeltaTime*.24f);
        air.pitch=earlier?.67f:1;
    }
    public void Cue(int id)=>fx.PlayOneShot(tones[id],id==1?.27f:.82f);
}
}
