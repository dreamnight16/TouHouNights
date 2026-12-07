param(
    [string]$TokensPath = (Join-Path $PSScriptRoot '..\..\dreamnight-design\tokens.json'),
    [string]$SourcePath = (Join-Path $PSScriptRoot '..\Assets\Scripts\UI\DndlTokens.cs')
)

$ErrorActionPreference = 'Stop'

foreach ($path in @($TokensPath, $SourcePath)) {
    if (-not (Test-Path -LiteralPath $path)) {
        Write-Host "TOKEN CHECK FAIL: missing $path"
        exit 1
    }
}

$tokens = Get-Content -LiteralPath $TokensPath -Raw -Encoding UTF8 | ConvertFrom-Json
$source = Get-Content -LiteralPath $SourcePath -Raw -Encoding UTF8
$normalized = [regex]::Replace($source, '\s+', ' ')
$failures = New-Object System.Collections.Generic.List[string]

function ConvertTo-PascalCase {
    param([string]$Name)
    $parts = @($Name -split '-')
    $result = foreach ($part in $parts) {
        if ($part.Length -eq 0) { continue }
        $part.Substring(0, 1).ToUpperInvariant() + $part.Substring(1)
    }
    return ($result -join '')
}

function ConvertTo-TokenExpression {
    param([string]$Value)
    if ($Value -match '^var\(--ref-([a-z0-9-]+)\)$') {
        return 'Reference.' + (ConvertTo-PascalCase $Matches[1])
    }
    if ($Value -match '^#[0-9A-Fa-f]{6}$') {
        return 'Hex("' + $Value + '")'
    }
    if ($Value -match '^rgba\((\d+),(\d+),(\d+),\.(\d+)\)$') {
        return "Rgba($($Matches[1]), $($Matches[2]), $($Matches[3]), 0.$($Matches[4])f)"
    }
    throw "Unsupported token value: $Value"
}

foreach ($property in $tokens.reference.PSObject.Properties) {
    $name = $property.Name
    $prop = ConvertTo-PascalCase $name
    $expected = 'public static readonly Color ' + $prop + ' = Hex("' + $property.Value + '");'
    if (-not $normalized.Contains($expected)) {
        $failures.Add("reference.$name -> $prop expected: $expected")
    }
}

foreach ($property in $tokens.system.PSObject.Properties) {
    $name = $property.Name
    if ($name -eq 'content') { continue }
    $prop = ConvertTo-PascalCase $name
    $expr = ConvertTo-TokenExpression $property.Value
    $expected = 'public static readonly Color ' + $prop + ' = ' + $expr + ';'
    if (-not $normalized.Contains($expected)) {
        $failures.Add("system.$name -> $prop expected: $expected")
    }
}

$contentMatch = [regex]::Match($source, 'public static readonly Color\[\] Content =\s*\{(?<body>[\s\S]*?)\};')
if (-not $contentMatch.Success) {
    $failures.Add('system.content: Content array missing')
} else {
    $actual = @([regex]::Matches($contentMatch.Groups['body'].Value, 'Reference\.[A-Za-z]+') | ForEach-Object { $_.Value })
    $expected = @($tokens.system.content | ForEach-Object { ConvertTo-TokenExpression $_ })
    if (($actual -join ',') -ne ($expected -join ',')) {
        $failures.Add('system.content expected: ' + ($expected -join ', ') + '; actual: ' + ($actual -join ', '))
    }
}

if ($failures.Count -gt 0) {
    foreach ($failure in $failures) { Write-Host "TOKEN CHECK FAIL: $failure" }
    exit 1
}

Write-Host "TOKEN CHECK PASS: 20 reference colours, 14 system roles, 5 content entries match $TokensPath"
exit 0
