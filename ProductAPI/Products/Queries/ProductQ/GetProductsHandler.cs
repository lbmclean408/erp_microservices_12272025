using CRQS;

using ProductAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ProductAPI.Products.GetProducts
{
    public record GetProductsQuery2() : IQuery<GetProductsResult2>;
    public record GetProductsResult2(IEnumerable<Product2> Products);
    internal class GetProductsQueryHandler2(ProductDb dbContext, ILogger<GetProductsQueryHandler2> logger) : IQueryHandler<GetProductsQuery2, GetProductsResult2>
    {
        public async Task<GetProductsResult2> Handle(GetProductsQuery2 query, CancellationToken cancellationToken)
        {
            logger.LogInformation("GetProductsQueryHandler called with {@Query}", query);
            var Products = await dbContext.Products.AsNoTracking().Select(p => new Product2 { Code = p.Code, Id = p.Id, Description = p.Description}).ToListAsync(cancellationToken);

            return new GetProductsResult2(Products);

        }
    }
}