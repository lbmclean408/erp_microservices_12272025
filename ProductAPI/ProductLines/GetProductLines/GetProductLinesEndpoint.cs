using ProductAPI.Products.CreateProduct;
using ProductAPI.Models;
//using ProductAPI.Requests.GetProductLines;

namespace ProductAPI.ProductLines.GetProductsLines
{
    //public record GetProductsRequest();
    public record GetProductLinesResponse(IEnumerable<ProductLine> ProductLines);
    public class GetProductLinesEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/productlines", async (ISender sender) =>
            {
                //var command = request.Adapt<CreateProductCommand>();
                var result = await sender.Send(new GetProductLinesQuery());
                var response = result.Adapt<GetProductLinesResponse>();

                return Results.Ok(response);


            })
            .WithName("GetProductLiness")
            .Produces<GetProductLinesResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Get Product Lines")
            .WithDescription("get Product Lines");

            //throw new NotImplementedException();
        }
    }
}
