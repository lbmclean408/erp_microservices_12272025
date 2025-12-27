using CRQS;
using UserAPI.Models;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using Microsoft.IdentityModel.JsonWebTokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;

namespace UserAPI.Users.TokenRefresh
{
    public record TokenRefreshCommand(Guid Id, string rtoken) : ICommand<TokenRefreshResult>;
    public record TokenRefreshResult(Guid Id, string atoken, string rtoken, bool valid, string message);

    public class TokenRefreshCommandValidator : AbstractValidator<TokenRefreshCommand>
    {
        public TokenRefreshCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("User ID is required");
        }
    }

    internal class TokenRefreshCommandHandler(UserDb dbContext, IConfiguration config) : ICommandHandler<TokenRefreshCommand, TokenRefreshResult>
    {
        public async Task<TokenRefreshResult> Handle(TokenRefreshCommand command, CancellationToken cancellationToken)
        {

            var user = await dbContext.Users.FindAsync(command.Id);

            if (user == null)
            {
                return new TokenRefreshResult(command.Id,"","", false, "User Not Found");
            }

            if (user.RefreshToken != command.rtoken || user.RefreshTokenExpiryTime < DateTime.UtcNow)
            {
                return new TokenRefreshResult(command.Id, "", "", false, "Invalid or Expired Refresh Token");
            }

            var atoken = GenerateAToken(user);
            var rtoken = GenerateRToken();

            return new TokenRefreshResult(command.Id, atoken, rtoken, true, "");
        }

        private string GenerateRToken()
        {
            var randomNumber = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
            }
            return Convert.ToBase64String(randomNumber);
        }
        private string GenerateAToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Name),
                new Claim(ClaimTypes.Email, user.EMail),
            };

            var key = new SymmetricSecurityKey(
                System.Text.Encoding.UTF8.GetBytes(config.GetValue<string>("Appsettings:Token")!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            var tokenDescriptor = new JwtSecurityToken(
                issuer: config.GetValue<string>("Appsettings:Issuer"),
                audience: config.GetValue<string>("Appsettings:Audience"),
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: creds
                );

            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);

        }
    }
}


