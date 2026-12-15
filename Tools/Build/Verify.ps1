param([ValidateSet('Windows','Android')][string]$Platform)
$ErrorActionPreference="Stop"
$root=(Resolve-Path "$PSScriptRoot/../..").Path
$build="$root/Builds/0.2.0"
$qa="$root/Docs/QA/v020"
New-Item -ItemType Directory -Force $qa|Out-Null
if($Platform -eq 'Windows'){
    $file="$build/Windows/TIMEFOLD.exe"
    $log="$root/Scratch/Smoke020.log"
    if(!(Test-Path $file)){throw "No executable"}
    $proc=Start-Process -FilePath $file -PassThru -WindowStyle Hidden -ArgumentList @('-force-d3d11','-screen-width','1280','-screen-height','720','-screen-fullscreen','0','-logFile',('"{0}"' -f $log))
    try{
        $stop=(Get-Date).AddSeconds(120)
        do {
            Start-Sleep -Seconds 3
            if($proc.HasExited){throw "Unexpected exit $($proc.ExitCode)"}
            if((Test-Path $log) -and (Select-String -Path $log -Pattern "RenderGraph is now enabled" -Quiet)){break}
        }while((Get-Date) -lt $stop)
        Start-Sleep -Seconds 18
        if($proc.HasExited){throw "Unexpected exit $($proc.ExitCode)"}
        $evidence=Select-String -Path $log -Pattern "Initialize engine version|Renderer:|Version:.*Direct3D|RenderGraph is now enabled|Exception:|^Error:|^Shader error|^Render Graph Execution error|^TF_ROUTE" |ForEach-Object Line
        if(!($evidence -match "RenderGraph is now enabled") -or $evidence -match 'Exception:|^Error:|^Shader error|^Render Graph Execution error|^TF_ROUTE'){throw "Check $log"}
        @("Windows x64 launch passed. Hidden process alive after rendering initialized. Verification process stopped by script.","Player SHA-256 "+(Get-FileHash $file).Hash)+$evidence |Set-Content "$qa/Windows.txt"
        Get-Content "$qa/Windows.txt"
    }finally{
        if(!$proc.HasExited){$proc.Kill();$proc.WaitForExit()}
    }
}else{
    $base="C:/Program Files/Unity/Hub/Editor/6000.2.6f1/Editor/Data/PlaybackEngines/AndroidPlayer"
    $tools="$base/SDK/build-tools/34.0.0"
    $file="$build/Android/TIMEFOLD.apk"
    $meta=& "$tools/aapt.exe" dump badging $file|Select-String '^(package:|sdkVersion:|targetSdkVersion:|application-label:|native-code:|application-debuggable)'|ForEach-Object Line
    if($LASTEXITCODE -ne 0 -or !($meta -match 'com.asterworks.timefold') -or !($meta -match 'arm64-v8a') -or !($meta -match "versionName='0.2.0'")){throw 'APK metadata'}
    $sign=& "$base/OpenJDK/bin/java.exe" -jar "$tools/lib/apksigner.jar" verify --verbose $file
    if($LASTEXITCODE -ne 0){throw 'APK signature'}
    & "$tools/zipalign.exe" -c 4 $file
    if($LASTEXITCODE -ne 0){throw 'APK alignment'}
    $phones=@(& "$base/SDK/platform-tools/adb.exe" devices|Where-Object {$_ -match '\sdevice$'}).Count
    $summary=@(("APK SHA-256 "+(Get-FileHash $file).Hash),"zipalign -c 4 passed","Connected authorized Android devices $phones")
    $summary+$meta+$sign|Set-Content "$qa/Android.txt"
    Get-Content "$qa/Android.txt" -First 16
}
