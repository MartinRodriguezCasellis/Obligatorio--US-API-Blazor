using AplicacionBlazor.Components;

using AplicacionBlazor.Estado;
using AplicacionBlazor.Interfaces;
using AplicacionBlazor.Services;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddHubOptions(options => options.MaximumReceiveMessageSize = 512 * 1024);
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<SesionWeb>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<SesionWeb>());
builder.Services.AddScoped<EdicionPendiente>();
builder.Services.Configure<OpcionesMapa>(builder.Configuration.GetSection("Mapa"));

void ConfigurarApi(IServiceProvider services, HttpClient http)
{
    var apiUrl = services.GetRequiredService<IConfiguration>()["Api:BaseUrl"];
    if (!Uri.TryCreate(apiUrl, UriKind.Absolute, out var apiUri) ||
        (apiUri.Scheme != Uri.UriSchemeHttps && apiUri.Scheme != Uri.UriSchemeHttp))
        throw new InvalidOperationException("Configurá Api:BaseUrl con una dirección HTTP o HTTPS válida.");
    http.BaseAddress = new Uri(apiUri.AbsoluteUri.TrimEnd('/') + "/");
    http.Timeout = TimeSpan.FromSeconds(20);
}
builder.Services.AddHttpClient<IAuthApiService, AuthApiService>(ConfigurarApi).RemoveAllLoggers();
builder.Services.AddHttpClient<IEstablecimientosApiService, EstablecimientosApiService>(ConfigurarApi).RemoveAllLoggers();
builder.Services.AddHttpClient<IPotrerosApiService, PotrerosApiService>(ConfigurarApi).RemoveAllLoggers();
builder.Services.AddHttpClient<ICampaniasApiService, CampaniasApiService>(ConfigurarApi).RemoveAllLoggers();
builder.Services.AddHttpClient<ICultivosApiService, CultivosApiService>(ConfigurarApi).RemoveAllLoggers();
builder.Services.AddHttpClient<IEventosApiService, EventosApiService>(ConfigurarApi).RemoveAllLoggers();
builder.Services.AddHttpClient<ITiposEventoApiService, TiposEventoApiService>(ConfigurarApi).RemoveAllLoggers();
builder.Services.AddHttpClient<ITiposTareaApiService, TiposTareaApiService>(ConfigurarApi).RemoveAllLoggers();
builder.Services.AddHttpClient<IUsuariosEmpresaApiService, UsuariosEmpresaApiService>(ConfigurarApi).RemoveAllLoggers();
builder.Services.AddHttpClient<IContratistasApiService, ContratistasApiService>(ConfigurarApi).RemoveAllLoggers();
builder.Services.AddHttpClient<IInsumosApiService, InsumosApiService>(ConfigurarApi).RemoveAllLoggers();
builder.Services.AddHttpClient<IMaquinariasApiService, MaquinariasApiService>(ConfigurarApi).RemoveAllLoggers();
builder.Services.AddHttpClient<ITareasApiService, TareasApiService>(ConfigurarApi).RemoveAllLoggers();
builder.Services.AddHttpClient<IEjecucionesApiService, EjecucionesApiService>(ConfigurarApi).RemoveAllLoggers();
builder.Services.AddHttpClient<IRecursosTareaApiService, RecursosTareaApiService>(ConfigurarApi).RemoveAllLoggers();
builder.Services.AddHttpClient<IEvaluacionesApiService, EvaluacionesApiService>(ConfigurarApi).RemoveAllLoggers();
builder.Services.AddHttpClient<ICosechasApiService, CosechasApiService>(ConfigurarApi).RemoveAllLoggers();
builder.Services.AddHttpClient<IFotografiasApiService, FotografiasApiService>(ConfigurarApi).RemoveAllLoggers();
builder.Services.AddHttpClient<IEmpresasApiService, EmpresasApiService>(ConfigurarApi).RemoveAllLoggers();
builder.Services.AddHttpClient<IResponsablesApiService, ResponsablesApiService>(ConfigurarApi).RemoveAllLoggers();
builder.Services.AddHttpClient<IHistoriaCampaniaApiService, HistoriaCampaniaApiService>(ConfigurarApi).RemoveAllLoggers();
builder.Services.AddHttpClient<ICostosProduccionApiService, CostosProduccionApiService>(ConfigurarApi).RemoveAllLoggers();
builder.Services.AddHttpClient<IProblemasTratamientosApiService, ProblemasTratamientosApiService>(ConfigurarApi).RemoveAllLoggers();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
