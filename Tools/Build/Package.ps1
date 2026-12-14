param([switch]$Source)
$ErrorActionPreference='Stop'
$root=(Resolve-Path "$PSScriptRoot/../..").Path
Push-Location $root
try {
    $outputs=Join-Path $root 'Builds'
    New-Item -Type Directory -Force -Path $outputs|Out-Null
    if($Source){
        $dest="$outputs/TIMEFOLD-Source.zip"
        $files=git -c "safe.directory=$($root.Replace('\','/'))" ls-files
        if($LASTEXITCODE -ne 0 -or !$files){throw 'Source packaging requires a Git checkout.'}
        $archive=[IO.Compression.ZipFile]::Open($dest,[IO.Compression.ZipArchiveMode]::Create)
        try {
            foreach($path in $files){
                if($path -match '(^|/)(Library|Temp|Logs|Builds|Scratch)/|\.(keystore|pfx|jks)$'){throw "Unexpected file $path"}
                $item=Get-Item -LiteralPath $path
                if($item.Extension -eq '.blend' -and $item.Length -lt 200){throw 'Fetch Git LFS objects before packaging.'}
                [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive,$item.FullName,"TIMEFOLD/$path",[IO.Compression.CompressionLevel]::Fastest)|Out-Null
            }
        }finally{$archive.Dispose()}
        $check=[IO.Compression.ZipFile]::OpenRead($dest)
        try {
            if(!$check.GetEntry('TIMEFOLD/Game/Assets/_Timefold/Scenes/Boot.unity') -or $check.Entries.Count -ne $files.Count){throw 'Incomplete source archive'}
            Write-Output "$($files.Count) source files"
        }finally{$check.Dispose()}
    }
    $list=foreach($name in 'TIMEFOLD-Windows-x64.zip','TIMEFOLD-Walkthrough.avi','TIMEFOLD-Source.zip','Android/TIMEFOLD.apk'){
        if(Test-Path "$outputs/$name"){
            $asset=Get-Item "$outputs/$name"
            [ordered]@{file=$name;bytes=$asset.Length;sha256=(Get-FileHash $asset.FullName -Algorithm SHA256).Hash}
        }
    }
    [ordered]@{editor='6000.2.6f1';version='0.1.0';channel='private playtest';files=$list}|ConvertTo-Json -Depth 4|Set-Content "$outputs/Manifest.json"
}finally{Pop-Location}
