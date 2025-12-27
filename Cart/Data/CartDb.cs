using CartAPI.Models;
using Microsoft.EntityFrameworkCore;

public class CartDb : DbContext
{
    public CartDb(DbContextOptions<CartDb> options)
    : base(options) { }

    public DbSet<Cart> Carts => Set<Cart>();
    public DbSet<CartLine> CartLines => Set<CartLine>();
}