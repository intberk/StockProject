using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Project.DataLayer.Context;
using Project.DataLayer.Repositories;
using Project.EntityLayer.Repositories.Abstract;
using Project.EntityLayer.Repositories.Concrete;


namespace StokTakip.Data.Extensions
{
    public static class DataServiceExtensions
    {
        public static IServiceCollection AddDataServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // DbContext
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly("Project.DataLayer")
                )
            );

            // Repository kayıtları
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IStockEntryRepository, StockEntryRepository>();
            services.AddScoped<IStockExitRepository, StockExitRepository>();

            return services;
        }
    }
}
