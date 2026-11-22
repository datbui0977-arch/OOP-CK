@echo off
REM Dong goi thanh 1 file thuc thi BankQueueSimulation.exe trong thu muc dist\ (kem thu muc config\)
chcp 65001 >nul
cd /d "%~dp0"
dotnet test || goto :fail
dotnet publish src\BankQueueSimulation -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o dist || goto :fail
echo.
echo Da tao dist\BankQueueSimulation.exe - chep ca thu muc dist sang may khac la chay duoc.
goto :eof
:fail
echo Dong goi that bai.
exit /b 1
