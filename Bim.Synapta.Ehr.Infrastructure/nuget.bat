@echo off
echo ==============================
echo Installing .NET 10 packages
echo ==============================

REM ---------- Audit ----------
dotnet add package Audit.EntityFramework.Core --version 30.1.3
dotnet add package Audit.NET --version 30.1.3

REM ---------- UUID ----------
dotnet add package Medo.Uuid7 --version 3.1.0

REM ---------- EF Core (SQL Server) ----------
dotnet add package Microsoft.EntityFrameworkCore --version 10.0.1
dotnet add package Microsoft.EntityFrameworkCore.Design --version 10.0.1
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.1
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 10.0.1

REM ---------- Hosting ----------
dotnet add package Microsoft.Extensions.Hosting.Abstractions --version 10.0.1

REM ---------- Logging ----------
dotnet add package NLog --version 6.0.7

REM ---------- PostgreSQL ----------
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL --version 10.0.0

echo ==============================
echo Package installation complete
echo ==============================

pause
