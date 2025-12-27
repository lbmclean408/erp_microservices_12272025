using CRQS;
using UserAPI.Models;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.AspNetCore.Identity;

namespace UserAPI.Users.RegisterUser
{
    public record RegisterUserCommand(string Name, string EMail, string EMail2, string Password, string Password2) : ICommand<RegisterUserResult>;
    public record RegisterUserResult(Guid Id);

    public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
    {
        public RegisterUserCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("Name is required")
                .MaximumLength(40)
                .WithMessage("Name must be less than 40 characters");
            RuleFor(x => x.EMail)
                .NotEmpty()
                .WithMessage("E-Mail is required");
            RuleFor(x => x.EMail2)
                .NotEmpty()
                .WithMessage("Confirm E-Mail is required")
                .Equal(x => x.EMail)
                .WithMessage("Confirm E-Mail is not equal to E-Mail");
            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("Password is required");
            RuleFor(x => x.Password2)
                .NotEmpty()
                .WithMessage("Confirm Password is required")
                .Equal(x => x.Password)
                .WithMessage("Confirm password is not equal to password");
        }

    }

    internal class CreateUserCommandHandler(UserDb dbContext) : ICommandHandler<RegisterUserCommand, RegisterUserResult>
    {
        public async Task<RegisterUserResult> Handle(RegisterUserCommand command, CancellationToken cancellationToken)
        {

            var user = new User()
            {
                Id = Guid.NewGuid(),
                Name = command.Name,
                EMail = command.EMail,
                IsActive = true,
                EmployeeID = "tbd",
                IsEmployee = false
            };
            user.PasswordHash = new PasswordHasher<User>().HashPassword(user, command.Password);
            dbContext.Users.Add(user);
            await dbContext.SaveChangesAsync();

            return new RegisterUserResult(user.Id);

        }
    }
}


