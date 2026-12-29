@echo off
chcp 936 >nul
setlocal
cd /d "%~dp0"

echo [1/3] Closing running panel...
taskkill /IM MetroPanel.exe /F >nul 2>&1
ping -n 2 127.0.0.1 >nul

set CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" (
    echo [ERROR] C# compiler not found: %CSC%
    pause
    exit /b 1
)

echo [2/3] Compiling MetroPanel.cs ...
"%CSC%" /nologo /target:winexe /optimize+ /platform:x64 /out:MetroPanel.exe ^
 /reference:System.dll /reference:System.Core.dll /reference:System.Drawing.dll ^
 /reference:System.Windows.Forms.dll /reference:System.Web.Extensions.dll ^
 /reference:System.IO.Compression.dll ^
 /reference:"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\WPF\PresentationCore.dll" ^
 /reference:"%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\WPF\WindowsBase.dll" ^
 MetroPanel.cs
if errorlevel 1 (
    echo.
    echo [ERROR] Compile failed - see the error lines above.
    echo [NOTE]  MetroPanel.exe was NOT rebuilt, it is still the OLD one.
    echo         Fix the .cs file, then run this build.bat again.
    pause
    exit /b 1
)

echo [3/3] Done. Starting panel...
start "" MetroPanel.exe
echo.
echo Build OK. New exe:
dir /b /tw MetroPanel.exe
