
using Presistence.Data;
using Microsoft.EntityFrameworkCore;
using Domain.Contacts;
using Presistence.Repositories;
using Services;
using Services.Abstraction.Contracts;
using Services.Implementations;
using E_Commerce.API.Middlewares;
using Microsoft.AspNetCore.Mvc;
using E_Commerce.API.Factories;
using E_Commerce.API.Extensions;
namespace E_Commerce.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            #region DI Container
            var builder = WebApplication.CreateBuilder(args);

            // WebApi Services 
            builder.Services.AddWebApiServices(builder.Configuration);

            //Infrastructure Services
            builder.Services.AddInfrastructureServices(builder.Configuration);


            //Core Services
            builder.Services.AddCoreServices(builder.Configuration);
            #endregion

            #region Pipelines - Middlewares
            var app = builder.Build();
            await app.SeedDatabaseAsync();


            // Configure the HTTP request pipeline.
            app.UseExceptionHandlingMiddlewares();
            if (app.Environment.IsDevelopment())
            {
                app.UseSwaggerMiddlewares();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseCors("CorsPolicy");
            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
            #endregion




        }
    }
}


//Module ==> Entities / Models
//Product Module
//3 Entities ==> [Product, ProductType, ProductBrand]
//Product ==> int Id, string Name, string Description, decimal Price, string PictureUrl, ProductType ProductType, ProductBrand ProductBrand
//ProductType ==> int Id, string Name
//ProductBrand ==> int Id, string Name
//Relationships ==> 1-M : Product , ProductType || 1-M : Product , ProductBrand

//DomainModels , Domain ==> Core folder