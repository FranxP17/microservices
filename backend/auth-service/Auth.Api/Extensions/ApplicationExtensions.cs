using Auth.Application.Ports.In;
using Auth.Application.UseCases;

namespace Auth.Api.Extensions
{
    public static class ApplicationExtensions
    {
        public static IServiceCollection AddApplication
            (
                this IServiceCollection services
            )
        {
            // Casos de usos
            services.AddScoped<IAuthUseCase, AuthUseCase>();
            services.AddScoped<IUsersUseCase, UsersUseCase>();
            services.AddScoped<IAdminUseCase, AdminUseCase>();
            return services;
        }
    }
}
