using System;
using System.IO;
using Domain.Interface;
using Infrastructure.Data;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Infrastructure.Security;

namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection RegisterInfrastructure(IServiceCollection services, IConfiguration configuration)
        {
            string[] envPaths =
            {
                Path.Combine(Directory.GetCurrentDirectory(), ".env"),
                Path.Combine(Directory.GetCurrentDirectory(), "..", "Infrastructure", ".env"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ".env")
            };

            foreach (var path in envPaths)
            {
                if (File.Exists(path))
                {
                    DotNetEnv.Env.Load(path);
                }
            }

            DotNetEnv.Env.TraversePath().Load();

            var connectionString = Environment.GetEnvironmentVariable("DefaultConnection")
                ?? Environment.GetEnvironmentVariable("DEFAULT_CONNECTION")
                ?? Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
                ?? configuration.GetConnectionString("DefaultConnection");

            services.AddDbContext<ConnectionDbContext>(options =>
                options.UseNpgsql(connectionString));

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IEntrepreneurRepository, EntrepreneurRepository>();
            services.AddScoped<ILocationRepository, LocationRepository>();
            services.AddScoped<IAccountantRepository, AccountantRepository>();
            services.AddScoped<ISpecializationRepository, SpecializationRepository>();
            services.AddScoped<ITaxationFormatRepository, TaxationFormatRepository>();
            services.AddScoped<IVerificationTokenRepository, VerificationTokenRepository>();

            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<ITransactionManager, TransactionManager>();

            return services;
        }
    }
}