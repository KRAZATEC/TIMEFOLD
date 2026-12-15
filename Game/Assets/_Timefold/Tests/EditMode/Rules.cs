using NUnit.Framework;
using Timefold;
using System.IO;
using System;
public class Rules {
    GameStateStore g;
    void Do(Command c){int n=g.Current.revision;Assert.IsNull(g.Execute(c,n));Assert.AreEqual(n+1,g.Current.revision);}
    void Shift(){Assert.True(g.FinalizeShift(g.Current.revision,AnchorId.Entry));}
    void Next(){Shift();Do(Command.Exit);Shift();}
    [SetUp]public void Init(){g=new GameStateStore(default);}
    [Test] public void ClosedDoorAndStaleInputs(){
        Assert.NotNull(g.Execute(Command.Exit,0));Assert.NotNull(g.Execute(Command.Lever,0));
        int events=0;g.EraChanged+=_=>events++;Shift();Assert.False(g.FinalizeShift(0,0));Assert.AreEqual(1,events);
        Do(Command.Lever);Assert.NotNull(g.Execute(Command.Lever,1));Assert.NotNull(g.Execute(Command.Lever,2));
        Assert.AreEqual(2,g.Current.revision);Assert.True(g.Current.ServiceShutterRaised);
    }
    [Test] public void ReservationCancellation(){
        Shift();var c=new InteractionCoordinator();var id=new ObjectId(0,Command.Lever);
        Assert.True(c.Reserve(id,g.Current));Assert.False(c.Reserve(id,g.Current));c.Cancel();
        Assert.NotNull(c.Commit(g));Assert.False(g.Current.Complete);
    }
    [Test] public void WrongChoicesAndEnding(){
        Shift();Do(Command.Lever);Next();
        Do(Command.Brake);Assert.False(g.Current.Parked);Assert.NotNull(g.Execute(Command.SelectDock,g.Current.revision));
        Do(Command.Brake);Do(Command.SelectDock);Do(Command.SelectDock);Do(Command.Brake);Assert.False(g.Current.Complete);
        Do(Command.Reset);Assert.True(g.Current.ServiceShutterRaised);Shift();Do(Command.SelectDock);Do(Command.Brake);Next();
        Do(Command.Flow);Assert.False(g.Current.Grown);Do(Command.Divert);Next();
        foreach(ClueId c in Enum.GetValues(typeof(ClueId)))Assert.True(CausalityResolver.Known(g.Current,c));
        Do(Command.Inspect);Shift();Assert.NotNull(g.Execute(Command.Stabilize,g.Current.revision));
        Do(Command.Power);Do(Command.Power);Do(Command.Phase);Do(Command.Coolant);Do(Command.Coolant);Do(Command.Coolant);Do(Command.Stabilize);
        Assert.True(g.Current.CoreStabilized);Assert.False(g.FinalizeShift(g.Current.revision,0));
    }
    [Test]public void InvalidFacts(){
        Assert.False(new Snapshot{room=(RoomId)9}.Valid);
        Assert.False(new Snapshot{room=RoomId.ChronalCore}.Valid);
        Assert.False(new Snapshot{FlowEnabled=true}.Valid);
        Assert.False(new Snapshot{CoreStabilized=true}.Valid);
        Assert.False(new Snapshot{PowerIndex=100}.Valid);
    }
    [Test]public void UpgradeAndFailedReplacement(){
        var dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());
        Directory.CreateDirectory(dir);
        string file=Path.Combine(dir,"run.json");
        Shift();Do(Command.Lever);
        var json=UnityEngine.JsonUtility.ToJson(g.Current);
        string hash;
        using(var sha=System.Security.Cryptography.SHA256.Create())
            hash=Convert.ToBase64String(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(json)));
        string old="{\"schema\":1,\"content\":1,\"body\":\""+json.Replace("\"","\\\"")+"\",\"hash\":\""+hash+"\"}";
        File.WriteAllText(file,old);
        var saves=new Checkpoints(dir);
        Assert.True(saves.Read("run",out var checkpoint));
        Assert.True(checkpoint.Complete);
        using(var locked=new FileStream(file+".tmp",FileMode.Create,FileAccess.Write,FileShare.None))
            Assert.False(saves.Write("run",checkpoint));
        Assert.AreEqual(old,File.ReadAllText(file));
        Assert.True(saves.Write("run",checkpoint));
        Assert.AreEqual(old,File.ReadAllText(file+".bak"));
        string current=File.ReadAllText(file);
        StringAssert.Contains("\"schema\":2",current);
        File.WriteAllText(file,current.Replace("\"schema\":2","\"schema\":1"));
        Assert.True(saves.Read("run",out _));Assert.True(saves.Recovered);
        File.WriteAllText(file,current.Replace("\"content\":1","\"content\":99"));
        Assert.False(saves.Read("run",out _));Assert.False(saves.Write("run",checkpoint));
    }
    [Test]public void ExhaustiveCoreSettings(){
        int solved=0;
        for(int p=0;p<4;p++)for(int c=0;c<4;c++)for(int phase=0;phase<4;phase++){
            var s=new Snapshot{room=RoomId.ChronalCore,ServiceShutterRaised=true,BrakeLocked=true,LiftDock=Dock.ServiceBridge,
                FlowEnabled=true,IrrigationRoute=Route.Trellis,InstructionsRead=true,PowerIndex=p,CoolantIndex=c,PhaseIndex=phase};
            Assert.True(s.Valid);
            var state=new GameStateStore(s);
            bool ok=state.Execute(Command.Stabilize,0)==null;
            Assert.AreEqual(p==2 && c==3 && phase==1,ok);
            if(ok)solved++;
            else Assert.AreEqual(0,state.Current.revision);
        }
        Assert.AreEqual(1,solved);
    }
    [Test]public void SaveIntegrity(){
        var dir=Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString());
        var saves=new Checkpoints(dir);
        Assert.True(saves.Write("run",g.Current));Shift();Do(Command.Lever);Assert.True(saves.Write("run",g.Current));
        Assert.True(saves.Read("run",out var s));Assert.True(s.ServiceShutterRaised);
        var f=Path.Combine(dir,"run.json");File.WriteAllText(f,"{");
        Assert.True(saves.Read("run",out s));Assert.True(saves.Recovered);Assert.False(s.Complete);
        File.WriteAllText(f,"{\"schema\":45}");Assert.False(saves.Read("run",out s));
        Assert.False(saves.Write("run",g.Current));Assert.AreEqual("{\"schema\":45}",File.ReadAllText(f));
        var bad=new Checkpoints(f);Assert.False(bad.Write("run",g.Current));Assert.IsNotEmpty(bad.Error);
    }
}
