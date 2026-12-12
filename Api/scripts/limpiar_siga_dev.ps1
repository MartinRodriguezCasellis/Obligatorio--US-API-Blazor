
param(
    [ValidateSet("siga_dev", "siga_test")]
    [string]$Base = "siga_dev",
    [string]$EmailAdmin = "admin@siga.local"
)

$ErrorActionPreference = "Stop"
$raiz = Split-Path -Parent $PSScriptRoot
$mysqlBin = "C:\Program Files\MySQL\MySQL Server 9.7\bin"

if ($Base -eq "siga_dev") {
    $proyecto = Join-Path $raiz "ApiObligatorio\ApiObligatorio\ApiObligatorio.csproj"
    $nombre = "ConnectionStrings:SigaDb"
} else {
    $proyecto = Join-Path $raiz "ApiObligatorio\ApiObligatorio.Tests\ApiObligatorio.Tests.csproj"
    $nombre = "ConnectionStrings:SigaTest"
}
$linea = dotnet user-secrets list --project $proyecto | Where-Object { $_ -like "$nombre = *" }
if (-not $linea) { throw "No se encontró $nombre en los User Secrets." }
$conexion = @{}
foreach ($parte in ($linea -replace "^$nombre = ", "") -split ";") {
    if ($parte -match "=") {
        $clave, $valor = $parte -split "=", 2
        $conexion[$clave.Trim().ToLower()] = $valor.Trim()
    }
}

if ($conexion["database"] -ne $Base) {
    throw "La conexión apunta a '$($conexion["database"])', no a '$Base'. No se borra nada."
}
$servidor = if ($conexion["server"]) { $conexion["server"] } else { "localhost" }
$puerto = if ($conexion["port"]) { $conexion["port"] } else { "3306" }
$usuario = $conexion["user id"]
$env:MYSQL_PWD = $conexion["password"]

function Invoke-Mysql([string]$sql) {
    $salida = & "$mysqlBin\mysql.exe" -h $servidor -P $puerto -u $usuario -D $Base -N -B -e $sql
    if ($LASTEXITCODE -ne 0) { throw "MySQL devolvió un error. No se confirmaron cambios." }
    return $salida
}

$tablas = @(
    "Auditoria", "Fotografia", "Cosecha", "EvaluacionTarea", "TareaInsumo", "TareaMaquinaria",
    "EjecucionTarea", "Tarea", "Evento", "CampaniaCultivo", "Campania", "Potrero",
    "EstablecimientoResponsable", "Establecimiento", "Insumo", "Maquinaria", "Contratista",
    "UsuarioRol", "Usuario", "Empresa", "Cultivo", "TipoEvento", "TipoTarea"
)

function Get-Conteos {
    $consulta = ($tablas | ForEach-Object { "SELECT '$_', COUNT(*) FROM $_" }) -join " UNION ALL "
    Invoke-Mysql $consulta
}

try {
    $actual = Invoke-Mysql "SELECT DATABASE()"
    if ($actual -ne $Base) { throw "La base conectada es '$actual'. No se borra nada." }

    $email = $EmailAdmin.Trim().ToLowerInvariant()
    if ($email -notmatch "^[a-z0-9._%+-]+@[a-z0-9.-]+$") { throw "Email no válido." }
    $admin = Invoke-Mysql "SELECT u.Id FROM Usuario u JOIN UsuarioRol ur ON ur.UsuarioId = u.Id JOIN Rol r ON r.Id = ur.RolId WHERE u.Email = '$email' AND ur.EmpresaId IS NULL AND r.Nombre = 'AdministradorGeneral'"
    if (-not $admin) { throw "No existe un administrador general con el email $email. No se borra nada." }
    $adminId = [int]@($admin)[0]

    Write-Host "Base: $Base. Se conserva el usuario $email (Id $adminId)."
    Write-Host "Antes:"
    Get-Conteos | ForEach-Object { Write-Host "  $_" }

    if ($Base -eq "siga_dev") {
        $carpeta = Join-Path $env:USERPROFILE "Documents\SIGA_respaldos"
        New-Item -ItemType Directory -Force $carpeta | Out-Null
        $archivo = Join-Path $carpeta ("siga_dev_" + (Get-Date -Format "yyyyMMdd_HHmmss") + ".sql")
        & "$mysqlBin\mysqldump.exe" -h $servidor -P $puerto -u $usuario --single-transaction --routines --triggers --set-gtid-purged=OFF --default-character-set=utf8mb4 --databases $Base --result-file="$archivo"
        if ($LASTEXITCODE -ne 0 -or -not (Test-Path $archivo) -or -not (Select-String -Path $archivo -Pattern "^CREATE TABLE" -Quiet)) {
            throw "El respaldo falló. No se borra nada."
        }
        Write-Host "Respaldo: $archivo"
    }

    $borrados = foreach ($tabla in $tablas) {
        switch ($tabla) {
            "UsuarioRol" { "DELETE FROM UsuarioRol WHERE NOT (UsuarioId = $adminId AND EmpresaId IS NULL);" }
            "Usuario" { "DELETE FROM Usuario WHERE Id <> $adminId;" }
            default { "DELETE FROM $tabla;" }
        }
    }
    Invoke-Mysql ("START TRANSACTION; " + ($borrados -join " ") + " COMMIT;") | Out-Null

    $reinicio = ($tablas | Where-Object { $_ -notin @("Cosecha", "EstablecimientoResponsable", "TareaInsumo", "TareaMaquinaria") } |
        ForEach-Object { "ALTER TABLE $_ AUTO_INCREMENT = 1;" }) -join " "
    Invoke-Mysql $reinicio | Out-Null

    Write-Host "Después:"
    Get-Conteos | ForEach-Object { Write-Host "  $_" }
    Write-Host "Listo. Ahora se pueden cargar los datos de prueba con cargar_datos_prueba.ps1."
}
finally {
    Remove-Item Env:MYSQL_PWD -ErrorAction SilentlyContinue
}
