$ErrorActionPreference='Stop'
$root=(Resolve-Path "$PSScriptRoot/../..").Path
$base="$root/Builds/1.1.0"
$dist="$root/Builds/TIMEFOLD-v1.1-Private"
$manifest=Get-Content -Raw "$base/Manifest.json"|ConvertFrom-Json
if($manifest.version -ne '1.1.0' -or $manifest.files.Count -ne 7){throw 'Build all seven release artifacts first.'}
$sha=git -C $root -c "safe.directory=$($root.Replace('\','/'))" rev-parse HEAD
if($LASTEXITCODE -ne 0){throw "Git revision unavailable"}
$manifest|Add-Member -NotePropertyName sourceRevision -NotePropertyValue $sha
New-Item -ItemType Directory -Path $dist -ErrorAction Stop|Out-Null
foreach($file in $manifest.files){
    if($file.file -notmatch '^(TIMEFOLD-[A-Za-z0-9-]+\.(zip|avi|mp4|html)|Android/TIMEFOLD\.apk)$'){throw 'Invalid distribution path'}
    $target="$dist/$($file.file)"
    [IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($target))|Out-Null
    Copy-Item -LiteralPath "$base/$($file.file)" -Destination $target
    if((Get-FileHash -LiteralPath $target).Hash -ne $file.sha256){throw "Digest failed for $target"}
    if($target.EndsWith('.zip')){
        $zip=[IO.Compression.ZipFile]::OpenRead($target)
        try{
            foreach($entry in $zip.Entries){
                if($entry.FullName -match '(^|/)\.\./|^/|DoNotShip|\.keystore$'){throw 'Unexpected archive entry'}
                $stream=$entry.Open()
                try{$stream.CopyTo([IO.Stream]::Null)}finally{$stream.Dispose()}
            }
            if($target.EndsWith('-Source.zip')){
                foreach($name in 'Game/Assets/_Timefold/Scenes/Boot.unity','Game/Assets/_Timefold/Animations/Resources/FieldSuit.controller','SourceAssets/Environment/Aster.blend','Tools/Build/Trailer.py','Tools/Build/FieldGuide.html','Game/Packages/packages-lock.json'){
                    if(!$zip.GetEntry("TIMEFOLD/$name")){throw "Missing source $name"}
                }
            }
            Write-Output "$($file.file)  $($zip.Entries.Count) readable entries"
        }finally{$zip.Dispose()}
    }
}
Copy-Item -LiteralPath "$root/Docs/Release/v1.1.md" -Destination "$dist/README.md"
$manifest|ConvertTo-Json -Depth 4|Set-Content "$dist/Manifest.json"
Write-Output "Verified $($manifest.files.Count) release artifacts for $sha"
