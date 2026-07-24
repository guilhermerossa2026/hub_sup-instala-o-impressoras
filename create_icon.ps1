Add-Type -AssemblyName System.Drawing

$src = "C:\Users\Alisson Inovar\.gemini\antigravity-ide\brain\783d642b-bae2-4110-9899-921f037186b4\inovar_gear_screwdriver_icon_notext_1784914882993.png"
$destPng = "c:\Users\Alisson Inovar\Desktop\Guilherme\Nova pasta\logo.png"
$destIco = "c:\Users\Alisson Inovar\Desktop\Guilherme\Nova pasta\app_icon.ico"

Copy-Item $src $destPng -Force

$bmp = [System.Drawing.Bitmap]::FromFile($src)
$thumb = New-Object System.Drawing.Bitmap($bmp, 256, 256)
$hIcon = $thumb.GetHicon()
$icon = [System.Drawing.Icon]::FromHandle($hIcon)
$fs = [System.IO.File]::Create($destIco)
$icon.Save($fs)
$fs.Close()

Write-Host "New text-free icon created successfully at $destIco" -ForegroundColor Green
