using UserAPI.Models;

namespace UserAPI.Users.RegisterUser
{
    public record RegisterUserRequest(string Name, string EMail, string EMail2, string Password, string Password2);
    public record RegisterUserResponse(Guid Id);
    public class RegisterUserEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/users/register", async (RegisterUserRequest request, ISender sender) =>
            {
                var command = request.Adapt<RegisterUserCommand>();
                var result = await sender.Send(command);
                var response = result.Adapt<RegisterUserResponse>();

                return Results.Created($"/Users/{response.Id}", response);


            })
            .WithName("RegisterUser")
            .Produces<RegisterUserResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Register User")
            .WithDescription("Register User");
        }
    }
}
