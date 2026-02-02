using back.DataBase;

namespace back.infrastructure;
using Microsoft.EntityFrameworkCore;
public static class DataBaseConfig
{
    public static IServiceCollection AddDatabase(this IServiceCollection services)
    {
        services.AddDbContext<Context>(options =>
            options.UseInMemoryDatabase("FunkoDatabase"));

        return services;
    }
}
