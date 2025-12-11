using DomainLayer.Contracts;
using DomainLayer.Models.ProductModule;
using Microsoft.EntityFrameworkCore;
using Persistence.Data.Contexts;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace Persistence
{
    public class DataSeeding : IDataSeeding
    {
        private readonly StoreDbContext _dbContext;

        public DataSeeding(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task DataSeedAsync()
        {
            try
            {
                // Apply pending migrations once
                if ((await _dbContext.Database.GetPendingMigrationsAsync()).Any())
                {
                    await _dbContext.Database.MigrateAsync();
                }

                // Seed Brands
                if (!_dbContext.ProductBrands.Any())
                {
                    var productBrandData = await File.ReadAllTextAsync(@"C:\Users\ebrahimmohsen\Desktop\c#\E-Commerce project\Infrastructure\Persistence\Data\DataSeed\brands.json");
                    var productBrands = JsonSerializer.Deserialize<List<ProductBrand>>(productBrandData);
                    if (productBrands != null && productBrands.Count > 0)
                    {
                        await _dbContext.ProductBrands.AddRangeAsync(productBrands);
                    }
                }

                // Seed Types
                if (!_dbContext.ProductTypes.Any())
                {
                    var productTypesData = await File.ReadAllTextAsync(@"C:\Users\ebrahimmohsen\Desktop\c#\E-Commerce project\Infrastructure\Persistence\Data\DataSeed\types.json");
                    var productTypes = JsonSerializer.Deserialize<List<ProductType>>(productTypesData);
                    if (productTypes != null && productTypes.Count > 0)
                    {
                        await _dbContext.ProductTypes.AddRangeAsync(productTypes);
                    }
                }

                // Seed Products
                if (!_dbContext.Products.Any())
                {
                    var productsData = await File.ReadAllTextAsync(@"C:\Users\ebrahimmohsen\Desktop\c#\E-Commerce project\Infrastructure\Persistence\Data\DataSeed\products.json");
                    var products = JsonSerializer.Deserialize<List<Product>>(productsData);
                    if (products != null && products.Count > 0)
                    {
                        await _dbContext.Products.AddRangeAsync(products);
                    }
                }

                // Save all changes asynchronously
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Data seeding failed: {ex.Message}");
            }
        }
    }
}
