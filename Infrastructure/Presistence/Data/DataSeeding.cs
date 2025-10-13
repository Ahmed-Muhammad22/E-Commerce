using Domain.Contacts;
using Domain.Entities.ProductModule;
using System.Text.Json;

namespace Presistence.Data
{
    public class DataSeeding(StoreDbContext _dbContext) : IDataSeeding
    {
        public async Task SeedDataAsync()
        {
            try
            {
                var pendingMigrations = await _dbContext.Database.GetPendingMigrationsAsync();
                //Any pending migration ==> apply database
                if ( pendingMigrations.Any())
                {
                  await _dbContext.Database.MigrateAsync();
                }
                if (!_dbContext.ProductBrands.Any())
                {
                    var ProductbrandsData = File.OpenRead("..\\Infrastructure\\Presistence\\Data\\DataSeeding\\brands.json");
                    //json data to c# object
                    var Productbrands = await JsonSerializer.DeserializeAsync<List<ProductBrand>>(ProductbrandsData);
                    if (Productbrands != null && Productbrands.Any())
                       await _dbContext.ProductBrands.AddRangeAsync(Productbrands);

                }
                if (!_dbContext.ProductTypes.Any())
                {
                    var ProductTypesData = File.OpenRead("..\\Infrastructure\\Presistence\\Data\\DataSeeding\\types.json");
                    //json data to c# object
                    var ProductTypes = await JsonSerializer.DeserializeAsync<List<ProductType>>(ProductTypesData);

                    if (ProductTypes != null && ProductTypes.Any())
                      await _dbContext.ProductTypes.AddRangeAsync(ProductTypes);
                }
                if (!_dbContext.Products.Any())
                {
                    var ProductData = File.OpenRead("..\\Infrastructure\\Presistence\\Data\\DataSeeding\\products.json");
                    //json data to c# object
                    var Products = await JsonSerializer.DeserializeAsync<List<Product>>(ProductData);
                    if (Products != null && Products.Any())
                      await _dbContext.Products.AddRangeAsync(Products);
                }
              await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                //handle exception
            }
        }
    }
}