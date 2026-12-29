# 用一张图片生成 SkyImage 的天空配色，写进 sky_config.ini
# 用法（PowerShell）：
#   .\make_sky_colors.ps1 -Image "C:\图片\sky.jpg"
# 生成完直接进游戏（已在游戏里就按两次 F8：关一次、开一次）

param(
    [Parameter(Mandatory = $true)][string]$Image,
    [string]$IniPath = "D:\Windows-patched\Windows\MetroScenes\Binaries\Win64\ue4ss\Mods\SkyImage\sky_config.ini"
)

Add-Type -AssemblyName System.Drawing
if (-not (Test-Path -LiteralPath $Image)) { throw "找不到图片: $Image" }

$img = [System.Drawing.Image]::FromFile((Resolve-Path -LiteralPath $Image))
$bmp = New-Object System.Drawing.Bitmap($img)
$w = $bmp.Width; $h = $bmp.Height

function Get-BandAvg([int]$y0, [int]$y1) {
    $sr = 0; $sg = 0; $sb = 0; $n = 0
    $stepY = [Math]::Max(1, [int]($h / 48))
    $stepX = [Math]::Max(1, [int]($w / 48))
    for ($y = $y0; $y -lt $y1; $y += $stepY) {
        for ($x = 0; $x -lt $w; $x += $stepX) {
            $p = $bmp.GetPixel($x, $y)
            $sr += $p.R; $sg += $p.G; $sb += $p.B; $n++
        }
    }
    [pscustomobject]@{ R = $sr / $n; G = $sg / $n; B = $sb / $n }
}

$top = Get-BandAvg 0 ([int]($h * 0.35))
$hor = Get-BandAvg ([int]($h * 0.35)) ([int]($h * 0.62))
$low = Get-BandAvg ([int]($h * 0.62)) $h

$rayR = [Math]::Round($top.R / 255 * 5.5, 2)
$rayG = [Math]::Round($top.G / 255 * 5.5, 2)
$rayB = [Math]::Round($top.B / 255 * 5.5, 2)
$mieR = [Math]::Round($hor.R / 255 * 2.2, 2)
$mieG = [Math]::Round($hor.G / 255 * 2.2, 2)
$mieB = [Math]::Round($hor.B / 255 * 2.2, 2)
$fogR = [Math]::Round($low.R / 255, 3)
$fogG = [Math]::Round($low.G / 255, 3)
$fogB = [Math]::Round($low.B / 255, 3)

$text = @"
# 由 make_sky_colors.ps1 依据图片自动生成
# 源图：$Image
enabled=1
rayleigh=$rayR,$rayG,$rayB
rayleigh_scale=0.55
mie=$mieR,$mieG,$mieB
mie_scale=1.1
absorption=0.02,0.03,0.08
absorption_scale=0.02
luminance=1.15
multiscatter=1.0
fog=$fogR,$fogG,$fogB
fog_on=1
"@

$dir = Split-Path -Parent $IniPath
if (-not (Test-Path -LiteralPath $dir)) { New-Item -ItemType Directory -Path $dir -Force | Out-Null }
[System.IO.File]::WriteAllText($IniPath, $text, (New-Object System.Text.UTF8Encoding($false)))

$bmp.Dispose(); $img.Dispose()

Write-Output "已写入: $IniPath"
Write-Output ("天空主色 rayleigh = {0},{1},{2}" -f $rayR, $rayG, $rayB)
Write-Output ("地平线 mie      = {0},{1},{2}" -f $mieR, $mieG, $mieB)
Write-Output ("地面雾 fog      = {0},{1},{2}" -f $fogR, $fogG, $fogB)
