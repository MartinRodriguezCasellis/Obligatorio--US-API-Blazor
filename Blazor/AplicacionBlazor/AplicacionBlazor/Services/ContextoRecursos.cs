using System.Net;
using AplicacionBlazor.Estado;

namespace AplicacionBlazor.Services;

internal static class ContextoRecursos
{
    public static void Exigir(SesionWeb sesion, int empresaId, long revision, bool gestionar = false)
    {
        if (!sesion.Autenticada) throw new ApiException("Ingresá nuevamente para continuar.", HttpStatusCode.Unauthorized);
        if (empresaId <= 0 || sesion.EmpresaActual?.EmpresaId != empresaId || sesion.Revision != revision) throw NoDisponible();
        if (gestionar && !sesion.PuedeGestionarRecursos)
            throw new ApiException("Solo AG/AE autorizados pueden gestionar recursos de esta empresa.", HttpStatusCode.Forbidden);
    }
    public static ApiException NoDisponible() => new("El recurso no está disponible en la empresa seleccionada.", HttpStatusCode.NotFound);
}
