<p align="center">
  <img src="img/siga-logo.png" alt="SIGA" width="160" />
</p>

<h1 align="center">SIGA</h1>

Sistema para llevar la historia agrícola de empresas, establecimientos, potreros y campañas. Este repositorio tiene la API (`Api/ApiObligatorio`, ASP.NET Core con MySQL) y la aplicación web (`Blazor/AplicacionBlazor`). La app móvil está en [Obligatorio-US-React-Native](https://github.com/MartinRodriguezCasellis/Obligatorio-US-React-Native) y usa esta misma API.

## Requisitos

.NET 10 SDK, MySQL 8, `dotnet tool install --global dotnet-ef` y `dotnet dev-certs https --trust`.

## Cómo correrla

Desde la raíz del repositorio, en PowerShell.

1. Crear la base en MySQL: `CREATE DATABASE siga_dev CHARACTER SET utf8mb4;`

2. Configurar la API (cambiar usuario y clave de MySQL, y elegir una contraseña de 8 caracteres o más para el administrador):

```powershell
cd Api\ApiObligatorio\ApiObligatorio
dotnet user-secrets set "ConnectionStrings:SigaDb" "Server=localhost;Port=3306;Database=siga_dev;User ID=TU_USUARIO;Password=TU_CLAVE;Charset=utf8mb4"
dotnet user-secrets set "Jwt:SigningKey" ([Convert]::ToBase64String((1..64 | ForEach-Object { Get-Random -Maximum 256 })))
dotnet user-secrets set "Jwt:Issuer" "siga"
dotnet user-secrets set "Jwt:Audience" "siga"
dotnet user-secrets set "Jwt:ExpirationMinutes" "60"
dotnet user-secrets set "Bootstrap:Enabled" "true"
dotnet user-secrets set "Bootstrap:NombreCompleto" "Administrador"
dotnet user-secrets set "Bootstrap:Email" "admin@siga.local"
dotnet user-secrets set "Bootstrap:Password" "TU_CONTRASEÑA"
```

3. Crear las tablas y el administrador, y levantar la API (`https://localhost:7072` y `http://localhost:5121`):

```powershell
dotnet ef database update
dotnet run -- bootstrap-admin
dotnet run --launch-profile https
```

4. En otra terminal, levantar Blazor (`https://localhost:7167`) e ingresar con `admin@siga.local`:

```powershell
cd Blazor\AplicacionBlazor\AplicacionBlazor
dotnet run --launch-profile https
```

## Datos de prueba

Con la API encendida y la base vacía, carga dos empresas con establecimientos, potreros, campañas, tareas y usuarios (por ejemplo `operario.esperanza@siga.local`, con la contraseña que se elija al ejecutarlo):

```powershell
cd Api\scripts
powershell -ExecutionPolicy Bypass -File .\cargar_datos_prueba.ps1
```

## Notas

- Para la app móvil, la API tiene que escuchar en la red local: `dotnet run --launch-profile http --urls http://0.0.0.0:5121`.
- Las fotos usan UploadThing: `dotnet user-secrets set "UploadThing:Token" "..."` en la carpeta de la API. Sin eso solo falla la subida de fotos.
