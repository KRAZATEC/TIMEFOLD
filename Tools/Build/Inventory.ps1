$root=(Resolve-Path "$PSScriptRoot/../..").Path
$manifest=Import-Csv "$root/Docs/Reference/Timefold-Asset-Manifest.csv"
$backlog=Import-Csv "$root/Docs/Reference/Timefold-Implementation-Backlog.csv"
$gaps=@('ENV-007','ENV-010','R01-003','R03-003','ANIM-P07','ANIM-P08','VFX-004','SHD-002','SHD-003','SHD-004','LGT-002','LGT-003','AUD-005')
$results=foreach($a in $manifest){
    $path=switch -Regex ($a.AssetID){
        '^ENV-|^R0|^PROP-' {'Editor/Rooms.cs';break}
        '^CHAR-' {'Editor/Forms.cs and Prefabs';break}
        '^ANIM-P' {'Animations/Resources and Editor/MotionLibrary.cs';break}
        '^ANIM-D' {'Runtime/Bootstrap/Session.cs';break}
        '^ANIM-M' {'Runtime/UnityAdapters/StationRoom.cs';break}
        '^SHD-' {'Art/Materials';break}
        '^UI-|^BRAND-' {'Runtime/Presentation/Overlay.cs';break}
        '^VFX-' {'Runtime/UnityAdapters/Airborne.cs and StationRoom.cs';break}
        '^AUD-' {'Runtime/Presentation/Soundscape.cs';break}
        '^LGT-' {'Lighting/Optics.asset and StationRoom.cs';break}
        '^DIA-' {'Runtime/Bootstrap/Menus.cs and Session.cs';break}
        '^HAP-' {'Runtime/Bootstrap/Session.cs';break}
        default {'Review needed'}
    }
    if($gaps -contains $a.AssetID){$path='No dedicated deliverable'}
    "| $($a.AssetID) | $($a.AssetOrSet) | $path |"
}
$tasks=foreach($b in $backlog){
    $path=switch -Regex ($b.ID){
        '^G0[1-2]' {'EnvironmentReport and QA';break}
        '^G0[3-5]' {'Controls, Explorer and InteractionCoordinator';break}
        '^G06|^G12' {'Station, Menus and EditMode';break}
        '^G07' {'Shift and PlayMode';break}
        '^G09' {'Checkpoints and EditMode';break}
        '^G08|^G10|^G11|^G13' {'Session and WindowsTraversal.txt';break}
        '^G14|^G16|^G17' {'ArtAndMotionBible, Content.json and Craft';break}
        '^G15' {'MotionLibrary and Explorer';break}
        '^G18' {'Soundscape';break}
        '^G19' {'Overlay and Menus';break}
        '^G20|^G21.3' {'Optional and deferred';break}
        '^G21' {'Tools/Build and Release/Platforms';break}
        '^G22' {'PerformanceBudgets, qualification open';break}
        '^G23' {'External playtest needed';break}
        '^G24|^G25' {'QA and README, release gate open';break}
        default {'Review needed'}
    }
    "| $($b.ID) | $($b.Task) | $path |"
}
@('# Production inventory','','The supplied plans are unchanged. These are review locations for the current implementation. A location may contain only a provisional element of a requested set. No quantity target, production acceptance or device test is inferred. See Progress.md for gate status.','','## Assets','','| ID | Requested set | Review location under Game/Assets/_Timefold |','|---|---|---|')+$results+@('','## Work packages','','| ID | Requested work | Review location or remaining gate |','|---|---|---|')+$tasks|Set-Content "$root/Docs/Inventory.md"
Write-Output "$($manifest.Count) asset sets and $($backlog.Count) tasks indexed."
