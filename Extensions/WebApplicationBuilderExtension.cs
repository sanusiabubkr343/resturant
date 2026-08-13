using Microsoft.OpenApi.Models;
using Resturants.API.Middlewares;
using Resturants.API.Resturants.Infrastructure.Extensions;
using Serilog;

namespace Resturants.API.Extensions;

public static class WebApplicationBuilderExtension
{
    public  static void AddPresentation(  this  WebApplicationBuilder  builder)
    {
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddAuthentication();
        builder.Services.AddSwaggerGen(c =>
        {
            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Enter your JWT token. Example: Bearer eyJhbGciOiJIUzI1NiIs..."
            });

            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });
        builder.Services.AddScoped<IWeatherForcastService,WeatherForcastService>();
        builder.Services.AddInfrastructure(builder.Configuration);
        builder.Services.AddScoped<ErrorHandlingMiddleware>();
        builder.Services.AddApplication();
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();

        builder.Host.UseSerilog((context,configuration) =>
        {
            configuration.ReadFrom.Configuration(context.Configuration);
        });
    }
}