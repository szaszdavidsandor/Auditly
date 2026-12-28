using Application.Services;
using Application.Interface;
using Microsoft.Extensions.DependencyInjection;

namespace Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection RegisterApplication(IServiceCollection services)
        {
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IEntrepreneurService, EntrepreneurService>();
            services.AddScoped<ILocationService, LocationService>();
            services.AddScoped<IAccountantService, AccountantService>();
            services.AddScoped<ISpecializationService, SpecializationService>();

            return services;
        }
    }
}