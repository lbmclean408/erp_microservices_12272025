
using CRQS;
using UserAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace UserAPI.Users.GetUserById
{
    public record GetUserByIdQuery(Guid id) : IQuery<GetUserByIdResult>;
    public record GetUserByIdResult(User User);
    internal class GetUserByIdQueryHandler(UserDb dbContext, ILogger<GetUserByIdQueryHandler> logger) : IQueryHandler<GetUserByIdQuery, GetUserByIdResult>
    {
        public async Task<GetUserByIdResult> Handle(GetUserByIdQuery query, CancellationToken cancellationToken)
        {
            logger.LogInformation("GetUsersQueryHandler called with {@Query}", query);
            var User = await dbContext.Users.FindAsync(query.id);
            
            return new GetUserByIdResult(User);

        }
    }
}

