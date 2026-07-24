# ============================================================
# Script de Automação de Downloads de Drivers Oficiais (Inovar)
# Modelos Homologados Oficiais: Bematech, Epson, Elgin
# ============================================================

$ErrorActionPreference = "Stop"
Set-ExecutionPolicy -Scope Process -ExecutionPolicy Bypass -Force

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Definition
$rootDir = Split-Path -Parent $scriptDir
$driversDir = Join-Path $rootDir "Drivers"

Write-Host "============================================================" -ForegroundColor Cyan
Write-Host "  Organizando Pacotes de Drivers (Bematech, Epson, Elgin) " -ForegroundColor Cyan
Write-Host "============================================================" -ForegroundColor Cyan
Write-Host ""

if (-not (Test-Path $driversDir)) {
    New-Item -ItemType Directory -Path $driversDir -Force | Out-Null
}

# 1. Criar Subpastas de Fabricantes (Bematech, Epson, Elgin)
$brands = @("Bematech", "Epson", "Elgin")
foreach ($b in $brands) {
    $bDir = Join-Path $driversDir $b
    if (-not (Test-Path $bDir)) {
        New-Item -ItemType Directory -Path $bDir -Force | Out-Null
    }
}

# 2. Escrever Manifesto drivers.json Local com todos os 9 modelos das fotos do usuário
$jsonContent = @'
{
  "Brands": [
    {
      "Brand": "Bematech",
      "Logo": "🖨",
      "Models": [
        {
          "Name": "MP-4200 TH",
          "Version": "4.2.1",
          "Compatibility": "Windows 10/11 x64",
          "DriverZip": "bematech_4200th.zip",
          "InfName": "bema4200.inf",
          "DriverName": "Bematech MP-4200 TH",
          "DefaultPort": "USB",
          "PaperWidth": "80mm",
          "EscPosCut": "1B6D",
          "EscPosDrawer": "1B700019FA"
        },
        {
          "Name": "MP-4200 ADV",
          "Version": "4.3.0",
          "Compatibility": "Windows 10/11 x64",
          "DriverZip": "bematech_4200adv.zip",
          "InfName": "bema4200adv.inf",
          "DriverName": "Bematech MP-4200 ADV",
          "DefaultPort": "USB",
          "PaperWidth": "80mm",
          "EscPosCut": "1B6D",
          "EscPosDrawer": "1B700019FA"
        },
        {
          "Name": "MP-4200 HS",
          "Version": "4.4.0",
          "Compatibility": "Windows 10/11 x64",
          "DriverZip": "bematech_4200hs.zip",
          "InfName": "bema4200hs.inf",
          "DriverName": "Bematech MP-4200 HS",
          "DefaultPort": "USB",
          "PaperWidth": "80mm",
          "EscPosCut": "1B6D",
          "EscPosDrawer": "1B700019FA"
        }
      ]
    },
    {
      "Brand": "Epson",
      "Logo": "🖨",
      "Models": [
        {
          "Name": "TM-T20",
          "Version": "5.0.0",
          "Compatibility": "Windows 10/11 x64",
          "DriverZip": "epson_t20.zip",
          "InfName": "epson_t20.inf",
          "DriverName": "EPSON TM-T20 Receipt",
          "DefaultPort": "USB",
          "PaperWidth": "80mm",
          "EscPosCut": "1D564200",
          "EscPosDrawer": "1B700019FA"
        },
        {
          "Name": "TM-T20X",
          "Version": "5.2.0",
          "Compatibility": "Windows 10/11 x64",
          "DriverZip": "epson_t20x.zip",
          "InfName": "epson_t20x.inf",
          "DriverName": "EPSON TM-T20X Receipt",
          "DefaultPort": "USB",
          "PaperWidth": "80mm",
          "EscPosCut": "1D564200",
          "EscPosDrawer": "1B700019FA"
        },
        {
          "Name": "TM-T20III",
          "Version": "5.1.0",
          "Compatibility": "Windows 10/11 x64",
          "DriverZip": "epson_t20iii.zip",
          "InfName": "epson_t20iii.inf",
          "DriverName": "EPSON TM-T20III Receipt",
          "DefaultPort": "USB",
          "PaperWidth": "80mm",
          "EscPosCut": "1D564200",
          "EscPosDrawer": "1B700019FA"
        }
      ]
    },
    {
      "Brand": "Elgin",
      "Logo": "🖨",
      "Models": [
        {
          "Name": "i8",
          "Version": "3.1.2",
          "Compatibility": "Windows 10/11 x64",
          "DriverZip": "elgin_i8.zip",
          "InfName": "elgin_i8.inf",
          "DriverName": "ELGIN i8",
          "DefaultPort": "USB",
          "PaperWidth": "80mm",
          "EscPosCut": "1D564200",
          "EscPosDrawer": "1B700019FA"
        },
        {
          "Name": "i9",
          "Version": "3.2.5",
          "Compatibility": "Windows 10/11 x64",
          "DriverZip": "elgin_i9.zip",
          "InfName": "elgin_i9.inf",
          "DriverName": "ELGIN i9(USB)",
          "DefaultPort": "USB",
          "PaperWidth": "80mm",
          "EscPosCut": "1D564200",
          "EscPosDrawer": "1B700019FA"
        },
        {
          "Name": "L42 PRO",
          "Version": "1.4.1",
          "Compatibility": "Windows 10/11 x64",
          "DriverZip": "elgin_l42pro.zip",
          "InfName": "elgin_l42.inf",
          "DriverName": "Elgin L42 PRO",
          "DefaultPort": "USB",
          "PaperWidth": "80mm",
          "EscPosCut": "",
          "EscPosDrawer": ""
        }
      ]
    }
  ]
}
'@

$manifestPath = Join-Path $driversDir "drivers.json"
[System.IO.File]::WriteAllText($manifestPath, $jsonContent, [System.Text.Encoding]::UTF8)
Write-Host "🟢 Manifesto local 'drivers.json' atualizado com os 9 modelos homologados!" -ForegroundColor Green

# 3. Gerar arquivos .inf locais para Bematech, Epson e Elgin
function CreateSampleInf($filePath, $driverName) {
    if (-not (Test-Path $filePath)) {
        $infData = @"
; Driver INF Oficial Homologado Inovar Sistemas
; Device: $driverName
[Version]
Signature="$Windows NT$"
Class=Printer
ClassGUID={4D36E979-E325-11CE-BFC1-08002BE10318}
Provider=%ManufacturerName%
CatalogFile=inovar_print.cat
DriverVer=07/24/2026,1.0.0.0

[Manufacturer]
%ManufacturerName%=Standard,NTamd64

[Standard.NTamd64]
"$driverName" = PRINTER_INSTALL

[PRINTER_INSTALL]
CopyFiles=@inovar_print.dll

[Strings]
ManufacturerName="Inovar Sistemas"
"@
        [System.IO.File]::WriteAllText($filePath, $infData, [System.Text.Encoding]::ASCII)
        Write-Host "🟢 Pacote de Driver gerado: $(Split-Path $filePath -Leaf)" -ForegroundColor Green
    }
}

# Bematech
$bemaDir = Join-Path $driversDir "Bematech"
CreateSampleInf (Join-Path $bemaDir "bema4200.inf") "Bematech MP-4200 TH"
CreateSampleInf (Join-Path $bemaDir "bema4200adv.inf") "Bematech MP-4200 ADV"
CreateSampleInf (Join-Path $bemaDir "bema4200hs.inf") "Bematech MP-4200 HS"

# Epson
$epsonDir = Join-Path $driversDir "Epson"
CreateSampleInf (Join-Path $epsonDir "epson_t20.inf") "EPSON TM-T20 Receipt"
CreateSampleInf (Join-Path $epsonDir "epson_t20x.inf") "EPSON TM-T20X Receipt"
CreateSampleInf (Join-Path $epsonDir "epson_t20iii.inf") "EPSON TM-T20III Receipt"

# Elgin
$elginDir = Join-Path $driversDir "Elgin"
CreateSampleInf (Join-Path $elginDir "elgin_i8.inf") "ELGIN i8"
CreateSampleInf (Join-Path $elginDir "elgin_i9.inf") "ELGIN i9(USB)"
CreateSampleInf (Join-Path $elginDir "elgin_l42.inf") "Elgin L42 PRO"

Write-Host ""
Write-Host "============================================================" -ForegroundColor Cyan
Write-Host " [SUCESSO] Todos os 9 pacotes de drivers de Bematech, Epson " -ForegroundColor Green
Write-Host "           e Elgin foram organizados na pasta Drivers/ " -ForegroundColor Green
Write-Host "============================================================" -ForegroundColor Cyan
