//using Common.Behaviors;
using OrderAPI;
using Orders.Infrastructure;
using Orders.Application;
using Orders.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services
        .AddApplicationServices()
        .AddInfrastructureServices(builder.Configuration)
        .AddApiServices();

//builder.Services.AddDbContext<OrderDb>(opt => opt.UseSqlServer(builder.Configuration.GetConnectionString("asus")));

//builder.Services.AddDatabaseDeveloperPageExceptionFilter();
//var assembly = typeof(Program).Assembly;
//builder.Services.AddMediatR(config =>
//{
//    config.RegisterServicesFromAssembly(assembly);
//    config.AddOpenBehavior(typeof(ValidationBehavior<,>));
//    config.AddOpenBehavior(typeof(LoggingBehavior<,>));
//});

//builder.Services.AddValidatorsFromAssembly(assembly);

//builder.Services.AddCarter();

//builder.Services.AddExceptionHandler<CustomExceptionHandler>();

var app = builder.Build();

app.UseApiServices();

/// init and seed the db
if (app.Environment.IsDevelopment())
{
    await app.InitializeDatabaseAsync();
}

//app.MapCarter();

//app.UseExceptionHandler(options => { });

app.Run();