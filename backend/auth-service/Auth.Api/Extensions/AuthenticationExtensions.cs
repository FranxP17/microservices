using Auth.Domain.Ports.Out;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace Auth.Api.Extensions
{
    public static class AuthenticationExtensions
    {
        public static IServiceCollection AddAuthenticationJwt(this IServiceCollection services)
        {
            var jwtKey = Environment.GetEnvironmentVariable("JWT_KEY") ?? throw new InvalidOperationException("Falta configuración Jwt:Key");
            var jwtIssuer = Environment.GetEnvironmentVariable("JWT_ISSUER") ?? throw new InvalidOperationException("Falta configuración Jwt:Issuer");
            var jwtAudience = Environment.GetEnvironmentVariable("JWT_AUDIENCE") ?? throw new InvalidOperationException("Falta configuración Jwt:Audience");
            if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
                throw new InvalidOperationException("JWT_KEY debe tener al menos 32 bytes.");

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        context.Token = context.Request.Cookies["access_token"];
                        return Task.CompletedTask;
                    },
                    OnTokenValidated = async context =>
                    {
                        var jti = context.Principal?
                            .FindFirst(JwtRegisteredClaimNames.Jti)?.Value;
                        var userIdValue = context.Principal?.FindFirst("sub")?.Value;

                        if (string.IsNullOrWhiteSpace(jti) || !Guid.TryParse(userIdValue, out var userId))
                        {
                            context.Fail("El token no contiene un identificador válido.");
                            return;
                        }

                        var repository = context.HttpContext.RequestServices
                            .GetRequiredService<IRevokedTokenRepository>();

                        if (Guid.TryParse(jti, out var tokenId))
                        {
                            var revokedToken = await repository.GetByIdAsync(tokenId);
                            if (revokedToken is not null && revokedToken.Expires_at > DateTime.UtcNow)
                            {
                                context.Fail("El token ha sido revocado.");
                                return;
                            }
                        }

                        var userRepository = context.HttpContext.RequestServices.GetRequiredService<IUserRespository>();
                        var user = await userRepository.GetByIdSync(userId);
                        if (user is null)
                        {
                            context.Fail("La cuenta asociada al token ya no existe.");
                            return;
                        }

                        var statusRepository = context.HttpContext.RequestServices.GetRequiredService<IStatuRepository>();
                        var status = await statusRepository.GetByIdAsync(user.StatusId);
                        if (status is null || !status.Name.Equals("ACTIVE", StringComparison.OrdinalIgnoreCase))
                            context.Fail("La cuenta no está activa.");
                    }
                };
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtIssuer,
                    ValidateAudience = true,
                    ValidAudience = jwtAudience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30),
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
                };

                options.Events.OnChallenge = context =>
                {
                    context.HandleResponse();
                    context.Response.StatusCode = 401;
                    context.Response.ContentType = "application/json";
                    var result = System.Text.Json.JsonSerializer.Serialize(new { message = "No autorizado" });
                    return context.Response.WriteAsync(result);
                };

                options.Events.OnForbidden = async context =>
                {
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsJsonAsync(new
                    {
                        status = 403,
                        message = "No tienes permisos para acceder a este recurso."
                    });
                };
            });
            return services;
        }
    }
}
