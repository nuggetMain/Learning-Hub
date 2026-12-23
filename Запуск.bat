
@echo off
chcp 65001 >nul
title Learning Hub - Обновление интерфейса

cd /d "%~dp0"

echo ==========================================
echo       LEARNING HUB - ОБНОВЛЕНИЕ
echo ==========================================
echo.

if not exist "Learning-Hub.sln" (
    echo [ОШИБКА] Learning-Hub.sln не найден.
    echo Помести BAT-файл в корневую папку проекта.
    pause
    exit /b 1
)

echo [1/2] Создание PowerShell-скрипта...

set "PSFILE=%TEMP%\LearningHub_Update_%RANDOM%.ps1"

powershell -NoProfile -ExecutionPolicy Bypass -Command ^
"$content = Get-Clipboard -Raw; if ([string]::IsNullOrWhiteSpace($content)) { exit 1 }; Set-Content -LiteralPath '%PSFILE%' -Value $content -Encoding UTF8"

if errorlevel 1 (
    echo [ОШИБКА] Не удалось получить код из буфера обмена.
    pause
    exit /b 1
)

echo.
echo [2/2] Выполнение обновления...
echo.

powershell -NoProfile -ExecutionPolicy Bypass -File "%PSFILE%"

set "RESULT=%ERRORLEVEL%"
del "%PSFILE%" >nul 2>&1

echo.
if "%RESULT%"=="0" (
    echo [ГОТОВО] Обновление выполнено.
) else (
    echo [ОШИБКА] Скрипт завершился с кодом %RESULT%.
)

echo.
pause
exit /b %RESULT%
