using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

namespace KooliProjekt.Application.Features.Users;

// Kasutajate haldamise sisemine käsk; seda ei avaldata kõigile sisseloginud kasutajatele.
public class UserSaveCommand : IRequest<OperationResult<int>>, ITransactional
{
    public int Id { get; set; }
    public string UserName { get; set; }
    public string Password { get; set; }
    public bool IsAdmin { get; set; }
}

public class UserSaveCommandHandler : IRequestHandler<UserSaveCommand, OperationResult<int>>
{
    private readonly IUserRepository _repository;

    public UserSaveCommandHandler(IUnitOfWork unitOfWork) => _repository = unitOfWork.Users;

    public async Task<OperationResult<int>> Handle(UserSaveCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.UserName) || request.UserName.Length > 25 ||
            (request.Id == 0 && string.IsNullOrWhiteSpace(request.Password)))
            return new OperationResult<int>().AddError("A username and a password for new users are required.");
        if (await _repository.UserNameExistsAsync(request.UserName, request.Id, cancellationToken))
            return new OperationResult<int>().AddError("Username already exists.");
        var user = request.Id == 0 ? new User() : await _repository.FindForUpdateAsync(request.Id, cancellationToken);
        if (user == null) return new OperationResult<int>().AddError("User not found.");
        user.UserName = request.UserName;
        user.IsAdmin = request.IsAdmin;
        if (!string.IsNullOrWhiteSpace(request.Password)) user.PasswordHash = PasswordHelper.Hash(request.Password);
        if (request.Id == 0)
            await _repository.AddAsync(user, cancellationToken);
        else
            await _repository.UpdateAsync(user, cancellationToken);
        return new OperationResult<int>(user.Id);
    }
}
