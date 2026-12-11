using System;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Payments;

public class PaymentDto
{
    public string EventTitle { get; set; }
    public string InvoiceNumber { get; set; }
    public string ClientName { get; set; }
    public int PaymentId { get; set; }
    public int RegistrationId { get; set; }
    public int EventId { get; set; }
    public int InvoiceId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; }
    public string Status { get; set; }
    public string PaymentMethod { get; set; }

    internal static PaymentDto FromEntity(Payment entity) => new()
    {
        EventTitle = entity.Event.Title,
        InvoiceNumber = entity.Event.InvoiceNumber,
        ClientName = entity.Registration.Transaction.Client.Name,
        PaymentId = entity.PaymentId,
        RegistrationId = entity.RegistrationId,
        EventId = entity.EventId,
        InvoiceId = entity.InvoiceId,
        Amount = entity.Amount,
        PaymentDate = entity.PaymentDate,
        Status = entity.Status,
        PaymentMethod = entity.PaymentMethod
    };
}
