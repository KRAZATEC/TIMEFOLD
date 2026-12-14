namespace Timefold {
public interface ICheckpoint {bool Write(string slot,Snapshot s);bool Read(string slot,out Snapshot s);}
public interface IRoomLoader {System.Collections.IEnumerator Open(string room);}
public interface ISound {void Cue(int id);}
public interface IControls {bool Use {get;} bool Shift {get;} void Gameplay(bool value);}
public interface IOverlay {void Notice(string text);}
public interface ISettings {void Save();}
public enum Stage { Available, Preparing, Preflight, Transitioning, ApplyCandidate, Verify, Finalize, Resume, Rollback }
public sealed class InteractionCoordinator {
    public bool Busy {get;private set;}
    public ObjectId Focus {get;private set;}
    int revision;
    public bool Reserve(ObjectId target,Snapshot s){
        if(Busy || target.Room!=s.room) return false;
        Focus=target; revision=s.revision; Busy=true; return true;
    }
    public void Cancel()=>Busy=false;
    public string Commit(GameStateStore state){
        if(!Busy) return "Interaction cancelled.";
        Busy=false; return state.Execute(Focus.Action,revision);
    }
}
}
