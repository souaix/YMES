using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using MES.Api.Data;
using Npgsql;
using YMes.Api.Data;
using YMes.Api.Endpoints;
using YMes.Api.Quality;
using YMes.Api.Security;

var builder = WebApplication.CreateBuilder(args);

var ymesEnvironment = builder.Configuration["YMES_ENVIRONMENT"] ?? builder.Environment.EnvironmentName;
var localDemoAuth = builder.Configuration.GetValue<bool>("YMES_LOCAL_DEMO_AUTH");
if (localDemoAuth)
{
    builder.Logging.ClearProviders();
    builder.Logging.AddConsole();
}
if (localDemoAuth &&
    (!builder.Environment.IsDevelopment() || string.Equals(ymesEnvironment, "production", StringComparison.OrdinalIgnoreCase)))
{
    throw new InvalidOperationException("YMES_LOCAL_DEMO_AUTH can only be enabled in a non-production Development environment.");
}
var connectionString = builder.Configuration.GetConnectionString("YMes") ??
                       builder.Configuration["YMES_DATABASE_URL"];
var localDemoQaDatabase = false;
builder.Services.AddDataProtection();
builder.Services.AddSingleton<YMes.Api.Wip.Wp507VersionTokens>();
builder.Services.AddSingleton<YMes.Api.Wip.Wp303VersionTokens>();
if (!localDemoAuth && string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Set ConnectionStrings__YMes or YMES_DATABASE_URL through the deployment secret store.");
}
var dataProtectionPath = builder.Configuration["YMES_DATA_PROTECTION_PATH"];
if (!builder.Environment.IsDevelopment() && string.IsNullOrWhiteSpace(dataProtectionPath))
{
    throw new InvalidOperationException(
        "Set YMES_DATA_PROTECTION_PATH to persistent, access-controlled storage outside the release directory.");
}

if (!string.IsNullOrWhiteSpace(dataProtectionPath))
{
    Directory.CreateDirectory(dataProtectionPath);
    builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(dataProtectionPath));
}

if (!localDemoAuth)
{
    var dataSource = NpgsqlDataSource.Create(connectionString!);
    builder.Services.AddSingleton(dataSource);
    builder.Services.AddSingleton<AuthRepository>();
    builder.Services.AddSingleton<NavigationRepository>();
    builder.Services.AddSingleton<IYmesQc112FileStorage, LocalYmesQc112FileStorage>();
    builder.Services.AddSingleton<Qc112Repository>();
    builder.Services.AddSingleton<Qc201Repository>();
    builder.Services.AddSingleton<Qc202Repository>();
    builder.Services.AddSingleton<YMes.Api.Operations.Op105Repository>();
    builder.Services.AddSingleton<YMes.Api.Operations.OpB02Repository>();
    builder.Services.AddSingleton<YMes.Api.Operations.OpB03Repository>();
    builder.Services.AddSingleton<YMes.Api.Enterprise.Et101Repository>();
    builder.Services.AddSingleton<YMes.Api.Wip.Wp109ReadRepository>();
    builder.Services.AddSingleton<YMes.Api.Wip.Wp601PackingReadRepository>();
    builder.Services.AddSingleton<YMes.Api.Wip.Wp601PackingRuleReadRepository>();
    builder.Services.AddSingleton<YMes.Api.Wip.Wp301EquipmentMaterialLoadingRepository>();
    builder.Services.AddSingleton<YMes.Api.Wip.Wp302CarrierStateRepository>();
    builder.Services.AddSingleton<YMes.Api.Wip.Wp308CarrierManagementRepository>();
    builder.Services.AddSingleton<YMes.Api.Wip.Wp803CloseRepository>();
    builder.Services.AddSingleton<YMes.Api.Wip.Wp802ReadOnlyDetailRepository>();
    builder.Services.AddSingleton<YMes.Api.Wip.Wp804QueryRepository>();
    builder.Services.AddSingleton<YMes.Api.Wip.Wp106OperatorOnlineRepository>();
    builder.Services.AddSingleton<YMes.Api.Wip.Wp307AreaOperatorRepository>();
    builder.Services.AddSingleton<YMes.Api.Wip.Wp305EquipmentOnlineQcRepository>();
    builder.Services.AddSingleton<YMes.Api.Wip.Wp206IpqcRepository>();
    builder.Services.AddSingleton<YMes.Api.Wip.Wp914HotLotPriorityRepository>();
    builder.Services.AddSingleton<YMes.Api.Wip.Wp510WaitBasisRepository>();
    builder.Services.AddSingleton<YMes.Api.Wip.Wp507FutureWaitRepository>();
    builder.Services.AddSingleton<YMes.Api.Wip.Wp507FutureWaitReleaseRepository>();
    builder.Services.AddSingleton<YMes.Api.Wip.Wp306EquipmentQcListRepository>();
    builder.Services.AddSingleton<YMes.Api.Wip.Wp304EquipmentConsumeLogRepository>();
    builder.Services.AddSingleton<YMes.Api.Wip.Wp304EquipmentConsumeLookupRepository>();
    builder.Services.AddSingleton<YMes.Api.Wip.Wp303EquipmentConsumeStatusRepository>();
    builder.Services.AddSingleton(new YMes.Api.Wip.Wp109WritePolicy("Asia/Taipei"));
    builder.Services.AddSingleton<YMes.Api.Wip.Wp109WriteRepository>();
    builder.Services.AddSingleton<YMes.Api.Wip.Wp109DeviceLookup>();
    builder.Services.AddSingleton<YMes.Api.Enterprise.Et102Repository>();
    builder.Services.AddSingleton<YMes.Api.Enterprise.Et103Repository>();
    builder.Services.AddSingleton<YMes.Api.Enterprise.Et104Repository>();
    builder.Services.AddSingleton<YMes.Api.Enterprise.Et105Repository>();
    builder.Services.AddSingleton<YMes.Api.Enterprise.Et106Repository>();
    builder.Services.AddSingleton<YMes.Api.Enterprise.Et202Repository>();
    builder.Services.AddSingleton<YMes.Api.Ems.AccessoryStateRepository>();
    builder.Services.AddSingleton<YMes.Api.Ems.EquipmentAccessoryStateLogRepository>();
    builder.Services.AddSingleton<YMes.Api.Ems.EquipmentCapabilityBasisRepository>();
    builder.Services.AddSingleton<YMes.Api.Inventory.InvProductInRepository>();
    builder.Services.AddSingleton<YMes.Api.Inventory.InvProductInLogRepository>();
    builder.Services.AddSingleton<YMes.Api.Inventory.InvFgdInventoryRepository>();
    builder.Services.AddSingleton<YMes.Api.Reports.EquipmentMttrSummaryRepository>();
    builder.Services.AddSingleton<YMes.Api.Reports.ConfirmLotRepository>();
    builder.Services.AddSingleton<YMes.Api.Reports.EquipmentDailyUtilizationRepository>();
    builder.Services.AddSingleton<YMes.Api.Reports.OpStateBoardRepository>();
    builder.Services.AddSingleton<YMes.Api.Reports.Rt801Repository>();
    builder.Services.AddSingleton<YMes.Api.Reports.Rt310PackingMergeLogRepository>();
    builder.Services.AddSingleton<YMes.Api.Wip.Wp913LotPropertyAdjustRepository>();
}
else if (localDemoAuth && !string.IsNullOrWhiteSpace(connectionString))
{
    var qaDatabase = new NpgsqlConnectionStringBuilder(connectionString);
    var qaHost = qaDatabase.Host;
    var isLoopback = string.Equals(qaHost, "localhost", StringComparison.OrdinalIgnoreCase) ||
                     (System.Net.IPAddress.TryParse(qaHost, out var qaAddress) && System.Net.IPAddress.IsLoopback(qaAddress));
    if (!isLoopback)
        throw new InvalidOperationException("A local demo-auth database connection must use loopback (for example, a local SSH tunnel).");
    if (qaDatabase.Database?.EndsWith("_qa", StringComparison.OrdinalIgnoreCase) == true)
    {
        localDemoQaDatabase = true;
        builder.Services.AddSingleton(NpgsqlDataSource.Create(connectionString));
        builder.Services.AddSingleton<YMes.Api.Wip.Wp109ReadRepository>();
        builder.Services.AddSingleton(new YMes.Api.Wip.Wp109WritePolicy("Asia/Taipei"));
        builder.Services.AddSingleton<YMes.Api.Wip.Wp109WriteRepository>();
        builder.Services.AddSingleton<YMes.Api.Wip.Wp109DeviceLookup>();
        builder.Services.AddSingleton<YMes.Api.Enterprise.Et101Repository>();
        builder.Services.AddSingleton<IOperationRepository, PostgresOperationRepository>();
        builder.Services.AddSingleton<YMes.Api.Reports.Rt801Repository>();
        builder.Services.AddSingleton<YMes.Api.Reports.Rt310PackingMergeLogRepository>();
        builder.Services.AddSingleton<YMes.Api.Wip.Wp913LotPropertyAdjustRepository>();
        builder.Services.AddSingleton<YMes.Api.Wip.Wp601PackingReadRepository>();
        builder.Services.AddSingleton<YMes.Api.Wip.Wp601PackingRuleReadRepository>();
        builder.Services.AddSingleton<YMes.Api.Wip.Wp301EquipmentMaterialLoadingRepository>();
        builder.Services.AddSingleton<YMes.Api.Wip.Wp302CarrierStateRepository>();
        builder.Services.AddSingleton<YMes.Api.Wip.Wp308CarrierManagementRepository>();
        builder.Services.AddSingleton<YMes.Api.Wip.Wp507FutureWaitRepository>();
        builder.Services.AddSingleton<YMes.Api.Wip.Wp507FutureWaitReleaseRepository>();
    }
}
builder.Services.AddControllers();

var masterDataProvider = (builder.Configuration["YMES_MASTER_DATA_PROVIDER"] ??
                          (builder.Environment.IsDevelopment() ? "fake" : "disabled"))
    .Trim()
    .ToLowerInvariant();
var useFakeMasterData = masterDataProvider == "fake";
if (useFakeMasterData && string.Equals(ymesEnvironment, "production", StringComparison.OrdinalIgnoreCase))
{
    throw new InvalidOperationException("The in-memory master-data provider is only allowed outside production.");
}
if (masterDataProvider is not ("fake" or "postgres" or "disabled"))
{
    throw new InvalidOperationException("YMES_MASTER_DATA_PROVIDER must be 'fake', 'postgres' or 'disabled'.");
}
if (useFakeMasterData)
{
    builder.Services.AddSingleton<IEquipmentRepository, FakeEquipmentRepository>();
    builder.Services.AddSingleton<IMasterDataRepository, FakeMasterDataRepository>();
}
else if (masterDataProvider == "postgres")
{
    builder.Services.AddSingleton<IEquipmentRepository, PostgresEquipmentRepository>();
    builder.Services.AddSingleton<PostgresEquipmentVendorRepository>();
    builder.Services.AddSingleton<PostgresEquipmentStateRepository>();
    builder.Services.AddSingleton<PostgresSmdRepository>();
    builder.Services.AddSingleton<PostgresSmdAreaInventoryRepository>();
    builder.Services.AddSingleton<PostgresSmdAreaBasisRepository>();
    builder.Services.AddSingleton<PostgresSmdFactoryBasisRepository>();
builder.Services.AddSingleton<PostgresSmdLocatorBasisRepository>();
    builder.Services.AddSingleton<IOperationRepository, PostgresOperationRepository>();
    builder.Services.AddSingleton<PostgresMasterDataRepository>();
    builder.Services.AddSingleton<IMasterDataRepository>(serviceProvider =>
        serviceProvider.GetRequiredService<PostgresMasterDataRepository>());
}
if (localDemoQaDatabase)
{
    // The WIP QA surface uses the isolated Postgres fixture even when the
    // hosting environment defaults the general master-data provider to fake.
    builder.Services.AddSingleton<PostgresMasterDataRepository>();
    builder.Services.AddSingleton<IMasterDataRepository>(serviceProvider =>
        serviceProvider.GetRequiredService<PostgresMasterDataRepository>());
}
builder.Services.Configure<PasswordHasherOptions>(options =>
{
    options.CompatibilityMode = PasswordHasherCompatibilityMode.IdentityV3;
    options.IterationCount = 220_000;
});
builder.Services.AddSingleton<IPasswordHasher<AuthAccount>, PasswordHasher<AuthAccount>>();
builder.Services.AddSingleton(serviceProvider =>
{
    var hasher = serviceProvider.GetRequiredService<IPasswordHasher<AuthAccount>>();
    var dummyPassword = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));
    var hash = hasher.HashPassword(DummyPasswordHash.Account, dummyPassword);
    return new DummyPasswordHash(hash);
});

var allowedOrigins = (builder.Configuration["YMES_ALLOWED_ORIGINS"] ??
                      builder.Configuration["Security:AllowedOrigins"] ??
                      "http://localhost:5173")
    .Split(new[] { ',', ';' }, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
builder.Services.AddCors(options =>
{
    options.AddPolicy("frontend", policy =>
    {
        policy.WithOrigins(allowedOrigins)
            .WithMethods("GET", "POST", "PUT", "DELETE")
            .WithHeaders("Content-Type")
            .AllowCredentials();
    });
});

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("login", context =>
    {
        var partitionKey = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return RateLimitPartition.GetFixedWindowLimiter(
            partitionKey,
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(5),
                QueueLimit = 0,
                AutoReplenishment = true
            });
    });
});

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = builder.Environment.IsDevelopment()
            ? "ymes-auth"
            : "__Host-ymes-auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;
        options.Cookie.Path = "/";
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
            ? CookieSecurePolicy.SameAsRequest
            : CookieSecurePolicy.Always;
        options.SlidingExpiration = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

var apiPathBase = builder.Configuration["YMES_PATH_BASE"];
if (!string.IsNullOrWhiteSpace(apiPathBase))
{
    app.UsePathBase(apiPathBase);
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseRouting();
app.Use(async (context, next) =>
{
    if (RestrictedWriteGuard.Blocks(context))
    {
        context.Response.StatusCode = StatusCodes.Status403Forbidden;
        return;
    }

    await next();
});
app.UseCors("frontend");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "no-referrer";
    if (context.Request.Path.StartsWithSegments("/auth") ||
        context.Request.Path.StartsWithSegments("/api/navigation"))
    {
        context.Response.Headers["Cache-Control"] = "no-store";
    }

    await next();
});

app.MapGet("/health/live", () => Results.Ok(new { status = "live" }));
if (localDemoAuth)
{
    app.MapGet("/health/ready", () => Results.Ok(new { status = "ready", mode = "local-demo" }));
    app.MapLocalDemoAuthEndpoints();
}
else
{
    app.MapGet("/health/ready", async (AuthRepository repository, CancellationToken cancellationToken) =>
    {
        try
        {
            return await repository.IsDatabaseReadyAsync(cancellationToken)
                ? Results.Ok(new { status = "ready" })
                : Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
        }
        catch
        {
            return Results.StatusCode(StatusCodes.Status503ServiceUnavailable);
        }
    });

    app.MapAuthEndpoints();
    app.MapNavigationEndpoints();
}

if (useFakeMasterData || masterDataProvider == "postgres" || localDemoQaDatabase)
{
    app.MapControllers().RequireAuthorization();
}

app.Run();
