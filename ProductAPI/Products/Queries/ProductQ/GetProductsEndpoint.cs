using ProductAPI.Products.CreateProduct;
using ProductAPI.Models;
using ProductAPI.Products.GetProducts;

namespace ProductAPI.Products.Queries.ProductQ
{
    //public record GetProductsRequest();
    public record GetProductsResponse2(IEnumerable<Product2> Products);
    public class GetProductsEndpoint2 : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/productstoo", async (ISender sender) =>
            {
                //var command = request.Adapt<CreateProductCommand>();
                var result = await sender.Send(new GetProductsQuery2());
                var response = result.Adapt<GetProductsResponse2>();

                return Results.Ok(response);


            })
            .WithName("GetProductsToo")
            .Produces<GetProductsResponse2>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Get Products Too")
            .WithDescription("get Product Too");

            //throw new NotImplementedException();
        }
    }
}
