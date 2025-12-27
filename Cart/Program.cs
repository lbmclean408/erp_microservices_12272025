using Carter;
using Common.Behaviors;
using Microsoft.EntityFrameworkCore;
using CartAPI;
using Common.Exceptions.Handler;
using CartAPI.Data;
using Discount.Grpc;

var builder = WebApplication.CreateBuilder(args);

/// Data Services
builder.Services.AddScoped<CartRepository>();
builder.Services.AddScoped<ICartRepository, CachedCartRepository>();
builder.Services.AddDbContext<CartDb>(opt => opt.UseSqlServer(builder.Configuration.GetConnectionString("asus")));

/// Application Services
builder.Services.AddDatabaseDeveloperPageExceptionFilter();
var assembly = typeof(Program).Assembly;
builder.Services.AddCarter();
builder.Services.AddMediatR(config =>
{
    config.RegisterServicesFromAssembly(assembly);
    config.AddOpenBehavior(typeof(ValidationBehavior<,>));
    config.AddOpenBehavior(typeof(LoggingBehavior<,>));
});

builder.Services.AddValidatorsFromAssembly(assembly);

/// gRPC Services
builder.Services.AddGrpcClient<DiscountProtoService.DiscountProtoServiceClient>(options =>
{
    options.Address = new Uri(builder.Configuration["GrpcSettings:DiscountUrl"]!);
});


/// Other

builder.Services.AddExceptionHandler<CustomExceptionHandler>();

builder.Services.AddMemoryCache();

var app = builder.Build();

app.MapCarter();

app.UseExceptionHandler(options => { });

app.Run();