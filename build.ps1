# Klavye RGB Stüdyo - derleme betiği
# Kullanım:  powershell -ExecutionPolicy Bypass -File build.ps1
# Gereken: Windows 10/11 ile gelen .NET Framework 4.x (ek kurulum gerekmez).
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot

$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) { throw ".NET Framework 4 derleyicisi bulunamadı: $csc" }

New-Item -ItemType Directory -Force build | Out-Null
$version = '1.0.0'

# Uygulama simgesi (yoksa üret)
$ico = 'src\app.ico'
if (-not (Test-Path $ico)) {
    Add-Type -AssemblyName System.Drawing
    $bmp = New-Object System.Drawing.Bitmap 256, 256
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = 'AntiAlias'
    $rect = New-Object System.Drawing.RectangleF 8, 56, 240, 144
    $lg = New-Object System.Drawing.Drawing2D.LinearGradientBrush $rect, ([System.Drawing.Color]::Red), ([System.Drawing.Color]::Blue), 0.0
    $cb = New-Object System.Drawing.Drawing2D.ColorBlend
    $cb.Colors = @([System.Drawing.Color]::FromArgb(255,50,50), [System.Drawing.Color]::FromArgb(255,210,0), [System.Drawing.Color]::FromArgb(0,220,120), [System.Drawing.Color]::FromArgb(0,140,255), [System.Drawing.Color]::FromArgb(180,60,255))
    $cb.Positions = [single[]]@(0, .25, .5, .75, 1)
    $lg.InterpolationColors = $cb
    $path = New-Object System.Drawing.Drawing2D.GraphicsPath
    $d = 56; $path.AddArc(8,56,$d,$d,180,90); $path.AddArc(248-$d,56,$d,$d,270,90); $path.AddArc(248-$d,200-$d,$d,$d,0,90); $path.AddArc(8,200-$d,$d,$d,90,90); $path.CloseFigure()
    $g.FillPath($lg, $path)
    $kb = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(150,0,0,0))
    for ($row = 0; $row -lt 3; $row++) { for ($i = 0; $i -lt 6; $i++) { $g.FillRectangle($kb, [single](32 + $i * 34 + $(if ($row -eq 1) {12} else {0})), [single](80 + $row * 38), [single]24, [single]24) } }
    $g.Dispose()
    $ms = New-Object System.IO.MemoryStream
    $bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png); $png = $ms.ToArray()
    $fs = [System.IO.File]::Create((Join-Path $PSScriptRoot $ico)); $bw = New-Object System.IO.BinaryWriter $fs
    $bw.Write([uint16]0); $bw.Write([uint16]1); $bw.Write([uint16]1)
    $bw.Write([byte]0); $bw.Write([byte]0); $bw.Write([byte]0); $bw.Write([byte]0)
    $bw.Write([uint16]1); $bw.Write([uint16]32); $bw.Write([uint32]$png.Length); $bw.Write([uint32]22)
    $bw.Write($png); $bw.Close()
}

& $csc /nologo /target:winexe /platform:x64 /optimize+ /win32icon:$ico /out:build\KlavyeRGB.exe `
    /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Management.dll src\KlavyeRGB.cs
if ($LASTEXITCODE -ne 0) { throw "Derleme başarısız." }

# Kurulum programı: KlavyeRGB.exe, README ve LICENSE içine gömülür
& $csc /nologo /target:winexe /platform:anycpu /optimize+ /win32icon:$ico /out:build\KlavyeRGB-Kurulum.exe `
    /resource:build\KlavyeRGB.exe,KlavyeRGB.exe /resource:README.md,README.md /resource:LICENSE,LICENSE `
    /r:System.Windows.Forms.dll /r:System.Drawing.dll src\Setup.cs
if ($LASTEXITCODE -ne 0) { throw "Kurulum programı derlenemedi." }

# Dağıtım paketi: sadece program ve belgeler. Clevo'nun InsydeDCHU.dll dosyası BİLEREK eklenmez.
$dist = "dist\KlavyeRGB-$version"
Remove-Item -Recurse -Force dist -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force $dist | Out-Null
Copy-Item build\KlavyeRGB.exe, README.md, LICENSE $dist
Compress-Archive -Path "$dist\*" -DestinationPath "dist\KlavyeRGB-$version.zip" -Force
Copy-Item build\KlavyeRGB-Kurulum.exe "dist\KlavyeRGB-Kurulum-$version.exe"
Write-Host "Tamam: dist\KlavyeRGB-Kurulum-$version.exe (kurulum) ve dist\KlavyeRGB-$version.zip (taşınabilir)"
