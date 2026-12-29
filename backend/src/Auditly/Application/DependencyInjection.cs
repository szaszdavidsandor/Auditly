using Application.Interface;
using Application.Service;
using Application.Services;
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
            services.AddScoped<ITaxationFormatService, TaxationFormatService>();

            return services;
        }
    }
}