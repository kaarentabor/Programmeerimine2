using System;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.Events;

public class EventDto
{
    public string ClientName { get; set; }
    public int EventId { get; set; }
    public int ClientId { get; set; }
    public int EventTypeId { get; set; }
    public string InvoiceNumber { get; set; }
    public decimal Summary { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string EventPlace { get; set; }
    public string Status { get; set; }
    public string Title { get; set; }

    internal static EventDto FromEntity(Event entity) => new()
    {
        ClientName = entity.Client.Name,
        EventId = entity.EventId,
        ClientId = entity.ClientId,
        EventTypeId = entity.EventTypeId,
        InvoiceNumber = entity.InvoiceNumber,
        Summary = entity.Summary,
        StartDate = entity.StartDate,
        EndDate = entity.EndDate,
        EventPlace = entity.EventPlace,
        Status = entity.Status,
        Title = entity.Title
    };
}
