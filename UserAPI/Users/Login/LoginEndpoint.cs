namespace UserAPI.Users.Login
{
    public record LoginRequest(string Userid, string Password);
    public record LoginResponse(string Id, string name, string atoken, string rtoken);
    public class LoginEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/users/login", async (LoginRequest request, ISender sender) =>
            {
                var command = request.Adapt<LoginCommand>();
                var result = await sender.Send(command);
                //var response = result.Adapt<LoginResponse>();
                //var response = new LoginResponse("", "");

                if (!result.valid)
                {
                    return Results.BadRequest(result.message);
                }

                var response = new LoginResponse(result.Id, result.name, result.atoken, result.rtoken);
                return Results.Created($"/Users/{response.Id}", response);

            })
            .WithName("Login")
            .Produces<LoginResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Login")
            .WithDescription("Login");
        }
    }
}
