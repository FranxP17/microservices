using Auth.Application.Ports.In;
using Auth.Application.Ports.Out;
using Auth.Application.UseCases;
using Auth.Domain.Ports.Out;
using Auth.Infrastructure.Adapters.Out;
using Auth.Infrastructure.Persistence.Context;
using Auth.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Auth.Infrastructure
{
    public static class DependecyInjection
    {
        public static IServiceCollection AddInfrastructure
            (
                this IServiceCollection services
            )
        {
            var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("La cadena de operacion no esta configurado");
            }
            services.AddDbContext<UsersDbContext>(options =>
            {
                options.UseMySql(connectionString,
                      new MySqlServerVersion(new Version(8, 1, 0)),
                      MySqlOptions =>
                      MySqlOptions.EnableRetryOnFailure(
                         maxRetryCount: 5,
                         maxRetryDelay: TimeSpan.FromSeconds(20),
                         errorNumbersToAdd: null
                      )
                    );
            });

            // Repositorios
            services.AddScoped<IUserRespository, UserRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IStatuRepository, StatuRepository>();
            services.AddScoped<IRevokedTokenRepository, RevokedTokenRepository>();
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            services.AddScoped<IUserSessionRepository, UserSessionRepository>();
            services.AddScoped<IRegistrationDraftRepository, RegistrationDraftRepository>();
            services.AddScoped<IUserPreferenceRepository, UserPreferenceRepository>();

            // Securidad 
            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<IJwtService, JwtService>();

            return services;
        }
    }
}
