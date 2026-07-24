@echo off
chcp 65001 > nul
echo ============================================================
echo   Compilando Hub de Instalacao de Impressoras - Inovar (Suporte Hub)
echo ============================================================
echo.

set CSC_PATH="C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
set WPF_LIB="C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF"

if not exist %CSC_PATH% (
    echo [ERRO] Compilador C# nao encontrado em: %CSC_PATH%
    pause
    exit /b 1
)

%CSC_PATH% /target:winexe /out:PrinterInstallerHub.exe /win32manifest:App.manifest /lib:%WPF_LIB% /r:PresentationFramework.dll /r:PresentationCore.dll /r:WindowsBase.dll /r:System.Xaml.dll /r:System.dll /r:System.Data.dll /r:System.Drawing.dll /r:System.Windows.Forms.dll /r:Microsoft.VisualBasic.dll /r:System.Management.dll Program.cs Models\*.cs Native\*.cs Services\*.cs Views\*.cs

if %ERRORLEVEL% EQU 0 (
    echo.
    echo [SUCESSO] Compilacao concluida! Executavel gerado: PrinterInstallerHub.exe
) else (
    echo.
    echo [ERRO] Falha na compilacao. Verifique os erros acima.
)

echo ============================================================
pause
