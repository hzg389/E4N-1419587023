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
$name = 'Nostalgia_EM3_Upgrade_v1.68.1.zip'
$total = 46391415
$hash = 'F8CE2749E9C0069B2F07E069534A1AB27E440EAF43A19CEE4DEBADC32742F3DC'
$parts = @(
    @('Nostalgia_EM3_Upgrade_v1.68.1.zip.part01of06', 7864320, 'F9C4D21511D824AC98C5CF18AD95CFD746235598633A158E89C1473576624CB7'),
    @('Nostalgia_EM3_Upgrade_v1.68.1.zip.part02of06', 7864320, 'FAFC76B2073CC6B6335E2C23004ED46FC9B6A322BB36D988B52E42D24E014507'),
    @('Nostalgia_EM3_Upgrade_v1.68.1.zip.part03of06', 7864320, 'DC72B5F1511732DE56B551CC4B28A963E1A76252DB06C6A38585A7F11E4C1766'),
    @('Nostalgia_EM3_Upgrade_v1.68.1.zip.part04of06', 7864320, '21243C84BBDA44FF6CDFFAA5C5679E9F21F565C4D37E95A75B521B579D67FA0A'),
    @('Nostalgia_EM3_Upgrade_v1.68.1.zip.part05of06', 7864320, '41385F37FC3A8FE7781DF518BA693C053B69BEA67C72181C57D6F84EEBEB2F00'),
    @('Nostalgia_EM3_Upgrade_v1.68.1.zip.part06of06', 7069815, 'EF311D0D2D15B84BA13D24DD8F9B7D802045B768E80369BE0FC31424498F73A5')
)
function Pause1 { Write-Host ''; Write-Host (T '\u6309\u4efb\u610f\u952e\u5173\u95ed\u2026\u2026'); if (-not $env:OC_NOPAUSE) { [void][System.Console]::ReadKey($true) } }
Write-Host (T '=== Nostalgia_EM3 \u4e00\u952e\u5347\u7ea7 1.68.1 ===')
Write-Host (T '================ \u4f7f\u7528\u6307\u5357 ================')
Write-Host (T '1. \u8fd9\u4e2a\u5347\u7ea7\u5305\u4f1a\u81ea\u52a8\u505a\u4e09\u4ef6\u4e8b\uff1a\u88c5\u6587\u4ef6\u548c\u811a\u672c\u8865\u4e01 \u2192 \u8dd1\u4fee\u590d\u5668\uff08\u6570\u503c\u4fee\u6539\uff09\u2192 \u8bbe\u7f6e\u8f66\u7a97\uff08\u9ed8\u8ba4\u6df1\u8272\uff09\u3002')
Write-Host (T '2. \u88c5\u4e4b\u524d\uff1a\u5173\u6389\u6e38\u620f\u3002\u5168\u90e8\u5206\u5377\uff08part01 \u8d77\uff09\u548c\u8fd9\u4e2a cmd \u653e\u5728\u540c\u4e00\u4e2a\u76d8\u91cc\u5c31\u884c\uff0c\u4e0d\u7528\u89e3\u538b\u3002')
Write-Host (T '3. \u5b83\u5305\u542b\u4e4b\u524d\u6240\u6709\u5347\u7ea7\uff081.66.12\u30011.67.0\u3001\u8b66\u7b1b\u8865\u5145\u5305 1.67.1\uff09\u548c\u4fee\u590d\u5668\uff081.66.16\uff09\u3002\u88c5\u8fc7\u7684\u4e5f\u53ef\u4ee5\u76f4\u63a5\u88c5\uff1b\u65e7\u5347\u7ea7\u5305\u4ee5\u540e\u4e0d\u4f1a\u76d6\u6389\u5b83\u3002')
Write-Host (T '4. \u88c5\u5b8c\u8fdb\u6e38\u620f\u8981\u770b\u7684\uff1a')
Write-Host (T '   \u00b7 \u4e70\u8f66\u754c\u9762\u6551\u62a4\u8f66\u680f\u6700\u540e\u591a\u4e86 250-260 \u53f7\u65b0\u8f66\uff0811 \u79cd\u65b0\u6d82\u88c5\uff09\uff0c\u56fe\u6807\u6682\u65f6\u501f\u7528\u539f\u8f66\u7684\u3002')
Write-Host (T '   \u00b7 206 / 207 / 237 / 245 / 246 \u53f7\u8f66\u70b9 Change Variants \u53ef\u4ee5\u6362\u6d82\u88c5\u3002')
Write-Host (T '   \u00b7 173 / 174 / 175 / 190 / 206 / 207 / 237 / 245 / 246 \u53f7\u8f66\u6709\u8f66\u5185\u9970\u548c\u8f66\u91cc\u7684\u4eba\u3002')
Write-Host (T '   \u00b7 173 / 174 \u76d2\u5f0f\u8f66\u3001192 / 193 / 234 UAZ\u3001190 NAW \u7684\u8f6e\u5b50\u5df2\u5bf9\u51c6\u8f6e\u62f1\u3002')
Write-Host (T '   \u00b7 \u65b0\u8f66\uff1a251 \u9ad8\u9876 VAZ-2102\uff08\u5357\u65af\u62c9\u592b Sanitet\uff09\uff0c261-266 \u516d\u8f86\u897f\u5fb7\u4e61\u9547\u6551\u62a4\u8f66\uff08Unimog\u3001Opel Blitz\u3001Transit\u3001L 408\u3001LT 31\u3001208\uff09\u3002')
Write-Host (T '   \u00b7 NAW\u3001\u56db\u9a71\u6551\u62a4\u8f66\u548c\u897f\u5fb7\u8f66\u7684\u8b66\u7b1b\uff1a\u6bcf\u8f86\u8f66\u81ea\u5df1\u7684 2-3 \u79cd\uff0c\u6bcf\u6b21\u968f\u673a\u3002')
Write-Host (T '   \u00b7 \u7535\u8bdd\u53f7\u7801\u6309\u5e74\u4ee3\uff1a\u897f\u5fb7\u8f66\u5199\u533a\u53f7 + \u672c\u5730\u53f7\uff0c\u7f8e\u56fd ALS \u5199 7 \u4f4d\u53f7\uff0c\u82cf\u8054 03\u3001\u5357\u65af\u62c9\u592b 94 \u662f\u5f53\u65f6\u771f\u7684\u77ed\u53f7\u3002')
Write-Host (T '   \u00b7 \u82f1\u6587\u7b80\u4ecb\u5168\u90e8\u6362\u65b0\uff1b\u5355\u4f4d\u624b\u518c README_units.pdf \u653e\u5728 Nostalgia_EM3 \u6587\u4ef6\u5939\u91cc\u3002')
Write-Host (T '5. \u60f3\u770b\u8f66\u91cc\u7684\u4eba\uff1a\u53cc\u51fb 7_Glass_Toggle\uff08\u534a\u900f\u660e\u8f66\u7a97\uff09\uff0c\u518d\u53cc\u51fb\u6362\u56de\u6df1\u8272\u3002\u5207\u6362\u540e\u91cd\u5f00\u6e38\u620f\u3002')
Write-Host (T '6. \u51fa\u95ee\u9898\uff1a\u628a Nostalgia_Upgrade_log.txt\u3001fixer\\Nostalgia_Fix_log.txt\u3001Nostalgia_Glass_log.txt \u548c\u6e38\u620f\u7684 logfile.txt \u53d1\u7ed9 Claude\u3002')
Write-Host (T '7. \u60f3\u9000\u56de\uff1a2_Uninstall \u540e\u91cd\u65b0 1_Install_PlanA\uff08\u5b58\u6863\u4f1a\u81ea\u52a8\u5907\u4efd\u548c\u6062\u590d\uff09\u3002')
Write-Host (T '==========================================')
Write-Host (T '\u5236\u4f5c\u65f6\u95f4\uff1a2026-12-15 16:39:01\uff08\u5317\u4eac\u65f6\u95f4\uff09')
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
# 4. run the upgrade (it keeps earlier patches and replaces old patch blocks), then the bundled fixer (list steps only),
#    then the window glass (default dark, keeps a choice made earlier with 7_Glass_Toggle)
$ps = (Get-Process -Id $PID).Path
$pr = Start-Process -FilePath $ps -ArgumentList @('-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', (Join-Path $target 'Nostalgia_Upgrade.ps1')) -Wait -NoNewWindow -PassThru
$code = $pr.ExitCode
if ($code -eq 0 -and (Test-Path -LiteralPath (Join-Path (Join-Path $target 'fixer') 'Nostalgia_Fix.ps1'))) {
    Write-Host ''
    $pf = Start-Process -FilePath $ps -ArgumentList @('-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', (Join-Path (Join-Path $target 'fixer') 'Nostalgia_Fix.ps1')) -Wait -NoNewWindow -PassThru
    if ($pf.ExitCode -ne 0) { $code = 2 }
}
if ($code -eq 0) {
    Write-Host ''
    $pg = Start-Process -FilePath $ps -ArgumentList @('-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', (Join-Path $target 'Nostalgia_Glass.ps1'), '-Init') -Wait -NoNewWindow -PassThru
    if ($pg.ExitCode -ne 0) { $code = 3 }
}
Write-Host ''
if ($code -eq 0) { Write-Host (T '\u5168\u90e8\u5b8c\u6210 \u221a  \u73b0\u5728\u53cc\u51fb 3_Play_With_Watch \u5f00\u59cb\u73a9\u3002\u60f3\u770b\u8f66\u91cc\u7684\u4eba\uff1a\u53cc\u51fb 7_Glass_Toggle\uff08\u5207\u6362\u534a\u900f\u660e\u8f66\u7a97\uff09\u3002') } else { Write-Host ((T '\u6ca1\u88c5\u597d\u3002\u8bf7\u628a\u8fd9\u51e0\u4e2a\u65e5\u5fd7\u53d1\u7ed9 Claude\uff1a') + (Join-Path $target 'Nostalgia_Upgrade_log.txt') + ' / fixer\Nostalgia_Fix_log.txt / Nostalgia_Glass_log.txt') }
Pause1
exit $code
