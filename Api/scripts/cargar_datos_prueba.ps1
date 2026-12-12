
param(
    [string]$Url = "http://localhost:5121",
    [string]$EmailAdmin = "admin@siga.local"
)

$ErrorActionPreference = "Stop"
$Url = $Url.TrimEnd("/")

function Read-Clave([string]$variable, [string]$pregunta) {
    $valor = [Environment]::GetEnvironmentVariable($variable)
    if ($valor) { return $valor }
    $segura = Read-Host $pregunta -AsSecureString
    $puntero = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($segura)
    try { return [Runtime.InteropServices.Marshal]::PtrToStringBSTR($puntero) }
    finally { [Runtime.InteropServices.Marshal]::ZeroFreeBSTR($puntero) }
}

$script:token = $null

function Invoke-Siga([string]$metodo, [string]$ruta, $cuerpo = $null) {
    $parametros = @{ Method = $metodo; Uri = "$Url/$ruta"; Headers = @{ Accept = "application/json" } }
    if ($script:token) { $parametros.Headers.Authorization = "Bearer $($script:token)" }
    if ($null -ne $cuerpo) {
        $parametros.ContentType = "application/json; charset=utf-8"
        $parametros.Body = [Text.Encoding]::UTF8.GetBytes(($cuerpo | ConvertTo-Json -Depth 10 -Compress))
    }
    try {
        $respuesta = Invoke-RestMethod @parametros
        return $respuesta
    }
    catch {
        $detalle = $_.Exception.Message
        if ($_.ErrorDetails -and $_.ErrorDetails.Message) { $detalle = $_.ErrorDetails.Message }
        elseif ($_.Exception.Response) {
            $lector = New-Object IO.StreamReader($_.Exception.Response.GetResponseStream())
            $texto = $lector.ReadToEnd()
            if ($texto) { $detalle = $texto }
        }
        throw "$metodo /$ruta falló: $detalle"
    }
}

function New-Limites([double]$lat, [double]$lon) {
    $d = 0.0015
    $a = [Math]::Round($lon - $d, 6); $b = [Math]::Round($lon + $d, 6)
    $c = [Math]::Round($lat - $d, 6); $e = [Math]::Round($lat + $d, 6)
    return @{ type = "Polygon"; coordinates = @(, @(@($a, $c), @($b, $c), @($b, $e), @($a, $e), @($a, $c))) }
}

$claveAdmin = Read-Clave "SIGA_ADMIN_PASSWORD" "Contraseña del administrador ($EmailAdmin)"
$claveUsuarios = Read-Clave "SIGA_PASSWORD_USUARIOS" "Contraseña para los usuarios nuevos (8 a 128 caracteres)"
if ($claveUsuarios.Length -lt 8 -or $claveUsuarios.Length -gt 128) { throw "La contraseña de los usuarios nuevos debe tener entre 8 y 128 caracteres." }

$login = Invoke-Siga "POST" "api/auth/login" @{ email = $EmailAdmin; password = $claveAdmin }
$script:token = $login.token
$claveAdmin = $null
$acceso = Invoke-Siga "GET" "api/auth/me"
if (-not $acceso.administradorGeneral) { throw "$EmailAdmin no es administrador general." }

$existentes = @(Invoke-Siga "GET" "api/empresas")
if ($existentes.Count -gt 0) { throw "Ya hay empresas cargadas. Ejecutá antes limpiar_siga_dev.ps1." }

Write-Host "Catálogos..."
$cultivos = @{}
foreach ($nombre in "Soja", "Maíz", "Trigo", "Sorgo") {
    $cultivos[$nombre] = (Invoke-Siga "POST" "api/cultivos" @{ nombre = $nombre }).id
}
$tiposTarea = @{}
foreach ($tipo in @(
        @{ codigo = "MONITOREO"; nombre = "Monitoreo" },
        @{ codigo = "PULVERIZACION"; nombre = "Pulverización" },
        @{ codigo = "SIEMBRA"; nombre = "Siembra" },
        @{ codigo = "FERTILIZACION"; nombre = "Fertilización" })) {
    $tiposTarea[$tipo.codigo] = (Invoke-Siga "POST" "api/tipos-tarea" $tipo).id
}
$tiposEvento = @{}
foreach ($tipo in @(
        @{ nombre = "Chinche"; categoria = "Plaga" },
        @{ nombre = "Yuyo colorado"; categoria = "Maleza" },
        @{ nombre = "Roya"; categoria = "Enfermedad" },
        @{ nombre = "Granizo"; categoria = "Climatico" })) {
    $tiposEvento[$tipo.nombre] = (Invoke-Siga "POST" "api/tipos-evento" $tipo).id
}

$empresas = @(
    @{
        nombre = "Estancia La Esperanza"; clave = "esperanza"; departamento = "Soriano"
        establecimientos = @(
            @{ nombre = "La Esperanza"; ubicacion = "Ruta 2 km 280, Mercedes, Soriano"; lat = -33.2524; lon = -58.0305 },
            @{ nombre = "El Bajo"; ubicacion = "Camino a Dolores, Soriano"; lat = -33.5310; lon = -58.2170 })
        cultivos = @("Soja", "Maíz")
    },
    @{
        nombre = "Agro Los Robles"; clave = "robles"; departamento = "Paysandú"
        establecimientos = @(
            @{ nombre = "Los Robles"; ubicacion = "Ruta 3 km 380, Paysandú"; lat = -32.3170; lon = -58.0750 },
            @{ nombre = "San Félix"; ubicacion = "Ruta 90, Guichón, Paysandú"; lat = -32.3550; lon = -57.2000 })
        cultivos = @("Trigo", "Sorgo")
    })

$resumen = @()
foreach ($datos in $empresas) {
    Write-Host "Empresa $($datos.nombre)..."
    $empresaId = (Invoke-Siga "POST" "api/empresas" @{ nombre = $datos.nombre }).id

    $roles = @{}
    foreach ($rol in @(Invoke-Siga "GET" "api/empresas/$empresaId/usuarios/roles-asignables")) { $roles[$rol.nombre] = $rol.rolId }
    $usuarios = @{}
    foreach ($u in @(
            @{ rol = "Operario"; email = "operario.$($datos.clave)@siga.local"; nombre = "Operario $($datos.departamento)" },
            @{ rol = "IngenieroAgronomo"; email = "ingeniero.$($datos.clave)@siga.local"; nombre = "Ingeniero agrónomo $($datos.departamento)" },
            @{ rol = "AdministradorEmpresa"; email = "admin.$($datos.clave)@siga.local"; nombre = "Administrador $($datos.nombre)" })) {
        $alta = Invoke-Siga "POST" "api/empresas/$empresaId/usuarios" @{ email = $u.email; rolId = $roles[$u.rol]; nombreCompleto = $u.nombre; password = $claveUsuarios }
        $usuarios[$u.rol] = $alta.usuarioId
        $resumen += "$($u.email) ($($u.rol), $($datos.nombre))"
    }

    $insumos = @{}
    foreach ($i in @(
            @{ nombre = "Glifosato 48%"; unidadMedida = "L" },
            @{ nombre = "Urea"; unidadMedida = "kg" },
            @{ nombre = "Semilla certificada"; unidadMedida = "kg" },
            @{ nombre = "Insecticida piretroide"; unidadMedida = "L" })) {
        $insumos[$i.nombre] = (Invoke-Siga "POST" "api/insumos" @{ empresaId = $empresaId; nombre = $i.nombre; unidadMedida = $i.unidadMedida }).id
    }
    $tractor = (Invoke-Siga "POST" "api/maquinarias" @{ empresaId = $empresaId; nombre = "Tractor John Deere 6110"; identificacion = "TR-$($datos.clave.ToUpper())-01" }).id
    $pulverizadora = (Invoke-Siga "POST" "api/maquinarias" @{ empresaId = $empresaId; nombre = "Pulverizadora Metalfor 3200"; identificacion = "PU-$($datos.clave.ToUpper())-01" }).id
    $sembradora = (Invoke-Siga "POST" "api/maquinarias" @{ empresaId = $empresaId; nombre = "Sembradora Agrometal"; identificacion = "SE-$($datos.clave.ToUpper())-01" }).id
    $contratista = (Invoke-Siga "POST" "api/contratistas" @{ empresaId = $empresaId; nombreORazonSocial = "Servicios Agrícolas $($datos.departamento)"; documentoORut = "21" + (Get-Random -Minimum 1000000000 -Maximum 1999999999); telefono = "099 123 456" }).id

    $numeroCampania = 0
    foreach ($est in $datos.establecimientos) {
        $establecimientoId = (Invoke-Siga "POST" "api/establecimientos" @{
                empresaId = $empresaId; nombre = $est.nombre; ubicacion = $est.ubicacion
                latitud = $est.lat; longitud = $est.lon; superficieHa = 450
            }).id
        Invoke-Siga "POST" "api/establecimientos/$establecimientoId/responsables" @{ usuarioId = $usuarios["IngenieroAgronomo"] } | Out-Null

        foreach ($p in @(@{ nombre = "Potrero 1"; dLat = 0.004; dLon = 0.0 }, @{ nombre = "Potrero 2"; dLat = -0.004; dLon = 0.005 })) {
            $lat = [Math]::Round($est.lat + $p.dLat, 6); $lon = [Math]::Round($est.lon + $p.dLon, 6)
            $potreroId = (Invoke-Siga "POST" "api/potreros" @{
                    establecimientoId = $establecimientoId; nombre = $p.nombre
                    limitesGeoJson = (New-Limites $lat $lon); superficieHa = 9.5
                }).id

            $cultivo = $datos.cultivos[$numeroCampania % 2]
            $ids = @($cultivos[$cultivo])
            if ($numeroCampania -eq 0) { $ids = @($cultivos[$datos.cultivos[0]], $cultivos[$datos.cultivos[1]]) }
            $campaniaId = (Invoke-Siga "POST" "api/campanias" @{ potreroId = $potreroId; fechaInicio = "2026-10-01"; cultivoIds = $ids }).id
            $numeroCampania++

            $evPlaga = (Invoke-Siga "POST" "api/eventos" @{
                    campaniaId = $campaniaId; tipoEventoId = $tiposEvento["Chinche"]
                    fechaHoraOcurrencia = "2026-11-05T10:30:00-03:00"; latitud = [Math]::Round($lat + 0.0004, 6); longitud = [Math]::Round($lon - 0.0003, 6)
                    descripcion = "Chinches en la cabecera norte, unas 3 por metro."
                }).id
            Invoke-Siga "POST" "api/eventos" @{
                campaniaId = $campaniaId; tipoEventoId = $tiposEvento["Yuyo colorado"]
                fechaHoraOcurrencia = "2026-11-12T16:00:00-03:00"; latitud = [Math]::Round($lat - 0.0005, 6); longitud = [Math]::Round($lon + 0.0006, 6)
                descripcion = "Manchón de yuyo colorado cerca del bebedero."
            } | Out-Null

            Invoke-Siga "POST" "api/tareas" @{
                campaniaId = $campaniaId; tipoTareaId = $tiposTarea["MONITOREO"]; descripcion = "Recorrer el potrero y contar plantas por metro."
                latitud = $lat; longitud = $lon; superficieObjetivoHa = 9.5; fechaHoraCreacion = "2026-11-20T08:00:00-03:00"
            } | Out-Null

            $t2 = (Invoke-Siga "POST" "api/tareas" @{
                    campaniaId = $campaniaId; tipoTareaId = $tiposTarea["PULVERIZACION"]; eventoOrigenId = $evPlaga
                    descripcion = "Aplicar insecticida en todo el potrero."; superficieObjetivoHa = 9.5; fechaHoraCreacion = "2026-11-06T08:00:00-03:00"
                }).id
            Invoke-Siga "POST" "api/ejecuciones" @{
                tareaId = $t2; fechaHoraRealizacion = "2026-11-07T09:00:00-03:00"; realizadaPorId = $usuarios["Operario"]
                superficieTrabajadaHa = 5; observaciones = "Se aplicó la mitad norte; falta la mitad sur."
                insumosUtilizados = @(@{ insumoId = $insumos["Insecticida piretroide"]; cantidad = 2.4 }); maquinariaUtilizadaIds = @($pulverizadora)
            } | Out-Null

            $t3 = (Invoke-Siga "POST" "api/tareas" @{
                    campaniaId = $campaniaId; tipoTareaId = $tiposTarea["SIEMBRA"]; descripcion = "Siembra directa de $cultivo."
                    latitud = $lat; longitud = $lon; superficieObjetivoHa = 9.5; fechaHoraCreacion = "2026-10-02T08:00:00-03:00"
                }).id
            Invoke-Siga "POST" "api/ejecuciones" @{
                tareaId = $t3; fechaHoraRealizacion = "2026-10-03T08:30:00-03:00"; realizadaPorId = $usuarios["Operario"]
                superficieTrabajadaHa = 9.5; observaciones = "Siembra completa, buena humedad."
                insumosUtilizados = @(@{ insumoId = $insumos["Semilla certificada"]; cantidad = 700 }); maquinariaUtilizadaIds = @($tractor, $sembradora)
            } | Out-Null
            Invoke-Siga "PUT" "api/tareas/$t3/costo" @{ costoTotal = 1850.50 } | Out-Null
            Invoke-Siga "POST" "api/tareas/$t3/finalizar" | Out-Null

            $t4 = (Invoke-Siga "POST" "api/tareas" @{
                    campaniaId = $campaniaId; tipoTareaId = $tiposTarea["FERTILIZACION"]; descripcion = "Refertilizar con urea."
                    latitud = $lat; longitud = $lon; superficieObjetivoHa = 9.5; fechaHoraCreacion = "2026-11-01T08:00:00-03:00"
                }).id
            Invoke-Siga "PUT" "api/tareas/$t4/costo" @{ costoTotal = 0 } | Out-Null
            Invoke-Siga "POST" "api/tareas/$t4/cancelar" @{ motivo = "Las lluvias hicieron innecesaria la refertilización." } | Out-Null

            Invoke-Siga "POST" "api/tareas" @{
                campaniaId = $campaniaId; tipoTareaId = $tiposTarea["PULVERIZACION"]; contratistaId = $contratista
                descripcion = "Control de malezas con glifosato (contratista)."; latitud = $lat; longitud = $lon
                superficieObjetivoHa = 9.5; fechaHoraCreacion = "2026-11-13T08:00:00-03:00"
            } | Out-Null
        }
    }
}

Write-Host ""
Write-Host "Datos de prueba cargados. Usuarios nuevos (todos con la contraseña común que ingresaste):"
$resumen | ForEach-Object { Write-Host "  $_" }
