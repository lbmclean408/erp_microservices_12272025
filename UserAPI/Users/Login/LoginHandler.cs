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

namespace UserAPI.Users.Login
{
    public record LoginCommand(string Userid, string Password) : ICommand<LoginResult>;
    public record LoginResult(string Id, string name, string atoken, string rtoken, bool valid, string message);

    public class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator()
        {
            RuleFor(x => x.Userid)
                .NotEmpty()
                .WithMessage("User ID is required");
            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("Password is required");
        }
    }

    internal class LoginCommandHandler(UserDb dbContext, IConfiguration config) : ICommandHandler<LoginCommand, LoginResult>
    {
        public async Task<LoginResult> Handle(LoginCommand command, CancellationToken cancellationToken)
        {

            var user = await dbContext.Users.FirstOrDefaultAsync(u => u.EMail == command.Userid);

            if (user == null)
            {
                return new LoginResult("", "", "", "", false, "Invalid User/Password");
            }

            if (new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, command.Password) == PasswordVerificationResult.Failed)
            {
                return new LoginResult(user.Id.ToString(), "", "", "", false, "Invalid User/Password");
            }

            var atoken = GenerateAToken(user);
            var rtoken = GenerateRToken();

            user.RefreshToken = rtoken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7); // Set refresh token expiry to 7 days
            dbContext.Users.Update(user);
            await dbContext.SaveChangesAsync(cancellationToken);

            return new LoginResult(user.Id.ToString(), user.Name, atoken, rtoken, true, "");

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


