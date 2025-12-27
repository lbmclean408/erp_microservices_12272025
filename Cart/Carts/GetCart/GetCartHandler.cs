using CartAPI.Data;
using CartAPI.Models;
using CRQS;

namespace CartAPI.Carts.GetCart
{    
    public record GetCartQuery(Guid id) : IQuery<GetCartResult>;
    public record GetCartResult(Cart Cart);
    internal class GetCartQueryHandler(ICartRepository repository) : IQueryHandler<GetCartQuery, GetCartResult>
    {
        public async Task<GetCartResult> Handle(GetCartQuery query, CancellationToken cancellationToken)
        {
            var cart = await repository.GetCart(query.id);//.ToListAsync(cancellationToken);

            return new GetCartResult(cart);

        }
    }
}

