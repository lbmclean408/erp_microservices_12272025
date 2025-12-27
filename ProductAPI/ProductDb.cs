using ProductAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ProductAPI
{
    public class ProductDb : DbContext
    {
        public ProductDb(DbContextOptions<ProductDb> options)
            : base(options) { }

        public DbSet<ProductLine> ProductLines => Set<ProductLine>();
        public DbSet<Product> Products => Set<Product>();
    }
}

