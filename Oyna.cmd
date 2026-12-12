@echo off
setlocal
cd /d "%~dp0"
if /I "%~1"=="derle" goto build
if exist "Builds\Windows\Kiyi34.exe" goto play
:build
if not defined UNITY_EDITOR set "UNITY_EDITOR=%ProgramFiles%\Unity\Hub\Editor\6000.3.9f1\Editor\Unity.exe"
if not exist "%UNITY_EDITOR%" (
  echo Unity 6000.3.9f1 bulunamadi. Unity Hub ile projeyi ac.
  echo Ozel kurulumda UNITY_EDITOR degiskenini Unity.exe yoluna ayarla.
  pause
  exit /b 2
)
if not exist Builds mkdir Builds
echo Kiyi 34 - Windows derlemesi hazirlaniyor.
echo Unity Hub'da etkin bir lisans gerekli. Ayni proje editorde aciksa Kiyi 34 menusunu kullan.
echo Gunluk dosyasi Builds\Unity.log
start "" /wait "%UNITY_EDITOR%" -batchmode -quit -projectPath "%CD%" -buildTarget Win64 -executeMethod Kiyi.Editor.Build.Windows -logFile "%CD%\Builds\Unity.log"
if errorlevel 1 goto fail
if not exist "Builds\Windows\Kiyi34.exe" goto fail
:play
start "" "%CD%\Builds\Windows\Kiyi34.exe"
exit /b 0
:fail
echo Derleme tamamlanamadi. Ayrintilar Builds\Unity.log dosyasinda.
pause
exit /b 1
