using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _dbContext;

    public UnitOfWork(
        ApplicationDbContext dbContext,
        IAgentRepository agentRepository,
        IClientRepository clientRepository,
        IEventRepository eventRepository,
        IFileAttachmentRepository fileAttachmentRepository,
        IPaymentRepository paymentRepository,
        IRegistrationRepository registrationRepository,
        ITransactionRepository transactionRepository,
        IUserRepository userRepository)
    {
        _dbContext = dbContext;
        Agents = agentRepository;
        Clients = clientRepository;
        Events = eventRepository;
        FileAttachments = fileAttachmentRepository;
        Payments = paymentRepository;
        Registrations = registrationRepository;
        Transactions = transactionRepository;
        Users = userRepository;
    }

    public IAgentRepository Agents { get; }
    public IClientRepository Clients { get; }
    public IEventRepository Events { get; }
    public IFileAttachmentRepository FileAttachments { get; }
    public IPaymentRepository Payments { get; }
    public IRegistrationRepository Registrations { get; }
    public ITransactionRepository Transactions { get; }
    public IUserRepository Users { get; }

    public async Task<IAsyncDisposable> BeginTransactionAsync(CancellationToken cancellationToken)
    {
        return await _dbContext.Database.BeginTransactionAsync(cancellationToken);
    }

    public Task CommitAsync(CancellationToken cancellationToken)
    {
        return _dbContext.Database.CommitTransactionAsync(cancellationToken);
    }
}
