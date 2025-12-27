
using System.Text.RegularExpressions;
using CRQS;
using ProductAPI.Models;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace ProductAPI.Products.CreateProduct
{
    public record CreateProductCommand(string Code, string Description, string ModelNumber, decimal Price, bool IsActive, Guid ProductLineId) : ICommand<CreateProductResult>;
    public record CreateProductResult(Guid Id);

    public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
    {
        public CreateProductCommandValidator()
        {
            RuleFor(x => x.Code)
                .NotEmpty()
                .WithMessage("Code is required")
                .MaximumLength(20)
                .WithMessage("Code must be less than 2 characters");
            RuleFor(x => x.Description)
                .NotEmpty()
                .WithMessage("Description is required")
                .MinimumLength(10)
                .MaximumLength(60)
                .WithMessage("Description is not valid");
            RuleFor(x => x.ModelNumber)
                .NotEmpty()
                .WithMessage("Model Number is required")
                .MinimumLength(10)
                .MaximumLength(26)
                .WithMessage("ModelmNumber is not valid");
            RuleFor(x => x.ProductLineId.ToString())
                .NotEmpty()
                .WithMessage("Product line ID is required")
                .Length(36)
                .WithMessage("Invalid length for Country ID(Guid)");
        }

    }

    internal class CreateProductCommandHandler(ProductDb dbContext, IMemoryCache cache) : ICommandHandler<CreateProductCommand, CreateProductResult>
    {
        public async Task<CreateProductResult> Handle(CreateProductCommand command, CancellationToken cancellationToken)
        {

            var product = new Product()
            {
                Id = Guid.NewGuid(),
                Code = command.Code,
                Description = command.Description,
                ModelNumber = command.ModelNumber,
                IsActive = command.IsActive,
                Price = command.Price,
                ProductLineId = command.ProductLineId
            };

            dbContext.Products.Add(product);
            await dbContext.SaveChangesAsync();

            cache.Set(
                    $"products-{product.Id}",
                                product);

            return new CreateProductResult(product.Id);

        }
    }
}

