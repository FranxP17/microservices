using Auth.Domain.Ports.Out;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using DotNetEnv;
using System.IdentityModel.Tokens.Jwt;
using Auth.Api.Middleware;
using Auth.Infrastructure.Persistence.Context;
using Auth.Infrastructure;
using Auth.Api.Extensions;

var envPath = Path.GetFullPath(
    Path.Combine(
        AppContext.BaseDirectory,
        "..", "..", "..", "..", "..", "..",
        ".env"
    ));
Env.Load(envPath);
var builder = WebApplication.CreateBuilder(args);

var frontendOrigin = Environment.GetEnvironmentVariable("FRONTEND_ORIGIN") ?? throw new InvalidOperationException("Falta configuración FRONTEND_ORIGIN");

builder.Services.AddControllers();
builder.Services.AddApplication();
builder.Services.AddAuthenticationJwt();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddCors(options => options.AddPolicy("VuePolicy", policy =>
    policy.WithOrigins()
          .AllowAnyHeader()
          .AllowAnyMethod()
          .AllowCredentials()));
builder.Services.AddAuthorization();
builder.Services.AddCors(options =>
{
    options.AddPolicy("VuePolicy", policy =>
    {
        policy.WithOrigins(frontendOrigin)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
app.UseMiddleware<ExceptionMiddleware>();
app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("VuePolicy");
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
        logger.LogInformation("Migraciones aplicadas a la base {Database}.", db.Database.GetDbConnection().Database);
    }
    catch (Exception ex)
    {
        logger.LogCritical(ex, "No se pudieron aplicar las migraciones de Users.");
        throw;
    }
}
app.Run();