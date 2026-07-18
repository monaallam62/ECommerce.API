using ECommerce.Domain.Contracts;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Entities.Orders;
using ECommerce.Domain.Entities.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ECommerce.Infrastucture.Data.DataSeeding
{
    public class CatalogDataSeed : IDataSeeder
    {
        private readonly StoreDbContext _dbContext;

        public CatalogDataSeed(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                var pendingMigrations = await _dbContext.Database.GetPendingMigrationsAsync();
                if (pendingMigrations.Any())
                    await _dbContext.Database.MigrateAsync(); //Update Database

                //Path
                var seedRoot = Path.Combine(AppContext.BaseDirectory, "DataSeed");

                await SeedDataIfEmptyAsync<ProductBrand, int>(seedRoot, "brands.json", ct);
                await SeedDataIfEmptyAsync<ProductType, int>(seedRoot, "types.json", ct);
                await SeedDataIfEmptyAsync<Product, int>(seedRoot, "products.json", ct);
                await SeedDataIfEmptyAsync<DeliveryMethod, int>(seedRoot, "delivery.json", ct);

                var result = await _dbContext.SaveChangesAsync(ct);
                if (result > 0)
                {
                    //logger.LogInformation($"Seeded data to the database successfully. , {result} rows affected");
                    Console.WriteLine($"Successded");
                }
                else
                    //logger.LogInformation("No data was seeded to the database.");
                    Console.WriteLine($"Failed To Seed Data");

            }

            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);

            }

        }
        
  
        //Method to read data from Json
        private async Task SeedDataIfEmptyAsync<T, TKey>(string rootPath, string fileName, CancellationToken ct) where T : BaseEntity<TKey>
        {
            if (await _dbContext.Set<T>().AnyAsync())
            {
                return;
            }

            var filePath = Path.Combine(rootPath, fileName);

            if (!File.Exists(filePath))
            {
                return;
            }

            //UnManaged
            var fileStream = File.OpenRead(filePath);
            var items = await JsonSerializer.DeserializeAsync<List<T>>(fileStream);
            if (items?.Any() ?? false)
                _dbContext.Set<T>().AddRange(items);
        }
    }
}
