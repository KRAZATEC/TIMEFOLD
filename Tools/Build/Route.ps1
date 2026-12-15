param([switch]$Course,[string]$Python="python")
$ErrorActionPreference="Stop"
$root=(Resolve-Path "$PSScriptRoot/../..").Path
$player=Join-Path $root 'Builds/1.1.0/Traversal/Route.exe'
$mode=if($Course){"Course110"}else{"Film110"}
$log=Join-Path $root "Scratch/$mode.log"
$argList=@("-force-d3d11","-screen-width","1280","-screen-height","720","-screen-fullscreen","0","-logFile",('"{0}"' -f $log))
if($Course){$argList+="-course"}
$process=Start-Process -FilePath $player -ArgumentList $argList -WindowStyle Hidden -PassThru
if($Course){
    $watch=[Diagnostics.Stopwatch]::StartNew()
    $samples=while(!$process.WaitForExit(5000)){
        $process.Refresh()
        [pscustomobject]@{seconds=[math]::Round($watch.Elapsed.TotalSeconds,1);cpuSeconds=[math]::Round($process.TotalProcessorTime.TotalSeconds,2);workingMiB=[math]::Round($process.WorkingSet64/1MB,1);privateMiB=[math]::Round($process.PrivateMemorySize64/1MB,1)}
    }
    $samples|Export-Csv -LiteralPath "$root/Docs/QA/v110/Process.csv"
}else{$process.WaitForExit()}
$signals=Select-String -Path $log -Pattern '^TF_|Exception:|^Shader error|^Render Graph Execution error|^Error:'|ForEach-Object {$_.Line.TrimEnd()}
$signals|Select-Object -Last 8
if($process.ExitCode -ne 0 -or !($signals -match 'TF_ROUTE PASS') -or ($signals -match 'Exception:|^Shader error|^Render Graph Execution error|^Error:')){throw "Invalid native route. Inspect $log"}
$target=if($Course){"Course"}else{"Route"}
$signals|Set-Content "$root/Docs/QA/v110/$target.txt"
if(!$Course){
    & $Python "$PSScriptRoot/Recording.py"
    if($LASTEXITCODE -ne 0){throw "Video mux failed"}
}
