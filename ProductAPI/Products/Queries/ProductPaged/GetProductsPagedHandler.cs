using CRQS;
using ProductAPI.Models;

namespace ProductAPI.Products.Queries.ProductPaged
{ 
    public record GetProductsPagedQuery(int position, int pagesize) : IQuery<GetProductsPagedResult>;
    public record GetProductsPagedResult(IEnumerable<Product> Products);
    internal class GetProductsPagedQueryHandler(ProductDb dbContext, ILogger<GetProductsPagedQueryHandler> logger) : IQueryHandler<GetProductsPagedQuery, GetProductsPagedResult>
    {
        public async Task<GetProductsPagedResult> Handle(GetProductsPagedQuery query, CancellationToken cancellationToken)
        {
            logger.LogInformation("GetProductsPagedQueryHandler called with {@Query}", query);
            var Products = await dbContext.Products
                                        .OrderBy(p => p.Code)
                                        .Skip(query.position)
                                        .Take(query.pagesize)
                                        .ToListAsync(cancellationToken);

            return new GetProductsPagedResult(Products);

        }
    }
}
