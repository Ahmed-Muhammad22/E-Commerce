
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
namespace E_Commerce.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory =ApiResponseFactory.CustomValidationErrorResponse;
            });
            builder.Services.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            builder.Services.AddScoped<IDataSeeding, DataSeeding>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            builder.Services.AddAutoMapper(cfg => { }, typeof(AssemblyReference).Assembly);
            builder.Services.AddScoped<IServiceManager, ServiceManager>();

            var app = builder.Build();

         using var scope = app.Services.CreateScope();
            var objOfDataSeeding = scope.ServiceProvider.GetRequiredService<IDataSeeding>();
          await objOfDataSeeding.SeedDataAsync();

            // Configure the HTTP request pipeline.
            app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger(); //Middlewares ==> swagger 
                app.UseSwaggerUI(); //Middlewares ==> swagger 
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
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