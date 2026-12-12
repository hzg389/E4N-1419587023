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
$out = 'Nostalgia_EM3_v1.59b.zip'
$total = 50846261
$hash = '9EAFD2F2AE7CA3FCF56328E5D5859C0A358E186A25F422FD8064BE5603D9D42C'
$parts = @(
    @('Nostalgia_EM3_v1.59b.zip.part01of07', 7864320, '9B691E8035B45DED6DAC6E92D827FE136B7F327EE09E82ACFD89B6B99FD2C64E'),
    @('Nostalgia_EM3_v1.59b.zip.part02of07', 7864320, 'DCBA275B832DA292B421CB067B690939B0108D46D93840FE57125BB1A2AFADAD'),
    @('Nostalgia_EM3_v1.59b.zip.part03of07', 7864320, '5159FAEA9E5F46DE3C1FECEBD38367A3088CF08CAB5838F79DF4FADE72953BE6'),
    @('Nostalgia_EM3_v1.59b.zip.part04of07', 7864320, 'EB226C96483219CAD2DAF56094AC8009B610D7BB488369348AAAA7C4F3E19C3F'),
    @('Nostalgia_EM3_v1.59b.zip.part05of07', 7864320, 'D2D8C9A07A876591D66A9D87BC10D6F03FF6260D7816873FF50ABCE3BAEFB083'),
    @('Nostalgia_EM3_v1.59b.zip.part06of07', 7864320, '1A8A89E1FAB7BBE0AA8B3E87C23AF00B95056DD32FAF340C6F27D0B5F4B3BDAE'),
    @('Nostalgia_EM3_v1.59b.zip.part07of07', 3660341, '4399281B2989813D39F7C5740288637C3C1495F341C45F5F01570AA8A728186A')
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
