
namespace MicrVoicePaymentsService.Services.Payments.Infrastructure.Auth;

public class AuthMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AuthMiddleware> _logger;

    public AuthMiddleware(RequestDelegate next, ILogger<AuthMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, IAuthServiceClient authClient)
    {
        var path = context.Request.Path.Value?.ToLower() ?? "";
        
        if (path.Contains("/health") || path.Contains("/voice-test") || path.Contains("/api/voice") || 
            path.Contains("/api/auth/verify") || path.Contains("/api/sessions"))
        {
            await _next(context);
            return;
        }

        var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        
        if (string.IsNullOrEmpty(token))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsJsonAsync(new { success = false, message = "Authorization token required" });
            return;
        }

        var user = await authClient.VerifyTokenAsync(token);
        
        if (user == null)
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsJsonAsync(new { success = false, message = "Invalid or expired token" });
            return;
        }

        context.Items["User"] = user;
        await _next(context);
    }
}