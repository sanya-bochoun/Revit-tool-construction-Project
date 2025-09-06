
@echo off
echo ========================================
echo  Revit Structure Tools - Uninstaller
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

REM ลบไฟล์ .addin
echo [INFO] Removing .addin file...
del "C:\Users\%USERNAME%\AppData\Roaming\Autodesk\Revit\Addins\2021\RevitStructureTools.addin" 2>nul
if %errorLevel% == 0 (
    echo [SUCCESS] .addin file removed successfully
) else (
    echo [WARNING] .addin file not found or already removed
)

REM ลบโฟลเดอร์ DLL
echo [INFO] Removing DLL folder...
rmdir "C:\Program Files\RevitStructureTools" /s /q 2>nul
if %errorLevel% == 0 (
    echo [SUCCESS] DLL folder removed successfully
) else (
    echo [WARNING] DLL folder not found or already removed
)

echo.
echo ========================================
echo    Uninstallation Completed!
echo ========================================
echo.
echo Please restart Revit to complete the removal.
echo.
pause
