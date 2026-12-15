using System;
using System.Collections;
using UnityEngine;
namespace Timefold {
public sealed partial class Session {
    public enum ScreenMode { Loading,Title,Play,Pause,Log,Dialog,Ending,Credits }
    public ScreenMode Mode {get;private set;}
    bool inRun;
    public static readonly string[] Locations={"ARCHIVE LOBBY","MAINTENANCE GALLERY","BOTANICAL LAB","CHRONAL CORE"};
    static readonly string[] Inspect={
        "The shutter motor burned out. The manual lever and retaining latch were both working on the day of the fracture.",
        "The missing span led to SERVICE. Park the carrier in line with the central gate before engaging the brake.",
        "Water was diverted from the trellis. These coastal vines grow thick enough to bear our weight over time.",
        "In the later station, dial in Power, Coolant and Phase from your journal. Use SYNC to align the rings."
    };
    static readonly string[,] Hints={
        {"Look for a broken motor below the archive racks.","The anchor lets us reach the working latch.","Stand on the cyan rings, shift, then pull the lever on the left."},
        {"Study the missing deck in front of the gate.","The carrier must stay aligned for twenty years.","In the earlier gallery, release the brake, select SERVICE, then lock it."},
        {"Follow the irrigation pipe to the planter.","A watered trellis could span the gap over time.","In the earlier lab, select TRELLIS on the left and open the right valve."},
        {"The readable instruction panel survived in the earlier station.","The three journal records correspond to three separate dials.","Read the earlier log. Return, set Power II, Coolant III, Phase I and press SYNC."}
    };
    static readonly string[] EarlyGoals={"Engage the manual latch.","Park the carrier and set its brake.","Restore water to the trellis.","Read the calibration panel."};
    static readonly string[] LateGoals={"Find a way past the shutter.","Recover the missing service span.","Find a crossing to the core.","Recover the core instructions."};
    void Enter(ScreenMode mode){
        Mode=mode;mira.Freeze(mode!=ScreenMode.Play && mode!=ScreenMode.Ending);input.Gameplay(mode==ScreenMode.Play||mode==ScreenMode.Ending);
        SetPointer(mode==ScreenMode.Play);
    }
    static void SetPointer(bool capture){
        if(Application.isMobilePlatform || Application.isBatchMode)return;
#if !TF_ROUTE
        Cursor.lockState=capture?CursorLockMode.Locked:CursorLockMode.None;
        Cursor.visible=!capture;
#endif
    }
    void Title(){
        Enter(ScreenMode.Title);
        ui.Panel("TIMEFOLD","A single station, twenty years apart.\nMend the fracture. Bring ORI home.",true);
        if(disk.Exists("run"))ui.Item("Continue",()=>Read("run"));
        ui.Item("New game",NewGame);ui.Item("Settings",Settings);ui.Item("Controls",Help);ui.Item("Credits",Credits);
        if(!Application.isMobilePlatform)ui.Item("Quit",()=>Application.Quit());
    }
    void NewGame(){
        if(!disk.Exists("run")){StartRun(default);return;}
        Dialog("New game","Replace the current checkpoint and start again in the Archive Lobby?","Replace checkpoint",()=>StartRun(default),Title);
    }
    void Read(string slot){
        if(!disk.Read(slot,out var save)){Dialog("Archive unavailable",disk.Error,null,null,Title);return;}
        if(disk.Recovered){Dialog("Backup found","The main file is damaged. Restore the last verified checkpoint?","Recover",()=>StartRun(save),Title);return;}
        StartRun(save);
    }
    void StartRun(Snapshot state){
        store=new GameStateStore(state);store.EraChanged+=OnShift;
        StartCoroutine(Load(true));
    }
    void Dialog(string title,string body,string accept,Action yes,Action no){
        Enter(ScreenMode.Dialog);ui.Panel(title,body);
        if(accept!=null)ui.Item(accept,yes);
        ui.Item("Back",no);
    }
    void Pause(){
        if(!inRun)return;
        pending.Cancel();Enter(ScreenMode.Pause);ui.Panel("Paused");
        ui.Item("Resume",Resume);ui.Item("Journal",Journal);ui.Item("Settings",Settings);ui.Item("Controls",Help);
        if(!S.Complete)ui.Item("Restart puzzle",()=>Dialog("Restart puzzle","Restore this room to its entry state? Earlier rooms stay solved.","Restart",()=>{
            store.Execute(Command.Reset,S.revision);StartCoroutine(Load(true));},Pause));
        ui.Item("Return to title",Return);
    }
    void Return(){StartCoroutine(Load(false));}
    void Back(){if(inRun)Pause();else Title();}
    void Help(){
        string live=options.swap?"Q / RB operates. E / South folds time.":"E / South operates. Q / RB folds time.";
        string touch=options.left?"lower right to move and upper left to look.":"lower left to move and upper right to look.";
        Dialog("Field guide","WASD / left stick to move. Shift runs. Space / East jumps. Move the mouse or right stick to look around. R recenters.\n\n"+live+" J / North opens records. H / West asks ORI. Esc / Menu pauses and frees the pointer. Drag "+touch,"Swap Use and Shift",()=>{
            options.swap=!options.swap;input.Layout(options.swap);options.Save();Help();
        },Back);
    }
    void Journal(){
        Enter(ScreenMode.Log);
        ui.Panel("Field journal","MIRA SEN    /    CALIBRATION RECORDS\n\n"+(S.ServiceShutterRaised?"01   Archive     /     Power   II":"01   Archive     /     -")+"\n"+
            (S.Parked?"02   Service     /     Phase   I":"02   Service     /     -")+"\n"+
            (S.Grown?"03   Botany      /     Coolant   III":"03   Botany      /     -")+
            (S.InstructionsRead?"\n04   Set all three indices, then SYNC.":""));
        ui.Item("Return to station",Resume);
    }
    void Settings(){
        Enter(ScreenMode.Dialog);ui.Panel("Settings");
        void Choice(string text,Action change){ui.Item(text,()=>{change();options.Save();options.Apply();budget.Select(options.quality,view);air.Limit(options.quality);ui.Large=options.large;ui.Reduced=options.reduced;Settings();},true);}
        string On(bool b)=>b?"On":"Off";
        Choice("Quality     /     "+new[]{"Mobile Low","Mobile Balanced","Desktop High"}[options.quality],()=>options.quality=(options.quality+1)%3);
        Choice("Look speed     /     "+options.sensitivity.ToString("0.0"),()=>options.sensitivity=options.sensitivity>=2?.5f:options.sensitivity+.5f);
        Choice("Invert vertical     /     "+On(options.invert),()=>options.invert=!options.invert);
        Choice("Larger type     /     "+On(options.large),()=>options.large=!options.large);
        Choice("Reduced motion     /     "+On(options.reduced),()=>options.reduced=!options.reduced);
        Choice("Left-handed touch     /     "+On(options.left),()=>options.left=!options.left);
        ui.Item("Audio and subtitles",AudioSettings,true);ui.Item("Back",Back,true);
    }
    void AudioSettings(){
        ui.Panel("Audio");
        float Next(float f)=>f>=.99f?0:Mathf.Min(1,Mathf.Round(f*4)*.25f+.25f);
        void Option(string text,Action change){ui.Item(text,()=>{change();options.Save();AudioSettings();});}
        Option("Master     /     "+options.master.ToString("P0"),()=>options.master=Next(options.master));
        Option("Music     /     "+options.score.ToString("P0"),()=>options.score=Next(options.score));
        Option("Atmosphere     /     "+options.ambient.ToString("P0"),()=>options.ambient=Next(options.ambient));
        Option("Effects     /     "+options.effects.ToString("P0"),()=>options.effects=Next(options.effects));
        Option("Story captions     /     "+(options.mutedSpeech?"Off":"On"),()=>options.mutedSpeech=!options.mutedSpeech);
        if(Application.isMobilePlatform)Option("Vibration     /     "+(options.haptic?"On":"Off"),()=>options.haptic=!options.haptic);
        ui.Item("Back",Settings);
    }
    void Credits(){
        Enter(ScreenMode.Credits);
        ui.Panel("TIMEFOLD","Mira Sen and ORI   /   Aster Research Station\n\nOriginal game concept and design brief by Subham Patro. Created with Unity and Blender. Liberation Sans by Ascender, SIL Open Font License.");
        ui.Item("Back",()=>{if(inRun && S.CoreStabilized)Finish();else Title();});
    }
    void Finish(){
        Enter(ScreenMode.Credits);
        ui.Panel("Station stable","FINAL LOG    /    ORI\n\nThe tide is coming in. I can hear it in both years now. Thank you for coming back, Mira.");
        if(disk.Exists("pre-final"))ui.Item("Replay calibration",()=>Read("pre-final"));
        ui.Item("Play again",NewGame);ui.Item("Credits",Credits);ui.Item("Return to title",Return);
    }
    void Resume(){
        Enter(ScreenMode.Play);
        ui.Hud(input.Touch,options.left,i=>{switch(i){
            case 0:input.tapPause=true;break;case 1:input.tapJournal=true;break;case 2:input.tapHint=true;break;
            case 3:input.tapShift=true;break;case 4:input.tapUse=true;break;case 5:input.tapJump=true;break;
        }});
        if(lost)ui.Notice(disk.Error);
        lastRev=-1;Refresh();
    }
    void Hint(){mira.Act("Listen");
        if(S.Complete){ui.Say(S.era==Era.Earlier?"Return to the rings and shift back.":"Follow the lit path through the gate.");return;}
        if(S.hint!=HintId.Action){store.Execute(Command.Hint,S.revision);Save();}
        ui.Say(Hints[(int)S.room,(int)S.hint-1],7);
    }
}
}
