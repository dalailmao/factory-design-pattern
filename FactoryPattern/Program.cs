using FactoryPattern.Implementations;
using FactoryPattern.Interfaces;
using static FactoryPattern.ApplicationConstants;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Dependency Injection
var services = builder.Services;

services.AddScoped<IProcessInformation, ProcessInformation>();
services.AddTransient<ReturnBike>();
services.AddTransient<ReturnSedan>();
services.AddTransient<ReturnSuperCar>();
services.AddTransient<Func<CarTypes, IReturnVehicle>>(serviceProvider => key =>
{
    return key switch
    {
        CarTypes.Bike => serviceProvider.GetService<ReturnBike>(),
        CarTypes.Sedan => serviceProvider.GetService<ReturnSedan>(),
        CarTypes.SuperCar => serviceProvider.GetService<ReturnSuperCar>(),
        _ => throw new KeyNotFoundException(),
    };
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
