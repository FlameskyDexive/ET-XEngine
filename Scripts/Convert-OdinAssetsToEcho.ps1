param(
    [string]$SrcRoot = "G:\Nova\ET\Packages\cn.etetet.statesync\Assets\BT",
    [string]$DstRoot = "G:\Nova\ET-XEngine\Packages\cn.etetet.statesync\Assets\BT"
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

function ConvertFrom-OdinString([string]$raw) {
    $raw = $raw.Trim()
    if ($raw.Length -ge 2 -and $raw[0] -eq '"' -and $raw[-1] -eq '"') {
        $inner = $raw.Substring(1, $raw.Length - 2)
        try {
            return [System.Text.Json.JsonSerializer]::Deserialize[string]('"' + $inner + '"')
        } catch {
            return [regex]::Unescape($inner)
        }
    }
    if ($raw.Length -ge 2 -and $raw[0] -eq "'" -and $raw[-1] -eq "'") {
        return $raw.Substring(1, $raw.Length - 2).Replace("''", "'")
    }
    return $raw
}

function Convert-OdinFile([string]$srcPath, [string]$dstPath) {
    $text = Get-Content -LiteralPath $srcPath -Raw -Encoding UTF8
    if ($text -notmatch "SerializedFormat:\s*2") { return $false }

    $assetName = "Unnamed"
    if ($text -match "(?m)^\s*m_Name:\s*(.+)$") {
        $assetName = $Matches[1].Trim()
    }

    $idx = $text.IndexOf("SerializationNodes:")
    if ($idx -lt 0) { return $false }

    $nodes = [System.Collections.Generic.List[hashtable]]::new()
    $cur = $null
    $tail = $text.Substring($idx).Split("`n")
    for ($li = 1; $li -lt $tail.Length; $li++) {
        $s = $tail[$li].Trim()
        if ($s.Length -eq 0) { continue }
        if ($s.StartsWith("- Name:")) {
            if ($null -ne $cur) { $nodes.Add($cur) }
            $cur = @{ Name = $s.Substring(7).Trim(); Entry = 0; Data = "" }
        } elseif ($s.StartsWith("Entry:") -and $null -ne $cur) {
            $cur.Entry = [int]$s.Substring(6).Trim()
        } elseif ($s.StartsWith("Data:") -and $null -ne $cur) {
            $cur.Data = $s.Substring(5).Trim()
        }
    }
    if ($null -ne $cur) { $nodes.Add($cur) }

    $state = @{ NextId = 10; Pos = 0 }

    function Parse-Node($node) {
        $entry = $node.Entry
        $data = $node.Data
        switch ($entry) {
            1 { return (ConvertFrom-OdinString $data) }
            3 {
                $iv = 0L
                if ([long]::TryParse($data, [ref]$iv)) { return $iv }
                return $data
            }
            4 {
                $dv = 0.0
                if ([double]::TryParse($data, [System.Globalization.NumberStyles]::Float, [System.Globalization.CultureInfo]::InvariantCulture, [ref]$dv)) { return $dv }
                return $data
            }
            5 { return ($data.ToLowerInvariant() -eq "true") }
            6 { return $null }
            7 {
                $typeStr = if ($data.Contains("|")) { $data.Split("|", 2)[1].Trim() } else { $data.Trim() }
                $obj = [ordered]@{ '$id' = $state.NextId++; '$type' = $typeStr }
                $isList = $false
                $values = $null
                while ($state.Pos -lt $nodes.Count) {
                    $child = $nodes[$state.Pos++]
                    if ($child.Entry -eq 8) { break }
                    if ($child.Entry -eq 12) {
                        $isList = $true
                        $values = [System.Collections.Generic.List[object]]::new()
                        while ($state.Pos -lt $nodes.Count) {
                            $item = $nodes[$state.Pos++]
                            if ($item.Entry -eq 13) { break }
                            $values.Add((Parse-Node $item))
                        }
                    } else {
                        $cname = if ($child.Name.Length -gt 0) { $child.Name } else { "_field_$($state.Pos)" }
                        $obj[$cname] = Parse-Node $child
                    }
                }
                if ($isList) { $obj['$values'] = $values }
                return $obj
            }
            12 {
                $values = [System.Collections.Generic.List[object]]::new()
                while ($state.Pos -lt $nodes.Count) {
                    $item = $nodes[$state.Pos++]
                    if ($item.Entry -eq 13) { break }
                    $values.Add((Parse-Node $item))
                }
                return $values
            }
            default { return $data }
        }
    }

    $payload = [ordered]@{}
    while ($state.Pos -lt $nodes.Count) {
        $n = $nodes[$state.Pos++]
        if ($n.Entry -eq 8 -or $n.Entry -eq 13) { continue }
        $rname = if ($n.Name.Length -gt 0) { $n.Name } else { "_root_$($state.Pos)" }
        $payload[$rname] = Parse-Node $n
    }

    $rootType = if ($payload.Contains("BuffConfig")) {
        "ET.Client.BuffScriptableObject, ET.ModelView"
    } elseif ($payload.Contains("SpellConfig")) {
        "ET.Client.SpellScriptableObject, ET.ModelView"
    } else {
        "XEngine.Runtime.ScriptableObject, XEngine.Runtime"
    }

    $doc = [ordered]@{ '$id' = 1; '$type' = $rootType; 'Name' = $assetName }
    foreach ($k in $payload.Keys) { $doc[$k] = $payload[$k] }

    $dstDir = Split-Path -Parent $dstPath
    if (-not (Test-Path $dstDir)) { New-Item -ItemType Directory -Path $dstDir -Force | Out-Null }
    $json = $doc | ConvertTo-Json -Depth 64
    [System.IO.File]::WriteAllText($dstPath, $json + "`n", [System.Text.UTF8Encoding]::new($false))
    return $true
}

$count = 0
Get-ChildItem -LiteralPath $SrcRoot -Recurse -Filter "*.asset" | Sort-Object FullName | ForEach-Object {
    $rel = $_.FullName.Substring($SrcRoot.Length).TrimStart('\', '/')
    $dst = Join-Path $DstRoot $rel
    if (Convert-OdinFile $_.FullName $dst) { $count++ }
}
Write-Host "Converted $count Odin YAML BT .asset files -> XEngine Echo .asset"
