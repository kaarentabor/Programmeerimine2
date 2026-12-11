using System;
using System.Threading;
using System.Threading.Tasks;

namespace KooliProjekt.Application.Data.Repositories;

public interface IUnitOfWork
{
    IAgentRepository Agents { get; }
    IClientRepository Clients { get; }
    IEventRepository Events { get; }
    IFileAttachmentRepository FileAttachments { get; }
    IPaymentRepository Payments { get; }
    IRegistrationRepository Registrations { get; }
    ITransactionRepository Transactions { get; }
    IUserRepository Users { get; }

    Task<IAsyncDisposable> BeginTransactionAsync(CancellationToken cancellationToken);
    Task CommitAsync(CancellationToken cancellationToken);
}
