using Domain.Contacts;
using Domain.Entities.ProductModule;
using System.Text.Json;

namespace Presistence.Data
{
    public class DataSeeding(StoreDbContext _dbContext) : IDataSeeding
    {
        public void SeedData()
        {
            try
            {
                //Any pending migration ==> apply database
                if (_dbContext.Database.GetPendingMigrations().Any())
                {
                    _dbContext.Database.Migrate();
                }
                if (!_dbContext.ProductBrands.Any())
                {
                    var ProductbrandsData = File.ReadAllText("..\\Infrastructure\\Presistence\\Data\\DataSeeding\\brands.json");
                    //json data to c# object
                    var Productbrands = JsonSerializer.Deserialize<List<ProductBrand>>(ProductbrandsData);
                    if (Productbrands != null && Productbrands.Any())
                        _dbContext.ProductBrands.AddRange(Productbrands);

                }
                if (!_dbContext.ProductTypes.Any())
                {
                    var ProductTypesData = File.ReadAllText("..\\Infrastructure\\Presistence\\Data\\DataSeeding\\types.json");
                    //json data to c# object
                    var ProductTypes = JsonSerializer.Deserialize<List<ProductType>>(ProductTypesData);

                    if (ProductTypes != null && ProductTypes.Any())
                        _dbContext.ProductTypes.AddRange(ProductTypes);
                }
                if (!_dbContext.Products.Any())
                {
                    var ProductData = File.ReadAllText("..\\Infrastructure\\Presistence\\Data\\DataSeeding\\products.json");
                    //json data to c# object
                    var Products = JsonSerializer.Deserialize<List<Product>>(ProductData);
                    if (Products != null && Products.Any())
                        _dbContext.Products.AddRange(Products);

                }
                _dbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                //handle exception
            }
        }
    }
}