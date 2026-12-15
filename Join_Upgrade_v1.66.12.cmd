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
$out = 'Nostalgia_EM3_Upgrade_v1.66.12.zip'
$total = 10784863
$hash = '7F97E12EB6D2FCC5F0D493397248AA74257279456C5AD91A44A10C789D38DF80'
$parts = @(
    @('Nostalgia_EM3_Upgrade_v1.66.12.zip.part01of02', 7864320, 'A756811EBE779FE68F3106A334287F55CC88BA1FFF271863EF36FEB450E9D6E6'),
    @('Nostalgia_EM3_Upgrade_v1.66.12.zip.part02of02', 2920543, 'F08D2652AF456D62FD1002E110A469C4A6880E54F43B7CB59885F34A55339FF5')
)
Write-Host (T '\u6b63\u5728\u68c0\u67e5 2 \u4efd\u6587\u4ef6\u2026\u2026')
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
Expand-Archive -LiteralPath $target -DestinationPath $dir -Force
Remove-Item -LiteralPath $target -Force
Write-Host (T '\u5df2\u7ecf\u89e3\u538b\u597d\u4e86\u3002\u4e0b\u4e00\u6b65\uff1a\u53cc\u51fb Nostalgia_EM3 \u91cc\u7684 1_Install_PlanA\uff0c\u518d\u53cc\u51fb 5_Upgrade\u3002')
exit 0
