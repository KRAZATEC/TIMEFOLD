using UnityEngine;
using System;
using UnityEngine.Audio;
namespace Timefold {
public sealed class Soundscape:MonoBehaviour,ISound {
    readonly AudioClip[] tones=new AudioClip[15];
    AudioSource fx,air,music,console,ori,gears,hum;
    AudioMixer mixer;
    bool metal,plant,alternate;
    float settle,blend;
    AudioSource Channel(string group){
        var channel=gameObject.AddComponent<AudioSource>();
        channel.playOnAwake=false;
        channel.outputAudioMixerGroup=mixer.FindMatchingGroups(group)[0];
        return channel;
    }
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
    AudioSource Loop(string bus,AudioClip clip){
        var s=Channel(bus);s.volume=0;s.clip=clip;s.loop=true;s.Play();return s;
    }
    public void Init(){
        mixer=Resources.Load<AudioMixer>("Aster");
        fx=Channel("Effects");console=Channel("UI");ori=Channel("Dialogue");gears=Channel("Effects");
        tones[0]=Compose("Tap",.18f,621,932);
        tones[1]=Compose("Sole",.14f,75,0,0);
        tones[2]=Compose("Detent",.44f,84,170,0);
        tones[3]=Compose("Fracture",1.3f,82,124,165,247,330,498);
        tones[4]=Compose("ORI",.72f,554,831,1108);
        tones[5]=Compose("Bearing",1.6f,43,52,97,0);
        tones[6]=Compose("Aligned",2.3f,147,220,294,370,440,554);
        tones[7]=Compose("Denied",.35f,110,116);
        tones[8]=Compose("Grate",.19f,120,302,600,0);
        tones[9]=Compose("Trellis",.22f,46,58,0,0);
        tones[10]=Compose("Canvas",.115f,0,0,0);
        tones[11]=Compose("Ratchet",.31f,65,123,398,0);
        tones[13]=Compose("Push off",.19f,124,185,0,0);
        tones[14]=Compose("Boots down",.24f,62,84,158,0,0);
        tones[12]=Compose("Charge",.34f,440,660,880);
        hum=Loop("Ambience",Compose("Circulation",7,54,58,108,216,0));
        air=Loop("Ambience",Compose("Surf",9,0,0,48,52,72));music=Loop("Music",Compose("Over the bay",16,110,164.81,220,246.94,329.63,415.3));
    }
    public void Mix(float master,float score,float ambience,float effects,bool earlier,bool lab,bool bridge,bool aligned){
        metal=bridge;plant=lab;
        console.volume=effects*.72f;ori.volume=effects;gears.volume=effects*.72f;
        if(settle>0 && (settle-=Time.unscaledDeltaTime)<=0)gears.PlayOneShot(tones[11],.55f);
        hum.volume=Mathf.MoveTowards(hum.volume,ambience*(earlier?.31f:.04f),Time.unscaledDeltaTime*.3f);
        blend=Mathf.MoveTowards(blend,earlier?1:0,Time.unscaledDeltaTime*1.6f);
        AudioListener.volume=master;fx.volume=effects;
        air.volume=(.245f-.095f*blend)*ambience;
        music.volume=Mathf.MoveTowards(music.volume,(aligned?.66f:.52f)*score,Time.unscaledDeltaTime*.68f);
        music.pitch=Mathf.MoveTowards(music.pitch,aligned?1.25f:lab?.75f:earlier?1.125f:1,Time.unscaledDeltaTime*.24f);
        air.pitch=Mathf.Lerp(lab?.86f:1,.67f,blend);
    }
    public void Cue(int id){
        switch(id){
            case 0:console.PlayOneShot(tones[id]);break;
            case 1:
                alternate=!alternate;
                fx.PlayOneShot(tones[plant?9:metal?8:1],alternate?.24f:.31f);
                fx.PlayOneShot(tones[10],.06f);
                break;
            case 13:fx.PlayOneShot(tones[13],.35f);break;
            case 14:fx.PlayOneShot(tones[14],.54f);fx.PlayOneShot(tones[plant?9:metal?8:1],.28f);break;
            case 3:fx.PlayOneShot(tones[12],.51f);fx.PlayOneShot(tones[3],.83f);break;
            case 4:ori.PlayOneShot(tones[4],.67f);break;
            case 5:gears.PlayOneShot(tones[5],.72f);settle=1.12f;break;
            default:fx.PlayOneShot(tones[id],.79f);break;
        }
    }
    void OnDestroy(){
        foreach(var clip in tones)if(clip)Destroy(clip);
        if(air)Destroy(air.clip);
        if(music)Destroy(music.clip);
        if(hum)Destroy(hum.clip);
    }
}
}
