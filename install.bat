@echo off
echo ========================================
echo    Revit Structure Tools - Installer
echo ========================================
echo.

REM ตรวจสอบว่าเป็น Administrator หรือไม่
net session >nul 2>&1
if %errorLevel% == 0 (
    echo [INFO] Running as Administrator
) else (
    echo [ERROR] Please run as Administrator
    pause
    exit /b 1
)

REM สร้างโฟลเดอร์ Add-ins
echo [INFO] Creating Add-ins folder...
mkdir "C:\Users\%USERNAME%\AppData\Roaming\Autodesk\Revit\Addins\2021" 2>nul

REM สร้างโฟลเดอร์ DLL
echo [INFO] Creating DLL folder...
mkdir "C:\Program Files\RevitStructureTools" 2>nul

REM คัดลอกไฟล์ .addin
echo [INFO] Copying .addin file...
copy "RevitStructureTools.addin" "C:\Users\%USERNAME%\AppData\Roaming\Autodesk\Revit\Addins\2021\" >nul
if %errorLevel% == 0 (
    echo [SUCCESS] .addin file copied successfully
) else (
    echo [ERROR] Failed to copy .addin file
    pause
    exit /b 1
)

REM คัดลอกไฟล์ DLL
echo [INFO] Copying DLL file...
copy "bin\Debug\RevitStructureTools.dll" "C:\Program Files\RevitStructureTools\" >nul
if %errorLevel% == 0 (
    echo [SUCCESS] DLL file copied successfully
) else (
    echo [ERROR] Failed to copy DLL file
    pause
    exit /b 1
)

echo.
echo ========================================
echo    Installation Completed Successfully!
echo ========================================
echo.
echo Please restart Revit to use the add-in.
echo The Grid Generator tool will appear in the pyRevit tab.
echo.
pause
