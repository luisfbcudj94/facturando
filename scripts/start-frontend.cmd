@echo off
cd /d %~dp0..\frontend\facturando-web
echo Instalando dependencias si hace falta...
if not exist node_modules (
  npm install
)
echo Iniciando frontend en http://localhost:4200 ...
npm run start:local
