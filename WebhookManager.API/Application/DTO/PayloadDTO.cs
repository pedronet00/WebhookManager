using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace WebhookManager.API.Application.DTO;

public class PayloadDTO
{
    [Required(ErrorMessage = "Evento é obrigatório.")]
    public string EventId { get; init; } = default!;

    [Required(ErrorMessage = "Tipo de evento é obrigatório.")]
    public string EventType { get; init; } = default!;

    [Required(ErrorMessage = "Fonte do evento é obrigatória.")]
    public string Source { get; init; } = default!;

    public DateTime OccurredAt { get; init; }
    
    public JsonElement Data { get; init; }
}
