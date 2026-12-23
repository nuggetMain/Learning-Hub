
@echo off
chcp 65001 >nul
title Learning Hub - Восстановление
cd /d "%~dp0"

set "BACKUP=backup-ui-20261223-173917"
set "ROOT=src\LearningHub"
set "SAFE=backup-before-recovery"

echo ========================================
echo       LEARNING HUB - RECOVERY
echo ========================================
echo.

if not exist "%BACKUP%\MainWindow.xaml" goto error
if not exist "%BACKUP%\MainViewModel.cs" goto error
if not exist "%BACKUP%\Dark.xaml" goto error
if not exist "%BACKUP%\Light.xaml" goto error

if not exist "%ROOT%\MainWindow.xaml" goto error
if not exist "%ROOT%\ViewModels\MainViewModel.cs" goto error
if not exist "%ROOT%\Resources\Themes" goto error

echo [1/3] Создание страховочной копии...

if not exist "%SAFE%" mkdir "%SAFE%"

copy /y "%ROOT%\MainWindow.xaml" "%SAFE%\MainWindow.xaml" >nul
copy /y "%ROOT%\ViewModels\MainViewModel.cs" "%SAFE%\MainViewModel.cs" >nul
copy /y "%ROOT%\Resources\Themes\Dark.xaml" "%SAFE%\Dark.xaml" >nul
copy /y "%ROOT%\Resources\Themes\Light.xaml" "%SAFE%\Light.xaml" >nul

echo [2/3] Восстановление файлов...

copy /y "%BACKUP%\MainWindow.xaml" "%ROOT%\MainWindow.xaml"
copy /y "%BACKUP%\MainViewModel.cs" "%ROOT%\ViewModels\MainViewModel.cs"
copy /y "%BACKUP%\Dark.xaml" "%ROOT%\Resources\Themes\Dark.xaml"
copy /y "%BACKUP%\Light.xaml" "%ROOT%\Resources\Themes\Light.xaml"

if errorlevel 1 goto error

echo.
echo [3/3] Проверка сборки...

dotnet build ".\Learning-Hub.sln"

if errorlevel 1 goto error

echo.
echo ========================================
echo       ВОССТАНОВЛЕНИЕ ЗАВЕРШЕНО
echo ========================================
echo.
echo Запускаю Learning Hub...
dotnet run --no-build --project ".\src\LearningHub\LearningHub.csproj"

pause
exit /b 0

:error
echo.
echo [ОШИБКА] Восстановление прервано.
echo Проверь наличие файлов и резервной копии.
pause
exit /b 1
