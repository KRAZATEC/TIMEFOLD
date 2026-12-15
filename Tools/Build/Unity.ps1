param([ValidateSet('Audit','Probe','Bake','Windows','Android','Traverse','PlayMode','EditMode','Import')][string]$Task='Windows')
$ErrorActionPreference='Stop'
$root=(Resolve-Path "$PSScriptRoot/../..").Path
$exe='C:\Program Files\Unity\Hub\Editor\6000.2.6f1\Editor\Unity.exe'
$log="$root\Scratch\$Task.log"
New-Item -Force -ItemType Directory "$root\Scratch","$root\Docs\QA" |Out-Null
$argList=@('-batchmode','-projectPath',('"{0}\Game"' -f $root),'-logFile',('"{0}"' -f $log),'-force-d3d11','-job-worker-count','3')
if($Task -in 'Probe','PlayMode','EditMode'){
    $suite=if($Task -eq 'Probe'){'PlayMode'}else{$Task}
    $argList+=@('-runTests','-testPlatform',$suite,'-testResults',('"{0}\Docs\QA\{1}.xml"' -f $root,$Task))
    if($Task -eq 'Probe'){$argList+=@('-testFilter','ProbeTest')}
}else{
    $argList+='-quit'
    if($Task -eq 'Audit'){$argList+=@('-executeMethod','Audit.Inspect')}
    elseif($Task -ne 'Import'){$argList+=@('-executeMethod',"StationBuilder.$Task")}
    if($Task -eq 'Android'){$argList+=@('-buildTarget','Android')}
    if($Task -in 'Windows','Bake','Traverse'){$argList+=@('-buildTarget','Win64')}
}
$proc=Start-Process -FilePath $exe -ArgumentList $argList -WindowStyle Hidden -PassThru
$proc.WaitForExit()
Get-Content $log |Select-String 'TF_|error CS|Build completed|Build result|Exception:|Tests completed|Aborting batchmode|shader error' | Select-Object -Last 20
if($proc.ExitCode -ne 0){throw "$Task exited $($proc.ExitCode). See $log"}
if(Select-String -Path $log -Pattern '^Shader error|^.*error CS[0-9]+:|^Render Graph Execution error' -Quiet){throw "Unity reported an error in $log"}
if($Task -in 'Probe','PlayMode','EditMode'){$xml=[xml](Get-Content -Raw "$root/Docs/QA/$Task.xml");if($xml.'test-run'.result -ne 'Passed'){throw "$Task test result was not Passed"}}
