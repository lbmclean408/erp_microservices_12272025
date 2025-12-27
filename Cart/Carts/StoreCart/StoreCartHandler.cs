using CartAPI.Data;
using CartAPI.Models;
using CRQS;
using Discount.Grpc;
using Microsoft.EntityFrameworkCore;

namespace CartAPI.Carts.StoreCart
{
    public record StoreCartCommand(string OrderNumber, DateTime CreateDate, bool Cancelled, Guid UserId, string Notes, Guid CustomerId, List<CartLine> CartLines) : ICommand<StoreCartResult>;
    public record StoreCartResult(Guid Id);


    internal class StoreCartCommandHandler(ICartRepository repository, DiscountProtoService.DiscountProtoServiceClient discountProtoService)
        : ICommandHandler<StoreCartCommand, StoreCartResult>
    {
        public async Task<StoreCartResult> Handle(StoreCartCommand command, CancellationToken cancellationToken)
        {
            //var cart = await repository.GetCart(command.cart.Id);            

            var cart = new Cart()
            {
                Id = Guid.NewGuid(),
                Cancelled = false,
                OrderNumber = command.OrderNumber,
                CreateDate = DateTime.UtcNow,
                UserId = command.UserId,
                Notes = command.Notes,
                CustomerId = command.CustomerId
            };

            var newCart = await repository.CreateCart(cart);

            foreach (var item in command.CartLines) 
            {
                var coupon = await discountProtoService.GetDiscountAsync(new GetDiscountRequest
                {
                    ProductId = item.ProductId.ToString()
                }, cancellationToken: cancellationToken);
                item.Price -= coupon.Amount;

                var line = new CartLine()
                {
                    Id = Guid.NewGuid(),
                    CartId = newCart.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Price                    
                };
                await repository.CreateCartLine(line);
            }

            return new StoreCartResult(cart.Id);
        }
    }
}

