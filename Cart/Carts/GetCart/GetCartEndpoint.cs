using CartAPI.Models;

namespace CartAPI.Carts.GetCart
{
    //public record GetCartRequest(string userName);
    public record GetCartResponse(Cart Cart);
    public class GetCartEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/carts/{id}", async (Guid id, ISender sender) => //async (GetCustomerByIdRequest request, ISender sender) =>
            {
                //var command = request.Adapt<GetCustomerByIdQuery>();
                var result = await sender.Send(new GetCartQuery(id));
                var response = result.Adapt<GetCartResponse>();
                return Results.Ok(response);
            });
        }
    }
}

