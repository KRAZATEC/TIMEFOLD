$ErrorActionPreference="Stop"
$root=(Resolve-Path "$PSScriptRoot/../..").Path
$game=Join-Path $root "Game"
$assets=Join-Path $game "Assets/_Timefold"
$issues=[System.Collections.Generic.List[string]]::new()
$meta=@{}
Get-ChildItem $assets -Recurse -File |ForEach-Object {
    if($_.Extension -eq '.meta'){
        $guid=(Select-String -LiteralPath $_.FullName -Pattern '^guid: (\w+)').Matches.Groups[1].Value
        if(!$guid -or $meta.ContainsKey($guid)){$issues.Add("Missing or duplicate asset ID "+$_.FullName)}
        else{$meta[$guid]=$_.Name}
    }elseif(!(Test-Path -LiteralPath ($_.FullName+".meta"))){$issues.Add("Missing importer "+$_.Name)}
}
$scenes=Get-ChildItem "$assets/Scenes/Rooms" -Filter *.unity
if($scenes.Count -ne 4){$issues.Add('Expected four additive rooms')}
foreach($room in $scenes){
    $data=Get-Content -LiteralPath $room.FullName -Raw
    foreach($slot in "shell","collision","door","weight","fan","lamp","lightStrip","handle","focus","pivot","text","diffuse","reflection"){
        if($data -match "(?m)^\s+$slot\x3a \{fileID: 0\}"){$issues.Add("Null $slot in "+$room.Name)}
    }
    if($data -notmatch "m_Name: Reclaimed" -or $data -notmatch "m_Name: Operating"){$issues.Add("Missing era in "+$room.Name)}
    if($data -match 'm_Script: \{fileID: 0\}'){$issues.Add("Missing component in "+$room.Name)}
}
$maps=[ordered]@{}
foreach($def in Get-ChildItem "$assets/Runtime" -Filter *.asmdef -Recurse){
    $doc=Get-Content -Raw $def.FullName|ConvertFrom-Json
    $maps[$doc.name]=$doc.references
    if($doc.name -eq "Timefold.Domain" -and (!$doc.noEngineReferences -or $doc.references.Count)){$issues.Add("Domain must stand alone")}
}
foreach($item in $maps.Keys){
    foreach($dependency in $maps[$item]){
        if($dependency -like "Timefold.*" -and !$maps.Contains($dependency)){$issues.Add("Unknown assembly $dependency")}
    }
}
$clips=Get-ChildItem "$assets/Animations" -Recurse -Filter *.anim
if($clips.Count -lt 28 -or $clips.Count -gt 36){$issues.Add('Unexpected number of clips')}
$controller=Get-Content -Raw "$assets/Animations/Resources/FieldSuit.controller"
foreach($clip in $clips){
    $id=(Select-String -LiteralPath ($clip.FullName+'.meta') -Pattern '^guid: (\w+)').Matches.Groups[1].Value
    if(!$controller.Contains($id)){$issues.Add("Unbound clip "+$clip.Name)}
}
$lights=Get-ChildItem "$assets/Lighting" -Filter "R0*.asset"
if($lights.Count -ne 16){$issues.Add('Expected eight diffuse and eight reflection maps')}
foreach($file in $lights){
    $dims=Select-String 'm_Width: (\d+)' -LiteralPath $file.FullName|Select-Object -First 1
    if(!$dims -or [int]$dims.Matches.Groups[1].Value -gt 512){$issues.Add("Texture budget "+$file.Name)}
}
foreach($room in $scenes){
    $data=Get-Content -Raw $room.FullName
    if(($data -notmatch 'LODGroup:') -or ($data -notmatch 'm_Layer: 8') -or ($data -notmatch 'm_Layer: 9')){$issues.Add("LOD or support layer missing in "+$room.Name)}
}
$summary=[ordered]@{uniqueGuids=$meta.Count;runtimeAssemblies=$maps.Count;rooms=$scenes.Count;clips=$clips.Count;lightingTextures=$lights.Count;issues=$issues.ToArray()}
$summary|ConvertTo-Json |Set-Content "$root/Docs/QA/Content.json"
$summary|ConvertTo-Json
if($issues.Count){throw "See Docs/QA/Content.json"}
