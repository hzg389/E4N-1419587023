<# : cmd part (for PowerShell this line opens a comment)
@echo off
cd /d "%~dp0"
set "JOIN_DIR=%~dp0"
powershell -NoProfile -ExecutionPolicy Bypass -Command "iex ((Get-Content -LiteralPath '%~f0' -Encoding UTF8) -join [char]10)"
echo.
pause
exit /b
#>

$ErrorActionPreference = 'Stop'
function T([string]$s) { return [regex]::Unescape($s) }
$dir = $env:JOIN_DIR
$out = 'Nostalgia_EM3_v1.64.zip'
$total = 69425317
$hash = '50B7D99099E28FC57FA4B2128E8033E0D3A6B01D4B7D549CA5457B9CA6EBCD7E'
$parts = @(
    @('Nostalgia_EM3_v1.64.zip.part01of09', 7864320, 'F231CE9015BE57E660F67FFB2966155076270181C09790C79A7BD63AAE954C2A'),
    @('Nostalgia_EM3_v1.64.zip.part02of09', 7864320, '979D07FAD71E7DD0738A20E02265F281C80DBE4843301EAFCEFCADF46E4F3CED'),
    @('Nostalgia_EM3_v1.64.zip.part03of09', 7864320, 'A0F3E4CF39A591A520412805E40E859C44D0ACB004156B65F23F48146E3483C2'),
    @('Nostalgia_EM3_v1.64.zip.part04of09', 7864320, 'F93D6C6D543E189BED5E224A38B744B415FC98BD670E7D894F0D83F620D42A54'),
    @('Nostalgia_EM3_v1.64.zip.part05of09', 7864320, 'B3276757C7A4349C7178DB19A8AC5CDFFF7A2F5CAD1AB8A7672B054DA84CC5A5'),
    @('Nostalgia_EM3_v1.64.zip.part06of09', 7864320, 'CC9E69EAA78BD33B645984A4C439233AF89037265D536DB387C478FA606A941E'),
    @('Nostalgia_EM3_v1.64.zip.part07of09', 7864320, 'ED3434D330C9CEDEDA43BE9CBB28993EB764524E2FBF7EB260ACFEF0CD69F3F4'),
    @('Nostalgia_EM3_v1.64.zip.part08of09', 7864320, '70CD8CF4C48362820FB2FF23FD3AB357F6E594CFE7FBAC027B22D71F7CFFED36'),
    @('Nostalgia_EM3_v1.64.zip.part09of09', 6510757, 'BE576383ECBF612BA6B1B472D4B0A0CF252C1A6CBF01A7747A76885EBE068655')
)
Write-Host (T '\u6b63\u5728\u68c0\u67e5 9 \u4efd\u6587\u4ef6\u2026\u2026')
$bad = @()
foreach ($p in $parts) {
    $f = Join-Path $dir $p[0]
    if (-not (Test-Path -LiteralPath $f)) { $bad += ((T '\u7f3a\u8fd9\u4e00\u4efd\uff08\u8bf7\u4e0b\u8f7d\u5230\u8fd9\u4e2a\u6587\u4ef6\u5939\uff09\uff1a') + $p[0]); continue }
    if ((Get-Item -LiteralPath $f).Length -ne $p[1] -or (Get-FileHash -LiteralPath $f -Algorithm SHA256).Hash -ne $p[2]) { $bad += ((T '\u8fd9\u4e00\u4efd\u574f\u4e86\uff08\u8bf7\u5220\u6389\u540e\u91cd\u65b0\u4e0b\u8f7d\uff09\uff1a') + $p[0]) }
}
if ($bad.Count -gt 0) {
    foreach ($b in $bad) { Write-Host ('   ' + $b) }
    Write-Host (T '\u5f04\u597d\u4e0a\u9762\u8fd9\u51e0\u4efd\u540e\uff0c\u518d\u53cc\u51fb\u4e00\u6b21\u8fd9\u4e2a\u6587\u4ef6\u3002')
    exit 1
}
$target = Join-Path $dir $out
$w = [System.IO.File]::Create($target)
try { foreach ($p in $parts) { $r = [System.IO.File]::OpenRead((Join-Path $dir $p[0])); try { $r.CopyTo($w) } finally { $r.Close() } } } finally { $w.Close() }
if ((Get-Item -LiteralPath $target).Length -ne $total -or (Get-FileHash -LiteralPath $target -Algorithm SHA256).Hash -ne $hash) {
    Remove-Item -LiteralPath $target -Force
    Write-Host (T '\u62fc\u8d77\u6765\u4e0d\u5bf9\uff0c\u8bf7\u628a\u6240\u6709\u5206\u4efd\u5220\u6389\u91cd\u65b0\u4e0b\u8f7d\u3002')
    exit 1
}
Write-Host ((T '\u62fc\u597d\u4e86\uff1a') + $out)
Write-Host (T '\u73b0\u5728\u53ef\u4ee5\u89e3\u538b\u5b83\u4e86\u3002\u90a3\u4e9b .part \u6587\u4ef6\u53ef\u4ee5\u5220\u6389\u3002')
exit 0
