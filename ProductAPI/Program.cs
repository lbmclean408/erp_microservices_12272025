

using Common.Behaviors;
using ProductAPI;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ProductDb>(opt => opt.UseSqlServer(builder.Configuration.GetConnectionString("asus")));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();
var assembly = typeof(Program).Assembly;
builder.Services.AddMediatR(config =>
{
    config.RegisterServicesFromAssembly(assembly);
    config.AddOpenBehavior(typeof(ValidationBehavior<,>));
    config.AddOpenBehavior(typeof(LoggingBehavior<,>));
});

builder.Services.AddValidatorsFromAssembly(assembly);

builder.Services.AddCarter();

builder.Services.AddExceptionHandler<CustomExceptionHandler>();

builder.Services.AddMemoryCache();

var app = builder.Build();

app.MapCarter();

app.UseExceptionHandler(options => { });

app.Run();