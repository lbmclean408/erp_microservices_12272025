using ProductAPI.Models;
using ProductAPI.Products.GetProducts;

namespace ProductAPI.Products.Queries.ProductPaged
{
    public record GetProductPagedRequest(int position, int pagesize);
    public record GetProductsPagedResponse(IEnumerable<Product> Products);
    public class GetProductsPagedEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/productspaged/", async (int position, int pagesize, ISender sender) =>
            {
                //var command = request.Adapt<CreateProductCommand>();
                var result = await sender.Send(new GetProductsPagedQuery(position, pagesize));
                var response = result.Adapt<GetProductsPagedResponse>();

                return Results.Ok(response);


            })
            .WithName("GetProductsPaged")
            .Produces<GetProductsPagedResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Get Products Paged")
            .WithDescription("get Product Paged");

            //throw new NotImplementedException();
        }
    }
}
