param(
    [string]$TokensPath = (Join-Path $PSScriptRoot '..\..\dreamnight-design\tokens.css'),
    [string]$SourcePath = (Join-Path $PSScriptRoot '..\Assets\Scripts\UI\DndlTokens.cs')
)

# Verifies the C# token constants against the fixed-layer tokens.css. DNDL 3.0
# keeps type, space, geometry, control and motion values in CSS custom
# properties; tokens.json only supplies the revision stamp. Every mismatch is
# printed individually so a re-pin failure names the drifted role.

$ErrorActionPreference = 'Stop'

foreach ($path in @($TokensPath, $SourcePath)) {
    if (-not (Test-Path -LiteralPath $path)) {
        Write-Host "TOKEN CHECK FAIL: missing $path"
        exit 1
    }
}

$css = Get-Content -LiteralPath $TokensPath -Raw -Encoding UTF8
$css = [regex]::Replace($css, '/\*[\s\S]*?\*/', '')
$source = Get-Content -LiteralPath $SourcePath -Raw -Encoding UTF8
$normalized = [regex]::Replace($source, '\s+', ' ')
$failures = New-Object System.Collections.Generic.List[string]

function Get-CssBlock {
    param([string]$Pattern)
    $match = [regex]::Match($css, $Pattern + '\s*\{(?<body>[^}]*)\}')
    if (-not $match.Success) { return $null }
    return $match.Groups['body'].Value
}

function Get-CssVars {
    param([string]$Body)
    $vars = @{}
    foreach ($match in [regex]::Matches($Body, '--d3-([a-z0-9-]+)\s*:\s*([^;]+);')) {
        $vars[$match.Groups[1].Value] = $match.Groups[2].Value.Trim()
    }
    return $vars
}

function Get-ClassBody {
    param([string]$Name)
    $marker = 'public static class ' + $Name + ' {'
    $start = $normalized.IndexOf($marker)
    if ($start -lt 0) { return $null }
    $depth = 0
    for ($i = $start + $marker.Length - 1; $i -lt $normalized.Length; $i++) {
        $char = $normalized[$i]
        if ($char -eq '{') { $depth++ }
        elseif ($char -eq '}') {
            $depth--
            if ($depth -eq 0) { return $normalized.Substring($start, $i - $start + 1) }
        }
    }
    return $null
}

function ConvertTo-PascalCase {
    param([string]$Name)
    $parts = @($Name -split '-')
    $result = foreach ($part in $parts) {
        if ($part.Length -eq 0) { continue }
        $part.Substring(0, 1).ToUpperInvariant() + $part.Substring(1)
    }
    return ($result -join '')
}

function ConvertTo-Px {
    param([string]$Value)
    if ($Value -match '^(-?[0-9.]+)rem$') { return [int][math]::Round([double]$Matches[1] * 16) }
    if ($Value -match '^(-?[0-9.]+)px$') { return [int][math]::Round([double]$Matches[1]) }
    throw "Unsupported length value: $Value"
}

function Format-Float {
    param([double]$Value)
    return $Value.ToString('0.###', [System.Globalization.CultureInfo]::InvariantCulture) + 'f'
}

$paperBody = Get-CssBlock ':root'
$terminalBody = Get-CssBlock '\[data-theme="terminal"\]'
if ($null -eq $paperBody) { $failures.Add('tokens.css: :root block missing'); $paperBody = '' }
if ($null -eq $terminalBody) { $failures.Add('tokens.css: [data-theme="terminal"] block missing'); $terminalBody = '' }
$paper = Get-CssVars $paperBody
$terminal = Get-CssVars $terminalBody

$colorRoles = @(
    'canvas', 'surface', 'surface-raised', 'surface-sunken',
    'ink', 'ink-2', 'ink-3',
    'line', 'line-strong', 'line-soft',
    'signal', 'signal-ink', 'brand',
    'success', 'warning', 'danger', 'info', 'focus',
    'on-ink', 'on-signal'
)

function Test-ColorClass {
    param([string]$Theme, [hashtable]$Vars, [bool]$WithAccents)
    $body = Get-ClassBody $Theme
    if ($null -eq $body) {
        $failures.Add("Palette.$Theme class missing")
        return
    }
    foreach ($role in $colorRoles) {
        if (-not $Vars.ContainsKey($role)) {
            $failures.Add("tokens.css: --d3-$role missing in $Theme")
            continue
        }
        $prop = ConvertTo-PascalCase $role
        $expected = 'public static readonly Color ' + $prop + ' = Hex("' + $Vars[$role].ToLowerInvariant() + '");'
        if ($body.IndexOf($expected) -lt 0) {
            $failures.Add("Palette.$Theme.$prop expected: $expected")
        }
    }
    if (-not $WithAccents) { return }
    for ($i = 1; $i -le 8; $i++) {
        $role = 'accent-' + $i
        $prop = 'Accent' + $i
        if (-not $Vars.ContainsKey($role)) {
            $failures.Add("tokens.css: --d3-$role missing in $Theme")
            continue
        }
        $expected = 'public static readonly Color ' + $prop + ' = Hex("' + $Vars[$role].ToLowerInvariant() + '");'
        if ($body.IndexOf($expected) -lt 0) {
            $failures.Add("Palette.$Theme.$prop expected: $expected")
        }
    }
}

Test-ColorClass -Theme 'Paper' -Vars $paper -WithAccents $false
Test-ColorClass -Theme 'Terminal' -Vars $terminal -WithAccents $true

$systemMap = @(
    @('Bg', 'Canvas'),
    @('Surface', 'Surface'),
    @('Surface2', 'SurfaceRaised'),
    @('Ink', 'Ink'),
    @('Muted', 'Ink3'),
    @('Line', 'Line'),
    @('LineStrong', 'LineStrong'),
    @('Primary', 'Signal'),
    @('OnPrimary', 'OnSignal'),
    @('Secondary', 'Danger'),
    @('Success', 'Success'),
    @('Warning', 'Warning'),
    @('Danger', 'Danger'),
    @('Focus', 'Focus')
)

$systemBody = Get-ClassBody 'System'
if ($null -eq $systemBody) {
    $failures.Add('System class missing')
} else {
    foreach ($pair in $systemMap) {
        $expected = 'public static readonly Color ' + $pair[0] + ' = Palette.Terminal.' + $pair[1] + ';'
        if ($systemBody.IndexOf($expected) -lt 0) {
            $failures.Add("System.$($pair[0]) expected: $expected")
        }
    }
}

$contentBody = Get-ClassBody 'Content'
if ($null -eq $contentBody) {
    $failures.Add('Content class missing')
} else {
    $entries = @([regex]::Matches($contentBody, 'Palette\.Terminal\.(Accent[1-8])') | ForEach-Object { $_.Groups[1].Value })
    $expectedEntries = @('Accent1', 'Accent2', 'Accent3', 'Accent4', 'Accent5')
    if (($entries -join ',') -ne ($expectedEntries -join ',')) {
        $failures.Add('Content.Entries expected: ' + ($expectedEntries -join ', ') + '; actual: ' + ($entries -join ', '))
    }
}

$typeMap = @(
    @('Display', 'fs-5xl'),
    @('Title', 'fs-4xl'),
    @('Section', 'fs-3xl'),
    @('Heading', 'fs-2xl'),
    @('Body', 'fs-base'),
    @('Label', 'fs-xs'),
    @('Meta', 'fs-2xs')
)

$typeBody = Get-ClassBody 'Type'
if ($null -eq $typeBody) { $failures.Add('Type class missing') }
foreach ($pair in $typeMap) {
    if (-not $paper.ContainsKey($pair[1])) { $failures.Add("tokens.css: --d3-$($pair[1]) missing"); continue }
    $expected = 'public const int ' + $pair[0] + ' = ' + (ConvertTo-Px $paper[$pair[1]]) + ';'
    if ($null -eq $typeBody -or $typeBody.IndexOf($expected) -lt 0) {
        $failures.Add("Type.$($pair[0]) expected: $expected")
    }
}

$spaceMap = @(
    @('Unit', 'space-1'),
    @('Xs', 'space-1'),
    @('Sm', 'space-2'),
    @('Md', 'space-3'),
    @('Lg', 'space-4'),
    @('Xl', 'space-5'),
    @('Xxl', 'space-6'),
    @('Xxxl', 'space-7'),
    @('Huge', 'space-8')
)

$spaceBody = Get-ClassBody 'Space'
if ($null -eq $spaceBody) { $failures.Add('Space class missing') }
foreach ($pair in $spaceMap) {
    if (-not $paper.ContainsKey($pair[1])) { $failures.Add("tokens.css: --d3-$($pair[1]) missing"); continue }
    $expected = 'public const int ' + $pair[0] + ' = ' + (ConvertTo-Px $paper[$pair[1]]) + ';'
    if ($null -eq $spaceBody -or $spaceBody.IndexOf($expected) -lt 0) {
        $failures.Add("Space.$($pair[0]) expected: $expected")
    }
}

$shapeMap = @(
    @('Sharp', 'radius'),
    @('Edge', 'border'),
    @('EdgeStrong', 'border-strong'),
    @('EdgeSignal', 'border-signal'),
    @('CutSm', 'cut-sm'),
    @('CutMd', 'cut-md'),
    @('CutLg', 'cut-lg'),
    @('CutXl', 'cut-xl')
)

$shapeBody = Get-ClassBody 'Shape'
if ($null -eq $shapeBody) { $failures.Add('Shape class missing') }
foreach ($pair in $shapeMap) {
    if (-not $paper.ContainsKey($pair[1])) { $failures.Add("tokens.css: --d3-$($pair[1]) missing"); continue }
    $expected = 'public const float ' + $pair[0] + ' = ' + (Format-Float ([double](ConvertTo-Px $paper[$pair[1]]))) + ';'
    if ($null -eq $shapeBody -or $shapeBody.IndexOf($expected) -lt 0) {
        $failures.Add("Shape.$($pair[0]) expected: $expected")
    }
}

$controlMap = @(
    @('Xs', 'control-xs'),
    @('Sm', 'control-sm'),
    @('Md', 'control-md'),
    @('Lg', 'control-lg'),
    @('Pad', 'control-pad'),
    @('IconSm', 'icon-sm'),
    @('IconMd', 'icon-md'),
    @('IconLg', 'icon-lg'),
    @('TargetMin', 'target-min')
)

$controlBody = Get-ClassBody 'Control'
if ($null -eq $controlBody) { $failures.Add('Control class missing') }
foreach ($pair in $controlMap) {
    if (-not $paper.ContainsKey($pair[1])) { $failures.Add("tokens.css: --d3-$($pair[1]) missing"); continue }
    $expected = 'public const int ' + $pair[0] + ' = ' + (ConvertTo-Px $paper[$pair[1]]) + ';'
    if ($null -eq $controlBody -or $controlBody.IndexOf($expected) -lt 0) {
        $failures.Add("Control.$($pair[0]) expected: $expected")
    }
}

$layoutMap = @(
    @('Container', 'container'),
    @('Rail', 'rail'),
    @('Topbar', 'topbar'),
    @('Gutter', 'gutter'),
    @('GutterLg', 'gutter-lg'),
    @('GridGap', 'grid-gap'),
    @('GridGapLg', 'grid-gap-lg')
)

$layoutBody = Get-ClassBody 'Layout'
if ($null -eq $layoutBody) { $failures.Add('Layout class missing') }
foreach ($pair in $layoutMap) {
    if (-not $paper.ContainsKey($pair[1])) { $failures.Add("tokens.css: --d3-$($pair[1]) missing"); continue }
    $expected = 'public const int ' + $pair[0] + ' = ' + (ConvertTo-Px $paper[$pair[1]]) + ';'
    if ($null -eq $layoutBody -or $layoutBody.IndexOf($expected) -lt 0) {
        $failures.Add("Layout.$($pair[0]) expected: $expected")
    }
}

$motionMap = @(
    @('Dur1', 'dur-1'),
    @('Dur2', 'dur-2'),
    @('Dur3', 'dur-3'),
    @('Dur4', 'dur-4'),
    @('Dur5', 'dur-5'),
    @('Stagger', 'stagger')
)

$motionBody = Get-ClassBody 'Motion'
if ($null -eq $motionBody) { $failures.Add('Motion class missing') }
foreach ($pair in $motionMap) {
    if (-not $paper.ContainsKey($pair[1])) { $failures.Add("tokens.css: --d3-$($pair[1]) missing"); continue }
    $value = $paper[$pair[1]]
    if ($value -notmatch '^([0-9.]+)ms$') { $failures.Add("tokens.css: --d3-$($pair[1]) is not a ms duration: $value"); continue }
    $seconds = [double]$Matches[1] / 1000
    $expected = 'public const float ' + $pair[0] + ' = ' + (Format-Float $seconds) + ';'
    if ($null -eq $motionBody -or $motionBody.IndexOf($expected) -lt 0) {
        $failures.Add("Motion.$($pair[0]) expected: $expected")
    }
}

$shadow = $terminal['shadow-1']
$shadowMatch = [regex]::Match($shadow, '^(?<x>-?[0-9.]+)(?:px)?\s+(?<y>-?[0-9.]+)(?:px)?\s+(?<blur>-?[0-9.]+)(?:px)?\s+rgba\(\s*(?<r>\d+)\s*,\s*(?<g>\d+)\s*,\s*(?<b>\d+)\s*,\s*(?<a>[0-9.]+)\s*\)$')
$elevationBody = Get-ClassBody 'Elevation'
if ($null -eq $elevationBody) {
    $failures.Add('Elevation class missing')
} elseif (-not $shadowMatch.Success) {
    $failures.Add("tokens.css: unparseable --d3-shadow-1: $shadow")
} elseif ([double]$shadowMatch.Groups['blur'].Value -ne 0) {
    $failures.Add('tokens.css: --d3-shadow-1 has a blur; UGUI cannot represent it')
} else {
    $r = [double]$shadowMatch.Groups['r'].Value / 255
    $g = [double]$shadowMatch.Groups['g'].Value / 255
    $b = [double]$shadowMatch.Groups['b'].Value / 255
    $a = [double]$shadowMatch.Groups['a'].Value
    $x = [double]$shadowMatch.Groups['x'].Value
    $y = -[double]$shadowMatch.Groups['y'].Value
    $expectedShadow = 'public static readonly Color Shadow = new Color(' + (Format-Float $r) + ', ' + (Format-Float $g) + ', ' + (Format-Float $b) + ', ' + (Format-Float $a) + ');'
    $expectedOffset = 'public static readonly Vector2 ShadowOffset = new Vector2(' + (Format-Float $x) + ', ' + (Format-Float $y) + ');'
    if ($elevationBody.IndexOf($expectedShadow) -lt 0) { $failures.Add("Elevation.Shadow expected: $expectedShadow") }
    if ($elevationBody.IndexOf($expectedOffset) -lt 0) { $failures.Add("Elevation.ShadowOffset expected: $expectedOffset") }
}

$metaPath = Join-Path (Split-Path -Parent $TokensPath) 'tokens.json'
if (Test-Path -LiteralPath $metaPath) {
    $metaDoc = Get-Content -LiteralPath $metaPath -Raw -Encoding UTF8 | ConvertFrom-Json
    $meta = $metaDoc.'$meta'
    if ($null -eq $meta) {
        $failures.Add('tokens.json: $meta missing')
    } else {
        $expectedVersion = 'public const string Version = "' + $meta.version + '";'
        if ($normalized.IndexOf($expectedVersion) -lt 0) {
            $failures.Add("Version expected: $expectedVersion")
        }
        if ($meta.source -ne 'tokens.css') {
            $failures.Add("tokens.json: source expected 'tokens.css', got '$($meta.source)'")
        }
    }
} else {
    $failures.Add("tokens.json missing next to tokens.css: $metaPath")
}

$expectedTheme = 'public const string Theme = "terminal";'
if ($normalized.IndexOf($expectedTheme) -lt 0) {
    $failures.Add("Theme expected: $expectedTheme")
}

if ($failures.Count -gt 0) {
    foreach ($failure in $failures) { Write-Host "TOKEN CHECK FAIL: $failure" }
    exit 1
}

Write-Host ("TOKEN CHECK PASS: {0} paper colours, {1} terminal colours, {2} system roles, 5 content entries, {3} type steps, {4} space steps, {5} geometry steps, {6} control steps, {7} layout steps, {8} motion steps, 2 elevation entries match tokens.css" -f $colorRoles.Count, $colorRoles.Count, $systemMap.Count, $typeMap.Count, $spaceMap.Count, $shapeMap.Count, $controlMap.Count, $layoutMap.Count, $motionMap.Count)
exit 0
