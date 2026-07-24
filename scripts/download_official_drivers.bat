@echo off
chcp 65001 > nul
echo ============================================================
echo   Organizando Pacotes de Drivers (Elgin, Epson, Bematech)
echo ============================================================
echo.

powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0download_official_drivers.ps1"

if %ERRORLEVEL% EQU 0 (
    echo.
    echo [SUCESSO] Repositório de Drivers preparado com sucesso!
) else (
    echo.
    echo [ERRO] Ocorreu uma falha ao gerar os drivers.
)

echo ============================================================
pause
