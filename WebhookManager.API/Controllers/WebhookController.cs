using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebhookManager.API.Application.DTO;
using WebhookManager.API.Domain.Entities;
using WebhookManager.API.Domain.Interfaces;

namespace WebhookManager.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class WebhookController : ControllerBase
{

    private readonly IWebhookRepository _webhookRepository;

    public WebhookController(IWebhookRepository webhookRepository)
    {
        _webhookRepository = webhookRepository;
    }

    [HttpPost]
    [Route("receive")]
    public async Task<IActionResult> Receive([FromBody] PayloadDTO request)
    {

        if (await _webhookRepository.ExistsAsync(request.EventId))
            return Ok("Event was already processed.");

        var webhookEntity = new WebhookEvent
        {
            Id = Guid.NewGuid(),
            EventId = request.EventId.ToString(),
            EventType = request.EventType,
            Source = request.Source,
            OccurredAt = request.OccurredAt,
            Payload = System.Text.Json.JsonSerializer.Serialize(request.Data),
            ReceivedAt = DateTime.UtcNow,
        };

        await _webhookRepository.SaveAsync(webhookEntity);

        return Accepted(new
        {
            Mensagem = "Requisição recebida",
            IdEvento = request.EventId
        });
    }
}
