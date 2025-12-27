using ProductAPI.Products.GetProducts;
using ProductAPI.Models;

namespace ProductAPI.Products.GetProductById
{
    public record GetProductByIdRequest(Guid Id);
    public record GetProductByIdResponse(Product Product);
    public class GetProductByIdEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/products/{id:guid}", async (Guid id, ISender sender) => //async (GetProductByIdRequest request, ISender sender) =>
            {
                //var command = request.Adapt<GetProductByIdQuery>();
                var result = await sender.Send(new GetProductByIdQuery(id));
                var response = result.Adapt<GetProductByIdResponse>();
                return Results.Ok(response);
            });
        }
    }
}
