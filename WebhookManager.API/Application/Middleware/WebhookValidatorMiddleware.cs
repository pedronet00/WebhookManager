namespace WebhookManager.API.Application.Middleware;

public class WebhookValidatorMiddleware
{
    private readonly RequestDelegate _next;

    public WebhookValidatorMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var request = context.Request;

        if (!request.Headers.TryGetValue("X-Teste", out var testeId))
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsync("Missing X-Teste header.");
            return;
        }

        context.Items["TesteId"] = testeId.ToString();

        await _next(context);
    }
}
