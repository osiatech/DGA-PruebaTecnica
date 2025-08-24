

using Application.PruebaTecnica1.Contracts;
using Application.PruebaTecnica1.Core;
using Application.PruebaTecnica1.Services;
using Infraestructure.PruebaTecnica1.Interfaces;
using Infraestructure.PruebaTecnica1.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace InversionOfControl.PruebaTecnica1.Dependencies
{
    public static class ProductoDependency
    {
        public static void AddProductoDependency(this IServiceCollection serviceCollection)
        {
            serviceCollection.AddScoped<IProductoRepository, ProductoRepository>();
            serviceCollection.AddTransient<IProductoService, ProductoService>();
            serviceCollection.AddTransient<ServiceResult>();
        }
    }
}
