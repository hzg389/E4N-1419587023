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
$out = 'Nostalgia_EM3_v1.61.zip'
$total = 59111085
$hash = '7E99B1C207FAC99BDCC98FC2C93EF8C453FBD21DA1A303CDE73AE71F3C3D694C'
$parts = @(
    @('Nostalgia_EM3_v1.61.zip.part01of08', 7864320, '22B0A9CFD61B600CB54153F40511CB016C4B0652EA86268B0FEBD63328DCA988'),
    @('Nostalgia_EM3_v1.61.zip.part02of08', 7864320, 'C1D06CDAD80A12DD4BC767AB83E7061C4C06A1AF972079A5F3F2F5FEEF581470'),
    @('Nostalgia_EM3_v1.61.zip.part03of08', 7864320, '08254BFDA0EE3152C067047D19D92F6BC3151F38226CCBE7EB6F7E3259C5B1A5'),
    @('Nostalgia_EM3_v1.61.zip.part04of08', 7864320, '58F23AB3E23B355C8906418C7497F045AA0C7A4FB37070D3DEED5D4EC94EA1C4'),
    @('Nostalgia_EM3_v1.61.zip.part05of08', 7864320, 'F9E615D90E3D683EB0F9EF8C90411A3A0E53D7B5168CF189502D388211ABCACD'),
    @('Nostalgia_EM3_v1.61.zip.part06of08', 7864320, '7D7E722C8A2CE0DF53DEE49A6E37E4604D23E44BD0EB522EDBD61EE63EC1F595'),
    @('Nostalgia_EM3_v1.61.zip.part07of08', 7864320, 'A6632DA8E9E49F1A45ED572A78338915AC94FB363C4077AF703300D196A5FFDA'),
    @('Nostalgia_EM3_v1.61.zip.part08of08', 4060845, 'EFD641354DFAF14D7A55A28187AAF8AC9486325BB4231F42945CB4B79A0CEA44')
)
Write-Host (T '\u6b63\u5728\u68c0\u67e5 8 \u4efd\u6587\u4ef6\u2026\u2026')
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
