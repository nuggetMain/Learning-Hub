
@echo off
chcp 65001 >nul
title Learning Hub - Build and Run

cd /d "%~dp0"

echo =====================================
echo       LEARNING HUB - BUILD
echo =====================================
echo.

if not exist "Learning-Hub.sln" (
    echo [ОШИБКА] Learning-Hub.sln не найден!
    pause
    exit /b 1
)

echo [1/2] Сборка проекта...
dotnet build ".\Learning-Hub.sln" -c Debug

if errorlevel 1 goto error

echo.
echo [2/2] Запуск приложения...
echo.

dotnet run --no-build --project ".\src\LearningHub\LearningHub.csproj" -c Debug

if errorlevel 1 goto error

echo.
echo Приложение завершило работу.
pause
exit /b 0

:error
echo.
echo =====================================
echo          ОШИБКА
echo =====================================
echo.
pause
exit /b 1
