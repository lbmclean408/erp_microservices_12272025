
using CRQS;
using ProductAPI.Products.GetProducts;
using ProductAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace ProductAPI.Products.GetProductById
{
    public record GetProductByIdQuery(Guid id) : IQuery<GetProductByIdResult>;
    public record GetProductByIdResult(Product Product);
    internal class GetProductByIdQueryHandler(ProductDb dbContext, IMemoryCache cache, ILogger<GetProductByIdQueryHandler> logger) : IQueryHandler<GetProductByIdQuery, GetProductByIdResult>
    {
        public async Task<GetProductByIdResult> Handle(GetProductByIdQuery query, CancellationToken cancellationToken)
        {
            logger.LogInformation("GetProductsQueryHandler called with {@Query}", query);
            var Product = await cache.GetOrCreateAsync(
                    $"products-{query.id}",
                    async entry =>
                    {
                        return await dbContext.Products.FindAsync(query.id);
                    });

            return new GetProductByIdResult(Product);

        }
    }
}

