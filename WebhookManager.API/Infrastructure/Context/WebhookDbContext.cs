using Microsoft.EntityFrameworkCore;
using WebhookManager.API.Domain.Entities;

namespace WebhookManager.API.Infrastructure.Context;

public class WebhookDbContext : DbContext
{
    public WebhookDbContext(DbContextOptions<WebhookDbContext> options)
        : base(options)
    { }

    public DbSet<WebhookEvent> WebhookEvents => Set<WebhookEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WebhookEvent>()
            .HasIndex(e => e.EventId)
            .IsUnique(); 
    }
}

