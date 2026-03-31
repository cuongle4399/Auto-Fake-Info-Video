@echo off
setlocal
set PROJECT_DIR=%~dp0
cd /d "%PROJECT_DIR%"

echo [INFO] Dang kiem tra moi truong dotnet...
dotnet --version >nul 2>&1
if %ERRORLEVEL% neq 0 (
    echo [ERROR] Khong tim thay dotnet SDK. Hay cai dat .NET 10 SDK!
    pause
    exit /b
)

echo [BUILD] Dang xoa thu muc bin/obj...
if exist bin rd /s /q bin
if exist obj rd /s /q obj

echo [BUILD] Dang restore project...
dotnet restore

echo [BUILD] Dang tiến hành biên dịch Native AOT (Release)...
echo Day la qua trinh ton thoi gian (1-3 phut), hay kien nhan...

dotnet publish -c Release -r win-x64 --self-contained -o ./Publish -p:_AllowWindowsFormsNativeAot=true -p:_SuppressWinFormsTrimError=true

if %ERRORLEVEL% equ 0 (
    echo.
    echo [SUCCESS] Bien dich thanh cong!
    echo [INFO] File .exe duy nhat tai: %PROJECT_DIR%Publish\FakeInfoVideoTool.exe
    start explorer "%PROJECT_DIR%Publish"
) else (
    echo.
    echo [ERROR] Bien dich that bai! Hay kiem tra thong tin loi o tren.
)

pause
endlocal
