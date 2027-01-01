using Domain.Contacts;
using Domain.Entities.IdentityModule;
using Domain.Entities.OrderModule;
using Domain.Entities.ProductModule;
using Microsoft.AspNetCore.Identity;
using System.Text.Json;

namespace Presistence.Data
{
    public class DataSeeding(StoreDbContext _dbContext, RoleManager<IdentityRole> _roleManager,
        UserManager<User> _userManager)
        : IDataSeeding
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
                if (!_dbContext.DeliveryMethods.Any())
                {
                    var deliveryMethodsData = File.OpenRead("..\\Infrastructure\\Presistence\\Data\\DataSeeding\\delivery.json");
                    //json data to c# object
                    var deliveryMethods = await JsonSerializer.DeserializeAsync<List<DeliveryMethod>>(deliveryMethodsData);
                    if (deliveryMethods != null && deliveryMethods.Any())
                        await _dbContext.DeliveryMethods.AddRangeAsync(deliveryMethods);
                }
                ;
              await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                //handle exception
            }
        }

        public async Task SeedIdentityDataAsync()
        {
            try
            {
                //1-Seed roles [Admin - SuperAdmin]
                if (!_roleManager.Roles.Any())
                {
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                    await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                }
                //2-Seed users [AdminUser - SuperAdminUser]
                if (!_userManager.Users.Any())
                {
                    var adminUser = new User()
                    {
                        DisplayName = "Admin",
                        UserName = "Admin",
                        Email = "Admin@gmail.com",
                        PhoneNumber = "01098764532"
                    };
                    var superAdminUser = new User()
                    {
                        DisplayName = "SuperAdmin",
                        UserName = "SuperAdmin",
                        Email = "SuperAdmin@gmail.com",
                        PhoneNumber = "01098764530"
                    };
                    await _userManager.CreateAsync(adminUser,"P@ssw0rd");
                    await _userManager.CreateAsync(superAdminUser, "Pa$$w0rd");

                    //3-Assign roles ==> users
                    await _userManager.AddToRoleAsync(adminUser, "Admin");
                    await _userManager.AddToRoleAsync(superAdminUser, "SuperAdmin");
                }

            }
            catch (Exception) {

                throw;
            }
        }
    }
}