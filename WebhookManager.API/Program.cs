using Microsoft.EntityFrameworkCore;
using WebhookManager.API.Application.Middleware;
using WebhookManager.API.Application.Worker;
using WebhookManager.API.Domain.Interfaces;
using WebhookManager.API.Infrastructure.Context;
using WebhookManager.API.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<WebhookDbContext>(options =>
    options.UseSqlite("Data Source=webhooks.db"));

builder.Services.AddScoped<IWebhookRepository, WebhookRepository>();
builder.Services.AddHostedService<WebhookProcessingService>();


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseWhen(
    context => context.Request.Path.StartsWithSegments("/api/Webhook"),
    appBuilder =>
    {
        appBuilder.UseMiddleware<WebhookValidatorMiddleware>();
    });



// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
