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
$out = 'Nostalgia_EM3_V1.6.5_Alpha.zip'
$total = 138018507
$hash = '390A4DE3C994E5E0193554F6267F38925135C94B3F0B1F65A2366C8C01CA281B'
$parts = @(
    @('Nostalgia_EM3_V1.6.5_Alpha.zip.part01of07', 20971520, 'F04D3FC8086E502158FAF24A9A788F885A1A29E2F12CC06DD643B6CF7DF2BF26'),
    @('Nostalgia_EM3_V1.6.5_Alpha.zip.part02of07', 20971520, '48DCA5EEB5896AEAC3B0436B4727378302BC8FAE47718DF3492189EAFE466AB3'),
    @('Nostalgia_EM3_V1.6.5_Alpha.zip.part03of07', 20971520, '950AF711570D8DCFAE02373AE9D681A06618DCAE51FB62FCE6E4D2107061D5CF'),
    @('Nostalgia_EM3_V1.6.5_Alpha.zip.part04of07', 20971520, 'F4CBB48012DABD42860FA3CA5A6615E212B09BA43D63F435969EAC57B1CFCD63'),
    @('Nostalgia_EM3_V1.6.5_Alpha.zip.part05of07', 20971520, '6215136527252592785F938357C0537A63DFF0562CA0EC6DF8D0068AF5D87EC6'),
    @('Nostalgia_EM3_V1.6.5_Alpha.zip.part06of07', 20971520, '16B1814D64FD227FD8423B72A262435F859318868C840C5F68A376C79A4A8D7A'),
    @('Nostalgia_EM3_V1.6.5_Alpha.zip.part07of07', 12189387, 'EC8BC515A234B1668BBA7AEF2DF7529257B1387D7E05B7F450F51945AE6353CA')
)
Write-Host (T '\u6b63\u5728\u68c0\u67e5 7 \u4efd\u6587\u4ef6\u2026\u2026')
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
