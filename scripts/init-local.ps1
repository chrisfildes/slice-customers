# Creates the git-ignored local settings. Run it after a clone, and again after a pull that adds settings.
#
#   1. .env from .env.example. Each <generate> value gets a new random value.
#      Names in .env.example that .env does not have yet are added; existing values are kept.
#   2. Every appsettings.<Environment>.local.json from its tracked appsettings.<Environment>.local.example.json,
#      with each ${NAME} replaced by the value of NAME in .env. An existing local file is kept.
$ErrorActionPreference = 'Stop'

$root = Resolve-Path (Join-Path $PSScriptRoot '..')
Push-Location $root
try {
    function New-LocalSecret {
        $bytes = [byte[]]::new(12)
        [System.Security.Cryptography.RandomNumberGenerator]::Fill($bytes)
        'Dev-' + [Convert]::ToHexString($bytes).ToLowerInvariant() + '-A1'
    }

    if (-not (Test-Path .env)) { New-Item .env -ItemType File | Out-Null }
    $existing = @{}
    foreach ($line in Get-Content .env) {
        if ($line -match '^([A-Za-z_][A-Za-z0-9_]*)=(.*)$') { $existing[$Matches[1]] = $Matches[2] }
    }

    foreach ($line in Get-Content .env.example) {
        if ($line -notmatch '^([A-Za-z_][A-Za-z0-9_]*)=(.*)$') { continue }
        $name = $Matches[1]; $value = $Matches[2]
        if ($existing.ContainsKey($name)) { continue }
        if ($value -eq '<generate>') { $value = New-LocalSecret }
        Add-Content .env "$name=$value"
        $existing[$name] = $value
        Write-Host "Added $name to .env"
    }

    $examples = Get-ChildItem src -Recurse -Filter 'appsettings.*.local.example.json' |
        Where-Object { $_.FullName -notmatch '[\\/](bin|obj)[\\/]' }

    foreach ($example in $examples) {
        $target = $example.FullName -replace '\.example\.json$', '.json'
        if (Test-Path $target) { Write-Host "Kept $target"; continue }
        $content = Get-Content $example.FullName -Raw
        $content = [regex]::Replace($content, '\$\{([A-Za-z_][A-Za-z0-9_]*)\}', { param($m) $existing[$m.Groups[1].Value] })
        Set-Content $target $content -NoNewline
        Write-Host "Created $target"
    }
}
finally {
    Pop-Location
}
