using System.Text.RegularExpressions;
using CRQS;
using CartAPI.Models;
using FluentValidation;
using Microsoft.EntityFrameworkCore;



    namespace CartAPI.Carts.StoreCart
    {
        public record StoreCartRequest(string OrderNumber, DateTime CreateDate, bool Cancelled, Guid UserId, string Notes, Guid CustomerId, List<CartLine> CartLines);
        public record StoreCartResponse(Guid Id);
        public class StoreCartEndpoint : ICarterModule
        {
            public void AddRoutes(IEndpointRouteBuilder app)
            {
                app.MapPost("/carts", async (StoreCartRequest request, ISender sender) =>
                {
                    var command = request.Adapt<StoreCartCommand>();
                    var result = await sender.Send(command);
                    var response = result.Adapt<StoreCartResponse>();

                    return Results.Created($"/carts/{response.Id}", response);


                })
                .WithName("StoreCart")
                .Produces<StoreCartResponse>(StatusCodes.Status201Created)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .WithSummary("Create Cart")
                .WithDescription("Create Cart");
            }
        }
    }

