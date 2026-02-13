using IT03Backend.Data;
using IT03Backend.Repositories;
using IT03Backend.Services;
using Microsoft.EntityFrameworkCore;

namespace IT03Backend.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        services.AddDbContext<AppDbContext>(opt =>
            opt.UseInMemoryDatabase("IT03MockDB"));

        // DI
        services.AddScoped<IIT03DocumentRepository, IT03DocumentRepository>();
        services.AddScoped<IIT03Service, IT03Service>();

        return services;
    }

    public static IServiceCollection AddCorsPolicy(this IServiceCollection services)
    {
        services.AddCors(opt =>
        {
            opt.AddPolicy("AllowAll",
                p => p.AllowAnyOrigin()
                      .AllowAnyHeader()
                      .AllowAnyMethod());
        });

        return services;
    }
}
