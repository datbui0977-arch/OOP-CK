@echo off
REM Chay chuong trinh tu ma nguon (can .NET 8 SDK)
chcp 65001 >nul
cd /d "%~dp0"
dotnet run --project src\BankQueueSimulation -c Release
