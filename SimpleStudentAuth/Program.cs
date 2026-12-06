using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using SimpleStudentAuth.Configuration;
using SimpleStudentAuth.Data;
using SimpleStudentAuth.Endpoints;
using SimpleStudentAuth.Services;

// SimpleStudentAuth – OAuth 2.0 token server (stage 1: client credentials).
// Read docs/Auth-service_LT.md first: it shows the whole flow and how the API checks the tokens.

var builder = WebApplication.CreateBuilder(args);

// ---- Configuration (appsettings.json "Auth" section, or env vars Auth__Issuer ...) ----
builder.Services.Configure<AuthOptions>(builder.Configuration.GetSection(AuthOptions.SectionName));

// ---- Services: every dependency behind an interface (DIP), registered once here ----
builder.Services.AddDbContext<AuthDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AuthDb")));
builder.Services.AddSingleton<ISecretHasher, Pbkdf2SecretHasher>();
builder.Services.AddSingleton<ISigningKeyProvider, RsaSigningKeyProvider>();   // one key for the whole process
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<ITokenService, JwtTokenService>();
builder.Services.AddScoped<IClientStore, EfClientStore>();                      // scoped like the DbContext

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SimpleStudent Auth",
        Version = "v1",
        Description = "OAuth 2.0 token server for the SimpleStudent APIs (stage 1: client credentials).",
    });
});

// Browser clients (Swagger UI of the API on :6001, later Blazor/JS) call /connect/token from another origin
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

// ---- Database: create AuthDb and write the development clients (retry: SQL Server may still be starting) ----
await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AuthDbContext>();
    var store = scope.ServiceProvider.GetRequiredService<IClientStore>();
    var authOptions = app.Configuration.GetSection(AuthOptions.SectionName).Get<AuthOptions>() ?? new AuthOptions();

    for (var attempt = 1; ; attempt++)
    {
        try
        {
            await db.Database.EnsureCreatedAsync();
            await store.SeedAsync(authOptions.Clients);
            app.Logger.LogInformation("AuthDb ready, {Count} clients seeded", authOptions.Clients.Count);
            break;
        }
        catch (Exception ex) when (attempt < 10)
        {
            app.Logger.LogWarning("AuthDb not ready (attempt {Attempt}/10): {Message}", attempt, ex.Message);
            await Task.Delay(TimeSpan.FromSeconds(3));
        }
    }
}

// Create the signing key now (not on the first request), so the log shows it at start-up
app.Services.GetRequiredService<ISigningKeyProvider>();

app.UseCors();
app.UseSwagger();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/swagger/v1/swagger.json", "SimpleStudent Auth v1"));

app.MapGet("/api/info", (IConfiguration config) => Results.Ok(new
    {
        service = "SimpleStudentAuth",
        technology = ".NET 8 (ASP.NET Core minimal API)",
        issuer = config["Auth:Issuer"],
        grantTypes = new[] { "client_credentials" },
    }))
   .WithName("GetInfo")
   .WithTags("Info");

app.MapTokenEndpoint();
app.MapDiscoveryEndpoints();

app.Run();
