namespace NippardCoach.Api.Middleware;

public class ApiKeyMiddleware
{
    private const string HeaderName = "X-Api-Key";
    private readonly RequestDelegate _next;

    public ApiKeyMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IConfiguration configuration)
    {
        var expectedKey = configuration["Auth:ApiKey"];

        if (string.IsNullOrWhiteSpace(expectedKey))
        {
            // Yerel geliştirmede Auth:ApiKey ayarlanmamışsa kontrol atlanır.
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(HeaderName, out var providedKey) ||
            providedKey != expectedKey)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Geçersiz veya eksik API anahtarı.");
            return;
        }

        await _next(context);
    }
}
