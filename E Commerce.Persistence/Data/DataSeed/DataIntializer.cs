using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entites;
using E_Commerce.Domain.Entites.ProductModule;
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
    public class DataIntializer : IDataIntializer
    {
        private readonly StoreDbContext _dbContext;

        public DataIntializer(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }




        public async Task IntializerAsync()
        {
            try
            {
                var HasProducts = await _dbContext.Products.AnyAsync();
                var HasBrands = await _dbContext.ProductBrands.AnyAsync();
                var HasTypes = await _dbContext.ProductTypes.AnyAsync();

                if (HasProducts && HasBrands && HasTypes) return;

                if (!HasBrands)
                {
                    await SeedDataFromJsonAsync<ProductBrand, int>("brands.json", _dbContext.ProductBrands);


                }

                if (!HasTypes)
                {
                    await SeedDataFromJsonAsync<ProductType, int>("types.json", _dbContext.ProductTypes);

                }
                await _dbContext.SaveChangesAsync();
                if (!HasProducts)
                {
                    await SeedDataFromJsonAsync<Product, int>("products.json", _dbContext.Products);
                }
                await _dbContext.SaveChangesAsync();


            }
            catch (Exception ex)
            {
                Console.WriteLine($"Data Seed Is Failed {ex}");

            }
        }

        private async Task SeedDataFromJsonAsync<TEntity, TKey>(string FileName, DbSet<TEntity> dbset) where TEntity : BaseEntity<TKey>, new()
        {
            //D:\Course\Back-End\08-API\Assignments\E Commerce Wep Solution\E Commerce.Persistence\Data\DataSeed\JSONFiles\brands.json

            var FilePath = @"..\E Commerce.Persistence\Data\DataSeed\JSONFiles\" + FileName;

            if (!File.Exists(FilePath)) throw new FileNotFoundException($"File {FileName} Is Not Exists");

            try
            {
                using var dataStreams = File.OpenRead(FilePath);

                var data = await JsonSerializer.DeserializeAsync<List<TEntity>>(dataStreams, new JsonSerializerOptions()
                {
                    PropertyNameCaseInsensitive = true
                });

                if (data is not null)
                {
                    await dbset.AddRangeAsync(data);
                }


            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error While Reading Json File : {ex}");
                return;
            }

        }
    }
}
