<# : cmd part (for PowerShell this line opens a comment)
@echo off
cd /d "%~dp0"
set "OC_DIR=%~dp0"
powershell -NoProfile -ExecutionPolicy Bypass -Command "iex ((Get-Content -LiteralPath '%~f0' -Encoding UTF8) -join [char]10)"
exit /b
#>
$ErrorActionPreference = 'Stop'
function T([string]$s) { return [regex]::Unescape($s) }
$dir = $env:OC_DIR.TrimEnd('\')
$name = 'Nostalgia_EM3_Upgrade_v1.66.12.zip'
$total = 10785057
$hash = 'F5224DB0CE5E2A1187D1485AB51712991BB7CEE0BF2CF10CE8FA5B1D2C779814'
$parts = @(
    @('Nostalgia_EM3_Upgrade_v1.66.12.zip.part01of02', 7864320, '8FD8F39241287DBFA6644D6C95D470E9B14B8043CBB646C0D5EAC04AAA56300B'),
    @('Nostalgia_EM3_Upgrade_v1.66.12.zip.part02of02', 2920737, '46E130253D1E9826AA61BA0F47156B99B47757E4F1B882035ACC58059104D64A')
)
function Pause1 { Write-Host ''; Write-Host (T '\u6309\u4efb\u610f\u952e\u5173\u95ed\u2026\u2026'); if (-not $env:OC_NOPAUSE) { [void][System.Console]::ReadKey($true) } }
Write-Host (T '=== Nostalgia_EM3 \u4e00\u952e\u5347\u7ea7 1.66.12 ===')
if (Get-Process -Name 'Em4' -ErrorAction SilentlyContinue) { Write-Host (T '\u6e38\u620f\u6b63\u5f00\u7740\uff0c\u8bf7\u5148\u9000\u51fa\u6e38\u620f\uff0c\u518d\u53cc\u51fb\u4e00\u6b21\u3002'); Pause1; exit 1 }
$drive = [System.IO.Path]::GetPathRoot($dir)
if ($env:OC_ROOT) { $drive = $env:OC_ROOT }
# 1. find the parts (next to this file, else anywhere on the same drive)
$pdir = $dir
if (-not (Test-Path -LiteralPath (Join-Path $pdir $parts[0][0]))) {
    Write-Host ((T '\u5728 ') + $drive + (T ' \u76d8\u91cc\u627e\u5206\u5377\u2026\u2026\uff08\u53ef\u80fd\u8981\u4e00\u4e24\u5206\u949f\uff09'))
    $hit = Get-ChildItem -LiteralPath $drive -Recurse -File -Filter $parts[0][0] -ErrorAction SilentlyContinue | Select-Object -First 1
    if ($hit) { $pdir = $hit.DirectoryName }
}
$bad = @()
foreach ($p in $parts) {
    $f = Join-Path $pdir $p[0]
    if (-not (Test-Path -LiteralPath $f)) { $bad += ((T '\u7f3a\u8fd9\u4e00\u4efd\uff1a') + $p[0]); continue }
    if ((Get-Item -LiteralPath $f).Length -ne $p[1] -or (Get-FileHash -LiteralPath $f -Algorithm SHA256).Hash -ne $p[2]) { $bad += ((T '\u8fd9\u4e00\u4efd\u574f\u4e86\uff0c\u8bf7\u91cd\u65b0\u4e0b\u8f7d\uff1a') + $p[0]) }
}
if ($bad.Count -gt 0) { foreach ($b in $bad) { Write-Host ('   ' + $b) }; Write-Host ((T '\u628a\u5206\u5377\u653e\u5230\u548c\u8fd9\u4e2a\u6587\u4ef6\u540c\u4e00\u4e2a ') + $drive + (T ' \u76d8\u91cc\uff0c\u518d\u53cc\u51fb\u4e00\u6b21\u3002')); Pause1; exit 1 }
Write-Host (T '\u5206\u5377\u68c0\u67e5\u901a\u8fc7 \u221a')
# 2. find the installed Nostalgia_EM3 folder (has 3_Play_With_Watch.cmd)
$cands = @()
foreach ($c in @($dir, (Join-Path $dir 'Nostalgia_EM3'), (Split-Path -Parent $dir), (Join-Path (Split-Path -Parent $dir) 'Nostalgia_EM3'))) {
    if ($c -and (Test-Path -LiteralPath (Join-Path $c '3_Play_With_Watch.cmd'))) { $cands += (Get-Item -LiteralPath $c) }
}
if ($cands.Count -eq 0) {
    Write-Host ((T '\u5728 ') + $drive + (T ' \u76d8\u91cc\u627e Nostalgia_EM3 \u6587\u4ef6\u5939\u2026\u2026\uff08\u53ef\u80fd\u8981\u4e00\u4e24\u5206\u949f\uff09'))
    $cands = @(Get-ChildItem -LiteralPath $drive -Recurse -File -Filter '3_Play_With_Watch.cmd' -ErrorAction SilentlyContinue | ForEach-Object { $_.Directory })
}
if ($cands.Count -eq 0) { Write-Host ((T '\u5728 ') + $drive + (T ' \u76d8\u91cc\u6ca1\u627e\u5230 Nostalgia_EM3 \u6587\u4ef6\u5939\uff08\u91cc\u9762\u6709 3_Play_With_Watch.cmd \u7684\u90a3\u4e2a\uff09\u3002\u8bf7\u628a\u8fd9\u4e2a\u6587\u4ef6\u548c\u5206\u5377\u653e\u5230\u90a3\u4e2a\u76d8\u91cc\u3002')); Pause1; exit 1 }
$withCfg = @($cands | Where-Object { Test-Path -LiteralPath (Join-Path $_.FullName 'Nostalgia_EM3_watch_A.cfg') })
if ($withCfg.Count -gt 0) { $cands = $withCfg }
$target = ($cands | Sort-Object LastWriteTime -Descending | Select-Object -First 1).FullName
Write-Host ((T '\u627e\u5230\u6a21\u7ec4\u6587\u4ef6\u5939\uff1a') + $target)
# 3. join + unpack into a temp folder, copy over (overwrites older upgrade files)
$tmp = Join-Path $env:TEMP ('omc_up_' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $tmp -Force | Out-Null
$zip = Join-Path $tmp $name
$w = [System.IO.File]::Create($zip)
try { foreach ($p in $parts) { $r = [System.IO.File]::OpenRead((Join-Path $pdir $p[0])); try { $r.CopyTo($w) } finally { $r.Close() } } } finally { $w.Close() }
if ((Get-Item -LiteralPath $zip).Length -ne $total -or (Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash -ne $hash) { Write-Host (T '\u62fc\u8d77\u6765\u4e0d\u5bf9\uff0c\u8bf7\u628a\u5206\u5377\u5220\u6389\u91cd\u65b0\u4e0b\u8f7d\u3002'); Remove-Item -LiteralPath $tmp -Recurse -Force; Pause1; exit 1 }
Expand-Archive -LiteralPath $zip -DestinationPath $tmp -Force
Copy-Item -Path (Join-Path (Join-Path $tmp 'Nostalgia_EM3') '*') -Destination $target -Recurse -Force
Remove-Item -LiteralPath $tmp -Recurse -Force
Write-Host (T '\u5347\u7ea7\u6587\u4ef6\u5df2\u653e\u8fdb\u6a21\u7ec4\u6587\u4ef6\u5939 \u221a  \u5f00\u59cb\u5b89\u88c5\u2026\u2026')
Write-Host ''
# 4. run the upgrade (it keeps earlier patches and replaces old patch blocks)
$ps = (Get-Process -Id $PID).Path
$pr = Start-Process -FilePath $ps -ArgumentList @('-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', (Join-Path $target 'Nostalgia_Upgrade.ps1')) -Wait -NoNewWindow -PassThru
Write-Host ''
if ($pr.ExitCode -eq 0) { Write-Host (T '\u5168\u90e8\u5b8c\u6210 \u221a  \u73b0\u5728\u53cc\u51fb 3_Play_With_Watch \u5f00\u59cb\u73a9\u3002') } else { Write-Host ((T '\u6ca1\u88c5\u597d\u3002\u8bf7\u628a\u8fd9\u4e2a\u6587\u4ef6\u53d1\u7ed9 Claude\uff1a') + (Join-Path $target 'Nostalgia_Upgrade_log.txt')) }
Pause1
exit $pr.ExitCode
