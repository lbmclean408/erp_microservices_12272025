using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Orders.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices
            (this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("asus");

            services.AddDbContext<AppDbContext>(opt =>
            {
                opt.AddInterceptors(new AuditableEntityInterceptor());    
                opt.UseSqlServer(connectionString);
            });
            //services.AddScoped<IOrdersDbContext, OrdersDb>();

            return services;
        }
    }
}
