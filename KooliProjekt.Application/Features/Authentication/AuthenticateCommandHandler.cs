using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Authentication.Jwt;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using System.Threading;

namespace KooliProjekt.Application.Features.Authentication
{
    public class AuthenticateCommandHandler : IRequestHandler<AuthenticateCommand, OperationResult<string>>
    {
        private const string InvalidCredentialsError = "Invalid e-mail or password.";

        private readonly IUserRepository _userRepository;
        private readonly JwtTokenBuilder _tokenBuilder;

        public AuthenticateCommandHandler(IUserRepository userRepository, JwtTokenBuilder tokenBuilder)
        {
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _tokenBuilder = tokenBuilder ?? throw new ArgumentNullException(nameof(tokenBuilder));
        }

        public async Task<OperationResult<string>> Handle(AuthenticateCommand request, CancellationToken cancellationToken)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            var response = new OperationResult<string>();
            var user = await _userRepository.GetByUserNameAsync(request.UserName, cancellationToken);

            if (user == null || string.IsNullOrEmpty(request.Password) || !PasswordHelper.Verify(request.Password, user.PasswordHash))
            {
                response.AddError(InvalidCredentialsError);

                return response;
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName)
            };
            if (user.IsAdmin) claims.Add(new Claim(ClaimTypes.Role, "Admin"));
            var token = _tokenBuilder.GenerateToken(claims.ToArray());

            response.Value = token;

            return response;
        }
    }
}
