using Discount.Models;
using Microsoft.EntityFrameworkCore;

namespace Discount.Data
{
    public class DiscountContext : DbContext
    {
        public DiscountContext(DbContextOptions<DiscountContext> options)
        : base(options) { }
        public DbSet<Coupon> Coupons => Set<Coupon>();
      
    }
}
