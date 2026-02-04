using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WebhookManager.API.Domain.Interfaces;

namespace WebhookManager.API.Application.Worker;


public class WebhookProcessingService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public WebhookProcessingService(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using var scope = _scopeFactory.CreateScope(); // cria escopo
            var repository = scope.ServiceProvider.GetRequiredService<IWebhookRepository>();

            // Aqui você busca e processa os eventos
            var pendingEvents = await repository.GetPendingEvents();

            foreach (var evt in pendingEvents)
            {
                try
                {
                    evt.Status = "Processed";
                    await repository.UpdateAsync(evt);
                }
                catch
                {
                    evt.Status = "Failed";
                    await repository.UpdateAsync(evt);
                }
            }

            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }
}
