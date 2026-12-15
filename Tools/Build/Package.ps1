param([switch]$Source,[switch]$Windows,[switch]$Screenshots)
$ErrorActionPreference='Stop'
$root=(Resolve-Path "$PSScriptRoot/../..").Path
Push-Location $root
try {
    $outputs=Join-Path $root 'Builds/1.1.0'
    New-Item -Type Directory -Force -Path $outputs|Out-Null
    if($Screenshots){
        $shots=Get-ChildItem "$root/Docs/QA/v110" -Filter '*.png' -File|Sort-Object Name
        if($shots.Count -ne 15){throw 'Expected 15 route captures.'}
        $archive=[IO.Compression.ZipFile]::Open("$outputs/TIMEFOLD-Screenshots.zip",[IO.Compression.ZipArchiveMode]::Create)
        try{
            foreach($shot in $shots){
                [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive,$shot.FullName,$shot.Name,[IO.Compression.CompressionLevel]::NoCompression)|Out-Null
            }
        }finally{$archive.Dispose()}
    }
    if($Windows){
        $directory=Join-Path $outputs 'Windows'
        if(!(Test-Path "$directory/TIMEFOLD.exe")){throw 'Build the Windows player first.'}
        $dest="$outputs/TIMEFOLD-Windows-x64.zip"
        $archive=[IO.Compression.ZipFile]::Open($dest,[IO.Compression.ZipArchiveMode]::Create)
        try{
            foreach($file in Get-ChildItem -LiteralPath $directory -Recurse -File){
                $path=$file.FullName.Substring($directory.Length+1).Replace('\','/')
                if($path -match 'DoNotShip|BurstDebug|BackUpThisFolder|\.pdb$|\.log$'){continue}
                [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive,$file.FullName,"TIMEFOLD/$path",[IO.Compression.CompressionLevel]::Optimal)|Out-Null
            }
            foreach($file in 'README.md','Game/Assets/TextMesh Pro/Fonts/LiberationSans - OFL.txt'){
                $item=Get-Item -LiteralPath $file
                [IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive,$item.FullName,"TIMEFOLD/$($item.Name)")|Out-Null
            }
        }finally{$archive.Dispose()}
        $check=[IO.Compression.ZipFile]::OpenRead($dest)
        try{
            foreach($name in 'TIMEFOLD.exe','UnityPlayer.dll','TIMEFOLD_Data/Managed/Timefold.Bootstrap.dll'){
                if(!$check.GetEntry("TIMEFOLD/$name")){throw "Missing Windows component $name"}
            }
            Write-Output "$($check.Entries.Count) Windows files"
        }finally{$check.Dispose()}
    }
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
    $list=foreach($name in 'TIMEFOLD-Windows-x64.zip','TIMEFOLD-Walkthrough.avi','TIMEFOLD-Trailer.mp4','TIMEFOLD-Field-Guide.html','TIMEFOLD-Screenshots.zip','TIMEFOLD-Source.zip','Android/TIMEFOLD.apk'){
        if(Test-Path "$outputs/$name"){
            $asset=Get-Item "$outputs/$name"
            [ordered]@{file=$name;bytes=$asset.Length;sha256=(Get-FileHash $asset.FullName -Algorithm SHA256).Hash}
        }
    }
    [ordered]@{editor='6000.2.6f1';version='1.1.0';channel='private release';files=$list}|ConvertTo-Json -Depth 4|Set-Content "$outputs/Manifest.json"
}finally{Pop-Location}
