using Microsoft.EntityFrameworkCore;
using DotNetEnv;
using Auth.Api.Middleware;
using Auth.Infrastructure.Persistence.Context;
using Auth.Infrastructure;
using Auth.Api.Extensions;
using Auth.Api.Filters;

var envPath = Path.GetFullPath(
    Path.Combine(
        AppContext.BaseDirectory,
        "..", "..", "..", "..", "..", "..",
        ".env"
    ));
Env.Load(envPath);
var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = 1_048_576);

var frontendOrigin = Environment.GetEnvironmentVariable("FRONTEND_ORIGIN") ?? throw new InvalidOperationException("Falta configuración FRONTEND_ORIGIN");

builder.Services.AddControllers(options => options.Filters.AddService<FluentValidationFilter>());
builder.Services.AddScoped<FluentValidationFilter>();
builder.Services.AddApplication();
builder.Services.AddAuthenticationJwt();
builder.Services.AddApiRateLimiting();
builder.Services.AddInfrastructure();
builder.Services.AddCors(options => 
options.AddPolicy("VuePolicy", policy =>
    policy.WithOrigins(frontendOrigin)
          .AllowAnyHeader()
          .AllowAnyMethod()
          .AllowCredentials()));
builder.Services.AddAuthorization();

var app = builder.Build();
app.UseMiddleware<ExceptionMiddleware>();
app.UseHsts();
app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("VuePolicy");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();

    try
    {
        var db = services.GetRequiredService<UsersDbContext>();
        await db.Database.EnsureCreatedAsync();
        logger.LogInformation("Esquema verificado en la base {Database}.", db.Database.GetDbConnection().Database);
    }
    catch (Exception ex)
    {
        logger.LogCritical(ex, "No se pudo crear o verificar el esquema de Users.");
        throw;
    }
}
app.Run();
