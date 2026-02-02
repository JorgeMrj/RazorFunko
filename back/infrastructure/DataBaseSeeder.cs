using back.DataBase;

namespace back.infrastructure;

    public static class DatabaseSeeder
    {
    
        public static void SeedDatabase(this WebApplication app)
        {
            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<Context>();
            
                var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

                logger.LogInformation("Estamos inicializando la Base de Datos...");
                context.Database.EnsureCreated();
                logger.LogInformation("Hemos terminado de preparar la Base de Datos.");
            }
        }
    }
