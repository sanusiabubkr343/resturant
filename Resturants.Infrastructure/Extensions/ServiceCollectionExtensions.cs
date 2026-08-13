using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Resturants.API.Resturants.Infrastructure.Persistence;
using Resturants.Application.Resturants;
using Resturants.Domain.Entities;
using Resturants.Domain.Repositories;
using Resturants.Infrastructure.Repositories;
using Resturants.Infrastructure.Seeders;

namespace Resturants.API.Resturants.Infrastructure.Extensions;

public  static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services,IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ResturantsDb");
        services.AddDbContext<ResturantsDbContext>(options => options.UseSqlServer(connectionString).EnableSensitiveDataLogging());
        services.AddScoped<IResturantSeeder, ResturantSeeder>();
        services.AddScoped<IResturantsRepository, ResturantsRepository>();
        services.AddScoped<IDishesRepository, DishesRepository>();
        services.AddIdentityApiEndpoints<User>()
            .AddRoles<IdentityRole>().AddEntityFrameworkStores<ResturantsDbContext>();


        return services;
    }
}