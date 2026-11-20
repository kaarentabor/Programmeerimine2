using System.Threading;
using System.Threading.Tasks;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Features.Users;

// Kasutajate haldamise sisemine käsk; seda ei avaldata kõigile sisseloginud kasutajatele.
public class UserSaveCommand : IRequest<OperationResult<int>>
{
    public int Id { get; set; }
    public string UserName { get; set; }
    public string Password { get; set; }
    public bool IsAdmin { get; set; }
}

public class UserSaveCommandHandler : IRequestHandler<UserSaveCommand, OperationResult<int>>
{
    private readonly ApplicationDbContext _db;
    public UserSaveCommandHandler(ApplicationDbContext db) => _db = db;

    public async Task<OperationResult<int>> Handle(UserSaveCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.UserName) || request.UserName.Length > 25 ||
            (request.Id == 0 && string.IsNullOrWhiteSpace(request.Password)))
            return new OperationResult<int>().AddError("A username and a password for new users are required.");
        if (await _db.Users.AnyAsync(x => x.UserName == request.UserName && x.Id != request.Id, cancellationToken))
            return new OperationResult<int>().AddError("Username already exists.");
        var user = request.Id == 0 ? new User() : await _db.Users.FindAsync(new object[] { request.Id }, cancellationToken);
        if (user == null) return new OperationResult<int>().AddError("User not found.");
        user.UserName = request.UserName;
        user.IsAdmin = request.IsAdmin;
        if (!string.IsNullOrWhiteSpace(request.Password)) user.PasswordHash = PasswordHelper.Hash(request.Password);
        if (request.Id == 0) _db.Users.Add(user);
        await _db.SaveChangesAsync(cancellationToken);
        return new OperationResult<int>(user.Id);
    }
}
