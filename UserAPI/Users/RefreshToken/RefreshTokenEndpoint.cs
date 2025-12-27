namespace UserAPI.Users.TokenRefresh
{
    public record TokenRefreshRequest(Guid Id, string rtoken);
    public record TokenRefreshResponse(Guid Id, string atoken, string rtoken);
    public class TokenRefreshEndpoint : ICarterModule
    {
        public void AddRoutes(IEndpointRouteBuilder app)
        {
            app.MapPost("/users/refresh", async (TokenRefreshRequest request, ISender sender) =>
            {
                var command = request.Adapt<TokenRefreshCommand>();
                var result = await sender.Send(command);
                //var response = result.Adapt<TokenRefreshResponse>();
                //var response = new TokenRefreshResponse("", "");

                if (!result.valid)
                {
                    return Results.BadRequest(result.message);
                }

                var response = new TokenRefreshResponse(result.Id, result.atoken, result.rtoken);
                return Results.Created($"/Users/{response.Id}", response);

            })
            .WithName("TokenRefresh")
            .Produces<TokenRefreshResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("TokenRefresh")
            .WithDescription("TokenRefresh");
        }
    }
}
