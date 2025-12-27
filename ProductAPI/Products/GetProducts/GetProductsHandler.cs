using CRQS;

using ProductAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ProductAPI.Products.GetProducts
{
    public record GetProductsQuery() : IQuery<GetProductsResult>;
    public record GetProductsResult(IEnumerable<Product> Products);
    internal class GetProductsQueryHandler(ProductDb dbContext, ILogger<GetProductsQueryHandler> logger) : IQueryHandler<GetProductsQuery, GetProductsResult>
    {
        public async Task<GetProductsResult> Handle(GetProductsQuery query, CancellationToken cancellationToken)
        {
            logger.LogInformation("GetProductsQueryHandler called with {@Query}", query);
            var Products = await dbContext.Products.ToListAsync(cancellationToken);

            return new GetProductsResult(Products);

        }
    }
}