using Auth.Application.Ports.In;
using Auth.Application.UseCases;
using Auth.Application.Validators.Auth;
using FluentValidation;

namespace Auth.Api.Extensions
{
    public static class ApplicationExtensions
    {
        public static IServiceCollection AddApplication
            (  
                this IServiceCollection services
            )
        {

            // Validaciones
            services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();

            // Casos de usos
            services.AddScoped<IAuthUseCase, AuthUseCase>();
            services.AddScoped<IUsersUseCase, UsersUseCase>();
            services.AddScoped<IAdminUseCase, AdminUseCase>();
            return services;
        }
    }
}
