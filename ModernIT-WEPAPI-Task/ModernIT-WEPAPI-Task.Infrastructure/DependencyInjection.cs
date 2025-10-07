
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ModernIT_WEPAPI_Task.Core.Interface;
using ModernIT_WEPAPI_Task.Infrastructure.Database;
using ModernIT_WEPAPI_Task.Infrastructure.Services;


namespace ModernIT_WEPAPI_Task.Infrastructure
{
    public static class DependencyInjection
    {

        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddDbContext<ModernItDBContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DbConnection")), ServiceLifetime.Transient);
            services.AddTransient(typeof(IModernItDBContext), typeof(ModernItDBContext));
            services.AddHttpClient<ICountryValidationService, CountryValidationService>();

            return services;

        }

       

    }
}
