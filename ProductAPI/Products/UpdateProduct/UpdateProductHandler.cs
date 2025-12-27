using CRQS;
using ProductAPI.Products.CreateProduct;
using ProductAPI.Models;
using Microsoft.Extensions.Caching.Memory;

namespace ProductAPI.Products.UpdateProduct
{
    public record UpdateProductCommand(Guid Id, string Code, string Description, String ModelNumber, decimal Price, bool IsActive, Guid ProductLineId) : ICommand<UpdateProductResult>;
    public record UpdateProductResult(bool IsSuccess);

    internal class UpdateProductCommandHandler(ProductDb dbContext, IMemoryCache cache) : ICommandHandler<UpdateProductCommand, UpdateProductResult>
    {
        public async Task<UpdateProductResult> Handle(UpdateProductCommand command, CancellationToken cancellationToken)
        {
            var product = await dbContext.Products.FindAsync(command.Id);
            product.Code = command.Code;
            product.Description = command.Description;
            product.ModelNumber = command.ModelNumber;
            product.IsActive = command.IsActive;
            product.Price = command.Price;
            product.ProductLineId = command.ProductLineId;

            await dbContext.SaveChangesAsync();

            cache.Remove($"products-{product.Id}");

            return new UpdateProductResult(true);

        }
    }
}
