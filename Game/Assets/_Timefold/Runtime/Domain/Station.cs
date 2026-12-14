using System;
namespace Timefold {
public enum RoomId {ArchiveLobby, MaintenanceGallery, BotanicalLab, ChronalCore}
public enum PuzzleId {ServiceShutter, ParkedLift, LivingBridge, FinalCalibration}
public enum Era { Later, Earlier }
public enum Dock { Cargo, ServiceBridge, Inspection }
public enum Route { Bypass, Trellis, Basin }
public enum Command { Inspect, Lever, SelectDock, Brake, Divert, Flow, Power, Coolant, Phase, Stabilize, Exit, Reset, Hint }
public enum AnchorId { Entry, Landing }
public enum ClueId { PowerII, PhaseI, CoolantIII }
public enum HintId { None, Attention, Relationship, Action }
public readonly struct ObjectId {
    public readonly RoomId Room;
    public readonly Command Action;
    public ObjectId(RoomId room,Command action){Room=room;Action=action;}
    public string LineageId => Room+"."+Action;
}
[Serializable] public struct Snapshot {
    public int revision;
    public Era era;
    public RoomId room;
    public AnchorId anchor;
    public HintId hint;
    public bool ServiceShutterRaised, BrakeLocked, FlowEnabled, CoreStabilized, InstructionsRead;
    public Dock LiftDock;
    public Route IrrigationRoute;
    public int PowerIndex,CoolantIndex,PhaseIndex;
    public bool Parked => BrakeLocked && LiftDock==Dock.ServiceBridge;
    public bool Grown => FlowEnabled && IrrigationRoute==Route.Trellis;
    public bool Calibrated => PowerIndex==2 && CoolantIndex==3 && PhaseIndex==1;
    public bool Complete => room switch {
        RoomId.ArchiveLobby=>ServiceShutterRaised, RoomId.MaintenanceGallery=>Parked,
        RoomId.BotanicalLab=>Grown, _=>CoreStabilized };
    public bool Valid => revision>=0 && revision<int.MaxValue-1 && (uint)room<4 && (uint)era<2 && (uint)anchor<2 &&
        (uint)hint<4 && (uint)LiftDock<3 && (uint)IrrigationRoute<3 &&
        (uint)PowerIndex<4 && (uint)CoolantIndex<4 && (uint)PhaseIndex<4 &&
        (room==0 || ServiceShutterRaised) && ((int)room<2 || Parked) && ((int)room<3 || Grown) &&
        ((int)room>=1 || (LiftDock==0 && !BrakeLocked)) && ((int)room>=2 || (IrrigationRoute==0 && !FlowEnabled)) &&
        ((int)room>=3 || (!InstructionsRead && !CoreStabilized && PowerIndex+CoolantIndex+PhaseIndex==0)) &&
        (!CoreStabilized || (Calibrated && era==Era.Later && InstructionsRead)) &&
        (anchor==AnchorId.Entry || (Complete && (room==RoomId.MaintenanceGallery || room==RoomId.BotanicalLab)));
}
public static class CausalityResolver {
    public static bool Crossing(Snapshot s) => s.era==Era.Later && s.Complete;
    public static bool Known(Snapshot s,ClueId id)=>id switch {
        ClueId.PowerII=>s.ServiceShutterRaised, ClueId.PhaseI=>s.Parked, ClueId.CoolantIII=>s.Grown, _=>false };
}
public static class PuzzleResolver {
    public static string Derive(Snapshot s,Command cmd,out Snapshot next){
        next=s;
        if(!s.Valid || s.CoreStabilized) return "This record is closed.";
        bool early=s.era==Era.Earlier;
        int r=(int)s.room;
        if(cmd==Command.Exit && CausalityResolver.Crossing(s) && r<3){
            next.room++; next.anchor=0; next.hint=0;
        }else if(cmd==Command.Reset && !s.Complete){
            next=new Snapshot{room=s.room,ServiceShutterRaised=r>0,BrakeLocked=r>1,
                LiftDock=r>1?Dock.ServiceBridge:0,FlowEnabled=r>2,IrrigationRoute=r>2?Route.Trellis:0};
        }else if(cmd==Command.Hint && !s.Complete && s.hint<HintId.Action) next.hint++;
        else if(s.Complete) return "The route is secured.";
        else if(early && r==0 && cmd==Command.Lever) next.ServiceShutterRaised=true;
        else if(early && r==1 && cmd==Command.SelectDock){
            if(s.BrakeLocked) return "Release the brake before moving the carrier.";
            next.LiftDock=(Dock)(((int)s.LiftDock+1)%3);
        }else if(early && r==1 && cmd==Command.Brake) next.BrakeLocked=!s.BrakeLocked;
        else if(early && r==2 && cmd==Command.Divert) next.IrrigationRoute=(Route)(((int)s.IrrigationRoute+1)%3);
        else if(early && r==2 && cmd==Command.Flow) next.FlowEnabled=!s.FlowEnabled;
        else if(early && r==3 && cmd==Command.Inspect) next.InstructionsRead=true;
        else if(!early && r==3){
            switch(cmd){
                case Command.Power: next.PowerIndex=s.PowerIndex%3+1; break;
                case Command.Coolant: next.CoolantIndex=s.CoolantIndex%3+1; break;
                case Command.Phase: next.PhaseIndex=s.PhaseIndex%3+1; break;
                case Command.Stabilize:
                    if(!s.InstructionsRead) return "Read the earlier core panel to unlock calibration.";
                    if(!s.Calibrated) return (s.PowerIndex!=2?"Power":s.CoolantIndex!=3?"Coolant":"Phase")+" differs from the journal.";
                    next.CoreStabilized=true; break;
                default:return "This control is offline.";
            }
        }else return "Try this mechanism in the other era.";
        next.revision=s.revision+1;
        return next.Valid?null:"Invalid station record.";
    }
}
public sealed class GameStateStore {
    public Snapshot Current { get; private set; }
    public event Action<Snapshot> EraChanged;
    public GameStateStore(Snapshot initial){
        if(!initial.Valid) throw new ArgumentException("Invalid checkpoint");
        Current=initial;
    }
    public string Execute(Command cmd,int expected){
        if(expected!=Current.revision) return "Expired command.";
        var error=PuzzleResolver.Derive(Current,cmd,out var s);
        if(error==null) Current=s;
        return error;
    }
    public bool FinalizeShift(int revision,AnchorId anchor){
        var s=Current;
        if(s.CoreStabilized || s.revision!=revision) return false;
        s.era=s.era==Era.Earlier?Era.Later:Era.Earlier;
        s.anchor=anchor; s.revision++;
        if(!s.Valid) return false;
        Current=s; EraChanged?.Invoke(s); return true;
    }
}
}

