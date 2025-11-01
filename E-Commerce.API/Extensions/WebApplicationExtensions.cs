using Domain.Contacts;
using E_Commerce.API.Middlewares;
using System.Runtime.CompilerServices;

namespace E_Commerce.API.Extensions
{
    public static class WebApplicationExtensions
    {
        public static async Task<WebApplication> SeedDatabaseAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var objOfDataSeeding = scope.ServiceProvider.GetRequiredService<IDataSeeding>();
            await objOfDataSeeding.SeedDataAsync();
            await objOfDataSeeding.SeedIdentityDataAsync();
            return app;
        }

        public static WebApplication UseExceptionHandlingMiddlewares(this WebApplication app)
        {
            app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
            return app;
        }

        public static WebApplication UseSwaggerMiddlewares(this WebApplication app)
        {
            app.UseSwagger(); //Middlewares ==> swagger 
            app.UseSwaggerUI(); //Middlewares ==> swagger 
            return app;

        }
    }
}
