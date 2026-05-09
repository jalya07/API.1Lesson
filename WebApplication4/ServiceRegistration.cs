using Microsoft.EntityFrameworkCore;
using WebApplication4.Data;

namespace WebApplication4;

public static class ServiceRegistration
{
    public static void AddServices(this IServiceCollection services,IConfiguration config)
    {
        services.AddControllers();
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlServer(config.GetConnectionString("DefaultConnection"));
        });
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
    }
}