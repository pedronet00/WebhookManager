namespace WebhookManager.API.Domain.Entities;

public class WebhookEvent
{
    public Guid Id { get; set; }
    public string EventId { get; set; } = default!;
    public string EventType { get; set; } = default!;
    public string Source { get; set; } = default!;
    public DateTime OccurredAt { get; set; }
    public string Payload { get; set; } = default!;
    public DateTime ReceivedAt { get; set; }
    public string Status { get; set; } = "Received";
}
