using WebhookManager.API.Domain.Entities;

namespace WebhookManager.API.Domain.Interfaces;

public interface IWebhookRepository
{
    Task<bool> ExistsAsync(string eventId);

    Task<IEnumerable<WebhookEvent>> GetPendingEvents();

    Task SaveAsync(WebhookEvent webhookEvent);

    Task UpdateAsync(WebhookEvent webhookEvent); 
}
