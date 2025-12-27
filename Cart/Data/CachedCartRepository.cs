using System.Net.Http.Headers;
using CartAPI.Exceptions;
using CartAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;

namespace CartAPI.Data
{
    public class CachedCartRepository : ICartRepository
    {
        private readonly CartRepository _cartRepo;
        private readonly IMemoryCache _memoryCache;

        public CachedCartRepository(CartRepository cartRepo, IMemoryCache memoryCache)
        {
            _cartRepo = cartRepo;
            _memoryCache = memoryCache;
        }
        public async Task<Cart> DeleteCart(Guid id, CancellationToken cancellationToken = default)
        {
            var cart = await _cartRepo.DeleteCart(id);
//            cart.Cancelled = true;
  //          _dbContext.SaveChanges();
            return cart;
        }

        public async Task<Cart?> GetCart(Guid id, CancellationToken cancellationToken = default)
        {
            string key = $"cart-{id}";
            return await _memoryCache.GetOrCreateAsync(
                    key,
                    entry =>
                    {
                        entry.SetAbsoluteExpiration(TimeSpan.FromMinutes(2));
                        return _cartRepo.GetCart(id);
                    }
                );
        }
        public async Task<Cart> CreateCart(Cart cart, CancellationToken cancellationToken = default)
        {
            return await _cartRepo.CreateCart(cart);
        }
        public async Task<CartLine> CreateCartLine(CartLine cartline, CancellationToken cancellationToken = default)
        {
            return await _cartRepo.CreateCartLine(cartline);
        }
        public async Task<Cart> UpdateCart(Cart cart, CancellationToken cancellationToken = default)
        {
            string key = $"cart-{cart.Id}";
            _memoryCache.Remove(key);
            return await _cartRepo.UpdateCart(cart);
        }
    }
}
