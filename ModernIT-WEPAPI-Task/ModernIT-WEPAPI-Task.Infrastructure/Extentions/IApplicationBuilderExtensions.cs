using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ModernIT_WEPAPI_Task.Infrastructure.Database;

namespace IModernIT_WEPAPI_Task.Infrastructure.Extensions
{
    public static class ApplicationBuilderExtensions
    {
        public static void SeedDatabase(this IApplicationBuilder app)
        {
            using var scope = app.ApplicationServices.CreateScope();
            var services = scope.ServiceProvider;

            var configuration = services.GetRequiredService<IConfiguration>();

            if (true)
            {
                var context = services.GetRequiredService<ModernItDBContext>();

                try
                {
                    context.Database.Migrate();
                }
                catch (Exception ex)
                {
                    var logger = services.GetRequiredService<ILogger<ModernItDBContext>>();
                    logger.LogError(ex, "An error occurred while migrating or seeding the database.");
                }
            }
        }



    }
}
