using ECommerce.Domain.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerce.API
{
    public static class WebApplicationExtensions
    {
        public static async Task<WebApplication> SeedAndMigrateDataAsync(this WebApplication app)
        {
            // Unmanaged
            using var scope = app.Services.CreateScope();
            var seeder = scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("Catalog");
            var IdentitySeeder = scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("Identity");
            await seeder.SeedDataAsync();
            await IdentitySeeder.SeedDataAsync();s
            return app;
        }
    }
}
