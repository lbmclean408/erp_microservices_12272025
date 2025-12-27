using System;
using CartAPI.Exceptions;
using CartAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CartAPI.Data
{
    public class CartRepository : ICartRepository
    {
        private readonly CartDb _dbContext;
        public CartRepository(CartDb dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Cart> DeleteCart(Guid id, CancellationToken cancellationToken = default)
        {
            var cart = await _dbContext.Carts.FindAsync(id);
            cart.Cancelled = true;
            _dbContext.SaveChanges();
            return cart;
        }

        public async Task<Cart?> GetCart(Guid id, CancellationToken cancellationToken = default)
        {
            var cart = await _dbContext.Carts.FindAsync(id);
            return cart is null ? throw new CartNotFoundException(id.ToString()) : cart;
        }
        public async Task<Cart> CreateCart(Cart cart, CancellationToken cancellationToken = default)
        {
            var thisCart = await _dbContext.Carts.AddAsync(cart);
            await _dbContext.SaveChangesAsync();

            return cart;
        }
        public async Task<CartLine> CreateCartLine(CartLine cartLine, CancellationToken cancellationToken = default)
        {
            var thisCartline = await _dbContext.CartLines.AddAsync(cartLine);
            await _dbContext.SaveChangesAsync();

            return cartLine;
        }
        public async Task<Cart> UpdateCart(Cart cart, CancellationToken cancellationToken = default)
        {
            var thisCart = await _dbContext.Carts.FindAsync(cart.Id);

            await _dbContext.SaveChangesAsync();

            return cart;
        }
    }
}
