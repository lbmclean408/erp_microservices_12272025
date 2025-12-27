using CartAPI.Models;

namespace CartAPI.Data
{
    public interface ICartRepository
    {
        Task<Cart?> GetCart(Guid id, CancellationToken cancellationToken = default);
        Task<Cart> CreateCart(Cart Cart, CancellationToken cancellationToken = default);
        Task<Cart?> UpdateCart(Cart Cart, CancellationToken cancellationToken = default);
        Task<Cart?> DeleteCart(Guid id, CancellationToken cancellationToken = default);
        Task<CartLine> CreateCartLine(CartLine Cartline, CancellationToken cancellationToken = default);
    }
}
