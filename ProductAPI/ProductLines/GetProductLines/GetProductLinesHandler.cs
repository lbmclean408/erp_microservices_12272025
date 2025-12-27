using CRQS;

using ProductAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ProductAPI.ProductLines.GetProductsLines
{
    public record GetProductLinesQuery() : IQuery<GetProductLinesResult>;
    public record GetProductLinesResult(IEnumerable<ProductLine> ProductLines);
    internal class GetProductLinesQueryHandler(ProductDb dbContext, ILogger<GetProductLinesQueryHandler> logger) : IQueryHandler<GetProductLinesQuery, GetProductLinesResult>
    {
        public async Task<GetProductLinesResult> Handle(GetProductLinesQuery query, CancellationToken cancellationToken)
        {
            logger.LogInformation("GetProductsQueryHandler called with {@Query}", query);
            var ProductLines = await dbContext.ProductLines.ToListAsync(cancellationToken);

                //await dbContext.Products.Select(p => new Product2 { Code = p.Code, Id = p.Id, Description = p.Description}).ToListAsync(cancellationToken);

            return new GetProductLinesResult(ProductLines);

        }
    }
}