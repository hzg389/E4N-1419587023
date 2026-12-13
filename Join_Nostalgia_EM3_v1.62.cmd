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
$out = 'Nostalgia_EM3_v1.62.zip'
$total = 59102847
$hash = '522111C5BEFC0A816D1671AD09D8C4510EA78ACB44BB72B549790AAC08190A7A'
$parts = @(
    @('Nostalgia_EM3_v1.62.zip.part01of08', 7864320, '289AD25C9219AFA3A31C1CEBA9D866456D7E4CEAE650FF270D521BA711ED431E'),
    @('Nostalgia_EM3_v1.62.zip.part02of08', 7864320, 'E6F3A6366FF25B9B34A71589AD84EE63A5FD386D8F99AA585AAEEA9CE14109C9'),
    @('Nostalgia_EM3_v1.62.zip.part03of08', 7864320, '8FA5637E45D37F2FCDA7574AAA659952F6DEEB3ED5C430F4974D94EF125850EE'),
    @('Nostalgia_EM3_v1.62.zip.part04of08', 7864320, '0120A04A2216F09A9CFF6E9C04EF56CC5B8607FBCA64AC4A2E8452593A549F81'),
    @('Nostalgia_EM3_v1.62.zip.part05of08', 7864320, '6EA9A83A072E1D932BDF2856764EA353A27D523EEBC71836B17D207C39AC4405'),
    @('Nostalgia_EM3_v1.62.zip.part06of08', 7864320, '03E47A75037BD0E3F1E7C36561436EF1064575640C627DF3C5500982DB309F03'),
    @('Nostalgia_EM3_v1.62.zip.part07of08', 7864320, '46D13EF1BD83CDE971527BAAAB1D019ECAE684B1814C6CF97EB4E9460474AAAC'),
    @('Nostalgia_EM3_v1.62.zip.part08of08', 4052607, 'FAB38C6A55951489EAF153C56530EE6F3B4493FBFB9F267897322BB4E140B282')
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
