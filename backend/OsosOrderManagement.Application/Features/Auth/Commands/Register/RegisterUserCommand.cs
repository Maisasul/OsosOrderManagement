using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OsosOrderManagement.Domain.Entities;
using OsosOrderManagement.Application.Common.Interfaces;

namespace OsosOrderManagement.Application.Features.Auth.Commands.Register
{
    // the request/message "I want to register a new user"
    public record RegisterUserCommand(
        string FullName,
        string Email,
        string Password
    ) : IRequest<AuthResponseDto>;

    //DTO Response "It defines the data we want to send outside"
    public record AuthResponseDto(
        int Id, 
        string FullName, 
        string Email, 
        string Token
    );

    public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
    {
        //Validator Constructor
        public RegisterUserCommandValidator(IApplicationDbContext dbContext)
        {
            RuleFor(x => x.FullName)
                .NotEmpty()
                .WithMessage("Full Name is required");

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .MustAsync(async (email, cancellation) => 
                    !await dbContext.Users.AnyAsync(u => u.Email == email, cancellation))
                .WithMessage("Email is already in use");

            RuleFor(x => x.Password)
                .NotEmpty()
                .MinimumLength(6)
                .WithMessage("Password must be at least 6 characters");
        }
    }

    // Handles the registration command
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, AuthResponseDto>
    {
        private readonly IApplicationDbContext _dbContext;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public RegisterUserCommandHandler(IApplicationDbContext dbContext, IJwtTokenGenerator jwtTokenGenerator)
        {
            _dbContext = dbContext;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<AuthResponseDto> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            // نعمل Domain Entity
            var user = new User
            {
                FullName = request.FullName,
                Email = request.Email,
                PasswordHash = passwordHash
            };

            // EF Core knows about the new entity
            _dbContext.Users.Add(user);

            //SaveChangesAsync() Actually saves the change to the database
            await _dbContext.SaveChangesAsync(cancellationToken);

            var token = _jwtTokenGenerator.GenerateToken(user);

            return new AuthResponseDto(
                user.Id,
                user.FullName,
                user.Email,
                token
            );
        }
    }
}
