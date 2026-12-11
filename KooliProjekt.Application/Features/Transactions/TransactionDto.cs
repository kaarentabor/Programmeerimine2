#nullable enable annotations
using System;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Transactions;

public class TransactionDto
{
    public string? ClientName { get; set; }
    public decimal OutstandingAmount { get; set; }
    public int TransactionId { get; set; }
    public int ClientId { get; set; }
    public string Name { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal PaidAmount { get; set; }
    public string PaymentMethod { get; set; }
    public string? Summary { get; set; }

    internal static TransactionDto FromEntity(Transaction entity) => new()
    {
        ClientName = entity.Client.Name,
        OutstandingAmount = entity.TotalPrice - entity.PaidAmount,
        TransactionId = entity.TransactionId,
        ClientId = entity.ClientId,
        Name = entity.Name,
        StartTime = entity.StartTime,
        EndTime = entity.EndTime,
        TotalPrice = entity.TotalPrice,
        PaidAmount = entity.PaidAmount,
        PaymentMethod = entity.PaymentMethod,
        Summary = entity.Summary
    };
}
