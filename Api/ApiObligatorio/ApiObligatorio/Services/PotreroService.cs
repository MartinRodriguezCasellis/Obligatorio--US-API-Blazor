using ApiObligatorio.Exceptions;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using ApiObligatorio.DTOs.Potrero;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using NetTopologySuite.Geometries;
using NetTopologySuite.Operation.Valid;

namespace ApiObligatorio.Services;

public sealed class PotreroService(
    IPotreroRepository potreroRepository,
    IEstablecimientoRepository establecimientoRepository, IPermisosService permisos, IAuditoriaService auditoria) : IPotreroService
{
    private static readonly GeometryFactory Geometrias = new(new PrecisionModel(), 4326);

    public async Task<IReadOnlyList<PotreroDto>> ListarAsync(
        int establecimientoId, CancellationToken cancellationToken)
    {
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Establecimiento, establecimientoId, OperacionEmpresa.Leer, cancellationToken);
        var potreros = await potreroRepository.ListarActivosPorEstablecimientoAsync(
            establecimientoId, cancellationToken);
        return potreros.Select(Mapear).ToList();
    }

    public async Task<PotreroDto?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken)
    {
        await permisos.ExigirRecursoAsync(RecursoEmpresa.Potrero, id, OperacionEmpresa.Leer, cancellationToken);
        var potrero = await potreroRepository.ObtenerPorIdAsync(id, cancellationToken);
        return potrero is null ? null : Mapear(potrero);
    }

    public async Task<PotreroDto?> CrearAsync(CrearPotreroDto dto, CancellationToken cancellationToken)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(cancellationToken);
        var empresaId = await permisos.ExigirRecursoAsync(RecursoEmpresa.Establecimiento, dto.EstablecimientoId, OperacionEmpresa.Administrar, cancellationToken);
        var limites = ValidarLimites(dto.LimitesGeoJson, cancellationToken);
        var establecimiento = await establecimientoRepository.ObtenerPorIdAsync(
            dto.EstablecimientoId, cancellationToken);
        if (establecimiento is null || !establecimiento.Activo)
        {
            return null;
        }

        var potrero = new Potrero
        {
            EstablecimientoId = dto.EstablecimientoId,
            Nombre = dto.Nombre,
            LimitesGeoJson = limites,
            SuperficieHa = dto.SuperficieHa,
            Activo = true
        };
        await potreroRepository.AgregarAsync(potrero, cancellationToken);
        var respuesta = Mapear(potrero);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresaId, "Potrero", potrero.Id, null, respuesta, cancellationToken);
        await transaccion.ConfirmarAsync(cancellationToken);
        return respuesta;
    }

    public async Task<bool> ActualizarAsync(int id, ActualizarPotreroDto dto, CancellationToken cancellationToken)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(cancellationToken);
        var empresaId = await permisos.ExigirRecursoAsync(RecursoEmpresa.Potrero, id, OperacionEmpresa.Administrar, cancellationToken);
        var limites = ValidarLimites(dto.LimitesGeoJson, cancellationToken);
        var potrero = await potreroRepository.ObtenerPorIdAsync(id, cancellationToken);
        if (potrero is null)
        {
            return false;
        }

        var antes = Mapear(potrero);
        potrero.Nombre = dto.Nombre;
        potrero.LimitesGeoJson = limites;
        potrero.SuperficieHa = dto.SuperficieHa;
        await potreroRepository.GuardarCambiosAsync(cancellationToken);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresaId, "Potrero", potrero.Id, antes, Mapear(potrero), cancellationToken);
        await transaccion.ConfirmarAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DarDeBajaAsync(int id, CancellationToken cancellationToken)
    {
        await using var transaccion = await permisos.IniciarEscrituraAsync(cancellationToken);
        var empresaId = await permisos.ExigirRecursoAsync(RecursoEmpresa.Potrero, id, OperacionEmpresa.Administrar, cancellationToken);
        var potrero = await potreroRepository.ObtenerPorIdAsync(id, cancellationToken);
        if (potrero is null)
        {
            return false;
        }

        var antes = Mapear(potrero);
        potrero.Activo = false;
        await potreroRepository.GuardarCambiosAsync(cancellationToken);
        await auditoria.CambioNegocioAsync(permisos.UsuarioId, empresaId, "Potrero", potrero.Id, antes, Mapear(potrero), cancellationToken);
        await transaccion.ConfirmarAsync(cancellationToken);
        return true;
    }

    private static string ValidarLimites(JsonElement? limites, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (limites is not { ValueKind: JsonValueKind.Object } json ||
            !json.TryGetProperty("type", out var tipo) || tipo.ValueKind != JsonValueKind.String ||
            tipo.GetString() != "Polygon" ||
            !json.TryGetProperty("coordinates", out var coordenadas) ||
            coordenadas.ValueKind != JsonValueKind.Array || coordenadas.GetArrayLength() == 0)
        {
            throw LimitesInvalidos("Los límites deben ser un objeto GeoJSON Polygon con un anillo exterior.");
        }

        if (json.EnumerateObject().Count(propiedad => propiedad.NameEquals("type")) != 1 ||
            json.EnumerateObject().Count(propiedad => propiedad.NameEquals("coordinates")) != 1)
        {
            throw LimitesInvalidos("Los miembros type y coordinates no pueden estar repetidos.");
        }

        var anillos = new List<LinearRing>();
        foreach (var anillo in coordenadas.EnumerateArray())
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (anillo.ValueKind != JsonValueKind.Array || anillo.GetArrayLength() < 4)
            {
                throw LimitesInvalidos("Cada anillo debe tener al menos cuatro posiciones.");
            }

            var puntos = new Coordinate[anillo.GetArrayLength()];
            for (var indice = 0; indice < puntos.Length; indice++)
            {
                var posicion = anillo[indice];
                if (posicion.ValueKind != JsonValueKind.Array || posicion.GetArrayLength() != 2 ||
                    !LeerCoordenada(posicion[0], 180, out var longitud) ||
                    !LeerCoordenada(posicion[1], 90, out var latitud))
                {
                    throw LimitesInvalidos(
                        "Cada posición debe contener [longitud, latitud] numéricas y finitas, dentro de [-180, 180] y [-90, 90].");
                }

                puntos[indice] = new Coordinate(longitud, latitud);
            }

            if (!JsonElement.DeepEquals(anillo[0], anillo[puntos.Length - 1]))
            {
                throw LimitesInvalidos("Cada anillo debe cerrar repitiendo exactamente su primera posición.");
            }

            anillos.Add(Geometrias.CreateLinearRing(puntos));
        }

        var poligono = Geometrias.CreatePolygon(anillos[0], anillos.Skip(1).ToArray());
        var valido = new IsValidOp(poligono).IsValid;
        cancellationToken.ThrowIfCancellationRequested();
        if (!valido)
        {
            throw LimitesInvalidos("El polígono tiene una geometría inválida: revise cruces, anillos y huecos.");
        }

        return json.GetRawText();
    }

    private static bool LeerCoordenada(JsonElement valor, double limite, out double coordenada)
    {
        coordenada = 0;
        return valor.ValueKind == JsonValueKind.Number && valor.TryGetDouble(out coordenada) &&
            double.IsFinite(coordenada) && coordenada >= -limite && coordenada <= limite;
    }

    private static ValidationException LimitesInvalidos(string mensaje) =>
        new(new ValidationResult(mensaje, [nameof(CrearPotreroDto.LimitesGeoJson)]), null, null);

    private static PotreroDto Mapear(Potrero potrero)
    {
        using var documento = JsonDocument.Parse(potrero.LimitesGeoJson);
        return new PotreroDto(potrero.Id, potrero.EstablecimientoId, potrero.Nombre,
            documento.RootElement.Clone(), potrero.SuperficieHa, potrero.Activo);
    }
}
