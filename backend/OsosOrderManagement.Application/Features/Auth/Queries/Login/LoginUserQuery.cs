using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using OsosOrderManagement.Application.Common.Interfaces;
using OsosOrderManagement.Application.Features.Auth.Commands.Register;

namespace OsosOrderManagement.Application.Features.Auth.Queries.Login
{
    // Request: "I want to login with this email and password"
    public record LoginUserQuery
    (
        string Email,
        string Password
    ) : IRequest<AuthResponseDto>;

    // Validates the login input before the Handler runs
    public class LoginUserQueryValidator : AbstractValidator<LoginUserQuery>
    {
        public LoginUserQueryValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .WithMessage("A vaild email address is required.");

            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("Password is required."); 
        }
    }

    public class LoginUserQueryHandler : IRequestHandler<LoginUserQuery, AuthResponseDto>
    {
        private readonly IApplicationDbContext _dbContext;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public LoginUserQueryHandler(IApplicationDbContext dbContext, IJwtTokenGenerator jwtTokenGenerator)
        {
            _dbContext = dbContext;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<AuthResponseDto> Handle(LoginUserQuery request, CancellationToken cancellationToken)
        {
            //Find user by Email
            var user = await _dbContext.Users
                .FirstOrDefaultAsync(
                    u => u.Email == request.Email,
                    cancellationToken
                );

            // If user is not found, credentials are invalid
            if(user == null)
            {
                throw new UnauthorizedAccessException("Invalid email or password");
            }

            //verify entered password with the hashed password in the database
            var passwordIsValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);

            // If password is invalid, credentials are invalid
            if(!passwordIsValid)
            {
                throw new UnauthorizedAccessException("Invalid email or password");
            }

            //generate a JWT token after successful authentication
            var token = _jwtTokenGenerator.GenerateToken(user);

            //return the user authentication response with the generated token
            return new AuthResponseDto(
                user.Id,
                user.FullName,
                user.Email,
                token
            );
        }
    }
}
