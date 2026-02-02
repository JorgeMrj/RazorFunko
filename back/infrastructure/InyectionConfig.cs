using back.service;
using back.Repository;
using back.Service;
using back.Storage;

namespace back.infrastructure;

public static class InyectionConfig
{
        public static IServiceCollection AddRepositoriesAndServices(this IServiceCollection services)
        {
            // Repositorios
            services.AddScoped<IFunkoRepository, FunkoRepository>();
            services.AddScoped<ICategoriaRepository, CategoriaRepository>();
        
            // Servicios
            services.AddScoped<IFunkoService, FunkoService>();
            services.AddScoped<ICategoriaService, CategoriaService>();
        
            // Storage
            services.AddScoped<IFunkoStorage, FunkoStorageService>();

            return services;
        }
    }
