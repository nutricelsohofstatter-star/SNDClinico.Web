
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using SNDClinico.Web.Components;
using SNDClinico.Web.Components.Security;
using SNDClinico.Web.Data;

var builder = WebApplication.CreateBuilder(args);

// =====================================================
// CONEXÃO COM O POSTGRESQL
// =====================================================

var connectionString =
    builder.Configuration.GetConnectionString("SndDatabase");

if (string.IsNullOrWhiteSpace(connectionString))
{
    var databaseUrl =
        Environment.GetEnvironmentVariable("DATABASE_URL");

    if (!string.IsNullOrWhiteSpace(databaseUrl))
    {
        connectionString = ConverterDatabaseUrl(databaseUrl);
    }
}

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "A conexão com o PostgreSQL não foi configurada. " +
        "Configure ConnectionStrings:SndDatabase ou DATABASE_URL.");
}

// =====================================================
// ENTITY FRAMEWORK CORE
// =====================================================

builder.Services.AddDbContext<SndDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});

// =====================================================
// DATA PROTECTION
// =====================================================

builder.Services
    .AddDataProtection()
    .SetApplicationName("SNDClinico")
    .PersistKeysToDbContext<SndDbContext>();

// =====================================================
// ASP.NET CORE IDENTITY
// =====================================================

builder.Services
    .AddIdentity<SndIdentityUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;

        options.Password.RequiredLength = 12;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = true;

        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan =
            TimeSpan.FromMinutes(15);

        options.Lockout.AllowedForNewUsers = true;

        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<SndDbContext>()
    .AddDefaultTokenProviders();

// =====================================================
// CONFIGURAÇÃO DOS COOKIES
// =====================================================

builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "SNDClinico.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Lax;

    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;

    options.LoginPath = "/acesso";
    options.AccessDeniedPath = "/acesso";
});

// =====================================================
// AUTORIZAÇÃO
// =====================================================

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = options.DefaultPolicy;
});

builder.Services.AddCascadingAuthenticationState();

// =====================================================
// LIMITAÇÃO DE TENTATIVAS DE LOGIN
// =====================================================

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddFixedWindowLimiter("acesso", limiter =>
    {
        limiter.PermitLimit = 10;
        limiter.Window = TimeSpan.FromMinutes(5);
        limiter.QueueLimit = 0;
        limiter.AutoReplenishment = true;
    });
});

// =====================================================
// BLAZOR
// =====================================================

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// =====================================================
// CONSTRUÇÃO DA APLICAÇÃO
// =====================================================

var app = builder.Build();

// =====================================================
// MIGRACOES DO BANCO DE DADOS
// Aplica somente migrations pendentes do EF Core.
// As migrations clínicas são aditivas e preservam os dados existentes.
// =====================================================

await using (var migrationScope = app.Services.CreateAsyncScope())
{
    var db = migrationScope.ServiceProvider.GetRequiredService<SndDbContext>();
    await db.Database.MigrateAsync();
}


// =====================================================
// PIPELINE HTTP
// =====================================================

if (!app.Environment.IsDevelopment())
{
    // Não reexecutar uma rota protegida em uma falha de acesso anônima.
    // O middleware registra a exceção no servidor; a resposta não expõe detalhes.
    app.UseExceptionHandler(errorApp =>
    {
        errorApp.Run(async context =>
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "text/html; charset=utf-8";
            context.Response.Headers.CacheControl = "no-store";
            await context.Response.WriteAsync("""
                <!DOCTYPE html>
                <html lang="pt-BR">
                <head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
                <title>SND Hospitalar | Falha temporária</title>
                <style>body{margin:0;background:#f2f5f8;color:#183047;font:16px system-ui,sans-serif;display:grid;place-items:center;min-height:100vh}main{margin:20px;padding:32px;max-width:540px;background:white;border:1px solid #dce5ec;border-radius:16px}h1{font-size:24px}p{line-height:1.6}a{display:inline-block;margin-top:12px;color:#07536d;font-weight:600}</style>
                </head><body><main><h1>Não foi possível concluir a solicitação.</h1>
                <p>Ocorreu uma falha no sistema. Tente acessar novamente. Se o problema continuar, informe a equipe responsável.</p>
                <a href="/acesso">Voltar ao acesso</a></main></body></html>
                """);
        });
    });
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute(
    "/not-found",
    createScopeForStatusCodePages: true);

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseRateLimiter();

app.UseAuthorization();

app.UseAntiforgery();

// =====================================================
// ENDPOINTS DE AUTENTICAÇÃO
// =====================================================

app.MapSndAccount();

// =====================================================
// ARQUIVOS E COMPONENTES
// =====================================================

app.MapStaticAssets();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// =====================================================
// CRIAÇÃO DA CONTA INICIAL
// =====================================================

await AccountEndpoints.CriarContaInicialAsync(
    app.Services,
    app.Configuration,
    app.Logger);

// =====================================================
// INICIALIZAÇÃO
// =====================================================

app.Run();

// =====================================================
// CONVERSÃO DA URL DO RENDER PARA CONNECTION STRING
// =====================================================

static string ConverterDatabaseUrl(string databaseUrl)
{
    if (!Uri.TryCreate(
        databaseUrl,
        UriKind.Absolute,
        out var uri))
    {
        throw new InvalidOperationException(
            "A variável DATABASE_URL não contém uma URL PostgreSQL válida.");
    }

    var usuarioSenha = uri.UserInfo.Split(':', 2);

    if (usuarioSenha.Length != 2)
    {
        throw new InvalidOperationException(
            "A URL PostgreSQL não contém usuário e senha válidos.");
    }

    var connection = new NpgsqlConnectionStringBuilder
    {
        Host = uri.Host,
        Port = uri.IsDefaultPort ? 5432 : uri.Port,
        Database = Uri.UnescapeDataString(
            uri.AbsolutePath.Trim('/')),
        Username = Uri.UnescapeDataString(usuarioSenha[0]),
        Password = Uri.UnescapeDataString(usuarioSenha[1]),
        SslMode = SslMode.Require,
        Pooling = true,
        Timeout = 15,
        CommandTimeout = 30
    };

    return connection.ConnectionString;
}
