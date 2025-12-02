using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using E_Commerce.Domain.Entities.ProductModule;
using E_Commerce.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E_Commerce.Persistence.Data.DataSeed
{
    public class DataInitializer : IDataInitializer
    { 
        private readonly StoreDbContext _dbContext;

        public DataInitializer(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task InitializeAsync()
        {
            try
            {
                var hasProducts = await _dbContext.Products.AnyAsync();
                var hasBrands = await _dbContext.ProductBrands.AnyAsync();
                var hasTypes = await _dbContext.ProductTypes.AnyAsync();

                if (!hasBrands)
                    await SeedDataFromJsonAsync<ProductBrand, int>("brands.json", _dbContext.ProductBrands);
                if (!hasTypes)
                    await SeedDataFromJsonAsync<ProductType, int>("types.json", _dbContext.ProductTypes);

                await _dbContext.SaveChangesAsync(); // because product depend on them
                
                if (!hasProducts)
                    await SeedDataFromJsonAsync<Product, int>("products.json", _dbContext.Products);
                await _dbContext.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Data Seeding Failed {ex}");
            }
        }

        private async Task SeedDataFromJsonAsync<T, TKey>(string fileName, DbSet<T> dbset) where T : BaseEntity<TKey>
        {
            //E:\DotnetProjects\E-CommerceAPI\E-CommerceSolution\E-Commerce.Persistence\Data\DataSeed\JSONFiles\brands.json
            var filePath = @"..\E-Commerce.Persistence\Data\DataSeed\JSONFiles\" + fileName; // not the bestway
            if (!File.Exists(filePath)) throw new FileNotFoundException($"File {fileName} is not exists");

            try
            {
                //var Data = File.ReadAllText(filePath); // Load on the RAM
                using var dataStream = File.OpenRead(filePath);

                var data = await JsonSerializer.DeserializeAsync<List<T>>(dataStream, new JsonSerializerOptions()
                {
                    PropertyNameCaseInsensitive = true
                }); // faster because it read part part and deserialize it
                if (data is not null) // Can Convert It to the the List<T>
                {
                    await dbset.AddRangeAsync(data);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error While Reading JSON File : {ex}");
            }
        }
    }
}
