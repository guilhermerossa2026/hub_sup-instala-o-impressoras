# ============================================================
# Script de Compilacao e Empacotamento do Instalador Grafico (.EXE)
# ============================================================

$ErrorActionPreference = "Stop"
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass -Force

$rootDir = Split-Path -Parent $MyInvocation.MyCommand.Definition
$distDir = Join-Path $rootDir "dist"
$packageDir = Join-Path $distDir "PrinterInstallerHub"
$zipOutput = Join-Path $rootDir "PrinterInstallerHub_Cliente.zip"
$exeInstaller = Join-Path $rootDir "Instalador_PrinterInstallerHub.exe"

Write-Host "============================================================" -ForegroundColor Cyan
Write-Host " 1. Compilando o Executavel Principal (PrinterInstallerHub.exe)..." -ForegroundColor Cyan
Write-Host "============================================================" -ForegroundColor Cyan

$cscPath = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$wpfLib = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF"

if (-not (Test-Path $cscPath)) {
    Write-Error "Compilador C# nao encontrado em $cscPath"
    exit 1
}

Set-Location $rootDir

# Compilar o aplicativo principal com o icone app_icon.ico
$compileArgsMain = @(
    "/target:winexe",
    "/out:PrinterInstallerHub.exe",
    "/win32manifest:App.manifest",
    "/win32icon:app_icon.ico",
    "/lib:$wpfLib",
    "/r:PresentationFramework.dll",
    "/r:PresentationCore.dll",
    "/r:WindowsBase.dll",
    "/r:System.Xaml.dll",
    "/r:System.dll",
    "/r:System.Data.dll",
    "/r:System.Drawing.dll",
    "/r:System.Windows.Forms.dll",
    "/r:Microsoft.VisualBasic.dll",
    "/r:System.Management.dll",
    "Program.cs",
    "Models\*.cs",
    "Native\*.cs",
    "Services\*.cs",
    "Views\*.cs"
)

$process = Start-Process -FilePath $cscPath -ArgumentList $compileArgsMain -Wait -NoNewWindow -PassThru

if ($process.ExitCode -ne 0) {
    Write-Error "Falha ao compilar o PrinterInstallerHub.exe."
    exit 1
}

Write-Host "[SUCESSO] PrinterInstallerHub.exe compilado com icone oficial!" -ForegroundColor Green
Write-Host ""

Write-Host "============================================================" -ForegroundColor Cyan
Write-Host " 2. Compilando o Desinstalador Grafico (Desinstalador_PrinterInstallerHub.exe)..." -ForegroundColor Cyan
Write-Host "============================================================" -ForegroundColor Cyan

$compileArgsUninstaller = @(
    "/target:winexe",
    "/out:Desinstalador_PrinterInstallerHub.exe",
    "/win32manifest:App.manifest",
    "/win32icon:app_icon.ico",
    "/resource:logo.png,Logo.png",
    "/lib:$wpfLib",
    "/r:PresentationFramework.dll",
    "/r:PresentationCore.dll",
    "/r:WindowsBase.dll",
    "/r:System.Xaml.dll",
    "/r:System.dll",
    "/r:System.Data.dll",
    "/r:System.Drawing.dll",
    "/r:System.Windows.Forms.dll",
    "UninstallerProgram.cs"
)

$uninstallerProcess = Start-Process -FilePath $cscPath -ArgumentList $compileArgsUninstaller -Wait -NoNewWindow -PassThru

if ($uninstallerProcess.ExitCode -ne 0) {
    Write-Error "Falha ao compilar o Desinstalador_PrinterInstallerHub.exe."
    exit 1
}

Write-Host "[SUCESSO] Desinstalador_PrinterInstallerHub.exe compilado!" -ForegroundColor Green
Write-Host ""

Write-Host "============================================================" -ForegroundColor Cyan
Write-Host " 3. Preparando Pacote de Arquivos e Drivers..." -ForegroundColor Cyan
Write-Host "============================================================" -ForegroundColor Cyan

if (Test-Path $distDir) {
    Remove-Item $distDir -Recurse -Force
}
New-Item -ItemType Directory -Path $packageDir -Force | Out-Null

Copy-Item (Join-Path $rootDir "PrinterInstallerHub.exe") -Destination $packageDir -Force
Copy-Item (Join-Path $rootDir "Desinstalador_PrinterInstallerHub.exe") -Destination $packageDir -Force

if (Test-Path (Join-Path $rootDir "drivers.json")) {
    Copy-Item (Join-Path $rootDir "drivers.json") -Destination $packageDir -Force
}
if (Test-Path (Join-Path $rootDir "app_icon.ico")) {
    Copy-Item (Join-Path $rootDir "app_icon.ico") -Destination $packageDir -Force
}

$driversSrc = Join-Path $rootDir "Drivers"
if (Test-Path $driversSrc) {
    Copy-Item $driversSrc -Destination $packageDir -Recurse -Force
}

Write-Host "============================================================" -ForegroundColor Cyan
Write-Host " 4. Compactando Pacote Payload..." -ForegroundColor Cyan
Write-Host "============================================================" -ForegroundColor Cyan

Add-Type -AssemblyName "System.IO.Compression.FileSystem"

if (Test-Path $zipOutput) {
    Remove-Item $zipOutput -Force
}

Start-Sleep -Milliseconds 300
[System.IO.Compression.ZipFile]::CreateFromDirectory($packageDir, $zipOutput)
Write-Host "[SUCESSO] Payload ZIP gerado com sucesso!" -ForegroundColor Green
Write-Host ""

Write-Host "============================================================" -ForegroundColor Cyan
Write-Host " 5. Compilando o Instalador Grafico Nativo (Instalador_PrinterInstallerHub.exe)..." -ForegroundColor Cyan
Write-Host "============================================================" -ForegroundColor Cyan

$compileArgsSetup = @(
    "/target:winexe",
    "/out:Instalador_PrinterInstallerHub.exe",
    "/win32manifest:App.manifest",
    "/win32icon:app_icon.ico",
    "/resource:PrinterInstallerHub_Cliente.zip,InstallerPayload.zip",
    "/resource:logo.png,Logo.png",
    "/resource:app_icon.ico,AppIcon.ico",
    "/lib:$wpfLib",
    "/r:PresentationFramework.dll",
    "/r:PresentationCore.dll",
    "/r:WindowsBase.dll",
    "/r:System.Xaml.dll",
    "/r:System.dll",
    "/r:System.Data.dll",
    "/r:System.Drawing.dll",
    "/r:System.Windows.Forms.dll",
    "/r:System.IO.Compression.dll",
    "/r:System.IO.Compression.FileSystem.dll",
    "SetupProgram.cs"
)

$setupProcess = Start-Process -FilePath $cscPath -ArgumentList $compileArgsSetup -Wait -NoNewWindow -PassThru

if ($setupProcess.ExitCode -ne 0) {
    Write-Error "Falha ao compilar o Instalador_PrinterInstallerHub.exe."
    exit 1
}

Write-Host ""
Write-Host "============================================================" -ForegroundColor Green
Write-Host " PROCESSAMENTO E COMPILACAO CONCLUIDOS COM SUCESSO!" -ForegroundColor Green
Write-Host " Executaveis gerados:" -ForegroundColor Green
Write-Host " 1. Instalador Grafico: Instalador_PrinterInstallerHub.exe" -ForegroundColor White
Write-Host " 2. Desinstalador Grafico: Desinstalador_PrinterInstallerHub.exe" -ForegroundColor White
Write-Host " 3. Aplicativo Principal: PrinterInstallerHub.exe" -ForegroundColor White
Write-Host "============================================================" -ForegroundColor Green
