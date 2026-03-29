using Microsoft.Extensions.DependencyInjection;
using Project.BusinessLayer.Abstract;
using Project.BusinessLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.BusinessLayer.Extensions
{
    public static class ServiceLayerExtensions
    {
        public static IServiceCollection AddServiceLayer(
            this IServiceCollection services)
        {
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IStockEntryService, StockEntryService>();
            services.AddScoped<IStockExitService, StockExitService>();

            return services;
        }
    }
}
