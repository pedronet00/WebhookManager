using Microsoft.EntityFrameworkCore;
using WebhookManager.API.Domain.Entities;
using WebhookManager.API.Domain.Interfaces;
using WebhookManager.API.Infrastructure.Context;

namespace WebhookManager.API.Infrastructure.Repositories;

public class WebhookRepository : IWebhookRepository
{
    private readonly WebhookDbContext _db;

    public WebhookRepository(WebhookDbContext db)
    {
        _db = db;
    }

    public async Task<bool> ExistsAsync(string eventId)
    {
        return await _db.WebhookEvents.AnyAsync(x => x.EventId == eventId);
    }

    public async Task<IEnumerable<WebhookEvent>> GetPendingEvents()
    {
        return await _db.WebhookEvents
            .Where(x => x.Status == "Received")
            .ToListAsync();
    }

    public async Task SaveAsync(WebhookEvent webhookEvent)
    {
        _db.WebhookEvents.AddAsync(webhookEvent);

        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(WebhookEvent webhookEvent)
    {
        _db.WebhookEvents.Update(webhookEvent);
        await _db.SaveChangesAsync();
    }
}
