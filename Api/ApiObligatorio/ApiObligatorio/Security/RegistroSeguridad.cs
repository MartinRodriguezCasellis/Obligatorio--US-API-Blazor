using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.Threading.RateLimiting;
using ApiObligatorio.Interfaces;
using ApiObligatorio.Models;
using ApiObligatorio.Repositories;
using ApiObligatorio.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ApiObligatorio.Security;
public static class RegistroSeguridad
{
    public static IServiceCollection AddAccesos(this IServiceCollection services)
    {
        services.TryAddSingleton(TimeProvider.System);
        services.AddHttpContextAccessor();
        services.AddScoped<IUsuarioActual, UsuarioActual>();
        services.AddScoped<IPermisosRepository, PermisosRepository>();
        services.AddScoped<IPermisosService, PermisosService>();
        services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
        services.AddScoped<IAccesoRepository, AccesoRepository>();
        services.AddScoped<IAuditoriaRepository, AuditoriaRepository>();
        services.AddScoped<IAuditoriaService, AuditoriaService>();
        services.AddScoped<IBootstrapService, BootstrapService>();
        return services;
    }
    public static IServiceCollection AddSeguridadHttp(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtOpciones>().Bind(configuration.GetSection("Jwt")).Validate(o => o.EsValida(),
            "Configurar Jwt:Issuer, Jwt:Audience, Jwt:SigningKey (Base64 aleatoria de al menos 32 bytes) y ExpirationMinutes entre 1 y 1440.").ValidateOnStart();
        services.AddSingleton<HashAusente>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUsuariosEmpresaService, UsuariosEmpresaService>();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme).Configure<IOptions<JwtOpciones>>((options, jwt) =>
        {
            var o = jwt.Value;
            options.MapInboundClaims = false;
            options.IncludeErrorDetails = false;
            options.RequireHttpsMetadata = true;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true, IssuerSigningKey = new SymmetricSecurityKey(Convert.FromBase64String(o.SigningKey)),
                ValidateIssuer = true, ValidIssuer = o.Issuer, ValidateAudience = true, ValidAudience = o.Audience,
                ValidateLifetime = true, RequireExpirationTime = true, RequireSignedTokens = true,
                ValidAlgorithms = [SecurityAlgorithms.HmacSha256], ValidTypes = ["JWT"], ClockSkew = TimeSpan.Zero,
                NameClaimType = JwtRegisteredClaimNames.Sub
            };
            options.Events = new JwtBearerEvents
            {
                OnTokenValidated = async context =>
                {
                    if (!int.TryParse(context.Principal?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, NumberStyles.None,
                            CultureInfo.InvariantCulture, out var id) || id <= 0 ||
                        await context.HttpContext.RequestServices.GetRequiredService<IAccesoRepository>()
                            .PorIdAsync(id, context.HttpContext.RequestAborted) is not { Activo: true })
                        context.Fail("Identidad no disponible.");
                },
                OnChallenge = async context =>
                {
                    context.HandleResponse();
                    context.Response.StatusCode = 401;
                    context.Response.Headers.WWWAuthenticate = "Bearer";
                    await context.Response.WriteAsJsonAsync(new ProblemDetails { Status = 401, Title = "Autenticación requerida." },
                        options: null, contentType: "application/problem+json", cancellationToken: context.HttpContext.RequestAborted);
                },
                OnForbidden = async context =>
                {
                    context.Response.StatusCode = 403;
                    await context.Response.WriteAsJsonAsync(new ProblemDetails { Status = 403, Title = "Acceso denegado." },
                        options: null, contentType: "application/problem+json", cancellationToken: context.HttpContext.RequestAborted);
                }
            };
        });
        services.AddAuthorization(options =>
        {
            options.FallbackPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser().Build();
            options.AddPolicy(RolesSiga.GeneralVigente, policy =>
                policy.RequireAuthenticatedUser().RequireAssertion(async context =>
                {
                    if (context.Resource is not HttpContext http ||
                        !int.TryParse(context.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out var usuarioId)) return false;
                    return await http.RequestServices.GetRequiredService<IAccesoRepository>()
                        .EsGeneralAsync(usuarioId, http.RequestAborted);
                }));
            options.AddPolicy(RolesSiga.RestablecerContrasena, policy =>
                policy.RequireAuthenticatedUser().RequireAssertion(async context =>
                {
                    if (context.Resource is not HttpContext http ||
                        !int.TryParse(context.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out var usuarioId)) return false;
                    return await http.RequestServices.GetRequiredService<IAccesoRepository>()
                        .EsGeneralAsync(usuarioId, http.RequestAborted);
                }));
            options.AddPolicy(RolesSiga.AdministrarUsuarios, policy =>
            policy.RequireAuthenticatedUser().RequireAssertion(async context =>
            {
                if (context.Resource is not HttpContext http ||
                    !int.TryParse(http.Request.RouteValues["empresaId"]?.ToString(), out var empresaId) || empresaId <= 0 ||
                    !int.TryParse(context.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out var usuarioId)) return false;
                return await http.RequestServices.GetRequiredService<IAccesoRepository>()
                    .PuedeAdministrarAsync(usuarioId, empresaId, http.RequestAborted);
            }));
        });
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = 429;
            options.AddPolicy("login", http => RateLimitPartition.GetFixedWindowLimiter(
                http.Connection.RemoteIpAddress?.ToString() ?? "local",
                _ => new FixedWindowRateLimiterOptions { PermitLimit = 5, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
            options.OnRejected = async (context, ct) =>
            {
                context.HttpContext.Response.Headers.RetryAfter = "60";
                await context.HttpContext.Response.WriteAsJsonAsync(new ProblemDetails { Status = 429, Title = "Demasiados intentos. Intente más tarde." },
                    options: null, contentType: "application/problem+json", cancellationToken: ct);
            };
        });
        return services;
    }
}

