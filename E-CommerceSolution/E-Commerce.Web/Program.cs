
using E_Commerce.Domain.Contracts;
using E_Commerce.Persistence.Data.DataSeed;
using E_Commerce.Persistence.Data.DbContexts;
using E_Commerce.Persistence.Repositories;
using E_Commerce.Services;
using E_Commerce.Services.MappingProfiles;
using E_Commerce.Services_Abstraction;
using E_Commerce.Web.Extentions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace E_Commerce.Web
{
    public class Program
    {
        public static async Task Main(string[] args) // The main is implicititly async
        {
            var builder = WebApplication.CreateBuilder(args); // async

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            builder.Services.AddScoped<IDataInitializer, DataInitializer>();

            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            // version 15 of automapper need license
            //builder.Services.AddAutoMapper(X => X.LicenseKey ="", typeof(ProductProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(ServicesAssemblyReference).Assembly); // Add All in the reference

            builder.Services.AddScoped<IProductService, ProductService>();

            var app = builder.Build(); // async

            #region DataSeeding
             await app.MigrateDatabseAsync();
             await app.SeedDatabaseAsync();

            #endregion

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles(); // to make it search in wwwroot
            app.UseAuthorization();


            app.MapControllers();

            await app.RunAsync(); 
        }
    }
}
