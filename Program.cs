using Microsoft.AspNetCore.Mvc;
using Resturants.API;
using Resturants.API.Extensions;
using Resturants.API.Middlewares;
using Resturants.Domain.Entities;
using Resturants.Infrastructure.Seeders;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.AddPresentation();

var app = builder.Build();

var scopeFactory = app.Services.CreateScope();
var seeder = scopeFactory.ServiceProvider.GetRequiredService<IResturantSeeder>();
seeder.Seed().Wait();
app.UseSerilogRequestLogging();
app.UseMiddleware<ErrorHandlingMiddleware>();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{

    app.UseSwaggerUI();
    app.UseSwagger();
}

app.UseHttpsRedirection();
app.MapGroup("api/v1/identity").WithTags("Identity").MapIdentityApi<User>();
app.MapControllers();


app.MapGet("/weatherforecasts/{id}", (IWeatherForcastService  service,[FromRoute]int id) =>
    {

        return service.GetForecast(id);

    })
    .WithName("GetWeatherForecast")
    .WithOpenApi();

app.Run();

