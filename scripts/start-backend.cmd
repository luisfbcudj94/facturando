@echo off
cd /d %~dp0..\backend
echo Iniciando backend en http://localhost:5171 ...
dotnet run --project .\Facturando.Api\Facturando.Api.csproj --urls http://localhost:5171
