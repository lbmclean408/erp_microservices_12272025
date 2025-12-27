
using UserAPI.Models;

namespace UserAPI.Users.GetUserById
{
    public record GetUserByIdRequest(Guid Id);
    public record GetUserByIdResponse(User User);
    public class GetUserByIdEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapGet("/users/{id:guid}", async (Guid id, ISender sender) => 
            {
                //var command = request.Adapt<GetUserByIdQuery>();
                var result = await sender.Send(new GetUserByIdQuery(id));
                var response = result.Adapt<GetUserByIdResponse>();
                return Results.Ok(response);
            }).RequireAuthorization();
        }
    }
}
