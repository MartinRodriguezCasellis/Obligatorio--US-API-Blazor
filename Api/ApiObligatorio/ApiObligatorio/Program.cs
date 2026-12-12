using ApiObligatorio.Data;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Repositories;
using ApiObligatorio.Services;
using ApiObligatorio.Security;
using Microsoft.EntityFrameworkCore;

var bootstrap = args.Contains("bootstrap-admin", StringComparer.Ordinal);
if (bootstrap && (args.Length != 1 || args[0] != "bootstrap-admin"))
{
    Console.Error.WriteLine("bootstrap-admin no acepta argumentos adicionales; usar secretos o variables de entorno.");
    Environment.ExitCode = 2;
    return;
}
var builder = WebApplication.CreateBuilder(args.Where(a => a != "bootstrap-admin").ToArray());
if (bootstrap) builder.Logging.ClearProviders();

builder.Services.AddDbContext<SigaDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("SigaDb")
        ?? throw new InvalidOperationException("Falta configurar ConnectionStrings:SigaDb.");
    options.UseMySQL(connectionString);
});

builder.Services.AddScoped<IEmpresaRepository, EmpresaRepository>();
builder.Services.AddScoped<IEstablecimientoRepository, EstablecimientoRepository>();
builder.Services.AddScoped<IPotreroRepository, PotreroRepository>();
builder.Services.AddScoped<IEmpresaService, EmpresaService>();
builder.Services.AddScoped<IEstablecimientoService, EstablecimientoService>();
builder.Services.AddScoped<IEstablecimientoResponsableRepository, EstablecimientoResponsableRepository>();
builder.Services.AddScoped<IEstablecimientoResponsableService, EstablecimientoResponsableService>();
builder.Services.AddScoped<IHistoriaCampaniaRepository, HistoriaCampaniaRepository>();
builder.Services.AddScoped<IHistoriaCampaniaService, HistoriaCampaniaService>();
builder.Services.AddScoped<ICostosProduccionRepository, CostosProduccionRepository>();
builder.Services.AddScoped<ICostosProduccionService, CostosProduccionService>();
builder.Services.AddScoped<IProblemasTratamientosRepository, ProblemasTratamientosRepository>();
builder.Services.AddScoped<IProblemasTratamientosService, ProblemasTratamientosService>();
builder.Services.AddScoped<IPotreroService, PotreroService>();
builder.Services.AddScoped<ICultivoRepository, CultivoRepository>();
builder.Services.AddScoped<ICultivoService, CultivoService>();
builder.Services.AddScoped<ITipoTareaRepository, TipoTareaRepository>();
builder.Services.AddScoped<ITipoTareaService, TipoTareaService>();
builder.Services.AddScoped<ITipoEventoRepository, TipoEventoRepository>();
builder.Services.AddScoped<ITipoEventoService, TipoEventoService>();
builder.Services.AddScoped<IContratistaRepository, ContratistaRepository>();
builder.Services.AddScoped<IContratistaService, ContratistaService>();
builder.Services.AddScoped<IInsumoRepository, InsumoRepository>();
builder.Services.AddScoped<IInsumoService, InsumoService>();
builder.Services.AddScoped<IMaquinariaRepository, MaquinariaRepository>();
builder.Services.AddScoped<IMaquinariaService, MaquinariaService>();
builder.Services.AddScoped<ICampaniaRepository, CampaniaRepository>();
builder.Services.AddScoped<ICampaniaService, CampaniaService>();
builder.Services.AddScoped<IEventoRepository, EventoRepository>();
builder.Services.AddScoped<IEventoService, EventoService>();
builder.Services.AddScoped<ITareaRepository, TareaRepository>();
builder.Services.AddScoped<ICosechaRepository, CosechaRepository>();
builder.Services.AddScoped<ICosechaService, CosechaService>();
builder.Services.AddScoped<ITareaService, TareaService>();
builder.Services.AddScoped<IEjecucionRepository, EjecucionRepository>();
builder.Services.AddScoped<IEjecucionService, EjecucionService>();
builder.Services.AddScoped<IEvaluacionRepository, EvaluacionRepository>();
builder.Services.AddScoped<IEvaluacionService, EvaluacionService>();
builder.Services.AddScoped<IFotografiaRepository, FotografiaRepository>();
builder.Services.AddScoped<IFotografiaService, FotografiaService>();
builder.Services.AddHttpClient<AlmacenamientoFotografiasUploadThing>(http => http.Timeout = TimeSpan.FromSeconds(60))
    .RemoveAllLoggers()
    .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false, UseCookies = false });
builder.Services.AddScoped<IAlmacenamientoFotografias>(p => p.GetRequiredService<AlmacenamientoFotografiasUploadThing>());
builder.Services.AddScoped<IRecursosTareaRepository, RecursosTareaRepository>();
builder.Services.AddScoped<IRecursosTareaService, RecursosTareaService>();
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddAccesos();
if (!bootstrap) builder.Services.AddSeguridadHttp(builder.Configuration);
builder.Services.AddOpenApi();

var app = builder.Build();

if (bootstrap)
{
    try
    {
        await using var scope = app.Services.CreateAsyncScope();
        var creado = await scope.ServiceProvider.GetRequiredService<IBootstrapService>().InicializarAsync(CancellationToken.None);
        Console.WriteLine(creado ? "Inicialización completada." : "La inicialización ya existe; no se realizaron cambios.");
    }
    catch (Exception)
    {
        Console.Error.WriteLine("Inicialización rechazada. Revisar entorno, habilitación, configuración o datos incompatibles.");
        Environment.ExitCode = 2;
    }
    await app.DisposeAsync();
    return;
}

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.Use(async (context, next) =>
{
    if (!context.Request.IsHttps && !app.Environment.IsDevelopment() && !app.Environment.IsEnvironment("Testing"))
    {
        context.Response.StatusCode = 400;
        await context.Response.WriteAsJsonAsync(new Microsoft.AspNetCore.Mvc.ProblemDetails
            { Status = 400, Title = "Se requiere HTTPS." }, options: null, contentType: "application/problem+json",
            cancellationToken: context.RequestAborted);
        return;
    }
    await next(context);
});
app.UseRouting();
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }
